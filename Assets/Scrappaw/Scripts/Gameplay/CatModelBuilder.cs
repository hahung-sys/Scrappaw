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
        public Transform throwHand; // free paw, only seen while throwing

        /// <summary>Moves the melee weapon and the body behind it.</summary>
        public readonly MeleeSwing Swing = new MeleeSwing();

        private float _bobSeed;
        private float _recoilBack;
        private float _recoilPitch;
        private float _recoilRecoverySpeed = 10f;
        private readonly Vector3 _baseMountPos = new Vector3(0.46f, 0.05f, 0.42f);

        private const float ThrowTime = 0.24f;
        private bool _holdingMelee;
        private string _meleeId, _grenadeId, _gunId;
        private GameObject _meleeModel, _grenadeModel, _gunModel;
        private float _aimThrow, _throwLeft;
        private bool _aimingThrow;
        private Vector2 _flinch, _flinchSpeed; // degrees of pitch and roll

        private void Awake() => _bobSeed = Random.Range(0f, 100f);

        /// <summary>Rocks the body away from a blow.</summary>
        public void Flinch(Vector3 worldDir, float degrees)
        {
            Vector3 d = transform.InverseTransformDirection(worldDir);
            _flinchSpeed += new Vector2(d.z, -d.x) * (degrees * 17f);
        }

        /// <summary>Raises the free paw with a grenade in it; null lowers it.</summary>
        public void AimThrow(string grenadeId)
        {
            _aimingThrow = grenadeId != null;
            if (grenadeId == null || grenadeId == _grenadeId || throwHand == null) return;
            if (_grenadeModel != null) Destroy(_grenadeModel);
            _grenadeId = grenadeId;
            _grenadeModel = HeldModels.Spawn(grenadeId, throwHand);
            if (_grenadeModel != null) _grenadeModel.transform.localPosition = new Vector3(0f, 0.18f, 0f);
        }

        /// <summary>Where a grenade leaves the paw.</summary>
        public Vector3 ThrowPoint => throwHand != null && throwHand.gameObject.activeInHierarchy ? throwHand.position + Vector3.up * 0.18f : transform.position + Vector3.up * 1.2f;

        public void ReleaseThrow()
        {
            _aimingThrow = false;
            _throwLeft = ThrowTime;
            if (_grenadeModel != null) Destroy(_grenadeModel);
            _grenadeId = null;
        }

        private void TickThrow(float dt, out float twist, out float lean)
        {
            twist = lean = 0f;
            _throwLeft = Mathf.Max(0f, _throwLeft - dt);
            _aimThrow = _throwLeft > 0f ? 1f : Mathf.MoveTowards(_aimThrow, _aimingThrow ? 1f : 0f, dt * 8f);
            if (throwHand == null) return;
            throwHand.gameObject.SetActive(_aimThrow > 0.01f);
            if (_aimThrow <= 0.01f) return;
            Vector3 low = new Vector3(-0.42f, -0.05f, 0.20f), back = new Vector3(-0.74f, 0.52f, -0.12f), front = new Vector3(-0.18f, 0.30f, 0.86f);
            float k = Mathf.SmoothStep(0f, 1f, _aimThrow), go = 0f;
            if (_throwLeft > 0f)
            {
                go = 1f - _throwLeft / ThrowTime;
                go = 1f - (1f - go) * (1f - go) * (1f - go);
                if (_throwLeft <= dt) _aimThrow = 0f;
            }
            Vector3 p = Vector3.Lerp(Vector3.Lerp(low, back, k), front, go);
            p.y += Mathf.Sin(go * Mathf.PI) * 0.38f;
            throwHand.localPosition = p;
            throwHand.localRotation = Quaternion.Euler(Mathf.Lerp(-28f * k, 60f, go), 0f, 0f);
            twist = Mathf.Lerp(-24f * k, 26f, go);
            lean = Mathf.Lerp(-6f * k, 13f, go);
        }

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
            Swing.Tick(Time.deltaTime, transform, bodyRoot);
            TickThrow(Time.deltaTime, out float throwTwist, out float throwLean);
            bool swinging = _holdingMelee || Swing.Active;
            ShowMelee(swinging);
            if (bodyRoot != null)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.03f);
                _flinchSpeed += (-_flinch * 260f - _flinchSpeed * 17f) * dt;
                _flinch = Vector2.ClampMagnitude(_flinch + _flinchSpeed * dt, 34f);
                bodyRoot.localRotation = Quaternion.Euler(_flinch.x + throwLean, throwTwist, _flinch.y)
                    * (swinging ? MeleeSwing.BodyRotation(Swing.Current) : Quaternion.identity);
                if (swinging) bodyRoot.localPosition += new Vector3(0f, 0f, Swing.Current.step);
            }
            if (weaponMount != null && swinging)
            {
                weaponMount.localPosition = Swing.Current.Position;
                weaponMount.localRotation = Swing.Current.Rotation;
            }
            else if (weaponMount != null)
            {
                _recoilBack = Mathf.Lerp(_recoilBack, 0f, _recoilRecoverySpeed * Time.deltaTime);
                _recoilPitch = Mathf.Lerp(_recoilPitch, 0f, _recoilRecoverySpeed * Time.deltaTime);
                weaponMount.localPosition = _baseMountPos + new Vector3(0f, _recoilBack * 0.16f, -_recoilBack);
                weaponMount.localRotation = Quaternion.Euler(-_recoilPitch, 0f, 0f);
            }
        }

        private void ShowMelee(bool melee)
        {
            if (gunVisual != null && gunVisual.activeSelf == melee) gunVisual.SetActive(!melee);
            if (meleeVisual != null && meleeVisual.activeSelf != melee) meleeVisual.SetActive(melee);
        }

        /// <summary>Puts the real model of the gun in the paws and moves the attachments to where they belong on it.</summary>
        private void ShowGun(GunDef gun)
        {
            _gunId = gun.id;
            if (_gunModel != null) Destroy(_gunModel);
            _gunModel = HeldModels.Spawn(gun.id, gunVisual.transform);
            foreach (Transform part in gunVisual.transform)
                if (part.name == "Receiver" || part.name == "Barrel" || part.name == "Mag") part.gameObject.SetActive(_gunModel == null); // plain stand-in
            if (_gunModel == null) return;
            Place(partSuppressor, "Muzzle", new Vector3(0f, 0f, 0.13f), new Vector3(0.1f, 0.17f, 0.1f));
            Place(partCompensator, "Muzzle", new Vector3(0f, 0f, 0.04f), new Vector3(0.1f, 0.1f, 0.14f));
            Place(partRedDot, "Rail", new Vector3(0f, 0.045f, 0f), new Vector3(0.08f, 0.1f, 0.12f));
            Place(partScope, "Rail", new Vector3(0f, 0.06f, 0f), new Vector3(0.09f, 0.19f, 0.09f));
            Place(partDrumMag, "Mag", Vector3.zero, new Vector3(0.23f, 0.07f, 0.23f));
            Place(partLaserPod, "Muzzle", new Vector3(0f, -0.07f, -0.34f), new Vector3(0.07f, 0.06f, 0.14f));
        }

        private void Place(GameObject part, string anchor, Vector3 offset, Vector3 size)
        {
            Transform at = part != null ? _gunModel.transform.Find(anchor) : null;
            if (at == null) return;
            part.transform.localPosition = at.localPosition + offset;
            part.transform.localScale = size;
        }

        public void RefreshLoadoutVisuals(GunDef gun, GunModState mods, MeleeDef melee, ArmorDef armor, bool holdingMelee)
        {
            _holdingMelee = holdingMelee;
            if (melee != null && melee.id != _meleeId && meleeVisual != null)
            {
                _meleeId = melee.id;
                if (_meleeModel != null) Destroy(_meleeModel);
                _meleeModel = HeldModels.Spawn(melee.id, meleeVisual.transform);
                foreach (Transform part in meleeVisual.transform)
                    if (part.name == "Blade" || part.name == "Handle") part.gameObject.SetActive(_meleeModel == null); // plain stand-in
            }
            ShowMelee(holdingMelee || Swing.Active);

            if (vestRenderer != null && armor != null)
                vestRenderer.sharedMaterial = Palette.MakeToyMaterial(armor.vestColor, 0.32f, 0.14f);

            if (gun != null && gunVisual != null && gun.id != _gunId) ShowGun(gun);

            if (gunReceiverRenderer != null && gun != null)
                gunReceiverRenderer.sharedMaterial = Palette.MakeToyMaterial(gun.bodyColor, 0.35f, 0.35f);

            if (meleeBladeRenderer != null && melee != null)
                meleeBladeRenderer.sharedMaterial = Palette.MakeToyMaterial(melee.bladeColor, 0.50f, 0.35f);

            if (partBackPan != null)
                partBackPan.SetActive(melee != null && melee.blocksBackShots && !holdingMelee);

            if (mods != null && !holdingMelee)
            {
                if (partSuppressor != null)  partSuppressor.SetActive(mods.muzzle != null && mods.muzzle.id == "muz_supp" && (gun == null || (gun.canSuppress && !gun.hasSuppressor)));
                if (partCompensator != null) partCompensator.SetActive(mods.muzzle != null && mods.muzzle.id == "muz_comp" && (gun == null || (!gun.hasSuppressor && gun.blastRadius <= 0f)));
                if (partRedDot != null)      partRedDot.SetActive(mods.optic != null && mods.optic.id == "opt_reddot" && (gun == null || !gun.hasOwnScope));
                if (partScope != null)       partScope.SetActive(mods.optic != null && mods.optic.id == "opt_scope" && (gun == null || !gun.hasOwnScope));
                if (partDrumMag != null)     partDrumMag.SetActive(mods.magazine != null && mods.magazine.id == "mag_drum" && (gun == null || !gun.fixedMag));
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
            MakePart(PrimitiveType.Sphere, "Paw", melee.transform, matFur, new Vector3(0f, 0f, 0.02f), Vector3.one * 0.24f, Quaternion.identity);
            melee.SetActive(false);
            rig.meleeVisual = melee;

            var hand = new GameObject("ThrowPaw");
            hand.transform.SetParent(root, false);
            MakePart(PrimitiveType.Sphere, "Paw", hand.transform, matFur, Vector3.zero, Vector3.one * 0.26f, Quaternion.identity);
            hand.SetActive(false);
            rig.throwHand = hand.transform;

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

        public static GameObject MakePart(PrimitiveType type, string name, Transform parent, Material mat, Vector3 pos, Vector3 scale, Quaternion rot)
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
