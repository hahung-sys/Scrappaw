#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The building site east of the supermarket: a concrete floor, a scaffold on it, a tower crane.
    public static partial class BenSatBuilder
    {
        private const float SiteWest = 49.1f, SiteEast = 104.7f, SiteSouth = 9.2f, SiteNorth = 42.6f;

        private static void GroundSite()
        {
            // Around the slab only: under it nothing shows
            Rect r = BenSatLayout.SiteSlab;
            Yard(49.3f, 104.6f, SiteSouth, r.yMin);
            Yard(49.3f, 104.6f, r.yMax, 42.4f);
            Yard(49.3f, r.xMin, r.yMin, r.yMax);
            Yard(r.xMax, 104.6f, r.yMin, r.yMax);
        }

        private static void LootSite(Transform root)
        {
            Chest(root, "Tủ Đồ Nghề Công Trường", 60f, 36.4f, "garage", 3, Palette.PropGasRed);
            Chest(root, "Hòm Súng Trên Giàn Giáo", 91.6f, 35.9f, "weapon", 2, Palette.GearOlive, true);
            Chest(root, "Thùng Sắt Vụn Công Trình", 102.6f, 11.6f, "scrap", 3, Palette.PropCrateWood);
            Chest(root, "Ba Lô Thợ Xây", 51f, 24.4f, "food", 2, Palette.PropAwningWarm);
            Find(root, "wood", 74f, 28.4f, "general");
            Find(root, "metal_pipe", 93.6f, 20f, "garage");
            Find(root, "screw", 76.4f, 35.6f, "general");
            Find(root, "epoxy", 69f, 39.1f, "garage");
            Find(root, "tape", 79f, 13.6f, "general");
        }

        private static void BuildSite()
        {
            BuildSiteSlab();
            BuildSiteDeck();
            foreach (string ramp in new[] { "SiteRampSouth", "SiteRampWest", "SiteDeckRamp" }) DistrictBuilder.BuildRamp(Terrain(ramp), 0.3f);
            BuildSiteFloor();
            BuildSiteGround();
            SiteCrane(101.6f, 26f);
            _base = 0f;
        }

        private static void BuildSiteSlab()
        {
            Rect r = BenSatLayout.SiteSlab;
            const float h = BenSatLayout.Slab;
            Solid(new Vector3(r.center.x, h * 0.5f, r.center.y), new Vector3(r.width, h, r.height), "SiteSlab");
            for (int i = 0; i < 2; i++) Pavement(Put(r.xMin + (i + 0.5f) * 20f, r.center.y, 0f, h * 0.5f), new Vector3(20f, h, r.height), _yard, false);

            // Faces: concrete with the boards of the formwork still on, a steel edge above
            Rect south = Outline("SiteRampSouth"), west = Outline("SiteRampWest");
            SiteFace(r.xMin, south.xMin - 0.3f, r.yMin, true, -1f);
            SiteFace(south.xMax + 0.3f, r.xMax, r.yMin, true, -1f);
            SiteFace(r.yMin, west.yMin - 0.3f, r.xMin, false, -1f);
            SiteFace(west.yMax + 0.3f, r.yMax, r.xMin, false, -1f);
            SiteFace(r.yMin, r.yMax, r.xMax, false, 1f);

            // Rails, with gaps where one can hop down
            const float o = 0.12f;
            void Rail(float x0, float z0, float x1, float z1) => DistrictBuilder.Railing(new Vector3(x0, h, z0), new Vector3(x1, h, z1));
            Rail(r.xMin + o, r.yMin + o, south.xMin - 0.3f, r.yMin + o);
            Rail(south.xMax + 0.3f, r.yMin + o, 79f, r.yMin + o);
            Rail(82f, r.yMin + o, r.xMax - o, r.yMin + o);
            Rail(r.xMax - o, r.yMin + o, r.xMax - o, 24f);
            Rail(r.xMax - o, 27.6f, r.xMax - o, r.yMax - o);
            Rail(r.xMin + o, r.yMax - o, 63f, r.yMax - o);
            Rail(66f, r.yMax - o, r.xMax - o, r.yMax - o);
            Rail(r.xMin + o, r.yMin + o, r.xMin + o, west.yMin - 0.3f);
            Rail(r.xMin + o, west.yMax + 0.3f, r.xMin + o, r.yMax - o);
            foreach (var (x, z) in new[] { (80.5f, r.yMin - 0.9f), (64.5f, r.yMax + 0.9f) }) Mark(_leaves, x, z, 2f, 1.6f, x, 0.004f);
        }

        /// <summary>Side of the slab along X or Z, with formwork boards. <paramref name="side"/>: where the street lies.</summary>
        private static void SiteFace(float from, float to, float line, bool alongX, float side)
        {
            const float h = BenSatLayout.Slab;
            int n = Mathf.Max(1, Mathf.RoundToInt((to - from) / 2.5f));
            float w = (to - from) / n;
            for (int i = 0; i < n; i++)
            {
                float a = from + (i + 0.5f) * w;
                PropKit k = Put(alongX ? a : line, alongX ? line : a, alongX ? 0f : side < 0f ? 90f : -90f);
                k.Box(_wall, new Vector3(0f, h * 0.5f - 0.01f, -0.02f), new Vector3(w, h - 0.02f, 0.08f), 0.01f);
                k.Box(_wall, new Vector3(0f, h - 0.09f, -0.06f), new Vector3(w, 0.18f, 0.16f), 0.02f);
                if (i % 5 == 3) // brick where the boards are gone already
                {
                    k.Box(_brick, new Vector3(0f, 0.8f, -0.05f), new Vector3(w - 0.1f, 1.5f, 0.08f), 0.01f);
                    k.Picture(_rustStain, new Vector3(0.3f, 0.9f, -0.1f), 1f, 1.2f);
                    continue;
                }
                for (int b = 0; b < 4; b++) k.Box((i + b) % 3 == 0 ? _woodDark : _woodLight, new Vector3(Rand(-0.04f, 0.04f), 0.26f + b * 0.36f, -0.1f), new Vector3(w - 0.12f, 0.33f, 0.06f), 0.015f);
                foreach (float s in new[] { -0.3f, 0.3f }) k.Box(_woodDark, new Vector3(s * w, 0.82f, -0.17f), new Vector3(0.12f, 1.64f, 0.1f), 0.02f);
                if (i % 2 == 0) k.Box(_woodDark, new Vector3(0.3f * w, 0.55f, -0.42f), new Vector3(0.1f, 1.3f, 0.1f), 0.02f, Quaternion.Euler(28f, 0f, 0f));
            }
        }

        private static void BuildSiteDeck()
        {
            Rect d = BenSatLayout.SiteDeck;
            const float low = BenSatLayout.Slab, high = BenSatLayout.Deck, h = high - low;
            Solid(new Vector3(d.center.x, high * 0.5f, d.center.y), new Vector3(d.width, high, d.height), "SiteDeck");
            for (int i = 0; i < 2; i++) // stores below the boards, dark behind the tubes
                Put(d.xMin + (i + 0.5f) * 10f, d.center.y, 0f, low).Box(_dark, new Vector3(0f, h * 0.5f - 0.1f, 0f), new Vector3(9.9f, h - 0.24f, d.height - 0.7f), 0.02f);
            int cols = Mathf.RoundToInt(d.width / 0.5f);
            for (int i = 0; i < cols; i++) // planks across
            {
                float x = d.xMin + (i + 0.5f) * 0.5f;
                Put(x, d.center.y, 0f, high).Box(i % 7 == 3 ? _woodDark : _woodLight, new Vector3(0f, -0.04f - i % 3 * 0.004f, 0f), new Vector3(0.47f, 0.08f, d.height + Rand(-0.02f, 0.16f)), 0.015f);
            }
            foreach (float side in new[] { -1f, 1f })
            {
                float z = side < 0f ? d.yMin + 0.12f : d.yMax - 0.12f;
                for (int i = 0; i <= 10; i++)
                {
                    PropKit k = Put(d.xMin + 0.1f + i * (d.width - 0.2f) / 10f, z, 0f, low);
                    k.Cyl(_steel, Vector3.zero, new Vector3(0f, h - 0.08f, 0f), 0.045f, -1f, 8);
                    k.Cyl(_dark, Vector3.zero, new Vector3(0f, 0.05f, 0f), 0.13f, -1f, 10);
                    if (i == 10) continue;
                    foreach (float y in new[] { 0.35f, h - 0.2f }) k.Cyl(_steel, new Vector3(0f, y, 0f), new Vector3((d.width - 0.2f) / 10f, y, 0f), 0.035f, -1f, 7);
                    if (side > 0f) continue;
                    if (i % 3 == 0) k.Cyl(_steel, new Vector3(0f, 0.2f, 0f), new Vector3((d.width - 0.2f) / 10f, h - 0.2f, 0f), 0.03f, -1f, 6);
                    else if (i % 3 == 1) k.Box(_fabricSage, new Vector3(1f, h * 0.5f, 0.05f), new Vector3(1.8f, h - 0.3f, 0.02f), 0f); // safety net
                    else
                    {
                        k.Box(_sack, new Vector3(0.7f, 0.2f, 0.2f), new Vector3(0.9f, 0.34f, 0.4f), 0.12f);
                        k.Box(_card, new Vector3(1.5f, 0.3f, 0.2f), new Vector3(0.6f, 0.55f, 0.4f), 0.02f);
                    }
                }
            }
            foreach (float x in new[] { d.xMin + 0.1f, d.xMax - 0.1f })
                for (int i = 0; i < 3; i++)
                {
                    PropKit k = Put(x, d.yMin + 0.12f + i * 1.9f, 0f, low);
                    foreach (float y in new[] { 0.35f, h - 0.2f }) k.Cyl(_steel, new Vector3(0f, y, 0f), new Vector3(0f, y, 1.9f), 0.035f, -1f, 7);
                }
            Put(d.center.x, d.yMin, 0f, high).Box(_hazard, new Vector3(0f, -0.06f, -0.04f), new Vector3(d.width, 0.16f, 0.02f), 0f);

            void Rail(float x0, float z0, float x1, float z1) => DistrictBuilder.Railing(new Vector3(x0, high, z0), new Vector3(x1, high, z1));
            Rail(d.xMin + 0.1f, d.yMin + 0.12f, 87.6f, d.yMin + 0.12f);
            Rail(90f, d.yMin + 0.12f, d.xMax - 0.1f, d.yMin + 0.12f);
            Rail(d.xMin + 0.1f, d.yMax - 0.12f, d.xMax - 0.1f, d.yMax - 0.12f);
            Rail(d.xMax - 0.1f, d.yMin + 0.12f, d.xMax - 0.1f, d.yMax - 0.12f);
            Rail(d.xMin + 0.1f, d.yMin + 0.12f, d.xMin + 0.1f, 32.2f);
            Rail(d.xMin + 0.1f, 35.8f, d.xMin + 0.1f, d.yMax - 0.12f);

            _base = high;
            Sack(82f, 32.2f, 0f);
            Barrels(80.2f, 36f, false);
            SiteBricks(87.8f, 35.8f, 4f, 0.7f);
            QuarryLamp(92.9f, 32.3f, 91.2f, 32.8f);
            _base = 0f;
        }

        /// <summary>What stands on the concrete floor.</summary>
        private static void BuildSiteFloor()
        {
            _base = BenSatLayout.Slab;
            foreach (var (x, z, h) in new[] { (61f, 21f, 2.2f), (71f, 20.6f, 1.7f), (81f, 21f, 2.6f), (91f, 20.6f, 2f), (96f, 21f, 2.6f), (61f, 28f, 2.6f), (81f, 28.4f, 2.4f), (96f, 28.4f, 1.8f), (65f, 36.8f, 2.6f), (96.4f, 36.4f, 2.6f) }) SitePillar(x, z, h);
            SiteWall(75f, 20.4f, 4.6f, 1.3f, 0f);
            SiteWall(87f, 20.6f, 4.4f, 1.2f, 0f);
            SiteWall(71f, 27f, 4.4f, 1.4f, 90f);
            SiteWall(88.6f, 28.2f, 5f, 1.4f, 0f);
            SiteWall(64.6f, 28.6f, 3.6f, 1.3f, 0f);
            SiteBricks(84f, 23.6f, 8f, 1f);
            SiteBricks(72.8f, 23.4f, -6f, 1f);
            SiteBricks(94.4f, 25f, 90f, 1f);
            SiteCement(67.4f, 22f, 12f);
            SiteCement(78f, 29.2f, -4f);
            Prop(p => SortingBench(p, false), 87f, 25.4f, 6f, new Vector3(2.7f, 1.04f, 0.85f));
            SiteRebar(61f, 24.6f, 88f);
            SitePipes(94.8f, 33.6f, 90f);
            Barrels(60.4f, 32.6f, false);
            Barrels(72.4f, 36.8f, false);
            foreach (var (x, z, yaw) in new[] { (68.6f, 30.4f, 100f), (89.4f, 22.7f, 30f) }) Prop(QuarryBarrow, x, z, yaw, new Vector3(0.9f, 0.9f, 1.9f));
            QuarryLamp(69.6f, 37.2f, 69.6f, 35.6f);
            QuarryLamp(59f, 26.6f, 60.6f, 25.6f);
            QuarryLamp(83.4f, 19f, 83.4f, 20.8f);
            for (int i = 0; i < 14; i++) Mark(i % 3 == 0 ? _wetPatch : _stain, Rand(60f, 96f), Rand(20f, 30f), Rand(1.4f, 3f), Rand(1.2f, 2.4f), Rand(0f, 360f), 0.003f + i % 4 * 0.001f);
            for (int i = 0; i < 9; i++) Put(Rand(60f, 96f), Rand(19.6f, 30f), Rand(0f, 180f)).Box(_woodLight, new Vector3(0f, 0.03f, 0f), new Vector3(Rand(1f, 2.2f), 0.05f, 0.2f), 0.01f);
            Mark(_stencilSlow, 66f, 20.4f, 3f, 1.8f, 0f);
            _base = 0f;
        }

        private static void BuildSiteGround()
        {
            // Fence: gates to the south, to the lane in the west, to Phố Bắc and to the spur
            TinFence(SiteWest, 61.8f, SiteSouth, true);
            TinFence(70.2f, 93f, SiteSouth, true);
            TinFence(97.6f, SiteEast, SiteSouth, true);
            TinFence(SiteWest, 72f, SiteNorth, true);
            TinFence(80f, SiteEast, SiteNorth, true);
            TinFence(SiteSouth, 27f, SiteWest, false);
            TinFence(36.8f, SiteNorth, SiteWest, false);
            TinFence(SiteSouth, 14f, SiteEast, false);
            TinFence(19.4f, SiteNorth, SiteEast, false);
            foreach (float x in new[] { 62.2f, 69.8f })
            {
                PropKit p = Put(x, SiteSouth);
                p.Box(_amber, new Vector3(0f, 2f, 0f), new Vector3(0.4f, 4f, 0.4f), 0.04f);
                p.Box(_hazard, new Vector3(0f, 1.1f, 0f), new Vector3(0.43f, 1f, 0.43f), 0.02f);
                p.Box(_wall, new Vector3(0f, 0.2f, 0f), new Vector3(0.9f, 0.4f, 0.9f), 0.04f);
                Block(x, SiteSouth, 0.5f, 4f, 0.5f);
            }
            Put(66f, SiteSouth).Box(_amber, new Vector3(0f, 3.9f, 0f), new Vector3(8f, 0.26f, 0.3f), 0.04f);
            Neon("Site", new Vector3(66f, 4.75f, SiteSouth - 0.1f), 5.6f, 1.4f, 1.45f, 3.9f, Palette.LanternAmber, 7f, 12f);

            // South-west: mixer, sand, bags. South-east: lorry, steel, scrap
            SiteMixer(58.4f, 14f, 24f);
            QuarryHeap(54f, 13.4f, 1.8f);
            SiteCement(61f, 11.6f, 4f);
            SiteCement(56.4f, 16.6f, 92f);
            Pallets(51.4f, 18.4f, 5f);
            Barrels(55.4f, 21.6f);
            ParkedTruck(86f, 14f, 91f);
            SiteRebar(76f, 12f, 3f);
            SitePipes(74.6f, 15.6f, 0f);
            SiteBricks(94.6f, 15.8f, 0f, 1f);
            Bin(99.6f, 13f, 90f, _olive);
            Pallets(98f, 16.4f, -7f);

            // West and north: office, stores
            SiteOffice(54.2f, 39.4f);
            Barrier(52.6f, 26.6f, 6f);
            TyrePile(56.6f, 35.8f, 3);
            Barrels(60.6f, 40.6f);
            SitePipes(70f, 41.4f, 0f);
            SiteBricks(66.6f, 40.8f, 2f, 1f);
            SiteBricks(86.4f, 40.6f, -3f, 1f);
            SiteCement(89f, 40.8f, 6f);
            SiteRebar(95.6f, 40.6f, 1f);
            Prop(Forklift, 83.4f, 40.6f, 80f, new Vector3(1.5f, 2f, 3.2f));

            // East, around the foot of the crane
            SiteToilet(102.8f, 38.4f, _sea);
            SiteToilet(102.8f, 36.4f, _teal);
            Pallets(101.4f, 33.4f, 8f);
            Barrels(103f, 21.4f);
            Lamp(60.8f, 10.6f, 62.2f, 11.6f);
            Lamp(97.4f, 11f, 96f, 12f);
            Lamp(81f, 41.9f, 79.6f, 41f);
            Lamp(103.6f, 31f, 102f, 30f);
            Lamp(50.2f, 37f, 51.4f, 35.8f);
            for (int i = 0; i < 16; i++)
            {
                float x = i < 10 ? Rand(51f, 103f) : i % 2 == 0 ? Rand(50f, 57f) : Rand(99f, 104f), z = i < 6 ? Rand(10f, 17f) : i < 10 ? Rand(39f, 42f) : Rand(18f, 38f);
                Mark(i % 3 == 0 ? _wetPatch : i % 3 == 1 ? _stain : _rustStain, x, z, Rand(1.4f, 3f), Rand(1.2f, 2.4f), Rand(0f, 360f), 0.003f + i % 4 * 0.001f);
            }
        }

        // ------------------------------------------------------------------ models

        private static void SitePillar(float x, float z, float h)
        {
            PropKit k = Put(x, z);
            k.Box(_wall, new Vector3(0f, h * 0.5f, 0f), new Vector3(0.5f, h, 0.5f), 0.03f);
            k.Box(_yard, new Vector3(0f, 0.06f, 0f), new Vector3(0.8f, 0.12f, 0.8f), 0.02f);
            foreach (float a in new[] { -0.16f, 0.16f })
                foreach (float b in new[] { -0.16f, 0.16f }) k.Cyl(_rust, new Vector3(a, h - 0.05f, b), new Vector3(a + Rand(-0.08f, 0.08f), h + Rand(0.45f, 0.75f), b + Rand(-0.08f, 0.08f)), 0.022f, -1f, 6);
            k.Ring(_rust, new Vector3(0f, h + 0.2f, 0f), Vector3.up, 0.23f, 0.014f, 8);
            Block(x, z, 0.5f, h, 0.5f);
        }

        /// <summary>Brick wall somebody stopped building: its top runs up in steps.</summary>
        private static void SiteWall(float x, float z, float len, float h, float yaw)
        {
            PropKit k = Put(x, z, yaw);
            float low = h * 0.62f;
            k.Box(_brick, new Vector3(0f, low * 0.5f, 0f), new Vector3(len, low, 0.36f), 0.015f);
            int n = Mathf.RoundToInt(len / 0.42f), rows = Mathf.Max(1, Mathf.RoundToInt((h - low) / 0.13f));
            for (int r = 0; r < rows; r++)
                for (int i = r; i < n; i++)
                    if (i - r * 2 > 0 || Rand(0f, 1f) < 0.4f) k.Box(_brick, new Vector3(-len * 0.5f + (i + 0.5f) * len / n, low + (r + 0.5f) * 0.13f, 0f), new Vector3(len / n - 0.02f, 0.125f, 0.34f), 0.015f, Quaternion.Euler(0f, Rand(-1.5f, 1.5f), 0f));
            for (int i = 0; i < 5; i++) k.Box(_brick, new Vector3(Rand(-len, len) * 0.45f, 0.06f, (i % 2 * 2 - 1) * Rand(0.34f, 0.6f)), new Vector3(0.34f, 0.12f, 0.17f), 0.015f, Quaternion.Euler(0f, Rand(0f, 180f), 0f));
            Block(x, z, len, h, 0.4f, yaw);
        }

        /// <summary>Bricks on a pallet.</summary>
        private static void SiteBricks(float x, float z, float yaw, float h)
        {
            Pallet(Put(x, z, yaw, 0.03f), 0f, 1.5f, 1);
            PropKit k = Put(x, z, yaw, 0.22f);
            int rows = Mathf.RoundToInt(h / 0.15f);
            for (int r = 0; r < rows; r++)
                for (int i = 0; i < 4; i++)
                    if (r < rows - 1 || i < 2) k.Box(_brick, new Vector3(0f, 0.075f + r * 0.15f, -0.51f + i * 0.34f), new Vector3(1.36f, 0.14f, 0.32f), 0.015f, Quaternion.Euler(0f, Rand(-1.5f, 1.5f), 0f));
            foreach (float s in new[] { -0.4f, 0.4f }) k.Box(_steel, new Vector3(s, h * 0.5f - 0.08f, 0f), new Vector3(0.05f, h - 0.1f, 1.4f), 0.01f);
            Block(x, z, 1.5f, h + 0.2f, 1.5f, yaw);
        }

        private static void SiteCement(float x, float z, float yaw)
        {
            Pallet(Put(x, z, yaw, 0.03f), 0f, 1.6f, 1);
            PropKit k = Put(x, z, yaw, 0.22f);
            for (int r = 0; r < 4; r++)
                for (int i = 0; i < (r == 3 ? 3 : 4); i++)
                    k.Box((r + i) % 5 == 2 ? _fabricCream : _sack, new Vector3((i % 2 - 0.5f) * 0.74f + Rand(-0.04f, 0.04f), 0.1f + r * 0.19f, (i / 2 - 0.5f) * 0.66f), new Vector3(0.74f, 0.2f, 0.6f), 0.085f, Quaternion.Euler(0f, Rand(-5f, 5f), 0f));
            Block(x, z, 1.6f, 1f, 1.5f, yaw);
        }

        private static void SiteRebar(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, 0.02f);
            foreach (float s in new[] { -1.6f, 0f, 1.6f }) k.Box(_woodDark, new Vector3(s, 0.07f, 0f), new Vector3(0.16f, 0.14f, 1.1f), 0.02f);
            for (int i = 0; i < 26; i++) k.Cyl(i % 5 == 0 ? _steel : _rust, new Vector3(-2.3f + Rand(-0.2f, 0.2f), 0.19f + i / 9 * 0.09f, (i % 9 - 4) * 0.105f), new Vector3(2.3f + Rand(-0.2f, 0.2f), 0.19f + i / 9 * 0.09f, (i % 9 - 4) * 0.105f + Rand(-0.05f, 0.05f)), 0.036f, -1f, 6);
            Block(x, z, 4.8f, 0.5f, 1.1f, yaw);
        }

        /// <summary>Concrete drain pipes in a pyramid, along X.</summary>
        private static void SitePipes(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, 0.02f);
            foreach (var (y, a) in new[] { (0.44f, -0.45f), (0.44f, 0.45f), (1.2f, 0f) })
            {
                k.Hollow(_wall, new Vector3(-1.4f, y, a), new Vector3(1.4f, y, a), 0.44f, 0.34f, 22);
                k.Hollow(_wall, new Vector3(1.24f, y, a), new Vector3(1.46f, y, a), 0.5f, 0.34f, 22);
            }
            foreach (float s in new[] { -0.95f, 0.95f }) k.Box(_woodDark, new Vector3(-0.6f, 0.08f, s), new Vector3(0.3f, 0.16f, 0.24f), 0.03f);
            Block(x, z, 2.9f, 1.4f, 1.8f, yaw);
        }

        private static void SiteMixer(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, PadTop);
            foreach (float s in new[] { -0.62f, 0.62f })
            {
                k.Ring(_rubber, new Vector3(s, 0.3f, -0.5f), Vector3.right, 0.22f, 0.08f, 16);
                k.Cyl(_steel, new Vector3(s - 0.05f, 0.3f, -0.5f), new Vector3(s + 0.05f, 0.3f, -0.5f), 0.13f, -1f, 10);
                k.Tube(_amber, 0.05f, new Vector3(s * 0.8f, 0.3f, -0.5f), new Vector3(s * 0.8f, 1.15f, 0f), new Vector3(s * 0.8f, 0.06f, 0.6f));
            }
            k.Cyl(_dark, new Vector3(-0.6f, 0.3f, -0.5f), new Vector3(0.6f, 0.3f, -0.5f), 0.04f, -1f, 8);
            Vector3 up = Quaternion.Euler(-38f, 0f, 0f) * Vector3.up, c = new Vector3(0f, 1.12f, 0f);
            k.Cyl(_amber, c - up * 0.55f, c - up * 0.1f, 0.34f, 0.58f, 22);
            k.Cyl(_amber, c - up * 0.1f, c + up * 0.18f, 0.58f, -1f, 22);
            k.Cyl(_amber, c + up * 0.18f, c + up * 0.62f, 0.58f, 0.32f, 22);
            k.Cyl(_void, c + up * 0.61f, c + up * 0.635f, 0.28f, -1f, 18, 0f);
            k.Ring(_dark, c, up, 0.6f, 0.045f, 24);
            k.Box(_red, new Vector3(0.62f, 0.85f, -0.3f), new Vector3(0.34f, 0.5f, 0.5f), 0.05f);
            k.Cyl(_wall, new Vector3(0f, 0f, -1f), new Vector3(0f, 0.012f, -1f), 0.8f, -1f, 18, 0f); // spilt mortar
            Block(x, z, 1.5f, 1.6f, 1.7f, yaw);
        }

        private static void SiteToilet(float x, float z, Material paint)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(paint, new Vector3(0f, 1.1f, 0f), new Vector3(1.2f, 2.1f, 1.2f), 0.05f);
            k.Box(_cream, new Vector3(0f, 2.2f, 0f), new Vector3(1.3f, 0.16f, 1.3f), 0.06f);
            k.Box(_cream, new Vector3(0f, 1.05f, -0.61f), new Vector3(0.86f, 1.8f, 0.05f), 0.02f);
            for (int i = 0; i < 4; i++) k.Box(_dark, new Vector3(0f, 1.6f + i * 0.08f, -0.64f), new Vector3(0.5f, 0.03f, 0.02f), 0f);
            k.Box(_red, new Vector3(0.3f, 1.05f, -0.645f), new Vector3(0.1f, 0.12f, 0.04f), 0.01f);
            k.Picture(_stencilPaw, new Vector3(-0.06f, 1.25f, -0.64f), 0.4f, 0.4f);
            Block(x, z, 1.3f, 2.3f, 1.3f);
        }

        /// <summary>Container with a door and windows, where the foreman kept his plans.</summary>
        private static void SiteOffice(float x, float z)
        {
            Box(x, z, 90f, _amber);
            PropKit k = Put(x, z - 1.62f);
            Window(k, new Vector3(-2.3f, 1.7f, 0f), 1.7f, 1f, _winWarm);
            Window(k, new Vector3(0.3f, 1.7f, 0f), 1.7f, 1f, _winCat);
            k.Box(_woodDark, new Vector3(2.6f, 1.15f, -0.02f), new Vector3(1.1f, 2.2f, 0.1f), 0.03f);
            k.Ball(_brass, new Vector3(2.2f, 1.1f, -0.1f), Vector3.one * 0.09f, 8);
            k.Box(_wall, new Vector3(2.6f, 0.08f, -0.4f), new Vector3(1.4f, 0.16f, 0.7f), 0.03f);
            AirConditioner(k, new Vector3(-3.8f, 2.3f, -0.26f));
            k.Picture(_map, new Vector3(1.6f, 1.7f, -0.04f), 0.6f, 0.45f);
            PointLight("SiteOffice", new Vector3(x + 1f, 2.4f, z - 3f), Palette.LanternAmber, 5f, 7f);
        }

        /// <summary>Tower crane whose jib reaches west over the slab with bricks on its hook. Landmark.</summary>
        private static void SiteCrane(float x, float z)
        {
            const float half = 0.75f, split = 3f, high = 9.2f, reach = 31f, back = 7f, hook = 17f;
            PropKit k = Put(x, z);
            k.Box(_wall, new Vector3(0f, 0.3f, 0f), new Vector3(3f, 0.6f, 3f), 0.05f);
            foreach (float a in new[] { -1.1f, 1.1f }) foreach (float b in new[] { -1.1f, 1.1f }) k.Box(_yard, new Vector3(a, 0.8f, b), new Vector3(0.7f, 0.42f, 0.7f), 0.04f);
            Block(x, z, 3f, 3f, 3f);
            SiteLattice(k, 0.5f, split, half);
            var mast = new PropKit().At(x, 0f, z);
            SiteLattice(mast, split, high, half);
            mast.Box(_dark, new Vector3(0f, high + 0.1f, 0f), new Vector3(1.9f, 0.3f, 1.9f), 0.04f);
            mast.Box(_cream, new Vector3(-0.2f, high - 0.9f, -1.5f), new Vector3(1.5f, 1.6f, 1.4f), 0.07f); // cabin
            mast.Picture(_winWarm, new Vector3(-0.2f, high - 0.75f, -2.21f), 1.2f, 0.9f);
            mast.Box(_red, new Vector3(-0.2f, high - 0.04f, -1.5f), new Vector3(1.66f, 0.12f, 1.56f), 0.04f);
            Cover("SiteCrane_Mast", mast, new Vector3(x, (split + high) * 0.5f, z - 0.4f), new Vector3(1.8f, high - split, 3f));

            var jib = new PropKit().At(x, high + 0.3f, z);
            foreach (float s in new[] { -0.55f, 0.55f }) jib.Box(_amber, new Vector3((back - reach) * 0.5f, 0.1f, s), new Vector3(reach + back, 0.16f, 0.14f), 0.02f);
            jib.Box(_amber, new Vector3(-reach * 0.5f, 1.05f, 0f), new Vector3(reach, 0.14f, 0.14f), 0.02f);
            int n = Mathf.RoundToInt(reach / 1.55f);
            for (int i = 0; i < n; i++)
            {
                float a = -i * reach / n, b = a - reach / n * 0.5f, c = a - reach / n;
                foreach (float s in new[] { -0.55f, 0.55f })
                {
                    jib.Cyl(_amber, new Vector3(a, 0.12f, s), new Vector3(b, 1.02f, 0f), 0.035f, -1f, 6);
                    jib.Cyl(_amber, new Vector3(b, 1.02f, 0f), new Vector3(c, 0.12f, s), 0.035f, -1f, 6);
                }
                jib.Cyl(_amber, new Vector3(a, 0.1f, -0.55f), new Vector3(a, 0.1f, 0.55f), 0.03f, -1f, 6);
            }
            jib.Box(_amber, new Vector3(0f, 1.5f, 0f), new Vector3(0.3f, 2.6f, 0.3f), 0.03f); // head and its cables
            jib.Cyl(_black, new Vector3(0f, 2.7f, 0f), new Vector3(-reach * 0.62f, 1.1f, 0f), 0.035f, -1f, 6);
            jib.Cyl(_black, new Vector3(0f, 2.7f, 0f), new Vector3(back - 0.8f, 0.2f, 0f), 0.035f, -1f, 6);
            for (int i = 0; i < 3; i++) jib.Box(_wall, new Vector3(back - 1f - i * 0.75f, -0.35f, 0f), new Vector3(0.66f, 1.3f, 1.2f), 0.04f);
            jib.Ball(_tail, new Vector3(0f, 2.9f, 0f), Vector3.one * 0.28f, 10);
            jib.Ball(_tail, new Vector3(-reach, 0.3f, 0f), Vector3.one * 0.26f, 10);
            jib.Box(_red, new Vector3(-hook, -0.1f, 0f), new Vector3(1.3f, 0.3f, 1.3f), 0.04f);
            Cover("SiteCrane_Jib", jib, new Vector3(x + (back - reach) * 0.5f, high + 0.9f, z), new Vector3(reach + back, 1.8f, 1.5f));

            // The load, high enough to walk below
            var load = new PropKit().At(x - hook, 4.7f, z, 12f);
            foreach (float s in new[] { -0.3f, 0.3f }) load.Cyl(_black, new Vector3(s, 1.9f, 0f), new Vector3(s, high - 4.6f, 0f), 0.025f, -1f, 6);
            load.Box(_red, new Vector3(0f, 1.75f, 0f), new Vector3(0.8f, 0.36f, 0.3f), 0.05f);
            foreach (float a in new[] { -0.7f, 0.7f }) foreach (float b in new[] { -0.55f, 0.55f }) load.Cyl(_black, new Vector3(0f, 1.62f, 0f), new Vector3(a, 0.72f, b), 0.02f, -1f, 5);
            Pallet(load, 0f, 1.5f, 1);
            for (int r = 0; r < 4; r++) for (int i = 0; i < 4; i++) load.Box(_brick, new Vector3(0f, 0.2f + r * 0.15f, -0.51f + i * 0.34f), new Vector3(1.36f, 0.14f, 0.32f), 0.015f);
            Cover("SiteCrane_Load", load, new Vector3(x - hook, 5.6f, z), new Vector3(1.9f, 2.4f, 1.9f));
            PointLight("SiteCrane", new Vector3(x - 1f, 3.4f, z - 3f), Palette.LanternAmber, 5f, 8f);
        }

        private static void SiteLattice(PropKit k, float from, float to, float half)
        {
            foreach (float a in new[] { -half, half })
                foreach (float b in new[] { -half, half }) k.Box(_amber, new Vector3(a, (from + to) * 0.5f, b), new Vector3(0.16f, to - from, 0.16f), 0.02f);
            int n = Mathf.RoundToInt((to - from) / 1.25f);
            for (int i = 0; i < n; i++)
            {
                float y = from + i * (to - from) / n, up = from + (i + 1) * (to - from) / n, s = i % 2 == 0 ? half : -half;
                foreach (float e in new[] { -half, half })
                {
                    k.Cyl(_amber, new Vector3(-s, y, e), new Vector3(s, up, e), 0.04f, -1f, 6);
                    k.Cyl(_amber, new Vector3(e, y, -s), new Vector3(e, up, s), 0.04f, -1f, 6);
                    k.Cyl(_amber, new Vector3(-half, up, e), new Vector3(half, up, e), 0.035f, -1f, 6);
                }
            }
        }
    }
}
#endif
