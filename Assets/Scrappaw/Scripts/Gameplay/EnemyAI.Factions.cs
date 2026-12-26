using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    // Bandits and beasts that fight each other, and the marksman's hounds. Whoever has nothing against anybody but the
    // cat never comes through here.
    public partial class EnemyAI
    {
        [Tooltip("Fights those of another side who do so too: bandits, beasts and the recovery squad")]
        public bool feuds;
        [Tooltip("Hounds stay with the marksman of the same number")]
        public int pack;

        private const float FeudSight = 15f, FeudLost = 20f, FeudAwake = 60f, CatNear = 9f, Grudge = 6f;
        private const float LeashLength = 26f, HeelTime = 4f;

        private EnemyAI _foe, _master;
        private float _foeLook, _bite, _heel;
        private float _byPlayer; // damage taken from the cat
        private float _hurtByCat = -99f;

        private bool IsBeast => archetype == EnemyArchetype.Feral;
        private bool IsDog => IsBeast || archetype == EnemyArchetype.Hound;
        public EnemyAI Foe => _foe;

        /// <summary>Those two hurt each other. Bosses take no part, their keys are for the cat alone.</summary>
        public bool IsFoe(EnemyAI other) => other != null && other != this && feuds && other.feuds && !IsBoss && !other.IsBoss && Party != other.Party;

        /// <summary>The cat did a good part of the work, even if somebody else finished it.</summary>
        private bool EarnedByPlayer => _byPlayer >= maxHp / 3f;

        /// <summary>True while it is busy with somebody of the other side. A cat that is near or has hurt it comes first.</summary>
        private bool TickFeud(bool seesPlayer)
        {
            if (!feuds) return false;
            bool cat = (seesPlayer && FlatDistance(_player.position, transform.position) < CatNear) || Time.time - _hurtByCat < Grudge;
            _foeLook -= Time.deltaTime;
            if (_foeLook <= 0f)
            {
                _foeLook = 0.35f;
                if (_foe != null && (!_foe.IsAlive || FlatDistance(_foe.transform.position, transform.position) > FeudLost)) _foe = null;
                if (_foe == null && !cat) _foe = NearestFoe();
            }
            if (cat || _foe == null || !_foe.IsAlive)
            {
                if (state == AiState.Feud) { state = AiState.Patrol; _stateTimer = 0f; _bite = 0f; _burstLeft = 0; }
                if (cat) _foe = null;
                return false;
            }
            if (state != AiState.Feud)
            {
                state = AiState.Feud;
                _reactionTimer = Random.Range(0.3f, 0.7f);
                _bite = 0f;
                _burstLeft = 0;
                _pounce = 0f;
                Sound(IsBeast ? "bark" : "alert", transform.position, 0.45f);
            }
            UpdateIndicator(Palette.HeroGinger, true);
            Vector3 to = _foe.transform.position - transform.position;
            float rise = _foe.FloorY - FloorY;
            to.y = 0f;
            float dist = to.magnitude;
            if (_bite <= 0f && dist > 0.1f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(to), 9f * Time.deltaTime);
            if (_reactionTimer > 0f) { _reactionTimer -= Time.deltaTime; return true; }
            if (IsBeast) Bite(to, dist, rise);
            else if (_gun != null) ShootAt(to, dist, rise);
            return true;
        }

        private EnemyAI NearestFoe()
        {
            // Out of the cat's earshot they leave each other alone, otherwise it would all be over before it came
            if (_player == null || FlatDistance(_player.position, transform.position) > FeudAwake) return null;
            EnemyAI best = null;
            float near = FeudSight;
            foreach (EnemyAI e in ActiveEnemies)
            {
                if (!IsFoe(e) || !e.IsAlive) continue;
                float d = FlatDistance(e.transform.position, transform.position);
                if (d >= near) continue;
                Vector3 eye = transform.position + Vector3.up, at = e.transform.position + Vector3.up;
                if (Physics.Linecast(eye, at, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<EnemyAI>() == null) continue;
                near = d;
                best = e;
            }
            return best;
        }

        private void ShootAt(Vector3 to, float dist, float rise)
        {
            if (_burstLeft > 0) { TickBurst(0f); return; }
            if (dist > _gun.far) MoveToward(_foe.transform.position, moveSpeed * 0.8f);
            else if (dist < _gun.near) MoveToward(transform.position - to.normalized * 4f, moveSpeed * 0.7f);
            if (_fireCooldown <= 0f && dist <= _gun.range) BeginBurst((to.normalized + Vector3.up * (rise / Mathf.Max(1f, dist))).normalized);
        }

        private void Bite(Vector3 to, float dist, float rise)
        {
            if (_bite > 0f)
            {
                _bite -= Time.deltaTime;
                if (_bite < 0.14f && !IsSnared) _cc.Move((_lockedAimDir * 11f + Vector3.down * 9.8f) * Time.deltaTime);
                if (_bite > 0f || dist > ClawReach || Mathf.Abs(rise) > PlayerController.MeleeHeight) return;
                SlashArcFx.Spawn(transform.position, transform.forward, 1.8f, 100f, Palette.LanternAmber);
                Sound("melee_hit", transform.position, 0.45f);
                DamageSource.Deal(new DamageSource(null, false, transform.position), _foe, ClawDamage, 0, _foe.transform.position, to.normalized, 1f, gameObject);
                return;
            }
            if (dist > 1.3f) MoveToward(_foe.transform.position, moveSpeed);
            if (dist > 2.6f || _fireCooldown > 0f) return;
            _fireCooldown = 1.35f;
            _bite = PounceTime;
            _lockedAimDir = to.normalized;
            Sound("growl", transform.position, 0.45f, 0.12f);
        }

        // ---------------------------------------------------------------- hounds
        /// <summary>The marksman this hound belongs to, as long as he lives.</summary>
        private EnemyAI Master
        {
            get
            {
                if (archetype != EnemyArchetype.Hound || pack == 0) return null;
                if (_master == null) _master = ActiveEnemies.Find(e => e != null && e.pack == pack && e.archetype == EnemyArchetype.Marksman && e.IsAlive);
                return _master != null && _master.IsAlive ? _master : null;
            }
        }

        /// <summary>Too far from its master a hound turns back and does not care about the cat for a moment.</summary>
        private bool Heels()
        {
            EnemyAI master = Master;
            if (master == null) return false;
            _heel -= Time.deltaTime;
            if (_heel <= 0f && (state == AiState.Combat || state == AiState.Search) && FlatDistance(transform.position, master.transform.position) > LeashLength)
            {
                _heel = HeelTime;
                state = AiState.Patrol;
                _pounce = 0f;
            }
            return _heel > 0f;
        }

        /// <summary>At its master's side, a little behind.</summary>
        private bool FollowMaster()
        {
            EnemyAI master = Master;
            if (master == null) return false;
            float side = (GetInstanceID() & 1) == 0 ? 1f : -1f;
            foreach (EnemyAI other in ActiveEnemies)
                if (other != this && other != null && other.archetype == EnemyArchetype.Hound && other.pack == pack) { side = GetInstanceID() < other.GetInstanceID() ? 1f : -1f; break; }
            Vector3 spot = master.transform.TransformPoint(new Vector3(side * 1.7f, 0f, -1.1f));
            float d = FlatDistance(transform.position, spot);
            if (d > 0.9f) MoveToward(spot, d > 6f ? moveSpeed * 0.95f : moveSpeed * 0.5f);
            return true;
        }
    }
}
