using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    // Lão Thợ Rèn, master of the scrapyard: no gun, a big hammer and quick feet.
    public partial class EnemyAI
    {
        private static readonly MeleeDef SmithHammer = new MeleeDef
        {
            id = "smith_hammer", displayName = "Búa Tạ", pattern = MeleePattern.HeavySlam, attackCooldown = 0.7f, reach = 2.7f, arcAngle = 120f, heldLength = 1.5f, bladeColor = Palette.PropMetalDark
        };

        private const float SweepReach = 3.1f, SweepHalf = 58f, SweepWarning = 0.65f, SweepDamage = 26f;
        private const float LeapFrom = 4.2f, LeapTo = 8.5f, LeapWarning = 0.95f, LeapTime = 0.3f, LeapRadius = 2.4f, LeapDamage = 34f;

        private bool _leaping;
        private Vector3 _leapSpot;
        private float _leapWait;

        /// <summary>
        /// Runs up and swings around him, or jumps at whoever keeps away. Both are drawn on the ground well before they
        /// hit, and the place does not move any more: a roll or a few steps get out of it.
        /// </summary>
        private void TickBlacksmith(Vector3 toP, float dist)
        {
            float anger = hp < maxHp * 0.4f ? 1.2f : 1f;
            _leapWait -= Time.deltaTime;
            if (_bossWindingUp)
            {
                _bossWindupTimer -= Time.deltaTime;
                _rig.Swing.Charge(SmithHammer, 1f - _bossWindupTimer / (_leaping ? LeapWarning : SweepWarning));
                if (_leaping && _bossWindupTimer < LeapTime && !IsSnared)
                {
                    Vector3 way = _leapSpot - transform.position;
                    way.y = 0f;
                    float left = way.magnitude - 0.9f; // the hammer lands on the spot, not he
                    if (left > 0.05f) _cc.Move((way.normalized * Mathf.Min(left / Mathf.Max(_bossWindupTimer, 0.02f), 26f) + Vector3.down * 9.8f) * Time.deltaTime);
                }
                if (_bossWindupTimer > 0f) return;
                _bossWindingUp = false;
                _fireCooldown = (_leaping ? 1.5f : 1.05f) / anger;
                _swingSide = -_swingSide;
                if (_leaping) _rig.Swing.Begin(SmithHammer, true, 1, LandLeap);
                else _rig.Swing.Begin(SmithHammer, false, _swingSide, LandSweep);
                return;
            }

            if (dist > 1.7f && !_rig.Swing.Busy) MoveToward(_player.position, moveSpeed * anger);
            if (_fireCooldown > 0f || Mathf.Abs(Rise) > PlayerController.MeleeHeight) return;
            if (dist < SweepReach - 0.5f) WindUp(false, toP);
            else if (_leapWait <= 0f && dist > LeapFrom && dist < LeapTo && ClearWay(_player.position)) WindUp(true, toP);
        }

        private void WindUp(bool leap, Vector3 toP)
        {
            _leaping = leap;
            _bossWindingUp = true;
            _bossWindupTimer = leap ? LeapWarning : SweepWarning;
            _lockedAimDir = toP.normalized;
            transform.rotation = Quaternion.LookRotation(_lockedAimDir);
            if (leap)
            {
                _leapWait = 5f;
                _leapSpot = _player.position;
                DangerTelegraphFx.SpawnCircle(_leapSpot, LeapRadius, LeapWarning);
                Sound("growl", transform.position, 0.6f, 0.05f);
            }
            else
            {
                DangerTelegraphFx.SpawnCone(transform.position, _lockedAimDir, SweepReach, SweepHalf, SweepWarning);
                Sound("alert", transform.position, 0.4f, 0.15f);
            }
        }

        /// <summary>No wall or ledge between him and the spot.</summary>
        private bool ClearWay(Vector3 to)
            => NavMesh.SamplePosition(transform.position, out NavMeshHit a, 1.5f, NavMesh.AllAreas) && NavMesh.SamplePosition(to, out NavMeshHit b, 1.5f, NavMesh.AllAreas) && !NavMesh.Raycast(a.position, b.position, out _, NavMesh.AllAreas);

        private void LandSweep()
        {
            Blast.Slam(transform.position + _lockedAimDir * 1.9f);
            if (!CanStrike(out Vector3 toP) || toP.magnitude > SweepReach || Vector3.Angle(_lockedAimDir, toP) > SweepHalf + 6f) return;
            Strike(SweepDamage, toP);
        }

        private void LandLeap()
        {
            Blast.Slam(_leapSpot);
            Blast.Shake(_leapSpot, 0.35f, 0.2f);
            if (!CanStrike(out Vector3 toP)) return;
            Vector3 off = _player.position - _leapSpot;
            off.y = 0f;
            if (off.magnitude <= LeapRadius) Strike(LeapDamage, toP);
        }

        private bool CanStrike(out Vector3 toP)
        {
            toP = _player != null ? _player.position - transform.position : Vector3.zero;
            toP.y = 0f;
            return IsAlive && _player != null && PlayerController.Instance != null && state != AiState.Stunned && Mathf.Abs(Rise) <= PlayerController.MeleeHeight;
        }

        private void Strike(float damage, Vector3 toP)
        {
            PlayerController.Instance.TakeDamage(damage, 2, _player.position, toP.normalized, 7f, gameObject);
            Fx.Impact(_player.position + Vector3.up - toP.normalized * 0.3f, toP.normalized, Palette.DangerCoral, false);
            Sound("melee_hit", transform.position, 0.6f);
        }
    }
}
