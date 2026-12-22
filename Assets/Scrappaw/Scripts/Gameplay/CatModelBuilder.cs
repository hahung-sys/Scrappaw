using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    public class CatRigRefs : MonoBehaviour
    {
        public Transform bodyRoot;
        public Transform head;
        public Transform tail;
        public Transform weaponMount;
        public GameObject gunVisual;
        public GameObject meleeVisual;
        public Renderer vestRenderer;
        public Renderer gunReceiverRenderer;
        public Renderer meleeBladeRenderer;

        // Visible 3D Gunsmith Attachment Parts
        public GameObject partSuppressor;
        public GameObject partCompensator;
        public GameObject partRedDot;
        public GameObject partScope;
        public GameObject partDrumMag;
        public GameObject partLaserPod;
        public GameObject partBackPan;

        public Light flashlight;
        public LineRenderer laserLine;

        private float _bobSeed;
        private float _recoilBack;
        private float _recoilPitch;
        private float _recoilRecoverySpeed = 10f;
        private readonly Vector3 _baseMountPos = new Vector3(0.46f, 0.05f, 0.42f);

        private void Awake() => _bobSeed = Random.Range(0f, 100f);

        public void TriggerWeaponRecoil(float kickStrength, float recoverySpeed)
        {
            _recoilBack = Mathf.Min(0.28f, _recoilBack + kickStrength * 0.095f);
            _recoilPitch = Mathf.Min(18f, _recoilPitch + kickStrength * 6.2f);
            _recoilRecoverySpeed = Mathf.Max(4f, recoverySpeed);
        }

        private void Update()
        {
            if (bodyRoot != null)
            {
                float bob = Mathf.Sin((Time.time + _bobSeed) * 3.8f) * 0.03f;
                bodyRoot.localPosition = new Vector3(0f, 0.72f + bob, 0f);
            }
            if (tail != null)
            {
                float sway = Mathf.Sin((Time.time + _bobSeed) * 2.2f) * 14f;
                tail.localRotation = Quaternion.Euler(-48f, sway, 0f);
            }
            if (weaponMount != null)
            {
                _recoilBack = Mathf.Lerp(_recoilBack, 0f, _recoilRecoverySpeed * Time.deltaTime);
                _recoilPitch = Mathf.Lerp(_recoilPitch, 0f, _recoilRecoverySpeed * Time.deltaTime);
                weaponMount.localPosition = _baseMountPos + new Vector3(0f, _recoilBack * 0.16f, -_recoilBack);
                weaponMount.localRotation = Quaternion.Euler(-_recoilPitch, 0f, 0f);
            }
        }

        public void RefreshLoadoutVisuals(GunDef gun, GunModState mods, MeleeDef melee, ArmorDef armor, bool holdingMelee)
        {
            if (gunVisual != null) gunVisual.SetActive(!holdingMelee);
            if (meleeVisual != null) meleeVisual.SetActive(holdingMelee);

            if (vestRenderer != null && armor != null)
                vestRenderer.sharedMaterial = Palette.MakeToyMaterial(armor.vestColor, 0.32f, 0.14f);

            if (gunReceiverRenderer != null && gun != null)
                gunReceiverRenderer.sharedMaterial = Palette.MakeToyMaterial(gun.bodyColor, 0.35f, 0.35f);

            if (meleeBladeRenderer != null && melee != null)
                meleeBladeRenderer.sharedMaterial = Palette.MakeToyMaterial(melee.bladeColor, 0.50f, 0.35f);

            if (partBackPan != null)
                partBackPan.SetActive(melee != null && melee.blocksBackShots && !holdingMelee);

            if (mods != null && !holdingMelee)
            {
                if (partSuppressor != null)  partSuppressor.SetActive(mods.muzzle != null && mods.muzzle.id == "muz_supp");
                if (partCompensator != null) partCompensator.SetActive(mods.muzzle != null && mods.muzzle.id == "muz_comp");
                if (partRedDot != null)      partRedDot.SetActive(mods.optic != null && mods.optic.id == "opt_reddot");
                if (partScope != null)       partScope.SetActive(mods.optic != null && mods.optic.id == "opt_scope");
                if (partDrumMag != null)     partDrumMag.SetActive(mods.magazine != null && mods.magazine.id == "mag_drum");
                if (partLaserPod != null)    partLaserPod.SetActive(mods.HasLaser);
            }
        }
    }

    /// <summary>
    /// Assembles stylized Toy-like PBR cats, 3D gunsmith attachment parts,
    /// Robo-Vacuums, NPC shopkeepers, and the "Mai Ket" safe-shell turtle.
    /// </summary>
    public static class CatModelBuilder
    {
        public static CatRigRefs BuildCat(Transform parent, Color furPrimary, Color furSecondary, Color vestColor, float scale = 1f, bool withHelmet = true, bool withBackpack = false, bool isBoss = false)
        {
            var rig = parent.gameObject.AddComponent<CatRigRefs>();
            Material matFur   = Palette.MakeToyMaterial(furPrimary, 0.26f, 0.02f);
            Material matCream = Palette.MakeToyMaterial(furSecondary, 0.25f, 0.02f);
            Material matDark  = Palette.MakeToyMaterial(Palette.ShadowSlate, 0.30f, 0.08f);
            Material matVest  = Palette.MakeToyMaterial(vestColor, 0.32f, 0.12f);

            var root = new GameObject("CatVisual").transform;
            root.SetParent(parent, false);
            root.localPosition = new Vector3(0f, 0.72f, 0f);
            root.localScale = Vector3.one * scale;
            rig.bodyRoot = root;

            var body = MakePart(PrimitiveType.Capsule, "Body", root, matFur, Vector3.zero, new Vector3(0.78f, 0.56f, 0.72f), Quaternion.identity);
            MakePart(PrimitiveType.Sphere, "Belly", body.transform, matCream, new Vector3(0f, -0.05f, 0.30f), new Vector3(0.68f, 0.72f, 0.45f), Quaternion.identity);

            var vest = MakePart(PrimitiveType.Cylinder, "Vest", root, matVest, new Vector3(0f, 0.02f, 0f), new Vector3(0.84f, 0.28f, 0.76f), Quaternion.identity);
            rig.vestRenderer = vest.GetComponent<Renderer>();

            var head = MakePart(PrimitiveType.Sphere, "Head", root, matFur, new Vector3(0f, 0.56f, 0.06f), new Vector3(0.74f, 0.64f, 0.68f), Quaternion.Euler(4f, 0f, 0f));
            rig.head = head.transform;

            MakePart(PrimitiveType.Sphere, "Muzzle", head.transform, matCream, new Vector3(0f, -0.10f, 0.42f), new Vector3(0.46f, 0.34f, 0.30f), Quaternion.identity);
            MakePart(PrimitiveType.Cube, "Nose", head.transform, matDark, new Vector3(0f, -0.02f, 0.56f), new Vector3(0.11f, 0.09f, 0.08f), Quaternion.Euler(0f, 0f, 45f));

            Material eyeMat = Palette.MakeToyMaterial(isBoss ? Palette.DangerCoral : Palette.ShadowSlate, 0.65f, 0.1f, isBoss ? Palette.DangerCoral * 1.4f : (Color?)null);
            MakePart(PrimitiveType.Sphere, "EyeL", head.transform, eyeMat, new Vector3(-0.20f, 0.08f, 0.42f), Vector3.one * 0.13f, Quaternion.identity);
            MakePart(PrimitiveType.Sphere, "EyeR", head.transform, eyeMat, new Vector3(0.20f, 0.08f, 0.42f), Vector3.one * 0.13f, Quaternion.identity);

            MakePart(PrimitiveType.Cube, "EarL", head.transform, matFur, new Vector3(-0.30f, 0.46f, 0.02f), new Vector3(0.24f, 0.42f, 0.12f), Quaternion.Euler(0f, -10f, 16f));
            MakePart(PrimitiveType.Cube, "EarR", head.transform, matFur, new Vector3(0.30f, 0.46f, 0.02f), new Vector3(0.24f, 0.42f, 0.12f), Quaternion.Euler(0f, 10f, -16f));

            if (withHelmet)
            {
                Color helmCol = isBoss ? Palette.BossGold : Palette.GearOlive;
                MakePart(PrimitiveType.Sphere, "Helmet", head.transform, Palette.MakeToyMaterial(helmCol, 0.35f, 0.18f),
                    new Vector3(0f, 0.24f, -0.02f), new Vector3(1.06f, 0.68f, 1.04f), Quaternion.identity);
            }

            if (isBoss)
            {
                MakePart(PrimitiveType.Cube, "BossScar", head.transform, Palette.MakeToyMaterial(Palette.DangerCoral, 0.3f, 0f),
                    new Vector3(0.18f, 0.10f, 0.47f), new Vector3(0.26f, 0.05f, 0.04f), Quaternion.Euler(0f, 0f, 38f));
            }

            if (withBackpack)
            {
                MakePart(PrimitiveType.Cube, "Backpack", root, Palette.MakeToyMaterial(Palette.PropCrateWood, 0.22f, 0.05f),
                    new Vector3(0f, 0.06f, -0.46f), new Vector3(0.56f, 0.56f, 0.34f), Quaternion.identity);

                // Cast-iron pan strapped to backpack ("Chảo Gang Đen")
                var pan = MakePart(PrimitiveType.Cylinder, "BackPan", root, Palette.MakeToyMaterial(Palette.BossBlack, 0.45f, 0.55f),
                    new Vector3(0.08f, 0.10f, -0.66f), new Vector3(0.52f, 0.04f, 0.52f), Quaternion.Euler(90f, 0f, 0f));
                pan.SetActive(false);
                rig.partBackPan = pan;
            }

            MakePart(PrimitiveType.Capsule, "LegL", root, matFur, new Vector3(-0.22f, -0.48f, 0.04f), new Vector3(0.24f, 0.24f, 0.24f), Quaternion.identity);
            MakePart(PrimitiveType.Capsule, "LegR", root, matFur, new Vector3(0.22f, -0.48f, 0.04f), new Vector3(0.24f, 0.24f, 0.24f), Quaternion.identity);

            var tail = MakePart(PrimitiveType.Capsule, "Tail", root, matFur, new Vector3(0f, -0.14f, -0.42f), new Vector3(0.16f, 0.42f, 0.16f), Quaternion.Euler(-48f, 0f, 0f));
            rig.tail = tail.transform;

            var mount = new GameObject("WeaponMount").transform;
            mount.SetParent(root, false);
            mount.localPosition = new Vector3(0.46f, 0.05f, 0.42f);
            rig.weaponMount = mount;

            // Gun + 3D Gunsmith Attachment Parts
            var gun = new GameObject("GunVisual");
            gun.transform.SetParent(mount, false);
            Material gunMat = Palette.MakeToyMaterial(isBoss ? Palette.BossGold : Palette.PropMetalDark, 0.35f, 0.38f);
            var rec = MakePart(PrimitiveType.Cube, "Receiver", gun.transform, gunMat, new Vector3(0f, 0f, 0.24f), new Vector3(0.18f, 0.20f, 0.72f), Quaternion.identity);
            rig.gunReceiverRenderer = rec.GetComponent<Renderer>();
            MakePart(PrimitiveType.Cube, "Barrel", gun.transform, matDark, new Vector3(0f, 0.03f, 0.72f), new Vector3(0.09f, 0.09f, 0.45f), Quaternion.identity);
            MakePart(PrimitiveType.Cube, "Mag", gun.transform, Palette.MakeToyMaterial(Palette.WallTrim, 0.3f, 0.2f), new Vector3(0f, -0.18f, 0.22f), new Vector3(0.11f, 0.26f, 0.14f), Quaternion.Euler(10f, 0f, 0f));

            rig.partSuppressor = MakePart(PrimitiveType.Cylinder, "Mod_Suppressor", gun.transform, matDark, new Vector3(0f, 0.03f, 1.12f), new Vector3(0.15f, 0.24f, 0.15f), Quaternion.Euler(90f, 0f, 0f));
            rig.partCompensator = MakePart(PrimitiveType.Cube, "Mod_Comp", gun.transform, Palette.MakeToyMaterial(Palette.TurtleMetal, 0.5f, 0.5f), new Vector3(0f, 0.03f, 1.0f), new Vector3(0.15f, 0.14f, 0.18f), Quaternion.identity);
            rig.partRedDot = MakePart(PrimitiveType.Cube, "Mod_RedDot", gun.transform, Palette.MakeToyMaterial(Palette.DangerCoral, 0.4f, 0.2f), new Vector3(0f, 0.16f, 0.22f), new Vector3(0.13f, 0.13f, 0.16f), Quaternion.identity);
            rig.partScope = MakePart(PrimitiveType.Cylinder, "Mod_Scope", gun.transform, matDark, new Vector3(0f, 0.18f, 0.24f), new Vector3(0.14f, 0.26f, 0.14f), Quaternion.Euler(90f, 0f, 0f));
            rig.partDrumMag = MakePart(PrimitiveType.Cylinder, "Mod_DrumMag", gun.transform, Palette.MakeToyMaterial(Palette.GearOlive, 0.35f, 0.25f), new Vector3(0f, -0.22f, 0.26f), new Vector3(0.32f, 0.10f, 0.32f), Quaternion.Euler(0f, 0f, 90f));
            rig.partLaserPod = MakePart(PrimitiveType.Cube, "Mod_LaserPod", gun.transform, Palette.MakeToyMaterial(Palette.DangerCoral, 0.4f, 0.3f), new Vector3(0f, -0.06f, 0.64f), new Vector3(0.11f, 0.09f, 0.18f), Quaternion.identity);

            rig.partSuppressor.SetActive(false);
            rig.partCompensator.SetActive(false);
            rig.partRedDot.SetActive(false);
            rig.partScope.SetActive(false);
            rig.partDrumMag.SetActive(false);
            rig.gunVisual = gun;

            var melee = new GameObject("MeleeVisual");
            melee.transform.SetParent(mount, false);
            var blade = MakePart(PrimitiveType.Cube, "Blade", melee.transform, Palette.MakeToyMaterial(Palette.HeroCream, 0.55f, 0.45f), new Vector3(0f, 0.05f, 0.58f), new Vector3(0.09f, 0.11f, 1.15f), Quaternion.identity);
            rig.meleeBladeRenderer = blade.GetComponent<Renderer>();
            MakePart(PrimitiveType.Cube, "Handle", melee.transform, Palette.MakeToyMaterial(Palette.DangerCoral, 0.3f, 0.1f), new Vector3(0f, 0.05f, -0.05f), new Vector3(0.12f, 0.12f, 0.34f), Quaternion.identity);
            melee.SetActive(false);
            rig.meleeVisual = melee;

            return rig;
        }

        public static GameObject BuildRobotVacuum(Transform parent)
        {
            var root = new GameObject("CatVisual");
            root.transform.SetParent(parent, false);
            Material bodyMat = Palette.MakeToyMaterial(Palette.BossBlack, 0.48f, 0.55f);
            Material rimMat  = Palette.MakeToyMaterial(Palette.PropGasRed, 0.35f, 0.2f);
            Material eyeMat  = Palette.MakeToyMaterial(Palette.ArmorBlue, 0.4f, 0f, Palette.ArmorBlue * 2.0f);

            MakePart(PrimitiveType.Cylinder, "DiscBody", root.transform, bodyMat, new Vector3(0f, 0.28f, 0f), new Vector3(1.35f, 0.22f, 1.35f), Quaternion.identity);
            MakePart(PrimitiveType.Cylinder, "Bumper", root.transform, rimMat, new Vector3(0f, 0.22f, 0.08f), new Vector3(1.42f, 0.10f, 1.42f), Quaternion.identity);
            MakePart(PrimitiveType.Cylinder, "LidarTurret", root.transform, Palette.MakeToyMaterial(Palette.TurtleMetal, 0.5f, 0.5f), new Vector3(0f, 0.56f, -0.06f), new Vector3(0.52f, 0.14f, 0.52f), Quaternion.identity);
            MakePart(PrimitiveType.Cube, "Visor", root.transform, eyeMat, new Vector3(0f, 0.40f, 0.58f), new Vector3(0.52f, 0.12f, 0.12f), Quaternion.identity);
            return root;
        }

        public static GameObject BuildTurtle(Transform parent)
        {
            var root = new GameObject("TurtleVisual");
            root.transform.SetParent(parent, false);
            Material matShell = Palette.MakeToyMaterial(Palette.TurtleShell, 0.32f, 0.1f);
            Material matMetal = Palette.MakeToyMaterial(Palette.TurtleMetal, 0.45f, 0.5f);
            Material matSkin  = Palette.MakeToyMaterial(Palette.PropAwningSage, 0.28f, 0.05f);

            MakePart(PrimitiveType.Sphere, "Shell", root.transform, matShell, new Vector3(0f, 0.32f, 0f), new Vector3(0.72f, 0.48f, 0.84f), Quaternion.identity);
            MakePart(PrimitiveType.Cylinder, "SafeLock", root.transform, Palette.MakeToyMaterial(Palette.LanternAmber, 0.5f, 0.5f), new Vector3(0f, 0.56f, -0.04f), new Vector3(0.28f, 0.04f, 0.28f), Quaternion.identity);
            MakePart(PrimitiveType.Cube, "SafeStrap", root.transform, matMetal, new Vector3(0f, 0.40f, 0f), new Vector3(0.74f, 0.08f, 0.12f), Quaternion.identity);
            MakePart(PrimitiveType.Sphere, "Head", root.transform, matSkin, new Vector3(0f, 0.24f, 0.48f), Vector3.one * 0.28f, Quaternion.identity);
            MakePart(PrimitiveType.Sphere, "LegFL", root.transform, matSkin, new Vector3(-0.30f, 0.10f, 0.26f), Vector3.one * 0.18f, Quaternion.identity);
            MakePart(PrimitiveType.Sphere, "LegFR", root.transform, matSkin, new Vector3(0.30f, 0.10f, 0.26f), Vector3.one * 0.18f, Quaternion.identity);
            MakePart(PrimitiveType.Sphere, "LegBL", root.transform, matSkin, new Vector3(-0.30f, 0.10f, -0.26f), Vector3.one * 0.18f, Quaternion.identity);
            MakePart(PrimitiveType.Sphere, "LegBR", root.transform, matSkin, new Vector3(0.30f, 0.10f, -0.26f), Vector3.one * 0.18f, Quaternion.identity);
            return root;
        }

        private static GameObject MakePart(PrimitiveType type, string name, Transform parent, Material mat, Vector3 pos, Vector3 scale, Quaternion rot)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.transform.localRotation = rot;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }
    }
}
