using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Sheet-metal cat on a spring in the bunker's shooting range. It rocks when hit, falls over once it has taken as
    /// much as the enemy it stands for, and gets up again. The HUD adds up each burst, to compare guns.
    /// </summary>
    public class PracticeTarget : MonoBehaviour, IDamageable
    {
        public static readonly List<PracticeTarget> All = new List<PracticeTarget>();

        [Tooltip("Damage until it falls, like the health of an enemy")]
        public float toughness = 65f;
        public int armorTier;

        private const float LyingSeconds = 1.5f, LyingAngle = 84f, BurstGap = 2.2f, SameShot = 0.035f;

        private float _left, _angle, _speed, _lying, _pending, _pendingFor, _started, _last = -99f;
        private bool _blocked;
        private int _shot, _countedShot = -1;
        private Quaternion _rest;
        private Collider _body;

        public float BurstDamage { get; private set; }
        public int BurstShots { get; private set; }
        /// <summary>What got through the plate with the latest shot, all its pellets together.</summary>
        public float LastShotDamage { get; private set; }
        public bool LastShotBlocked => _blocked;
        /// <summary>From the first shot to the last one.</summary>
        public float BurstSeconds => _last - _started;
        public bool BurstOnShow => BurstShots > 0 && Time.time - _last < BurstGap;
        public float Health => Mathf.Clamp01(_left / toughness);
        public bool IsAlive => _lying <= 0f;

        private void Awake()
        {
            _rest = transform.localRotation;
            _body = GetComponent<Collider>();
        }

        private void OnEnable()
        {
            All.Add(this);
            All.Sort((a, b) => a.armorTier - b.armorTier); // the boards above them stack in this order
            _left = toughness;
            _angle = _speed = _lying = _pending = _pendingFor = 0f;
            BurstShots = 0;
            _body.enabled = true;
            transform.localRotation = _rest;
        }

        private void OnDisable() => All.Remove(this);

        public void TakeDamage(float amount, int armorPen, Vector3 hitPoint, Vector3 pushDir, float knockback, GameObject attacker)
        {
            if (!IsAlive || amount <= 0f) return;
            int shot = DamageSource.Current.shot;
            if (shot == 0) shot = -1 - Time.frameCount; // every blow and every blast is one of its own
            if (_pending > 0f && shot != _shot) CountShot(); // the next bullet of a fast gun, or a slow frame
            if (!IsAlive) return;
            _shot = shot;
            bool stopped = armorPen < armorTier; // the same rule as for enemies
            float dealt = amount * (stopped ? 0.6f : 1f);
            if (_pending <= 0f)
            {
                _pendingFor = SameShot;
                AudioSynth.PlayAt("clang", transform.position, 0.22f, 0.18f);
            }
            _pending += dealt;
            _blocked = stopped;
            float side = Vector3.Dot(pushDir, transform.parent != null ? transform.parent.rotation * _rest * Vector3.forward : _rest * Vector3.forward) < -0.1f ? -1f : 1f;
            _speed += side * Mathf.Clamp(35f + dealt * 3.2f, 0f, 260f);
            if (pushDir.sqrMagnitude > 0.01f && (hitPoint - transform.position).y > 0.4f)
                Fx.SparkFan(hitPoint, -pushDir, Palette.LanternAmber, 3, 5f);
        }

        /// <summary>Pellets and ricochets of one shot count together, so a shotgun shows one number.</summary>
        private void CountShot()
        {
            if (Time.time - _last > BurstGap || BurstShots == 0)
            {
                BurstDamage = 0f;
                BurstShots = 0;
                _started = Time.time;
            }
            _last = Time.time;
            BurstDamage += _pending;
            bool next = _shot != _countedShot || BurstShots == 0; // late pellets of a shell already counted
            if (next) BurstShots++;
            LastShotDamage = next ? _pending : LastShotDamage + _pending;
            _countedShot = _shot;
            FloatingCombatText.Spawn(transform.position, Mathf.Max(1, Mathf.RoundToInt(_pending)).ToString(), _blocked ? Palette.ArmorBlue : _pending >= 55f ? Palette.UiAccent : Palette.HeroCream, 0.65f);
            _left -= _pending;
            _pending = 0f;
            if (_left > 0f) return;
            _lying = LyingSeconds;
            _body.enabled = false;
            AudioSynth.PlayAt("melee_hit", transform.position, 0.5f, 0.1f);
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.04f);
            if (_pending > 0f && (_pendingFor -= Time.deltaTime) <= 0f) CountShot();

            if (_lying > 0f && (_lying -= Time.deltaTime) <= 0f)
            {
                _left = toughness;
                _body.enabled = true;
            }
            float goal = _lying > 0f ? LyingAngle : 0f;
            _speed += ((goal - _angle) * 190f - _speed * (_lying > 0f ? 17f : 8f)) * dt;
            _angle += _speed * dt;
            if (_angle > LyingAngle) { _angle = LyingAngle; _speed = 0f; }
            if (_angle < -24f) { _angle = -24f; _speed = Mathf.Abs(_speed) * 0.3f; }
            transform.localRotation = _rest * Quaternion.Euler(_angle, 0f, 0f);
        }
    }
}
