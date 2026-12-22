using UnityEngine;
using UnityEngine.InputSystem;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.Core
{
    public enum GameDifficulty { Chill, Standard, Spicy }
    public enum GamePhase { Playing, Extracted, Dead }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameDifficulty difficulty = GameDifficulty.Chill;
        public GamePhase phase = GamePhase.Playing;
        public float raidTimeRemaining = 960f; // 16 minutes for expanded 180x180m district
        public bool InBunker { get; private set; }
        public bool InventoryOpen { get; private set; }
        public bool MapOpen { get; private set; }
        public int ActiveMenuTab { get; set; }
        public bool IsUiBlocking => InventoryOpen || MapOpen || phase != GamePhase.Playing;

        public bool HasMapPing { get; private set; }
        public Vector3 MapPingWorld { get; private set; }

        public Vector3 bunkerSpawn = new Vector3(0f, 1f, -74f);
        public Vector3 raidSpawn = new Vector3(0f, 1f, -54f);

        public string ToastMessage { get; private set; } = "";
        private float _toastTimer;

        public string ActiveExtractName { get; private set; } = "";
        public float ActiveExtractRemaining { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            if (AudioSynth.Instance == null) gameObject.AddComponent<AudioSynth>();
            if (InventorySystem.Instance == null) gameObject.AddComponent<InventorySystem>();
            if (AirdropDirector.Instance == null) gameObject.AddComponent<AirdropDirector>();
            BeginRaidState(firstRaid: true);
            PushToast("Khu Hẻm Chợ Cũ (180x180m) • [M] Bản đồ lớn • [E] Nhặt đồ & Mở hòm • Xem điểm rút lui đang mở!");
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && phase == GamePhase.Playing)
            {
                if (kb.tabKey.wasPressedThisFrame)
                {
                    MapOpen = false;
                    ToggleInventory(!InventoryOpen);
                }
                else if (kb.mKey.wasPressedThisFrame)
                {
                    if (InventoryOpen) InventoryOpen = false;
                    MapOpen = !MapOpen;
                    AudioSynth.Play("reload", 0.35f, 0.12f);
                }
                else if (kb.escapeKey.wasPressedThisFrame && (InventoryOpen || MapOpen))
                {
                    InventoryOpen = false;
                    MapOpen = false;
                }
            }

            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f) ToastMessage = "";
            }

            if (phase == GamePhase.Playing && !InBunker && !InventoryOpen)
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

        public void ToggleInventory(bool open)
        {
            InventoryOpen = open;
            if (open)
            {
                MapOpen = false;
                InventorySystem.Instance?.EvaluateCollectionQuests();
            }
        }

        public void ToggleMap(bool open)
        {
            MapOpen = open;
            if (open) InventoryOpen = false;
        }

        public void SetMapPing(Vector3 worldPos)
        {
            HasMapPing = true;
            MapPingWorld = new Vector3(
                Mathf.Clamp(worldPos.x, -HemChoCuLayout.WorldHalf, HemChoCuLayout.WorldHalf),
                0f,
                Mathf.Clamp(worldPos.z, -HemChoCuLayout.WorldHalf, HemChoCuLayout.WorldHalf));
            AudioSynth.Play("reload", 0.4f, 0.2f);
        }

        public void ClearMapPing()
        {
            HasMapPing = false;
        }

        public void OpenBunkerTab(int tabIndex)
        {
            ActiveMenuTab = Mathf.Clamp(tabIndex, 0, 3);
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

        public void PushToast(string message)
        {
            ToastMessage = message;
            _toastTimer = 3.4f;
        }

        public void OnEnemyKilled(EnemyAI enemy)
        {
            InventorySystem.Instance?.AddQuestProgress("q1_kills", 1);
            if (enemy.archetype == EnemyArchetype.BossScar)
                InventorySystem.Instance?.AddQuestProgress("q8_boss", 1);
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

        public void OnPlayerExtracted(ExtractZone zone)
        {
            phase = GamePhase.Extracted;
            LastExtractName = zone != null ? zone.zoneName : "";
            ClearExtractStatus();
            InventorySystem.Instance?.RegisterAllKeysInInventory();
            InventorySystem.Instance?.EvaluateCollectionQuests();
            if (zone != null && zone.requiresCrowbar) InventorySystem.Instance?.AddQuestProgress("q6_crowbar", 1);
        }

        public string LastExtractName { get; private set; } = "";

        public void OnPlayerDied()
        {
            phase = GamePhase.Dead;
            ClearExtractStatus();
            InventorySystem.Instance?.OnPlayerDeathApplyLoss(difficulty == GameDifficulty.Chill);
        }

        public void EnterBunkerHub()
        {
            phase = GamePhase.Playing;
            InBunker = true;
            InventoryOpen = false;
            MapOpen = false;
            HasMapPing = false;
            ClearExtractStatus();
            var p = PlayerController.Instance;
            if (p != null)
            {
                var cc = p.GetComponent<CharacterController>();
                cc.enabled = false;
                p.transform.position = bunkerSpawn;
                cc.enabled = true;
                p.hp = p.maxHp;
                if (p.equippedArmor != null) p.armorPoints = p.equippedArmor.maxArmorPoints;
                p.stamina = p.maxStamina;
                p.spooked = 0f;
            }
            InventorySystem.Instance?.DepositAllUnlockedToStash();
            AirdropDirector.Instance?.CancelDrop();
            PushToast("Căn cứ An Toàn: Gặp NPC [E] hoặc bấm Tab • Đi ra Cửa Hầm phía Bắc để Xuất kích!");
        }

        public void RedeployToRaid()
        {
            phase = GamePhase.Playing;
            InBunker = false;
            InventoryOpen = false;
            MapOpen = false;
            HasMapPing = false;
            raidTimeRemaining = 960f;
            ClearExtractStatus();

            BeginRaidState(firstRaid: false);

            var p = PlayerController.Instance;
            if (p != null)
            {
                var cc = p.GetComponent<CharacterController>();
                cc.enabled = false;
                p.transform.position = raidSpawn;
                cc.enabled = true;
                p.hp = p.maxHp;
                if (p.equippedArmor != null) p.armorPoints = p.equippedArmor.maxArmorPoints;
                p.stamina = p.maxStamina;
                p.spooked = 0f;
                p.primaryAmmo = p.EffectiveMagSize(p.primaryGun, p.primaryMods);
                p.secondaryAmmo = p.EffectiveMagSize(p.secondaryGun, p.secondaryMods);
            }
            PushToast($"Xuất kích Khu Chợ Cũ! Điểm rút lui mở: {OpenExtractSummary()} • [M] Bản đồ");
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

            RandomizeExtracts();
            AirdropDirector.Instance?.ScheduleForNewRaid();
        }

        /// <summary>
        /// E2 (crowbar sewer) and E4 (power gate) are always present but conditional.
        /// E1 / E3 are rolled each raid — at least one of them is always open.
        /// </summary>
        private void RandomizeExtracts()
        {
            bool e1 = Random.value < 0.7f;
            bool e3 = Random.value < 0.7f;
            if (!e1 && !e3) { if (Random.value < 0.5f) e1 = true; else e3 = true; }

            foreach (var ez in ExtractZone.All)
            {
                if (ez == null) continue;
                bool open = ez.extractId switch
                {
                    "E1" => e1,
                    "E3" => e3,
                    _ => true
                };
                ez.ApplyRaidState(open);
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
                if (ez.requiresPower) sb.Append("⚡");
            }
            return sb.ToString();
        }

        private void RespawnRaidRoster()
        {
            var root = GameObject.Find("Enemies");
            foreach (var def in HemChoCuLayout.EnemySpawns)
                HemChoCuLayout.SpawnEnemy(def, root != null ? root.transform : null);
        }
    }
}
