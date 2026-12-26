#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // Inside the supermarket, and the delivery yard west of it.
    public static partial class BenSatBuilder
    {
        private const float MartHigh = 3.4f, MartBack = 34.5f, MartCold = -12f;

        private static void GroundMart()
        {
            Raise(BenSatLayout.Mart.xMin, BenSatLayout.Mart.xMax, BenSatLayout.Mart.yMin, BenSatLayout.Mart.yMax);
            Yard(-53f, -37.6f, 9f, 42f);
        }

        private static void LootMart(Transform root)
        {
            Chest(root, "Tủ Đông Siêu Thị", -14f, 40.2f, "food", 3, Palette.HeroCream);
            Chest(root, "Kệ Hàng Kho Sau", 33.3f, 40.3f, "general", 3, Palette.PropCrateWood);
            Chest(root, "Tủ Đồ Điện Máy Trong Kho", 7.6f, 40.2f, "tech", 2, Palette.ArmorBlue);
            Chest(root, "Kiện Hàng Chưa Kịp Dỡ", -39.8f, 22.6f, "general", 2, Palette.PropCrateWood);
            Find(root, "fish_can", -9f, 20.8f, "food");
            Find(root, "energy_drink", -17.2f, 11f, "food");
            Find(root, "warm_milk", -22f, 38.4f, "food");
            Find(root, "mre_pack", 14.4f, 28f, "food");
            Find(root, "tape", -46f, 28.6f, "garage");
        }

        private static void BuildMartHall()
        {
            BuildMartFront();
            Rect r = BenSatLayout.Mart;
            const float half = 0.25f;
            // Checker in the aisles, tiles in the cold, boards at home, bare concrete in the store
            const float top = PadTop + 0.022f, home = 24.2f, cold = 32.2f;
            Tiles(_checker, r.xMin + 0.2f, home, r.yMin + 0.1f, cold, top, 0.03f);
            Tiles(_checker, MartCold, home, cold, MartBack, top, 0.03f);
            Tiles(_checker, home, r.xMax - 0.2f, r.yMin + 0.1f, 14f, top, 0.03f);
            Tiles(_woodFloor, home, r.xMax - 0.2f, 14f, MartBack, top, 0.03f);
            Tiles(_tile, r.xMin + 0.2f, MartCold, cold, r.yMax - 0.2f, top, 0.03f);
            Tiles(_yard, MartCold, r.xMax - 0.2f, MartBack, r.yMax - 0.2f, top, 0.03f);
            _piers = 7.5f;
            Run(true, r.yMax - half, r.xMin, r.xMax, _cream, (-24f, 2.6f), (20f, 3f));
            Run(false, r.xMin + half, r.yMin + half * 2f, r.yMax - half * 2f, _cream, (30f, 3.2f));
            Run(false, r.xMax - half, r.yMin + half * 2f, r.yMax - half * 2f, _cream, (20f, 3f));
            _piers = 20f;
            Run(true, MartBack, MartCold - half, r.xMax - half * 2f, _cream, (-6f, 2.6f), (22f, 3f));
            Run(false, MartCold, MartBack + half, r.yMax - half * 2f, _cream, (37.6f, 2.4f));
            _piers = 4.6f;

            // Tills, with a way through on both sides of each
            for (int i = 0; i < 8; i++)
            {
                float x = (i < 4 ? -19f : -2f) + i * 3.5f;
                Checkout(x, 13.6f, i == 2 ? 78f : 90f);
                PropKit k = Put(x, 15.5f, 0f, PadTop);
                k.Cyl(_dark, Vector3.zero, new Vector3(0f, 2.2f, 0f), 0.04f, -1f, 7);
                k.Box(_red, new Vector3(0f, 2.3f, 0f), new Vector3(0.5f, 0.4f, 0.2f), 0.04f);
                k.Box(i % 3 == 1 ? _bulb : _dark, new Vector3(0f, 2.3f, -0.11f), new Vector3(0.34f, 0.24f, 0.02f), 0f);
            }

            // Aisles. The camera looks at the front of every shelf
            foreach (float z in new[] { 19f, 22.6f, 26.2f, 29.8f })
                foreach (float x in new[] { -16.6f, -9.4f, 9.4f, 16.6f })
                {
                    if (z == 26.2f && x == -9.4f) MartFallenShelf(x, z + 0.2f, 3f);
                    else if (z == 22.6f && x == 16.6f) MartFallenShelf(x + 0.2f, z, -4f);
                    else Shelf(x, z, 0f);
                }
            foreach (var (x, z, n) in new[] { (-9f, 24.3f, 16), (16.4f, 20.9f, 16), (-16f, 20.8f, 7), (9f, 28f, 7), (3f, 17.4f, 5), (-22f, 26f, 5) }) MartSpill(x, z, n);
            // End caps and what stands in the middle aisle
            foreach (var (x, z) in new[] { (-4.4f, 19f), (4.4f, 26.2f), (-4.4f, 29.8f) }) MartPile(x, z);
            CartOf(2.6f, 20.4f, 30f);
            CartOf(-21.8f, 21f, 75f);
            CartOf(22f, 29.6f, -20f);
            CartOf(6f, 11f, 104f);
            CartBay(-24.8f, 11.8f);
            CartBay(24.6f, 11.8f);

            BuildMartGreens();
            BuildMartCold();
            BuildMartHome();
            BuildMartStore();

            // Fresh counters along the partition
            Prop(p => Stall(p, 2), 3.4f, 32.9f, 0f, new Vector3(5.6f, 1.16f, 2.2f));
            Prop(p => Stall(p, 3), 13.2f, 32.9f, 0f, new Vector3(5.6f, 1.16f, 2.2f));
            float wall = MartBack - 0.27f;
            foreach (var (x, i) in new[] { (-9.6f, 0), (-2.6f, 1), (8.4f, 2), (18f, 0), (26.4f, 1) }) Put(x, wall).Picture(_posters[i], new Vector3(0f, 2f, -0.1f), 1f, 1.4f, Quaternion.Euler(0f, 0f, i * 3f - 3f));
            PropKit paw = Put(30.6f, wall);
            paw.Box(_red, new Vector3(0f, 2.2f, -0.04f), new Vector3(3.4f, 1.8f, 0.08f), 0.03f);
            paw.Picture(_stencilPaw, new Vector3(0f, 2.2f, -0.09f), 1.5f, 1.5f);

            // Paw prints lead from the door to the fish
            for (int i = 0; i < 14; i++) Mark(_stencilPaw, 3.6f - Mathf.Sin(i * 0.6f) * 0.5f + (i % 2) * 0.5f, 9.8f + i * 1.5f, 0.6f, 0.6f, Rand(-14f, 14f), 0.028f);
            for (int i = 0; i < 20; i++) Mark(i % 4 == 0 ? _leaves : i % 4 == 1 ? _wetPatch : _stain, Rand(-35f, 35f), Rand(10f, 33f), Rand(1.2f, 2.8f), Rand(1f, 2.2f), Rand(0f, 360f), 0.024f + i % 5 * 0.001f);
            for (int i = 0; i < 26; i++) Paper(Rand(-34f, 34f), Rand(10f, 40f), 0.03f);

            // Street lamps on cables from the front to the partition
            foreach (float x in new[] { -27f, -0.4f, 27f }) MartLamps(x, 8.3f, x < MartCold ? 41.7f : MartBack, 15.6f, 27.4f);
            foreach (float x in new[] { -2f, 14f, 30f }) CableLantern(new Vector3(x, MartHigh, MartBack), new Vector3(x, MartHigh, 41.7f), new Vector3(x, 3.6f, 38f));

            BuildMartYard();
        }

        // ------------------------------------------------------------------ front

        /// <summary>The front as the town knows it. Board and neon stand above the wall and turn thin before the cat.</summary>
        private static void BuildMartFront()
        {
            const int bays = 10;
            const float face = 8f, half = 37.4f, bay = half * 2f / bays;
            for (int i = 0; i < bays; i++)
            {
                float x = -half + (i + 0.5f) * bay;
                bool entrance = i == 4 || i == 5;
                PropKit k = Put(x, face);
                foreach (float s in new[] { -1f, 1f }) k.Box(_ochre, new Vector3(s * (bay * 0.5f - 0.14f), MartHigh * 0.5f, 0.1f), new Vector3(0.44f, MartHigh, 0.72f), 0.03f);
                float w = bay - 1.6f;
                if (entrance) // shutter rolled up under the lintel
                {
                    foreach (float s in new[] { -1f, 1f })
                    {
                        float side = (bay - w) * 0.5f, at = s * (bay - side) * 0.5f;
                        k.Box(_cream, new Vector3(at, MartHigh * 0.5f, 0.25f), new Vector3(side, MartHigh, 0.5f), 0.01f);
                        k.Box(_wall, new Vector3(at, 0.3f, 0.02f), new Vector3(side, 0.6f, 0.12f), 0.02f);
                        k.Box(_dark, new Vector3(s * (w * 0.5f + 0.02f), 1.6f, -0.02f), new Vector3(0.16f, 3.2f, 0.2f), 0.02f);
                        Solid(new Vector3(x + at, MartHigh * 0.5f, face + 0.25f), new Vector3(side, MartHigh, 0.5f), "Street_Solid");
                    }
                    k.Box(_dark, new Vector3(0f, 3.12f, -0.1f), new Vector3(w + 0.4f, 0.5f, 0.44f), 0.06f);
                    for (int l = 0; l < 2; l++) k.Box(_steel, new Vector3(0f, 2.84f - l * 0.2f, -0.04f), new Vector3(w, 0.18f, 0.07f), 0.03f, Quaternion.Euler(0f, 0f, i == 4 ? -1.2f : 0f));
                    k.Box(_cream, new Vector3(0f, 3.25f, 0.25f), new Vector3(w, 0.3f, 0.5f), 0.01f);
                    k.Box(_tread, new Vector3(0f, 0.05f, 0.24f), new Vector3(w, 0.03f, 0.6f), 0.01f);
                }
                else
                {
                    k.Box(_cream, new Vector3(0f, MartHigh * 0.5f, 0.25f), new Vector3(bay, MartHigh, 0.5f), 0.01f);
                    k.Box(_wall, new Vector3(0f, 0.3f, 0.02f), new Vector3(bay, 0.6f, 0.12f), 0.02f);
                    Solid(new Vector3(x, MartHigh * 0.5f, face + 0.25f), new Vector3(bay, MartHigh, 0.5f), "Street_Solid");
                    if (i % 3 == 1) // roller shutter, down and chained
                    {
                        for (int l = 0; l < 12; l++) k.Box(l % 6 == 4 ? _rustPaint : _steel, new Vector3(0f, 0.16f + l * 0.24f, -0.04f), new Vector3(w, 0.22f, 0.07f), 0.03f);
                        k.Box(_dark, new Vector3(0f, 3.12f, -0.12f), new Vector3(w + 0.4f, 0.36f, 0.3f), 0.05f);
                        foreach (float s in new[] { -1f, 1f }) k.Box(_dark, new Vector3(s * (w * 0.5f + 0.08f), 1.55f, -0.06f), new Vector3(0.16f, 3f, 0.16f), 0.02f);
                        k.Box(_hazard, new Vector3(0f, 1.3f, -0.1f), new Vector3(w * 0.8f, 0.34f, 0.04f), 0f);
                        k.Box(_brass, new Vector3(0f, 0.36f, -0.14f), new Vector3(0.3f, 0.34f, 0.12f), 0.03f);
                        k.Picture(_stencilPaw, new Vector3(0f, 2.2f, -0.085f), 1.1f, 1.1f);
                    }
                    else // shop window, boarded up here and there
                    {
                        w = bay - 1.8f;
                        k.Box(_dark, new Vector3(0f, 1.85f, 0f), new Vector3(w + 0.2f, 2.5f, 0.12f), 0.03f);
                        k.Picture(i % 2 == 0 ? _winDark : _winCat, new Vector3(0f, 1.85f, -0.066f), w, 2.3f);
                        k.Box(_dark, new Vector3(0f, 1.85f, -0.08f), new Vector3(0.1f, 2.3f, 0.06f), 0.01f);
                        k.Picture(_posters[i % 3], new Vector3(-w * 0.27f, 1.95f, -0.09f), 1.1f, 1.54f, Quaternion.Euler(0f, 0f, i * 3f - 9f));
                        if (i % 4 == 2)
                            for (int b = 0; b < 3; b++) k.Box(_woodLight, new Vector3(w * 0.2f, 1.1f + b * 0.7f, -0.12f), new Vector3(w * 0.7f, 0.34f, 0.06f), 0.02f, Quaternion.Euler(0f, 0f, b * 7f - 8f));
                    }
                }
                k.Box(_wall, new Vector3(0f, MartHigh + 0.05f, 0.2f), new Vector3(bay + 0.04f, 0.14f, 0.8f), 0.03f);

                // Painted board over the whole front
                var top = new PropKit().At(x, 0f, face);
                top.Box(_red, new Vector3(0f, 4.06f, -0.06f), new Vector3(bay - 0.02f, 1.1f, 0.3f), 0.03f);
                top.Box(_amber, new Vector3(0f, 3.6f, -0.22f), new Vector3(bay - 0.02f, 0.12f, 0.04f), 0f);
                top.Box(_cream, new Vector3(0f, 4.5f, -0.22f), new Vector3(bay - 0.02f, 0.08f, 0.03f), 0f);
                top.Box(_wall, new Vector3(0f, 4.66f, -0.02f), new Vector3(bay + 0.02f, 0.12f, 0.5f), 0.03f);
                foreach (float s in new[] { -0.3f, 0.3f }) top.Box(_dark, new Vector3(s * bay, 4f, 0.34f), new Vector3(0.1f, 1.4f, 0.1f), 0.01f, Quaternion.Euler(-28f, 0f, 0f));
                if (!entrance) top.Picture(_stencilPaw, new Vector3(0f, 4.05f, -0.218f), 0.72f, 0.72f);
                Cover("Mart_Board_" + i, top, new Vector3(x, 4.1f, face), new Vector3(bay, 1.3f, 0.6f));
            }

            var at0 = new Vector3(0f, 5.5f, face - 0.4f);
            Quaternion tilt = Quaternion.Euler(32f, 0f, 0f);
            var neon = new PropKit().At(at0, tilt);
            neon.Box(_dark, new Vector3(0f, 0f, 0.07f), new Vector3(14.16f, 2.785f, 0.12f), 0.03f);
            neon.Picture(SignMaterial("MeoVang", 1.6f), new Vector3(0f, 0f, -0.001f), 14f, 2.625f);
            neon.At(0f, 0f, 0f);
            foreach (float s in new[] { -5f, -1.7f, 1.7f, 5f }) neon.Cyl(_dark, new Vector3(s, 4.6f, face + 0.02f), new Vector3(s, 5.6f, at0.z + 0.16f), 0.05f, -1f, 8);
            Cover("Mart_Neon", neon, at0, new Vector3(14f, 2.4f, 1.6f));
            PointLight("Neon_MeoVang", at0 + new Vector3(0f, -0.9f, -2.6f), Palette.LanternAmber, 14f, 18f);

            foreach (float x in new[] { -26f, 26f })
            {
                PropKit k = Put(x, face);
                foreach (float s in new[] { -2f, 0f, 2f }) PaperLantern(k, new Vector3(s, 2.75f, -0.9f), 0.32f);
                k.Cyl(_dark, new Vector3(-2.6f, 3.3f, -0.9f), new Vector3(2.6f, 3.3f, -0.9f), 0.03f, -1f, 6);
                foreach (float s in new[] { -2.4f, 2.4f }) k.Cyl(_dark, new Vector3(s, 3.3f, 0f), new Vector3(s, 3.3f, -0.9f), 0.03f, -1f, 6);
            }
        }

        // ------------------------------------------------------------------ departments

        /// <summary>Fruit and vegetables in the west, by the windows.</summary>
        private static void BuildMartGreens()
        {
            Prop(p => Stall(p, 1), -32.4f, 24.2f, 0f, new Vector3(5.6f, 1.16f, 2.2f));
            foreach (var (x, z, kind) in new[] { (-33.6f, 13.4f, 0), (-29.4f, 13.4f, 1), (-33.6f, 17f, 2), (-29.4f, 17f, 3), (-31.4f, 20.6f, 1) }) MartBins(x, z, kind);
            foreach (var (x, z) in new[] { (-26.4f, 20.6f), (-35.9f, 20.4f) })
            {
                CrateAt(Put(x, z, x * 30f, PadTop), Vector3.zero, 0.8f);
                Block(x, z, 0.8f, 0.8f, 0.8f, x * 30f);
            }
            for (int i = 0; i < 12; i++) // rolled away
            {
                float x = Rand(-35f, -25f), z = Rand(11f, 22.6f);
                Put(x, z, 0f, PadTop + 0.03f).Ball(i % 3 == 0 ? _red : i % 3 == 1 ? _amber : _leaf, new Vector3(0f, 0.1f, 0f), Vector3.one * 0.2f, 8);
            }
            Drinks(-36f, 11f, _sea);
        }

        /// <summary>Slanted wooden trays full of one sort each, 3 m wide.</summary>
        private static void MartBins(float x, float z, int kind)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            foreach (float s in new[] { -1.4f, 1.4f }) k.Box(_woodDark, new Vector3(s, 0.4f, 0f), new Vector3(0.1f, 0.8f, 1.4f), 0.02f);
            k.Box(_green, new Vector3(0f, 0.36f, -0.72f), new Vector3(3f, 0.6f, 0.06f), 0.02f);
            Quaternion lean = Quaternion.Euler(-14f, 0f, 0f);
            Material[] sorts = { _red, _amber, _leaf, _leafWarm };
            for (int t = 0; t < 3; t++)
            {
                float tx = -1f + t;
                k.Box(_woodLight, new Vector3(tx, 0.74f, 0f), new Vector3(0.98f, 0.06f, 1.5f), 0.01f, lean);
                foreach (float e in new[] { -0.72f, 0.72f }) k.Box(_woodLight, new Vector3(tx, 0.74f, 0f) + lean * new Vector3(0f, 0.1f, e), new Vector3(0.98f, 0.22f, 0.05f), 0.01f, lean);
                foreach (float e in new[] { -0.48f, 0.48f }) k.Box(_woodDark, new Vector3(tx, 0.74f, 0f) + lean * new Vector3(e, 0.1f, 0f), new Vector3(0.04f, 0.22f, 1.5f), 0.01f, lean);
                Material m = sorts[(kind + t) % sorts.Length];
                for (int i = 0; i < 20; i++)
                {
                    if (Rand(0f, 1f) < 0.22f) continue;
                    var p = new Vector3(-0.34f + i % 4 * 0.225f, 0.14f, -0.56f + i / 4 * 0.27f);
                    k.Ball(i % 7 == 3 ? _leafWarm : m, new Vector3(tx, 0.74f, 0f) + lean * p, new Vector3(0.23f, 0.21f, 0.23f), 8);
                }
                k.Box(_paper, new Vector3(tx, 0.98f, 0.76f), new Vector3(0.4f, 0.26f, 0.02f), 0f, Quaternion.Euler(20f, 0f, 0f));
            }
            Block(x, z, 3f, 1f, 1.5f);
        }

        /// <summary>Chest freezers in two rows and tall cabinets at the wall, still running.</summary>
        private static void BuildMartCold()
        {
            foreach (var (x, z) in new[] { (-33f, 34f), (-30.2f, 34f), (-19.4f, 34f), (-16.6f, 34f), (-31.6f, 37.4f), (-18f, 37.4f) }) MartFreezer(x, z);
            foreach (float x in new[] { -36f, -34.4f, -32.8f, -31.2f, -29.6f, -28f, -20f, -18.4f, -16.8f }) MartFridge(x, 41f);
            foreach (float x in new[] { -32f, -18f }) PointLight("Cold", new Vector3(x, 2.4f, 38.6f), Palette.ArmorBlue, 7f, 9f);
            Mark(_wetPatch, -26f, 36.6f, 4.2f, 3f, 20f, 0.028f);
            Mark(_wetPatch, -17.6f, 35.7f, 3f, 1.6f, 80f, 0.027f);
            CartOf(-25.6f, 32f, 50f);
            MartPile(-22.4f, 31f);
        }

        private static void MartFreezer(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(_dark, new Vector3(0f, 0.08f, 0f), new Vector3(2.5f, 0.16f, 1.1f), 0.02f);
            k.Box(_cream, new Vector3(0f, 0.5f, 0f), new Vector3(2.6f, 0.74f, 1.2f), 0.06f);
            k.Box(_sea, new Vector3(0f, 0.56f, -0.605f), new Vector3(2.4f, 0.22f, 0.02f), 0f);
            k.Box(_ice, new Vector3(0f, 0.86f, 0f), new Vector3(2.4f, 0.04f, 1f), 0f);
            for (int i = 0; i < 14; i++)
            {
                if (Rand(0f, 1f) < 0.3f) continue;
                k.Box(Pick(_red, _amber, _sea, _green, _cream), new Vector3(-1.05f + i % 7 * 0.35f, 0.9f, i / 7 * 0.44f - 0.22f), new Vector3(0.28f, 0.1f, 0.34f), 0.02f, Quaternion.Euler(0f, Rand(-14f, 14f), 0f));
            }
            foreach (float s in new[] { -1f, 1f }) k.Box(_steel, new Vector3(s * 1.27f, 0.94f, 0f), new Vector3(0.08f, 0.1f, 1.2f), 0.02f);
            foreach (float s in new[] { -1f, 1f }) k.Box(_steel, new Vector3(0f, 0.94f, s * 0.57f), new Vector3(2.6f, 0.1f, 0.08f), 0.02f);
            k.Box(_steel, new Vector3(0f, 0.96f, 0f), new Vector3(0.06f, 0.06f, 1.1f), 0.01f);
            k.Box(_bulbCool, new Vector3(0f, 0.9f, 0.51f), new Vector3(2.3f, 0.04f, 0.03f), 0f);
            Block(x, z, 2.6f, 1f, 1.2f);
        }

        private static void MartFridge(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(_cream, new Vector3(0f, 1.1f, 0.3f), new Vector3(1.56f, 2.2f, 0.1f), 0.02f);
            foreach (float s in new[] { -1f, 1f }) k.Box(_cream, new Vector3(s * 0.75f, 1.1f, 0f), new Vector3(0.07f, 2.2f, 0.66f), 0.02f);
            k.Box(_teal, new Vector3(0f, 2.12f, -0.06f), new Vector3(1.56f, 0.26f, 0.72f), 0.03f);
            k.Box(_dark, new Vector3(0f, 0.12f, 0f), new Vector3(1.5f, 0.24f, 0.64f), 0.02f);
            k.Box(_bulbCool, new Vector3(0f, 1.95f, -0.2f), new Vector3(1.3f, 0.05f, 0.06f), 0f);
            for (int l = 0; l < 4; l++)
            {
                float y = 0.28f + l * 0.42f;
                k.Box(_steel, new Vector3(0f, y, 0f), new Vector3(1.44f, 0.03f, 0.56f), 0f);
                for (int i = 0; i < 6; i++)
                {
                    if (Rand(0f, 1f) < 0.34f) continue;
                    var p = new Vector3(-0.58f + i * 0.23f, y + 0.02f, -0.1f);
                    Material m = Pick(_cream, _cream, _sea, _red, _amber, _green);
                    if (l % 2 == 0) k.Cyl(m, p, p + Vector3.up * 0.26f, 0.075f, 0.05f, 8);
                    else k.Box(m, p + Vector3.up * 0.12f, new Vector3(0.18f, 0.24f, 0.2f), 0.02f);
                }
            }
            k.Box(_dark, new Vector3(0f, 1.05f, -0.32f), new Vector3(0.05f, 1.7f, 0.04f), 0.01f);
            Block(x, z, 1.6f, 2.2f, 0.75f);
        }

        /// <summary>Home and toys in the east: where the clerks slept, and a mountain of wool.</summary>
        private static void BuildMartHome()
        {
            _base = 0.02f;
            Rug(31.4f, 27.4f, 5.4f, 4f, _fabricBlue);
            _base = 0f;
            Sofa(K(new Vector3(30f, 0f, 29.8f)), new Vector3(30f, PadTop, 30f), 180f, 2.6f, _fabricRust, _fabricCream);
            Block(30f, 30f, 2.6f, 0.9f, 1.2f);
            Sofa(K(new Vector3(34.6f, 0f, 27.4f)), new Vector3(34.8f, PadTop, 27.2f), -90f, 2.6f, _fabricSage, _fabricCream);
            Block(34.8f, 27.2f, 1.2f, 0.9f, 2.6f);
            Wardrobe(Put(34.6f, 33.5f, 0f, PadTop), 0);
            Block(34.6f, 33.5f, 1.7f, 2f, 0.8f);
            Shelf(29.6f, 16.2f, 0f);
            MartWool(25.4f, 22.6f);
            MartPile(26f, 27f);
            MartPile(35.4f, 23.8f);
            Cardboard(K(new Vector3(32.6f, 0f, 24.8f)), new Vector3(32.6f, PadTop, 24.8f), 0.8f, 24f);
            Block(32.6f, 24.8f, 0.8f, 0.7f, 0.8f, 24f);

            // Help desk by the front
            Prop(CashCounter, 32f, 11.8f, 90f, new Vector3(1.9f, 1.2f, 2.7f), 0.55f);
            Drinks(36f, 9.6f, _red);
            Luggage(28.4f, 10.4f, 40f);
        }

        /// <summary>Balls of wool in a wire basket, some have got out.</summary>
        private static void MartWool(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI / 6f;
                k.Cyl(_steel, new Vector3(Mathf.Cos(a) * 0.95f, 0f, Mathf.Sin(a) * 0.95f), new Vector3(Mathf.Cos(a) * 1.05f, 0.8f, Mathf.Sin(a) * 1.05f), 0.02f, -1f, 5);
            }
            foreach (float y in new[] { 0.06f, 0.42f, 0.8f }) k.Ring(_steel, new Vector3(0f, y, 0f), Vector3.up, 0.95f + y * 0.12f, 0.025f, 24);
            Material[] wool = { _fabricRust, _fabricBlue, _fabricSage, _fabricCream };
            for (int i = 0; i < 22; i++)
            {
                float a = i * 2.4f, r = i < 14 ? 0.2f * Mathf.Sqrt(i) : 0.16f * Mathf.Sqrt(i - 14);
                var p = new Vector3(Mathf.Cos(a) * r, i < 14 ? 0.7f : 0.98f, Mathf.Sin(a) * r);
                k.Ball(wool[i % 4], p, Vector3.one * 0.42f, 10);
                k.Ring(wool[i % 4], p, Quaternion.Euler(i * 40f, i * 70f, 0f) * Vector3.up, 0.205f, 0.018f, 14);
            }
            foreach (var (a, b, i) in new[] { (1.6f, -0.9f, 0), (-1.7f, 0.5f, 1), (1.3f, 1.4f, 3) }) k.Ball(wool[i], new Vector3(a, 0.24f, b), Vector3.one * 0.42f, 10);
            k.Tube(_fabricRust, 0.025f, new Vector3(1.6f, 0.06f, -0.9f), new Vector3(0.9f, 0.06f, -1.7f), new Vector3(-0.2f, 0.06f, -1.5f), new Vector3(-1f, 0.06f, -2.1f));
            Block(x, z, 1.9f, 1.1f, 1.9f);
        }

        /// <summary>Store room behind the counters.</summary>
        private static void BuildMartStore()
        {
            Rack(-0.4f, 40.6f, 0f);
            Rack(13.6f, 40.6f, 0f);
            Rack(28.2f, 40.6f, 0f);
            Rack(35.9f, 38.1f, 90f);
            Prop(Forklift, 27.6f, 37.2f, 70f, new Vector3(1.5f, 2f, 3.2f));
            Pallets(3.4f, 36.4f, 6f);
            Pallets(11.4f, 36.6f, -8f);
            Pallets(31.8f, 36.4f, 4f);
            Barrels(16.4f, 36.2f, false);
            Prop(Trolley, -8.8f, 39.8f, 86f, new Vector3(1.3f, 1f, 2.6f));
            foreach (var (x, z, s) in new[] { (-10.6f, 41f, 0.9f), (4.6f, 41f, 0.8f), (24f, 36f, 0.7f) }) Cardboard(K(new Vector3(x, 0f, z)), new Vector3(x, PadTop, z), s, x * 9f);
            for (int i = 0; i < 6; i++) Mark(_stain, Rand(-9f, 34f), Rand(36f, 40f), Rand(1.4f, 2.4f), Rand(1f, 1.8f), Rand(0f, 360f), 0.028f);
            Put(17.4f, 41.48f).Picture(_posters[2], new Vector3(0f, 2.1f, -0.1f), 1f, 1.4f, Quaternion.Euler(0f, 0f, 3f));
        }

        private static void BuildMartYard()
        {
            foreach (var (a, b) in new[] { (9.4f, 25f), (34f, 41.8f) }) TinFence(a, b, -52.8f, false);
            TinFence(-52.8f, -44.4f, 9.4f, true);
            TinFence(-52.8f, -43.6f, 41.8f, true);
            foreach (float z in new[] { 25.2f, 33.8f })
            {
                Put(-52.8f, z).Box(_rust, new Vector3(0f, 1.5f, 0f), new Vector3(0.3f, 3f, 0.3f), 0.03f);
                Block(-52.8f, z, 0.36f, 3f, 0.36f);
            }

            ParkedTruck(-44f, 36.4f, -90f);
            Box(-50.4f, 15f, 0f, _teal);
            Bin(-39.6f, 12.4f, 90f, _green);
            Bin(-39.6f, 15.4f, 88f, _olive);
            Pallets(-45.2f, 13.2f, 8f);
            Pallets(-42.4f, 19f, -6f);
            Pallets(-50.8f, 23f, 4f);
            Barrels(-50.6f, 39.6f);
            Barrier(-49.6f, 31.6f, 82f);
            CartBay(-46f, 20.6f);
            foreach (var (x, z, s) in new[] { (-43.6f, 11f, 0.8f), (-40.8f, 18f, 0.7f), (-39.2f, 26.6f, 0.9f), (-47.6f, 10.8f, 0.7f) }) Cardboard(K(new Vector3(x, 0f, z)), new Vector3(x, PadTop, z), s, x * 17f);
            // Bumpers and paint at the door
            foreach (float s in new[] { -2.3f, 2.3f }) Prop(p => p.Box(_hazard, new Vector3(0f, 0.5f, 0f), new Vector3(0.3f, 1f, 0.3f), 0.04f), -38.3f, 30f + s, 0f, new Vector3(0.3f, 1f, 0.3f));
            for (int i = 0; i < 4; i++) Mark(_lane, -41f - i * 3.2f, 30f, 2.6f, 0.18f, 0f);
            Mark(_stencilCargo, -46.6f, 28f, 4.6f, 1.44f, 0f);
            for (int i = 0; i < 9; i++) Mark(i % 3 == 0 ? _wetPatch : i % 3 == 1 ? _stain : _leaves, Rand(-51f, -40f), Rand(11f, 40f), Rand(1.4f, 3f), Rand(1.2f, 2.2f), Rand(0f, 360f), 0.004f + i % 3 * 0.001f);
            for (int i = 0; i < 6; i++) Paper(Rand(-50f, -40f), Rand(11f, 32f));
            Lamp(-41f, 32.6f, -42.4f, 31.4f);
            Lamp(-47.8f, 17.6f, -46.6f, 16.6f);
        }

        // ------------------------------------------------------------------ small things

        /// <summary>A shelf that lies on its back.</summary>
        private static void MartFallenShelf(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, PadTop + 0.55f);
            StoreShelf(k.Shift(Vector3.zero, Quaternion.Euler(86f, 0f, 0f)));
            Block(x, z, 7f, 1f, 2f, yaw);
        }

        /// <summary>Tins and boxes on the floor, low enough to walk over.</summary>
        private static void MartSpill(float x, float z, int pieces)
        {
            for (int i = 0; i < pieces; i++)
            {
                PropKit k = Put(x + Rand(-2.6f, 2.6f), z + Rand(-0.7f, 0.7f), Rand(0f, 360f), PadTop + 0.024f);
                Material m = Pick(_red, _amber, _green, _sea, _cream, _card);
                if (i % 3 == 0) k.Box(m, new Vector3(0f, 0.09f, 0f), new Vector3(0.32f, 0.18f, 0.28f), 0.02f);
                else k.Cyl(m, new Vector3(-0.14f, 0.11f, 0f), new Vector3(0.14f, 0.11f, 0f), 0.11f, -1f, 9);
            }
        }

        /// <summary>Pyramid of goods on a pallet, with a price on a stick.</summary>
        private static void MartPile(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            Pallet(k, 0f, 1.4f, 1);
            Material a = Pick(_red, _amber, _sea), b = Pick(_cream, _green, _card);
            for (int l = 0; l < 3; l++)
                for (int i = 0; i < 4 - l; i++)
                    for (int j = 0; j < 4 - l; j++)
                        if (l < 2 || (i + j) % 2 == 0) k.Box((i + j + l) % 2 == 0 ? a : b, new Vector3((i - (3 - l) * 0.5f) * 0.34f, 0.38f + l * 0.3f, (j - (3 - l) * 0.5f) * 0.34f), new Vector3(0.32f, 0.29f, 0.32f), 0.02f);
            k.Cyl(_dark, new Vector3(0.6f, 0.2f, -0.6f), new Vector3(0.6f, 1.5f, -0.6f), 0.02f, -1f, 6);
            k.Box(_amber, new Vector3(0.6f, 1.6f, -0.62f), new Vector3(0.56f, 0.4f, 0.03f), 0.01f, Quaternion.Euler(20f, 0f, 0f));
            k.Picture(_stencilPaw, new Vector3(0.6f, 1.607f, -0.64f), 0.3f, 0.3f, Quaternion.Euler(20f, 0f, 0f));
            Block(x, z, 1.5f, 1.1f, 1.5f);
        }

        /// <summary>Several street lamps on one cable along Z.</summary>
        private static void MartLamps(float x, float from, float to, params float[] at)
        {
            const float hook = 4.15f;
            var last = new Vector3(x, hook + 0.15f, from);
            K(last).Cyl(_dark, new Vector3(x, MartHigh, from), last, 0.045f, -1f, 7);
            foreach (float z in at)
            {
                var p = new Vector3(x, hook, z);
                Wire(last, p, 0.12f);
                HangingLantern(p + Vector3.down * 0.55f);
                last = p;
            }
            var end = new Vector3(x, hook + 0.15f, to);
            Wire(last, end, 0.12f);
            K(end).Cyl(_dark, new Vector3(x, MartHigh, to), end, 0.045f, -1f, 7);
        }
    }
}
#endif
