using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Data
{
    public enum WeaponCategory { Pistol, SMG, Shotgun, AR, DMR, Sniper, Special, LMG }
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
        public bool hasSuppressor;          // built in
        public bool canSuppress = true;     // false: a suppressor in the muzzle slot does nothing
        public bool hasLaser;
        public bool isEmpShock;
        public bool hasOwnScope;            // the model already carries one

        // Special handling
        public int burst = 1;               // rounds per pull of the trigger
        public float burstPause = 0.28f;
        public bool loadsSingly;            // reloadTime is for one round; firing breaks it off
        public bool fixedMag;               // cylinders and belts: a bigger magazine does not fit
        public float moveMult = 1f;         // walking speed with this gun in hand
        public int pierce;                  // enemies a round goes through before it stops
        public bool piercesCover;           // and thin cover
        public float bulletSpeed = 45f;
        public float blastRadius;           // above zero: fires grenades that burst on impact
        public string actionSfx;            // bolt worked after the shot
        public string ammoId;               // empty: by category
        public float heldLength;            // metres in the hand, zero: by category

        public bool RapidFire => autoFire || burst > 1;
        public float HeldLength => heldLength > 0f ? heldLength : category switch
        {
            WeaponCategory.Pistol => 0.62f,
            WeaponCategory.SMG => 0.92f,
            WeaponCategory.Shotgun => 1.25f,
            WeaponCategory.AR => 1.25f,
            WeaponCategory.Special => 0.7f,
            _ => 1.5f
        };

        public bool IsSilenced(GunModState m) => hasSuppressor || (canSuppress && m != null && m.HasSuppressor);

        /// <summary>How far a shot is heard. A second suppressor on top of the built-in one adds nothing.</summary>
        public float NoiseWith(GunModState m)
            => noiseRadius * (m == null || (m.HasSuppressor && (hasSuppressor || !canSuppress)) ? 1f : m.NoiseMult);

        public int MagSizeWith(GunModState m) => Mathf.Max(1, Mathf.RoundToInt(magSize * (m != null && !fixedMag ? m.MagSizeMult : 1f)));

        /// <summary>Seconds from empty to full.</summary>
        public float FullReloadWith(GunModState m) => reloadTime * (m != null ? m.ReloadMult : 1f) * (loadsSingly ? magSize : 1);

        /// <summary>Item id of the rounds this gun is loaded with.</summary>
        public string AmmoId => !string.IsNullOrEmpty(ammoId) ? ammoId : category switch
        {
            WeaponCategory.Pistol => "rounds_pistol",
            WeaponCategory.SMG => "rounds_pistol",
            WeaponCategory.Shotgun => "rounds_shell",
            WeaponCategory.AR => "rounds_rifle",
            WeaponCategory.LMG => "rounds_rifle",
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
                id = "gun_m1911", displayName = "Colt M1911", category = WeaponCategory.Pistol, tier = 1, price = 120,
                damage = 34f, armorPen = 1, rpm = 300f, autoFire = false, magSize = 7, reloadTime = 1.25f,
                range = 24f, spreadMin = 1f, spreadMax = 4.6f, bloomPerShot = 1.05f,
                recoilKick = 0.95f, recoilSide = 0.32f, recoilRecovery = 11.5f, recoilShake = 0.075f, recoilPull = 0.7f, recoilTremble = 0.2f, recoilBias = 0.1f,
                noiseRadius = 17f, sfxKey = "pistol45", weight = 1.1f, bodyColor = Palette.TurtleMetal
            },
            new GunDef {
                id = "gun_deagle", displayName = "Desert Eagle .50 AE", category = WeaponCategory.Pistol, tier = 3, price = 290,
                damage = 54f, armorPen = 3, rpm = 185f, autoFire = false, magSize = 7, reloadTime = 1.55f,
                range = 28f, spreadMin = 0.9f, spreadMax = 5.2f, bloomPerShot = 1.5f,
                recoilKick = 1.85f, recoilSide = 0.55f, recoilRecovery = 8.5f, recoilShake = 0.14f, recoilPull = 1.35f, recoilTremble = 0.3f, recoilBias = 0.2f,
                heldLength = 0.72f, noiseRadius = 26f, sfxKey = "rifle", weight = 1.9f, bodyColor = Palette.TurtleMetal
            },
            new GunDef {
                id = "gun_python", displayName = "Colt Python .357", category = WeaponCategory.Pistol, tier = 3, price = 340,
                damage = 74f, armorPen = 3, rpm = 140f, autoFire = false, magSize = 6, reloadTime = 2.6f,
                range = 30f, spreadMin = 0.7f, spreadMax = 5f, bloomPerShot = 1.9f,
                recoilKick = 2.1f, recoilSide = 0.45f, recoilRecovery = 8f, recoilShake = 0.16f, recoilPull = 1.45f, recoilTremble = 0.25f, recoilBias = -0.15f,
                canSuppress = false, fixedMag = true, noiseRadius = 28f, sfxKey = "magnum", weight = 1.3f, bodyColor = Palette.PropMetalDark
            },
            new GunDef {
                id = "gun_glock18", displayName = "Glock 18C", category = WeaponCategory.Pistol, tier = 3, price = 900,
                damage = 19f, armorPen = 1, rpm = 1150f, autoFire = true, magSize = 25, reloadTime = 1.35f,
                range = 20f, spreadMin = 1.8f, spreadMax = 8.2f, bloomPerShot = 0.62f,
                recoilKick = 0.78f, recoilSide = 0.6f, recoilRecovery = 10.5f, recoilShake = 0.075f, recoilPull = 0.95f, recoilTremble = 0.85f, recoilBias = 0.35f,
                heldLength = 0.66f, noiseRadius = 18f, sfxKey = "smg_sharp", weight = 1f, bodyColor = Palette.GearSlate
            },
            new GunDef {
                id = "gun_mp5", displayName = "HK MP5A3", category = WeaponCategory.SMG, tier = 2, price = 0,
                damage = 18f, armorPen = 2, rpm = 750f, autoFire = true, magSize = 30, reloadTime = 1.70f,
                range = 23f, spreadMin = 1.4f, spreadMax = 6.0f, bloomPerShot = 0.55f,
                recoilKick = 0.52f, recoilSide = 0.38f, recoilRecovery = 12.5f, recoilShake = 0.045f, recoilPull = 0.62f, recoilTremble = 0.45f, recoilBias = 0.1f,
                noiseRadius = 21f, hasLaser = true, sfxKey = "smg", weight = 2.6f, bodyColor = Palette.PropMetalDark
            },
            new GunDef {
                id = "gun_uzi", displayName = "IMI Uzi", category = WeaponCategory.SMG, tier = 1, price = 160,
                damage = 17f, armorPen = 1, rpm = 600f, autoFire = true, magSize = 32, reloadTime = 1.8f,
                range = 19f, spreadMin = 2.4f, spreadMax = 8.6f, bloomPerShot = 0.7f,
                recoilKick = 0.62f, recoilSide = 0.55f, recoilRecovery = 11f, recoilShake = 0.055f, recoilPull = 0.7f, recoilTremble = 0.6f, recoilBias = -0.2f,
                heldLength = 0.78f, noiseRadius = 21f, sfxKey = "smg_heavy", weight = 3.2f, bodyColor = Palette.PropMetalDark
            },
            new GunDef {
                id = "gun_bizon", displayName = "PP-19 Bizon", category = WeaponCategory.SMG, tier = 2, price = 270,
                damage = 17f, armorPen = 1, rpm = 680f, autoFire = true, magSize = 64, reloadTime = 2.5f,
                range = 22f, spreadMin = 1.5f, spreadMax = 6.2f, bloomPerShot = 0.5f,
                recoilKick = 0.5f, recoilSide = 0.4f, recoilRecovery = 12f, recoilShake = 0.045f, recoilPull = 0.6f, recoilTremble = 0.5f, recoilBias = 0.2f,
                noiseRadius = 21f, sfxKey = "smg", weight = 2.9f, bodyColor = Palette.BossBlack
            },
            new GunDef {
                id = "gun_p90", displayName = "FN P90", category = WeaponCategory.SMG, tier = 3, price = 360,
                damage = 19f, armorPen = 3, rpm = 880f, autoFire = true, magSize = 50, reloadTime = 2.0f,
                range = 25f, spreadMin = 1.3f, spreadMax = 5.6f, bloomPerShot = 0.48f,
                recoilKick = 0.46f, recoilSide = 0.34f, recoilRecovery = 13.5f, recoilShake = 0.04f, recoilPull = 0.52f, recoilTremble = 0.4f, recoilBias = -0.15f,
                heldLength = 0.82f, noiseRadius = 22f, hasLaser = true, sfxKey = "smg", weight = 2.8f, bodyColor = Palette.GearSlate
            },
            new GunDef {
                id = "gun_mp7", displayName = "HK MP7A1", category = WeaponCategory.SMG, tier = 3, price = 430,
                damage = 18f, armorPen = 4, rpm = 950f, autoFire = true, magSize = 40, reloadTime = 1.6f,
                range = 26f, spreadMin = 1.1f, spreadMax = 5.2f, bloomPerShot = 0.44f,
                recoilKick = 0.44f, recoilSide = 0.32f, recoilRecovery = 13.5f, recoilShake = 0.04f, recoilPull = 0.5f, recoilTremble = 0.42f, recoilBias = 0.1f,
                hasLaser = true, heldLength = 0.76f, noiseRadius = 22f, sfxKey = "smg_sharp", weight = 2.1f, bodyColor = Palette.BossBlack
            },
            new GunDef {
                id = "gun_vector", displayName = "KRISS Vector .45", category = WeaponCategory.SMG, tier = 4, price = 520,
                damage = 17f, armorPen = 2, rpm = 1100f, autoFire = true, magSize = 33, reloadTime = 1.50f,
                range = 21f, spreadMin = 1.2f, spreadMax = 5.4f, bloomPerShot = 0.40f,
                recoilKick = 0.38f, recoilSide = 0.30f, recoilRecovery = 15.0f, recoilShake = 0.038f, recoilPull = 0.42f, recoilTremble = 0.4f, recoilBias = 0.2f,
                heldLength = 0.86f, noiseRadius = 22f, hasLaser = true, sfxKey = "smg", weight = 2.7f, bodyColor = Palette.BossBlack
            },
            new GunDef {
                id = "gun_sawnoff", displayName = "Hai Nòng Cưa Ngắn", category = WeaponCategory.Shotgun, tier = 2, price = 180,
                damage = 14f, armorPen = 1, rpm = 300f, pellets = 10, autoFire = false, magSize = 2, reloadTime = 1.6f,
                range = 8.5f, spreadMin = 11f, spreadMax = 16f, bloomPerShot = 2.4f,
                recoilKick = 2.9f, recoilSide = 0.8f, recoilRecovery = 6.5f, recoilShake = 0.24f, recoilPull = 1.9f, recoilTremble = 0.3f, recoilBias = 0.1f,
                canSuppress = false, fixedMag = true, heldLength = 0.82f, noiseRadius = 31f, sfxKey = "shotgun_big", weight = 2f, bodyColor = Palette.PropCrateWood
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
                id = "gun_m4super", displayName = "Benelli M4", category = WeaponCategory.Shotgun, tier = 3, price = 440,
                damage = 15f, armorPen = 2, rpm = 200f, pellets = 7, autoFire = false, magSize = 7, reloadTime = 2.3f,
                range = 17f, spreadMin = 7f, spreadMax = 11.5f, bloomPerShot = 1.5f,
                recoilKick = 1.7f, recoilSide = 0.45f, recoilRecovery = 8.5f, recoilShake = 0.15f, recoilPull = 1.2f, recoilTremble = 0.35f, recoilBias = 0.1f,
                noiseRadius = 29f, sfxKey = "shotgun_sharp", weight = 3.8f, bodyColor = Palette.BossBlack
            },
            new GunDef {
                id = "gun_aa12", displayName = "AA-12", category = WeaponCategory.Shotgun, tier = 4, price = 1300,
                damage = 12f, armorPen = 2, rpm = 300f, pellets = 7, autoFire = true, magSize = 20, reloadTime = 2.7f,
                range = 15f, spreadMin = 8.5f, spreadMax = 14f, bloomPerShot = 1.3f,
                recoilKick = 1.35f, recoilSide = 0.6f, recoilRecovery = 8f, recoilShake = 0.14f, recoilPull = 1.2f, recoilTremble = 0.8f, recoilBias = 0.2f,
                moveMult = 0.93f, fixedMag = true, noiseRadius = 31f, sfxKey = "shotgun_sharp", weight = 5.2f, bodyColor = Palette.PropMetalDark
            },
            new GunDef {
                id = "gun_ak74m", displayName = "AK-74M", category = WeaponCategory.AR, tier = 3, price = 320,
                damage = 31f, armorPen = 3, rpm = 600f, autoFire = true, magSize = 30, reloadTime = 2.0f,
                range = 33f, spreadMin = 1.1f, spreadMax = 5.8f, bloomPerShot = 0.72f,
                recoilKick = 1.05f, recoilSide = 0.68f, recoilRecovery = 9.5f, recoilShake = 0.09f, recoilPull = 1.0f, recoilTremble = 0.7f, recoilBias = 0.35f,
                noiseRadius = 28f, hasLaser = true, sfxKey = "rifle", weight = 3.5f, bodyColor = Palette.WallBrick
            },
            new GunDef {
                id = "gun_akm", displayName = "AKM", category = WeaponCategory.AR, tier = 3, price = 360,
                damage = 38f, armorPen = 3, rpm = 560f, autoFire = true, magSize = 30, reloadTime = 2.1f,
                range = 33f, spreadMin = 1.2f, spreadMax = 6.6f, bloomPerShot = 0.85f,
                recoilKick = 1.35f, recoilSide = 0.85f, recoilRecovery = 8.8f, recoilShake = 0.115f, recoilPull = 1.3f, recoilTremble = 0.85f, recoilBias = 0.4f,
                noiseRadius = 30f, sfxKey = "rifle_heavy", weight = 3.6f, bodyColor = Palette.WallBrick
            },
            new GunDef {
                id = "gun_famas", displayName = "FAMAS F1", category = WeaponCategory.AR, tier = 3, price = 400,
                damage = 29f, armorPen = 3, rpm = 1000f, autoFire = false, magSize = 25, reloadTime = 2f,
                range = 34f, spreadMin = 0.8f, spreadMax = 4.6f, bloomPerShot = 0.5f,
                recoilKick = 0.8f, recoilSide = 0.42f, recoilRecovery = 11.5f, recoilShake = 0.065f, recoilPull = 0.75f, recoilTremble = 0.45f, recoilBias = -0.1f,
                burst = 3, burstPause = 0.27f, heldLength = 1.05f, noiseRadius = 27f, sfxKey = "rifle_sharp", weight = 3.6f, bodyColor = Palette.GearSlate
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
                id = "gun_asval", displayName = "AS Val", category = WeaponCategory.AR, tier = 4, price = 1200,
                damage = 33f, armorPen = 4, rpm = 800f, autoFire = true, magSize = 20, reloadTime = 1.9f,
                range = 28f, spreadMin = 0.9f, spreadMax = 5f, bloomPerShot = 0.58f,
                recoilKick = 0.8f, recoilSide = 0.5f, recoilRecovery = 11f, recoilShake = 0.06f, recoilPull = 0.8f, recoilTremble = 0.55f, recoilBias = -0.25f,
                hasSuppressor = true, heldLength = 1.15f, noiseRadius = 9f, sfxKey = "silenced", weight = 2.6f, bodyColor = Palette.BossBlack
            },
            new GunDef {
                id = "gun_mosin", displayName = "Mosin-Nagant M91/30", category = WeaponCategory.Sniper, tier = 2, price = 230,
                damage = 86f, armorPen = 4, rpm = 46f, autoFire = false, magSize = 5, reloadTime = 0.62f,
                range = 46f, spreadMin = 0.3f, spreadMax = 2.6f, bloomPerShot = 1.2f,
                recoilKick = 2.2f, recoilSide = 0.3f, recoilRecovery = 7.5f, recoilShake = 0.17f, recoilPull = 1.35f, recoilTremble = 0.2f, recoilBias = 0.1f,
                loadsSingly = true, fixedMag = true, zoomLookAhead = 1.65f, actionSfx = "bolt", heldLength = 1.62f, noiseRadius = 31f, sfxKey = "bolt_rifle", weight = 4f, bodyColor = Palette.PropCrateWood
            },
            new GunDef {
                id = "gun_svd", displayName = "SVD Dragunov", category = WeaponCategory.DMR, tier = 3, price = 420,
                damage = 66f, armorPen = 4, rpm = 165f, autoFire = false, magSize = 10, reloadTime = 2.15f,
                range = 48f, spreadMin = 0.35f, spreadMax = 2.4f, bloomPerShot = 0.75f,
                recoilKick = 1.65f, recoilSide = 0.35f, recoilRecovery = 8.8f, recoilShake = 0.14f, recoilPull = 1.1f, recoilTremble = 0.25f, recoilBias = 0.15f,
                noiseRadius = 29f, zoomLookAhead = 1.75f, hasLaser = true, hasOwnScope = true, sfxKey = "rifle", weight = 4.2f, bodyColor = Palette.PropCrateWood
            },
            new GunDef {
                id = "gun_awm", displayName = "AWM .338 Lapua", category = WeaponCategory.Sniper, tier = 4, price = 650,
                damage = 115f, armorPen = 5, rpm = 65f, autoFire = false, magSize = 5, reloadTime = 2.4f,
                range = 58f, spreadMin = 0.15f, spreadMax = 1.8f, bloomPerShot = 1.0f,
                recoilKick = 2.45f, recoilSide = 0.25f, recoilRecovery = 7.0f, recoilShake = 0.20f, recoilPull = 1.5f, recoilTremble = 0.2f, recoilBias = 0f,
                noiseRadius = 34f, zoomLookAhead = 2.0f, hasLaser = true, hasOwnScope = true, sfxKey = "shotgun", weight = 5.0f, bodyColor = Palette.GearOlive
            },
            new GunDef {
                id = "gun_m82", displayName = "Barrett M82A1 .50", category = WeaponCategory.Sniper, tier = 4, price = 3500,
                damage = 190f, armorPen = 5, rpm = 80f, autoFire = false, magSize = 10, reloadTime = 3.2f,
                range = 70f, spreadMin = 0.12f, spreadMax = 2.6f, bloomPerShot = 1.6f,
                recoilKick = 3.2f, recoilSide = 0.35f, recoilRecovery = 6f, recoilShake = 0.3f, recoilPull = 1.9f, recoilTremble = 0.25f, recoilBias = 0f,
                ammoId = "rounds_50", canSuppress = false, fixedMag = true, hasOwnScope = true, pierce = 3, piercesCover = true, bulletSpeed = 85f, moveMult = 0.86f, zoomLookAhead = 2.5f, hasLaser = true, heldLength = 1.85f, noiseRadius = 62f, sfxKey = "fifty", weight = 14f, bodyColor = Palette.GearSlate
            },
            new GunDef {
                id = "gun_pkm", displayName = "PKM 7.62", category = WeaponCategory.LMG, tier = 4, price = 3000,
                damage = 35f, armorPen = 4, rpm = 680f, autoFire = true, magSize = 100, reloadTime = 4.4f,
                range = 36f, spreadMin = 1.5f, spreadMax = 6f, bloomPerShot = 0.36f,
                recoilKick = 1f, recoilSide = 0.6f, recoilRecovery = 9.5f, recoilShake = 0.09f, recoilPull = 0.9f, recoilTremble = 0.75f, recoilBias = -0.3f,
                canSuppress = false, fixedMag = true, moveMult = 0.76f, heldLength = 1.5f, noiseRadius = 33f, sfxKey = "mg", weight = 7.5f, bodyColor = Palette.PropMetalDark
            },
            new GunDef {
                id = "gun_m32", displayName = "M32 MGL 40 mm", category = WeaponCategory.Special, tier = 4, price = 4000,
                damage = 92f, armorPen = 3, rpm = 125f, autoFire = false, magSize = 6, reloadTime = 4f,
                range = 28f, spreadMin = 0.6f, spreadMax = 3f, bloomPerShot = 0.9f,
                recoilKick = 2f, recoilSide = 0.3f, recoilRecovery = 7.5f, recoilShake = 0.16f, recoilPull = 1f, recoilTremble = 0.2f, recoilBias = 0f,
                ammoId = "rounds_40", canSuppress = false, fixedMag = true, blastRadius = 3.8f, moveMult = 0.92f, heldLength = 1.05f, noiseRadius = 24f, sfxKey = "thump", weight = 5.3f, bodyColor = Palette.GearOlive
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
