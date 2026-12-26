using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// A camera on a wall that turns to and fro. A cat that stays in its light sets off the alarm; a shot puts it out for the raid.
    /// The light on the floor is all it can see: walls and tall furniture cut it off, smoke blinds it.
    /// </summary>
    public class SecurityCamera : MapInteractable, IDamageable
    {
        public const float NoticeTime = 0.9f, SirenTime = 6f, Again = 12f;
        /// <summary>Carries through all rooms of the cellar and not out of it: the map lies much further away.</summary>
        public const float CallRadius = 70f;
        private const float TurnTime = 4.4f, RestTime = 1.3f, ForgetTime = 1.6f, WailTime = 1.5f, ShotHeight = 0.7f;
        private const int Rays = 33;

        public float sweep = 50f;  // degrees to each side of forward
        public float reach = 11f;  // on the floor, from below the camera
        public float half = 20f;   // half the angle of its light
        public Transform head;     // turned by the script

        private static readonly List<SecurityCamera> All = new List<SecurityCamera>();

        public bool IsAlive { get; private set; } = true;
        /// <summary>From 0, nothing seen, to 1, sure of it.</summary>
        public float Notice { get; private set; }
        public bool Ringing => _siren > 0f;
        /// <summary>The cat stood in its light in the last frame.</summary>
        public bool Sees { get; private set; }

        private float _clock, _siren, _wail, _again;
        private int _beeps;
        private Vector3 _seenAt;
        private Quaternion _rest;
        private RaidMapDef _map; // kept, because RaidMaps.Here leaves a little rubbish each time
        private GameObject _cone;
        private Mesh _mesh;
        private Light _light;
        private Material _lens;
        private Color _lensNow;

        private void Awake()
        {
            _map = RaidMaps.Here;
            if (head == null) head = transform;
            _rest = head.localRotation;
            // Rounds fly level at the height of a chest, below the camera: whoever fires at the wall under it means the camera.
            // It stops nobody from walking there.
            var under = gameObject.AddComponent<BoxCollider>();
            float top = transform.position.y - _map.GroundBelow(transform.position);
            under.center = new Vector3(0f, (ShotHeight - top) * 0.5f, 0.85f); // reaches over the desks below it, or they would take every round
            under.size = new Vector3(1.1f, Mathf.Max(0.5f, top - ShotHeight), 2.2f);
            under.excludeLayers = ~0;
            BuildLens();
            BuildCone();
            _clock = TurnTime * 0.5f; // the middle of a turn
            Rest();
        }

        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        private void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
            if (_lens != null) Destroy(_lens);
        }

        // ---------------------------------------------------------------- it is no thing to use, but it is put back like one
        public override string GetPrompt(PlayerController p) => "";
        public override bool CanInteract(PlayerController p) => false;
        public override void Interact(PlayerController p) { }

        public override void ResetForRaid()
        {
            IsAlive = true;
            _clock = TurnTime * 0.5f;
            _again = 0f;
            Rest();
        }

        // ---------------------------------------------------------------- watching
        private void Update()
        {
            if (_siren > 0f || _again > 0f) // the time runs on while the cat has gone up the ladder
            {
                _siren -= Time.deltaTime;
                _again -= Time.deltaTime;
            }
            if (!IsAlive) return;
            var p = PlayerController.Instance;
            var gm = GameManager.Instance;
            if (p == null || gm == null || !_map.Below(p.transform.position) || !gm.IsRaidActive)
            {
                if (_cone.activeSelf) Rest();
                return;
            }
            if (!_cone.activeSelf) _cone.SetActive(true);

            Sees = p.IsAlive && InLight(p);
            Turn();
            if (Sees)
            {
                _seenAt = p.transform.position;
                Notice = Mathf.Min(1f, Notice + Time.deltaTime / NoticeTime);
                if (_siren <= 0f && _again <= 0f)
                {
                    if (_beeps < TownSounds.Beeps.Length && Notice * TownSounds.Beeps.Length > _beeps) AudioSynth.PlayAt(TownSounds.Beeps[_beeps++], head.position, 0.5f, 0f);
                    if (Notice >= 1f) Alarm(p.gameObject);
                }
            }
            else if (Notice > 0f)
            {
                Notice = Mathf.Max(0f, Notice - Time.deltaTime / ForgetTime);
                _beeps = Mathf.Min(_beeps, Mathf.CeilToInt(Notice * TownSounds.Beeps.Length));
            }
            if (_siren > 0f) Wail(p.gameObject);
            else if (_light.enabled) _light.enabled = false;
            DrawLight();
        }

        /// <summary>To and fro with a rest at both ends. It stops as long as it sees something.</summary>
        private void Turn()
        {
            if (!Sees) _clock = Mathf.Repeat(_clock + Time.deltaTime, 2f * (TurnTime + RestTime));
            float t = _clock < TurnTime + RestTime ? Mathf.SmoothStep(-1f, 1f, _clock / TurnTime) : Mathf.SmoothStep(1f, -1f, (_clock - TurnTime - RestTime) / TurnTime);
            head.localRotation = _rest * Quaternion.Euler(0f, t * sweep, 0f);
        }

        /// <summary>Where a cat is caught: half its height, lower when it ducks.</summary>
        private static float Chest(PlayerController p) => p.isCrouching ? 0.6f : 0.9f;

        private bool InLight(PlayerController p)
        {
            Vector3 cat = p.transform.position, way = cat - head.position, look = head.forward;
            way.y = look.y = 0f;
            float far = way.magnitude;
            if (far > reach || Vector3.Angle(look, way) > half) return false;
            if (SmokeCloud.BlocksLine(new Vector3(head.position.x, cat.y, head.position.z), cat)) return false;
            Vector3 chest = new Vector3(cat.x, p.FloorY + Chest(p), cat.z);
            return Clear(head.position, chest) >= 1f;
        }

        private static readonly RaycastHit[] Hits = new RaycastHit[24];

        /// <summary>Share of the way that is free, 1 for all of it. Bodies do not count.</summary>
        private float Clear(Vector3 from, Vector3 to)
        {
            Vector3 way = to - from;
            float length = way.magnitude, first = length;
            int n = Physics.RaycastNonAlloc(from, way / length, Hits, length, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                if (Hits[i].distance >= first || Hits[i].collider is CharacterController || Hits[i].collider.transform.IsChildOf(transform)) continue;
                first = Hits[i].distance;
            }
            return first / length;
        }

        // ---------------------------------------------------------------- alarm
        private void Alarm(GameObject cat)
        {
            _siren = SirenTime;
            _again = Again;
            _wail = 0f;
            _light.enabled = true;
            GameManager.Instance?.PushToast("Còi báo động! Lính K-09 đang tới.");
            Wail(cat);
        }

        /// <summary>Calls the guards again and again to where the cat was last seen.</summary>
        private void Wail(GameObject cat)
        {
            _light.intensity = 30f * (0.35f + 0.65f * Pulse);
            _wail -= Time.deltaTime;
            if (_wail > 0f) return;
            _wail += WailTime;
            if (_siren < WailTime * 0.5f) return;
            AudioSynth.PlayAt("siren", head.position, 0.75f, 0f);
            Fx.Ring(new Vector3(head.position.x, _map.GroundBelow(_seenAt), head.position.z), Fx.Faded(Palette.DangerCoral, 0.5f), 5f, 0.8f);
            NoiseSystem.Emit(_seenAt, CallRadius, cat, false);
        }

        private float Pulse => 0.5f + 0.5f * Mathf.Cos(_siren / WailTime * 2f * Mathf.PI * 2f);

        // ---------------------------------------------------------------- the end of it
        public void TakeDamage(float amount, int armorPen, Vector3 hitPoint, Vector3 pushDir, float knockback, GameObject attacker)
        {
            if (!EnemyAI.IsEnemyObject(attacker)) PutOut(attacker); // the guards know better than to hit it
        }

        /// <summary>A pulse of current puts out every camera it reaches.</summary>
        public static void Shock(Vector3 pos, float radius, GameObject attacker)
        {
            for (int i = 0; i < All.Count; i++)
                if (Vector3.Distance(All[i].head.position, pos) <= radius + 0.45f) All[i].PutOut(attacker);
        }

        private void PutOut(GameObject attacker)
        {
            if (!IsAlive) return;
            IsAlive = false;
            Rest();
            head.localRotation *= Quaternion.Euler(34f, 0f, 9f); // it hangs its head
            Vector3 lens = head.position + head.forward * 0.3f;
            Fx.Glow(lens, Palette.ArmorBlue, 1.5f, 0.12f);
            Fx.Sparks(lens, Palette.LanternAmber, 18, 7f);
            Fx.Bits(lens, Palette.TileAged, 7, 3f, 0.08f);
            Fx.Smoke(lens, Vector3.up * 0.7f, Fx.Faded(Palette.ShadowSlate, 0.45f), 0.8f, 1.6f);
            AudioSynth.PlayAt("glass", head.position, 0.6f, 0.1f);
            AudioSynth.PlayAt("zap", head.position, 0.5f, 0.1f);
            if (attacker != null) NoiseSystem.Emit(transform.position, 6f, attacker, false);
            GameManager.Instance?.PushToast("Camera tắt ngấm, trận này nó không nhìn thấy gì nữa.");
        }

        /// <summary>Nothing seen, nothing lit.</summary>
        private void Rest()
        {
            Sees = false;
            Notice = _siren = 0f;
            _beeps = 0;
            _cone.SetActive(false);
            _light.enabled = false;
            head.localRotation = _rest;
            Tint(IsAlive ? Palette.ArmorBlue : Palette.ManholeVoid);
        }

        // ---------------------------------------------------------------- looks
        private void BuildLens()
        {
            _lens = Palette.MakeToyMaterial(Palette.ManholeVoid, 0.75f, 0f, Color.black);
            // The lens is what glows cold on the housing. The model shares that material with the lamps, so it gets one of its own.
            foreach (Renderer part in head.GetComponentsInChildren<Renderer>(true))
            {
                Material[] all = part.sharedMaterials;
                bool found = false;
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i] == null || !all[i].IsKeywordEnabled("_EMISSION")) continue;
                    Color glows = all[i].GetColor(Emission);
                    if (glows.b <= glows.r) continue;
                    all[i] = _lens;
                    found = true;
                }
                if (found) part.sharedMaterials = all;
            }

            var glow = new GameObject("AlarmLight");
            glow.transform.SetParent(transform, false);
            glow.transform.localPosition = new Vector3(0f, 0.2f, 1f);
            _light = glow.AddComponent<Light>();
            _light.type = LightType.Point;
            _light.color = Palette.DangerCoral;
            _light.range = 15f;
            _light.enabled = false;
        }

        private void Tint(Color c)
        {
            if (c == _lensNow) return;
            _lensNow = c;
            _lens.color = c;
            _lens.SetColor(Emission, c.linear * (IsAlive ? 2.4f : 0f));
        }

        private static readonly int Emission = Shader.PropertyToID("_EmissionColor");

        // The light on the floor: rows from below the camera outwards, each with one corner for every ray
        private static readonly float[] Row = { 0.05f, 0.3f, 0.8f, 1f }, RowShade = { 0.3f, 0.7f, 1f, 0f };
        private readonly Vector3[] _corners = new Vector3[Rays * 4];
        private readonly Color32[] _shades = new Color32[Rays * 4];

        private void BuildCone()
        {
            _cone = new GameObject("CameraLight");
            _cone.transform.SetParent(transform, false);
            _cone.transform.rotation = Quaternion.identity;
            _mesh = new Mesh { name = "CameraLight" };
            _mesh.MarkDynamic();
            var sides = new int[(Rays - 1) * (Row.Length - 1) * 6];
            int n = 0;
            for (int row = 0; row < Row.Length - 1; row++)
                for (int i = 0; i < Rays - 1; i++)
                {
                    int a = row * Rays + i, b = a + Rays;
                    sides[n++] = a; sides[n++] = b; sides[n++] = a + 1;
                    sides[n++] = a + 1; sides[n++] = b; sides[n++] = b + 1;
                }
            _mesh.SetVertices(_corners);
            _mesh.SetColors(_shades);
            _mesh.triangles = sides;
            _mesh.bounds = new Bounds(Vector3.zero, new Vector3(reach * 2f, 4f, reach * 2f));
            _cone.AddComponent<MeshFilter>().sharedMesh = _mesh;
            var r = _cone.AddComponent<MeshRenderer>();
            r.sharedMaterial = Fx.Ribbon;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        }

        private void DrawLight()
        {
            Color c = Ringing ? Palette.DangerCoral : Color.Lerp(Palette.ArmorBlue, Palette.LanternAmber, Mathf.Clamp01(Notice * 2.5f));
            float strength = Ringing ? 0.09f + 0.12f * Pulse : Mathf.Lerp(0.09f, 0.18f, Notice);
            Tint(c);
            c = c.linear; // colours of corners are taken as they are

            Vector3 eye = head.position, foot = new Vector3(eye.x, _map.GroundBelow(transform.position) + 0.09f, eye.z), look = head.forward;
            _cone.transform.position = foot;
            float middle = Mathf.Atan2(look.x, look.z);
            for (int i = 0; i < Rays; i++)
            {
                float t = i / (Rays - 1f) * 2f - 1f, a = middle + t * half * Mathf.Deg2Rad;
                Vector3 way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)), end = foot + way * reach;
                end.y = foot.y + 0.8f;
                float free = Clear(eye, end), soft = Mathf.Clamp01((1f - Mathf.Abs(t)) * 5f);
                for (int row = 0; row < Row.Length; row++)
                {
                    float r = Mathf.Min(Row[row], free);
                    // cut off by a wall it stays bright up to it, at its own end it fades
                    float shade = Row[row] <= free ? RowShade[row] : Mathf.Lerp(1f, 0f, Mathf.InverseLerp(0.8f, 1f, free));
                    _corners[row * Rays + i] = way * (r * reach);
                    c.a = strength * shade * soft;
                    _shades[row * Rays + i] = c;
                }
            }
            _mesh.SetVertices(_corners);
            _mesh.SetColors(_shades);
        }
    }
}
