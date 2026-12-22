using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Data
{
    public enum WeaponCategory { Pistol, SMG, Shotgun, AR, DMR, Sniper, Special }
    public enum MeleePattern { Thrust, WideSwing, HeavySlam, IaiDash }
    public enum ThrowableType { Frag, Smoke, Flash, Decoy, Molotov, Emp, Catnip }
    public enum AttachmentSlot { Muzzle, Optic, Underbarrel, Magazine, AmmoType }

    [System.Serializable]
    public class AttachmentDef
    {
        public string id;
        public string displayName;
        public AttachmentSlot slot;
        public string summary;
        public int price;
        public bool unlockedByDefault;

        public float damageMult = 1f;
        public int armorPenDelta;
        public float spreadMult = 1f;
        public float recoilMult = 1f;
        public float noiseMult = 1f;
        public float rangeMult = 1f;
        public float zoomBonus;
        public float magSizeMult = 1f;
        public float reloadTimeMult = 1f;
        public bool isSuppressor;
        public bool grantsLaser;
        public bool grantsFlashlight;
    }

    [System.Serializable]
    public class GunModState
    {
        public AttachmentDef muzzle;
        public AttachmentDef optic;
        public AttachmentDef underbarrel;
        public AttachmentDef magazine;
        public AttachmentDef ammo;

        public static GunModState CreateDefault(bool startWithLaser)
        {
            return new GunModState
            {
                muzzle      = ArsenalCatalog.GetAttachment("muz_none"),
                optic       = ArsenalCatalog.GetAttachment("opt_iron"),
                underbarrel = ArsenalCatalog.GetAttachment(startWithLaser ? "tac_laser" : "tac_light"),
                magazine    = ArsenalCatalog.GetAttachment("mag_std"),
                ammo        = ArsenalCatalog.GetAttachment("ammo_fmj")
            };
        }

        public AttachmentDef GetSlot(AttachmentSlot s)
        {
            return s switch
            {
                AttachmentSlot.Muzzle      => muzzle,
                AttachmentSlot.Optic       => optic,
                AttachmentSlot.Underbarrel => underbarrel,
                AttachmentSlot.Magazine    => magazine,
                AttachmentSlot.AmmoType    => ammo,
                _ => null
            };
        }

        public void SetSlot(AttachmentDef def)
        {
            if (def == null) return;
            switch (def.slot)
            {
                case AttachmentSlot.Muzzle:      muzzle = def; break;
                case AttachmentSlot.Optic:       optic = def; break;
                case AttachmentSlot.Underbarrel: underbarrel = def; break;
                case AttachmentSlot.Magazine:    magazine = def; break;
                case AttachmentSlot.AmmoType:    ammo = def; break;
            }
        }

        public float DamageMult => (muzzle?.damageMult ?? 1f) * (ammo?.damageMult ?? 1f);
        public int ArmorPenBonus => (muzzle?.armorPenDelta ?? 0) + (ammo?.armorPenDelta ?? 0);
        public float SpreadMult => (muzzle?.spreadMult ?? 1f) * (optic?.spreadMult ?? 1f) * (underbarrel?.spreadMult ?? 1f);
        public float RecoilMult => (muzzle?.recoilMult ?? 1f) * (optic?.recoilMult ?? 1f);
        public float NoiseMult => muzzle?.noiseMult ?? 1f;
        public float RangeMult => (muzzle?.rangeMult ?? 1f) * (optic?.rangeMult ?? 1f);
        public float ZoomBonus => optic?.zoomBonus ?? 0f;
        public float MagSizeMult => magazine?.magSizeMult ?? 1f;
        public float ReloadMult => magazine?.reloadTimeMult ?? 1f;
        public bool HasSuppressor => muzzle != null && muzzle.isSuppressor;
        public bool HasLaser => underbarrel != null && underbarrel.grantsLaser;
        public bool HasFlashlight => underbarrel == null || underbarrel.grantsFlashlight;
    }

    [System.Serializable]
    public class GunDef
    {
        public string id;
        public string displayName;
        public WeaponCategory category;
        public int tier;
        public int price;
        public float damage;
        public int armorPen;
        public float rpm;
        public int pellets = 1;
        public bool autoFire = true;
        public int magSize;
        public float reloadTime;
        public float range;
        public float spreadMin;
        public float spreadMax;
        public float bloomPerShot;
        public float recoilKick = 1.0f;     // Moderate per-shot kick (0.3 = laser, 2.5 = heavy)
        public float recoilSide = 0.4f;     // Horizontal drift on rapid fire
        public float recoilRecovery = 9.0f; // Spring recovery speed
        public float recoilShake;
        public float recoilPull = 0.6f;     // Degrees a shot in a long burst drags the aim aside
        public float recoilBias;            // Side the weaving leans to: - left, + right
        public float recoilTremble = 0.4f;  // Degrees the aim trembles in a long burst
        public float noiseRadius;
        public float zoomLookAhead = 1f;
        public bool hasSuppressor;
        public bool hasLaser;
        public bool isEmpShock;

        /// <summary>Item id of the rounds this gun is loaded with.</summary>
        public string AmmoId => category switch
        {
            WeaponCategory.Pistol => "rounds_pistol",
            WeaponCategory.SMG => "rounds_pistol",
            WeaponCategory.Shotgun => "rounds_shell",
            WeaponCategory.AR => "rounds_rifle",
            WeaponCategory.DMR => "rounds_sniper",
            WeaponCategory.Sniper => "rounds_sniper",
            _ => "rounds_cell"
        };

        public string sfxKey = "pistol";
        public float weight;
        public Color bodyColor;
    }

    [System.Serializable]
    public class MeleeDef
    {
        public string id;
        public string displayName;
        public MeleePattern pattern;
        public int tier;
        public int price;
        public float lightDamage;
        public float heavyDamage;
        public float attackCooldown;
        public float reach;
        public float arcAngle;
        public float heldLength = 1.2f; // metres from grip to tip in the hand
        public float staminaLight;
        public float staminaHeavy;
        public float knockback;
        public float stealthMultiplier = 2.5f;
        public float noiseRadius = 4f;
        public float dashDistance;
        public bool isCrowbarUtility;
        public bool breachesSteel; // strong enough for the vault door and key-locked safes
        public bool blocksBackShots;
        public bool isElectricStun;
        public bool keptOnDeath = true;
        public Color bladeColor;
    }

    [System.Serializable]
    public class ThrowableDef
    {
        public string id;
        public string displayName;
        public ThrowableType type;
        public float fuseTime;
        public float maxRange;
        public float radius;
        public float duration;
        public float damage;
        public float noiseRadius;
        public Color tint;
    }

    public static class ArsenalCatalog
    {
        public static readonly List<AttachmentDef> Attachments = new List<AttachmentDef>
        {
            // Muzzle
            new AttachmentDef { id = "muz_none", displayName = "Nòng Tiêu Chuẩn", slot = AttachmentSlot.Muzzle, summary = "Cân bằng cơ bản", unlockedByDefault = true },
            new AttachmentDef { id = "muz_supp", displayName = "Ống Giảm Thanh PBS/ Osprey", slot = AttachmentSlot.Muzzle, summary = "-62% tiếng ồn, triệt tiêu chớp lửa", price = 160, noiseMult = 0.38f, rangeMult = 0.95f, recoilMult = 0.90f, isSuppressor = true },
            new AttachmentDef { id = "muz_comp", displayName = "Phanh Đầu Nòng DTK-1", slot = AttachmentSlot.Muzzle, summary = "-30% giật & nở tâm, +15% tiếng ồn", price = 150, spreadMult = 0.75f, recoilMult = 0.70f, noiseMult = 1.15f },

            // Optic
            new AttachmentDef { id = "opt_iron", displayName = "Thước Ngắm Cơ Khí", slot = AttachmentSlot.Optic, summary = "Gọn nhẹ tiêu chuẩn", unlockedByDefault = true },
            new AttachmentDef { id = "opt_reddot", displayName = "Kính EOTech Holo / Red Dot", slot = AttachmentSlot.Optic, summary = "-22% độ tản đạn, phản xạ nhanh", price = 140, spreadMult = 0.78f, zoomBonus = 0.15f },
            new AttachmentDef { id = "opt_scope", displayName = "Ống Ngắm ACOG 4x", slot = AttachmentSlot.Optic, summary = "Kéo camera xa +45%, +20% tầm bắn", price = 220, spreadMult = 0.68f, rangeMult = 1.20f, zoomBonus = 0.55f },

            // Underbarrel
            new AttachmentDef { id = "tac_light", displayName = "Đèn Pin SureFire X300", slot = AttachmentSlot.Underbarrel, summary = "Soi rõ góc tối", unlockedByDefault = true, grantsFlashlight = true },
            new AttachmentDef { id = "tac_laser", displayName = "Mô-đun Laser AN/PEQ-15", slot = AttachmentSlot.Underbarrel, summary = "Vẽ tia laser đỏ + giảm 22% nở tâm", unlockedByDefault = true, spreadMult = 0.78f, grantsLaser = true, grantsFlashlight = true },

            // Magazine
            new AttachmentDef { id = "mag_std", displayName = "Băng Đạn STANAG Chuẩn", slot = AttachmentSlot.Magazine, summary = "Nạp và đạn cân bằng", unlockedByDefault = true },
            new AttachmentDef { id = "mag_quick", displayName = "Băng Đạn Kép Magpul", slot = AttachmentSlot.Magazine, summary = "Tốc độ thay đạn nhanh hơn 30%", price = 130, reloadTimeMult = 0.70f },
            new AttachmentDef { id = "mag_drum", displayName = "Băng Trống Drum 50–75v", slot = AttachmentSlot.Magazine, summary = "+50% đạn mỗi băng, thay chậm nhẹ", price = 210, magSizeMult = 1.50f, reloadTimeMult = 1.18f },

            // Ammo Type
            new AttachmentDef { id = "ammo_fmj", displayName = "Đạn FMJ (Tiêu chuẩn)", slot = AttachmentSlot.AmmoType, summary = "Sát thương & xuyên giáp cân bằng", unlockedByDefault = true },
            new AttachmentDef { id = "ammo_ap", displayName = "Đạn Lõi Thép AP (Xuyên giáp)", slot = AttachmentSlot.AmmoType, summary = "+2 Xuyên giáp (trị Boss/Giáp nặng)", price = 180, armorPenDelta = 2, damageMult = 0.94f },
            new AttachmentDef { id = "ammo_hp", displayName = "Đạn Đầu Rỗng JHP", slot = AttachmentSlot.AmmoType, summary = "+25% sát thương mục tiêu giáp mỏng", price = 160, armorPenDelta = -1, damageMult = 1.25f }
        };

        public static AttachmentDef GetAttachment(string id)
        {
            foreach (var a in Attachments) if (a.id == id) return a;
            return Attachments[0];
        }

        public static GunDef GetGun(string id)
        {
            foreach (var g in Guns) if (g.id == id) return g;
            return Guns[0];
        }

        // Authentic Real-World Firearms (zero cat puns!)
        public static readonly List<GunDef> Guns = new List<GunDef>
        {
            new GunDef {
                id = "gun_glock19", displayName = "Glock 19", category = WeaponCategory.Pistol, tier = 1, price = 0,
                damage = 22f, armorPen = 1, rpm = 340f, autoFire = false, magSize = 15, reloadTime = 1.20f,
                range = 24f, spreadMin = 1.0f, spreadMax = 4.2f, bloomPerShot = 0.85f,
                recoilKick = 0.65f, recoilSide = 0.25f, recoilRecovery = 13f, recoilShake = 0.05f, recoilPull = 0.45f, recoilTremble = 0.15f, recoilBias = 0f,
                noiseRadius = 15f, sfxKey = "pistol", weight = 0.9f, bodyColor = Palette.GearSlate
            },
            new GunDef {
                id = "gun_deagle", displayName = "Desert Eagle .50 AE", category = WeaponCategory.Pistol, tier = 3, price = 290,
                damage = 54f, armorPen = 3, rpm = 185f, autoFire = false, magSize = 7, reloadTime = 1.55f,
                range = 28f, spreadMin = 0.9f, spreadMax = 5.2f, bloomPerShot = 1.5f,
                recoilKick = 1.85f, recoilSide = 0.55f, recoilRecovery = 8.5f, recoilShake = 0.14f, recoilPull = 1.35f, recoilTremble = 0.3f, recoilBias = 0.2f,
                noiseRadius = 26f, sfxKey = "rifle", weight = 1.9f, bodyColor = Palette.TurtleMetal
            },
            new GunDef {
                id = "gun_mp5", displayName = "HK MP5A3", category = WeaponCategory.SMG, tier = 2, price = 0,
                damage = 18f, armorPen = 2, rpm = 750f, autoFire = true, magSize = 30, reloadTime = 1.70f,
                range = 23f, spreadMin = 1.4f, spreadMax = 6.0f, bloomPerShot = 0.55f,
                recoilKick = 0.52f, recoilSide = 0.38f, recoilRecovery = 12.5f, recoilShake = 0.045f, recoilPull = 0.62f, recoilTremble = 0.45f, recoilBias = 0.1f,
                noiseRadius = 21f, hasLaser = true, sfxKey = "smg", weight = 2.6f, bodyColor = Palette.PropMetalDark
            },
            new GunDef {
                id = "gun_p90", displayName = "FN P90", category = WeaponCategory.SMG, tier = 3, price = 360,
                damage = 19f, armorPen = 3, rpm = 880f, autoFire = true, magSize = 50, reloadTime = 2.0f,
                range = 25f, spreadMin = 1.3f, spreadMax = 5.6f, bloomPerShot = 0.48f,
                recoilKick = 0.46f, recoilSide = 0.34f, recoilRecovery = 13.5f, recoilShake = 0.04f, recoilPull = 0.52f, recoilTremble = 0.4f, recoilBias = -0.15f,
                noiseRadius = 22f, hasLaser = true, sfxKey = "smg", weight = 2.8f, bodyColor = Palette.GearSlate
            },
            new GunDef {
                id = "gun_vector", displayName = "KRISS Vector .45", category = WeaponCategory.SMG, tier = 4, price = 520,
                damage = 17f, armorPen = 2, rpm = 1100f, autoFire = true, magSize = 33, reloadTime = 1.50f,
                range = 21f, spreadMin = 1.2f, spreadMax = 5.4f, bloomPerShot = 0.40f,
                recoilKick = 0.38f, recoilSide = 0.30f, recoilRecovery = 15.0f, recoilShake = 0.038f, recoilPull = 0.42f, recoilTremble = 0.4f, recoilBias = 0.2f,
                noiseRadius = 22f, hasLaser = true, sfxKey = "smg", weight = 2.7f, bodyColor = Palette.BossBlack
            },
            new GunDef {
                id = "gun_m870", displayName = "Remington M870", category = WeaponCategory.Shotgun, tier = 2, price = 210,
                damage = 15f, armorPen = 1, rpm = 95f, pellets = 6, autoFire = false, magSize = 6, reloadTime = 1.95f,
                range = 15f, spreadMin = 8.0f, spreadMax = 12.5f, bloomPerShot = 1.9f,
                recoilKick = 2.20f, recoilSide = 0.50f, recoilRecovery = 7.5f, recoilShake = 0.18f, recoilPull = 1.5f, recoilTremble = 0.3f, recoilBias = 0f,
                noiseRadius = 29f, sfxKey = "shotgun", weight = 3.4f, bodyColor = Palette.PropCrateWood
            },
            new GunDef {
                id = "gun_saiga12", displayName = "Saiga-12K", category = WeaponCategory.Shotgun, tier = 3, price = 410,
                damage = 14f, armorPen = 2, rpm = 230f, pellets = 6, autoFire = true, magSize = 8, reloadTime = 2.0f,
                range = 15f, spreadMin = 8.5f, spreadMax = 13.8f, bloomPerShot = 1.8f,
                recoilKick = 1.75f, recoilSide = 0.65f, recoilRecovery = 8.2f, recoilShake = 0.16f, recoilPull = 1.25f, recoilTremble = 0.65f, recoilBias = -0.2f,
                noiseRadius = 30f, sfxKey = "shotgun", weight = 3.6f, bodyColor = Palette.BossBlack
            },
            new GunDef {
                id = "gun_ak74m", displayName = "AK-74M", category = WeaponCategory.AR, tier = 3, price = 320,
                damage = 31f, armorPen = 3, rpm = 600f, autoFire = true, magSize = 30, reloadTime = 2.0f,
                range = 33f, spreadMin = 1.1f, spreadMax = 5.8f, bloomPerShot = 0.72f,
                recoilKick = 1.05f, recoilSide = 0.68f, recoilRecovery = 9.5f, recoilShake = 0.09f, recoilPull = 1.0f, recoilTremble = 0.7f, recoilBias = 0.35f,
                noiseRadius = 28f, hasLaser = true, sfxKey = "rifle", weight = 3.5f, bodyColor = Palette.WallBrick
            },
            new GunDef {
                id = "gun_m4a1", displayName = "Colt M4A1", category = WeaponCategory.AR, tier = 3, price = 380,
                damage = 27f, armorPen = 3, rpm = 760f, autoFire = true, magSize = 30, reloadTime = 1.85f,
                range = 34f, spreadMin = 0.9f, spreadMax = 4.9f, bloomPerShot = 0.56f,
                recoilKick = 0.74f, recoilSide = 0.44f, recoilRecovery = 11.5f, recoilShake = 0.065f, recoilPull = 0.72f, recoilTremble = 0.5f, recoilBias = -0.15f,
                noiseRadius = 27f, hasLaser = true, sfxKey = "rifle", weight = 3.2f, bodyColor = Palette.GearOlive
            },
            new GunDef {
                id = "gun_scarh", displayName = "FN SCAR-H 7.62", category = WeaponCategory.AR, tier = 4, price = 560,
                damage = 42f, armorPen = 4, rpm = 540f, autoFire = true, magSize = 20, reloadTime = 1.95f,
                range = 38f, spreadMin = 0.85f, spreadMax = 5.0f, bloomPerShot = 0.75f,
                recoilKick = 1.32f, recoilSide = 0.58f, recoilRecovery = 9.2f, recoilShake = 0.11f, recoilPull = 1.05f, recoilTremble = 0.65f, recoilBias = 0.25f,
                noiseRadius = 29f, hasLaser = true, sfxKey = "rifle", weight = 3.7f, bodyColor = Palette.WallCream
            },
            new GunDef {
                id = "gun_svd", displayName = "SVD Dragunov", category = WeaponCategory.DMR, tier = 3, price = 420,
                damage = 66f, armorPen = 4, rpm = 165f, autoFire = false, magSize = 10, reloadTime = 2.15f,
                range = 48f, spreadMin = 0.35f, spreadMax = 2.4f, bloomPerShot = 0.75f,
                recoilKick = 1.65f, recoilSide = 0.35f, recoilRecovery = 8.8f, recoilShake = 0.14f, recoilPull = 1.1f, recoilTremble = 0.25f, recoilBias = 0.15f,
                noiseRadius = 29f, zoomLookAhead = 1.75f, hasLaser = true, sfxKey = "rifle", weight = 4.2f, bodyColor = Palette.PropCrateWood
            },
            new GunDef {
                id = "gun_awm", displayName = "AWM .338 Lapua", category = WeaponCategory.Sniper, tier = 4, price = 650,
                damage = 115f, armorPen = 5, rpm = 65f, autoFire = false, magSize = 5, reloadTime = 2.4f,
                range = 58f, spreadMin = 0.15f, spreadMax = 1.8f, bloomPerShot = 1.0f,
                recoilKick = 2.45f, recoilSide = 0.25f, recoilRecovery = 7.0f, recoilShake = 0.20f, recoilPull = 1.5f, recoilTremble = 0.2f, recoilBias = 0f,
                noiseRadius = 34f, zoomLookAhead = 2.0f, hasLaser = true, sfxKey = "shotgun", weight = 5.0f, bodyColor = Palette.GearOlive
            },
            new GunDef {
                id = "gun_emp", displayName = "Súng Xung Điện Taser X26", category = WeaponCategory.Special, tier = 3, price = 400,
                damage = 28f, armorPen = 4, rpm = 210f, autoFire = false, magSize = 10, reloadTime = 1.80f,
                range = 24f, spreadMin = 0.5f, spreadMax = 1.8f, bloomPerShot = 0.35f,
                recoilKick = 0.22f, recoilSide = 0.10f, recoilRecovery = 16f, recoilShake = 0.03f, recoilPull = 0.2f, recoilTremble = 0.1f, recoilBias = 0f,
                noiseRadius = 10f, isEmpShock = true, sfxKey = "flash", weight = 2.1f, bodyColor = Palette.ArmorBlue
            }
        };

        public static readonly List<MeleeDef> Melees = new List<MeleeDef>
        {
            new MeleeDef {
                id = "melee_crowbar", displayName = "Xà Beng Thép", pattern = MeleePattern.HeavySlam, tier = 1, price = 0,
                lightDamage = 34f, heavyDamage = 64f, attackCooldown = 0.55f, reach = 2.1f, arcAngle = 95f, heldLength = 1.25f,
                staminaLight = 12f, staminaHeavy = 24f, knockback = 4.5f, stealthMultiplier = 2.0f,
                noiseRadius = 5f, isCrowbarUtility = true, bladeColor = Palette.DangerCoral
            },
            new MeleeDef {
                id = "melee_knife", displayName = "Dao Găm M9 Bayonet", pattern = MeleePattern.Thrust, tier = 1, price = 90,
                lightDamage = 28f, heavyDamage = 50f, attackCooldown = 0.28f, reach = 1.7f, arcAngle = 60f, heldLength = 0.92f,
                staminaLight = 8f, staminaHeavy = 16f, knockback = 1.5f, stealthMultiplier = 3.5f,
                noiseRadius = 2f, bladeColor = Palette.RarityCommon
            },
            new MeleeDef {
                id = "melee_bat", displayName = "Gậy Bóng Chày Louisville", pattern = MeleePattern.WideSwing, tier = 2, price = 140,
                lightDamage = 32f, heavyDamage = 62f, attackCooldown = 0.60f, reach = 2.3f, arcAngle = 140f, heldLength = 1.45f,
                staminaLight = 14f, staminaHeavy = 26f, knockback = 9.0f, stealthMultiplier = 1.8f,
                noiseRadius = 5f, bladeColor = Palette.PropCrateWood
            },
            new MeleeDef {
                id = "melee_pan", displayName = "Chảo Gang Đúc", pattern = MeleePattern.WideSwing, tier = 2, price = 200,
                lightDamage = 36f, heavyDamage = 68f, attackCooldown = 0.58f, reach = 1.9f, arcAngle = 120f, heldLength = 1.2f,
                staminaLight = 13f, staminaHeavy = 25f, knockback = 7.5f, stealthMultiplier = 2.0f,
                noiseRadius = 7f, blocksBackShots = true, bladeColor = Palette.BossBlack
            },
            new MeleeDef {
                id = "melee_axe", displayName = "Rìu Cứu Hỏa", pattern = MeleePattern.HeavySlam, tier = 3, price = 260,
                lightDamage = 44f, heavyDamage = 86f, attackCooldown = 0.70f, reach = 2.3f, arcAngle = 115f, heldLength = 1.45f,
                staminaLight = 16f, staminaHeavy = 30f, knockback = 6.5f, stealthMultiplier = 2.2f,
                noiseRadius = 6f, isCrowbarUtility = true, breachesSteel = true, bladeColor = Palette.PropGasRed
            },
            new MeleeDef {
                id = "melee_baton", displayName = "Dùi Cui Điện Stun Baton", pattern = MeleePattern.Thrust, tier = 3, price = 300,
                lightDamage = 30f, heavyDamage = 58f, attackCooldown = 0.42f, reach = 2.0f, arcAngle = 95f, heldLength = 1.2f,
                staminaLight = 10f, staminaHeavy = 22f, knockback = 3.5f, stealthMultiplier = 2.4f,
                noiseRadius = 3.5f, isElectricStun = true, bladeColor = Palette.ArmorBlue
            },
            new MeleeDef {
                id = "melee_katana", displayName = "Kiếm Katana Thép Rèn", pattern = MeleePattern.IaiDash, tier = 4, price = 520,
                lightDamage = 48f, heavyDamage = 98f, attackCooldown = 0.46f, reach = 2.9f, arcAngle = 155f, heldLength = 1.75f,
                staminaLight = 14f, staminaHeavy = 30f, knockback = 5.0f, stealthMultiplier = 2.6f,
                noiseRadius = 3.5f, dashDistance = 4.5f, bladeColor = Palette.HeroCream
            }
        };

        public static readonly List<ThrowableDef> Throwables = new List<ThrowableDef>
        {
            new ThrowableDef {
                id = "thr_frag", displayName = "Lựu Đạn Nổ M67", type = ThrowableType.Frag,
                fuseTime = 1.9f, maxRange = 16f, radius = 4.6f, duration = 0.3f, damage = 98f,
                noiseRadius = 30f, tint = Palette.GearOlive
            },
            new ThrowableDef {
                id = "thr_smoke", displayName = "Lựu Đạn Khói M18", type = ThrowableType.Smoke,
                fuseTime = 1.0f, maxRange = 15f, radius = 5.4f, duration = 9.5f, damage = 0f,
                noiseRadius = 9f, tint = Palette.SmokeGray
            },
            new ThrowableDef {
                id = "thr_flash", displayName = "Lựu Đạn Choáng M84", type = ThrowableType.Flash,
                fuseTime = 1.2f, maxRange = 15f, radius = 6.5f, duration = 3.0f, damage = 10f,
                noiseRadius = 18f, tint = Palette.FlashlightWarm
            },
            new ThrowableDef {
                id = "thr_molotov", displayName = "Bom Xăng Molotov", type = ThrowableType.Molotov,
                fuseTime = 0.85f, maxRange = 15f, radius = 4.3f, duration = 6.5f, damage = 25f,
                noiseRadius = 16f, tint = Palette.PropGasRed
            },
            new ThrowableDef {
                id = "thr_decoy", displayName = "Pháo Đánh Lạc Hướng", type = ThrowableType.Decoy,
                fuseTime = 0.9f, maxRange = 18f, radius = 2.0f, duration = 3.0f, damage = 0f,
                noiseRadius = 35f, tint = Palette.LanternAmber
            },
            new ThrowableDef {
                id = "thr_emp", displayName = "Lựu Đạn Xung Điện EMP", type = ThrowableType.Emp,
                fuseTime = 1.1f, maxRange = 15f, radius = 6.0f, duration = 4.5f, damage = 35f,
                noiseRadius = 12f, tint = Palette.ArmorBlue
            },
            new ThrowableDef {
                id = "thr_catnip", displayName = "Lựu Đạn Khí Gây Mê", type = ThrowableType.Catnip,
                fuseTime = 1.1f, maxRange = 15f, radius = 5.5f, duration = 4.5f, damage = 0f,
                noiseRadius = 11f, tint = Palette.CatnipPurple
            }
        };
    }
}
