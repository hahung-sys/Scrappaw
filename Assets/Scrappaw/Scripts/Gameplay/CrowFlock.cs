using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Crows on a dead tree. Steps, shots and anything else that is loud enough makes them fly up with a racket: enemies
    /// come to look when it was the cat, and the cat learns where somebody is running when it was not. A crouching cat
    /// makes no sound and leaves them sitting. It takes them minutes to come back.
    /// </summary>
    public class CrowFlock : MonoBehaviour
    {
        public const float NoiseRadius = 26f;
        private const float Ear = 1.2f, MaxReach = 15f, RunnerNear = 4.6f, Rest = 170f, BackFrom = 26f, FlyTime = 4.2f, TellFrom = 14f, TellTo = 85f, AlarmTime = 9f;

        public static readonly List<CrowFlock> All = new List<CrowFlock>();
        private static bool _cawing; // their own noise does not scare the next tree

        [Tooltip("Each sits with its feet on the branch; the first two children are its wings")]
        public Transform[] crows;

        public bool IsPerched { get; private set; } = true;
        /// <summary>Somebody else than the cat scared them, not long ago.</summary>
        public bool TellsOfEnemy => _alarm > 0f;

        private Vector3[] _seat, _way;
        private Quaternion[] _turn;
        private float _air, _away, _alarm, _look;
        private bool _landing;

        private void Awake()
        {
            int n = crows.Length;
            _seat = new Vector3[n];
            _way = new Vector3[n];
            _turn = new Quaternion[n];
            for (int i = 0; i < n; i++)
            {
                _seat[i] = crows[i].localPosition;
                _turn[i] = crows[i].localRotation;
            }
            Sit();
        }

        private void OnEnable()
        {
            All.Add(this);
            NoiseSystem.OnNoiseEmitted += OnNoise;
        }

        private void OnDisable()
        {
            All.Remove(this);
            NoiseSystem.OnNoiseEmitted -= OnNoise;
        }

        public static void ResetAll()
        {
            foreach (CrowFlock flock in All) flock.Sit();
        }

        private void Sit()
        {
            IsPerched = true;
            _landing = false;
            _air = _away = _alarm = 0f;
            for (int i = 0; i < crows.Length; i++)
            {
                crows[i].gameObject.SetActive(true);
                crows[i].localPosition = _seat[i];
                crows[i].localRotation = _turn[i];
                Fold(crows[i]);
            }
        }

        private static bool Raiding => GameManager.Instance != null && GameManager.Instance.IsRaidActive;

        private static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        private void OnNoise(Vector3 pos, float radius, GameObject source)
        {
            if (!IsPerched || _cawing || source == null || !Raiding) return;
            if (Flat(pos, transform.position) <= Mathf.Min(radius, MaxReach) + Ear) FlyUp(source);
        }

        private void FlyUp(GameObject who)
        {
            IsPerched = false;
            _landing = false;
            _air = 0f;
            _away = Rest;
            Vector3 from = transform.InverseTransformPoint(who.transform.position);
            for (int i = 0; i < crows.Length; i++)
            {
                // All to the side away from whoever came, fanned out
                Vector3 out_ = new Vector3(_seat[i].x - from.x, 0f, _seat[i].z - from.z).normalized;
                _way[i] = Quaternion.Euler(0f, (i * 53 % 90) - 45f, 0f) * out_ * (6.4f + i * 37 % 5 * 0.5f) + Vector3.up * (2.6f + i * 29 % 4 * 0.4f);
            }
            AudioSynth.PlayAt("crows", transform.position, 0.95f);
            bool enemy = EnemyAI.IsEnemyObject(who);
            _cawing = true;
            NoiseSystem.Emit(transform.position, NoiseRadius, who);
            _cawing = false;
            Fx.Bits(transform.position + Vector3.up * 3.4f, Palette.BossBlack, 7, 3.2f, 0.12f);
            if (!enemy) return;
            _alarm = AlarmTime;
            var p = PlayerController.Instance;
            float d = p != null ? Flat(p.transform.position, transform.position) : 0f;
            if (d > TellFrom && d < TellTo) GameManager.Instance.PushToast($"Quạ bay lên ở phía {Side(transform.position - p.transform.position)}, có kẻ đang chạy ở đó!");
        }

        private static readonly string[] Sides = { "bắc", "đông bắc", "đông", "đông nam", "nam", "tây nam", "tây", "tây bắc" };
        private static string Side(Vector3 way) => Sides[Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 360f) / 45f) % 8];

        private void Update()
        {
            if (_alarm > 0f) _alarm -= Time.deltaTime;
            var p = PlayerController.Instance;
            if (p == null) return;
            float near = Flat(p.transform.position, transform.position);

            if (IsPerched)
            {
                _look -= Time.deltaTime;
                if (_look > 0f) return;
                _look = 0.25f;
                if (near < 45f)
                {
                    int i = Random.Range(0, crows.Length * 5); // one of them turns its head now and then
                    if (i < crows.Length) crows[i].localRotation = _turn[i] * Quaternion.Euler(0f, Random.Range(-35f, 35f), 0f);
                }
                if (!Raiding) return;
                foreach (EnemyAI e in EnemyAI.ActiveEnemies)
                    if (e != null && e.IsAlive && e.IsRunning && Flat(e.transform.position, transform.position) < RunnerNear) { FlyUp(e.gameObject); return; }
                return;
            }

            if (_air < FlyTime)
            {
                _air += Time.deltaTime;
                for (int i = 0; i < crows.Length; i++) Fly(i, _landing ? FlyTime - _air : _air, _landing);
                if (_air < FlyTime) return;
                if (_landing) { Sit(); return; }
                foreach (Transform crow in crows) crow.gameObject.SetActive(false);
            }
            _away -= Time.deltaTime;
            if (_away > 0f || near < BackFrom || _alarm > 0f) return;
            _landing = true;
            _air = 0f;
            foreach (Transform crow in crows) crow.gameObject.SetActive(true);
        }

        private void Fly(int i, float t, bool back)
        {
            t = Mathf.Max(0f, t - i * 0.06f);
            Vector3 way = _way[i];
            float rush = t * t / (t + 0.5f); // a heavy start
            crows[i].localPosition = _seat[i] + way * rush;
            Vector3 flat = new Vector3(way.x, 0f, way.z) * (back ? 1f : -1f); // the beak points to -Z
            crows[i].localRotation = Quaternion.Slerp(_turn[i], Quaternion.LookRotation(flat), t * 4f);
            float beat = Mathf.Sin((t + i * 0.13f) * 26f) * 48f;
            Transform left = crows[i].GetChild(0), right = crows[i].GetChild(1);
            right.localScale = Vector3.one;
            left.localScale = new Vector3(-1f, 1f, 1f);
            right.localRotation = Quaternion.Euler(0f, 0f, beat);
            left.localRotation = Quaternion.Euler(0f, 0f, -beat);
        }

        private static void Fold(Transform crow)
        {
            for (int s = 0; s < 2; s++)
            {
                Transform wing = crow.GetChild(s);
                wing.localScale = new Vector3(s == 0 ? -0.62f : 0.62f, 1f, 1f);
                wing.localRotation = Quaternion.Euler(0f, s == 0 ? -62f : 62f, s == 0 ? 58f : -58f); // along the flank
            }
        }
    }
}
