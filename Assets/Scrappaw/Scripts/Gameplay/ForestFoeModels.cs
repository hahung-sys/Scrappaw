using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    public static class ForestFoeModels
    {
        public static CatRigRefs BuildFeral(Transform parent)
        {
            var rig = parent.gameObject.AddComponent<CatRigRefs>();

            Material matFur    = Palette.MakeToyMaterial(Palette.PropCrateWood, 0.24f, 0.02f);
            Material matStripe = Palette.MakeToyMaterial(Palette.WallTrim, 0.26f, 0.04f);
            Material matDark   = Palette.MakeToyMaterial(Palette.BossBlack, 0.30f, 0.08f);
            Material matCream  = Palette.MakeToyMaterial(Palette.HeroCream, 0.35f, 0.05f);
            Material matEye    = Palette.MakeToyMaterial(Palette.LanternAmber, 0.65f, 0.05f, Palette.LanternAmber * 1.8f);

            var root = new GameObject("CatVisual").transform;
            root.SetParent(parent, false);
            root.localPosition = new Vector3(0f, 0.72f, 0f);
            rig.bodyRoot = root;

            // Lean long body along Z (~1.5 m nose to rump, ~0.95 m shoulder height above ground)
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "Chest", root, matFur,
                new Vector3(0f, 0.00f, 0.18f), new Vector3(0.58f, 0.46f, 0.56f), Quaternion.Euler(6f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Capsule, "MidSpine", root, matFur,
                new Vector3(0f, -0.02f, -0.10f), new Vector3(0.42f, 0.42f, 0.42f), Quaternion.Euler(90f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "Haunch", root, matFur,
                new Vector3(0f, -0.02f, -0.42f), new Vector3(0.50f, 0.44f, 0.50f), Quaternion.Euler(-6f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Capsule, "Neck", root, matFur,
                new Vector3(0f, 0.04f, 0.36f), new Vector3(0.34f, 0.24f, 0.34f), Quaternion.Euler(76f, 0f, 0f));

            // Dark stripes across shoulders, mid-back, and haunch
            CatModelBuilder.MakePart(PrimitiveType.Cube, "Stripe1", root, matStripe,
                new Vector3(0f, 0.14f, 0.16f), new Vector3(0.55f, 0.17f, 0.09f), Quaternion.Euler(6f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "Stripe2", root, matStripe,
                new Vector3(0f, 0.11f, -0.10f), new Vector3(0.44f, 0.17f, 0.09f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "Stripe3", root, matStripe,
                new Vector3(0f, 0.11f, -0.38f), new Vector3(0.48f, 0.17f, 0.09f), Quaternion.Euler(-8f, 0f, 0f));

            // Raised spiky mane along neck and back
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ManeNeckL", root, matStripe,
                new Vector3(-0.14f, 0.21f, 0.34f), new Vector3(0.14f, 0.24f, 0.16f), Quaternion.Euler(-28f, -12f, 24f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ManeNeckR", root, matStripe,
                new Vector3(0.14f, 0.21f, 0.34f), new Vector3(0.14f, 0.24f, 0.16f), Quaternion.Euler(-28f, 12f, -24f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ManeCrest1", root, matDark,
                new Vector3(0f, 0.26f, 0.34f), new Vector3(0.15f, 0.26f, 0.16f), Quaternion.Euler(-34f, 45f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ManeCrest2", root, matStripe,
                new Vector3(0f, 0.27f, 0.15f), new Vector3(0.16f, 0.25f, 0.16f), Quaternion.Euler(-38f, 45f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ManeCrest3", root, matDark,
                new Vector3(0f, 0.22f, -0.08f), new Vector3(0.13f, 0.21f, 0.13f), Quaternion.Euler(-42f, 45f, 0f));

            // Big head set low in front
            var headPivot = new GameObject("Head").transform;
            headPivot.SetParent(root, false);
            headPivot.localPosition = new Vector3(0f, 0.00f, 0.52f);

            CatModelBuilder.MakePart(PrimitiveType.Sphere, "Skull", headPivot, matFur,
                Vector3.zero, new Vector3(0.52f, 0.44f, 0.48f), Quaternion.Euler(8f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "Muzzle", headPivot, matFur,
                new Vector3(0f, -0.07f, 0.21f), new Vector3(0.28f, 0.20f, 0.24f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "Jaw", headPivot, matStripe,
                new Vector3(0f, -0.15f, 0.17f), new Vector3(0.20f, 0.09f, 0.20f), Quaternion.Euler(12f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "Nose", headPivot, matDark,
                new Vector3(0f, -0.02f, 0.32f), new Vector3(0.09f, 0.07f, 0.06f), Quaternion.Euler(0f, 0f, 45f));

            CatModelBuilder.MakePart(PrimitiveType.Sphere, "EyeL", headPivot, matEye,
                new Vector3(-0.13f, 0.06f, 0.20f), new Vector3(0.095f, 0.08f, 0.08f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "EyeR", headPivot, matEye,
                new Vector3(0.13f, 0.06f, 0.20f), new Vector3(0.095f, 0.08f, 0.08f), Quaternion.identity);

            // Intact left ear and torn right ear
            CatModelBuilder.MakePart(PrimitiveType.Cube, "EarL", headPivot, matFur,
                new Vector3(-0.18f, 0.23f, -0.04f), new Vector3(0.12f, 0.24f, 0.07f), Quaternion.Euler(-10f, -15f, 22f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "EarRBase", headPivot, matFur,
                new Vector3(0.18f, 0.19f, -0.04f), new Vector3(0.12f, 0.13f, 0.07f), Quaternion.Euler(-10f, 15f, -24f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "EarRTorn", headPivot, matStripe,
                new Vector3(0.24f, 0.25f, -0.05f), new Vector3(0.06f, 0.10f, 0.06f), Quaternion.Euler(-14f, 18f, -44f));

            // Fangs
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FangL", headPivot, matCream,
                new Vector3(-0.07f, -0.13f, 0.27f), new Vector3(0.035f, 0.10f, 0.035f), Quaternion.Euler(8f, 45f, 4f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FangR", headPivot, matCream,
                new Vector3(0.07f, -0.13f, 0.27f), new Vector3(0.035f, 0.10f, 0.035f), Quaternion.Euler(8f, 45f, -4f));

            // Four legs, paws reaching down to y = -0.70, and front claws
            CatModelBuilder.MakePart(PrimitiveType.Capsule, "LegFL", root, matFur,
                new Vector3(-0.21f, -0.34f, 0.24f), new Vector3(0.18f, 0.30f, 0.19f), Quaternion.Euler(6f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Capsule, "LegFR", root, matFur,
                new Vector3(0.21f, -0.34f, 0.24f), new Vector3(0.18f, 0.30f, 0.19f), Quaternion.Euler(6f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "PawFL", root, matStripe,
                new Vector3(-0.21f, -0.62f, 0.28f), new Vector3(0.20f, 0.16f, 0.24f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "PawFR", root, matStripe,
                new Vector3(0.21f, -0.62f, 0.28f), new Vector3(0.20f, 0.16f, 0.24f), Quaternion.identity);

            CatModelBuilder.MakePart(PrimitiveType.Capsule, "LegBL", root, matFur,
                new Vector3(-0.20f, -0.34f, -0.42f), new Vector3(0.20f, 0.30f, 0.22f), Quaternion.Euler(-10f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Capsule, "LegBR", root, matFur,
                new Vector3(0.20f, -0.34f, -0.42f), new Vector3(0.20f, 0.30f, 0.22f), Quaternion.Euler(-10f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "PawBL", root, matStripe,
                new Vector3(-0.20f, -0.62f, -0.36f), new Vector3(0.19f, 0.16f, 0.24f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "PawBR", root, matStripe,
                new Vector3(0.20f, -0.62f, -0.36f), new Vector3(0.19f, 0.16f, 0.24f), Quaternion.identity);

            CatModelBuilder.MakePart(PrimitiveType.Cube, "ClawFL1", root, matCream,
                new Vector3(-0.25f, -0.66f, 0.40f), new Vector3(0.03f, 0.035f, 0.10f), Quaternion.Euler(18f, -6f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ClawFL2", root, matCream,
                new Vector3(-0.17f, -0.66f, 0.41f), new Vector3(0.03f, 0.035f, 0.10f), Quaternion.Euler(18f, 4f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ClawFR1", root, matCream,
                new Vector3(0.17f, -0.66f, 0.41f), new Vector3(0.03f, 0.035f, 0.10f), Quaternion.Euler(18f, -4f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ClawFR2", root, matCream,
                new Vector3(0.25f, -0.66f, 0.40f), new Vector3(0.03f, 0.035f, 0.10f), Quaternion.Euler(18f, 6f, 0f));

            // Bushy tail on pivot driven to Euler(-48, sway, 0) by CatRigRefs.Update
            var tailPivot = new GameObject("Tail").transform;
            tailPivot.SetParent(root, false);
            tailPivot.localPosition = new Vector3(0f, 0.04f, -0.60f);
            tailPivot.localRotation = Quaternion.Euler(-48f, 0f, 0f);
            rig.tail = tailPivot;

            CatModelBuilder.MakePart(PrimitiveType.Sphere, "TailBase", tailPivot, matFur,
                new Vector3(0f, 0.14f, 0f), new Vector3(0.20f, 0.30f, 0.20f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "TailMid", tailPivot, matStripe,
                new Vector3(0f, 0.34f, 0f), new Vector3(0.24f, 0.32f, 0.24f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "TailTip", tailPivot, matDark,
                new Vector3(0f, 0.52f, 0f), new Vector3(0.17f, 0.26f, 0.17f), Quaternion.identity);

            return rig;
        }

        public static void DressScout(CatRigRefs rig)
        {
            if (rig == null || rig.bodyRoot == null || rig.head == null) return;

            Material matOlive = Palette.MakeToyMaterial(Palette.GearOlive, 0.22f, 0.04f);
            Material matSage  = Palette.MakeToyMaterial(Palette.PropAwningSage, 0.24f, 0.04f);
            Material matTwig  = Palette.MakeToyMaterial(Palette.WallTrim, 0.20f, 0.02f);

            Transform head = rig.head;
            Transform root = rig.bodyRoot;

            // Hood over crown, back, and sides of head (face stays visible)
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "HoodCrown", head, matOlive,
                new Vector3(0f, 0.30f, -0.14f), new Vector3(1.10f, 0.72f, 1.00f), Quaternion.Euler(-10f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "HoodBack", head, matSage,
                new Vector3(0f, -0.02f, -0.34f), new Vector3(1.06f, 0.92f, 0.64f), Quaternion.Euler(14f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "HoodSideL", head, matSage,
                new Vector3(-0.46f, 0.06f, -0.12f), new Vector3(0.34f, 0.76f, 0.72f), Quaternion.Euler(0f, 16f, -12f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "HoodSideR", head, matOlive,
                new Vector3(0.46f, 0.06f, -0.16f), new Vector3(0.32f, 0.74f, 0.66f), Quaternion.Euler(0f, -16f, 12f));

            CatModelBuilder.MakePart(PrimitiveType.Cube, "HoodLeafTopL", head, matSage,
                new Vector3(-0.26f, 0.56f, -0.16f), new Vector3(0.32f, 0.08f, 0.28f), Quaternion.Euler(-18f, 25f, 16f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "HoodLeafTopR", head, matOlive,
                new Vector3(0.24f, 0.58f, -0.22f), new Vector3(0.30f, 0.08f, 0.26f), Quaternion.Euler(-22f, -32f, -14f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "HoodLeafBack", head, matSage,
                new Vector3(0f, 0.44f, -0.52f), new Vector3(0.38f, 0.09f, 0.32f), Quaternion.Euler(-42f, 18f, 6f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "HoodTwigL", head, matTwig,
                new Vector3(-0.36f, 0.58f, -0.18f), new Vector3(0.055f, 0.36f, 0.055f), Quaternion.Euler(-24f, 10f, 38f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "HoodTwigR", head, matTwig,
                new Vector3(0.30f, 0.56f, -0.26f), new Vector3(0.05f, 0.32f, 0.05f), Quaternion.Euler(-32f, -14f, -34f));

            // Shaggy cloak, ragged leaves, and twigs over shoulders and back (clear of x > 0.3, z > 0.2)
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "CloakMantle", root, matOlive,
                new Vector3(-0.04f, 0.24f, -0.22f), new Vector3(0.96f, 0.34f, 0.72f), Quaternion.Euler(18f, 0f, 4f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "CloakShoulderL", root, matSage,
                new Vector3(-0.36f, 0.18f, 0.02f), new Vector3(0.44f, 0.32f, 0.56f), Quaternion.Euler(14f, 18f, 22f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "CloakShoulderR", root, matSage,
                new Vector3(0.32f, 0.20f, -0.18f), new Vector3(0.38f, 0.28f, 0.44f), Quaternion.Euler(18f, -20f, -20f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "CloakBackUpper", root, matSage,
                new Vector3(0f, 0.04f, -0.44f), new Vector3(0.86f, 0.56f, 0.30f), Quaternion.Euler(16f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "CloakBackLower", root, matOlive,
                new Vector3(0f, -0.24f, -0.50f), new Vector3(0.94f, 0.50f, 0.26f), Quaternion.Euler(12f, 0f, 0f));

            CatModelBuilder.MakePart(PrimitiveType.Cube, "CloakRagL1", root, matOlive,
                new Vector3(-0.40f, -0.06f, -0.18f), new Vector3(0.26f, 0.32f, 0.08f), Quaternion.Euler(12f, 58f, 18f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CloakRagL2", root, matSage,
                new Vector3(-0.36f, -0.32f, -0.34f), new Vector3(0.24f, 0.28f, 0.07f), Quaternion.Euler(18f, 34f, -14f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CloakRagC1", root, matOlive,
                new Vector3(-0.14f, -0.02f, -0.56f), new Vector3(0.28f, 0.26f, 0.07f), Quaternion.Euler(22f, -12f, 28f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CloakRagC2", root, matSage,
                new Vector3(0.14f, -0.08f, -0.57f), new Vector3(0.28f, 0.26f, 0.07f), Quaternion.Euler(20f, 14f, -24f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CloakRagC3", root, matSage,
                new Vector3(0f, -0.38f, -0.58f), new Vector3(0.30f, 0.26f, 0.07f), Quaternion.Euler(14f, 6f, 36f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CloakRagR1", root, matOlive,
                new Vector3(0.32f, -0.10f, -0.38f), new Vector3(0.24f, 0.30f, 0.07f), Quaternion.Euler(16f, -38f, -18f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CloakRagR2", root, matSage,
                new Vector3(0.28f, -0.36f, -0.48f), new Vector3(0.24f, 0.26f, 0.07f), Quaternion.Euler(16f, -22f, 22f));

            CatModelBuilder.MakePart(PrimitiveType.Cube, "ShoulderLeafL", root, matOlive,
                new Vector3(-0.34f, 0.30f, -0.04f), new Vector3(0.24f, 0.07f, 0.22f), Quaternion.Euler(18f, 34f, 26f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ShoulderLeafR", root, matSage,
                new Vector3(0.28f, 0.30f, -0.22f), new Vector3(0.24f, 0.07f, 0.20f), Quaternion.Euler(22f, -38f, -20f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BackLeafTop", root, matSage,
                new Vector3(0.04f, 0.26f, -0.44f), new Vector3(0.28f, 0.08f, 0.24f), Quaternion.Euler(38f, 26f, -10f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "ShoulderTwigL", root, matTwig,
                new Vector3(-0.38f, 0.34f, -0.18f), new Vector3(0.035f, 0.20f, 0.035f), Quaternion.Euler(-26f, 14f, 40f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BackTwigR", root, matTwig,
                new Vector3(0.24f, 0.24f, -0.48f), new Vector3(0.032f, 0.19f, 0.032f), Quaternion.Euler(-38f, -18f, -28f));
        }

        public static void DressHunter(CatRigRefs rig)
        {
            if (rig == null || rig.bodyRoot == null || rig.head == null) return;

            Material matLeather = Palette.MakeToyMaterial(Palette.WallTrim, 0.28f, 0.08f);
            Material matTrim    = Palette.MakeToyMaterial(Palette.PropCrateWood, 0.26f, 0.06f);
            Material matBlack   = Palette.MakeToyMaterial(Palette.BossBlack, 0.35f, 0.12f);
            Material matFeather = Palette.MakeToyMaterial(Palette.PropGasRed, 0.30f, 0.04f);
            Material matScar    = Palette.MakeToyMaterial(Palette.DangerCoral, 0.28f, 0.02f);
            Material matBrass   = Palette.MakeToyMaterial(Palette.BossGold, 0.62f, 0.72f);
            Material matBone    = Palette.MakeToyMaterial(Palette.HeroCream, 0.35f, 0.05f);
            Material matBlanket = Palette.MakeToyMaterial(Palette.PropAwningWarm, 0.20f, 0.02f);
            Material matSteel   = Palette.MakeToyMaterial(Palette.TurtleMetal, 0.55f, 0.68f);

            Transform head = rig.head;
            Transform root = rig.bodyRoot;

            // Wide-brimmed ranger hat with feather
            Quaternion hatTilt = Quaternion.Euler(-6f, 0f, -4f);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "HatBrim", head, matLeather,
                new Vector3(0f, 0.36f, -0.02f), new Vector3(1.78f, 0.06f, 1.76f), hatTilt);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "HatCrown", head, matLeather,
                new Vector3(0.02f, 0.64f, -0.05f), new Vector3(0.92f, 0.28f, 0.96f), hatTilt);
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "HatTop", head, matLeather,
                new Vector3(0.02f, 0.86f, -0.07f), new Vector3(0.84f, 0.22f, 0.88f), hatTilt);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "HatBand", head, matTrim,
                new Vector3(0.01f, 0.46f, -0.03f), new Vector3(0.97f, 0.08f, 1.01f), hatTilt);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "HatFeather", head, matFeather,
                new Vector3(-0.46f, 0.76f, -0.14f), new Vector3(0.10f, 0.58f, 0.20f), Quaternion.Euler(-24f, 12f, 28f));

            // Black eye patch over left eye (x < 0), strap, and scar
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "EyePatch", head, matBlack,
                new Vector3(-0.21f, 0.09f, 0.47f), new Vector3(0.24f, 0.04f, 0.22f), Quaternion.Euler(82f, -22f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "PatchStrapTop", head, matBlack,
                new Vector3(-0.08f, 0.22f, 0.34f), new Vector3(0.58f, 0.055f, 0.06f), Quaternion.Euler(10f, -26f, 24f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "PatchStrapSide", head, matBlack,
                new Vector3(-0.42f, 0.09f, 0.22f), new Vector3(0.06f, 0.055f, 0.54f), Quaternion.Euler(0f, 22f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "HunterScarUpper", head, matScar,
                new Vector3(-0.23f, 0.24f, 0.45f), new Vector3(0.055f, 0.20f, 0.045f), Quaternion.Euler(-14f, -18f, -18f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "HunterScarLower", head, matScar,
                new Vector3(-0.18f, -0.07f, 0.48f), new Vector3(0.055f, 0.20f, 0.045f), Quaternion.Euler(12f, -18f, -16f));

            // Heavy upturned coat collar and lapels
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CollarBack", root, matLeather,
                new Vector3(0f, 0.30f, -0.34f), new Vector3(0.76f, 0.28f, 0.14f), Quaternion.Euler(-18f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CollarSideL", root, matLeather,
                new Vector3(-0.40f, 0.27f, -0.08f), new Vector3(0.14f, 0.26f, 0.56f), Quaternion.Euler(0f, 10f, 18f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CollarSideR", root, matLeather,
                new Vector3(0.40f, 0.27f, -0.08f), new Vector3(0.14f, 0.26f, 0.56f), Quaternion.Euler(0f, -10f, -18f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "LapelL", root, matTrim,
                new Vector3(-0.24f, 0.20f, 0.28f), new Vector3(0.24f, 0.22f, 0.10f), Quaternion.Euler(18f, -24f, -22f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "LapelR", root, matTrim,
                new Vector3(0.24f, 0.20f, 0.28f), new Vector3(0.24f, 0.22f, 0.10f), Quaternion.Euler(18f, 24f, 22f));

            // Crossed ammunition belts with rows of small brass cylinders
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BandolierA", root, matLeather,
                new Vector3(0f, -0.02f, 0.39f), new Vector3(0.11f, 0.78f, 0.05f), Quaternion.Euler(0f, 0f, 40f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BandolierB", root, matLeather,
                new Vector3(0f, -0.02f, 0.40f), new Vector3(0.11f, 0.78f, 0.05f), Quaternion.Euler(0f, 0f, -40f));

            float[] shellOffsets = { -0.24f, -0.10f, 0.10f, 0.24f };
            Vector3 shellScale = new Vector3(0.05f, 0.065f, 0.05f);
            for (int i = 0; i < shellOffsets.Length; i++)
            {
                float o = shellOffsets[i];
                float zCurve = 0.425f - Mathf.Abs(o) * 0.16f;
                CatModelBuilder.MakePart(PrimitiveType.Cylinder, "ShellA" + i, root, matBrass,
                    new Vector3(-o, -0.02f + o * 0.84f, zCurve), shellScale, Quaternion.Euler(0f, 0f, -50f));
                CatModelBuilder.MakePart(PrimitiveType.Cylinder, "ShellB" + i, root, matBrass,
                    new Vector3(o, -0.02f + o * 0.84f, zCurve + 0.01f), shellScale, Quaternion.Euler(0f, 0f, 50f));
            }

            // Fish-bone necklace
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "NecklaceCord", root, matBlack,
                new Vector3(0f, 0.25f, 0.10f), new Vector3(0.62f, 0.022f, 0.62f), Quaternion.Euler(14f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FishSpine", root, matBone,
                new Vector3(0f, 0.17f, 0.44f), new Vector3(0.34f, 0.035f, 0.035f), Quaternion.Euler(0f, 0f, -4f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "FishSkull", root, matBone,
                new Vector3(-0.17f, 0.18f, 0.43f), new Vector3(0.10f, 0.09f, 0.06f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FishRib1", root, matBone,
                new Vector3(-0.07f, 0.17f, 0.445f), new Vector3(0.028f, 0.12f, 0.03f), Quaternion.Euler(0f, 0f, 12f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FishRib2", root, matBone,
                new Vector3(0.00f, 0.17f, 0.445f), new Vector3(0.028f, 0.13f, 0.03f), Quaternion.Euler(0f, 0f, 6f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FishRib3", root, matBone,
                new Vector3(0.07f, 0.17f, 0.445f), new Vector3(0.028f, 0.11f, 0.03f), Quaternion.Euler(0f, 0f, 2f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FishTail", root, matBone,
                new Vector3(0.17f, 0.16f, 0.43f), new Vector3(0.09f, 0.11f, 0.03f), Quaternion.Euler(0f, 0f, 45f));

            // Rolled blanket across upper back
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BlanketRoll", root, matBlanket,
                new Vector3(0f, 0.16f, -0.46f), new Vector3(0.26f, 0.44f, 0.26f), Quaternion.Euler(0f, 0f, 90f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BlanketStrapL", root, matLeather,
                new Vector3(-0.24f, 0.16f, -0.46f), new Vector3(0.28f, 0.045f, 0.28f), Quaternion.Euler(0f, 0f, 90f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BlanketStrapR", root, matLeather,
                new Vector3(0.24f, 0.16f, -0.46f), new Vector3(0.28f, 0.045f, 0.28f), Quaternion.Euler(0f, 0f, 90f));

            // Two toothed trap jaws on the back
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "TrapPlate", root, matBlack,
                new Vector3(0f, -0.16f, -0.46f), new Vector3(0.24f, 0.04f, 0.24f), Quaternion.Euler(90f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "TrapJawL", root, matSteel,
                new Vector3(-0.22f, -0.16f, -0.50f), new Vector3(0.07f, 0.44f, 0.08f), Quaternion.Euler(0f, 24f, -10f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "TrapJawR", root, matSteel,
                new Vector3(0.22f, -0.16f, -0.50f), new Vector3(0.07f, 0.44f, 0.08f), Quaternion.Euler(0f, -24f, 10f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "TrapHingeTop", root, matSteel,
                new Vector3(0f, 0.04f, -0.48f), new Vector3(0.34f, 0.07f, 0.07f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "TrapHingeBot", root, matSteel,
                new Vector3(0f, -0.36f, -0.48f), new Vector3(0.34f, 0.07f, 0.07f), Quaternion.identity);

            Vector3 toothScale = new Vector3(0.08f, 0.08f, 0.05f);
            for (int i = -1; i <= 1; i++)
            {
                float ty = -0.16f + i * 0.13f;
                CatModelBuilder.MakePart(PrimitiveType.Cube, "TrapToothL" + (i + 1), root, matSteel,
                    new Vector3(-0.15f, ty, -0.53f), toothScale, Quaternion.Euler(0f, 24f, 45f));
                CatModelBuilder.MakePart(PrimitiveType.Cube, "TrapToothR" + (i + 1), root, matSteel,
                    new Vector3(0.15f, ty, -0.53f), toothScale, Quaternion.Euler(0f, -24f, 45f));
            }
        }
    }
}
