using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    public static class ForestFoeModels2
    {
        public static void DressFox(CatRigRefs rig)
        {
            if (rig == null || rig.bodyRoot == null || rig.head == null) return;

            Material matGinger = Palette.MakeToyMaterial(Palette.HeroGinger, 0.26f, 0.02f);
            Material matCream  = Palette.MakeToyMaterial(Palette.HeroCream, 0.25f, 0.02f);
            Material matBlack  = Palette.MakeToyMaterial(Palette.BossBlack, 0.30f, 0.08f);
            Material matScarf  = Palette.MakeToyMaterial(Palette.LanternAmber, 0.24f, 0.04f);
            Material matBolt   = Palette.MakeToyMaterial(Palette.LanternAmber, 0.45f, 0.08f, Palette.LanternAmber * 0.45f);
            Material matBrass  = Palette.MakeToyMaterial(Palette.BossGold, 0.62f, 0.72f);
            Material matMetal  = Palette.MakeToyMaterial(Palette.PropMetalDark, 0.40f, 0.50f);
            Material matVolt   = Palette.MakeToyMaterial(Palette.ArmorBlue, 0.65f, 0.15f, Palette.ArmorBlue * 2.1f);

            Transform head = rig.head;
            Transform root = rig.bodyRoot;

            // Tall pointed fox ears with cream fluff and black tips
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FoxEarL", head, matGinger,
                new Vector3(-0.34f, 0.54f, 0.00f), new Vector3(0.28f, 0.52f, 0.15f), Quaternion.Euler(-6f, -14f, 18f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FoxEarR", head, matGinger,
                new Vector3(0.34f, 0.54f, 0.00f), new Vector3(0.28f, 0.52f, 0.15f), Quaternion.Euler(-6f, 14f, -18f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FoxEarInnerL", head, matCream,
                new Vector3(-0.33f, 0.50f, 0.07f), new Vector3(0.15f, 0.34f, 0.06f), Quaternion.Euler(-6f, -14f, 18f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FoxEarInnerR", head, matCream,
                new Vector3(0.33f, 0.50f, 0.07f), new Vector3(0.15f, 0.34f, 0.06f), Quaternion.Euler(-6f, 14f, -18f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FoxEarTipL", head, matBlack,
                new Vector3(-0.42f, 0.82f, -0.02f), new Vector3(0.16f, 0.26f, 0.12f), Quaternion.Euler(-8f, -14f, 22f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FoxEarTipR", head, matBlack,
                new Vector3(0.42f, 0.82f, -0.02f), new Vector3(0.16f, 0.26f, 0.12f), Quaternion.Euler(-8f, 14f, -22f));

            // Long pointed cream muzzle and cheek ruffs
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "FoxSnoutTop", head, matGinger,
                new Vector3(0f, -0.02f, 0.58f), new Vector3(0.30f, 0.22f, 0.42f), Quaternion.Euler(8f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "FoxSnoutCream", head, matCream,
                new Vector3(0f, -0.12f, 0.62f), new Vector3(0.34f, 0.22f, 0.46f), Quaternion.Euler(4f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "FoxNose", head, matBlack,
                new Vector3(0f, -0.05f, 0.84f), new Vector3(0.12f, 0.10f, 0.10f), Quaternion.Euler(0f, 0f, 45f));

            CatModelBuilder.MakePart(PrimitiveType.Cube, "CheekFluffUpperL", head, matCream,
                new Vector3(-0.44f, -0.08f, 0.20f), new Vector3(0.34f, 0.18f, 0.24f), Quaternion.Euler(0f, -18f, 18f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CheekFluffUpperR", head, matCream,
                new Vector3(0.44f, -0.08f, 0.20f), new Vector3(0.34f, 0.18f, 0.24f), Quaternion.Euler(0f, 18f, -18f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CheekFluffLowerL", head, matCream,
                new Vector3(-0.40f, -0.20f, 0.24f), new Vector3(0.28f, 0.15f, 0.20f), Quaternion.Euler(8f, -22f, 30f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CheekFluffLowerR", head, matCream,
                new Vector3(0.40f, -0.20f, 0.24f), new Vector3(0.28f, 0.15f, 0.20f), Quaternion.Euler(8f, 22f, -30f));

            // Flowing amber scarf trailing behind the back
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "ScarfNeck", root, matScarf,
                new Vector3(0f, 0.27f, 0.03f), new Vector3(0.76f, 0.09f, 0.72f), Quaternion.Euler(8f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "ScarfKnot", root, matScarf,
                new Vector3(-0.14f, 0.26f, -0.34f), new Vector3(0.22f, 0.18f, 0.22f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ScarfTailA", root, matScarf,
                new Vector3(-0.18f, 0.20f, -0.62f), new Vector3(0.24f, 0.06f, 0.46f), Quaternion.Euler(-14f, -14f, 12f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ScarfTailB", root, matScarf,
                new Vector3(-0.26f, 0.13f, -0.96f), new Vector3(0.20f, 0.055f, 0.36f), Quaternion.Euler(-6f, -24f, 18f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ScarfTailC", root, matScarf,
                new Vector3(0.06f, 0.18f, -0.58f), new Vector3(0.18f, 0.05f, 0.36f), Quaternion.Euler(-18f, 12f, -10f));

            // Oversized bushy fox tail with cream tip attached to rig.tail (compensates for BuildCat tail scale)
            if (rig.tail != null)
            {
                CatModelBuilder.MakePart(PrimitiveType.Sphere, "FoxTailBase", rig.tail, matGinger,
                    new Vector3(0f, 0.30f, 0f), new Vector3(2.2f, 0.85f, 2.2f), Quaternion.identity);
                CatModelBuilder.MakePart(PrimitiveType.Sphere, "FoxTailPlume", rig.tail, matGinger,
                    new Vector3(0f, 0.85f, 0f), new Vector3(3.0f, 1.15f, 3.0f), Quaternion.identity);
                CatModelBuilder.MakePart(PrimitiveType.Sphere, "FoxTailUpper", rig.tail, matGinger,
                    new Vector3(0f, 1.38f, 0f), new Vector3(2.6f, 0.95f, 2.6f), Quaternion.identity);
                CatModelBuilder.MakePart(PrimitiveType.Sphere, "FoxTailTipA", rig.tail, matCream,
                    new Vector3(0f, 1.78f, 0f), new Vector3(2.1f, 0.80f, 2.1f), Quaternion.identity);
                CatModelBuilder.MakePart(PrimitiveType.Sphere, "FoxTailTipB", rig.tail, matCream,
                    new Vector3(0f, 2.12f, 0f), new Vector3(1.3f, 0.65f, 1.3f), Quaternion.identity);
            }

            // Twin glowing electric coils mounted on a back harness
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CoilPlate", root, matMetal,
                new Vector3(0f, 0.04f, -0.40f), new Vector3(0.52f, 0.44f, 0.12f), Quaternion.identity);
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Quaternion tilt = Quaternion.Euler(-14f, 0f, -side * 14f);
                CatModelBuilder.MakePart(PrimitiveType.Cylinder, "CoilBase" + tag, root, matBrass,
                    new Vector3(side * 0.20f, 0.02f, -0.49f), new Vector3(0.17f, 0.05f, 0.17f), tilt);
                CatModelBuilder.MakePart(PrimitiveType.Cylinder, "CoilCore" + tag, root, matVolt,
                    new Vector3(side * 0.23f, 0.18f, -0.53f), new Vector3(0.14f, 0.16f, 0.14f), tilt);
                CatModelBuilder.MakePart(PrimitiveType.Cylinder, "CoilRing" + tag, root, matBrass,
                    new Vector3(side * 0.25f, 0.28f, -0.55f), new Vector3(0.17f, 0.03f, 0.17f), tilt);
                CatModelBuilder.MakePart(PrimitiveType.Sphere, "CoilOrb" + tag, root, matVolt,
                    new Vector3(side * 0.27f, 0.35f, -0.57f), new Vector3(0.15f, 0.15f, 0.15f), Quaternion.identity);
            }
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "CoilArc", root, matVolt,
                new Vector3(0f, 0.35f, -0.57f), new Vector3(0.045f, 0.24f, 0.045f), Quaternion.Euler(0f, 0f, 90f));

            // Brass gauntlets on both front arms and lightning flank stripes
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                CatModelBuilder.MakePart(PrimitiveType.Cylinder, "GauntletCuff" + tag, root, matMetal,
                    new Vector3(side * 0.42f, -0.02f, 0.18f), new Vector3(0.18f, 0.12f, 0.18f), Quaternion.Euler(72f, side * 16f, 0f));
                CatModelBuilder.MakePart(PrimitiveType.Sphere, "GauntletFist" + tag, root, matBrass,
                    new Vector3(side * 0.45f, -0.05f, 0.32f), new Vector3(0.24f, 0.22f, 0.26f), Quaternion.identity);

                CatModelBuilder.MakePart(PrimitiveType.Cube, "BoltUpper" + tag, root, matBolt,
                    new Vector3(side * 0.43f, 0.08f, -0.06f), new Vector3(0.05f, 0.24f, 0.09f), Quaternion.Euler(34f, 0f, side * 6f));
                CatModelBuilder.MakePart(PrimitiveType.Cube, "BoltLower" + tag, root, matBolt,
                    new Vector3(side * 0.42f, -0.08f, 0.03f), new Vector3(0.05f, 0.24f, 0.09f), Quaternion.Euler(-32f, 0f, side * 6f));
            }
        }

        public static void DressHound(CatRigRefs rig)
        {
            if (rig == null || rig.bodyRoot == null) return;

            Transform root = rig.bodyRoot;
            Transform head = rig.head != null ? rig.head : root.Find("Head");

            Material matLeather = Palette.MakeToyMaterial(Palette.WallTrim, 0.28f, 0.08f);
            Material matSpike   = Palette.MakeToyMaterial(Palette.PropMetalDark, 0.52f, 0.65f);
            Material matGold    = Palette.MakeToyMaterial(Palette.BossGold, 0.62f, 0.72f);
            Material matOlive   = Palette.MakeToyMaterial(Palette.GearOlive, 0.26f, 0.10f);
            Material matRed     = Palette.MakeToyMaterial(Palette.PropGasRed, 0.24f, 0.04f);

            // Spiked leather collar and gold owner tag around the feral neck
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "HoundCollar", root, matLeather,
                new Vector3(0f, 0.03f, 0.35f), new Vector3(0.44f, 0.065f, 0.44f), Quaternion.Euler(76f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CollarBuckle", root, matSpike,
                new Vector3(0f, 0.24f, 0.33f), new Vector3(0.11f, 0.05f, 0.09f), Quaternion.Euler(-14f, 0f, 0f));

            float[] spikeAngles = { -115f, -70f, -28f, 28f, 70f, 115f };
            for (int i = 0; i < spikeAngles.Length; i++)
            {
                float rad = spikeAngles[i] * Mathf.Deg2Rad;
                Vector3 dir = new Vector3(Mathf.Sin(rad), Mathf.Cos(rad), 0f);
                Vector3 pos = new Vector3(0f, 0.03f, 0.35f) + dir * 0.24f;
                CatModelBuilder.MakePart(PrimitiveType.Cube, "CollarSpike" + i, root, matSpike,
                    pos, new Vector3(0.05f, 0.11f, 0.05f), Quaternion.Euler(0f, 0f, -spikeAngles[i]) * Quaternion.Euler(0f, 45f, 0f));
            }

            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "TagRing", root, matSpike,
                new Vector3(0f, -0.17f, 0.40f), new Vector3(0.065f, 0.02f, 0.065f), Quaternion.Euler(0f, 0f, 90f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "OwnerTag", root, matGold,
                new Vector3(0f, -0.23f, 0.44f), new Vector3(0.13f, 0.022f, 0.13f), Quaternion.Euler(75f, 0f, 0f));

            // Small gold kennel ear-tag on the intact left ear
            if (head != null)
            {
                CatModelBuilder.MakePart(PrimitiveType.Cube, "EarTag", head, matGold,
                    new Vector3(-0.23f, 0.25f, -0.02f), new Vector3(0.06f, 0.08f, 0.045f), Quaternion.Euler(-10f, -15f, 22f));
            }

            // Olive back armor saddle with girth straps and hardware
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "ArmorBackMain", root, matOlive,
                new Vector3(0f, 0.14f, -0.06f), new Vector3(0.62f, 0.28f, 0.78f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ArmorSpinePlate", root, matOlive,
                new Vector3(0f, 0.25f, -0.06f), new Vector3(0.26f, 0.09f, 0.64f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ArmorShoulder", root, matOlive,
                new Vector3(0f, 0.19f, 0.20f), new Vector3(0.52f, 0.10f, 0.20f), Quaternion.Euler(18f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ArmorFlankL", root, matOlive,
                new Vector3(-0.29f, 0.04f, -0.06f), new Vector3(0.09f, 0.26f, 0.56f), Quaternion.Euler(0f, 0f, 14f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "ArmorFlankR", root, matOlive,
                new Vector3(0.29f, 0.04f, -0.06f), new Vector3(0.09f, 0.26f, 0.56f), Quaternion.Euler(0f, 0f, -14f));

            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "ArmorStrapFront", root, matLeather,
                new Vector3(0f, -0.01f, 0.12f), new Vector3(0.60f, 0.055f, 0.54f), Quaternion.Euler(90f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "ArmorStrapRear", root, matLeather,
                new Vector3(0f, -0.02f, -0.24f), new Vector3(0.52f, 0.055f, 0.52f), Quaternion.Euler(90f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "StrapBuckleL", root, matSpike,
                new Vector3(-0.31f, -0.01f, 0.12f), new Vector3(0.04f, 0.09f, 0.10f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "StrapBuckleR", root, matSpike,
                new Vector3(0.31f, -0.01f, 0.12f), new Vector3(0.04f, 0.09f, 0.10f), Quaternion.identity);

            // Red hound bandana behind collar with front bib and knotted tails
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BandanaWrap", root, matRed,
                new Vector3(0f, 0.02f, 0.29f), new Vector3(0.48f, 0.075f, 0.46f), Quaternion.Euler(74f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BandanaBib", root, matRed,
                new Vector3(0f, -0.09f, 0.44f), new Vector3(0.28f, 0.26f, 0.06f), Quaternion.Euler(26f, 0f, 45f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "BandanaKnot", root, matRed,
                new Vector3(-0.22f, 0.13f, 0.27f), new Vector3(0.13f, 0.12f, 0.12f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BandanaTail1", root, matRed,
                new Vector3(-0.30f, 0.12f, 0.13f), new Vector3(0.12f, 0.04f, 0.24f), Quaternion.Euler(-12f, -26f, 22f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BandanaTail2", root, matRed,
                new Vector3(-0.28f, 0.04f, 0.15f), new Vector3(0.10f, 0.04f, 0.20f), Quaternion.Euler(16f, -32f, 34f));
        }

        public static void DressMarksman(CatRigRefs rig)
        {
            if (rig == null || rig.bodyRoot == null || rig.head == null) return;

            Material matSand    = Palette.MakeToyMaterial(Palette.HouseOchre, 0.22f, 0.03f);
            Material matOlive   = Palette.MakeToyMaterial(Palette.GearOlive, 0.24f, 0.04f);
            Material matSage    = Palette.MakeToyMaterial(Palette.PropAwningSage, 0.22f, 0.03f);
            Material matLeather = Palette.MakeToyMaterial(Palette.WallTrim, 0.28f, 0.08f);
            Material matDark    = Palette.MakeToyMaterial(Palette.BossBlack, 0.35f, 0.18f);
            Material matMetal   = Palette.MakeToyMaterial(Palette.PropMetalDark, 0.45f, 0.55f);
            Material matBrass   = Palette.MakeToyMaterial(Palette.BossGold, 0.60f, 0.68f);
            Material matLens    = Palette.MakeToyMaterial(Palette.ArmorBlue, 0.72f, 0.15f, Palette.ArmorBlue * 0.85f);
            Material matFletch  = Palette.MakeToyMaterial(Palette.PropGasRed, 0.26f, 0.03f);

            Transform head = rig.head;
            Transform root = rig.bodyRoot;

            // Soft-brimmed boonie hat with drooping cloth brim panels
            Quaternion hatRot = Quaternion.Euler(-4f, 0f, 2f);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BoonieCrown", head, matSand,
                new Vector3(0f, 0.46f, -0.02f), new Vector3(0.96f, 0.20f, 0.98f), hatRot);
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "BoonieTop", head, matSand,
                new Vector3(0f, 0.62f, -0.03f), new Vector3(0.92f, 0.14f, 0.94f), hatRot);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BoonieBand", head, matOlive,
                new Vector3(0f, 0.41f, -0.02f), new Vector3(1.00f, 0.06f, 1.02f), hatRot);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BoonieBrimF", head, matSand,
                new Vector3(0f, 0.30f, 0.46f), new Vector3(1.08f, 0.06f, 0.48f), Quaternion.Euler(18f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BoonieBrimB", head, matSand,
                new Vector3(0f, 0.28f, -0.48f), new Vector3(1.12f, 0.06f, 0.50f), Quaternion.Euler(-22f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BoonieBrimL", head, matSand,
                new Vector3(-0.54f, 0.27f, -0.02f), new Vector3(0.48f, 0.06f, 1.04f), Quaternion.Euler(0f, 0f, 24f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BoonieBrimR", head, matSand,
                new Vector3(0.54f, 0.27f, -0.02f), new Vector3(0.48f, 0.06f, 1.04f), Quaternion.Euler(0f, 0f, -24f));

            // Flip-up rangefinder optics resting on forehead
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "OpticStrap", head, matDark,
                new Vector3(0f, 0.28f, 0.00f), new Vector3(1.04f, 0.055f, 1.04f), Quaternion.Euler(-6f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "OpticHinge", head, matMetal,
                new Vector3(0f, 0.29f, 0.46f), new Vector3(0.58f, 0.06f, 0.08f), Quaternion.Euler(-16f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "OpticTubeL", head, matDark,
                new Vector3(-0.20f, 0.32f, 0.52f), new Vector3(0.18f, 0.10f, 0.18f), Quaternion.Euler(72f, -10f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "OpticLensL", head, matLens,
                new Vector3(-0.21f, 0.35f, 0.61f), new Vector3(0.14f, 0.025f, 0.14f), Quaternion.Euler(72f, -10f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "OpticTubeR", head, matDark,
                new Vector3(0.20f, 0.33f, 0.56f), new Vector3(0.21f, 0.15f, 0.21f), Quaternion.Euler(72f, 10f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "OpticLensR", head, matLens,
                new Vector3(0.22f, 0.37f, 0.69f), new Vector3(0.16f, 0.025f, 0.16f), Quaternion.Euler(72f, 10f, 0f));

            // Muzzle wrap scarf covering lower face
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "MuzzleWrap", head, matSand,
                new Vector3(0f, -0.14f, 0.40f), new Vector3(0.66f, 0.36f, 0.44f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "WrapSideL", head, matSand,
                new Vector3(-0.34f, -0.12f, 0.14f), new Vector3(0.14f, 0.22f, 0.48f), Quaternion.Euler(0f, -24f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "WrapSideR", head, matSand,
                new Vector3(0.34f, -0.12f, 0.14f), new Vector3(0.14f, 0.22f, 0.48f), Quaternion.Euler(0f, 24f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "WrapKnot", head, matSand,
                new Vector3(0f, -0.14f, -0.34f), new Vector3(0.20f, 0.18f, 0.18f), Quaternion.identity);

            // Short criss-crossed camo-net cape over shoulders and upper back
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "NetYoke", root, matOlive,
                new Vector3(0f, 0.23f, -0.06f), new Vector3(0.90f, 0.08f, 0.78f), Quaternion.Euler(10f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "NetBack", root, matSage,
                new Vector3(0f, 0.05f, -0.37f), new Vector3(0.76f, 0.38f, 0.07f), Quaternion.Euler(16f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "NetShoulderL", root, matSage,
                new Vector3(-0.40f, 0.11f, -0.06f), new Vector3(0.10f, 0.28f, 0.52f), Quaternion.Euler(8f, 12f, 20f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "NetGridA", root, matSand,
                new Vector3(-0.10f, 0.06f, -0.41f), new Vector3(0.055f, 0.44f, 0.035f), Quaternion.Euler(16f, 0f, 38f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "NetGridB", root, matSand,
                new Vector3(0.10f, 0.06f, -0.41f), new Vector3(0.055f, 0.44f, 0.035f), Quaternion.Euler(16f, 0f, -38f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "NetGridC", root, matOlive,
                new Vector3(0f, 0.13f, -0.40f), new Vector3(0.72f, 0.05f, 0.035f), Quaternion.Euler(16f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "NetGridD", root, matOlive,
                new Vector3(0f, -0.04f, -0.43f), new Vector3(0.70f, 0.05f, 0.035f), Quaternion.Euler(16f, 0f, 0f));

            // Chest-slung binoculars
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BinoStrapL", root, matDark,
                new Vector3(-0.12f, 0.17f, 0.36f), new Vector3(0.04f, 0.24f, 0.03f), Quaternion.Euler(18f, 0f, -12f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BinoStrapR", root, matDark,
                new Vector3(0.12f, 0.17f, 0.36f), new Vector3(0.04f, 0.24f, 0.03f), Quaternion.Euler(18f, 0f, 12f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "BinoBridge", root, matMetal,
                new Vector3(0f, 0.05f, 0.44f), new Vector3(0.22f, 0.06f, 0.08f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BinoTubeL", root, matDark,
                new Vector3(-0.09f, 0.01f, 0.45f), new Vector3(0.11f, 0.13f, 0.11f), Quaternion.Euler(16f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BinoTubeR", root, matDark,
                new Vector3(0.09f, 0.01f, 0.45f), new Vector3(0.11f, 0.13f, 0.11f), Quaternion.Euler(16f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BinoLensL", root, matLens,
                new Vector3(-0.09f, -0.11f, 0.41f), new Vector3(0.09f, 0.02f, 0.09f), Quaternion.Euler(16f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BinoLensR", root, matLens,
                new Vector3(0.09f, -0.11f, 0.41f), new Vector3(0.09f, 0.02f, 0.09f), Quaternion.Euler(16f, 0f, 0f));

            // Back quiver / ammo tube with fletched bolts and hip pouch
            Quaternion quiverRot = Quaternion.Euler(8f, 0f, -26f);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "QuiverBody", root, matLeather,
                new Vector3(0.06f, 0.06f, -0.50f), new Vector3(0.22f, 0.38f, 0.22f), quiverRot);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "QuiverRimTop", root, matBrass,
                new Vector3(0.20f, 0.36f, -0.46f), new Vector3(0.24f, 0.04f, 0.24f), quiverRot);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "QuiverRimBot", root, matBrass,
                new Vector3(-0.08f, -0.24f, -0.54f), new Vector3(0.24f, 0.04f, 0.24f), quiverRot);
            for (int i = -1; i <= 1; i++)
            {
                Vector3 boltPos = new Vector3(0.26f + i * 0.05f, 0.49f - Mathf.Abs(i) * 0.02f, -0.44f + i * 0.03f);
                CatModelBuilder.MakePart(PrimitiveType.Cylinder, "QuiverBolt" + (i + 1), root, matBrass,
                    boltPos, new Vector3(0.035f, 0.14f, 0.035f), quiverRot);
                CatModelBuilder.MakePart(PrimitiveType.Cube, "QuiverFletch" + (i + 1), root, matFletch,
                    boltPos + new Vector3(0.05f, 0.10f, 0.01f), new Vector3(0.08f, 0.09f, 0.025f), quiverRot);
            }
            CatModelBuilder.MakePart(PrimitiveType.Cube, "AmmoHipPouch", root, matSand,
                new Vector3(-0.34f, -0.14f, -0.22f), new Vector3(0.18f, 0.20f, 0.14f), Quaternion.Euler(0f, 20f, 0f));
        }

        public static void DressTrader(CatRigRefs rig)
        {
            if (rig == null || rig.bodyRoot == null || rig.head == null) return;

            Color darkPurple    = Color.Lerp(Palette.CatnipPurple, Palette.BossBlack, 0.56f);
            Material matRobe    = Palette.MakeToyMaterial(darkPurple, 0.22f, 0.04f);
            Material matTrim    = Palette.MakeToyMaterial(Palette.CatnipPurple, 0.26f, 0.06f);
            Material matGold    = Palette.MakeToyMaterial(Palette.BossGold, 0.60f, 0.68f);
            Material matLens    = Palette.MakeToyMaterial(Palette.ArmorBlue, 0.72f, 0.15f, Palette.ArmorBlue * 0.45f);
            Material matCream   = Palette.MakeToyMaterial(Palette.HeroCream, 0.28f, 0.03f);
            Material matPack    = Palette.MakeToyMaterial(Palette.PropCrateWood, 0.24f, 0.04f);
            Material matLeather = Palette.MakeToyMaterial(Palette.WallTrim, 0.26f, 0.06f);
            Material matMetal   = Palette.MakeToyMaterial(Palette.TurtleMetal, 0.54f, 0.64f);
            Material matRope    = Palette.MakeToyMaterial(Palette.HouseOchre, 0.22f, 0.02f);
            Material matLantern = Palette.MakeToyMaterial(Palette.LanternAmber, 0.65f, 0.05f, Palette.LanternAmber * 2.1f);

            Transform head = rig.head;
            Transform root = rig.bodyRoot;

            // Deep purple cowl hood
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "TraderHoodCrown", head, matRobe,
                new Vector3(0f, 0.26f, -0.06f), new Vector3(1.16f, 0.80f, 1.12f), Quaternion.Euler(-8f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "TraderHoodBack", head, matRobe,
                new Vector3(0f, -0.02f, -0.34f), new Vector3(1.12f, 0.96f, 0.68f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "TraderHoodPeak", head, matRobe,
                new Vector3(0f, 0.28f, -0.58f), new Vector3(0.44f, 0.34f, 0.44f), Quaternion.Euler(-32f, 45f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "TraderHoodSideL", head, matRobe,
                new Vector3(-0.46f, 0.02f, 0.02f), new Vector3(0.34f, 0.86f, 0.76f), Quaternion.Euler(0f, 14f, -8f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "TraderHoodSideR", head, matRobe,
                new Vector3(0.46f, 0.02f, 0.02f), new Vector3(0.34f, 0.86f, 0.76f), Quaternion.Euler(0f, -14f, 8f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "TraderHoodTrim", head, matTrim,
                new Vector3(0f, 0.34f, 0.36f), new Vector3(0.84f, 0.09f, 0.16f), Quaternion.Euler(14f, 0f, 0f));

            // Round spectacles
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "GlassesRimL", head, matGold,
                new Vector3(-0.21f, 0.08f, 0.48f), new Vector3(0.26f, 0.035f, 0.26f), Quaternion.Euler(90f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "GlassesRimR", head, matGold,
                new Vector3(0.21f, 0.08f, 0.48f), new Vector3(0.26f, 0.035f, 0.26f), Quaternion.Euler(90f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "GlassesLensL", head, matLens,
                new Vector3(-0.21f, 0.08f, 0.49f), new Vector3(0.20f, 0.038f, 0.20f), Quaternion.Euler(90f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "GlassesLensR", head, matLens,
                new Vector3(0.21f, 0.08f, 0.49f), new Vector3(0.20f, 0.038f, 0.20f), Quaternion.Euler(90f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "GlassesBridge", head, matGold,
                new Vector3(0f, 0.10f, 0.49f), new Vector3(0.14f, 0.035f, 0.035f), Quaternion.identity);

            // Long cream beard with gold clasp
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "BeardUpper", head, matCream,
                new Vector3(0f, -0.28f, 0.42f), new Vector3(0.42f, 0.26f, 0.28f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "BeardMid", head, matCream,
                new Vector3(0f, -0.48f, 0.44f), new Vector3(0.34f, 0.32f, 0.24f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "BeardTip", head, matCream,
                new Vector3(0f, -0.68f, 0.45f), new Vector3(0.22f, 0.28f, 0.18f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BeardClasp", head, matGold,
                new Vector3(0f, -0.58f, 0.45f), new Vector3(0.24f, 0.04f, 0.20f), Quaternion.identity);

            // Long hooded robe cloak reaching the paws
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "RobeMantle", root, matRobe,
                new Vector3(0f, 0.20f, -0.04f), new Vector3(1.06f, 0.38f, 0.92f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "RobeSkirt", root, matRobe,
                new Vector3(0f, -0.22f, -0.04f), new Vector3(0.96f, 0.44f, 0.88f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "RobeHemTrim", root, matTrim,
                new Vector3(0f, -0.62f, -0.04f), new Vector3(1.02f, 0.06f, 0.94f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "RobeLapelL", root, matTrim,
                new Vector3(-0.26f, -0.14f, 0.39f), new Vector3(0.14f, 0.78f, 0.08f), Quaternion.Euler(0f, -16f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "RobeLapelR", root, matTrim,
                new Vector3(0.26f, -0.14f, 0.39f), new Vector3(0.14f, 0.78f, 0.08f), Quaternion.Euler(0f, 16f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "RobeSash", root, matGold,
                new Vector3(0f, -0.08f, 0.00f), new Vector3(0.98f, 0.065f, 0.90f), Quaternion.identity);

            // Enormous merchant pack with frame and top bundle
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "MerchantPack", root, matPack,
                new Vector3(0f, 0.26f, -0.66f), new Vector3(0.96f, 1.04f, 0.66f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "PackFrameL", root, matLeather,
                new Vector3(-0.44f, 0.22f, -0.54f), new Vector3(0.07f, 0.56f, 0.07f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "PackFrameR", root, matLeather,
                new Vector3(0.44f, 0.22f, -0.54f), new Vector3(0.07f, 0.56f, 0.07f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "PackTopRoll", root, matTrim,
                new Vector3(0f, 0.78f, -0.64f), new Vector3(0.30f, 0.48f, 0.30f), Quaternion.Euler(0f, 0f, 90f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "PackStrapL", root, matLeather,
                new Vector3(-0.28f, 0.20f, 0.28f), new Vector3(0.08f, 0.46f, 0.06f), Quaternion.Euler(14f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "PackStrapR", root, matLeather,
                new Vector3(0.28f, 0.20f, 0.28f), new Vector3(0.08f, 0.46f, 0.06f), Quaternion.Euler(14f, 0f, 0f));

            // Hanging metal kettle on pack left
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "KettleBody", root, matMetal,
                new Vector3(-0.54f, 0.04f, -0.66f), new Vector3(0.28f, 0.24f, 0.28f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "KettleLid", root, matGold,
                new Vector3(-0.54f, 0.16f, -0.66f), new Vector3(0.16f, 0.03f, 0.16f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "KettleSpout", root, matMetal,
                new Vector3(-0.66f, 0.09f, -0.62f), new Vector3(0.06f, 0.11f, 0.06f), Quaternion.Euler(0f, 0f, 52f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "KettleHandle", root, matLeather,
                new Vector3(-0.54f, 0.20f, -0.66f), new Vector3(0.22f, 0.035f, 0.035f), Quaternion.identity);

            // Coiled rope strapped to the back of the pack
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "RopeCoilOuter", root, matRope,
                new Vector3(0.14f, 0.28f, -0.98f), new Vector3(0.36f, 0.07f, 0.36f), Quaternion.Euler(90f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "RopeCoilHole", root, matLeather,
                new Vector3(0.14f, 0.28f, -0.985f), new Vector3(0.18f, 0.078f, 0.18f), Quaternion.Euler(90f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "RopeTie", root, matLeather,
                new Vector3(0.14f, 0.40f, -0.97f), new Vector3(0.07f, 0.16f, 0.10f), Quaternion.identity);

            // Small glowing amber lantern dangling from the right side of the pack
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "LanternPole", root, matLeather,
                new Vector3(0.48f, 0.72f, -0.66f), new Vector3(0.045f, 0.22f, 0.045f), Quaternion.Euler(0f, 0f, -56f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "LanternCap", root, matMetal,
                new Vector3(0.62f, 0.69f, -0.66f), new Vector3(0.16f, 0.035f, 0.16f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "LanternGlow", root, matLantern,
                new Vector3(0.62f, 0.57f, -0.66f), new Vector3(0.14f, 0.10f, 0.14f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "LanternBase", root, matMetal,
                new Vector3(0.62f, 0.46f, -0.66f), new Vector3(0.16f, 0.03f, 0.16f), Quaternion.identity);
        }

        public static GameObject BuildGasMask(Transform head)
        {
            var mask = new GameObject("GasMask");
            if (head != null) mask.transform.SetParent(head, false);
            Transform t = mask.transform;

            Material matRubber = Palette.MakeToyMaterial(Palette.BossBlack, 0.36f, 0.12f);
            Material matLens   = Palette.MakeToyMaterial(Palette.ArmorBlue, 0.75f, 0.12f, Palette.ArmorBlue * 0.9f);
            Material matFilter = Palette.MakeToyMaterial(Palette.GearOlive, 0.28f, 0.16f);
            Material matMetal  = Palette.MakeToyMaterial(Palette.PropMetalDark, 0.48f, 0.56f);

            // Rubber facepiece and front respirator snout
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "MaskFace", t, matRubber,
                new Vector3(0f, 0.02f, 0.36f), new Vector3(0.76f, 0.70f, 0.46f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cube, "MaskBrow", t, matRubber,
                new Vector3(0f, 0.15f, 0.51f), new Vector3(0.48f, 0.10f, 0.14f), Quaternion.identity);
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "MaskSnout", t, matRubber,
                new Vector3(0f, -0.12f, 0.56f), new Vector3(0.34f, 0.14f, 0.32f), Quaternion.Euler(96f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "MaskValve", t, matMetal,
                new Vector3(0f, -0.14f, 0.71f), new Vector3(0.18f, 0.03f, 0.18f), Quaternion.Euler(96f, 0f, 0f));

            // Round glowing blue lenses and twin side olive filter canisters
            for (int side = -1; side <= 1; side += 2)
            {
                string tag = side < 0 ? "L" : "R";
                Quaternion eyeRot = Quaternion.Euler(86f, side * 18f, 0f);
                CatModelBuilder.MakePart(PrimitiveType.Cylinder, "EyeBezel" + tag, t, matMetal,
                    new Vector3(side * 0.21f, 0.09f, 0.51f), new Vector3(0.27f, 0.055f, 0.27f), eyeRot);
                CatModelBuilder.MakePart(PrimitiveType.Cylinder, "EyeLens" + tag, t, matLens,
                    new Vector3(side * 0.21f, 0.09f, 0.53f), new Vector3(0.21f, 0.055f, 0.21f), eyeRot);

                Quaternion filterRot = Quaternion.Euler(12f, 0f, side * 64f);
                CatModelBuilder.MakePart(PrimitiveType.Cylinder, "FilterNeck" + tag, t, matRubber,
                    new Vector3(side * 0.24f, -0.14f, 0.54f), new Vector3(0.14f, 0.12f, 0.14f), filterRot);
                CatModelBuilder.MakePart(PrimitiveType.Cylinder, "FilterCan" + tag, t, matFilter,
                    new Vector3(side * 0.38f, -0.18f, 0.54f), new Vector3(0.24f, 0.13f, 0.24f), filterRot);
                CatModelBuilder.MakePart(PrimitiveType.Cylinder, "FilterCap" + tag, t, matMetal,
                    new Vector3(side * 0.49f, -0.21f, 0.54f), new Vector3(0.20f, 0.03f, 0.20f), filterRot);

                CatModelBuilder.MakePart(PrimitiveType.Cube, "SideStrap" + tag, t, matRubber,
                    new Vector3(side * 0.46f, 0.02f, 0.04f), new Vector3(0.06f, 0.09f, 0.86f), Quaternion.Euler(0f, -side * 8f, 0f));
            }

            // Head harness straps wrapping around back and crown
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BackStrapTop", t, matRubber,
                new Vector3(0f, 0.12f, -0.02f), new Vector3(1.02f, 0.045f, 1.02f), Quaternion.Euler(-12f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cylinder, "BackStrapBot", t, matRubber,
                new Vector3(0f, -0.10f, -0.04f), new Vector3(0.98f, 0.045f, 0.98f), Quaternion.Euler(10f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Cube, "CrownStrap", t, matRubber,
                new Vector3(0f, 0.44f, 0.02f), new Vector3(0.10f, 0.06f, 0.88f), Quaternion.Euler(8f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Sphere, "BackPad", t, matRubber,
                new Vector3(0f, 0.02f, -0.49f), new Vector3(0.24f, 0.24f, 0.09f), Quaternion.identity);

            return mask;
        }
    }
}
