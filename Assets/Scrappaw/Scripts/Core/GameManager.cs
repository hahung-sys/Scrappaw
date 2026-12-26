using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Data;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.Core
{
    public enum GameDifficulty { Chill, Standard, Spicy }
    public enum GamePhase { Playing, Extracted, Dead, Title }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameDifficulty difficulty = GameDifficulty.Chill;
        public GamePhase phase = GamePhase.Playing;
        public const float RaidSeconds = 960f;  // 16 minutes
        public const float ValidRaidSeconds = 180f; // shorter raids earn nothing in the bunker
        public float raidTimeRemaining = RaidSeconds;
        private bool _raidSettled;
        public bool InBunker { get; private set; }
        public bool InventoryOpen { get; private set; }
        public bool MapOpen { get; private set; }
        public bool DeployOpen { get; private set; } // choice of the raid's light and weather
        public StationId OpenStationId { get; private set; } // station of the bunker wings whose window is open
        public RaidMerchant Trading { get; private set; } // whose wares are on show, null: nobody's
        public RaidMood raidMood = RaidMood.Dusk;
        public RaidMapId raidMap = RaidMapId.HemChoCu; // chosen for the next raid
        /// <summary>Signal relay the next raid begins at, null: the usual way in. Lasts as long as the window is open.</summary>
        public string raidStart;
        /// <summary>What holds right now: the bunker knows neither night nor rain.</summary>
        public RaidMoodDef Mood => RaidMoodCatalog.Get(InBunker ? RaidMood.Dusk : raidMood);
        public const int ShopTab = 2, WorkshopTab = 4; // bunker only
        public int ActiveMenuTab { get; set; }
        public bool IsRaidActive => phase == GamePhase.Playing && !InBunker;
        public bool IsUiBlocking => InventoryOpen || MapOpen || DeployOpen || OpenStationId != StationId.None || Trading != null || _climbing || phase != GamePhase.Playing;

        public bool HasMapPing { get; private set; }
        public Vector3 MapPingWorld { get; private set; }

        public Vector3 bunkerSpawn = new Vector3(0f, 1f, -74f);
        public Vector3 bunkerLadder = new Vector3(-6.9f, 0.1f, -66.15f); // foot of the ladder below the manhole
        public Vector3 raidSpawn = new Vector3(0f, 1f, -54f);

        public string ToastMessage { get; private set; } = "";
        public string[] ToastIcons { get; private set; } = System.Array.Empty<string>();
        private float _toastTimer;

        /// <summary>0 = clear, 1 = black. Covers the jump from the manhole to the bunker.</summary>
        public float ScreenFade { get; private set; }
        private bool _climbing;
        private int _deployFrame, _tradeFrame;

        /// <summary>Set before the scene loads by automated tests, which start right in the bunker.</summary>
        public static bool SkipTitle;
        public bool CanContinue { get; private set; }  // there is a game to go back to
        public bool RaidWasCut { get; private set; }   // the last raid ended with the game being closed
        private const string Welcome = "Chào mừng tới Căn cứ! [Tab] chuẩn bị đồ, rồi ra Cửa Hầm phía Bắc bấm [E] để xuất kích.";

        private const float AutosaveInterval = 2f;
        private float _autosaveTimer;

        public string ActiveExtractName { get; private set; } = "";
        public float ActiveExtractRemaining { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (RaidTravel.Pending || RaidTravel.NewGame.HasValue || !SkipTitle) ScreenFade = 1f;
        }

        private void Start()
        {
            if (AudioSynth.Instance == null) gameObject.AddComponent<AudioSynth>();
            if (InventorySystem.Instance == null) gameObject.AddComponent<InventorySystem>();
            if (AirdropDirector.Instance == null) gameObject.AddComponent<AirdropDirector>();
            if (RaidTravel.Pending)
            {
                Arrive();
                return;
            }
            if (!RaidMaps.Here.hasBunker) // started from the Editor in a raid scene: the game begins at home
            {
                SceneManager.LoadScene(RaidMaps.Home.sceneName);
                return;
            }
            bool saved = SaveSystem.TryLoad(out SaveData save);
            GameDifficulty? begun = RaidTravel.NewGame;
            RaidTravel.NewGame = null;
            SaveSystem.Paused = !saved && !begun.HasValue && !SkipTitle;
            BeginRaidState(firstRaid: true);
            if (begun.HasValue) difficulty = begun.Value;
            if (saved) ResumeFromSave(save);
            else EnterBunkerHub(fromRaid: false); // a new game starts in the bunker too, so the player can gear up before the first raid
            CanContinue = saved || begun.HasValue;
            if (begun.HasValue || SkipTitle) PushToast(RaidWasCut ? "Trận trước bị ngắt giữa chừng → tính như gục ngã. Đồ trong Rùa Mai Két vẫn còn!" : saved ? "Đã tải tiến trình. Chào mừng trở lại Căn cứ!" : Welcome);
            else ShowTitle(glide: false);
        }

        // ---------------------------------------------------------------- title
        /// <summary>The bunker itself is the background; the cat already carries what the save says.</summary>
        private void ShowTitle(bool glide)
        {
            phase = GamePhase.Title;
            CloseWindows();
            ToastMessage = "";
            var p = PlayerController.Instance;
            var rig = TopDownCameraRig.Instance;
            if (p == null || rig == null) { phase = GamePhase.Playing; return; }
            TeleportPlayer(p, new Vector3(bunkerSpawn.x, 0.05f, bunkerSpawn.z)); // on its feet: nothing falls while the title is up
            if (glide && p.activeSlot != ActiveSlotType.PrimaryGun) p.SwitchSlot(ActiveSlotType.PrimaryGun);
            p.transform.rotation = Quaternion.Euler(0f, 212f, 0f); // half turned, so that the gun shows
            var turtle = FindFirstObjectByType<TurtleCompanion>();
            if (turtle != null) turtle.transform.SetPositionAndRotation(new Vector3(bunkerSpawn.x + 1.25f, 0f, bunkerSpawn.z + 0.3f), Quaternion.Euler(0f, 174f, 0f));
            rig.ShowTitle(glide);
        }

        public void BackToTitle()
        {
            if (!InBunker || phase != GamePhase.Playing || _climbing) return;
            SaveSystem.Save();
            RaidWasCut = false;
            CanContinue = true;
            ShowTitle(glide: true);
        }

        public void ContinueFromTitle()
        {
            if (phase == GamePhase.Title && CanContinue) StartCoroutine(LeaveTitle("Chào mừng trở lại Căn cứ!"));
        }

        /// <summary>Starts over; an existing save is erased. The menu has asked before.</summary>
        public void NewGameFromTitle(GameDifficulty chosen)
        {
            if (phase != GamePhase.Title || _climbing) return;
            if (CanContinue) { StartNewGame(chosen); return; }
            difficulty = chosen;
            CanContinue = true;
            SaveSystem.Paused = false;
            SaveSystem.Save();
            StartCoroutine(LeaveTitle(Welcome));
        }

        private IEnumerator LeaveTitle(string message)
        {
            _climbing = true; // nobody walks before the camera is back above
            phase = GamePhase.Playing;
            var rig = TopDownCameraRig.Instance;
            rig.LeaveTitle();
            while (rig.TitleView > 0f) yield return null;
            _climbing = false;
            PushToast(message);
        }

        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        /// <summary>Another scene has been loaded on the way to a raid or back home.</summary>
        private void Arrive()
        {
            BeginRaidState(firstRaid: true);
            SaveSystem.Apply(RaidTravel.Unpack());
            if (RaidTravel.ToRaid)
            {
                RedeployToRaid(RaidTravel.StartAt);
                return;
            }
            EnterBunkerHub(fromRaid: true);
            if (!string.IsNullOrEmpty(RaidTravel.Message)) PushToast(RaidTravel.Message);
            if (RaidTravel.ByLadder) StartCoroutine(ComeDownTheLadder());
        }

        private IEnumerator ComeDownTheLadder()
        {
            _climbing = true;
            yield return null; // everyone in the new scene is ready
            yield return ArriveByLadder(PlayerController.Instance, FindFirstObjectByType<TurtleCompanion>());
            _climbing = false;
        }

        private static void Leave(RaidMapDef map, bool toRaid, bool byLadder = false, string message = null, string startAt = null)
        {
            Time.timeScale = 1f; // a blow may have slowed it down
            RaidTravel.Pack(SaveSystem.Snapshot(), toRaid, byLadder, message, startAt);
            SceneManager.LoadScene(map.sceneName);
        }

        private IEnumerator LeaveForRaid(RaidMapDef map, string startAt)
        {
            _climbing = true;
            CloseWindows();
            for (; ScreenFade < 1f; ScreenFade += Time.unscaledDeltaTime / 0.35f) yield return null;
            ScreenFade = 1f;
            yield return null;
            Leave(map, toRaid: true, startAt: startAt);
        }

        /// <summary>A save always resumes in the bunker. A raid that was cut off counts as a death.</summary>
        private void ResumeFromSave(SaveData save)
        {
            SaveSystem.Apply(save);
            if (save.inRaid)
                InventorySystem.Instance?.OnPlayerDeathApplyLoss(difficulty == GameDifficulty.Chill);
            RaidWasCut = save.inRaid;
            EnterBunkerHub(fromRaid: !save.inBunker);
        }

        /// <summary>Quitting mid-raid is a death, otherwise closing the game would dodge the loot loss.</summary>
        private void OnApplicationQuit()
        {
            if (Instance != this) return;
            if (IsRaidActive) OnPlayerDied();
            else SaveSystem.Save();
        }

        /// <summary>Erases the save and starts over in the bunker.</summary>
        public void StartNewGame(GameDifficulty chosen)
        {
            if (!SaveSystem.DeleteAll())
            {
                PushToast("Không xóa được file lưu, hãy thử lại!");
                return;
            }
            RaidTravel.Forget();
            RaidTravel.NewGame = chosen;
            StartCoroutine(StartOver());
        }

        private IEnumerator StartOver()
        {
            _climbing = true;
            SaveSystem.Paused = true; // the old game must not be written again on the way
            for (; ScreenFade < 1f; ScreenFade += Time.unscaledDeltaTime / 0.35f) yield return null;
            ScreenFade = 1f;
            yield return null;
            SceneManager.LoadScene(RaidMaps.Home.sceneName);
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && phase == GamePhase.Playing && !_climbing)
            {
                if (DeployOpen) DeployKeys(kb);
                if (kb.bKey.wasPressedThisFrame || kb.iKey.wasPressedThisFrame)
                {
                    bool alreadyShown = InventoryOpen && ActiveMenuTab == 0;
                    MapOpen = false;
                    ActiveMenuTab = 0;
                    ToggleInventory(!alreadyShown);
                }
                else if (kb.tabKey.wasPressedThisFrame)
                {
                    MapOpen = false;
                    ToggleInventory(!InventoryOpen);
                }
                else if (kb.mKey.wasPressedThisFrame)
                {
                    ToggleMap(!MapOpen);
                    AudioSynth.Play("reload", 0.35f, 0.12f);
                }
                else if (kb.escapeKey.wasPressedThisFrame && (InventoryOpen || MapOpen || OpenStationId != StationId.None || Trading != null)) CloseWindows();
                else if (kb.eKey.wasPressedThisFrame && Trading != null && Time.frameCount > _tradeFrame + 1) CloseTrade(); // not the press that opened it
            }

            if (!_climbing && ScreenFade > 0f)
                ScreenFade = Mathf.MoveTowards(ScreenFade, 0f, Time.unscaledDeltaTime / 0.6f);

            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f) ToastMessage = "";
            }
            else if (RaidTravel.News.Count > 0 && !_climbing && phase == GamePhase.Playing)
            {
                var (text, icons) = RaidTravel.News.Dequeue();
                PushToast(text, icons);
                AudioSynth.Play("rare", 0.8f);
            }

            // Trades, crafting and loadout changes all happen in the bunker; Save() skips identical data.
            if (InBunker && phase == GamePhase.Playing)
            {
                _autosaveTimer += Time.unscaledDeltaTime;
                if (_autosaveTimer >= AutosaveInterval)
                {
                    _autosaveTimer = 0f;
                    SaveSystem.Save();
                }
            }

            // The streets do not wait while the bag is open, so neither does the clock
            if (phase == GamePhase.Playing && !InBunker)
            {
                raidTimeRemaining -= Time.deltaTime;
                if (raidTimeRemaining <= 0f)
                {
                    raidTimeRemaining = 0f;
                    OnPlayerDied();
                }
            }
        }

        public float GetEnemyDamageMultiplier()
        {
            return difficulty switch
            {
                GameDifficulty.Chill    => 0.55f,
                GameDifficulty.Standard => 0.85f,
                GameDifficulty.Spicy    => 1.25f,
                _ => 0.65f
            };
        }

        private void CloseWindows()
        {
            InventoryOpen = MapOpen = DeployOpen = false;
            OpenStationId = StationId.None;
            Trading = null;
        }

        public void OpenTrade(RaidMerchant merchant)
        {
            if (!IsRaidActive || _climbing || Time.frameCount <= _tradeFrame + 1) return; // the press that closed it
            CloseWindows();
            Trading = merchant;
            _tradeFrame = Time.frameCount;
            AudioSynth.Play("reload", 0.35f, 0.12f);
        }

        public void CloseTrade()
        {
            Trading = null;
            _tradeFrame = Time.frameCount;
        }

        /// <summary>Through a hatch to somewhere else on the same map, behind a black screen.</summary>
        public void TakePassage(Vector3 to, float yaw)
        {
            if (IsRaidActive && !_climbing) StartCoroutine(Passage(to, yaw));
        }

        private IEnumerator Passage(Vector3 to, float yaw)
        {
            _climbing = true;
            CloseWindows();
            ClearExtractStatus();
            for (; ScreenFade < 1f; ScreenFade += Time.unscaledDeltaTime / 0.3f) yield return null;
            ScreenFade = 1f;
            var p = PlayerController.Instance;
            if (IsRaidActive && p != null) // it may have been shot on the way
            {
                TeleportPlayer(p, to);
                p.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                AudioSynth.Play("clang", 0.4f, 0.1f);
                yield return null;
                yield return null;
            }
            _climbing = false;
        }

        /// <summary>The window of a station in the bunker wings, built or not.</summary>
        public void OpenStation(StationId id)
        {
            if (!InBunker || phase != GamePhase.Playing || _climbing) return;
            CloseWindows();
            OpenStationId = id;
            AudioSynth.Play("reload", 0.35f, 0.12f);
        }

        public void CloseStation() => OpenStationId = StationId.None;

        /// <summary>Every way out of the bunker leads here: the hatch, the button in the bag and the portal.</summary>
        /// <param name="relayId">Relay picked at the portal; the raid's map is then the one it stands on.</param>
        public void OpenDeploy(string relayId = null)
        {
            if (!InBunker || phase != GamePhase.Playing || _climbing) return;
            CloseWindows();
            DeployOpen = true;
            _deployFrame = Time.frameCount;
            raidStart = null;
            if (!CanGoTo(raidMap)) raidMap = RaidMapId.HemChoCu; // from an edited save, or one of a newer game
            RaidMapDef map = RaidMaps.MapOf(relayId);
            if (map == null || !CanStartAt(relayId, map.id)) return;
            raidMap = map.id;
            raidStart = relayId;
        }

        public void CloseDeploy() => DeployOpen = false;

        /// <summary>The portal is built, the relay is on, and it belongs to that map.</summary>
        public static bool CanStartAt(string relayId, RaidMapId map)
        {
            var inv = InventorySystem.Instance;
            return inv != null && inv.StationLevel(StationId.Gate) > 0 && inv.RelayActive(relayId) && RaidMaps.Get(map).Relay(relayId) != null && CanGoTo(map);
        }

        /// <summary>The one place that says whether a map is open to this cat: the board, the keys and the raid itself all ask here.</summary>
        public static bool CanGoTo(RaidMapId map)
        {
            string quest = RaidMaps.Get(map).unlockQuest;
            return quest == null || (InventorySystem.Instance != null && InventorySystem.Instance.quests.Exists(q => q.id == quest && q.completed));
        }

        /// <summary>The map that [Q] goes to: the next one that is open.</summary>
        public RaidMapId NextMap
        {
            get
            {
                int n = RaidMaps.All.Length, i = (int)raidMap;
                do i = (i + 1) % n; while (i != (int)raidMap && !CanGoTo((RaidMapId)i));
                return (RaidMapId)i;
            }
        }

        /// <summary>Another map has other relays, so the raid begins at the usual place again.</summary>
        public void ChooseMap(RaidMapId map)
        {
            if (raidMap == map) return;
            if (!CanGoTo(map))
            {
                PushToast($"{RaidMaps.Get(map).name} chưa mở. {RaidMaps.Get(map).unlockHint}.");
                return;
            }
            raidMap = map;
            raidStart = null;
        }

        /// <summary>From the usual way in to each relay that is on, and around again.</summary>
        private void NextStart()
        {
            RelayDef[] relays = RaidMaps.Get(raidMap).relays;
            for (int i = System.Array.FindIndex(relays, r => r.id == raidStart) + 1; i < relays.Length; i++)
                if (CanStartAt(relays[i].id, raidMap)) { raidStart = relays[i].id; return; }
            raidStart = null;
        }

        public void Deploy()
        {
            if (!DeployOpen) return;
            RaidMapDef map = RaidMaps.Get(raidMap);
            if (!CanGoTo(raidMap))
            {
                PushToast($"{map.name} chưa mở. {map.unlockHint}.");
                return;
            }
            if (map != RaidMaps.Here && !Application.CanStreamedLevelBeLoaded(map.sceneName))
            {
                PushToast($"Chưa có bản đồ {map.name} trong bản game này!");
                return;
            }
            if (raidStart != null && !CanStartAt(raidStart, raidMap))
            {
                raidStart = null;
                PushToast("Cột Tín Hiệu này chưa hoạt động! Đã chuyển về lối vào thường.");
                return;
            }
            if (raidStart != null && InventorySystem.Instance.cash < StationCatalog.GateFare)
            {
                PushToast($"Thiếu Xu! Dịch chuyển tốn {StationCatalog.GateFare} Xu mỗi lần.", "ui_cash");
                return;
            }
            AudioSynth.Play("door", 0.85f);
            if (map == RaidMaps.Here) RedeployToRaid(raidStart);
            else StartCoroutine(LeaveForRaid(map, raidStart));
        }

        private void DeployKeys(Keyboard kb)
        {
            if (kb.digit1Key.wasPressedThisFrame) raidMood = RaidMood.Dusk;
            else if (kb.digit2Key.wasPressedThisFrame) raidMood = RaidMood.Night;
            else if (kb.digit3Key.wasPressedThisFrame) raidMood = RaidMood.Rain;
            else if (kb.digit4Key.wasPressedThisFrame) raidMood = RaidMood.Storm;
            else if (kb.qKey.wasPressedThisFrame) ChooseMap(NextMap);
            else if (kb.rKey.wasPressedThisFrame) NextStart();
            else if (kb.escapeKey.wasPressedThisFrame) DeployOpen = false;
            else if (kb.eKey.wasPressedThisFrame && Time.frameCount > _deployFrame + 1) Deploy(); // not the press that opened it
        }

        public void ToggleInventory(bool open)
        {
            if (open) CloseWindows();
            InventoryOpen = open;
            if (open)
            {
                if (!InBunker && (ActiveMenuTab == ShopTab || ActiveMenuTab == WorkshopTab)) ActiveMenuTab = 0;
                InventorySystem.Instance?.EvaluateCollectionQuests();
            }
        }

        public void ToggleMap(bool open)
        {
            if (open) CloseWindows();
            MapOpen = open;
        }

        public void SetMapPing(Vector3 worldPos)
        {
            HasMapPing = true;
            Vector3 at = RaidMaps.Here.Inside(worldPos);
            MapPingWorld = new Vector3(at.x, RaidMaps.Here.Top(at.x, at.z), at.z);
            AudioSynth.Play("reload", 0.4f, 0.2f);
        }

        public void ClearMapPing()
        {
            HasMapPing = false;
        }

        public void OpenBunkerTab(int tabIndex)
        {
            if (!InBunker) return;
            ActiveMenuTab = Mathf.Clamp(tabIndex, 0, WorkshopTab);
            ToggleInventory(true);
        }

        public void SetExtractStatus(string name, float remaining)
        {
            ActiveExtractName = name;
            ActiveExtractRemaining = remaining;
        }

        public void ClearExtractStatus()
        {
            ActiveExtractName = "";
            ActiveExtractRemaining = 0f;
        }

        /// <param name="iconIds">Items the message is about; the HUD draws their pictures after the text.</param>
        public void PushToast(string message, params string[] iconIds)
        {
            ToastMessage = message;
            ToastIcons = iconIds;
            _toastTimer = 3.4f;
        }

        /// <summary>News that must not be missed: waits until the message on screen is gone.</summary>
        public void QueueToast(string message, params string[] iconIds) => RaidTravel.News.Enqueue((message, iconIds));

        public void OnEnemyKilled(EnemyAI enemy)
        {
            InventorySystem.Instance?.AddQuestProgress("q1_kills", 1);
            if (enemy.archetype == EnemyArchetype.BossScar)
                InventorySystem.Instance?.AddQuestProgress("q8_boss", 1);
            if (enemy.archetype == EnemyArchetype.BossHunter)
                InventorySystem.Instance?.AddQuestProgress("q16_hunter", 1);
            if (enemy.archetype == EnemyArchetype.Blacksmith)
                InventorySystem.Instance?.AddQuestProgress("q20_smith", 1);
            if (enemy.archetype == EnemyArchetype.BossColonel)
                InventorySystem.Instance?.AddQuestProgress("q23_colonel", 1);
        }

        public void RecordMeleeKillCheck(EnemyAI enemy)
        {
            if (enemy != null && !enemy.IsAlive)
                InventorySystem.Instance?.AddQuestProgress("q4_melee", 1);
        }

        public void RecordSmokeUsed()
        {
            InventorySystem.Instance?.AddQuestProgress("q5_smoke", 1);
        }

        /// <summary>
        /// What a raid brings in the bunker, however it ended. Runs once per raid and before the save, not when the cat is
        /// home: a raid on another map passes through two scenes on the way.
        /// </summary>
        private void SettleRaid()
        {
            if (_raidSettled) return;
            _raidSettled = true;
            if (RaidSeconds - raidTimeRemaining >= ValidRaidSeconds) InventorySystem.Instance?.OnValidRaidEnded();
        }

        public void OnPlayerExtracted(ExtractZone zone)
        {
            if (!IsRaidActive) return;
            phase = GamePhase.Extracted;
            ClearExtractStatus();
            InventorySystem.Instance?.RegisterAllKeysInInventory();
            InventorySystem.Instance?.EvaluateCollectionQuests();
            InventorySystem.Instance?.gunUnlocks.OnExtracted();
            InventorySystem.Instance?.UnloadScarceRounds();
            if (zone != null && zone.extractId == "E2") InventorySystem.Instance?.AddQuestProgress("q6_crowbar", 1);
            SettleRaid();
            SaveSystem.Save(); // the raid already counts as survived, even if the game closes during the climb
            StartCoroutine(ClimbDownToBunker(zone));
        }

        /// <summary>The cat drops into the open manhole, the turtle hops in after it, then both are home.</summary>
        private IEnumerator ClimbDownToBunker(ExtractZone zone)
        {
            const float step = 0.4f, sink = 0.9f, turtleDelay = 0.55f, total = 2.1f, depth = 2.6f;
            var p = PlayerController.Instance;
            if (zone == null || p == null) { EnterBunkerHub(); yield break; }

            _climbing = true;
            CloseWindows();
            p.currentInteractPrompt = "";
            zone.HoldLidOpen(true);
            p.GetComponent<CharacterController>().enabled = false; // EnterBunkerHub turns it back on
            var turtle = FindFirstObjectByType<TurtleCompanion>();
            if (turtle != null) turtle.enabled = false;

            Vector3 hole = new Vector3(zone.transform.position.x, RaidMaps.Here.GroundBelow(zone.transform.position), zone.transform.position.z);
            Vector3 from = p.transform.position;
            Vector3 turtleFrom = turtle != null ? turtle.transform.position : hole;
            bool dropped = false;

            for (float t = 0f; t < total && phase == GamePhase.Extracted; t += Time.deltaTime)
            {
                DropInto(p.transform, from, hole, t, step, sink, depth);
                if (turtle != null) DropInto(turtle.transform, turtleFrom, hole, t - turtleDelay, step, sink, depth);
                if (!dropped && t > step) { dropped = true; AudioSynth.Play("clang", 0.5f); }
                ScreenFade = Mathf.InverseLerp(total - 0.5f, total - 0.05f, t);
                yield return null;
            }

            if (turtle != null) turtle.enabled = true;
            zone.HoldLidOpen(false);
            if (phase != GamePhase.Extracted) { _climbing = false; yield break; } // something else already ended this raid screen

            var inv = InventorySystem.Instance;
            string haul = inv != null ? $"Thu được {inv.RaidFindCount} món (≈{inv.RaidFindValue} Xu)." : "";
            haul = $"★ Rút lui thành công qua {zone.extractId}! {haul}";
            if (!RaidMaps.Here.hasBunker)
            {
                Leave(RaidMaps.Home, toRaid: false, byLadder: true, message: haul); // the screen stays black
                yield break;
            }
            EnterBunkerHub();
            PushToast(haul);
            yield return ArriveByLadder(p, turtle);
            _climbing = false;
        }

        /// <summary>Home again: the cat climbs down the bunker ladder and the turtle plops down beside it.</summary>
        private IEnumerator ArriveByLadder(PlayerController p, TurtleCompanion turtle)
        {
            const float climb = 1.5f, height = 3.4f, turtleStart = 0.9f, turtleFall = 0.55f;
            TeleportPlayer(p, bunkerLadder);
            var cc = p.GetComponent<CharacterController>();
            cc.enabled = false;
            if (turtle != null) turtle.enabled = false;
            Vector3 turtleSpot = bunkerLadder + new Vector3(1.5f, 0f, -0.9f);
            turtleSpot.y = 0f;
            bool landed = false;

            for (float t = 0f; t < climb; t += Time.deltaTime)
            {
                ScreenFade = Mathf.Clamp01(1f - t / 0.5f);
                float left = 1f - Mathf.Clamp01(t / (climb - 0.1f));
                float rung = Mathf.Sin(left * Mathf.PI * 6f); // sways from paw to paw
                p.transform.SetPositionAndRotation(
                    bunkerLadder + new Vector3(rung * 0.06f, height * left, 0.35f * Mathf.Min(1f, left * 5f)),
                    Quaternion.Euler(0f, rung * 7f, 0f));
                if (turtle != null)
                {
                    float fall = Mathf.Clamp01((t - turtleStart) / turtleFall);
                    turtle.transform.position = turtleSpot + Vector3.up * (4.2f * (1f - fall * fall));
                    if (fall >= 1f && !landed) { landed = true; AudioSynth.PlayAt("melee_hit", turtleSpot, 0.25f); }
                }
                yield return null;
            }
            p.transform.position = bunkerLadder;
            cc.enabled = true;
            if (turtle != null)
            {
                turtle.transform.position = turtleSpot;
                turtle.enabled = true;
            }
        }

        private static void DropInto(Transform who, Vector3 from, Vector3 hole, float t, float step, float sink, float depth)
        {
            if (t <= 0f) return;
            Vector3 pos = Vector3.Lerp(from, new Vector3(hole.x, from.y, hole.z), Mathf.SmoothStep(0f, 1f, t / step));
            float fall = Mathf.Clamp01((t - step) / sink);
            pos.y = from.y - depth * fall * fall;
            who.position = pos;
        }

        public void OnPlayerDied()
        {
            // Enemies keep shooting behind the result screen: a finished raid must not turn into a death.
            if (!IsRaidActive) return;
            phase = GamePhase.Dead;
            CloseWindows();
            ClearExtractStatus();
            InventorySystem.Instance?.OnPlayerDeathApplyLoss(difficulty == GameDifficulty.Chill);
            if (difficulty == GameDifficulty.Chill) InventorySystem.Instance?.UnloadScarceRounds();
            InventorySystem.Instance?.gunUnlocks.BeginRaid(); // one-raid challenges start over
            SettleRaid();
            SaveSystem.Save();
        }

        public void EnterBunkerHub()
        {
            if (RaidMaps.Here.hasBunker) EnterBunkerHub(fromRaid: true);
            else Leave(RaidMaps.Home, toRaid: false);
        }

        private void EnterBunkerHub(bool fromRaid)
        {
            phase = GamePhase.Playing;
            InBunker = true;
            CloseWindows();
            HasMapPing = false;
            ClearExtractStatus();
            var p = PlayerController.Instance;
            if (p != null)
            {
                TeleportPlayer(p, OnFloor(bunkerSpawn));
                p.hp = p.maxHp;
                if (p.equippedArmor != null) p.armorPoints = p.equippedArmor.maxArmorPoints;
                p.stamina = p.maxStamina;
                p.spooked = 0f;
            }
            InventorySystem.Instance?.gunUnlocks.StoreParts();
            if (fromRaid) InventorySystem.Instance?.SortRaidLoot();
            AirdropDirector.Instance?.CancelDrop();
            SaveSystem.Save();
            PushToast("Căn cứ An Toàn: Gặp NPC [E] hoặc bấm Tab • Đi ra Cửa Hầm phía Bắc để Xuất kích!");
        }

        /// <summary>Moves the player together with the camera and turtle, so neither glides across the map.</summary>
        /// <summary>Arrives on its feet: a drop would end with a thud that others hear.</summary>
        private static Vector3 OnFloor(Vector3 p) => new Vector3(p.x, RaidMaps.Here.GroundBelow(p) + 0.08f, p.z);

        private static void TeleportPlayer(PlayerController p, Vector3 position)
        {
            var cc = p.GetComponent<CharacterController>();
            cc.enabled = false;
            p.transform.position = position;
            cc.enabled = true;
            p.CancelReload();

            if (TopDownCameraRig.Instance != null) TopDownCameraRig.Instance.SnapTo(position);
            var turtle = FindFirstObjectByType<TurtleCompanion>();
            if (turtle != null) turtle.transform.position = new Vector3(position.x - 1.35f, RaidMaps.Here.GroundBelow(position), position.z - 1.4f);
        }

        /// <param name="startAt">Signal relay to begin at. The fare is taken here and nowhere else: only a raid that begins costs it.</param>
        public void RedeployToRaid(string startAt = null)
        {
            RelayDef relay = null;
            if (startAt != null && CanStartAt(startAt, RaidMaps.Here.id) && InventorySystem.Instance.cash >= StationCatalog.GateFare)
            {
                relay = RaidMaps.Relay(startAt);
                InventorySystem.Instance.cash -= StationCatalog.GateFare;
            }
            phase = GamePhase.Playing;
            InBunker = false;
            CloseWindows();
            HasMapPing = false;
            raidTimeRemaining = RaidSeconds;
            _raidSettled = false;
            ClearExtractStatus();
            InventorySystem.Instance?.ClearRaidFinds();
            InventorySystem.Instance?.gunUnlocks.BeginRaid();
            InventorySystem.Instance?.RestockScarceAmmo();
            LootFeed.Clear();

            BeginRaidState(firstRaid: false);

            var p = PlayerController.Instance;
            if (p != null)
            {
                TeleportPlayer(p, OnFloor(relay != null ? relay.spawn : raidSpawn));
                p.hp = p.maxHp;
                if (p.equippedArmor != null) p.armorPoints = p.equippedArmor.maxArmorPoints;
                p.stamina = p.maxStamina;
                p.spooked = 0f;
                p.primaryAmmo = p.LoadForRaid(p.primaryGun, p.primaryMods);
                p.secondaryAmmo = p.LoadForRaid(p.secondaryGun, p.secondaryMods);
            }
            SaveSystem.Save();
            if (p != null && (p.ReserveAmmo(p.primaryGun) == 0 || p.ReserveAmmo(p.secondaryGun) == 0))
            {
                string a = p.primaryGun.AmmoId, b = p.secondaryGun.AmmoId;
                bool noA = p.ReserveAmmo(p.primaryGun) == 0, noB = b != a && p.ReserveAmmo(p.secondaryGun) == 0;
                PushToast("Chỉ có đạn trong băng! Không mang đạn dự trữ loại:", noA && noB ? new[] { a, b } : new[] { noA ? a : b });
                return;
            }
            string from = relay != null ? $"{relay.name} (-{StationCatalog.GateFare} Xu)" : RaidMaps.Here.place;
            PushToast($"{Mood.name} ở {from}! Điểm rút lui mở: {OpenExtractSummary()} • [B] Ba lô • [M] Bản đồ");
        }

        /// <summary>
        /// Resets the whole raid layer: wipes leftovers, respawns the enemy roster from the shared layout,
        /// refreshes loot, closes doors, powers down generators, re-rolls extracts and schedules the airdrop.
        /// </summary>
        private void BeginRaidState(bool firstRaid)
        {
            RaidSpawned.CleanupAll();

            if (!firstRaid)
            {
                foreach (var e in EnemyAI.ActiveEnemies.ToArray())
                    if (e != null) Destroy(e.gameObject);
                RespawnRaidRoster();
            }

            foreach (var c in FindObjectsByType<LootCrate>(FindObjectsSortMode.None))
                c.ResetCrate();
            foreach (var gp in FindObjectsByType<GroundPickup>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                gp.ResetPickup(randomize: !firstRaid);
            foreach (var it in FindObjectsByType<MapInteractable>(FindObjectsSortMode.None))
                it.ResetForRaid();
            foreach (var barrel in FindObjectsByType<GasBarrel>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                barrel.ResetForRaid();

            CrowFlock.ResetAll();

            RandomizeExtracts();
            AirdropDirector.Instance?.ScheduleForNewRaid();
        }

        /// <summary>
        /// Extracts that need a tool or power are always present but conditional.
        /// Two others are rolled each raid — at least one of them is always open.
        /// </summary>
        private void RandomizeExtracts()
        {
            bool first = Random.value < 0.7f, second = Random.value < 0.7f;
            if (!first && !second) { if (Random.value < 0.5f) first = true; else second = true; }
            string[] rolled = RaidMaps.Here.rolledExtracts;

            foreach (var ez in ExtractZone.All)
            {
                if (ez == null) continue;
                ez.ApplyRaidState(ez.extractId == rolled[0] ? first : ez.extractId != rolled[1] || second);
            }
        }

        public string OpenExtractSummary()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var ez in ExtractZone.All)
            {
                if (ez == null || !ez.isOpenThisRaid) continue;
                if (sb.Length > 0) sb.Append(", ");
                sb.Append(ez.extractId);
                if (ez.requiresPower) sb.Append(" (cần điện)");
                if (ez.RouteBlocked) sb.Append(" (phải sửa cầu)");
            }
            return sb.ToString();
        }

        private void RespawnRaidRoster()
        {
            var root = GameObject.Find("Enemies");
            foreach (var def in RaidMaps.Here.enemySpawns)
                RaidMapDef.SpawnEnemy(def, root != null ? root.transform : null);
        }
    }
}
