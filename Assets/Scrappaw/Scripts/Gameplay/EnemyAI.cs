using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    public enum EnemyArchetype { Scav, Rusher, Guard, Sniper, RoboVacuum, BossScar, Feral, ForestScout, BossHunter, Blacksmith, BossFox, Marksman, Hound, Speeder, Shielder, Recovery, BossColonel, BossCrackers, BossForeman, BossBully }
    public enum AiState { Patrol, Suspicious, Combat, Search, Retreat, Stunned, Catnip, Feud }

    /// <summary>
    /// Relaxed, fair, and readable 6-state FSM Enemy AI tuned like Escape from Duckov.
    /// Includes Sniper red-laser warning, EMP-weak RoboVacuum, and Boss Đại Ca Sẹo's telegraphed cone sweep!
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public partial class EnemyAI : MonoBehaviour, IDamageable
    {
        public static readonly List<EnemyAI> ActiveEnemies = new List<EnemyAI>();
        public static EnemyAI ActiveCombatBoss { get; private set; }

        public EnemyArchetype archetype = EnemyArchetype.Scav;
        public string displayName = "Mèo Mướp";
        public float maxHp = 75f;
        public float hp = 75f;
        public int armorTier = 1;
        public float sightRange = 14f;
        public float sightAngle = 95f;
        public float moveSpeed = 3.2f;
        public AiState state = AiState.Patrol;
        [Tooltip("Optional patrol loop (snapped to NavMesh at runtime). Empty = wander around home.")]
        public Vector3[] patrolRoute;
        public bool IsAlive => hp > 0f;
        public float FloorY => RaidMaps.Here.LevelOf(transform);
        /// <summary>How much higher the player stands.</summary>
        private float Rise => PlayerController.Instance != null ? PlayerController.Instance.FloorY - FloorY : 0f;

        /// <summary>A level direction tilted so that it passes the player's chest.</summary>
        private Vector3 Tilt(Vector3 flat, float distance)
        {
            float rise = Rise;
            return rise == 0f ? flat : (flat + Vector3.up * (rise / Mathf.Max(1f, distance))).normalized;
        }

        /// <summary>Tag-free check (project has no 'Enemy' tag defined).</summary>
        public static bool IsEnemyObject(GameObject go) => go != null && go.GetComponentInParent<EnemyAI>() != null;
        public bool IsUnaware => state == AiState.Patrol || state == AiState.Suspicious;
        private float _noticedAt = -1f; // when it first turned on the player since its last quiet patrol
        /// <summary>It has not seen the player, or only this very moment, too late to react.</summary>
        public bool Unnoticed => _noticedAt < 0f || Time.time - _noticedAt < 0.9f;
        /// <summary>On its way to something or in a fight, not just doing its round.</summary>
        public bool IsRunning => state != AiState.Patrol && state != AiState.Stunned && state != AiState.Catnip && !IsSnared;
        private float _snared; // seconds left with a paw in a trap
        public bool IsSnared => _snared > 0f;
        public bool IsRobotic => archetype == EnemyArchetype.RoboVacuum;
        /// <summary>Bosses shrug off stuns and catnip, have a health bar on top of the screen and drop the best loot.</summary>
        public bool IsBoss => archetype is EnemyArchetype.BossScar or EnemyArchetype.BossHunter or EnemyArchetype.Blacksmith or EnemyArchetype.BossFox || IsTownBoss;
        private bool IsTownBoss => archetype is EnemyArchetype.BossColonel or EnemyArchetype.BossCrackers or EnemyArchetype.BossForeman or EnemyArchetype.BossBully;
        private bool IsSniper => archetype == EnemyArchetype.Sniper || archetype == EnemyArchetype.ForestScout || archetype == EnemyArchetype.Marksman;

        private CharacterController _cc;
        private Vector3 _homePos;
        private Vector3 _patrolTarget;
        private Vector3 _lastKnownPos;
        private float _stateTimer;
        private float _reactionTimer;
        private float _fireCooldown;
        private float _stunTimer;
        private bool _firstShotFired;
        private bool _bossWindingUp;
        private float _bossWindupTimer;
        private Vector3 _lockedAimDir;
        private bool _sniperLocking;
        private float _sniperLockTimer;
        private LineRenderer _sniperLaser;
        private GameObject _indicator;
        private Material _indMat;
        private Transform _player;

        // NavMesh steering (CharacterController still does the moving)
        private bool _hasNav;
        private NavMeshPath _path;
        private Vector3[] _corners;
        private int _cornerIdx;
        private Vector3 _pathTarget;
        private float _repathTimer;
        private int _routeIdx;
        private float _patrolWait;
        private Vector3 _lastPos;
        private float _stuckTimer;
        private CatRigRefs _rig;
        private MeleeDef _bat;
        private int _swingSide = 1;

        private void OnEnable()
        {
            ActiveEnemies.Add(this);
            NoiseSystem.OnNoiseEmitted += OnHeardNoise;
        }

        private void OnDisable()
        {
            ActiveEnemies.Remove(this);
            if (ActiveCombatBoss == this) ActiveCombatBoss = null;
            NoiseSystem.OnNoiseEmitted -= OnHeardNoise;
        }

        private void Start()
        {
            _cc = GetComponent<CharacterController>();
            _homePos = transform.position;
            _patrolTarget = _homePos;
            _lastPos = transform.position;

            _hasNav = NavMesh.SamplePosition(transform.position, out _, 4f, NavMesh.AllAreas);
            if (_hasNav && patrolRoute != null)
            {
                for (int i = 0; i < patrolRoute.Length; i++)
                    if (NavMesh.SamplePosition(patrolRoute[i], out NavMeshHit h, 4f, NavMesh.AllAreas))
                        patrolRoute[i] = h.position;
            }

            ConfigureArchetype();
            _rig = GetComponent<CatRigRefs>();
            BuildIndicator();
            if (IsSniper) BuildSniperLaser();
            if (!string.IsNullOrEmpty(gunId)) TakeUpGun(gunId);
        }

        private void ConfigureArchetype()
        {
            bool isBoss = IsBoss;
            switch (archetype)
            {
                case EnemyArchetype.Scav:
                    maxHp = 65f; armorTier = 0; moveSpeed = 2.8f; sightRange = 13.5f; displayName = "Mèo Mướp";
                    break;
                case EnemyArchetype.Rusher:
                    maxHp = 80f; armorTier = 1; moveSpeed = 4.3f; sightRange = 13.5f; displayName = "Mèo Côn Đồ";
                    break;
                case EnemyArchetype.Guard:
                    maxHp = 105f; armorTier = 2; moveSpeed = 3.1f; sightRange = 15f; displayName = "Mèo Canh Gác";
                    break;
                case EnemyArchetype.Sniper:
                    maxHp = 75f; armorTier = 1; moveSpeed = 2.4f; sightRange = 22f; sightAngle = 110f; displayName = "Mèo Mắt Cú";
                    break;
                case EnemyArchetype.RoboVacuum:
                    maxHp = 135f; armorTier = 3; moveSpeed = 3.8f; sightRange = 13f; sightAngle = 140f; displayName = "Robot Hút Bụi Mk-II";
                    break;
                case EnemyArchetype.BossScar:
                    maxHp = 340f; armorTier = 3; moveSpeed = 3.3f; sightRange = 16.5f; displayName = "Đại Ca Sẹo";
                    break;
                case EnemyArchetype.Feral:
                    maxHp = 55f; armorTier = 0; moveSpeed = 5.2f; sightRange = 12f; sightAngle = 130f; displayName = "Thú Hoang";
                    break;
                case EnemyArchetype.ForestScout:
                    maxHp = 75f; armorTier = 1; moveSpeed = 2.6f; sightRange = 20f; sightAngle = 110f; displayName = "Trinh Sát Rừng";
                    break;
                case EnemyArchetype.BossHunter:
                    maxHp = 420f; armorTier = 3; moveSpeed = 3.1f; sightRange = 17f; displayName = "Thợ Săn Chột";
                    break;
                case EnemyArchetype.Blacksmith:
                    maxHp = 300f; armorTier = 2; moveSpeed = 4.2f; sightRange = 14f; sightAngle = 110f; displayName = "Lão Thợ Rèn";
                    break;
                case EnemyArchetype.BossFox:
                    maxHp = 260f; armorTier = 1; moveSpeed = 4.9f; sightRange = 15f; sightAngle = 120f; displayName = "Cáo Chớp";
                    break;
                case EnemyArchetype.Marksman:
                    maxHp = 85f; armorTier = 1; moveSpeed = 2.5f; sightRange = 21f; sightAngle = 110f; displayName = "Xạ Thủ Dắt Chó";
                    break;
                case EnemyArchetype.Hound:
                    maxHp = 50f; armorTier = 0; moveSpeed = 5.4f; sightRange = 11f; sightAngle = 140f; displayName = "Chó Săn";
                    break;
                case EnemyArchetype.Speeder:
                    maxHp = 60f; armorTier = 0; moveSpeed = 5.6f; sightRange = 14f; sightAngle = 110f; displayName = "Đội Tốc Độ";
                    break;
                case EnemyArchetype.Shielder:
                    maxHp = 95f; armorTier = 1; moveSpeed = 2.5f; sightRange = 14f; displayName = "Lính Khiên";
                    _shield = ShieldFull;
                    break;
                case EnemyArchetype.Recovery:
                    maxHp = 90f; armorTier = 2; moveSpeed = 3.2f; sightRange = 15f; displayName = "Đội Thu Hồi K-09";
                    break;
                case EnemyArchetype.BossColonel:
                    maxHp = 460f; armorTier = 3; moveSpeed = 2.9f; sightRange = 17f; displayName = "Đại Tá Sắt";
                    break;
                case EnemyArchetype.BossCrackers:
                    maxHp = 280f; armorTier = 1; moveSpeed = 3.6f; sightRange = 16f; sightAngle = 110f; displayName = "Lão Pháo Dây";
                    break;
                case EnemyArchetype.BossForeman:
                    maxHp = 340f; armorTier = 2; moveSpeed = 3.8f; sightRange = 15f; sightAngle = 110f; displayName = "Quản Đốc Mỏ";
                    break;
                case EnemyArchetype.BossBully:
                    maxHp = 250f; armorTier = 1; moveSpeed = 4.3f; sightRange = 14f; sightAngle = 110f; displayName = "Đầu Gấu Trường Cũ";
                    break;
            }
            hp = maxHp;

            if (transform.Find("CatVisual") == null)
            {
                if (IsRobotic)
                {
                    CatModelBuilder.BuildRobotVacuum(transform);
                }
                else if (archetype == EnemyArchetype.Feral)
                {
                    ForestFoeModels.BuildFeral(transform);
                }
                else if (archetype == EnemyArchetype.Hound)
                {
                    ForestFoeModels2.DressHound(ForestFoeModels.BuildFeral(transform));
                }
                else if (archetype == EnemyArchetype.BossFox)
                {
                    ForestFoeModels2.DressFox(CatModelBuilder.BuildCat(transform, Palette.HeroGinger, Palette.HeroCream, Palette.PropContainer2, 1.22f, false));
                }
                else if (archetype == EnemyArchetype.BossHunter)
                {
                    ForestFoeModels.DressHunter(CatModelBuilder.BuildCat(transform, Palette.EnemyTabby, Palette.HeroCream, Palette.PropCrateWood, 1.34f, false));
                }
                else if (archetype == EnemyArchetype.Blacksmith)
                {
                    CatRigRefs smith = CatModelBuilder.BuildCat(transform, Palette.WallTrim, Palette.SmokeGray, Palette.PropContainer2, 1.32f, false);
                    smith.RefreshLoadoutVisuals(null, null, SmithHammer, null, true);
                    BlacksmithModel.Dress(smith);
                }
                else if (archetype >= EnemyArchetype.Speeder)
                {
                    if (archetype == EnemyArchetype.BossBully) _bat = ArsenalCatalog.Melees.Find(m => m.id == "melee_bat");
                    _shieldPart = TownFoeModels.Build(transform, archetype, ForemanPick, _bat);
                }
                else
                {
                    Color fur = archetype switch
                    {
                        EnemyArchetype.Rusher   => Palette.EnemyRusher,
                        EnemyArchetype.Guard    => Palette.EnemyGuard,
                        EnemyArchetype.Sniper   => Palette.GearOlive,
                        EnemyArchetype.ForestScout or EnemyArchetype.Marksman => Palette.GearOlive,
                        EnemyArchetype.BossScar => Palette.BossBlack,
                        _ => Palette.EnemyTabby
                    };
                    Color vest = isBoss ? Palette.BossGold : Palette.GearSlate;
                    CatRigRefs rig = CatModelBuilder.BuildCat(transform, fur, Palette.HeroCream, vest, isBoss ? 1.34f : 1.0f, archetype != EnemyArchetype.Scav && archetype != EnemyArchetype.ForestScout && archetype != EnemyArchetype.Marksman, false, isBoss);
                    if (archetype == EnemyArchetype.ForestScout) ForestFoeModels.DressScout(rig);
                    if (archetype == EnemyArchetype.Marksman) ForestFoeModels2.DressMarksman(rig);
                    if (archetype == EnemyArchetype.Rusher && string.IsNullOrEmpty(gunId))
                    {
                        _bat = ArsenalCatalog.Melees.Find(m => m.id == "melee_bat");
                        GetComponent<CatRigRefs>().RefreshLoadoutVisuals(null, null, _bat, null, true);
                    }
                }
            }
        }

        private void BuildIndicator()
        {
            _indicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            _indicator.name = "StateIndicator";
            Destroy(_indicator.GetComponent<Collider>());
            _indicator.transform.SetParent(transform, false);
            float h = IsBoss ? 3.15f : (IsRobotic ? 1.35f : 2.35f);
            _indicator.transform.localPosition = new Vector3(0f, h, 0f);
            _indicator.transform.localScale = Vector3.one * 0.30f;
            _indMat = Palette.MakeToyMaterial(Palette.LanternAmber, 0.2f, 0f, Palette.LanternAmber);
            _indicator.GetComponent<Renderer>().sharedMaterial = _indMat;
            _indicator.SetActive(false);
        }

        private void BuildSniperLaser()
        {
            var go = new GameObject("SniperWarningLaser");
            go.transform.SetParent(transform, false);
            _sniperLaser = go.AddComponent<LineRenderer>();
            _sniperLaser.positionCount = 2;
            _sniperLaser.startWidth = 0.06f;
            _sniperLaser.endWidth = 0.06f;
            _sniperLaser.material = new Material(Shader.Find("Sprites/Default"));
            _sniperLaser.startColor = Palette.DangerCoral;
            _sniperLaser.endColor = Palette.DangerCoral;
            _sniperLaser.enabled = false;
        }

        private void Update()
        {
            if (!IsAlive) return;
            if (_player == null && PlayerController.Instance != null)
                _player = PlayerController.Instance.transform;

            _fireCooldown -= Time.deltaTime;
            _stateTimer -= Time.deltaTime;
            _snared -= Time.deltaTime;
            if (!RaidMaps.Here.Flat && FloorY - RaidMaps.Here.GroundBelow(transform.position, 0.3f) > 0.15f) _cc.Move(Vector3.down * (9.8f * Time.deltaTime)); // pushed off a ledge

            if (IsBoss)
            {
                if (state == AiState.Combat) ActiveCombatBoss = this;
                else if (ActiveCombatBoss == this) ActiveCombatBoss = null;
            }

            if (state == AiState.Stunned || state == AiState.Catnip)
            {
                if (_sniperLaser != null) _sniperLaser.enabled = false;
                _bossWindingUp = false;
                _sniperLocking = false;
                _burstLeft = 0;
                _pounce = 0f;
                if (_rig != null) _rig.Swing.CancelCharge();
                _stunTimer -= Time.deltaTime;
                transform.Rotate(Vector3.up, (state == AiState.Catnip ? 90f : 35f) * Time.deltaTime);
                UpdateIndicator(state == AiState.Catnip ? Palette.CatnipPurple : (IsRobotic ? Palette.ArmorBlue : Palette.FlashlightWarm), true);
                if (_stunTimer <= 0f) state = AiState.Search;
                return;
            }

            bool seesPlayer = !Heels() && CanSeePlayer();
            if (TickFeud(seesPlayer)) return;
            if (seesPlayer && _player != null)
            {
                _lastKnownPos = _player.position;
                if (state != AiState.Combat && state != AiState.Retreat)
                {
                    state = AiState.Combat;
                    _reactionTimer = IsBoss ? 0.65f : Random.Range(0.80f, 1.20f);
                    _firstShotFired = false;
                    _burstLeft = 0;
                    Sound(IsDog ? "bark" : "alert", transform.position, 0.4f);
                    AlertNearbyAllies(_player.position);
                }
            }

            if (state == AiState.Combat || state == AiState.Retreat) { if (_noticedAt < 0f) _noticedAt = Time.time; }
            else if (state == AiState.Patrol) _noticedAt = -1f;

            switch (state)
            {
                case AiState.Patrol:
                    if (_sniperLaser != null) _sniperLaser.enabled = false;
                    UpdateIndicator(Palette.LanternAmber, false);
                    TickPatrol();
                    break;
                case AiState.Suspicious:
                    if (_sniperLaser != null) _sniperLaser.enabled = false;
                    UpdateIndicator(Palette.LanternAmber, true);
                    MoveToward(_lastKnownPos, moveSpeed * 0.72f);
                    if (Vector3.Distance(transform.position, _lastKnownPos) < 1.5f || _stateTimer <= 0f)
                        state = AiState.Patrol;
                    break;
                case AiState.Combat:
                    UpdateIndicator(Palette.DangerCoral, true);
                    TickCombat(seesPlayer);
                    break;
                case AiState.Search:
                    if (_sniperLaser != null) _sniperLaser.enabled = false;
                    UpdateIndicator(Palette.LanternAmber, true);
                    MoveToward(_lastKnownPos, moveSpeed * 0.85f);
                    if (_stateTimer <= 0f || Vector3.Distance(transform.position, _lastKnownPos) < 1.4f)
                        state = AiState.Patrol;
                    break;
                case AiState.Retreat:
                    if (_sniperLaser != null) _sniperLaser.enabled = false;
                    UpdateIndicator(Palette.ArmorBlue, true);
                    if (_player != null)
                    {
                        Vector3 away = transform.position + (transform.position - _player.position).normalized * 6f;
                        MoveToward(away, moveSpeed * 0.9f);
                    }
                    hp = Mathf.Min(maxHp, hp + 8f * Time.deltaTime);
                    if (_stateTimer <= 0f) state = AiState.Combat;
                    break;
            }
        }

        private void TickPatrol()
        {
            if (_patrolWait > 0f)
            {
                _patrolWait -= Time.deltaTime;
                transform.Rotate(Vector3.up, 28f * Time.deltaTime);
                return;
            }

            if (FollowMaster()) return;
            bool hasRoute = patrolRoute != null && patrolRoute.Length > 0;
            if (FlatDistance(transform.position, _patrolTarget) < 1.2f || _stateTimer <= 0f)
            {
                if (hasRoute)
                {
                    _routeIdx = (_routeIdx + 1) % patrolRoute.Length;
                    _patrolTarget = patrolRoute[_routeIdx];
                    _stateTimer = 22f;
                    _patrolWait = Random.Range(0.8f, 2.4f);
                }
                else
                {
                    Vector2 rnd = Random.insideUnitCircle * 5.5f;
                    _patrolTarget = _homePos + new Vector3(rnd.x, 0f, rnd.y);
                    if (_hasNav && NavMesh.SamplePosition(_patrolTarget, out NavMeshHit h, 3f, NavMesh.AllAreas))
                        _patrolTarget = h.position;
                    _stateTimer = Random.Range(3f, 6f);
                }
            }
            MoveToward(_patrolTarget, moveSpeed * 0.45f);
        }

        /// <summary>Squad call-out: nearby idle allies become suspicious and investigate (fair, not instant aggro).</summary>
        private void AlertNearbyAllies(Vector3 threatPos)
        {
            float radius = IsBoss ? 18f : 11f;
            foreach (var ally in ActiveEnemies)
            {
                if (ally == null || ally == this || !ally.IsAlive || IsFoe(ally)) continue;
                if (ally.state != AiState.Patrol && ally.state != AiState.Search) continue;
                if (FlatDistance(ally.transform.position, transform.position) > radius) continue;
                ally._lastKnownPos = threatPos;
                ally.state = AiState.Suspicious;
                ally._stateTimer = 9f;
            }
        }

        private static float FlatDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f; b.y = 0f;
            return Vector3.Distance(a, b);
        }

        private void TickCombat(bool seesPlayer)
        {
            if (_player == null) { state = AiState.Patrol; return; }
            if (!seesPlayer && !_bossWindingUp && !_sniperLocking && _pounce <= 0f)
            {
                state = AiState.Search;
                _stateTimer = 8f;
                return;
            }

            Vector3 toP = _player.position - transform.position;
            toP.y = 0f;
            float dist = toP.magnitude;
            if (!_bossWindingUp && _pounce <= 0f && toP.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toP), TurnRate * Time.deltaTime);

            if (_reactionTimer > 0f) { _reactionTimer -= Time.deltaTime; return; }

            if (TickForestCombat(toP, dist)) return;

            // 1. Rusher / RoboVacuum close-range chase
            if (archetype == EnemyArchetype.Rusher || archetype == EnemyArchetype.RoboVacuum)
            {
                MoveToward(_player.position, moveSpeed);
                if (dist < 2.25f && _fireCooldown <= 0f && Mathf.Abs(Rise) <= PlayerController.MeleeHeight)
                {
                    _fireCooldown = IsRobotic ? 1.15f : 1.05f;
                    if (IsRobotic)
                    {
                        PlayerController.Instance.TakeDamage(16f, 1, _player.position, toP.normalized, 4f, gameObject);
                        SlashArcFx.Spawn(transform.position, transform.forward, 2.0f, 115f, Palette.ArmorBlue);
                        Sound("clang", transform.position, 0.55f);
                    }
                    else
                    {
                        _swingSide = -_swingSide;
                        _rig.Swing.Begin(_bat, false, _swingSide, LandBat);
                    }
                }
                return;
            }

            // 2. Sniper with fair 0.85s visible warning laser!
            if (IsSniper)
            {
                if (_sniperLocking)
                {
                    _sniperLockTimer -= Time.deltaTime;
                    if (_sniperLaser != null)
                    {
                        _sniperLaser.enabled = true;
                        Vector3 start = transform.position + Vector3.up * 1.1f;
                        bool stopped = Physics.Raycast(start, _lockedAimDir, out RaycastHit wall, 24f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                        _sniperLaser.SetPosition(0, start);
                        _sniperLaser.SetPosition(1, start + _lockedAimDir * (stopped ? wall.distance : 24f));
                    }
                    if (_sniperLockTimer <= 0f)
                    {
                        _sniperLocking = false;
                        if (_sniperLaser != null) _sniperLaser.enabled = false;
                        _fireCooldown = 2.6f;
                        Vector3 muzzle = transform.position + Vector3.up * 1.1f + _lockedAimDir * 0.8f;
                        Projectile.Spawn(muzzle, _lockedAimDir, 34f, 28f, 24f, 2, 2f, gameObject, false, Palette.DangerCoral);
                        Sound("rifle", muzzle, 0.55f);
                    }
                }
                else if (_fireCooldown <= 0f)
                {
                    _sniperLocking = true;
                    _sniperLockTimer = 0.85f;
                    _lockedAimDir = Tilt(toP.normalized, dist);
                    Sound("reload", transform.position, 0.35f, 0.2f);
                }
                return;
            }

            // 3. Boss Đại Ca Sẹo with telegraphed shotgun cone sweep!
            if (archetype == EnemyArchetype.BossScar)
            {
                float enragedMult = hp < maxHp * 0.40f ? 1.25f : 1.0f;
                if (_bossWindingUp)
                {
                    _bossWindupTimer -= Time.deltaTime;
                    if (_bossWindupTimer <= 0f)
                    {
                        _bossWindingUp = false;
                        _fireCooldown = 1.85f / enragedMult;
                        Vector3 muzzle = transform.position + Vector3.up * 1.1f + _lockedAimDir * 0.9f;
                        for (int i = 0; i < 5; i++)
                        {
                            float yaw = Mathf.Lerp(-18f, 18f, i / 4f);
                            Vector3 d = Quaternion.Euler(0f, yaw, 0f) * _lockedAimDir;
                            Projectile.Spawn(muzzle, d, 23f, 18f, 11f, 2, 2f, gameObject, false, Palette.BossGold);
                        }
                        Sound("shotgun", muzzle, 0.65f);
                    }
                    return;
                }

                if (dist > 8.5f) MoveToward(_player.position, moveSpeed * enragedMult);
                if (_fireCooldown <= 0f && dist < 15f)
                {
                    _bossWindingUp = true;
                    _bossWindupTimer = 0.80f;
                    _lockedAimDir = Tilt(toP.normalized, dist);
                    DangerTelegraphFx.SpawnCone(transform.position, toP.normalized, 12f, 22f, 0.80f);
                    Sound("alert", transform.position, 0.45f, 0.15f);
                }
                return;
            }

            // 4. Standard Scav / Guard
            if (dist > 11f) MoveToward(_player.position, moveSpeed * 0.8f);
            else if (dist < 5.5f) MoveToward(transform.position - toP.normalized * 4f, moveSpeed * 0.55f);

            if (_fireCooldown <= 0f)
            {
                _fireCooldown = archetype == EnemyArchetype.Guard ? 1.05f : 1.45f;
                float spread = !_firstShotFired ? 14f : 7.5f;
                _firstShotFired = true;

                Vector3 muzzle = transform.position + Vector3.up * 1.05f + transform.forward * 0.8f;
                Vector3 d = Quaternion.Euler(0f, Random.Range(-spread, spread), 0f) * Tilt(toP.normalized, dist - 0.8f);
                Projectile.Spawn(muzzle, d, 23f, 22f, 10f, 1, 1f, gameObject, false, Palette.DangerCoral);
                Sound("pistol", muzzle, 0.45f);
            }
        }

        /// <summary>The bat comes round a moment after it was raised, so stepping back in time avoids it.</summary>
        private void LandBat()
        {
            if (!IsAlive || _player == null || PlayerController.Instance == null || state == AiState.Stunned || state == AiState.Catnip) return;
            Vector3 toP = _player.position - transform.position;
            toP.y = 0f;
            if (toP.magnitude > 2.7f || Mathf.Abs(Rise) > PlayerController.MeleeHeight) return;
            PlayerController.Instance.TakeDamage(14f, 1, _player.position, toP.normalized, 4f, gameObject);
            Fx.Impact(_player.position + Vector3.up - toP.normalized * 0.3f, toP.normalized, Palette.DangerCoral, false);
            Sound("melee_hit", transform.position, 0.5f);
        }

        private void MoveToward(Vector3 target, float speed)
        {
            // The bunker is a safe zone: AI never follows the player south of the blast door.
            target.z = Mathf.Max(target.z, RaidMaps.Here.northOfBunker);
            if (IsSnared) return;

            Vector3 steer = NextSteerPoint(target);
            Vector3 diff = steer - transform.position;
            diff.y = 0f;
            if (diff.sqrMagnitude < 0.08f) return;
            Vector3 dir = diff.normalized;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Mathf.Min(7f, TurnRate) * Time.deltaTime);
            _cc.Move((dir * speed + Vector3.down * 9.8f) * Time.deltaTime);

            // Simple stuck recovery: force a re-path if we barely moved for a while. Against the way it should have made in
            // this frame: a fixed distance took every slow walker for stuck as soon as the frames came fast.
            if (FlatDistance(transform.position, _lastPos) < speed * Time.deltaTime * 0.25f) _stuckTimer += Time.deltaTime;
            else _stuckTimer = 0f;
            _lastPos = transform.position;
            if (_stuckTimer > 0.9f)
            {
                _stuckTimer = 0f;
                _repathTimer = 0f;
                if (state == AiState.Patrol) _stateTimer = 0f;
            }
        }

        /// <summary>Returns the next NavMesh corner toward target (falls back to straight line without a NavMesh).</summary>
        private Vector3 NextSteerPoint(Vector3 target)
        {
            if (!_hasNav) return target;

            _repathTimer -= Time.deltaTime;
            Vector3 tFlat = target; tFlat.y = 0f;
            Vector3 pFlat = _pathTarget; pFlat.y = 0f;
            if (_repathTimer <= 0f || (tFlat - pFlat).sqrMagnitude > 2.25f)
            {
                _repathTimer = Random.Range(0.35f, 0.5f);
                _pathTarget = target;
                if (_path == null) _path = new NavMeshPath();

                Vector3 from = transform.position;
                Vector3 to = target;
                if (NavMesh.SamplePosition(from, out NavMeshHit hf, 2.5f, NavMesh.AllAreas)) from = hf.position;
                if (NavMesh.SamplePosition(to, out NavMeshHit ht, 4f, NavMesh.AllAreas)) to = ht.position;

                if (NavMesh.CalculatePath(from, to, NavMesh.AllAreas, _path) && _path.status != NavMeshPathStatus.PathInvalid && _path.corners.Length > 0)
                {
                    _corners = _path.corners;
                    _cornerIdx = _corners.Length > 1 ? 1 : 0;
                }
                else
                {
                    _corners = null;
                }
            }

            if (_corners == null || _corners.Length == 0) return target;
            while (_cornerIdx < _corners.Length - 1 && CornerDone(_corners[_cornerIdx], _corners[_cornerIdx + 1]))
                _cornerIdx++;
            return _corners[Mathf.Clamp(_cornerIdx, 0, _corners.Length - 1)];
        }

        /// <summary>A corner is cut only when the way on is clear from here; otherwise the enemy would push against the wall it goes around.</summary>
        private bool CornerDone(Vector3 corner, Vector3 next)
        {
            float left = FlatDistance(transform.position, corner);
            if (left >= 0.7f) return false;
            return left < 0.3f || !NavMesh.SamplePosition(transform.position, out NavMeshHit here, 1f, NavMesh.AllAreas) || !NavMesh.Raycast(here.position, next, out _, NavMesh.AllAreas);
        }

        private static void Sound(string key, Vector3 at, float volume, float jitter = 0.06f)
            => AudioSynth.PlayAt(key, at, volume, jitter, GameManager.Instance != null ? GameManager.Instance.Mood.enemySound : 1f);

        private bool CanSeePlayer()
        {
            if (_player == null || PlayerController.Instance == null || !PlayerController.Instance.IsAlive) return false;
            if (GameManager.Instance != null && GameManager.Instance.InBunker) return false;
            Vector3 toP = _player.position - transform.position;
            toP.y = 0f;
            float range = sightRange * (PlayerController.Instance.isCrouching ? 0.65f : 1f);
            // Dark streets hide the player only until someone has noticed: a fight is fought at the usual range
            RaidMoodDef mood = GameManager.Instance != null && state != AiState.Combat && state != AiState.Retreat ? GameManager.Instance.Mood : null;
            if (StormFx.Lit || RaidMaps.Here.Below(_player.position)) mood = null; // for a moment there is no dark; in the cellar never
            if (PlayerController.Instance.flashlightOn) range *= mood != null ? mood.sightTorch : RaidMoodDef.NormalTorch;
            else if (mood != null) range *= mood.sightDark;
            if (mood != null && StealthBush.Hides(PlayerController.Instance)) range = Mathf.Min(range, Mathf.Max(range * StealthBush.SightLeft, StealthBush.AlwaysSeen));
            if (toP.magnitude > range) return false;
            if (Vector3.Angle(transform.forward, toP) > sightAngle * 0.5f && toP.magnitude > 2.8f) return false;
            if (SmokeCloud.BlocksLine(transform.position, _player.position)) return false;

            if (Physics.Raycast(transform.position + Vector3.up * 1f, Tilt(toP.normalized, toP.magnitude), out RaycastHit hit, new Vector2(toP.magnitude, Rise).magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.GetComponentInParent<PlayerController>() == null)
                    return false;
            }
            return true;
        }

        private void OnHeardNoise(Vector3 pos, float radius, GameObject source)
        {
            if (!IsAlive || source == null || IsEnemyObject(source) || state == AiState.Stunned || state == AiState.Catnip) return;
            if (GameManager.Instance != null && GameManager.Instance.InBunker) return;
            if (Vector3.Distance(transform.position, pos) <= radius)
            {
                _lastKnownPos = pos;
                if (state == AiState.Patrol || state == AiState.Search)
                {
                    state = AiState.Suspicious;
                    _stateTimer = 7f;
                }
            }
        }

        public void ApplyStun(float duration)
        {
            if (IsBoss) duration *= 0.45f;
            state = AiState.Stunned;
            _stunTimer = Mathf.Max(_stunTimer, duration);
        }

        /// <summary>A paw in a trap: rooted to the spot, but it can still turn and shoot. Bosses tear loose almost at once.</summary>
        public void Snare(float seconds)
        {
            _snared = Mathf.Max(_snared, seconds * (IsBoss ? 0.2f : 1f));
            _pounce = 0f;
            _patrolWait = 0f;
        }

        public void ApplyEmpShock(float duration)
        {
            float mult = IsRobotic ? 1.5f : (IsBoss ? 0.4f : 0.75f);
            if (IsRobotic) armorTier = Mathf.Max(0, armorTier - 1);
            state = AiState.Stunned;
            _stunTimer = Mathf.Max(_stunTimer, duration * mult);
            FloatingCombatText.Spawn(transform.position, IsRobotic ? "CHẬP ĐIỆN!" : "TÊ LIỆT!", Palette.ArmorBlue, 0.8f);
        }

        public void ApplyCatnip(float duration)
        {
            if (IsBoss || IsRobotic) return;
            state = AiState.Catnip;
            _stunTimer = Mathf.Max(_stunTimer, duration);
            FloatingCombatText.Spawn(transform.position, "SAY BẠC HÀ~", Palette.CatnipPurple, 0.8f);
        }

        private void UpdateIndicator(Color c, bool visible)
        {
            if (_indicator == null) return;
            _indicator.SetActive(visible);
            if (visible && _indMat != null)
            {
                _indMat.color = c;
                if (_indMat.HasProperty("_BaseColor")) _indMat.SetColor("_BaseColor", c);
                if (_indMat.HasProperty("_EmissionColor")) _indMat.SetColor("_EmissionColor", c * 1.4f);
            }
        }

        public void TakeDamage(float amount, int armorPen, Vector3 hitPoint, Vector3 pushDir, float knockback, GameObject attacker)
        {
            if (!IsAlive) return;
            bool pierced = armorPen >= armorTier;
            float armorMult = pierced ? 1f : 0.60f;
            float dealt = BehindShield(amount, armorPen, pushDir, hitPoint, out bool blocked) * armorMult;
            hp -= dealt;

            Color numCol = !pierced ? Palette.ArmorBlue : (dealt >= 55f ? Palette.UiAccent : Palette.HeroCream);
            if (blocked && dealt <= 0f) FloatingCombatText.Spawn(transform.position, "CHẶN", Palette.SmokeGray, 0.6f);
            else FloatingCombatText.Spawn(transform.position, Mathf.Max(1, Mathf.RoundToInt(dealt)).ToString(), numCol, 0.65f);

            if (_rig != null && pushDir.sqrMagnitude > 0.01f)
                _rig.Flinch(new Vector3(pushDir.x, 0f, pushDir.z).normalized, Mathf.Clamp(knockback * 1.6f + dealt * 0.12f, 3f, 20f) * (IsBoss ? 0.4f : 1f));

            if (knockback > 0f && !IsBoss && !blocked)
                _cc.Move(pushDir * (knockback * 0.25f));

            bool byCat = attacker != null && attacker.GetComponent<PlayerController>() != null;
            if (byCat)
            {
                _byPlayer += dealt;
                _hurtByCat = Time.time;
            }
            if (byCat && (state == AiState.Patrol || state == AiState.Suspicious || state == AiState.Search || state == AiState.Feud))
            {
                _lastKnownPos = attacker.transform.position;
                state = AiState.Combat;
                _reactionTimer = 0.25f;
            }

            if (hp > 0f && hp < maxHp * 0.28f && archetype == EnemyArchetype.Guard && state == AiState.Combat)
            {
                state = AiState.Retreat;
                _burstLeft = 0;
                _stateTimer = 3.5f;
            }

            if (hp <= 0f) Die(attacker);
        }

        private void Die(GameObject killer)
        {
            // Whom others have killed counts for nothing and leaves nothing behind, unless the cat had its share in it
            bool theirs = IsEnemyObject(killer) && !EarnedByPlayer;
            if (!theirs) GameManager.Instance?.OnEnemyKilled(this);
            if (killer != null && killer.GetComponent<PlayerController>() != null)
            {
                InventorySystem.Instance?.gunUnlocks.OnPlayerKill(this, DamageSource.Current, Unnoticed);
                killer.GetComponent<PlayerController>().OnKill();
            }
            Sound("melee_hit", transform.position, 0.7f, 0.15f);
            HitSpark.Spawn(transform.position + Vector3.up, IsRobotic ? Palette.ArmorBlue : Palette.LanternAmber, IsBoss ? 20 : 8);

            if (theirs) { Destroy(gameObject); return; }

            var dropGo = new GameObject("LootDrop_" + displayName);
            dropGo.AddComponent<RaidSpawned>();
            dropGo.transform.position = new Vector3(transform.position.x, RaidMaps.Here.GroundBelow(transform.position) + 0.35f, transform.position.z);
            var box = dropGo.AddComponent<BoxCollider>();
            box.size = new Vector3(0.9f, 0.7f, 0.9f);
            box.isTrigger = true; // lootable, but never blocks doorways for the player or AI
            var crate = dropGo.AddComponent<LootCrate>();
            crate.crateName = "Túi của " + displayName;
            bool smith = archetype == EnemyArchetype.Blacksmith;
            bool fox = archetype == EnemyArchetype.BossFox;
            crate.lootPool = smith ? "forge" : fox ? "fox" : IsTownBoss ? TownPool : IsBoss ? "vip" : IsRobotic || archetype == EnemyArchetype.Recovery ? "tech" : "general";
            crate.guaranteedItemId = archetype == EnemyArchetype.BossScar ? "boss_badge" : (IsRobotic || smith ? "robo_core" : null);
            crate.lootCount = fox || (IsTownBoss && archetype != EnemyArchetype.BossColonel) ? 3 : IsBoss ? 4 : IsDog ? 1 : 2;
            crate.ammoChance = IsBoss ? 1f : IsRobotic ? 0.2f : IsDog ? 0f : 0.65f;
            crate.feathers = smith || fox || (IsTownBoss && archetype != EnemyArchetype.BossColonel) ? 1 : IsBoss ? CharmCatalog.BossFeathers : Random.value < CharmCatalog.KillChance ? 1 : 0;
            if (_gun != null) crate.ammoId = archetype == EnemyArchetype.BossHunter ? EnemyGun.Get("gun_pkm").Model.AmmoId : _gun.Model.AmmoId;
            if (archetype == EnemyArchetype.BossHunter)
            {
                bool hasKey = InventorySystem.Instance != null && InventorySystem.Instance.IsKeyRegistered("sawmill_vault");
                crate.guaranteedItemId = hasKey ? "gold_salmon" : "key_sawmill";
                crate.partOfGun = "gun_pkm";
            }
            if (IsTownBoss) crate.guaranteedItemId = TownPrize;

            var vis = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(vis.GetComponent<Collider>());
            vis.transform.SetParent(dropGo.transform, false);
            vis.transform.localScale = new Vector3(0.75f, 0.48f, 0.6f);
            Color bagCol = IsBoss ? Palette.BossGold : (IsRobotic || archetype == EnemyArchetype.Recovery ? Palette.ArmorBlue : Palette.PropCrateWood);
            vis.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(bagCol, 0.3f, 0.1f);

            Destroy(gameObject);
        }
    }
}
