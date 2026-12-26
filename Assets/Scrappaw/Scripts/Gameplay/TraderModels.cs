using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>Looks of those who trade in the town.</summary>
    public static class TraderModels
    {
        /// <summary>Cò Mũ Phớt, the broker under the black market: felt hat, dark glasses, trench coat, a coin in one paw and the briefcase in the other.</summary>
        public static void DressBroker(CatRigRefs rig)
        {
            if (rig == null || rig.bodyRoot == null || rig.head == null) return;
            if (rig.gunVisual != null) Object.Destroy(rig.gunVisual); // he has others for that

            Material Toy(Color c, float smooth = 0.24f, float metal = 0.03f) => Palette.MakeToyMaterial(c, smooth, metal);
            Color sand = Color.Lerp(Palette.PropCrateWood, Palette.HouseOchre, 0.55f), grey = Color.Lerp(Palette.WallTrim, Palette.SmokeGray, 0.22f);
            Material coat = Toy(sand), seam = Toy(Color.Lerp(sand, Palette.WallTrim, 0.55f)), felt = Toy(grey, 0.16f), band = Toy(Palette.BossBlack, 0.35f), fur = Toy(Palette.EnemyTabby),
                shirt = Toy(Palette.HeroCream), tie = Toy(Palette.EnemyRusher, 0.3f), gold = Toy(Palette.BossGold, 0.62f, 0.68f), glass = Toy(Palette.BossBlack, 0.85f, 0.2f),
                leather = Toy(Color.Lerp(Palette.PropContainer2, Palette.WallTrim, 0.5f), 0.4f, 0.05f), feather = Toy(Palette.PropContainer, 0.3f);

            Transform on = rig.head;
            void Box(Material m, string name, float x, float y, float z, float w, float h, float d, Vector3 turn = default) => CatModelBuilder.MakePart(PrimitiveType.Cube, name, on, m, new Vector3(x, y, z), new Vector3(w, h, d), Quaternion.Euler(turn));
            void Ball(Material m, string name, float x, float y, float z, float w, float h, float d, Vector3 turn = default) => CatModelBuilder.MakePart(PrimitiveType.Sphere, name, on, m, new Vector3(x, y, z), new Vector3(w, h, d), Quaternion.Euler(turn));
            void Drum(Material m, string name, float x, float y, float z, float w, float h, float d, Vector3 turn = default) => CatModelBuilder.MakePart(PrimitiveType.Cylinder, name, on, m, new Vector3(x, y, z), new Vector3(w, h, d), Quaternion.Euler(turn));

            // Hat, pushed back a little so that one sees whom one deals with; the ears go through its brim
            var back = new Vector3(-9f, 0f, 0f);
            Drum(seam, "HatBrimEdge", 0f, 0.335f, -0.07f, 1.5f, 0.014f, 1.42f, back);
            Drum(felt, "HatBrim", 0f, 0.35f, -0.07f, 1.46f, 0.026f, 1.38f, back);
            Drum(felt, "HatCrown", 0f, 0.5f, -0.1f, 0.92f, 0.15f, 0.92f, back);
            Drum(band, "HatBand", 0f, 0.42f, -0.085f, 0.95f, 0.06f, 0.95f, back);
            Ball(felt, "HatTop", 0f, 0.65f, -0.13f, 0.93f, 0.32f, 0.93f, back);
            Ball(seam, "HatCrease", 0f, 0.775f, -0.16f, 0.16f, 0.07f, 0.66f, back);
            for (int s = -1; s <= 1; s += 2)
            {
                Ball(seam, "HatPinch", s * 0.25f, 0.69f, 0.13f, 0.12f, 0.15f, 0.2f, new Vector3(-20f, s * 40f, 0f));
                Box(fur, "EarTip", s * 0.55f, 0.47f, -0.04f, 0.22f, 0.36f, 0.12f, new Vector3(0f, s * 10f, s * -20f));
                Drum(gold, "GlassesRim", s * 0.21f, 0.08f, 0.475f, 0.32f, 0.02f, 0.27f, new Vector3(90f, 0f, 0f));
                Drum(glass, "GlassesLens", s * 0.21f, 0.08f, 0.49f, 0.27f, 0.025f, 0.22f, new Vector3(90f, 0f, 0f));
                Box(gold, "GlassesArm", s * 0.44f, 0.11f, 0.26f, 0.03f, 0.04f, 0.42f, new Vector3(0f, s * -16f, 0f));
                Box(band, "Moustache", s * 0.13f, -0.09f, 0.575f, 0.24f, 0.05f, 0.05f, new Vector3(0f, s * 14f, s * -16f));
            }
            Box(gold, "GlassesBridge", 0f, 0.11f, 0.5f, 0.14f, 0.035f, 0.035f);
            Box(gold, "HatPin", 0.3f, 0.44f, 0.37f, 0.12f, 0.1f, 0.05f, new Vector3(-9f, 38f, 0f));
            Box(feather, "HatFeather", 0.42f, 0.6f, 0.24f, 0.05f, 0.4f, 0.13f, new Vector3(24f, 38f, -14f));
            Drum(shirt, "Toothpick", 0.2f, -0.21f, 0.6f, 0.03f, 0.11f, 0.03f, new Vector3(72f, 30f, 0f));

            on = rig.bodyRoot;
            // Trench coat down to the shoes
            Drum(coat, "CoatChest", 0f, 0.02f, -0.01f, 0.9f, 0.27f, 0.82f);
            Ball(coat, "CoatShoulders", 0f, 0.25f, -0.04f, 1.02f, 0.34f, 0.88f);
            Drum(seam, "CoatCape", 0f, 0.13f, -0.05f, 0.95f, 0.02f, 0.86f);
            Drum(leather, "CoatBelt", 0f, -0.2f, 0f, 0.95f, 0.045f, 0.87f);
            Drum(coat, "CoatSkirt", 0f, -0.35f, -0.02f, 0.97f, 0.11f, 0.9f);
            Drum(coat, "CoatHem", 0f, -0.51f, -0.03f, 1.06f, 0.07f, 0.98f);
            Drum(seam, "CoatHemSeam", 0f, -0.585f, -0.03f, 1.08f, 0.016f, 1f);
            Box(seam, "CoatFlap", 0.05f, -0.4f, 0.445f, 0.04f, 0.36f, 0.05f, new Vector3(-6f, 0f, 0f));
            Box(gold, "BeltBuckle", 0f, -0.2f, 0.44f, 0.2f, 0.14f, 0.05f);
            Box(leather, "BeltBuckleHole", 0f, -0.2f, 0.455f, 0.11f, 0.07f, 0.05f);
            Box(shirt, "Shirt", 0f, 0.16f, 0.37f, 0.3f, 0.34f, 0.1f, new Vector3(-8f, 0f, 0f));
            Box(tie, "TieKnot", 0f, 0.27f, 0.43f, 0.13f, 0.09f, 0.07f);
            Box(tie, "Tie", 0f, 0.08f, 0.44f, 0.12f, 0.3f, 0.05f, new Vector3(-6f, 0f, 0f));
            Box(coat, "CollarBack", 0f, 0.36f, -0.36f, 0.66f, 0.3f, 0.1f, new Vector3(-16f, 0f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                Box(coat, "CollarSide", s * 0.38f, 0.35f, -0.08f, 0.1f, 0.28f, 0.52f, new Vector3(0f, s * 16f, s * -20f)); // turned up
                Box(seam, "Lapel", s * 0.21f, 0.14f, 0.4f, 0.17f, 0.44f, 0.07f, new Vector3(-8f, s * 22f, s * 14f));
                Box(seam, "Epaulette", s * 0.4f, 0.4f, -0.04f, 0.24f, 0.05f, 0.18f, new Vector3(0f, 0f, s * -26f));
                Ball(gold, "EpauletteButton", s * 0.34f, 0.45f, -0.04f, 0.06f, 0.05f, 0.06f);
                for (int i = 0; i < 3; i++) Ball(gold, "CoatButton", s * 0.17f, -0.06f - i * 0.17f - (i > 0 ? 0.08f : 0f), 0.43f + i * 0.015f, 0.065f, 0.065f, 0.04f);
                Box(seam, "PocketFlap", s * 0.36f, -0.36f, 0.32f, 0.2f, 0.06f, 0.05f, new Vector3(0f, s * 44f, s * -8f));
                Box(band, "Shoe", s * 0.2f, -0.65f, 0.12f, 0.25f, 0.12f, 0.4f);
            }
            // The watch on its chain
            for (int i = 0; i < 7; i++)
            {
                float t = i / 6f;
                Ball(gold, "WatchChain", Mathf.Lerp(-0.16f, 0.27f, t), -0.05f - Mathf.Sin(t * Mathf.PI) * 0.07f, 0.45f - t * t * 0.07f, 0.045f, 0.045f, 0.045f);
            }
            Drum(gold, "Watch", 0.3f, -0.08f, 0.39f, 0.13f, 0.02f, 0.13f, new Vector3(80f, 34f, 0f));

            // One paw holds out a coin, the other one the briefcase
            CatModelBuilder.MakePart(PrimitiveType.Capsule, "SleeveCoin", on, coat, new Vector3(0.47f, 0.09f, 0.2f), new Vector3(0.25f, 0.24f, 0.25f), Quaternion.Euler(64f, 6f, 0f));
            Drum(seam, "CuffCoin", 0.49f, 0f, 0.38f, 0.27f, 0.035f, 0.27f, new Vector3(64f, 6f, 0f));
            Ball(fur, "PawCoin", 0.5f, -0.02f, 0.47f, 0.22f, 0.2f, 0.22f);
            Drum(gold, "Coin", 0.5f, 0.13f, 0.5f, 0.17f, 0.014f, 0.17f, new Vector3(58f, 0f, 0f));
            CatModelBuilder.MakePart(PrimitiveType.Capsule, "SleeveCase", on, coat, new Vector3(-0.52f, 0.04f, 0.06f), new Vector3(0.25f, 0.27f, 0.25f), Quaternion.Euler(-8f, 0f, -16f));
            Drum(seam, "CuffCase", -0.58f, -0.13f, 0.09f, 0.27f, 0.035f, 0.27f, new Vector3(-8f, 0f, -16f));
            Ball(fur, "PawCase", -0.6f, -0.2f, 0.1f, 0.2f, 0.18f, 0.2f);
            Box(leather, "Briefcase", -0.62f, -0.47f, 0.12f, 0.18f, 0.36f, 0.56f, new Vector3(0f, -8f, 0f));
            Box(band, "BriefcaseSeam", -0.62f, -0.4f, 0.12f, 0.195f, 0.03f, 0.575f, new Vector3(0f, -8f, 0f));
            Box(band, "BriefcaseHandle", -0.61f, -0.26f, 0.12f, 0.05f, 0.06f, 0.2f, new Vector3(0f, -8f, 0f));
            foreach (float z in new[] { -0.04f, 0.28f }) Box(gold, "BriefcaseLock", -0.72f, -0.38f, z, 0.03f, 0.09f, 0.07f, new Vector3(0f, -8f, 0f));
            foreach (float y in new[] { -0.32f, -0.62f }) Box(gold, "BriefcaseCorner", -0.66f, y, 0.4f, 0.2f, 0.07f, 0.03f, new Vector3(0f, -8f, 0f));
        }
    }
}
