using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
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

        /// <summary>Crates that landed before the one on its way now.</summary>
        public readonly List<LootCrate> Earlier = new List<LootCrate>();
        private Vector3? _calledTo;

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
            Earlier.Clear();
            _calledTo = null;
            Landed = false;
            _scheduled = true;
            _timeUntilDrop = Random.Range(dropWindowSeconds.x, dropWindowSeconds.y);
        }

        public void CancelDrop()
        {
            _scheduled = false;
            _calledTo = null;
            Earlier.Clear();
            if (_root != null) Destroy(_root);
            _root = null;
            _crate = null;
            Landed = false;
        }

        /// <summary>The tower calls a plane: one more drop, at the spot nearest to it.</summary>
        public void CallNear(Vector3 tower) => _calledTo = tower;

        /// <summary>A crate on the ground makes room for the next one. It stays where it is.</summary>
        private bool ReadyForNext()
        {
            if (_root == null) return true;
            if (!Landed) return false;
            if (!Looted) Earlier.Add(_crate);
            _root = null;
            _flare = null;
            _crate = null;
            Landed = false;
            return true;
        }

        private Vector3 SpotNear(Vector3 tower)
        {
            Vector3 best = default;
            float bestD = float.MaxValue;
            foreach (Vector3 s in RaidMaps.Here.airdropSpots)
            {
                float d = (s - tower).sqrMagnitude;
                if (d >= bestD || Earlier.Exists(c => c != null && (c.transform.position - s).sqrMagnitude < 16f)) continue;
                bestD = d;
                best = s;
            }
            return best;
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.InBunker || gm.phase != GamePhase.Playing) return;

            if (_scheduled) _timeUntilDrop -= Time.deltaTime;
            if (_calledTo is Vector3 tower)
            {
                if (ReadyForNext())
                {
                    _calledTo = null;
                    SpawnDrop(SpotNear(tower));
                    return;
                }
            }
            else if (_scheduled && _timeUntilDrop <= 0f && ReadyForNext())
            {
                _scheduled = false;
                Vector3[] spots = System.Array.FindAll(RaidMaps.Here.airdropSpots, s => !Earlier.Exists(c => c != null && (c.transform.position - s).sqrMagnitude < 16f));
                if (spots.Length > 0) SpawnDrop(spots[Random.Range(0, spots.Length)]);
                return;
            }

            if (_root == null) return;

            if (!Landed && _cargo != null)
            {
                Vector3 p = _cargo.position;
                p.y = Mathf.Max(DropPosition.y + 0.6f, p.y - fallSpeed * Time.deltaTime);
                _cargo.position = p;
                _cargo.rotation = Quaternion.Euler(Mathf.Sin(Time.time * 1.7f) * 6f, Time.time * 12f, Mathf.Cos(Time.time * 1.3f) * 6f);
                if (p.y <= DropPosition.y + 0.6f) Land();
            }

            if (_flare != null)
                _flare.intensity = (Looted ? 2f : 10f) + Mathf.PingPong(Time.time * 22f, 6f);
        }

        private void SpawnDrop(Vector3 spot)
        {
            DropPosition = spot;
            MapZoneDef zone = RaidMaps.Here.GetZoneAt(DropPosition);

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

            AudioSynth.PlayAt("plane", DropPosition, 0.85f);
            GameManager.Instance?.PushToast($"★ THÙNG TIẾP TẾ đang thả xuống khu {zone.name}! (Pháo sáng đỏ trên Bản đồ [M])");
        }

        private void Land()
        {
            Landed = true;
            if (_chute != null) Destroy(_chute.gameObject);
            _cargo.rotation = Quaternion.identity;
            _cargo.position = DropPosition;

            // Re-parent visuals under a collider root so LootCrate's squash-on-open works nicely
            var body = _cargo.Find("CrateBody");
            if (body != null) body.localPosition = new Vector3(0f, 0.6f, 0f);
            foreach (Transform child in _cargo)
                if (child != body && child.name != "Parachute") child.localPosition = new Vector3(0f, 0.75f, 0f);

            var col = _cargo.gameObject.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.6f, 0f);
            col.size = new Vector3(1.6f, 1.2f, 1.6f);
            var obs = _cargo.gameObject.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.center = col.center;
            obs.size = col.size;
            obs.carving = true;
            _crate = _cargo.gameObject.AddComponent<LootCrate>();
            _crate.crateName = "Thùng Tiếp Tế Quân Sự";
            _crate.lootPool = "airdrop";
            _crate.lootCount = 4;
            string[] jackpots = { "drop_m4a1", "drop_svd", "drop_scope", "adrenaline", "surv12" };
            _crate.guaranteedItemId = jackpots[Random.Range(0, jackpots.Length)];
            _crate.questIdOnOpen = "q11_airdrop";

            AudioSynth.PlayAt("boom", DropPosition, 0.55f);
            TopDownCameraRig.Shake(0.2f, 0.15f);
            HitSpark.Spawn(_cargo.position + Vector3.up * 0.3f, Palette.HeroCream, 12);
            NoiseSystem.Emit(DropPosition, 38f, gameObject, true);
            GameManager.Instance?.PushToast("Thùng tiếp tế đã chạm đất — kẻ địch gần đó cũng nghe thấy!");
        }
    }
}
