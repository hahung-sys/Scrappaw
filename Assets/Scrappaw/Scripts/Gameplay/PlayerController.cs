using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    public enum ActiveSlotType { PrimaryGun, SecondaryGun, Melee }

    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour, IDamageable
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
        private float _fireCooldown;
        private float _meleeCooldown;
        private float _dodgeTimer;
        private float _dodgeCooldown;
        private Vector3 _dodgeDir;
        private float _heavyCharge;
        private bool _isChargingHeavy;
        private float _invulnTimer;
        private float _stepNoiseTimer;
        private LineRenderer _throwArc;
        private bool _isAimingThrow;
        private LootCrate _nearbyCrate;
        private GroundPickup _nearbyPickup;
        private BunkerStation _nearbyStation;
        private MapInteractable _nearbyMapInteractable;
        private MapInteractable _holdingTarget;
        private float _holdTimer;

        public GunDef ActiveGun => activeSlot == ActiveSlotType.PrimaryGun ? primaryGun : secondaryGun;
        public GunModState ActiveMods => activeSlot == ActiveSlotType.PrimaryGun ? primaryMods : secondaryMods;
        public int EffectiveMagSize(GunDef g, GunModState m) => g != null ? Mathf.Max(1, Mathf.RoundToInt(g.magSize * (m != null ? m.MagSizeMult : 1f))) : 1;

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

        private void SetupFlashlightAndLaser()
        {
            if (_rig.weaponMount == null) return;
            var lightGo = new GameObject("Flashlight");
            lightGo.transform.SetParent(_rig.weaponMount, false);
            lightGo.transform.localPosition = new Vector3(0f, 0.05f, 0.8f);
            var l = lightGo.AddComponent<Light>();
            l.type = LightType.Spot;
            l.range = 20f;
            l.spotAngle = 58f;
            l.intensity = 10f;
            l.color = Palette.FlashlightWarm;
            _rig.flashlight = l;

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
        }

        private void Update()
        {
            FloatingCombatText.Tick(Time.deltaTime);
            if (!IsAlive || GameManager.Instance == null || GameManager.Instance.IsUiBlocking)
            {
                // The key or button may be let go while a window is open, so nothing half-done is kept
                _isAimingThrow = false;
                _throwArc.enabled = false;
                _isChargingHeavy = false;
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

            float stamRegen = (isCrouching ? 26f : 18f) * stamMult;
            if (_dodgeTimer <= 0f) stamina = Mathf.Min(maxStamina, stamina + stamRegen * Time.deltaTime);
            spooked = Mathf.Max(0f, spooked - 5.0f * Time.deltaTime);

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
                if (_rig.flashlight != null) _rig.flashlight.enabled = flashlightOn;
                AudioSynth.Play("reload", 0.35f, 0.2f);
            }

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

        private void HandleAimAndLaser(Mouse mouse)
        {
            if (_cam == null) _cam = Camera.main;
            Vector3 aimPoint = GetMouseWorldPoint(mouse);
            Vector3 dir = aimPoint - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.04f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir) * Quaternion.Euler(0f, currentRecoilYaw, 0f);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 22f * Time.deltaTime);
            }

            if (_rig.laserLine != null)
            {
                bool showLaser = activeSlot != ActiveSlotType.Melee && ActiveGun != null && ((ActiveMods != null && ActiveMods.HasLaser) || ActiveGun.hasLaser);
                _rig.laserLine.enabled = showLaser;
                if (showLaser)
                {
                    float range = ActiveGun.range * (ActiveMods != null ? ActiveMods.RangeMult : 1f);
                    Vector3 origin = _rig.weaponMount.position + _rig.weaponMount.forward * 0.7f;
                    Vector3 end = origin + transform.forward * Mathf.Min(22f, range);
                    if (Physics.Raycast(origin, transform.forward, out RaycastHit hit, Mathf.Min(22f, range), Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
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
                float spd = (isCrouching ? crouchSpeed : baseMoveSpeed) * weightMult * (aiming ? 0.74f : 1f);
                velocity = new Vector3(move.x, 0f, move.y) * spd;

                if (move.sqrMagnitude > 0.1f && !isCrouching)
                {
                    _stepNoiseTimer -= Time.deltaTime;
                    if (_stepNoiseTimer <= 0f)
                    {
                        _stepNoiseTimer = 0.45f;
                        NoiseSystem.Emit(transform.position, 5.5f, gameObject, false);
                    }
                }
            }

            velocity.y = -9.8f;
            _cc.Move(velocity * Time.deltaTime);

            if (_rig != null && _rig.bodyRoot != null)
                _rig.bodyRoot.localScale = Vector3.Lerp(_rig.bodyRoot.localScale, isCrouching ? new Vector3(1.06f, 0.80f, 1.06f) : Vector3.one, 12f * Time.deltaTime);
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

        private void StartReload(GunDef gun)
        {
            CancelReload();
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
            if (!FreeAmmo)
            {
                missing = Mathf.Min(missing, ReserveAmmo(ActiveGun));
                InventorySystem.Instance?.ConsumeFromRaidBags(ActiveGun.AmmoId, missing);
            }
            ActiveAmmo += missing;
            CancelReload();
        }

        public void SwitchSlot(ActiveSlotType slot)
        {
            activeSlot = slot;
            CancelReload();
            _isChargingHeavy = false;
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
                currentRecoilYaw = Mathf.Lerp(currentRecoilYaw, 0f, recSpeed * Time.deltaTime);
                reticleRecoilPulse = Mathf.Lerp(reticleRecoilPulse, 0f, 14f * Time.deltaTime);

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
                    reloadProgress += Time.deltaTime / (gun.reloadTime * modReload * spookPenalty);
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

                bool trigger = gun.autoFire ? mouse.leftButton.isPressed : mouse.leftButton.wasPressedThisFrame;
                if (trigger && _fireCooldown <= 0f && !_isAimingThrow)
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
                }
                if (_isChargingHeavy && mouse.leftButton.wasReleasedThisFrame)
                {
                    bool heavy = _heavyCharge >= 0.35f;
                    PerformMeleeStrike(heavy);
                    _isChargingHeavy = false;
                }
            }
        }

        private void FireGun(GunDef gun, GunModState mods)
        {
            ActiveAmmo--;
            _fireCooldown = 60f / gun.rpm;
            Vector3 muzzle = _rig.weaponMount.position + _rig.weaponMount.forward * 0.9f;
            muzzle.y = 1.0f;

            float dmg = gun.damage * (mods != null ? mods.DamageMult : 1f);
            int pen = Mathf.Clamp(gun.armorPen + (mods != null ? mods.ArmorPenBonus : 0), 0, 5);
            float range = gun.range * (mods != null ? mods.RangeMult : 1f);
            bool silenced = gun.hasSuppressor || (mods != null && mods.HasSuppressor);
            Color tracerCol = gun.isEmpShock ? Palette.ArmorBlue : Palette.LanternAmber;

            for (int i = 0; i < gun.pellets; i++)
            {
                float yaw = Random.Range(-currentSpread, currentSpread);
                Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * transform.forward;
                Projectile.Spawn(muzzle, dir, 45f, range, dmg, pen, gun.pellets > 1 ? 4.5f : 1.5f, gameObject, true, tracerCol, gun.isEmpShock);
            }

            float recoilMult = (mods != null ? mods.RecoilMult : 1f)
                * (isCrouching ? 0.80f : 1f)
                * (Mouse.current != null && Mouse.current.rightButton.isPressed ? 0.78f : 1f);

            float kick = gun.recoilKick * recoilMult;
            currentSpread = Mathf.Min(gun.spreadMax, currentSpread + gun.bloomPerShot * recoilMult);

            // Moderate horizontal sway (capped at +-4.5 degrees so it's never annoying!)
            float yawDrift = Random.Range(-gun.recoilSide, gun.recoilSide) * 2.2f * recoilMult;
            currentRecoilYaw = Mathf.Clamp(currentRecoilYaw + yawDrift, -4.5f, 4.5f);
            reticleRecoilPulse = Mathf.Min(12f, reticleRecoilPulse + kick * 3.8f);

            // Physical 3D gun kickback + directional camera spring pushback
            _rig.TriggerWeaponRecoil(kick, gun.recoilRecovery);
            TopDownCameraRig.Kick(transform.forward, kick);
            TopDownCameraRig.Shake(gun.recoilShake * recoilMult, 0.07f);

            if (!silenced) HitSpark.Spawn(muzzle, tracerCol, 2);
            AudioSynth.Play(silenced ? "silenced" : gun.sfxKey, 0.65f);

            float noise = gun.noiseRadius * (mods != null ? mods.NoiseMult : (gun.hasSuppressor ? 0.38f : 1f));
            NoiseSystem.Emit(transform.position, noise, gameObject, true);
        }

        private void PerformMeleeStrike(bool heavy)
        {
            if (equippedMelee == null) return;
            float stamCost = heavy ? equippedMelee.staminaHeavy : equippedMelee.staminaLight;
            if (stamina < stamCost) return;
            stamina -= stamCost;
            _meleeCooldown = equippedMelee.attackCooldown * (heavy ? 1.25f : 1f);

            if (heavy && equippedMelee.pattern == MeleePattern.IaiDash && equippedMelee.dashDistance > 0f)
                StartCoroutine(DashRoutine(transform.forward, equippedMelee.dashDistance));

            AudioSynth.Play((equippedMelee.isCrowbarUtility || equippedMelee.blocksBackShots) ? "clang" : "swing", 0.65f);
            SlashArcFx.Spawn(transform.position, transform.forward, equippedMelee.reach, equippedMelee.arcAngle,
                heavy ? Palette.UiAccent : equippedMelee.bladeColor);
            NoiseSystem.Emit(transform.position, equippedMelee.noiseRadius, gameObject, false);

            bool hitAnything = false;
            foreach (var col in Physics.OverlapSphere(transform.position + transform.forward * (equippedMelee.reach * 0.55f), equippedMelee.reach))
            {
                var enemy = col.GetComponentInParent<EnemyAI>();
                if (enemy == null || !enemy.IsAlive) continue;

                Vector3 toEnemy = enemy.transform.position - transform.position;
                toEnemy.y = 0f;
                if (Vector3.Angle(transform.forward, toEnemy) <= equippedMelee.arcAngle * 0.6f)
                {
                    bool stealthBackstab = isCrouching && enemy.IsUnaware;
                    float dmg = (heavy ? equippedMelee.heavyDamage : equippedMelee.lightDamage) * (stealthBackstab ? equippedMelee.stealthMultiplier : 1f);
                    if (equippedMelee.isElectricStun && enemy.IsRobotic) dmg *= 2.2f;

                    if (stealthBackstab)
                        FloatingCombatText.Spawn(enemy.transform.position, $"ÁM SÁT! {Mathf.RoundToInt(dmg)}", Palette.UiAccent, 0.9f);

                    enemy.TakeDamage(dmg, heavy ? 3 : 2, enemy.transform.position, toEnemy.normalized, equippedMelee.knockback * (heavy ? 1.4f : 1f), gameObject);
                    if (equippedMelee.isElectricStun) enemy.ApplyEmpShock(1.8f);
                    else if (heavy || equippedMelee.blocksBackShots || equippedMelee.id == "melee_bat") enemy.ApplyStun(0.85f);

                    hitAnything = true;
                    GameManager.Instance.RecordMeleeKillCheck(enemy);
                }
            }

            if (hitAnything)
            {
                AudioSynth.Play(equippedMelee.blocksBackShots ? "clang" : "melee_hit", 0.85f);
                TopDownCameraRig.Shake(heavy ? 0.25f : 0.12f, 0.1f);
                StartCoroutine(Hitstop(heavy ? 0.045f : 0.025f));
            }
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

            if (holding)
            {
                Vector3 start = transform.position + Vector3.up * 1.1f;
                Vector3 target = GetMouseWorldPoint(mouse);
                Vector3 flat = target - transform.position;
                flat.y = 0f;
                if (flat.magnitude > thr.maxRange) target = transform.position + flat.normalized * thr.maxRange;
                target.y = 0.1f;

                for (int i = 0; i < _throwArc.positionCount; i++)
                {
                    float t = i / (float)(_throwArc.positionCount - 1);
                    Vector3 p = Vector3.Lerp(start, target, t);
                    p.y += Mathf.Sin(t * Mathf.PI) * 3.0f;
                    _throwArc.SetPosition(i, p);
                }
            }

            if (kb.gKey.wasReleasedThisFrame && thr != null && throwCounts[selectedThrowIndex] > 0)
            {
                throwCounts[selectedThrowIndex]--;
                Vector3 target = GetMouseWorldPoint(mouse);
                Vector3 flat = target - transform.position;
                flat.y = 0f;
                if (flat.magnitude > thr.maxRange) target = transform.position + flat.normalized * thr.maxRange;
                ThrownGrenade.Spawn(thr, transform.position + Vector3.up * 1.2f, target, gameObject);
                AudioSynth.Play("swing", 0.55f);
                if (thr.type == ThrowableType.Smoke) GameManager.Instance?.RecordSmokeUsed();
            }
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

            float bestCrate = 3.0f;
            float bestPickup = 2.6f;
            float bestMapInt = 3.4f;
            foreach (var col in Physics.OverlapSphere(transform.position, 3.3f))
            {
                var pickup = col.GetComponentInParent<GroundPickup>();
                if (pickup != null && !pickup.IsPickedUp)
                {
                    float d = Vector3.Distance(transform.position, pickup.transform.position);
                    if (d < bestPickup) { bestPickup = d; _nearbyPickup = pickup; }
                }

                var crate = col.GetComponentInParent<LootCrate>();
                if (crate != null && !crate.IsEmpty)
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
                if (st != null && Vector3.Distance(transform.position, st.transform.position) < 3.0f)
                    _nearbyStation = st;
            }

            if (_nearbyMapInteractable != _holdingTarget)
            {
                _holdingTarget = null;
                _holdTimer = 0f;
                interactHoldProgress = 0f;
            }

            if (_nearbyPickup != null)
            {
                currentInteractPrompt = "[E] Nhặt";
                currentInteractItem = _nearbyPickup.Item;
                if (kb.eKey.wasPressedThisFrame)
                    _nearbyPickup.PickUp();
            }
            else if (_nearbyMapInteractable != null)
            {
                currentInteractPrompt = _nearbyMapInteractable.GetPrompt(this);
                currentInteractIcons = _nearbyMapInteractable.GetPromptIcons(this);
                if (_nearbyMapInteractable.CanInteract(this))
                {
                    float holdDur = _nearbyMapInteractable.GetHoldDuration(this);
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
                                _holdingTarget = null;
                                _holdTimer = 0f;
                                interactHoldProgress = 0f;
                                _nearbyMapInteractable.Interact(this);
                            }
                        }
                        else
                        {
                            _holdingTarget = null;
                            _holdTimer = 0f;
                            interactHoldProgress = 0f;
                        }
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
                    _nearbyCrate.OpenCrate(this);
            }
            else if (_nearbyStation != null)
            {
                currentInteractPrompt = $"[E] {_nearbyStation.stationLabel}";
                if (kb.eKey.wasPressedThisFrame)
                    GameManager.Instance.OpenBunkerTab(_nearbyStation.targetTabIndex);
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
            mealTimer = meal.duration;
            FloatingCombatText.Spawn(transform.position, "BUFF!", Palette.ExtractGreen, 1.3f, meal.id);
        }

        public Vector3 GetMouseWorldPoint(Mouse mouse)
        {
            if (_cam == null) return transform.position + transform.forward * 5f;
            Ray ray = _cam.ScreenPointToRay(mouse.position.ReadValue());
            Plane plane = new Plane(Vector3.up, new Vector3(0f, 0.8f, 0f));
            return plane.Raycast(ray, out float enter) ? ray.GetPoint(enter) : transform.position + transform.forward * 5f;
        }

        public void TakeDamage(float amount, int armorPen, Vector3 hitPoint, Vector3 pushDir, float knockback, GameObject attacker)
        {
            if (!IsAlive || _invulnTimer > 0f) return;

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
            spooked = Mathf.Min(100f, spooked + scaled * 0.65f * calmMult);
            TopDownCameraRig.Shake(0.18f, 0.12f);

            if (hp <= 0f)
            {
                hp = 0f;
                GameManager.Instance?.OnPlayerDied();
            }
        }
    }
}
