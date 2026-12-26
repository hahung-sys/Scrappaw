#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // Wagon works and sidings in the north-east: the spur ends here, and here is the hatch of G2.
    public static partial class BenSatBuilder
    {
        private const float WorksTrack = 73f, Siding = 104f;

        private static void GroundWorks()
        {
            Yard(50f, 131f, 58f, 137f);
            Yard(106f, 131f, 9f, 42.6f);
        }

        private static void LootWorks(Transform root)
        {
            Chest(root, "Tủ Đồ Nghề Xưởng Toa", 58f, 110.2f, "garage", 3, Palette.PropGasRed);
            Chest(root, "Thùng Phụ Tùng Toa Xe", 88f, 86.4f, "scrap", 3, Palette.PropCrateWood);
            Chest(root, "Hòm Đạn Đội Canh Ray", 97.4f, 131.6f, "weapon", 2, Palette.GearOlive, true);
            Chest(root, "Kiện Hàng Toa Cuối", 128.6f, 105f, "general", 3, Palette.PropCrateWood);
            Chest(root, "Ba Lô Thợ Máy", 52.6f, 77.6f, "food", 2, Palette.PropAwningWarm);
            Find(root, "wrench", 79.6f, 90f, "garage");
            Find(root, "metal_pipe", 66.4f, 106.4f, "garage");
            Find(root, "car_battery", 84f, 104.6f, "garage", 0.2f, 0.9f);
            Find(root, "fuel_can", 110.6f, 103f, "garage");
            Find(root, "screw", 97f, 70f, "general");
            Find(root, "tape", 64f, 124f, "general");
        }

        private static void BuildWorks()
        {
            foreach (var (x, from, to) in new[] { (BenSatLayout.Spur, 2.4f, 63.6f), (BenSatLayout.Spur, 74.4f, 134f), (Siding, 74.4f, 134f), (WorksTrack, 74.4f, 109f) }) StreetRails(x, from, to);
            BuildTraverser();
            BuildWorksHall();
            BufferStop(BenSatLayout.Spur, 134.8f);
            BufferStop(Siding, 134.8f);

            // What stands on the sidings, with ways through between
            _rails = 0.02f;
            _turn = 90f;
            Hopper(Siding, 84f);
            Locomotive(Siding, 100f);
            FlatWagon(Siding, 117f, null);
            Tanker(BenSatLayout.Spur, 84f);
            BoxWagon(BenSatLayout.Spur, 98f, _teal, true);
            FlatWagon(BenSatLayout.Spur, 114.6f, _rustPaint);
            BoxWagon(BenSatLayout.Spur, 28f, _olive, false);
            Hopper(BenSatLayout.Spur, 15f);

            // Fence towards the street, open where the rails run and where the lorries came in
            TinFence(50f, 67.4f, 58.6f, true);
            TinFence(78.6f, 99f, 58.6f, true);
            foreach (float x in new[] { 67.8f, 78.2f })
            {
                PropKit p = Put(x, 58.6f);
                p.Box(_brick, new Vector3(0f, 2.1f, 0f), new Vector3(0.9f, 4.2f, 0.9f), 0.03f);
                p.Box(_wall, new Vector3(0f, 4.26f, 0f), new Vector3(1.1f, 0.14f, 1.1f), 0.03f);
                p.Box(_wall, new Vector3(0f, 0.24f, 0f), new Vector3(1.06f, 0.48f, 1.06f), 0.03f);
                p.Box(_hazard, new Vector3(0f, 1f, -0.46f), new Vector3(0.8f, 0.6f, 0.02f), 0f);
                Block(x, 58.6f, 0.9f, 4.2f, 0.9f);
            }
            Put(73f, 58.6f).Box(_dark, new Vector3(0f, 4f, 0f), new Vector3(9.6f, 0.24f, 0.24f), 0.03f);
            Neon("WagonWorks", new Vector3(73f, 4.8f, 58.5f), 6.4f, 1.6f, 1.45f, 4f, Palette.DangerCoral, 7f, 12f, true);
            Barrier(70.6f, 61f, 6f);
            Barrier(110.4f, 60f, -7f);
            Sack(101.4f, 60.2f, 4f);

            // South yard
            foreach (var (x, z, yaw) in new[] { (55f, 70f, 8f), (58.4f, 69.6f, -4f), (61.8f, 70.6f, 12f), (89f, 78.6f, 84f), (89.4f, 81.4f, 95f) }) WheelSet(x, z, yaw);
            Prop(Forklift, 84f, 71f, 118f, new Vector3(1.5f, 2f, 3.2f));
            ParkedTruck(60f, 63.6f, 92f);
            Pallets(92.8f, 63f, 6f);
            Pallets(95f, 64.4f, -9f);
            Barrels(53f, 82f);
            TyrePile(80.8f, 62f, 4);
            SleeperPile(64.6f, 78.4f, 90f);
            SleeperPile(84.6f, 80.8f, 86f);
            Bin(93.6f, 82.4f, 90f, _olive);

            // Between the hall and the sidings
            Pallets(93.2f, 90.6f, 3f);
            Barrels(92.4f, 108.4f);
            WheelSet(97.6f, 92f, 80f);
            WheelSet(97.8f, 95.4f, 98f);
            Rack(95.6f, 113.6f, 90f);
            Barrier(98.6f, 87f, 88f);
            Box(110.6f, 79.4f, 2f, _cream);
            Pallets(110.2f, 95.4f, 12f);
            Barrels(111.4f, 108.6f);
            SleeperPile(110f, 121.6f, 4f);
            Box(127.4f, 72f, 0f, _teal);
            Box(127.6f, 86f, 1f, _rustPaint);
            Pallets(124.6f, 94.6f, -6f);
            TyrePile(129.4f, 98f, 3);
            Barrels(129f, 112.4f);
            Sack(120.6f, 122.2f, 12f);
            Barrier(128f, 121.4f, -10f);

            // North yard: water tower, dead wagons cut up for scrap
            WaterTower(59f, 126f);
            ScrapHeap(70f, 130f, 2.4f);
            Block(70f, 130f, 3.4f, 1f, 3.3f);
            ScrapHeap(75.4f, 132f, 1.8f);
            Block(75.4f, 132f, 2.6f, 0.8f, 2.5f);
            WreckStack(82.6f, 130.6f, 88f, 2, _rose, _sea);
            Prop(StorageTank, 88.4f, 121f, 90f, new Vector3(2f, 2.4f, 5.4f));
            Prop(StorageTank, 80f, 121f, 90f, new Vector3(2f, 2.4f, 5.4f));
            Prop(GuardBooth, 92.4f, 130.6f, 0f, new Vector3(4.2f, 2.8f, 4.2f), 1.4f);
            Pallets(66.6f, 118f, 14f);
            SleeperPile(73.4f, 117f, 2f);
            Bin(53.4f, 116f, 90f, _rustPaint);
            Handcarts((52.8f, 98f, 12f), (76f, 125.6f, 70f));
            Barrels(53f, 106f);

            for (int i = 0; i < 26; i++) Mark(i % 3 == 0 ? _rustStain : i % 3 == 1 ? _stain : _wetPatch, Rand(52f, 129f), Rand(60f, 135f), Rand(1.6f, 3.6f), Rand(1.4f, 3f), Rand(0f, 360f), 0.003f + i % 5 * 0.001f);
            for (int i = 0; i < 40; i++) GrassTuft(Rand(98f, 130f), Rand(76f, 136f));
            Mark(_stencilCargo, 86f, 66f, 5.4f, 1.7f, 0f);
            foreach (var (x, z, a, b) in new[] { (64.4f, 67f, 65.8f, 68.4f), (99.6f, 77f, 98f, 77f), (98.6f, 105f, 97.4f, 104f), (111.8f, 88.6f, 110.4f, 88.6f), (125f, 101f, 123.4f, 101.8f), (120.4f, 130.4f, 121.6f, 129.2f), (86f, 126f, 84.6f, 126.6f), (66f, 121.6f, 67.4f, 122.6f), (54f, 90f, 53f, 91.4f), (124f, 64.6f, 122.6f, 65.4f), (111f, 36f, 112.4f, 36.8f), (111f, 18f, 112.4f, 18f) }) Lamp(x, z, a, b);

            // The strip along the spur, up from the old end of the line
            Box(128.6f, 18f, 0f, _rustPaint);
            Box(128.4f, 36f, 1f, _cream);
            Pallets(124.4f, 26f, 9f);
            Barrels(109.4f, 25.6f);
            SleeperPile(123.6f, 9.4f, 88f);
            WheelSet(110.4f, 11.4f, 15f);
            Barrier(122.4f, 41f, -14f);
            Signal(120.4f, 44f, true);
            for (int i = 0; i < 14; i++) GrassTuft(Rand(108f, 130f), Rand(8f, 42f));
        }

        /// <summary>Rails along Z between setts, level with the ground.</summary>
        private static void StreetRails(float x, float from, float to)
        {
            for (float z = from; z < to; z += 8.4f)
            {
                float len = Mathf.Min(8.4f, to - z), mid = z + len * 0.5f;
                PropKit k = Put(x, mid, 0f, GroundY(x, mid) - 0.006f);
                k.Box(_patch, new Vector3(0f, 0.004f, 0f), new Vector3(2.6f, 0.012f, len), 0f);
                foreach (float s in new[] { -1f, 1f })
                {
                    k.Box(_void, new Vector3(s * 0.46f, 0.012f, 0f), new Vector3(0.08f, 0.012f, len), 0f);
                    k.Box(_steel, new Vector3(s * 0.53f, 0.016f, 0f), new Vector3(0.08f, 0.024f, len), 0f);
                    k.Box(_wall, new Vector3(s * 1.36f, 0.012f, 0f), new Vector3(0.16f, 0.028f, len), 0f);
                }
                for (int i = 0; i < 4; i++) GrassTuft(x + Rand(-1.2f, 1.2f), mid + Rand(-0.45f, 0.45f) * len);
            }
        }

        private static void BufferStop(float x, float z)
        {
            PropKit b = Put(x, z);
            foreach (float s in new[] { -1f, 1f })
            {
                b.Box(_dark, new Vector3(s * 0.6f, 0.6f, 0f), new Vector3(0.18f, 1.3f, 0.18f), 0.03f);
                b.Box(_dark, new Vector3(s * 0.6f, 0.5f, 0.66f), new Vector3(0.14f, 1.5f, 0.14f), 0.03f, Quaternion.Euler(-46f, 0f, 0f));
                b.Cyl(_steel, new Vector3(s * 0.8f, 1.02f, -0.12f), new Vector3(s * 0.8f, 1.02f, -0.44f), 0.2f, -1f, 14);
            }
            b.Box(_red, new Vector3(0f, 1.02f, 0f), new Vector3(2.5f, 0.44f, 0.24f), 0.04f);
            b.Box(_hazard, new Vector3(0f, 1.02f, -0.13f), new Vector3(1.2f, 0.36f, 0.02f), 0f);
            b.Ball(_tail, new Vector3(0f, 1.42f, 0f), Vector3.one * 0.26f, 10);
            Block(x, z + 0.2f, 2.5f, 1.3f, 1.4f);
        }

        /// <summary>The bridge that moved wagons sideways from one track to the next, on rails across the yard.</summary>
        private static void BuildTraverser()
        {
            const float south = 64.4f, north = 73.6f, mid = (south + north) * 0.5f;
            foreach (float z in new[] { south + 1.4f, mid, north - 1.4f })
                for (float x = 66f; x < 124f; x += 11.6f)
                {
                    PropKit g = Put(x + 5.8f, z, 0f, PadTop);
                    g.Box(_dark, new Vector3(0f, 0.012f, 0f), new Vector3(11.6f, 0.024f, 0.5f), 0f);
                    g.Box(_steel, new Vector3(0f, 0.03f, 0f), new Vector3(11.6f, 0.05f, 0.1f), 0f);
                }
            PropKit k = Put(Siding, mid, 0f, PadTop);
            k.Box(_tread, new Vector3(0f, 0.09f, 0f), new Vector3(4f, 0.1f, north - south - 0.6f), 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_steel, new Vector3(s * 0.53f, 0.17f, 0f), new Vector3(0.08f, 0.06f, north - south - 0.6f), 0.01f);
                k.Box(_hazard, new Vector3(s * 1.86f, 0.145f, 0f), new Vector3(0.24f, 0.01f, north - south - 0.7f), 0f);
            }
            Solid(new Vector3(Siding, 0.09f, mid), new Vector3(4f, 0.12f, north - south - 0.6f), "Traverser");
            k = Put(Siding + 3f, mid, 0f, PadTop); // cabin of the driver
            k.Box(_amber, new Vector3(0f, 0.7f, 0f), new Vector3(1.6f, 1.3f, 2f), 0.05f);
            k.Box(_carGlass, new Vector3(0f, 1.75f, 0f), new Vector3(1.5f, 0.8f, 1.9f), 0.04f);
            foreach (float a in new[] { -1f, 1f }) foreach (float b in new[] { -1f, 1f }) k.Box(_amber, new Vector3(a * 0.74f, 1.75f, b * 0.94f), new Vector3(0.12f, 0.84f, 0.12f), 0.02f);
            k.Box(_dark, new Vector3(0f, 2.2f, 0f), new Vector3(1.9f, 0.12f, 2.3f), 0.04f);
            k.Ball(_tail, new Vector3(0f, 2.36f, 0f), Vector3.one * 0.24f, 10);
            Block(Siding + 3f, mid, 1.7f, 2.2f, 2.1f);
        }

        private static void BuildWorksHall()
        {
            Rect r = BenSatLayout.Works;
            _piers = 20f;
            Hall(r, _brick, _yard, new[] { (61f, 3.4f), (WorksTrack, 6.4f) }, new[] { (82f, 3.2f) }, new[] { (104f, 3f) }, new[] { (98f, 3.4f) });
            _piers = 4.6f;
            float face = r.yMin - 0.02f, back = r.yMax - 0.52f;
            foreach (float x in new[] { 66.2f, 81f }) Window(Put(x, face), new Vector3(0f, 2.1f, 0f), 3f, 1.3f, x > 70f ? _winWarm : _winDark);
            Put(87f, face).Picture(_stencilCargo, new Vector3(0f, 2f, -0.1f), 4f, 1.25f);
            AirConditioner(Put(85f, back), new Vector3(0f, 2.6f, -0.3f));
            foreach (float x in new[] { 62f, 70f, 77f }) Window(Put(x, back), new Vector3(0f, 2.6f, 0f), 2.4f, 0.9f, x == 70f ? _winWarm : _winDark);

            // A wagon on jacks over the middle track
            StreetRails(WorksTrack, 84.6f, 109f);
            _rails = 0.3f;
            _turn = 90f;
            BoxWagon(WorksTrack, 99.4f, _red, true);
            _rails = 0.02f;
            foreach (float s in new[] { -1f, 1f })
                foreach (float z in new[] { 95.4f, 103.4f })
                {
                    LiftPost(Put(WorksTrack + s * 2.2f, z, 0f, 1.5f), -s);
                    Block(WorksTrack + s * 2.2f, z, 0.5f, 3f, 0.5f);
                }
            WheelSet(WorksTrack, 89f, 90f);

            // Benches at the back, stores along the sides
            Prop(k => GarageBench(k, 0), 65.6f, 110.6f, 0f, new Vector3(7f, 1.2f, 1.6f), 0.6f);
            Prop(k => GarageBench(k, 1), 76.4f, 110.6f, 0f, new Vector3(7f, 1.2f, 1.6f), 0.6f);
            Rack(57.3f, 94f, 90f);
            Rack(88.7f, 106f, 90f);
            Prop(CommandDesk, 85f, 93.4f, 0f, new Vector3(3.6f, 1.16f, 1.6f), 0.58f);
            Prop(p => SortingBench(p, true), 80.4f, 105.4f, 90f, new Vector3(2.7f, 1.04f, 0.85f));
            WheelSet(66f, 101.4f, 6f);
            WheelSet(66f, 97.6f, -5f);
            Pallets(80.4f, 95.6f, 8f);
            Pallets(61f, 105.4f, -4f);
            Barrels(58.6f, 87f);
            Barrels(86.6f, 101.4f, false);
            TyrePile(68.8f, 86.6f, 2);
            SleeperPile(61.8f, 98.6f, 88f);
            WheelSet(84.4f, 98.6f, 84f);
            WheelSet(81.2f, 87.6f, 4f);
            Barrels(59f, 102.6f);
            Handcarts((77.8f, 90.6f, 28f));
            foreach (float x in new[] { 69.6f, 76.4f })
                for (int i = 0; i < 6; i++) Mark(_lane, x, 87f + i * 3.6f, 3f, 0.18f, 90f, 0.03f);
            for (int i = 0; i < 12; i++) Mark(_stain, Rand(59f, 88f), Rand(87f, 109f), Rand(1.4f, 2.8f), Rand(1.2f, 2.4f), Rand(0f, 360f), 0.028f);
            foreach (float x in new[] { 63f, 73f, 83f }) CableLantern(new Vector3(x, 3.4f, r.yMin + 0.3f), new Vector3(x, 3.4f, r.yMax - 0.3f), new Vector3(x, 3.7f, x == 73f ? 90f : 98f));
        }

        /// <summary>Axle with its two wheels, along X.</summary>
        private static void WheelSet(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, PadTop);
            k.Cyl(_dark, new Vector3(-0.85f, 0.42f, 0f), new Vector3(0.85f, 0.42f, 0f), 0.09f, -1f, 10);
            foreach (float s in new[] { -0.53f, 0.53f })
            {
                k.Cyl(_rust, new Vector3(s - 0.05f, 0.42f, 0f), new Vector3(s + 0.05f, 0.42f, 0f), 0.42f, -1f, 20);
                k.Cyl(_steel, new Vector3(s - 0.07f, 0.42f, 0f), new Vector3(s + 0.07f, 0.42f, 0f), 0.31f, -1f, 18);
                k.Cyl(_dark, new Vector3(s - 0.1f, 0.42f, 0f), new Vector3(s + 0.1f, 0.42f, 0f), 0.15f, -1f, 12);
                foreach (float e in new[] { -0.42f, 0.42f }) k.Box(_woodDark, new Vector3(s, 0.05f, e), new Vector3(0.24f, 0.12f, 0.16f), 0.02f);
            }
            Block(x, z, 1.8f, 0.85f, 0.9f, yaw);
        }

        /// <summary>Old sleepers in layers, 2.5 m long along X.</summary>
        private static void SleeperPile(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, PadTop);
            for (int layer = 0; layer < 5; layer++)
                for (int i = 0; i < 5; i++)
                    if (layer < 4 || i % 2 == 0) k.Box(_woodDark, new Vector3(Rand(-0.08f, 0.08f), 0.09f + layer * 0.18f, (i - 2) * 0.32f), new Vector3(2.5f, 0.16f, 0.27f), 0.02f, Quaternion.Euler(0f, Rand(-2f, 2f), 0f));
            Block(x, z, 2.6f, 0.95f, 1.7f, yaw);
        }

        private static void Handcarts(params (float x, float z, float yaw)[] spots)
        {
            foreach (var (x, z, yaw) in spots) Prop(Handcart, x, z, yaw, new Vector3(1.4f, 0.9f, 2.4f));
        }

        /// <summary>Tank on four legs that once filled the steam engines. Landmark of the north-east.</summary>
        private static void WaterTower(float x, float z)
        {
            const float half = 1.9f, high = 4.4f;
            PropKit k = Put(x, z, 0f, PadTop);
            foreach (float a in new[] { -half, half })
                foreach (float b in new[] { -half, half })
                {
                    k.Box(_wall, new Vector3(a, 0.14f, b), new Vector3(0.7f, 0.3f, 0.7f), 0.03f);
                    k.Box(_rust, new Vector3(a, 1.6f, b), new Vector3(0.24f, 3f, 0.24f), 0.02f);
                    Block(x + a, z + b, 0.5f, 3f, 0.5f);
                }
            k.Cyl(_dark, Vector3.zero, new Vector3(0f, 3f, 0f), 0.16f, -1f, 12);
            Block(x, z, 0.5f, 3f, 0.5f);
            var top = new PropKit().At(x, PadTop, z);
            foreach (float a in new[] { -half, half })
            {
                foreach (float b in new[] { -half, half }) top.Box(_rust, new Vector3(a, 3.7f, b), new Vector3(0.24f, 1.4f, 0.24f), 0.02f);
                top.Cyl(_rust, new Vector3(a, 3.1f, -half), new Vector3(a, 4.3f, half), 0.05f, -1f, 7);
                top.Cyl(_rust, new Vector3(-half, 3.1f, a), new Vector3(half, 4.3f, a), 0.05f, -1f, 7);
            }
            top.Box(_woodDark, new Vector3(0f, high, 0f), new Vector3(5f, 0.2f, 5f), 0.03f);
            top.Cyl(_teal, new Vector3(0f, high + 0.1f, 0f), new Vector3(0f, high + 2.3f, 0f), 2.2f, -1f, 28, 0.04f);
            foreach (float y in new[] { 0.4f, 1.2f, 2f }) top.Ring(_rust, new Vector3(0f, high + y, 0f), Vector3.up, 2.2f, 0.05f, 28);
            top.Cyl(_rustPaint, new Vector3(0f, high + 2.3f, 0f), new Vector3(0f, high + 3.2f, 0f), 2.35f, 0.2f, 28, 0.02f);
            top.Picture(_stencilPaw, new Vector3(0f, high + 1.3f, -2.22f), 1.4f, 1.4f);
            top.Tube(_dark, 0.12f, new Vector3(2.1f, high + 0.5f, 0f), new Vector3(3.2f, high + 0.4f, 0f), new Vector3(3.2f, high - 1.4f, 0f));
            Cover("WaterTower", top, new Vector3(x, high + 1.2f, z), new Vector3(5f, 5f, 5f));
        }
    }
}
#endif
