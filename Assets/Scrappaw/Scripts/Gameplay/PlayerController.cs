using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    public enum ActiveSlotType { PrimaryGun, SecondaryGun, Melee }

    [RequireComponent(typeof(CharacterController))]
    public partial class PlayerController : MonoBehaviour, IDamageable
    {
        public static PlayerController Instance { get; private set; }

        [Header("Survival & Armor")]
        public float maxHp = 120f;
        public float hp = 120f;
        public float maxStamina = 100f;
        public float stamina = 100f;
        public float spooked;
        public ArmorDef equippedArmor;
        public float armorPoints;
        public MealBuffDef activeMeal;
        public float mealTimer;
        public bool IsAlive => hp > 0f;

        [Header("Movement")]
        public float baseMoveSpeed = 6.5f;
        public float crouchSpeed = 3.4f;
        public float dodgeSpeed = 13.0f;
        public float dodgeDuration = 0.22f;

        [Header("Loadout & Gunsmith Mods")]
        public GunDef primaryGun;
        public GunDef secondaryGun;
        public GunModState primaryMods;
        public GunModState secondaryMods;
        public MeleeDef equippedMelee;
        public ThrowableDef[] throwSlots = new ThrowableDef[3];
        public int[] throwCounts = { 2, 2, 2 };
        public int selectedThrowIndex;
        public ActiveSlotType activeSlot = ActiveSlotType.PrimaryGun;

        [Header("Runtime State")]
        public int primaryAmmo;
        public int secondaryAmmo;
        public bool isReloading;
        public float reloadProgress;
        public bool activeReloadLocked;
        public bool isCrouching;
        public bool flashlightOn = true;
        public float currentSpread;
        public float currentRecoilYaw;   // Subtle horizontal aim deflection from sustained recoil
        public float reticleRecoilPulse; // Visual reticle kick pulse
        public string currentInteractPrompt = "";
        public string[] currentInteractIcons; // item ids drawn next to the prompt
        public ItemDef currentInteractItem;   // loose item in reach, shown with its worth
        public float interactHoldProgress;

        private CharacterController _cc;
        private CatRigRefs _rig;
        private Camera _cam;
        private readonly AimRecoil _recoil = new AimRecoil();
        private int _swingSide = 1;
        private float _lastSwing = -9f;
        private float _fireCooldown;
        private int _burstLeft; // rounds still to come after one pull of the trigger
        private float _meleeCooldown;
        private float _dodgeTimer;
        private float _heldTimer; // caught in a trap
        private float _unhurt;    // seconds since the last blow
        private Light _nightEyes;
        private const float TorchRange = 20f, NightEyesHeight = 3.4f;
        public bool IsDodging => _dodgeTimer > 0f;
        /// <summary>Pins the cat to the spot. It can still turn and shoot.</summary>
        public void Hold(float seconds) => _heldTimer = Mathf.Max(_heldTimer, seconds);
        private float _dodgeCooldown;
        private Vector3 _dodgeDir;
        private float _heavyCharge;
        private bool _isChargingHeavy;
        private float _invulnTimer;
        private float _stepNoiseTimer;
        private LineRenderer _throwArc, _blastRing;
        private bool _isAimingThrow;
        private LootCrate _nearbyCrate;
        private GroundPickup _nearbyPickup;
        private BunkerStation _nearbyStation;
        private MapInteractable _nearbyMapInteractable;
        private MapInteractable _holdingTarget;
        private float _holdTimer;
        private GunDef _foundGun;                 // just picked up, can still be taken in hand by holding [E]
        private float _foundUntil, _foundHold;
        private bool _foundHeld;
        private const float FoundSeconds = 8f, FoundHoldSeconds = 0.45f;

        public GunDef ActiveGun => activeSlot == ActiveSlotType.PrimaryGun ? primaryGun : secondaryGun;
        public GunModState ActiveMods => activeSlot == ActiveSlotType.PrimaryGun ? primaryMods : secondaryMods;
        public int EffectiveMagSize(GunDef g, GunModState m) => g != null ? g.MagSizeWith(m) : 1;

        public int ActiveAmmo
        {
            get => activeSlot == ActiveSlotType.PrimaryGun ? primaryAmmo : secondaryAmmo;
            set
            {
                if (activeSlot == ActiveSlotType.PrimaryGun) primaryAmmo = value;
                else secondaryAmmo = value;
            }
        }

        private void Awake()
        {
            Instance = this;
            _cc = GetComponent<CharacterController>();
            _cam = Camera.main;

            primaryGun    = ArsenalCatalog.GetGun("gun_mp5");     // HK MP5A3
            secondaryGun  = ArsenalCatalog.GetGun("gun_glock19"); // Glock 19
            primaryMods   = GunModState.CreateDefault(true);
            secondaryMods = GunModState.CreateDefault(false);
            equippedMelee = ArsenalCatalog.Melees[0];             // Xà Beng Thép
            equippedArmor = ItemCatalog.Armors[1];                // Áo Giáp Kevlar PACA
            armorPoints   = equippedArmor.maxArmorPoints;

            throwSlots[0] = ArsenalCatalog.Throwables[0]; // Lựu Đạn Nổ M67
            throwSlots[1] = ArsenalCatalog.Throwables[1]; // Lựu Đạn Khói M18
            throwSlots[2] = ArsenalCatalog.Throwables[4]; // Pháo Đánh Lạc Hướng

            primaryAmmo   = EffectiveMagSize(primaryGun, primaryMods);
            secondaryAmmo = EffectiveMagSize(secondaryGun, secondaryMods);
        }

        private void Start()
        {
            _rig = GetComponent<CatRigRefs>();
            if (_rig == null)
                _rig = CatModelBuilder.BuildCat(transform, Palette.HeroGinger, Palette.HeroCream, equippedArmor.vestColor, 1f, true, true, false);

            SetupFlashlightAndLaser();
            SetupThrowArc();
            UpdateWeaponVisual();
            if (TopDownCameraRig.Instance != null) TopDownCameraRig.Instance.target = transform;
        }

        public Light Torch => _rig != null ? _rig.flashlight : null;

        private void SetupFlashlightAndLaser()
        {
            if (_rig.weaponMount == null) return;
            var lightGo = new GameObject("Flashlight");
            lightGo.transform.SetParent(transform, false); // stays level while a melee weapon swings
            lightGo.transform.localPosition = new Vector3(0.46f, 0.82f, 1.22f);
            var l = lightGo.AddComponent<Light>();
            l.type = LightType.Spot;
            l.range = TorchRange;
            l.spotAngle = 58f;
            l.intensity = 10f;
            l.color = Palette.FlashlightWarm;
            l.enabled = flashlightOn;
            _rig.flashlight = l;

            _nightEyes = new GameObject("NightEyes").AddComponent<Light>();
            _nightEyes.transform.SetParent(transform, false);
            _nightEyes.type = LightType.Point;
            _nightEyes.color = Color.Lerp(Palette.BulbWork, Palette.ArmorBlue, 0.45f);
            _nightEyes.enabled = false;

            var laserGo = new GameObject("Laser");
            laserGo.transform.SetParent(_rig.weaponMount, false);
            var lr = laserGo.AddComponent<LineRenderer>();
            lr.positionCount = 2;
            lr.startWidth = 0.035f;
            lr.endWidth = 0.02f;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            Color lc = Palette.DangerCoral;
            lc.a = 0.58f;
            lr.startColor = lc;
            lr.endColor = lc;
            _rig.laserLine = lr;
        }

        /// <summary>The wolf charm: a longer beam, and at night a faint light around the cat. Enemies see no more than before.</summary>
        private void ApplyWolfCharm()
        {
            if (Torch != null) Torch.range = TorchRange * (1f + InventorySystem.CharmPower(CharmId.Wolf));
            if (_nightEyes == null) return;
            var gm = GameManager.Instance;
            int tier = InventorySystem.CharmTier(CharmId.Wolf);
            _nightEyes.enabled = tier > 0 && gm != null && gm.phase == GamePhase.Playing && !gm.InBunker && gm.raidMood == RaidMood.Night;
            if (!_nightEyes.enabled) return;
            float sight = CharmCatalog.WolfSight[tier - 1];
            // Moved away from the camera, so that its reflection on wet ground falls under the cat
            Vector3 away = _cam != null ? transform.position - _cam.transform.position : Vector3.down;
            away *= NightEyesHeight / Mathf.Max(1f, -away.y);
            _nightEyes.transform.position = transform.position + new Vector3(away.x, NightEyesHeight, away.z);
            _nightEyes.range = Mathf.Sqrt(sight * sight + NightEyesHeight * NightEyesHeight) * 1.25f;
            _nightEyes.intensity = 4.5f + sight;
        }

        private void SetupThrowArc()
        {
            var arcGo = new GameObject("ThrowArc");
            _throwArc = arcGo.AddComponent<LineRenderer>();
            _throwArc.positionCount = 18;
            _throwArc.startWidth = 0.1f;
            _throwArc.endWidth = 0.1f;
            _throwArc.material = new Material(Shader.Find("Sprites/Default"));
            _throwArc.startColor = Palette.UiAccent;
            _throwArc.endColor = Palette.UiAccent;
            _throwArc.enabled = false;

            _blastRing = new GameObject("ThrowBlastRing").AddComponent<LineRenderer>();
            _blastRing.positionCount = 48;
            _blastRing.loop = true;
            _blastRing.startWidth = _blastRing.endWidth = 0.07f;
            _blastRing.material = _throwArc.material;
            _blastRing.startColor = _blastRing.endColor = Fx.Faded(Palette.UiAccent, 0.55f);
            _blastRing.enabled = false;
        }

        private void Update()
        {
            FloatingCombatText.Tick(Time.deltaTime);
            bool title = GameManager.Instance != null && GameManager.Instance.phase == GamePhase.Title;
            if (Torch != null) Torch.enabled = flashlightOn && !title; // would shine right into the title's camera
            ApplyWolfCharm();
            TickAir();
            if (title && _rig.laserLine != null) _rig.laserLine.enabled = false;
            if (!IsAlive || GameManager.Instance == null || GameManager.Instance.IsUiBlocking)
            {
                // The key or button may be let go while a window is open, so nothing half-done is kept
                _isAimingThrow = false;
                _throwArc.enabled = _blastRing.enabled = false;
                _isChargingHeavy = false;
                _burstLeft = 0;
                _laying = false;
                LetGo();
                if (_rig != null) { _rig.Swing.CancelCharge(); _rig.AimThrow(null); }
                return;
            }
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (kb == null || mouse == null) return;

            _fireCooldown -= Time.deltaTime;
            _meleeCooldown -= Time.deltaTime;
            _dodgeCooldown -= Time.deltaTime;
            _invulnTimer -= Time.deltaTime;

            float stamMult = 1f;
            if (activeMeal != null)
            {
                mealTimer -= Time.deltaTime;
                stamMult = activeMeal.staminaRegenMult;
                if (activeMeal.flatHealPerSec > 0f)
                    hp = Mathf.Min(maxHp, hp + activeMeal.flatHealPerSec * Time.deltaTime);
                if (mealTimer <= 0f) activeMeal = null;
            }
            _unhurt += Time.deltaTime;
            if (_unhurt >= CharmCatalog.CatnipCalmSeconds)
                hp = Mathf.Min(maxHp, hp + InventorySystem.CharmPower(CharmId.Catnip) * Time.deltaTime);

            float stamRegen = (isCrouching ? 26f : 18f) * stamMult * (MaskOn ? MaskBreath : 1f);
            if (_dodgeTimer <= 0f) stamina = Mathf.Min(maxStamina, stamina + stamRegen * Time.deltaTime);
            spooked = Mathf.Max(0f, spooked - 5.0f * (1f + InventorySystem.Skill(SkillId.Calm)) * Time.deltaTime);

            if (GameManager.Instance.InBunker)
            {
                hp = Mathf.Min(maxHp, hp + 18f * Time.deltaTime);
                if (equippedArmor != null)
                    armorPoints = Mathf.Min(equippedArmor.maxArmorPoints, armorPoints + 20f * Time.deltaTime);
                spooked = Mathf.Max(0f, spooked - 35f * Time.deltaTime);
            }

            HandleAimAndLaser(mouse);
            HandleMovement(kb);
            HandleSlots(kb);
            HandleCombat(kb, mouse);
            HandleInteract(kb);
            HandleThrowPreview(kb, mouse);

            if (kb.lKey.wasPressedThisFrame || kb.qKey.wasPressedThisFrame)
            {
                flashlightOn = !flashlightOn;
                if (Torch != null) Torch.enabled = flashlightOn;
                AudioSynth.Play("reload", 0.35f, 0.2f);
            }

            if (kb.xKey.wasPressedThisFrame) ToggleMask();

            if (kb.hKey.wasPressedThisFrame)
            {
                if (InventorySystem.Instance != null && InventorySystem.Instance.UseBestHealingItem(this))
                {
                    AudioSynth.Play("heal", 0.7f);
                    FloatingCombatText.Spawn(transform.position, "+HP", Palette.ExtractGreen);
                }
            }

            if (TopDownCameraRig.Instance != null)
            {
                float zoom = 1f;
                if (activeSlot != ActiveSlotType.Melee && ActiveGun != null)
                    zoom = ActiveGun.zoomLookAhead + (ActiveMods != null ? ActiveMods.ZoomBonus : 0f);
                TopDownCameraRig.Instance.aimMultiplier = zoom;
            }
        }

        /// <summary>Height of the floor the cat stands on; muzzle, chest and hands are measured from it.</summary>
        public float FloorY => RaidMaps.Here.LevelOf(transform);

        private float _aimRise; // metres up per metre ahead: 0 on level ground
        /// <summary>Where shots go: level with the body, tilted towards what is under the mouse when that is higher or lower.</summary>
        public Vector3 AimForward => Tilt(transform.forward);
        private Vector3 Tilt(Vector3 flat) => _aimRise == 0f ? flat : (flat + Vector3.up * _aimRise).normalized;

        // Guns are held this far to the right of the body's centre, with the muzzle this far ahead
        private const float GunSide = 0.46f, GunReach = 1.32f;

        /// <summary>How far the body turns left so that the barrel, not the nose, points at the crosshair.</summary>
        private float BarrelYaw(Vector3 aim)
        {
            if (activeSlot == ActiveSlotType.Melee || ActiveGun == null) return 0f;
            float distance = aim.magnitude;
            if (ActiveGun.blastRadius <= 0f)
            {
                // Whoever stands on the line of aim is what the shot is meant for, even with the mouse short of them or
                // past them. Too far is harmless, a bit right of centre at most; too near would cross over to the left.
                Vector3 chest = new Vector3(transform.position.x, FloorY + 1f, transform.position.z), way = Tilt(aim.normalized);
                float meant = 0f;
                if (ActiveGun.pierce > 0)
                {
                    foreach (RaycastHit h in Physics.RaycastAll(chest, way, ActiveGun.range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                        if (h.distance > meant && (h.collider.GetComponentInParent<EnemyAI>() != null || h.collider.GetComponentInParent<PracticeTarget>() != null)) meant = h.distance; // the last of a row
                }
                else if (Physics.Raycast(chest, way, out RaycastHit hit, ActiveGun.range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                    && hit.collider.GetComponentInParent<IDamageable>() != null)
                    meant = hit.distance;
                distance = meant > 0f ? meant + 0.4f : Mathf.Max(distance, 8f);
            }
            return -Mathf.Asin(GunSide / Mathf.Max(distance, 1.2f)) * Mathf.Rad2Deg;
        }

        private void HandleAimAndLaser(Mouse mouse)
        {
            if (_cam == null) _cam = Camera.main;
            Vector3 aimPoint = GetMouseWorldPoint(mouse);
            Vector3 dir = aimPoint - transform.position;
            dir.y = 0f;
            _aimRise = 0f;
            if (!RaidMaps.Here.Flat)
            {
                float rise = aimPoint.y - AimHeight - FloorY, run = Mathf.Max(1f, dir.magnitude - GunReach);
                if (Mathf.Abs(rise) > 0.03f) _aimRise = Mathf.Clamp(rise / run, -1f, 1f);
            }
            if (dir.sqrMagnitude > 0.04f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir) * Quaternion.Euler(0f, currentRecoilYaw + BarrelYaw(dir), 0f);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 22f * Time.deltaTime);
            }

            if (_rig.laserLine != null)
            {
                bool showLaser = !_rig.Swing.Active && activeSlot != ActiveSlotType.Melee && ActiveGun != null && ((ActiveMods != null && ActiveMods.HasLaser) || ActiveGun.hasLaser);
                _rig.laserLine.enabled = showLaser;
                if (showLaser)
                {
                    float range = ActiveGun.range * (ActiveMods != null ? ActiveMods.RangeMult : 1f);
                    Vector3 origin = _rig.weaponMount.position + _rig.weaponMount.forward * 0.7f;
                    Vector3 end = origin + AimForward * Mathf.Min(22f, range);
                    if (Physics.Raycast(origin, AimForward, out RaycastHit hit, Mathf.Min(22f, range), Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                        end = hit.point;
                    _rig.laserLine.SetPosition(0, origin);
                    _rig.laserLine.SetPosition(1, end);
                }
            }
        }

        private void HandleMovement(Keyboard kb)
        {
            Vector2 move = Vector2.zero;
            if (kb.wKey.isPressed) move.y += 1f;
            if (kb.sKey.isPressed) move.y -= 1f;
            if (kb.aKey.isPressed) move.x -= 1f;
            if (kb.dKey.isPressed) move.x += 1f;
            move = Vector2.ClampMagnitude(move, 1f);
            if (_heldTimer > 0f)
            {
                _heldTimer -= Time.deltaTime;
                move = Vector2.zero;
            }
            Vector3 feet = new Vector3(transform.position.x, FloorY, transform.position.z);
            bool wading = RaidMaps.Here.Wades(feet);

            isCrouching = kb.leftCtrlKey.isPressed || kb.cKey.isPressed;

            if (kb.spaceKey.wasPressedThisFrame && _dodgeCooldown <= 0f && stamina >= 22f && move.sqrMagnitude > 0.05f)
            {
                _dodgeTimer = dodgeDuration;
                _dodgeCooldown = 0.52f;
                _invulnTimer = dodgeDuration + 0.10f;
                _dodgeDir = new Vector3(move.x, 0f, move.y).normalized;
                stamina -= 22f;
                AudioSynth.Play("swing", 0.45f, 0.1f);
            }

            Vector3 velocity;
            if (_dodgeTimer > 0f)
            {
                _dodgeTimer -= Time.deltaTime;
                velocity = _dodgeDir * dodgeSpeed;
            }
            else
            {
                float weightMult = InventorySystem.Instance != null ? InventorySystem.Instance.GetWeightSpeedMultiplier() : 1f;
                bool aiming = Mouse.current.rightButton.isPressed && activeSlot != ActiveSlotType.Melee;
                float heavyGun = activeSlot != ActiveSlotType.Melee && ActiveGun != null ? ActiveGun.moveMult : 1f;
                float spd = (isCrouching ? crouchSpeed : baseMoveSpeed) * weightMult * heavyGun * (aiming ? 0.74f : 1f) * (wading ? 0.86f : 1f);
                if (!isCrouching) spd *= 1f + InventorySystem.CharmPower(CharmId.Wind);
                velocity = new Vector3(move.x, 0f, move.y) * spd;

                if (move.sqrMagnitude > 0.1f && !isCrouching)
                {
                    _stepNoiseTimer -= Time.deltaTime;
                    if (_stepNoiseTimer <= 0f)
                    {
                        _stepNoiseTimer = 0.45f;
                        bool twigs = TwigPatch.Under(feet);
                        if (twigs) AudioSynth.PlayAt("twig", transform.position, 0.6f, 0.15f);
                        else if (wading) AudioSynth.PlayAt("splash", transform.position, 0.35f, 0.15f);
                        NoiseSystem.Emit(transform.position, (twigs ? TwigPatch.NoiseRadius : 5.5f) * (1f - InventorySystem.Skill(SkillId.Steps)), gameObject, twigs, soft: true);
                    }
                }
            }

            velocity.y = -FallSpeed();
            _cc.Move(velocity * Time.deltaTime);

            if (_rig != null && _rig.bodyRoot != null)
                _rig.bodyRoot.localScale = Vector3.Lerp(_rig.bodyRoot.localScale, isCrouching ? new Vector3(1.06f, 0.80f, 1.06f) : Vector3.one, 12f * Time.deltaTime);
        }

        private const float LedgeHeight = 0.45f; // lower than this is a step, not a drop
        private float _falling;

        /// <summary>Pressed to the ground on slopes; off a ledge the cat drops faster and faster and lands with a thud.</summary>
        private float FallSpeed()
        {
            RaidMapDef map = RaidMaps.Here;
            if (map.Flat) return 9.8f;
            float above = FloorY - map.GroundBelow(transform.position, 0.3f);
            if (above > LedgeHeight || (_falling > 0f && above > 0.1f)) return _falling = Mathf.Min(16f, _falling + 24f * Time.deltaTime);
            if (_falling > 3f)
            {
                Fx.Dust(Blast.Ground(transform.position), 7, 2.6f, 0.7f, Fx.Faded(Palette.FloorTile, 0.45f));
                AudioSynth.Play("melee_hit", 0.3f);
                TopDownCameraRig.Shake(0.09f, 0.08f);
                NoiseSystem.Emit(transform.position, 7f, gameObject, false, soft: true);
            }
            _falling = 0f;
            return 9.8f;
        }

        private void HandleSlots(Keyboard kb)
        {
            if (kb.digit1Key.wasPressedThisFrame) SwitchSlot(ActiveSlotType.PrimaryGun);
            if (kb.digit2Key.wasPressedThisFrame) SwitchSlot(ActiveSlotType.SecondaryGun);
            if (kb.digit3Key.wasPressedThisFrame || kb.vKey.wasPressedThisFrame) SwitchSlot(ActiveSlotType.Melee);
            if (kb.digit4Key.wasPressedThisFrame) selectedThrowIndex = 0;
            if (kb.digit5Key.wasPressedThisFrame) selectedThrowIndex = 1;
            if (kb.digit6Key.wasPressedThisFrame) selectedThrowIndex = 2;
        }

        public void CancelReload()
        {
            isReloading = false;
            reloadProgress = 0f;
            activeReloadLocked = false;
        }

        /// <summary>Rounds in the bags that fit this gun, without those already in the magazine.</summary>
        public int ReserveAmmo(GunDef gun) => gun != null && InventorySystem.Instance != null ? InventorySystem.Instance.CountInRaidBags(gun.AmmoId) : 0;

        /// <summary>The bunker armoury tops up magazines for free; out in the streets only carried rounds count.</summary>
        private static bool FreeAmmo => GameManager.Instance != null && GameManager.Instance.InBunker;

        /// <summary>Full magazines are on the house, except for scarce rounds: those come out of the player's own stock.</summary>
        public int LoadForRaid(GunDef gun, GunModState mods)
        {
            int mag = EffectiveMagSize(gun, mods);
            var inv = InventorySystem.Instance;
            if (gun == null || inv == null || !ItemCatalog.Get(gun.AmmoId).scarce) return mag;
            mag = Mathf.Min(mag, inv.CountTotal(gun.AmmoId));
            if (mag > 0) inv.ConsumeItemFromAnyStorage(gun.AmmoId, mag);
            return mag;
        }

        private void StartReload(GunDef gun)
        {
            CancelReload();
            _burstLeft = 0;
            if (!FreeAmmo && ReserveAmmo(gun) <= 0)
            {
                AudioSynth.Play("reload", 0.3f, 0.3f);
                GameManager.Instance?.PushToast("Hết đạn dự trữ cho súng này:", gun.AmmoId);
                return;
            }
            isReloading = true;
            AudioSynth.Play("reload", 0.35f, 0.2f);
        }

        /// <summary>Only the missing rounds are taken; what is still in the magazine is never lost.</summary>
        private void FinishReload(int maxMag)
        {
            int missing = Mathf.Max(0, maxMag - ActiveAmmo);
            if (ActiveGun.loadsSingly) missing = Mathf.Min(1, missing);
            if (!FreeAmmo)
            {
                missing = Mathf.Min(missing, ReserveAmmo(ActiveGun));
                InventorySystem.Instance?.ConsumeFromRaidBags(ActiveGun.AmmoId, missing);
            }
            ActiveAmmo += missing;
            CancelReload();
            if (ActiveGun.loadsSingly && missing > 0 && ActiveAmmo < maxMag && (FreeAmmo || ReserveAmmo(ActiveGun) > 0)) isReloading = true; // on to the next round
        }

        public void SwitchSlot(ActiveSlotType slot)
        {
            activeSlot = slot;
            CancelReload();
            _burstLeft = 0;
            _isChargingHeavy = false;
            _rig?.Swing.CancelCharge();
            _recoil.Reset();
            currentRecoilYaw = reticleRecoilPulse = 0f;
            UpdateWeaponVisual();
            AudioSynth.Play("reload", 0.35f, 0.15f);
        }

        public void UpdateWeaponVisual()
        {
            if (_rig == null) return;
            _rig.RefreshLoadoutVisuals(ActiveGun, ActiveMods, equippedMelee, equippedArmor, activeSlot == ActiveSlotType.Melee);
        }

        private void HandleCombat(Keyboard kb, Mouse mouse)
        {
            if (activeSlot != ActiveSlotType.Melee && ActiveGun != null)
            {
                GunDef gun = ActiveGun;
                GunModState mods = ActiveMods;
                int maxMag = EffectiveMagSize(gun, mods);
                float spreadMult = mods != null ? mods.SpreadMult : 1f;
                bool focusing = mouse.rightButton.isPressed;
                float recSpeed = gun.recoilRecovery * (focusing ? 1.25f : 1f);

                float targetMinSpread = gun.spreadMin * spreadMult * (focusing ? 0.62f : 1f);
                currentSpread = Mathf.Lerp(currentSpread, targetMinSpread, recSpeed * 0.7f * Time.deltaTime);
                _recoil.Tick(gun, Time.deltaTime, focusing);
                currentRecoilYaw = _recoil.Yaw;
                reticleRecoilPulse = Mathf.Lerp(reticleRecoilPulse, 0f, 14f * Time.deltaTime);

                if (isReloading && gun.loadsSingly && ActiveAmmo > 0 && mouse.leftButton.wasPressedThisFrame) CancelReload();
                if (isReloading)
                {
                    if (kb.rKey.wasPressedThisFrame && !activeReloadLocked)
                    {
                        if (reloadProgress >= 0.45f && reloadProgress <= 0.72f)
                        {
                            FinishReload(maxMag);
                            AudioSynth.Play("rare", 0.55f);
                            FloatingCombatText.Spawn(transform.position, "NẠP NHANH!", Palette.UiAccent, 0.6f);
                            return;
                        }
                        activeReloadLocked = true;
                    }

                    float spookPenalty = 1f + (spooked / 280f);
                    float modReload = mods != null ? mods.ReloadMult : 1f;
                    reloadProgress += Time.deltaTime / (gun.reloadTime * modReload * spookPenalty * (1f - InventorySystem.Skill(SkillId.Reload)));
                    if (reloadProgress >= 1f)
                    {
                        FinishReload(maxMag);
                        AudioSynth.Play("reload", 0.6f, 0.05f);
                    }
                    return;
                }

                if (kb.rKey.wasPressedThisFrame && ActiveAmmo < maxMag)
                {
                    StartReload(gun);
                    return;
                }

                if (kb.fKey.wasPressedThisFrame && _meleeCooldown <= 0f)
                {
                    PerformMeleeStrike(false);
                    return;
                }

                if (gun.burst > 1 && mouse.leftButton.wasPressedThisFrame && _fireCooldown <= 0f) _burstLeft = gun.burst;
                bool trigger = gun.autoFire ? mouse.leftButton.isPressed : gun.burst > 1 ? _burstLeft > 0 : mouse.leftButton.wasPressedThisFrame;
                if (trigger && _fireCooldown <= 0f && !_isAimingThrow && !_rig.Swing.Busy)
                {
                    if (ActiveAmmo <= 0)
                    {
                        _fireCooldown = 0.35f; // a held trigger clicks, it does not rattle
                        StartReload(gun);
                        return;
                    }
                    FireGun(gun, mods);
                }
            }
            else if (equippedMelee != null)
            {
                if (mouse.leftButton.wasPressedThisFrame && _meleeCooldown <= 0f)
                {
                    _isChargingHeavy = true;
                    _heavyCharge = 0f;
                }
                if (_isChargingHeavy && mouse.leftButton.isPressed)
                {
                    _heavyCharge += Time.deltaTime;
                    if (_heavyCharge > 0.09f) _rig.Swing.Charge(equippedMelee, (_heavyCharge - 0.09f) / 0.26f); // a tap does not raise the weapon
                }
                if (_isChargingHeavy && mouse.leftButton.wasReleasedThisFrame)
                {
                    bool heavy = _heavyCharge >= 0.35f;
                    _rig.Swing.CancelCharge();
                    PerformMeleeStrike(heavy);
                    _isChargingHeavy = false;
                }
            }
        }

        private void FireGun(GunDef gun, GunModState mods)
        {
            ActiveAmmo--;
            _fireCooldown = 60f / gun.rpm;
            if (gun.burst > 1 && --_burstLeft <= 0) _fireCooldown = gun.burstPause;
            _rig.Swing.Stop();
            Vector3 muzzle = transform.position + transform.rotation * new Vector3(GunSide, 0f, GunReach);
            muzzle.y = FloorY + 1.0f;
            Vector3 breech = muzzle - transform.forward * GunReach;
            if (Physics.Raycast(breech, transform.forward, out RaycastHit close, GunReach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && (close.collider.GetComponentInParent<EnemyAI>() != null || !RaidMaps.Here.Flat)) // or against a cliff: not from inside it
                muzzle = close.point - transform.forward * 0.05f; // pressed against someone: the shot must not start behind them

            float dmg = gun.damage * (mods != null ? mods.DamageMult : 1f);
            int pen = Mathf.Clamp(gun.armorPen + (mods != null ? mods.ArmorPenBonus : 0), 0, 5);
            float range = gun.range * (mods != null ? mods.RangeMult : 1f);
            bool silenced = gun.IsSilenced(mods);
            Color tracerCol = gun.isEmpShock ? Palette.ArmorBlue : Palette.LanternAmber;

            if (gun.blastRadius > 0f)
            {
                Vector3 target = LauncherTarget(gun, range);
                Vector3 aside = Quaternion.Euler(0f, Random.Range(-currentSpread, currentSpread), 0f) * (target - transform.position);
                Vector3 at = transform.position + aside;
                at.y = RaidMaps.Here.Top(at.x, at.z);
                LauncherShell.Fire(gun, muzzle, at, dmg, gameObject);
                Fx.Smoke(muzzle, transform.forward * 1.5f, Fx.Faded(Palette.SmokeGray, 0.5f), 0.7f, 0.6f);
            }
            for (int i = 0; i < gun.pellets && gun.blastRadius <= 0f; i++)
            {
                float yaw = Random.Range(-currentSpread, currentSpread);
                Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * AimForward;
                Projectile.Spawn(muzzle, dir, gun.bulletSpeed, range, dmg, pen, gun.pellets > 1 ? 4.5f : gun.piercesCover ? 8f : 1.5f, gameObject, true, tracerCol, gun.isEmpShock, gun);
            }

            float recoilMult = (mods != null ? mods.RecoilMult : 1f)
                * (isCrouching ? 0.80f : 1f)
                * (Mouse.current != null && Mouse.current.rightButton.isPressed ? 0.78f : 1f)
                * (1f - InventorySystem.CharmPower(CharmId.Steady));

            float kick = gun.recoilKick * recoilMult;
            currentSpread = Mathf.Min(gun.spreadMax, currentSpread + gun.bloomPerShot * recoilMult);

            // The crosshair is thrown off the mouse for the next shot: a little each time, more in a long burst
            _recoil.Shot(gun, recoilMult);
            reticleRecoilPulse = Mathf.Min(12f, reticleRecoilPulse + kick * 3.8f);

            // Physical 3D gun kickback + directional camera spring pushback
            _rig.TriggerWeaponRecoil(kick, gun.recoilRecovery);
            TopDownCameraRig.Kick(transform.forward, kick);
            TopDownCameraRig.Shake(gun.recoilShake * recoilMult, 0.07f);

            if (!silenced) HitSpark.Spawn(muzzle, tracerCol, 2);
            if (gun.piercesCover)
            {
                Fx.Glow(muzzle, Palette.FlashlightWarm, 2.6f, 0.09f);
                Fx.Dust(Blast.Ground(muzzle), 7, 3.4f, 0.9f, Fx.Faded(Palette.FloorTile, 0.45f));
            }
            AudioSynth.Play(silenced ? "silenced" : gun.sfxKey, 0.65f);
            if (!string.IsNullOrEmpty(gun.actionSfx)) StartCoroutine(WorkTheBolt(gun));

            float noise = gun.NoiseWith(mods);
            NoiseSystem.Emit(transform.position, noise, gameObject, true);
        }

        private IEnumerator WorkTheBolt(GunDef gun)
        {
            yield return new WaitForSeconds(0.4f);
            if (IsAlive && ActiveGun == gun && activeSlot != ActiveSlotType.Melee) AudioSynth.Play(gun.actionSfx, 0.5f, 0.05f);
        }

        /// <summary>Where a fired grenade comes down: under the crosshair, within range.</summary>
        private Vector3 LauncherTarget(GunDef gun, float range)
        {
            Vector3 flat = _cam != null && Mouse.current != null ? GetMouseWorldPoint(Mouse.current) - transform.position : transform.forward * 8f;
            flat.y = 0f;
            float ahead = Mathf.Clamp(flat.magnitude, 1.6f, range);
            return transform.position + transform.right * GunSide + transform.forward * Mathf.Sqrt(ahead * ahead - GunSide * GunSide);
        }

        private void PerformMeleeStrike(bool heavy)
        {
            _burstLeft = 0;
            if (equippedMelee == null) return;
            float stamCost = heavy ? equippedMelee.staminaHeavy : equippedMelee.staminaLight;
            if (stamina < stamCost) return;
            stamina -= stamCost;
            _meleeCooldown = equippedMelee.attackCooldown * (heavy ? 1.25f : 1f);

            MeleeDef weapon = equippedMelee;
            Vector3 from = transform.position;
            _swingSide = heavy || Time.time - _lastSwing > 1.1f ? 1 : -_swingSide; // quick blows go back and forth
            _lastSwing = Time.time;
            if (heavy && weapon.pattern == MeleePattern.IaiDash && weapon.dashDistance > 0f)
            {
                StartCoroutine(DashRoutine(transform.forward, weapon.dashDistance));
                Fx.Dust(Blast.Ground(from), 7, 3f, 0.8f, Fx.Faded(Palette.FloorTile, 0.45f));
            }
            NoiseSystem.Emit(transform.position, weapon.noiseRadius, gameObject, false);
            _rig.Swing.Begin(weapon, heavy, _swingSide, () => LandMeleeStrike(weapon, heavy, from));
        }

        /// <summary>Blows reach no further up or down than this.</summary>
        public const float MeleeHeight = 1.25f;

        private readonly List<EnemyAI> _struck = new List<EnemyAI>();

        /// <summary>The blade reaches the middle of its strike: everyone in its way is hit once.</summary>
        private void LandMeleeStrike(MeleeDef weapon, bool heavy, Vector3 from)
        {
            if (!IsAlive || this == null) return;
            Vector3 here = transform.position, chest = here + Vector3.up;
            bool dashed = heavy && weapon.dashDistance > 0f;
            if (dashed) LightningArc.Spawn(from + Vector3.up * 0.9f, here + Vector3.up * 0.9f, Palette.UiAccent, 0.22f, 0.3f, 0f);

            _struck.Clear();
            foreach (EnemyAI enemy in EnemyAI.ActiveEnemies)
            {
                if (enemy == null || !enemy.IsAlive) continue;
                Vector3 to = enemy.transform.position - here;
                to.y = 0f;
                bool inArc = to.magnitude <= weapon.reach + 0.8f && Vector3.Angle(transform.forward, to) <= weapon.arcAngle * 0.6f;
                if (Mathf.Abs(enemy.FloorY - FloorY) > MeleeHeight) continue; // on another level
                if (!inArc && !(dashed && NearPath(enemy.transform.position, from, here, 1.4f))) continue;
                if (!WallBetween(chest, enemy.transform.position + Vector3.up)) _struck.Add(enemy);
            }

            foreach (EnemyAI enemy in _struck)
            {
                Vector3 at = enemy.transform.position, to = at - here;
                to.y = 0f;
                Vector3 dir = to.sqrMagnitude > 0.01f ? to.normalized : transform.forward;
                bool stealthBackstab = isCrouching && enemy.IsUnaware;
                float dmg = (heavy ? weapon.heavyDamage : weapon.lightDamage) * (stealthBackstab ? weapon.stealthMultiplier : 1f) * (1f + InventorySystem.CharmPower(CharmId.Claw));
                if (weapon.isElectricStun && enemy.IsRobotic) dmg *= 2.2f;

                if (stealthBackstab)
                    FloatingCombatText.Spawn(at, $"ÁM SÁT! {Mathf.RoundToInt(dmg)}", Palette.UiAccent, 0.9f);

                Vector3 spot = at + Vector3.up * 1.05f - dir * 0.35f;
                Fx.Impact(spot, dir, weapon.isElectricStun ? Palette.ArmorBlue : heavy ? Palette.UiAccent : Palette.FlashlightWarm, heavy);
                if (weapon.isElectricStun)
                    for (int i = 0; i < 3; i++)
                        LightningArc.Spawn(spot, at + new Vector3(Random.Range(-0.6f, 0.6f), Random.Range(0.2f, 1.9f), Random.Range(-0.6f, 0.6f)), Palette.ArmorBlue, 0.28f, 0.07f, 0.3f);

                enemy.TakeDamage(dmg, heavy ? 3 : 2, at, dir, weapon.knockback * (heavy ? 1.4f : 1f), gameObject);
                if (weapon.isElectricStun) enemy.ApplyEmpShock(1.8f);
                else if (heavy || weapon.blocksBackShots || weapon.id == "melee_bat") enemy.ApplyStun(0.85f);
                GameManager.Instance.RecordMeleeKillCheck(enemy);
            }

            int dummies = 0;
            foreach (PracticeTarget target in PracticeTarget.All)
            {
                Vector3 to = target.transform.position - here;
                to.y = 0f;
                if (!target.IsAlive || to.magnitude > weapon.reach + 0.8f || Vector3.Angle(transform.forward, to) > weapon.arcAngle * 0.6f) continue;
                Vector3 spot = target.transform.position + Vector3.up * 0.75f - to.normalized * 0.3f;
                Fx.Impact(spot, to.normalized, heavy ? Palette.UiAccent : Palette.FlashlightWarm, heavy);
                target.TakeDamage((heavy ? weapon.heavyDamage : weapon.lightDamage) * (1f + InventorySystem.CharmPower(CharmId.Claw)), heavy ? 3 : 2, spot, to.normalized, 0f, gameObject);
                dummies++;
            }

            if (_struck.Count > 0 || dummies > 0)
            {
                AudioSynth.Play(weapon.blocksBackShots ? "clang" : weapon.isElectricStun ? "zap" : "melee_hit", 0.85f);
                TopDownCameraRig.Shake(heavy ? 0.25f : 0.12f, 0.1f);
                StartCoroutine(Hitstop(heavy ? 0.07f : 0.03f));
            }
            else if (Physics.Raycast(chest, transform.forward, out RaycastHit wall, weapon.reach * 0.85f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && wall.collider.GetComponentInParent<EnemyAI>() == null)
            {
                Fx.SparkFan(wall.point, wall.normal, Palette.LanternAmber, 7, 6f);
                AudioSynth.Play("clang", 0.3f, 0.12f);
            }
            if (heavy && weapon.pattern == MeleePattern.HeavySlam)
                Blast.Slam(here + transform.forward * (0.9f + weapon.heldLength * 0.75f));
        }

        private static bool NearPath(Vector3 p, Vector3 a, Vector3 b, float reach)
        {
            p.y = a.y = b.y = 0f;
            Vector3 ab = b - a;
            float t = ab.sqrMagnitude > 0.01f ? Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            return (p - a - ab * t).magnitude <= reach;
        }

        /// <summary>Blows do not reach through walls; other cats in between do not count.</summary>
        private static bool WallBetween(Vector3 a, Vector3 b)
        {
            foreach (RaycastHit hit in Physics.RaycastAll(a, (b - a).normalized, Vector3.Distance(a, b), Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                if (hit.collider.GetComponentInParent<EnemyAI>() == null && hit.collider.GetComponentInParent<PlayerController>() == null) return true;
            return false;
        }

        private IEnumerator DashRoutine(Vector3 dir, float dist)
        {
            float elapsed = 0f;
            float dur = 0.14f;
            while (elapsed < dur)
            {
                _cc.Move(dir * (dist / dur) * Time.deltaTime);
                elapsed += Time.deltaTime;
                yield return null;
            }
        }

        private IEnumerator Hitstop(float duration)
        {
            Time.timeScale = 0.18f;
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = 1f;
        }

        private void HandleThrowPreview(Keyboard kb, Mouse mouse)
        {
            ThrowableDef thr = throwSlots[selectedThrowIndex];
            bool holding = kb.gKey.isPressed && thr != null && throwCounts[selectedThrowIndex] > 0;
            _isAimingThrow = holding;
            _throwArc.enabled = holding;
            if (kb.gKey.wasPressedThisFrame && holding) AudioSynth.Play("pin", 0.5f, 0.05f);
            if (!kb.gKey.wasReleasedThisFrame) _rig.AimThrow(holding ? thr.id : null);

            if (holding)
            {
                Vector3 start = transform.position + Vector3.up * 1.1f;
                Vector3 target = GetMouseWorldPoint(mouse);
                Vector3 flat = target - transform.position;
                flat.y = 0f;
                if (flat.magnitude > thr.maxRange) target = transform.position + flat.normalized * thr.maxRange;
                target.y = RaidMaps.Here.Top(target.x, target.z) + 0.1f;

                for (int i = 0; i < _throwArc.positionCount; i++)
                {
                    float t = i / (float)(_throwArc.positionCount - 1);
                    Vector3 p = Vector3.Lerp(start, target, t);
                    p.y += Mathf.Sin(t * Mathf.PI) * 3.0f;
                    _throwArc.SetPosition(i, p);
                }
                DrawBlastRing(target, thr.radius);
            }

            bool launcher = !holding && activeSlot != ActiveSlotType.Melee && ActiveGun != null && ActiveGun.blastRadius > 0f;
            if (launcher) DrawBlastRing(LauncherTarget(ActiveGun, ActiveGun.range * ActiveMods.RangeMult), ActiveGun.blastRadius);
            _blastRing.enabled = holding || launcher;

            if (kb.gKey.wasReleasedThisFrame && thr != null && throwCounts[selectedThrowIndex] > 0)
            {
                throwCounts[selectedThrowIndex]--;
                Vector3 target = GetMouseWorldPoint(mouse);
                Vector3 flat = target - transform.position;
                flat.y = 0f;
                if (flat.magnitude > thr.maxRange) target = transform.position + flat.normalized * thr.maxRange;
                target.y = RaidMaps.Here.Top(target.x, target.z);
                ThrownGrenade.Spawn(thr, _rig.ThrowPoint, target, gameObject);
                _rig.ReleaseThrow();
                AudioSynth.Play("swing", 0.55f);
                if (thr.type == ThrowableType.Smoke) GameManager.Instance?.RecordSmokeUsed();
            }
        }

        /// <summary>Circle on the ground showing how far the grenade reaches.</summary>
        private void DrawBlastRing(Vector3 center, float radius)
        {
            for (int i = 0; i < _blastRing.positionCount; i++)
            {
                float a = i / (float)_blastRing.positionCount * Mathf.PI * 2f;
                float x = center.x + Mathf.Cos(a) * radius, z = center.z + Mathf.Sin(a) * radius;
                _blastRing.SetPosition(i, new Vector3(x, RaidMaps.Here.Top(x, z) + 0.12f, z));
            }
        }

        /// <summary>Whatever was being done by holding the key stops, with its noise.</summary>
        private void LetGo()
        {
            _holdingTarget = null;
            _holdTimer = 0f;
            _foundHeld = false;
            _foundHold = 0f;
            interactHoldProgress = 0f;
        }

        private bool Carries(GunDef gun) => gun != null && (gun == primaryGun || gun == secondaryGun);

        /// <summary>A gun was just found in the streets: for a moment it can be taken in hand without opening the bags.</summary>
        public void OfferGun(string gunId)
        {
            GunDef gun = ArsenalCatalog.GetGun(gunId);
            if (gun == null || Carries(gun) || GameManager.Instance == null || !GameManager.Instance.IsRaidActive) return;
            _foundGun = gun;
            _foundUntil = Time.time + FoundSeconds;
            _foundHold = 0f;
            _foundHeld = false;
        }

        /// <summary>True while [E] is being held for the found gun, nothing else reacts to the key then.</summary>
        private bool TakeFoundGun(Keyboard kb)
        {
            if (_foundGun == null) return false;
            // A hold that was begun in time may be finished; at home or with the gun in hand already there is nothing to take
            bool over = Carries(_foundGun) || GameManager.Instance == null || !GameManager.Instance.IsRaidActive || (!_foundHeld && Time.time > _foundUntil);
            if (over || !kb.eKey.isPressed)
            {
                if (_foundHeld) LetGo();
                if (over) _foundGun = null;
                return false;
            }
            if (!_foundHeld) return false;
            currentInteractPrompt = "[Giữ E] Cầm luôn";
            currentInteractIcons = new[] { _foundGun.id };
            _foundHold += Time.deltaTime;
            interactHoldProgress = Mathf.Clamp01(_foundHold / FoundHoldSeconds);
            if (_foundHold < FoundHoldSeconds) return true;

            GunDef gun = _foundGun;
            _foundGun = null;
            _foundHeld = false;
            interactHoldProgress = 0f;
            InventorySystem.Instance.BuyOrEquipGun(gun, activeSlot != ActiveSlotType.SecondaryGun); // the old one stays in the owned list
            GameManager.Instance?.PushToast(ActiveAmmo > 0 ? "Đã cầm súng mới! Súng cũ vẫn còn ở tab Độ Súng." : "Đã cầm súng mới, băng đang trống: bấm [R] nạp đạn! Súng cũ vẫn còn ở tab Độ Súng.", gun.id);
            return true;
        }

        private void HandleInteract(Keyboard kb)
        {
            _nearbyCrate = null;
            _nearbyPickup = null;
            _nearbyStation = null;
            _nearbyMapInteractable = null;
            currentInteractPrompt = "";
            currentInteractIcons = null;
            currentInteractItem = null;
            if (LayTrap(kb) || TakeFoundGun(kb)) return;

            float bestCrate = 3.0f;
            float bestPickup = 2.6f, bestDropped = 2.6f;
            GroundPickup dropped = null; // left behind to make room for something: only when nothing else lies here
            float bestMapInt = 3.4f;
            float bestStation = 3.0f;
            foreach (var col in Physics.OverlapSphere(transform.position, 3.3f))
            {
                var pickup = col.GetComponentInParent<GroundPickup>();
                if (pickup != null && !pickup.IsPickedUp && !SealedRoom.Bars(pickup.transform.position, transform.position))
                {
                    float d = Vector3.Distance(transform.position, pickup.transform.position);
                    if (pickup.JustDropped) { if (d < bestDropped) { bestDropped = d; dropped = pickup; } }
                    else if (d < bestPickup) { bestPickup = d; _nearbyPickup = pickup; }
                }

                var crate = col.GetComponentInParent<LootCrate>();
                if (crate != null && !crate.IsEmpty && !SealedRoom.Bars(crate.transform.position, transform.position))
                {
                    float d = Vector3.Distance(transform.position, crate.transform.position);
                    if (d < bestCrate) { bestCrate = d; _nearbyCrate = crate; }
                }

                var mapInt = col.GetComponentInParent<MapInteractable>();
                if (mapInt != null && !string.IsNullOrEmpty(mapInt.GetPrompt(this)))
                {
                    float d = Vector3.Distance(transform.position, mapInt.transform.position);
                    if (d < bestMapInt) { bestMapInt = d; _nearbyMapInteractable = mapInt; }
                }

                var st = col.GetComponentInParent<BunkerStation>();
                if (st != null)
                {
                    float d = Vector3.Distance(transform.position, st.transform.position);
                    if (d < bestStation) { bestStation = d; _nearbyStation = st; }
                }
            }

            if (_nearbyPickup == null) _nearbyPickup = dropped;
            // A letter can always be read again and some things cannot be used yet: neither gets in the way of a crate that is nearer
            if (_nearbyCrate != null && bestCrate < bestMapInt && _nearbyMapInteractable != null
                && (_nearbyMapInteractable is LoreNote ? LoreNote.Reading != _nearbyMapInteractable : !_nearbyMapInteractable.CanInteract(this))) _nearbyMapInteractable = null;
            if (_nearbyMapInteractable != _holdingTarget) LetGo();
            // Something was left behind to make room for what is in reach here: that comes first until the cat has walked away
            if (_nearbyPickup != null && _nearbyPickup.JustDropped
                && ((_nearbyCrate != null && (!_nearbyCrate.NeedsUnlock || _nearbyCrate.CanUnlock(this)))
                    || (_nearbyMapInteractable != null && !(_nearbyMapInteractable is LoreNote) && _nearbyMapInteractable.CanInteract(this)))) _nearbyPickup = null;

            if (_nearbyPickup != null)
            {
                LetGo();
                ItemDef item = _nearbyPickup.Item;
                bool gun = item != null && !string.IsNullOrEmpty(item.unlocksGunId) && !Carries(ArsenalCatalog.GetGun(item.unlocksGunId));
                currentInteractPrompt = gun ? "[E] Nhặt, giữ để cầm luôn" : _nearbyPickup.Count > 1 ? $"[E] Nhặt ×{_nearbyPickup.Count}" : "[E] Nhặt";
                currentInteractItem = item;
                if (kb.eKey.wasPressedThisFrame)
                {
                    _nearbyPickup.PickUp();
                    _foundHeld = gun && _foundGun != null; // still holding the key takes it in hand
                }
            }
            else if (_nearbyMapInteractable != null)
            {
                currentInteractPrompt = _nearbyMapInteractable.GetPrompt(this);
                currentInteractIcons = _nearbyMapInteractable.GetPromptIcons(this);
                if (_nearbyMapInteractable.CanInteract(this))
                {
                    float holdDur = _nearbyMapInteractable.GetHoldDuration(this);
                    if (_nearbyMapInteractable.SkillSpeedsUp) holdDur *= 1f - InventorySystem.Skill(SkillId.Hands);
                    if (holdDur <= 0.05f)
                    {
                        if (kb.eKey.wasPressedThisFrame)
                            _nearbyMapInteractable.Interact(this);
                    }
                    else
                    {
                        if (kb.eKey.wasPressedThisFrame)
                        {
                            _holdingTarget = _nearbyMapInteractable;
                            _holdTimer = 0f;
                            _nearbyMapInteractable.OnHoldStart(this);
                        }
                        if (kb.eKey.isPressed && _holdingTarget == _nearbyMapInteractable)
                        {
                            _holdTimer += Time.deltaTime;
                            interactHoldProgress = Mathf.Clamp01(_holdTimer / holdDur);
                            if (_holdTimer >= holdDur)
                            {
                                LetGo();
                                _nearbyMapInteractable.Interact(this);
                            }
                        }
                        else LetGo();
                    }
                }
            }
            else if (_nearbyCrate != null)
            {
                bool shut = _nearbyCrate.NeedsUnlock && !_nearbyCrate.CanUnlock(this);
                if (shut) currentInteractIcons = _nearbyCrate.UnlockItemIds();
                currentInteractPrompt = shut
                    ? $"[Khóa] {_nearbyCrate.crateName} — cần"
                    : (_nearbyCrate.RemainingCount > 0
                        ? $"[E] Lấy nốt {_nearbyCrate.RemainingCount} món trong {_nearbyCrate.crateName}"
                        : $"[E] Mở {_nearbyCrate.crateName}");
                if (kb.eKey.wasPressedThisFrame)
                {
                    GunDef before = _foundGun;
                    _nearbyCrate.OpenCrate(this);
                    _foundHeld = _foundGun != null && _foundGun != before; // still holding the key takes it in hand
                }
            }
            else if (_nearbyStation != null)
            {
                StationDef built = StationCatalog.Get(_nearbyStation.station); // null for what does not have to be built
                currentInteractPrompt = $"[E] {(built == null ? _nearbyStation.stationLabel : InventorySystem.Instance.StationLevel(built.id) > 0 ? built.label : built.buildLabel)}";
                if (kb.eKey.wasPressedThisFrame)
                {
                    if (_nearbyStation.station != StationId.None) GameManager.Instance.OpenStation(_nearbyStation.station);
                    else GameManager.Instance.OpenBunkerTab(_nearbyStation.targetTabIndex);
                }
            }
            else if (_foundGun != null)
            {
                currentInteractPrompt = "[Giữ E] Cầm luôn";
                currentInteractIcons = new[] { _foundGun.id };
                if (kb.eKey.wasPressedThisFrame) _foundHeld = true;
            }
        }

        public void EquipArmor(ArmorDef armor)
        {
            equippedArmor = armor;
            armorPoints = armor.maxArmorPoints;
            UpdateWeaponVisual();
        }

        public void ApplyMealBuff(MealBuffDef meal)
        {
            activeMeal = meal;
            mealTimer = InventorySystem.Instance != null ? InventorySystem.Instance.MealDuration(meal) : meal.duration;
            FloatingCombatText.Spawn(transform.position, "BUFF!", Palette.ExtractGreen, 1.3f, meal.id);
        }

        private static Vector3 CameraJolt => TopDownCameraRig.Instance != null ? TopDownCameraRig.Instance.Jolt : Vector3.zero;

        private const float AimHeight = 0.8f; // the mouse points at bodies, not at the floor

        public Vector3 GetMouseWorldPoint(Mouse mouse)
        {
            if (_cam == null) return transform.position + transform.forward * 5f;
            Ray ray = _cam.ScreenPointToRay(mouse.position.ReadValue());
            ray.origin -= CameraJolt; // a shaking picture does not shake the hands
            RaidMapDef map = RaidMaps.Here;
            if (!map.Flat && Physics.Raycast(ray, out RaycastHit hit, 60f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                // Someone near an edge is meant, not the lower ground that the mouse shows behind them
                var enemy = hit.collider.GetComponentInParent<EnemyAI>();
                if (enemy != null) return ray.GetPoint((enemy.FloorY + AimHeight - ray.origin.y) / ray.direction.y);
            }
            return map.UnderRay(ray, AimHeight);
        }

        /// <summary>Where the crosshair is: at the mouse, pushed off it by recoil. Shots go through this point.</summary>
        public Vector2 CrosshairScreenPoint(Mouse mouse)
        {
            Vector2 at = mouse.position.ReadValue();
            if (_cam == null || (Mathf.Abs(currentRecoilYaw) < 0.01f && _recoil.Climb < 0.01f)) return at;
            Vector3 point = GetMouseWorldPoint(mouse), center = new Vector3(transform.position.x, point.y, transform.position.z), aim = point - center;
            aim.y = 0f;
            Vector3 pushed = center + Quaternion.Euler(0f, currentRecoilYaw, 0f) * (aim + aim.normalized * _recoil.Climb);
            return _cam.WorldToScreenPoint(pushed + CameraJolt);
        }

        /// <summary>An enemy went down by this cat's paw or gun.</summary>
        public void OnKill() => stamina = Mathf.Min(maxStamina, stamina + InventorySystem.CharmPower(CharmId.Hunter));

        public void TakeDamage(float amount, int armorPen, Vector3 hitPoint, Vector3 pushDir, float knockback, GameObject attacker)
        {
            if (!IsAlive || _invulnTimer > 0f) return;
            _unhurt = 0f;

            if (equippedMelee != null && equippedMelee.blocksBackShots && pushDir.sqrMagnitude > 0.01f)
            {
                float dot = Vector3.Dot(transform.forward, pushDir.normalized);
                if (dot > 0.25f)
                {
                    amount *= 0.40f;
                    AudioSynth.Play("clang", 0.75f);
                    FloatingCombatText.Spawn(transform.position, "BOONG! Chảo đỡ!", Palette.UiAccent);
                }
            }

            float diffMult = GameManager.Instance != null ? GameManager.Instance.GetEnemyDamageMultiplier() : 0.65f;
            float scaled = amount * diffMult;

            if (armorPoints > 0f && equippedArmor != null && equippedArmor.armorTier > 0)
            {
                float absorbRatio = equippedArmor.armorTier >= armorPen ? 0.62f : 0.35f;
                float absorbed = Mathf.Min(armorPoints, scaled * absorbRatio);
                armorPoints -= absorbed;
                scaled -= absorbed;
            }

            hp -= scaled;
            float calmMult = activeMeal != null ? activeMeal.calmMult : 1f;
            spooked = Mathf.Min(100f, spooked + scaled * 0.65f * calmMult * (1f - InventorySystem.Skill(SkillId.Calm)));
            TopDownCameraRig.Shake(0.18f, 0.12f);
            if (_rig != null && pushDir.sqrMagnitude > 0.01f) _rig.Flinch(pushDir.normalized, 9f);

            if (hp <= 0f)
            {
                hp = 0f;
                GameManager.Instance?.OnPlayerDied();
            }
        }
    }
}
