using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    // Enemies of the forest: real guns with bursts, the wild beast, and the one-eyed hunter.
    public partial class EnemyAI
    {
        [Tooltip("Gun of the catalogue; empty for those who fight as in the market")]
        public string gunId;

        private EnemyGun _gun;
        private int _burstLeft;
        private float _burstTimer, _pounce;
        private Vector3 _burstDir;
        private bool _hunterShotgun;

        private const float PounceTime = 0.36f, ClawReach = 1.95f, ClawDamage = 11f;
        private const float HunterClose = 6.5f;

        private void TakeUpGun(string id)
        {
            gunId = id;
            _gun = EnemyGun.Get(id);
            if (_gun != null && _rig != null && _rig.gunVisual != null) _rig.RefreshLoadoutVisuals(_gun.Model, null, null, null, false);
        }

        /// <summary>True when this enemy fights in one of the ways below.</summary>
        private bool TickForestCombat(Vector3 toP, float dist)
        {
            if (IsDog) { TickFeral(toP, dist); return true; }
            if (TickTownCombat(toP, dist)) return true;
            if (archetype == EnemyArchetype.BossFox) { TickFox(toP, dist); return true; }
            if (archetype == EnemyArchetype.BossHunter) { TickHunter(toP, dist); return true; }
            if (archetype == EnemyArchetype.Blacksmith) { TickBlacksmith(toP, dist); return true; }
            if (_gun == null || IsSniper) return false;

            if (_burstLeft > 0) { TickBurst(0f); return true; }
            if (dist > _gun.far) MoveToward(_player.position, moveSpeed * 0.8f);
            else if (dist < _gun.near) MoveToward(transform.position - toP.normalized * 4f, moveSpeed * 0.55f);
            if (_fireCooldown > 0f || dist > _gun.range) return true;
            BeginBurst(Tilt(toP.normalized, dist - 0.8f));
            return true;
        }

        private void BeginBurst(Vector3 dir)
        {
            _fireCooldown = _gun.cooldown + _gun.burst * _gun.gap;
            _burstLeft = _gun.burst;
            _burstTimer = 0f;
            _burstDir = dir;
            TickBurst(0f);
            _firstShotFired = true;
        }

        /// <param name="follow">Degrees per second the barrel can swing after the player while firing.</param>
        private void TickBurst(float follow)
        {
            if (follow > 0f)
            {
                Vector3 toP = _player.position - transform.position;
                toP.y = 0f;
                _burstDir = Vector3.RotateTowards(_burstDir, Tilt(toP.normalized, toP.magnitude), follow * Mathf.Deg2Rad * Time.deltaTime, 0f);
            }
            _burstTimer -= Time.deltaTime;
            while (_burstLeft > 0 && _burstTimer <= 0f)
            {
                _burstLeft--;
                _burstTimer += _gun.gap;
                float spread = _firstShotFired ? _gun.spread : _gun.spread * 1.85f;
                Vector3 muzzle = transform.position + Vector3.up * 1.05f + _burstDir * 0.85f, dir = Quaternion.Euler(0f, Random.Range(-spread, spread), 0f) * _burstDir;
                for (int i = 0; i < _gun.pellets; i++)
                {
                    float yaw = _gun.pellets > 1 ? Mathf.Lerp(-_gun.cone, _gun.cone, i / (_gun.pellets - 1f)) : 0f;
                    Projectile.Spawn(muzzle, Quaternion.Euler(0f, yaw, 0f) * dir, _gun.speed, _gun.range, _gun.damage, _gun.armorPen, 1f, gameObject, false, IsBoss ? Palette.BossGold : Palette.DangerCoral);
                }
                _rig.TriggerWeaponRecoil(0.8f, 11f);
                Sound(_gun.sound, muzzle, IsBoss ? 0.6f : 0.45f);
            }
        }

        // ---------------------------------------------------------------- wild beast
        /// <summary>Runs up, ducks for a moment with a growl, then leaps: stepping aside in time makes it miss.</summary>
        private void TickFeral(Vector3 toP, float dist)
        {
            if (_pounce > 0f)
            {
                _pounce -= Time.deltaTime;
                if (_pounce < 0.14f && !IsSnared) _cc.Move((_lockedAimDir * 11f + Vector3.down * 9.8f) * Time.deltaTime);
                if (_pounce > 0f) return;
                if (dist > ClawReach || Mathf.Abs(Rise) > PlayerController.MeleeHeight || Vector3.Angle(_lockedAimDir, toP) > 70f) return;
                PlayerController.Instance.TakeDamage(ClawDamage, 0, _player.position, toP.normalized, 3f, gameObject);
                SlashArcFx.Spawn(transform.position, transform.forward, 1.8f, 100f, Palette.LanternAmber);
                Fx.Impact(_player.position + Vector3.up - toP.normalized * 0.3f, toP.normalized, Palette.DangerCoral, false);
                Sound("melee_hit", transform.position, 0.5f);
                return;
            }
            if (dist > 1.3f) MoveToward(_player.position, moveSpeed);
            if (dist > 2.6f || _fireCooldown > 0f || Mathf.Abs(Rise) > PlayerController.MeleeHeight) return;
            _fireCooldown = 1.35f;
            _pounce = PounceTime;
            _lockedAimDir = toP.normalized;
            Sound("growl", transform.position, 0.55f, 0.12f);
        }

        // ---------------------------------------------------------------- one-eyed hunter
        /// <summary>Long bursts from afar, buckshot up close. A cone on the ground announces either.</summary>
        private void TickHunter(Vector3 toP, float dist)
        {
            float anger = hp < maxHp * 0.4f ? 1.25f : 1f;
            if (_bossWindingUp)
            {
                _bossWindupTimer -= Time.deltaTime;
                if (_bossWindupTimer > 0f) return;
                _bossWindingUp = false;
                _firstShotFired = true;
                BeginBurst(_lockedAimDir);
                _fireCooldown /= anger;
                return;
            }
            if (_burstLeft > 0) { TickBurst(_hunterShotgun ? 0f : 24f); return; }

            if (dist > 10f) MoveToward(_player.position, moveSpeed * anger);
            else if (dist > 3f && dist < HunterClose) MoveToward(_player.position, moveSpeed * 0.6f * anger);
            if (_fireCooldown > 0f || dist > 18f) return;

            bool close = dist < HunterClose;
            if (close != _hunterShotgun)
            {
                _hunterShotgun = close;
                TakeUpGun(close ? "gun_m870" : "gun_pkm");
                Sound("reload", transform.position, 0.5f, 0.1f);
            }
            _bossWindingUp = true;
            _bossWindupTimer = close ? 0.7f : 0.8f;
            _lockedAimDir = Tilt(toP.normalized, dist);
            DangerTelegraphFx.SpawnCone(transform.position, toP.normalized, close ? 10f : 18f, close ? 19f : 9f, _bossWindupTimer);
            Sound("alert", transform.position, 0.45f, 0.15f);
        }
    }
}
