using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    // Cáo Chớp, the small boss of the timber yard: no gun, quick as lightning and proud of it.
    public partial class EnemyAI
    {
        private const float DashFrom = 3.4f, DashTo = 10.5f, DashLength = 10f, DashWarning = 0.75f, DashAgain = 0.55f, DashTime = 0.2f, DashWide = 1.15f, DashDamage = 24f;
        private const float ShockFrom = 3f, ShockRadius = 3.5f, ShockWarning = 0.8f, ShockDamage = 20f;

        private bool _shocking, _dashHit, _dashedTwice;
        private Vector3 _dashStart;
        private float _dashSpeed;

        /// <summary>
        /// Dashes along a line that was drawn on the ground before, or lets the coils on its back burst around itself.
        /// Afterwards it has to catch its breath: that is the moment to hit back. Badly hurt it dashes twice.
        /// </summary>
        private void TickFox(Vector3 toP, float dist)
        {
            float anger = hp < maxHp * 0.45f ? 1.25f : 1f;
            if (_pounce > 0f) { Dash(anger); return; }
            if (_bossWindingUp)
            {
                _bossWindupTimer -= Time.deltaTime;
                if (_bossWindupTimer > 0f) return;
                _bossWindingUp = false;
                if (_shocking) Shock(anger);
                else BeginDash();
                return;
            }

            const float near = 4.6f;
            bool level = Mathf.Abs(Rise) <= PlayerController.MeleeHeight;
            if (dist > near || !level) MoveToward(_player.position, moveSpeed * anger);
            if (_fireCooldown > 0f || !level) return;
            if (dist < ShockFrom) Warn(true, toP, ShockWarning);
            else if (dist > DashFrom && dist < DashTo && !IsSnared && ClearWay(_player.position))
            {
                _dashedTwice = false;
                Warn(false, toP, DashWarning);
            }
            else if (dist <= near) MoveToward(_player.position, moveSpeed * 0.7f);
        }

        private void Warn(bool shock, Vector3 toP, float time)
        {
            _shocking = shock;
            _bossWindingUp = true;
            _bossWindupTimer = time;
            _lockedAimDir = toP.normalized;
            transform.rotation = Quaternion.LookRotation(_lockedAimDir);
            if (shock) DangerTelegraphFx.SpawnCircle(transform.position, ShockRadius, time);
            else DangerTelegraphFx.SpawnCone(transform.position, _lockedAimDir, DashLength, 8f, time);
            Sound(shock ? "growl" : "alert", transform.position, 0.5f, 0.15f);
        }

        private void BeginDash()
        {
            // As far as the ground goes: never through a wall or off a ledge
            Vector3 end = transform.position + _lockedAimDir * DashLength;
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit from, 1.5f, NavMesh.AllAreas) && NavMesh.Raycast(from.position, end, out NavMeshHit edge, NavMesh.AllAreas)) end = edge.position;
            _dashStart = transform.position;
            _dashSpeed = IsSnared ? 0f : FlatDistance(_dashStart, end) / DashTime;
            _dashHit = false;
            _pounce = DashTime;
            _fireCooldown = 1.9f; // also when something stops it halfway
            Sound("foxzap", transform.position, 0.8f);
        }

        private void Dash(float anger)
        {
            Vector3 before = transform.position;
            float step = Mathf.Min(Time.deltaTime, _pounce); // not past the end in a slow frame
            _pounce -= Time.deltaTime;
            _cc.Move((_lockedAimDir * _dashSpeed + Vector3.down * 9.8f) * step);
            LightningArc.Spawn(before + Vector3.up * 0.8f, transform.position + Vector3.up * 0.8f, Palette.ArmorBlue, 0.3f, 0.12f, 0.2f);
            if (!_dashHit && NearLine(_player.position, before, transform.position) && CanStrike(out _))
            {
                _dashHit = true;
                Zap(DashDamage, _lockedAimDir);
            }
            if (_pounce > 0f) return;
            Fx.Dust(Blast.Ground(transform.position), 8, 3f, 0.8f, Fx.Faded(Palette.FloorTile, 0.45f));
            Vector3 toP = _player.position - transform.position;
            toP.y = 0f;
            if (anger > 1f && !_dashedTwice && toP.magnitude < DashTo && !IsSnared && ClearWay(_player.position))
            {
                _dashedTwice = true;
                Warn(false, toP, DashAgain);
                return;
            }
            _dashedTwice = false;
            _fireCooldown = 1.9f / anger;
        }

        private static bool NearLine(Vector3 p, Vector3 a, Vector3 b)
        {
            p.y = a.y = b.y = 0f;
            Vector3 ab = b - a;
            float t = ab.sqrMagnitude > 0.001f ? Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            return (p - a - ab * t).sqrMagnitude < DashWide * DashWide;
        }

        private void Shock(float anger)
        {
            _fireCooldown = 1.7f / anger;
            Vector3 middle = transform.position + Vector3.up * 0.9f;
            for (int i = 0; i < 8; i++)
                LightningArc.Spawn(middle, transform.position + Quaternion.Euler(0f, i * 45f, 0f) * new Vector3(0f, 0.15f, ShockRadius), Palette.ArmorBlue, 0.32f, 0.09f, 0.45f);
            Fx.Ring(Blast.Ground(transform.position), Palette.ArmorBlue, ShockRadius, 0.28f);
            Sound("foxzap", transform.position, 0.8f);
            Blast.Shake(transform.position, 0.2f, 0.14f);
            if (CanStrike(out Vector3 toP) && toP.magnitude <= ShockRadius) Zap(ShockDamage, toP.normalized);
        }

        private void Zap(float damage, Vector3 push)
        {
            PlayerController.Instance.TakeDamage(damage, 2, _player.position, push, 5f, gameObject);
            Fx.Impact(_player.position + Vector3.up, push, Palette.ArmorBlue, true);
        }
    }
}
