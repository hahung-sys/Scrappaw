using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Marker for objects created during a raid (enemy loot bags, airdrops...).
    /// Everything carrying it is wiped when a new raid starts so the map never accumulates junk.
    /// </summary>
    public class RaidSpawned : MonoBehaviour
    {
        private static readonly List<RaidSpawned> All = new List<RaidSpawned>();
        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        public static void CleanupAll()
        {
            for (int i = All.Count - 1; i >= 0; i--)
                if (All[i] != null) Destroy(All[i].gameObject);
            All.Clear();
        }
    }

    /// <summary>
    /// Base class for world interactables driven by PlayerController's [E] logic.
    /// Supports instant press or hold-to-interact (HoldDuration &gt; 0).
    /// </summary>
    public abstract class MapInteractable : MonoBehaviour
    {
        /// <summary>Empty string = nothing to show / not interactable at all.</summary>
        public abstract string GetPrompt(PlayerController p);
        public abstract bool CanInteract(PlayerController p);
        public virtual float GetHoldDuration(PlayerController p) => 0f;
        public virtual void OnHoldStart(PlayerController p) { }
        public abstract void Interact(PlayerController p);
        public virtual void ResetForRaid() { }

        protected static bool HasCrowbar(PlayerController p) => p != null && p.equippedMelee != null && p.equippedMelee.isCrowbarUtility;
    }

    // -----------------------------------------------------------------------------------------
    // LOCKED DOOR — opened by key (registered or carried) or pried with a Crowbar / Fire Axe (loud!)
    // -----------------------------------------------------------------------------------------
    public class LockedDoor : MapInteractable
    {
        public string doorName = "Cửa Phòng Két VIP";
        public string requiredKeyId = "backroom_vip";
        public bool allowCrowbarBreach = true;
        public float breachTime = 4.5f;
        public float slideDistance = 3.8f;
        public string questIdOnOpen = "q10_vault";
        public bool IsOpen { get; private set; }

        private Transform _panel;
        private Vector3 _closedLocal;
        private NavMeshObstacle _obstacle;
        private float _openT;

        private void Awake()
        {
            _panel = transform.Find("Panel");
            if (_panel == null && transform.childCount > 0) _panel = transform.GetChild(0);
            if (_panel != null) _closedLocal = _panel.localPosition;
            _obstacle = GetComponent<NavMeshObstacle>();
        }

        private bool HasKey() => InventorySystem.Instance != null && InventorySystem.Instance.HasKeyFor(requiredKeyId);

        public override string GetPrompt(PlayerController p)
        {
            if (IsOpen) return "";
            if (HasKey()) return $"[Giữ E] Mở {doorName} bằng chìa";
            if (allowCrowbarBreach && HasCrowbar(p)) return $"[Giữ E] Cạy {doorName} (RẤT ỒN!)";
            return $"[Khóa] {doorName} — cần Chìa Khóa Phòng Két hoặc Xà Beng / Rìu";
        }

        public override bool CanInteract(PlayerController p) => !IsOpen && (HasKey() || (allowCrowbarBreach && HasCrowbar(p)));

        public override float GetHoldDuration(PlayerController p) => HasKey() ? 0.6f : breachTime;

        public override void OnHoldStart(PlayerController p)
        {
            if (!HasKey())
            {
                AudioSynth.Play("clang", 0.6f);
                NoiseSystem.Emit(transform.position, 14f, p.gameObject, true);
            }
        }

        public override void Interact(PlayerController p)
        {
            if (IsOpen) return;
            bool usedKey = HasKey();
            IsOpen = true;
            if (_obstacle != null) _obstacle.enabled = false;
            AudioSynth.Play("door", 0.8f);
            if (!usedKey)
            {
                AudioSynth.Play("clang", 0.8f);
                NoiseSystem.Emit(transform.position, 24f, p.gameObject, true);
                TopDownCameraRig.Shake(0.15f, 0.12f);
            }
            GameManager.Instance?.PushToast(usedKey ? $"Đã mở khóa {doorName}!" : $"Đã cạy tung {doorName}! Tiếng ồn vang khắp kho…");
            if (!string.IsNullOrEmpty(questIdOnOpen)) InventorySystem.Instance?.AddQuestProgress(questIdOnOpen, 1);
        }

        public override void ResetForRaid()
        {
            IsOpen = false;
            _openT = 0f;
            if (_obstacle != null) _obstacle.enabled = true;
            if (_panel != null) _panel.localPosition = _closedLocal;
        }

        private void Update()
        {
            if (_panel == null) return;
            float target = IsOpen ? 1f : 0f;
            if (Mathf.Approximately(_openT, target)) return;
            _openT = Mathf.MoveTowards(_openT, target, Time.deltaTime * 1.6f);
            float e = 1f - Mathf.Pow(1f - _openT, 3f);
            _panel.localPosition = _closedLocal + Vector3.right * (slideDistance * e);
        }
    }

    // -----------------------------------------------------------------------------------------
    // POWER GENERATOR — feed it a Fuse or Fuel Can, survive the loud spin-up, power the E4 gate.
    // -----------------------------------------------------------------------------------------
    public class PowerGenerator : MapInteractable
    {
        public enum GenState { Off, SpinningUp, Running }

        public string generatorName = "Máy Phát Điện Trạm Biến Áp";
        public string linkedExtractId = "E4";
        public float spinUpTime = 9f;
        public string questIdOnRun = "q9_power";
        public GenState State { get; private set; } = GenState.Off;
        public float SpinUpProgress => State == GenState.Running ? 1f : (State == GenState.SpinningUp ? 1f - _timer / spinUpTime : 0f);

        private float _timer;
        private float _pulse;
        private Light _statusLight;
        private Renderer[] _lamps;
        private Transform _rotor;
        private Material _lampMat;

        private static readonly string[] FuelIds = { "fuse", "fuel_can", "car_battery" };

        private void Awake()
        {
            _statusLight = GetComponentInChildren<Light>();
            var lamps = new List<Renderer>();
            foreach (var r in GetComponentsInChildren<Renderer>())
                if (r.name.StartsWith("Lamp")) lamps.Add(r);
            _lamps = lamps.ToArray();
            _rotor = transform.Find("Rotor");
            _lampMat = Palette.MakeToyMaterial(Palette.DangerCoral, 0.3f, 0f, Palette.DangerCoral);
            foreach (var r in _lamps) r.sharedMaterial = _lampMat;
            ApplyVisual();
        }

        private string FindFuel()
        {
            var inv = InventorySystem.Instance;
            if (inv == null) return null;
            foreach (var id in FuelIds)
                if (inv.CountInRaidBags(id) > 0) return id;
            return null;
        }

        public override string GetPrompt(PlayerController p)
        {
            switch (State)
            {
                case GenState.SpinningUp: return $"Máy phát đang khởi động… {Mathf.RoundToInt(SpinUpProgress * 100f)}% (giữ vị trí!)";
                case GenState.Running:    return "";
            }
            string fuel = FindFuel();
            if (fuel == null) return $"[{generatorName}] Cần 1 Cầu Chì Cao Áp / Can Xăng 5L / Ắc Quy 12V";
            ItemDef def = ItemCatalog.Get(fuel);
            return $"[Giữ E] Lắp {(def != null ? def.displayName : fuel)} & khởi động {generatorName}";
        }

        public override bool CanInteract(PlayerController p) => State == GenState.Off && FindFuel() != null;
        public override float GetHoldDuration(PlayerController p) => 2.2f;

        public override void Interact(PlayerController p)
        {
            string fuel = FindFuel();
            if (State != GenState.Off || fuel == null) return;
            if (!InventorySystem.Instance.ConsumeFromRaidBags(fuel, 1)) return;
            State = GenState.SpinningUp;
            _timer = spinUpTime;
            _pulse = 0f;
            AudioSynth.Play("engine", 0.8f);
            GameManager.Instance?.PushToast("Máy phát đang khởi động — tiếng máy sẽ thu hút kẻ địch xung quanh!");
            ApplyVisual();
        }

        private void Update()
        {
            if (_rotor != null && State != GenState.Off)
                _rotor.Rotate(Vector3.up, (State == GenState.Running ? 540f : 220f) * Time.deltaTime, Space.Self);

            if (State != GenState.SpinningUp) return;
            _timer -= Time.deltaTime;
            _pulse -= Time.deltaTime;
            if (_pulse <= 0f)
            {
                _pulse = 2f;
                AudioSynth.Play("engine", 0.45f, 0.1f);
                NoiseSystem.Emit(transform.position, 20f, PlayerController.Instance != null ? PlayerController.Instance.gameObject : gameObject, true);
            }
            if (_statusLight != null) _statusLight.intensity = 6f + Mathf.PingPong(Time.time * 18f, 6f);

            if (_timer <= 0f)
            {
                State = GenState.Running;
                ApplyVisual();
                AudioSynth.Play("rare", 0.8f);
                foreach (var ez in ExtractZone.All)
                    if (ez != null && ez.extractId == linkedExtractId) ez.SetPowered(true);
                GameManager.Instance?.PushToast($"⚡ Có điện! Cổng {linkedExtractId} (Bãi Container) đã mở — xem Bản đồ [M]");
                if (!string.IsNullOrEmpty(questIdOnRun)) InventorySystem.Instance?.AddQuestProgress(questIdOnRun, 1);
            }
        }

        private void ApplyVisual()
        {
            Color c = State == GenState.Running ? Palette.ExtractGreen : (State == GenState.SpinningUp ? Palette.LanternAmber : Palette.DangerCoral);
            if (_lampMat != null)
            {
                _lampMat.color = c;
                if (_lampMat.HasProperty("_BaseColor")) _lampMat.SetColor("_BaseColor", c);
                if (_lampMat.HasProperty("_EmissionColor")) _lampMat.SetColor("_EmissionColor", c * 1.6f);
            }
            if (_statusLight != null)
            {
                _statusLight.color = c;
                _statusLight.intensity = State == GenState.Off ? 3f : 9f;
            }
        }

        public override void ResetForRaid()
        {
            State = GenState.Off;
            _timer = 0f;
            ApplyVisual();
        }
    }

    // -----------------------------------------------------------------------------------------
    // BUNKER BLAST DOOR — the only way from the safe bunker into the raid. Locked from outside.
    // -----------------------------------------------------------------------------------------
    public class BunkerGate : MapInteractable
    {
        public override string GetPrompt(PlayerController p)
        {
            var gm = GameManager.Instance;
            if (gm == null) return "";
            return gm.InBunker
                ? "[E] Mở Cửa Hầm — XUẤT KÍCH Khu Chợ Cũ"
                : "[Cửa Hầm khóa từ bên trong] Hãy rút lui qua E1–E4 (xem Bản đồ [M])";
        }

        public override bool CanInteract(PlayerController p) => GameManager.Instance != null && GameManager.Instance.InBunker;

        public override void Interact(PlayerController p)
        {
            AudioSynth.Play("door", 0.85f);
            GameManager.Instance?.RedeployToRaid();
        }
    }

    // -----------------------------------------------------------------------------------------
    // AIRDROP DIRECTOR — one military supply drop per raid, announced map-wide, loud on landing.
    // -----------------------------------------------------------------------------------------
    public class AirdropDirector : MonoBehaviour
    {
        public static AirdropDirector Instance { get; private set; }

        public Vector2 dropWindowSeconds = new Vector2(150f, 330f);
        public float fallSpeed = 3.6f;
        public float dropHeight = 36f;

        public bool HasDrop => _root != null;
        public bool Landed { get; private set; }
        public bool Looted => _crate != null && _crate.IsEmpty;
        public Vector3 DropPosition { get; private set; }
        public float TimeUntilDrop => _timeUntilDrop;
        public bool Scheduled => _scheduled;

        private float _timeUntilDrop;
        private bool _scheduled;
        private GameObject _root;
        private Transform _cargo;
        private Transform _chute;
        private Light _flare;
        private LootCrate _crate;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
        }

        public void ScheduleForNewRaid()
        {
            if (_root != null) Destroy(_root);
            _root = null;
            _crate = null;
            Landed = false;
            _scheduled = true;
            _timeUntilDrop = Random.Range(dropWindowSeconds.x, dropWindowSeconds.y);
        }

        public void CancelDrop()
        {
            _scheduled = false;
            if (_root != null) Destroy(_root);
            _root = null;
            _crate = null;
            Landed = false;
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.InBunker || gm.phase != GamePhase.Playing) return;

            if (_scheduled && _root == null)
            {
                _timeUntilDrop -= Time.deltaTime;
                if (_timeUntilDrop <= 0f) SpawnDrop();
                return;
            }

            if (_root == null) return;

            if (!Landed && _cargo != null)
            {
                Vector3 p = _cargo.position;
                p.y = Mathf.Max(0.6f, p.y - fallSpeed * Time.deltaTime);
                _cargo.position = p;
                _cargo.rotation = Quaternion.Euler(Mathf.Sin(Time.time * 1.7f) * 6f, Time.time * 12f, Mathf.Cos(Time.time * 1.3f) * 6f);
                if (p.y <= 0.6f) Land();
            }

            if (_flare != null)
                _flare.intensity = (Looted ? 2f : 10f) + Mathf.PingPong(Time.time * 22f, 6f);
        }

        private void SpawnDrop()
        {
            _scheduled = false;
            Vector3[] spots = HemChoCuLayout.AirdropSpots;
            DropPosition = spots[Random.Range(0, spots.Length)];
            MapZoneDef zone = HemChoCuLayout.GetZoneAt(DropPosition);

            _root = new GameObject("Airdrop_SupplyDrop");
            _root.AddComponent<RaidSpawned>();
            _root.transform.position = DropPosition;

            // Landing marker ring + red flare light
            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "LandingMarker";
            Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(_root.transform, false);
            ring.transform.localPosition = new Vector3(0f, 0.03f, 0f);
            ring.transform.localScale = new Vector3(5f, 0.02f, 5f);
            ring.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(Palette.DangerCoral, 0.2f, 0f, Palette.DangerCoral * 0.8f);

            var flareGo = new GameObject("RedFlare");
            flareGo.transform.SetParent(_root.transform, false);
            flareGo.transform.localPosition = new Vector3(1.8f, 1.2f, 1.8f);
            _flare = flareGo.AddComponent<Light>();
            _flare.type = LightType.Point;
            _flare.color = Palette.DangerCoral;
            _flare.range = 14f;
            _flare.intensity = 10f;

            var smoke = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            smoke.name = "FlareSmokeColumn";
            Destroy(smoke.GetComponent<Collider>());
            smoke.transform.SetParent(_root.transform, false);
            smoke.transform.localPosition = new Vector3(1.8f, 5f, 1.8f);
            smoke.transform.localScale = new Vector3(0.7f, 5f, 0.7f);
            smoke.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(Palette.DangerCoral, 0.1f, 0f, Palette.DangerCoral * 0.55f);

            // Falling cargo + parachute
            _cargo = new GameObject("Cargo").transform;
            _cargo.SetParent(_root.transform, false);
            _cargo.position = DropPosition + Vector3.up * dropHeight;

            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = "CrateBody";
            Destroy(box.GetComponent<Collider>());
            box.transform.SetParent(_cargo, false);
            box.transform.localScale = new Vector3(1.6f, 1.2f, 1.6f);
            box.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(Palette.GearOlive, 0.32f, 0.3f);

            var band = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(band.GetComponent<Collider>());
            band.transform.SetParent(_cargo, false);
            band.transform.localScale = new Vector3(1.66f, 0.2f, 1.66f);
            band.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(Palette.BossGold, 0.4f, 0.4f, Palette.BossGold * 0.3f);

            _chute = new GameObject("Parachute").transform;
            _chute.SetParent(_cargo, false);
            _chute.localPosition = new Vector3(0f, 4.2f, 0f);
            var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(canopy.GetComponent<Collider>());
            canopy.transform.SetParent(_chute, false);
            canopy.transform.localScale = new Vector3(5.2f, 1.6f, 5.2f);
            canopy.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(Palette.PropAwningWarm, 0.2f, 0f);
            Material cordMat = Palette.MakeToyMaterial(Palette.HeroCream, 0.2f, 0f);
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
                var cord = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(cord.GetComponent<Collider>());
                cord.transform.SetParent(_chute, false);
                Vector3 top = new Vector3(Mathf.Cos(a) * 2.2f, 0f, Mathf.Sin(a) * 2.2f);
                Vector3 bottom = new Vector3(Mathf.Cos(a) * 0.7f, -3.6f, Mathf.Sin(a) * 0.7f);
                cord.transform.localPosition = (top + bottom) * 0.5f;
                cord.transform.localRotation = Quaternion.FromToRotation(Vector3.up, top - bottom);
                cord.transform.localScale = new Vector3(0.05f, (top - bottom).magnitude, 0.05f);
                cord.GetComponent<Renderer>().sharedMaterial = cordMat;
            }

            AudioSynth.Play("plane", 0.85f);
            GameManager.Instance?.PushToast($"✈ THÙNG TIẾP TẾ đang thả xuống khu {zone.name}! (Pháo sáng đỏ trên Bản đồ [M])");
        }

        private void Land()
        {
            Landed = true;
            if (_chute != null) Destroy(_chute.gameObject);
            _cargo.rotation = Quaternion.identity;
            _cargo.position = new Vector3(DropPosition.x, 0f, DropPosition.z);

            // Re-parent visuals under a collider root so LootCrate's squash-on-open works nicely
            var body = _cargo.Find("CrateBody");
            if (body != null) body.localPosition = new Vector3(0f, 0.6f, 0f);
            foreach (Transform child in _cargo)
                if (child != body && child.name != "Parachute") child.localPosition = new Vector3(0f, 0.75f, 0f);

            var col = _cargo.gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.6f, 0f);
            col.size = new Vector3(1.6f, 1.2f, 1.6f);
            _crate = _cargo.gameObject.AddComponent<LootCrate>();
            _crate.crateName = "Thùng Tiếp Tế Quân Sự";
            _crate.lootPool = "airdrop";
            _crate.lootCount = 4;
            string[] jackpots = { "drop_m4a1", "drop_svd", "drop_scope", "adrenaline", "surv12" };
            _crate.guaranteedItemId = jackpots[Random.Range(0, jackpots.Length)];
            _crate.questIdOnOpen = "q11_airdrop";

            AudioSynth.Play("boom", 0.55f);
            TopDownCameraRig.Shake(0.2f, 0.15f);
            HitSpark.Spawn(_cargo.position + Vector3.up * 0.3f, Palette.HeroCream, 12);
            NoiseSystem.Emit(DropPosition, 38f, gameObject, true);
            GameManager.Instance?.PushToast("Thùng tiếp tế đã chạm đất — kẻ địch gần đó cũng nghe thấy!");
        }
    }
}
