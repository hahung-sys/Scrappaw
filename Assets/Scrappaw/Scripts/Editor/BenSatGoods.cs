#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The east of the open part: goods depot, container yard under its crane, and the spur that ends in the north-east.
    public static partial class BenSatBuilder
    {
        // ------------------------------------------------------------------ goods depot

        private static void BuildDepot()
        {
            Rect r = BenSatLayout.Depot;
            _piers = 20f;
            Hall(r, _brick, _yard, new[] { (76f, 5f), (95.4f, 3.4f) }, new[] { (91f, 3f) }, new[] { (-44f, 3.2f) }, new[] { (-36f, 3.2f) });
            _piers = 4.6f;
            float face = r.yMin - 0.02f, back = r.yMax - 0.52f;
            Neon("Warehouse", new Vector3(85.6f, 4.75f, r.yMin + 0.5f), 6f, 1.5f, 1.5f, 3.4f, Palette.DangerCoral, 7f, 12f, true);
            PropKit k = Put(85.8f, face);
            foreach (float x in new[] { -5f, 5f }) Window(k, new Vector3(x, 2.2f, 0f), 1.9f, 1.2f, _winDark);
            k.Picture(_stencilCargo, new Vector3(0f, 2.1f, -0.1f), 4.8f, 1.5f);
            Window(Put(71f, face), new Vector3(0f, 2.2f, 0f), 1.9f, 1.2f, _winWarm);
            Put(99.4f, face).Picture(_posters[0], new Vector3(0f, 1.8f, -0.1f), 1f, 1.4f, Quaternion.Euler(0f, 0f, -3f));

            // Racks in two rows and along the walls, an aisle around them
            Rack(75f, -33.6f, 0f);
            Rack(86.8f, -33.6f, 0f);
            Rack(82.6f, -51.4f, 0f);
            Rack(89.4f, -51.4f, 0f);
            Rack(69.7f, -36.8f, 90f);
            Rack(100.4f, -43f, 90f);
            Prop(CommandDesk, 96.4f, -32.8f, 0f, new Vector3(3.6f, 1.16f, 1.6f), 0.58f);
            Prop(Forklift, 88.8f, -43.4f, 28f, new Vector3(1.5f, 2f, 3.2f));
            Pallets(79.6f, -41.4f, 4f);
            Pallets(71.2f, -50.2f, -6f);
            Pallets(96.6f, -39.6f, 10f);
            Barrels(99.4f, -51f);
            Barrels(70.4f, -31.9f, false);
            Prop(p => SortingBench(p, true), 80.8f, -48.6f, 0f, new Vector3(2.7f, 1.04f, 0.85f));
            LongCrate(K(new Vector3(73.4f, 0f, -47.6f)), new Vector3(73f, PadTop, -47.4f), 78f);
            Block(73f, -47.4f, 0.8f, 0.5f, 1.9f);

            // Lines and stencils on the floor, wall life
            foreach (float x in new[] { 73.6f, 78.4f })
                for (int i = 0; i < 4; i++) Mark(_lane, x, -51f + i * 3.4f, 3f, 0.18f, 90f, 0.03f);
            Mark(_stencilCargo, 85f, -39f, 5f, 1.56f, 0f, 0.03f);
            for (int i = 0; i < 9; i++) Mark(_stain, Rand(71f, 99f), Rand(-50f, -31f), Rand(1.4f, 2.8f), Rand(1.2f, 2.4f), Rand(0f, 360f), 0.028f);
            foreach (float x in new[] { 74f, 81f, 97f }) Window(Put(x, back), new Vector3(0f, 2.6f, 0f), 2.2f, 0.9f, x > 90f ? _winWarm : _winDark);
            Put(86f, back).Picture(_map, new Vector3(0f, 2f, -0.04f), 2f, 1.5f);
            foreach (float x in new[] { 76f, 85f, 94f }) CableLantern(new Vector3(x, 3.4f, r.yMin + 0.3f), new Vector3(x, 3.4f, r.yMax - 0.3f), new Vector3(x, 3.6f, -41f));

            // Around it: loading bay in front, a row of containers behind
            foreach (float s in new[] { -1f, 1f }) Prop(p => p.Box(_hazard, new Vector3(0f, 0.5f, 0f), new Vector3(0.3f, 1f, 0.3f), 0.04f), 76f + s * 3.4f, -54.4f, 0f, new Vector3(0.3f, 1f, 0.3f));
            Box(74.6f, -25.6f, 91f, _teal);
            Bin(99.6f, -25.6f, 3f, _olive);
            TyrePile(83.4f, -25.4f, 4);
            TyrePile(84.5f, -25.8f, 2);
            Pallets(104.4f, -51.6f, 0f);
        }

        // ------------------------------------------------------------------ goods yard

        private static void BuildYard()
        {
            const float north = -69f, west = 50f;
            TinFence(west, 73f, north, true);
            TinFence(83f, 131f, north, true);
            TinFence(-92f, north, west, false);
            TinFence(-117.6f, -106f, west, false);
            // Gate: two piers and a beam with the sign, one wing left standing
            foreach (float x in new[] { 73.4f, 82.6f })
            {
                PropKit k = Put(x, north);
                k.Box(_brick, new Vector3(0f, 2.1f, 0f), new Vector3(0.9f, 4.2f, 0.9f), 0.03f);
                k.Box(_wall, new Vector3(0f, 0.24f, 0f), new Vector3(1.06f, 0.48f, 1.06f), 0.03f);
                k.Box(_wall, new Vector3(0f, 4.26f, 0f), new Vector3(1.1f, 0.14f, 1.1f), 0.03f);
                k.Box(_hazard, new Vector3(0f, 1f, -0.46f), new Vector3(0.8f, 0.6f, 0.02f), 0f);
                Block(x, north, 0.9f, 4.2f, 0.9f);
            }
            Put(78f, north).Box(_dark, new Vector3(0f, 4.0f, 0f), new Vector3(8.4f, 0.24f, 0.24f), 0.03f);
            Neon("GoodsYard", new Vector3(78f, 4.7f, north - 0.1f), 5.2f, 1.3f, 1.4f, 4f, Palette.ArmorBlue, 7f, 11f, true);
            Prop(GuardBooth, 86.8f, -72.4f, 0f, new Vector3(4.2f, 2.8f, 4.2f), 1.4f);
            Barrier(75.4f, -71.6f, 8f);

            Crane(80f, -99f);

            // Containers: a loose maze with views along its lanes
            Box(56f, -73.6f, 90f, _rustPaint);
            Box(68f, -73.4f, 88f, _teal);
            Box(56.2f, -96.8f, 90f, _olive);
            Box(66.6f, -90.6f, 2f, _teal);
            Box(78f, -91f, -2f, _rustPaint);
            Box(90f, -90.6f, 90f, _cream);
            Box(107.6f, -90.4f, 0f, _olive);
            Box(116f, -86.4f, 88f, _rustPaint);
            Box(127f, -77.4f, 0f, _teal);
            Box(119.6f, -110.6f, 90f, _cream);
            Box(104.4f, -104.6f, 91f, _teal);
            Box(66f, -105f, 90f, _rustPaint);
            Prop0(OpenContainer, 110f, -76.8f);
            foreach (float s in new[] { -1.62f, 1.62f }) Solid(new Vector3(110f + s, 1.45f, -76.8f), new Vector3(0.24f, 2.9f, 8.8f), "Street_Solid");

            ParkedTruck(98.6f, -77.4f, 176f);
            Prop(Forklift, 86f, -80.4f, 212f, new Vector3(1.5f, 2f, 3.2f));
            Pallets(72.4f, -84f, 12f);
            Pallets(74.8f, -84.8f, -5f);
            Pallets(92.6f, -102f, 0f);
            Pallets(54.4f, -85.6f, 7f);
            Pallets(114f, -96f, -8f);
            Barrels(59.6f, -101.2f);
            Barrels(101.6f, -72f);
            Barrels(128.6f, -106.4f);
            TyrePile(52.6f, -90.4f, 4);
            TyrePile(119f, -72f, 3);
            Barrier(97f, -93.6f, 96f);
            Barrier(71.4f, -110.4f, 4f);
            Barrier(90.8f, -113f, -6f);
            Sack(88f, -96.6f, 0f);
            WreckStack(127.6f, -92.6f, 6f, 1, _rose);
            ScrapHeap(53.8f, -109.4f, 2.1f);
            Block(53.8f, -109.4f, 3f, 0.9f, 2.9f);
            Bin(121.6f, -91.4f, 2f, _teal);
            WreckStack(76.6f, -107.6f, 94f, 2, _sea, _amber);
            Pallets(102.6f, -93f, 14f);
            Lamp(103.6f, -99.8f, 102.2f, -98.8f);

            // Paint and lamps
            for (int i = 0; i < 6; i++) Mark(_lane, 52f + i * 8f, -86.6f, 5f, 0.18f, 0f);
            Mark(_stencilCargo, 82f, -84f, 5.6f, 1.75f, 0f);
            Mark(_stencilCargo, 114f, -104f, 5f, 1.56f, 90f);
            foreach (var (x, z, a, b) in new[] { (60.4f, -83.6f, 62f, -82.4f), (91.6f, -84f, 90f, -82.6f), (124f, -96.6f, 122.2f, -97.6f), (62f, -113.4f, 63.6f, -112f), (110.6f, -112.6f, 109f, -111f) }) Lamp(x, z, a, b);
        }

        private static void Prop0(System.Action<PropKit> model, float x, float z) => model(Put(x, z));

        /// <summary>Gantry crane over the yard with a container on its hook. Landmark, seen over all roofs.</summary>
        private static void Crane(float x, float z)
        {
            const float half = 16f, wide = 2.5f, high = 6.6f;
            foreach (float s in new[] { -1f, 1f }) // rails it ran on
            {
                for (float a = -113f; a < -76f; a += 9f)
                {
                    PropKit g = Put(x + s * half, a + 4.5f, 0f, PadTop);
                    g.Box(_dark, new Vector3(0f, 0.012f, 0f), new Vector3(0.5f, 0.024f, 9f), 0f);
                    g.Box(_steel, new Vector3(0f, 0.04f, 0f), new Vector3(0.1f, 0.06f, 9f), 0f);
                }
                foreach (float t in new[] { -1f, 1f })
                {
                    float lx = x + s * half, lz = z + t * wide;
                    PropKit k = Put(lx, lz, 0f, PadTop);
                    k.Box(_dark, new Vector3(0f, 0.32f, 0f), new Vector3(0.7f, 0.4f, 1.3f), 0.05f);
                    foreach (float a in new[] { -0.4f, 0.4f }) k.Cyl(_steel, new Vector3(-0.12f, 0.24f, a), new Vector3(0.12f, 0.24f, a), 0.22f, -1f, 14);
                    k.Box(_amber, new Vector3(0f, 1.9f, 0f), new Vector3(0.42f, 2.9f, 0.42f), 0.04f);
                    k.Box(_hazard, new Vector3(0f, 1.3f, 0f), new Vector3(0.45f, 0.9f, 0.45f), 0.02f);
                    Block(lx, lz, 0.8f, 3f, 1.3f);
                }
                Put(x + s * half, z, 0f, PadTop).Box(_dark, new Vector3(0f, 0.36f, 0f), new Vector3(0.36f, 0.26f, wide * 2f), 0.04f);
                Block(x + s * half, z, 0.4f, 0.55f, wide * 2f);
            }
            var top = new PropKit().At(x, 0f, z);
            foreach (float s in new[] { -1f, 1f })
            {
                foreach (float t in new[] { -1f, 1f })
                {
                    top.Box(_amber, new Vector3(s * half, (3.3f + high) * 0.5f, t * wide * 0.9f), new Vector3(0.4f, high - 3.2f, 0.4f), 0.04f);
                    top.Cyl(_amber, new Vector3(s * half, 3.4f, t * wide * 0.9f), new Vector3(s * half, high - 0.3f, -t * wide * 0.7f), 0.09f, -1f, 8);
                }
                top.Box(_amber, new Vector3(s * half, high, 0f), new Vector3(0.5f, 0.5f, wide * 2f + 0.6f), 0.05f);
                top.Box(_amber, new Vector3(0f, high + 0.45f, s * 1.1f), new Vector3(half * 2f + 3f, 0.6f, 0.36f), 0.04f); // twin beams
                top.Box(_steel, new Vector3(0f, high + 0.79f, s * 1.1f), new Vector3(half * 2f + 3f, 0.08f, 0.12f), 0.01f);
                for (int i = 0; i < 12; i++) top.Box(_dark, new Vector3(-half + (i + 0.5f) * half / 6f, high + 0.45f, s * 1.3f), new Vector3(0.1f, 0.56f, 0.05f), 0.01f);
            }
            const float trolley = 4f;
            top.Box(_red, new Vector3(trolley, high + 1.05f, 0f), new Vector3(2.4f, 0.5f, 2.6f), 0.06f);
            top.Cyl(_dark, new Vector3(trolley, high + 1.5f, -0.8f), new Vector3(trolley, high + 1.5f, 0.8f), 0.32f, -1f, 18);
            top.Box(_cream, new Vector3(-half + 1.8f, high - 0.7f, -1.6f), new Vector3(1.7f, 1.6f, 1.5f), 0.06f); // cabin
            top.Picture(_winWarm, new Vector3(-half + 1.8f, high - 0.6f, -2.36f), 1.3f, 0.8f);
            top.Box(_dark, new Vector3(-half + 1.8f, high + 0.14f, -1.6f), new Vector3(1.9f, 0.1f, 1.7f), 0.03f);
            top.Ball(_tail, new Vector3(half - 0.4f, high + 0.95f, -1.1f), Vector3.one * 0.3f, 10);
            // The load
            foreach (float a in new[] { -1f, 1f })
                foreach (float b in new[] { -3f, 3f }) top.Cyl(_black, new Vector3(trolley + a * 0.6f, high + 0.8f, b * 0.2f), new Vector3(trolley + a * 1.4f, high - 0.7f, b), 0.03f, -1f, 6);
            var box = new Vector3(x + trolley, high - 3.8f, z);
            Container(top.At(box, Quaternion.Euler(0f, 6f, 0f)), _rustPaint);
            Cover("Crane", top, new Vector3(x, high + 0.4f, z), new Vector3(half * 2f + 3f, 1.6f, wide * 2f + 0.6f));
            Volumes[Volumes.Count - 1].Encapsulate(new Bounds(box + Vector3.up * 1.5f, new Vector3(3.6f, 3.2f, 9f)));
            foreach (float s in new[] { -1f, 1f }) // keep out from under it
            {
                Mark(_lane, x + trolley + s * 2.2f, z, 10f, 0.18f, 90f, 0.004f);
                Mark(_lane, x + trolley, z + s * 5f, 4.4f, 0.18f, 0f, 0.004f);
            }
            Mark(_stain, x + trolley, z, 4f, 9f, 0f, 0.003f);
            PointLight("Crane", new Vector3(x + trolley, 2.4f, z - 10.4f), Palette.LanternAmber, 5f, 8f);
        }

        // ------------------------------------------------------------------ the spur

        private static void BuildSpur()
        {
            const float x = BenSatLayout.Spur, from = -58f, to = 2.4f;
            for (float z = from; z < to; z += 8.4f) // rails between setts, level with the street
            {
                float len = Mathf.Min(8.4f, to - z), mid = z + len * 0.5f;
                PropKit k = Put(x, mid);
                k.Box(_patch, new Vector3(0f, 0.004f, 0f), new Vector3(2.6f, 0.012f, len), 0f);
                foreach (float s in new[] { -1f, 1f })
                {
                    k.Box(_void, new Vector3(s * 0.46f, 0.012f, 0f), new Vector3(0.08f, 0.012f, len), 0f);
                    k.Box(_steel, new Vector3(s * 0.53f, 0.016f, 0f), new Vector3(0.08f, 0.024f, len), 0f);
                    k.Box(_wall, new Vector3(s * 1.36f, 0.012f, 0f), new Vector3(0.16f, 0.028f, len), 0f);
                }
                for (int i = 0; i < 4; i++) GrassTuft(x + Rand(-1.2f, 1.2f), mid + Rand(-4f, 4f));
            }
            for (int i = 0; i < 5; i++) // hazard paint where the street crosses
                foreach (float s in new[] { -2.4f, 2.4f }) Mark(_zebra, x + s, South - 4.4f + i * 2.2f, 1.3f, 0.3f, 90f);

            // Buffer stop
            PropKit b = Put(x, 3.2f);
            foreach (float s in new[] { -1f, 1f })
            {
                b.Box(_dark, new Vector3(s * 0.6f, 0.6f, 0f), new Vector3(0.18f, 1.3f, 0.18f), 0.03f);
                b.Box(_dark, new Vector3(s * 0.6f, 0.5f, 0.66f), new Vector3(0.14f, 1.5f, 0.14f), 0.03f, Quaternion.Euler(-46f, 0f, 0f));
                b.Cyl(_steel, new Vector3(s * 0.8f, 1.02f, -0.12f), new Vector3(s * 0.8f, 1.02f, -0.44f), 0.2f, -1f, 14);
            }
            b.Box(_red, new Vector3(0f, 1.02f, 0f), new Vector3(2.5f, 0.44f, 0.24f), 0.04f);
            b.Box(_hazard, new Vector3(0f, 1.02f, -0.13f), new Vector3(1.2f, 0.36f, 0.02f), 0f);
            b.Ball(_tail, new Vector3(0f, 1.42f, 0f), Vector3.one * 0.26f, 10);
            Block(x, 3.4f, 2.5f, 1.3f, 1.4f);

            _rails = 0.02f;
            _turn = 90f;
            BoxWagon(x, -44f, _rustPaint, true);
            Hopper(x, -28f);
            FlatWagon(x, -12.6f, null);

            Box(129f, -22f, 0f, _teal);
            Box(129f, -44f, 1f, _olive);
            Pallets(108.4f, -46.6f, 5f);
            Pallets(127.6f, -29f, -8f);
            Barrels(108.6f, -20.4f);
            Barrels(127.8f, -9.6f);
            TyrePile(108f, 5.6f, 4);
            TyrePile(109.2f, 5.8f, 2);
            ScrapHeap(128f, -53f, 1.8f);
            Block(128f, -53f, 2.6f, 0.8f, 2.5f);
            Barrier(112.4f, 1.4f, 24f);
            Barrier(108.4f, -33f, 86f);
            Bin(129f, 5f, 90f, _rustPaint);
            Mark(_stencilCargo, 111.4f, -26f, 4.6f, 1.44f, 90f);
            Lamp(108.6f, -51.4f, 110.4f, -51.4f);
            Lamp(127.4f, -16f, 125.6f, -16f);
            Lamp(110.4f, -4f, 112.2f, -4.6f);
            Lamp(125.6f, -37.8f, 124f, -38.8f);
            foreach (var (z, side) in new[] { (-36.2f, 1f), (-8f, 1f) }) TreeBox(x + side * 12.6f, z);
        }
    }
}
#endif
