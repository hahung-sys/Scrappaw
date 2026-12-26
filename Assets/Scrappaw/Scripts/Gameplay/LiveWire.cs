using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// A wet floor with a torn cable in it. The current comes in beats: quiet, a crackle as a warning, then live. One can
    /// run across between two beats, walk around it, or switch it off for good at the main breaker. Enemies go around.
    /// </summary>
    public class LiveWire : MonoBehaviour
    {
        public const float Quiet = 1.9f, Warning = 0.6f, Live = 1.5f;
        public const float Hurt = 16f; // each beat of the current, before the difficulty and the armour
        private const float Beat = 0.5f, Edge = 3f;

        private static readonly List<LiveWire> All = new List<LiveWire>();

        public Vector2 size = Vector2.one; // x, z
        public Light flash;
        /// <summary>Where the sparks jump from: the bare end of the cable.</summary>
        public Vector3 tip = Vector3.up * 0.4f;

        private float _clock, _beat, _spark, _warned;
        private bool _powered = true;
        private NavMeshObstacle _obstacle;

        public bool Powered => _powered;
        /// <summary>The floor bites now.</summary>
        public bool IsLive => _powered && _clock >= Quiet + Warning;

        private void Awake() => _obstacle = GetComponent<NavMeshObstacle>();
        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        public static void SetPower(bool on)
        {
            foreach (LiveWire wire in All)
            {
                wire._powered = on;
                wire._clock = 0f;
                if (wire._obstacle != null) wire._obstacle.enabled = on;
            }
        }

        public bool Reaches(Vector3 p, float margin = 0f)
        {
            Vector3 d = p - transform.position;
            return Mathf.Abs(d.x) < size.x * 0.5f + margin && Mathf.Abs(d.z) < size.y * 0.5f + margin && Mathf.Abs(d.y) < 1.5f;
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            var p = PlayerController.Instance;
            bool raiding = gm != null && gm.IsRaidActive && p != null && p.IsAlive;
            if (!_powered || !raiding)
            {
                if (flash != null) flash.enabled = false;
                return;
            }
            bool was = IsLive;
            _clock += Time.deltaTime;
            if (_clock >= Quiet + Warning + Live) _clock = 0f;
            bool live = IsLive, warning = !live && _clock >= Quiet, near = Reaches(p.transform.position, 16f);
            if (live && !was)
            {
                _beat = 0f;
                if (near) AudioSynth.PlayAt("zap", transform.position, 0.6f, 0.08f);
            }
            if (flash != null)
            {
                flash.enabled = live || warning;
                flash.intensity = live ? 9f + Mathf.PingPong(Time.time * 60f, 7f) : 3f + Mathf.PingPong(Time.time * 24f, 3f);
            }
            if (near) Sparks(live, warning);

            _warned -= Time.deltaTime;
            if (_warned <= 0f && Reaches(p.transform.position, Edge))
            {
                _warned = 25f;
                AudioSynth.Play("alert", 0.3f, 0.1f);
                gm.PushToast("Sàn rò điện! Chạy qua lúc hết tia lửa, hoặc đi vòng.");
            }
            if (!live) return;
            _beat -= Time.deltaTime;
            if (_beat > 0f || !Reaches(p.transform.position)) return;
            _beat = Beat;
            Vector3 at = p.transform.position;
            p.TakeDamage(Hurt, 5, at + Vector3.up * 0.6f, Vector3.zero, 0f, gameObject);
            LightningArc.Spawn(at + Vector3.up * 0.05f, at + Vector3.up * 1.1f, Palette.ArmorBlue, 0.2f, 0.08f, 0.3f);
        }

        private void Sparks(bool live, bool warning)
        {
            _spark -= Time.deltaTime;
            if (_spark > 0f || !(live || warning)) return;
            _spark = live ? 0.09f : 0.2f;
            Vector3 from = transform.TransformPoint(tip);
            Vector3 Spot(float share) => transform.position + new Vector3(Random.Range(-0.5f, 0.5f) * size.x * share, 0.06f, Random.Range(-0.5f, 0.5f) * size.y * share);
            if (!live)
            {
                LightningArc.Spawn(from, from + Random.insideUnitSphere * 0.5f, Palette.ArmorBlue, 0.12f, 0.05f, 0.3f);
                return;
            }
            LightningArc.Spawn(from, Spot(0.7f), Palette.ArmorBlue, 0.16f, 0.07f);
            Vector3 a = Spot(0.95f);
            Vector3 to = a + new Vector3(Random.Range(-1.6f, 1.6f), 0f, Random.Range(-1f, 1f)) - transform.position; // never over the painted edge
            to.x = Mathf.Clamp(to.x, size.x * -0.48f, size.x * 0.48f);
            to.z = Mathf.Clamp(to.z, size.y * -0.48f, size.y * 0.48f);
            LightningArc.Spawn(a, transform.position + to, Palette.ArmorBlue, 0.18f, 0.06f);
        }
    }
}
