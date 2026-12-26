using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Inventory;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    // The town: the fast squad, those behind a shield, the recovery squad of K-09, and four bosses.
    public partial class EnemyAI
    {
        private static readonly MeleeDef ForemanPick = new MeleeDef
        {
            id = "foreman_pick", displayName = "Cuốc Chim", pattern = MeleePattern.HeavySlam, attackCooldown = 0.7f, reach = 2.6f, arcAngle = 110f, heldLength = 1.45f, bladeColor = Palette.PropMetalDark
        };

        // ---------------------------------------------------------------- the three sides
        private enum Side { Bandits, Beasts, Recovery }
        private Side Party => IsBeast ? Side.Beasts : archetype == EnemyArchetype.Recovery ? Side.Recovery : Side.Bandits;

        private bool _angry;
        private int _step;                   // where a boss is in a row of blows
        private float _special;              // until it may use its strongest one again
        private Vector3 _chargeEnd;
        private bool _chargeWall;

        /// <summary>True when this one fights in one of the ways below.</summary>
        private bool TickTownCombat(Vector3 toP, float dist)
        {
            switch (archetype)
            {
                case EnemyArchetype.Speeder: TickSpeeder(toP, dist); return true;
                case EnemyArchetype.Shielder: TickShielder(toP, dist); return true;
                case EnemyArchetype.BossColonel: TickColonel(toP, dist); return true;
                case EnemyArchetype.BossCrackers: TickCrackers(toP, dist); return true;
                case EnemyArchetype.BossForeman: TickForeman(toP, dist); return true;
                case EnemyArchetype.BossBully: TickBully(toP, dist); return true;
                default: return false;
            }
        }

        // ---------------------------------------------------------------- fast squad
        private float _aim;

        /// <summary>Runs around the cat and only stops to shoot: that is when it is easy to hit.</summary>
        private void TickSpeeder(Vector3 toP, float dist)
        {
            if (_burstLeft > 0) { TickBurst(0f); return; }
            if (_aim > 0f)
            {
                _aim -= Time.deltaTime;
                if (_aim > 0f) return;
                BeginBurst(Tilt(toP.normalized, dist - 0.8f));
                if (Random.value < 0.4f) _swingSide = -_swingSide;
                return;
            }
            if (_fireCooldown <= 0f && dist < _gun.range - 2f) { _aim = 0.4f; return; }
            Vector3 around = Quaternion.Euler(0f, _swingSide * 55f, 0f) * -toP.normalized * 7.5f;
            Vector3 spot = _player.position + around;
            if (_hasNav && !NavMesh.SamplePosition(spot, out _, 1.2f, NavMesh.AllAreas)) { _swingSide = -_swingSide; spot = _player.position; }
            MoveToward(spot, moveSpeed);
        }

        // ---------------------------------------------------------------- shields
        private const float ShieldFull = 130f, ShieldHalf = 58f;
        private float _shield;
        private Transform _shieldPart;
        public bool ShieldUp => _shield > 0f;
        /// <summary>Slow to turn behind it, so that walking around pays.</summary>
        private float TurnRate => ShieldUp && state == AiState.Combat ? 1.9f : 9f;

        /// <summary>What is left of a hit once the shield had its part. From the side, from behind and while its bearer is stunned nothing is held back.</summary>
        private float BehindShield(float amount, int armorPen, Vector3 push, Vector3 hitPoint, out bool blocked)
        {
            blocked = false;
            push.y = 0f;
            if (!ShieldUp || state == AiState.Stunned || state == AiState.Catnip || push.sqrMagnitude < 0.01f || Vector3.Angle(transform.forward, -push) > ShieldHalf) return amount;
            blocked = true;
            bool blast = DamageSource.Current.explosive, paw = DamageSource.Current.gun == null && !blast;
            _shield -= amount * (blast || paw ? 1.6f : armorPen >= 3 ? 1.3f : 1f);
            Sound("clang", transform.position, 0.4f);
            Fx.SparkFan(hitPoint, -push.normalized, Palette.LanternAmber, 6, 6f);
            if (_shield <= 0f) BreakShield();
            return blast ? amount * 0.5f : 0f;
        }

        private void BreakShield()
        {
            _shield = 0f;
            if (_shieldPart != null)
            {
                Fx.Bits(_shieldPart.position, Palette.PropMetalDark, 14, 6f, 0.2f);
                Fx.Sparks(_shieldPart.position, Palette.LanternAmber, 14, 8f);
                _shieldPart.gameObject.SetActive(false);
            }
            FloatingCombatText.Spawn(transform.position, "VỠ KHIÊN!", Palette.LanternAmber, 0.9f);
            Sound("slam", transform.position, 0.5f);
            ApplyStun(1.1f);
            moveSpeed = 3.4f;
        }

        private void TickShielder(Vector3 toP, float dist)
        {
            if (_burstLeft > 0) { TickBurst(0f); return; }
            if (dist > (ShieldUp ? 6f : 9f)) MoveToward(_player.position, moveSpeed * 0.85f);
            if (_fireCooldown > 0f || dist > _gun.range || Vector3.Angle(transform.forward, toP) > 24f) return;
            BeginBurst(Tilt(toP.normalized, dist - 0.8f));
        }

        // ---------------------------------------------------------------- Đại Tá Sắt
        /// <summary>Long bursts and, every few seconds, three shells on marked spots. At half his strength the iron comes off: quicker, but softer.</summary>
        private void TickColonel(Vector3 toP, float dist)
        {
            if (!_angry && hp < maxHp * 0.5f)
            {
                _angry = true;
                armorTier = 2;
                TownFoeModels.DropPlates(_rig);
                Fx.Bits(transform.position + Vector3.up * 1.2f, Palette.TurtleMetal, 16, 6f, 0.24f);
                Sound("clang", transform.position, 0.8f);
                FloatingCombatText.Spawn(transform.position, "RƠI GIÁP!", Palette.LanternAmber, 1f);
            }
            float anger = _angry ? 1.25f : 1f;
            _special -= Time.deltaTime;
            if (_bossWindingUp)
            {
                _bossWindupTimer -= Time.deltaTime;
                if (_bossWindupTimer > 0f) return;
                _bossWindingUp = false;
                BeginBurst(_lockedAimDir);
                _fireCooldown /= anger;
                return;
            }
            if (_burstLeft > 0) { TickBurst(20f); return; }
            if (dist > 9f) MoveToward(_player.position, moveSpeed * anger);
            else if (dist < 4.5f) MoveToward(transform.position - toP.normalized * 4f, moveSpeed * 0.7f);
            if (_fireCooldown > 0f) return;
            if (_special <= 0f)
            {
                _special = 8.5f / anger;
                _fireCooldown = 1f;
                Vector3 side = Vector3.Cross(Vector3.up, toP.normalized);
                var volley = new GroundStrike.Volley();
                // Around the cat, with a way out between them
                Shell(_player.position, 1.25f, volley);
                Shell(_player.position + side * 5.2f + toP.normalized * 1.5f, 1.5f, volley);
                Shell(_player.position - side * 5.2f + toP.normalized * 1.5f, 1.75f, volley);
                if (_angry) Shell(_player.position - toP.normalized * 5.2f, 2f, volley);
                Sound("reload", transform.position, 0.6f, 0.1f);
                Sound("alert", transform.position, 0.5f, 0.1f);
                return;
            }
            if (dist > 18f) return;
            _bossWindingUp = true;
            _bossWindupTimer = 0.75f;
            _lockedAimDir = Tilt(toP.normalized, dist);
            DangerTelegraphFx.SpawnCone(transform.position, toP.normalized, 17f, 8f, _bossWindupTimer);
            Sound("alert", transform.position, 0.45f, 0.15f);
        }

        private void Shell(Vector3 at, float delay, GroundStrike.Volley volley) => GroundStrike.Circle(StrikeLook.Shell, at, 2.1f, delay, 30f, gameObject, volley);

        // ---------------------------------------------------------------- Lão Pháo Dây
        /// <summary>Lays strings of firecrackers that go off one after another, throws a bundle at whoever hides, and leaves one at his feet when the cat comes near.</summary>
        private void TickCrackers(Vector3 toP, float dist)
        {
            if (!_angry && hp < maxHp * 0.4f) _angry = true;
            if (_bossWindingUp)
            {
                _bossWindupTimer -= Time.deltaTime;
                if (_bossWindupTimer <= 0f) _bossWindingUp = false;
                return;
            }
            if (dist < 6f) MoveToward(transform.position - toP.normalized * 5f, moveSpeed);
            else if (dist > 10.5f) MoveToward(_player.position, moveSpeed * 0.85f);
            if (_fireCooldown > 0f || dist > 15f) return;
            transform.rotation = Quaternion.LookRotation(toP.normalized);
            Vector3 paw = transform.position + Vector3.up * 1.4f + transform.forward * 0.6f;
            if (dist < 3.6f)
            {
                GroundStrike.Circle(StrikeLook.Crackers, transform.position, 3f, 0.85f, 24f, gameObject);
                _fireCooldown = 1.6f;
                Sound("growl", transform.position, 0.5f, 0.1f);
                return;
            }
            _step++;
            if (_step % 3 == 0)
            {
                GroundStrike.Circle(StrikeLook.Bundle, _player.position, 2.7f, 1.1f, 30f, gameObject, null, paw);
                _fireCooldown = 2.2f;
            }
            else
            {
                if (_angry) { Chain(Quaternion.Euler(0f, 17f, 0f) * toP.normalized); Chain(Quaternion.Euler(0f, -17f, 0f) * toP.normalized); }
                else Chain(toP.normalized);
                _fireCooldown = _angry ? 1.9f : 2.1f;
            }
            _bossWindingUp = true;
            _bossWindupTimer = 0.5f;
            Sound("reload", transform.position, 0.5f, 0.2f);
        }

        private void Chain(Vector3 dir)
        {
            var volley = new GroundStrike.Volley();
            for (int i = 0; i < 6; i++)
            {
                Vector3 at = transform.position + dir * (2.4f + i * 2.1f);
                if (NavMesh.SamplePosition(transform.position, out NavMeshHit here, 1.5f, NavMesh.AllAreas) && NavMesh.Raycast(here.position, at, out _, NavMesh.AllAreas)) break; // not beyond a wall
                GroundStrike.Circle(StrikeLook.Crackers, at, 1.25f, 0.8f + i * 0.13f, 18f, gameObject, volley);
            }
        }

        // ---------------------------------------------------------------- Quản Đốc Mỏ
        private const float CrackLength = 10.5f, CrackHalf = 0.95f;

        /// <summary>Swings his pick around him, or drives it into the ground: three cracks run out, with room between them. Badly hurt he does it twice.</summary>
        private void TickForeman(Vector3 toP, float dist)
        {
            float anger = hp < maxHp * 0.4f ? 1.2f : 1f;
            _special -= Time.deltaTime;
            if (_bossWindingUp)
            {
                _bossWindupTimer -= Time.deltaTime;
                _rig.Swing.Charge(ForemanPick, 1f - _bossWindupTimer / (_step > 0 ? 0.95f : 0.7f));
                if (_bossWindupTimer > 0f) return;
                _bossWindingUp = false;
                if (_step == 0)
                {
                    _swingSide = -_swingSide;
                    _fireCooldown = 1.1f / anger;
                    _rig.Swing.Begin(ForemanPick, false, _swingSide, () => LandBlow(3f, 56f, 24f));
                    return;
                }
                _fireCooldown = 1.5f / anger;
                _rig.Swing.Begin(ForemanPick, true, 1, () => Blast.Slam(transform.position + _lockedAimDir * 1.4f));
                if (anger > 1f && _step == 1) { _step = 2; Cracks(toP, 14f); }
                return;
            }
            if (dist > 1.8f && !_rig.Swing.Busy) MoveToward(_player.position, moveSpeed * anger);
            if (_fireCooldown > 0f || Mathf.Abs(Rise) > PlayerController.MeleeHeight) return;
            if (dist < 2.6f)
            {
                _step = 0;
                Blow(toP, 3f, 56f, 0.7f);
            }
            else if (_special <= 0f && dist > 3.4f && dist < CrackLength - 0.5f)
            {
                _step = 1;
                _special = 4.2f / anger;
                Cracks(toP, 0f);
            }
        }

        /// <param name="turned">Degrees the fan is turned, so that the second one runs where the first left room.</param>
        private void Cracks(Vector3 toP, float turned)
        {
            _bossWindingUp = true;
            _bossWindupTimer = 0.95f;
            _lockedAimDir = toP.normalized;
            transform.rotation = Quaternion.LookRotation(_lockedAimDir);
            var volley = new GroundStrike.Volley();
            for (int i = -1; i <= 1; i++)
            {
                Vector3 dir = Quaternion.Euler(0f, i * 28f + turned, 0f) * _lockedAimDir;
                float length = CrackLength;
                if (NavMesh.SamplePosition(transform.position, out NavMeshHit here, 1.5f, NavMesh.AllAreas) && NavMesh.Raycast(here.position, here.position + dir * CrackLength, out NavMeshHit edge, NavMesh.AllAreas)) length = edge.distance + 0.5f;
                if (length > 1.5f) GroundStrike.Line(StrikeLook.Rocks, transform.position, dir, length, CrackHalf, 0.95f, 28f, gameObject, volley);
            }
            Sound("growl", transform.position, 0.6f, 0.05f);
        }

        // ---------------------------------------------------------------- Đầu Gấu Trường Cũ
        private const float ChargeLength = 13f, ChargeSpeed = 17f, ChargeWarning = 0.85f, ChargeDamage = 26f;

        /// <summary>Three blows of the bat, or a charge straight ahead. When it ends at a wall he sees stars for a while.</summary>
        private void TickBully(Vector3 toP, float dist)
        {
            float anger = hp < maxHp * 0.4f ? 1.2f : 1f;
            _special -= Time.deltaTime;
            if (_pounce > 0f) { Charge(); return; }
            if (_bossWindingUp)
            {
                _bossWindupTimer -= Time.deltaTime;
                if (_step > 0) _rig.Swing.Charge(_bat, 1f - _bossWindupTimer / 0.5f);
                if (_bossWindupTimer > 0f) return;
                _bossWindingUp = false;
                if (_step == 0) { BeginCharge(); return; }
                _swingSide = -_swingSide;
                _rig.Swing.Begin(_bat, false, _swingSide, () => LandBlow(2.9f, 54f, 15f));
                _step = _step >= 3 ? 0 : _step + 1;
                _fireCooldown = _step == 0 ? 1.5f / anger : 0.22f;
                return;
            }
            if (dist > 1.6f && !_rig.Swing.Busy) MoveToward(_player.position, moveSpeed * anger);
            if (_fireCooldown > 0f || Mathf.Abs(Rise) > PlayerController.MeleeHeight) return;
            if (dist < 3f)
            {
                _step = Mathf.Max(1, _step);
                Blow(toP, 2.9f, 54f, _step == 1 ? 0.6f : 0.42f);
                return;
            }
            _step = 0;
            if (_special > 0f || dist < 4.5f || dist > ChargeLength - 1f || IsSnared || !ClearWay(_player.position)) return;
            _special = 5f / anger;
            _bossWindingUp = true;
            _bossWindupTimer = ChargeWarning;
            _lockedAimDir = toP.normalized;
            transform.rotation = Quaternion.LookRotation(_lockedAimDir);
            DangerTelegraphFx.SpawnCone(transform.position, _lockedAimDir, ChargeLength, 6.5f, ChargeWarning);
            Sound("growl", transform.position, 0.7f, 0.05f);
        }

        private void BeginCharge()
        {
            Vector3 end = transform.position + _lockedAimDir * ChargeLength;
            _chargeWall = false;
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit from, 1.5f, NavMesh.AllAreas) && NavMesh.Raycast(from.position, end, out NavMeshHit edge, NavMesh.AllAreas))
            {
                end = edge.position;
                _chargeWall = true;
            }
            _chargeEnd = end;
            _dashHit = false;
            _pounce = Mathf.Max(0.05f, FlatDistance(transform.position, end) / ChargeSpeed);
            _fireCooldown = 1.2f;
        }

        private void Charge()
        {
            Vector3 before = transform.position;
            float step = Mathf.Min(Time.deltaTime, _pounce);
            _pounce -= Time.deltaTime;
            if (!IsSnared) _cc.Move((_lockedAimDir * ChargeSpeed + Vector3.down * 9.8f) * step);
            Fx.Dust(Blast.Ground(transform.position), 1, 1.8f, 0.8f, Fx.Faded(Palette.FloorTile, 0.45f));
            if (!_dashHit && NearLine(_player.position, before, transform.position) && CanStrike(out _))
            {
                _dashHit = true;
                Strike(ChargeDamage, _lockedAimDir);
            }
            if (_pounce > 0f) return;
            if (!_chargeWall || FlatDistance(transform.position, _chargeEnd) > 1.6f) return;
            Blast.Slam(transform.position + _lockedAimDir * 0.7f);
            FloatingCombatText.Spawn(transform.position, "CHOÁNG!", Palette.LanternAmber, 1f);
            state = AiState.Stunned;
            _stunTimer = 1.8f;
        }

        // ---------------------------------------------------------------- what the bosses leave behind
        private string TownPool => archetype switch
        {
            EnemyArchetype.BossColonel => "colonel", EnemyArchetype.BossCrackers => "crackers", EnemyArchetype.BossForeman => "foreman", _ => "bully"
        };
        /// <summary>One thing that is always in the bag.</summary>
        private string TownPrize => archetype switch
        {
            // He keeps the key to the vestibule until somebody has it
            EnemyArchetype.BossColonel => InventorySystem.Instance != null && !InventorySystem.Instance.HasKeyFor(LockedDoor.Vestibule) ? "key_vestibule" : "drop_scope", EnemyArchetype.BossCrackers => "gunpowder", EnemyArchetype.BossForeman => "gold_ring", _ => "old_watch"
        };

        // ---------------------------------------------------------------- shared
        private void Blow(Vector3 toP, float reach, float half, float warning)
        {
            _bossWindingUp = true;
            _bossWindupTimer = warning;
            _lockedAimDir = toP.normalized;
            transform.rotation = Quaternion.LookRotation(_lockedAimDir);
            DangerTelegraphFx.SpawnCone(transform.position, _lockedAimDir, reach, half, warning);
            Sound("alert", transform.position, 0.35f, 0.15f);
        }

        private void LandBlow(float reach, float half, float damage)
        {
            if (!CanStrike(out Vector3 toP) || toP.magnitude > reach || Vector3.Angle(_lockedAimDir, toP) > half + 6f) return;
            Strike(damage, toP);
        }
    }
}
