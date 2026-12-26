#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The power station in the north: a yard with room for a fight, the turbine hall behind it, coal and cooling towers
    // at the back, the transformers in the east.
    public static partial class BenSatBuilder
    {
        private const float PowerWest = -51.6f, PowerEast = 35.6f, PowerSouth = 60f, PowerGate = -8f, ControlWall = -8f;

        private static void GroundPower()
        {
            Yard(-52f, 36f, 58f, 137f);
        }

        private static void LootPower(Transform root)
        {
            Chest(root, "Hòm Súng Gian Tua-bin", -24f, 108.2f, "weapon", 3, Palette.GearOlive, true);
            Chest(root, "Tủ Linh Kiện Phòng Điều Khiển", 2.2f, 107.6f, "tech", 3, Palette.ArmorBlue);
            Chest(root, "Tủ Linh Kiện Gian Máy", -9.6f, 85.8f, "tech", 2, Palette.ArmorBlue);
            Chest(root, "Thùng Đồ Nghề Trạm Bơm", 32.4f, 132.8f, "garage", 3, Palette.PropGasRed);
            Chest(root, "Thùng Hàng Bãi Than", -49.4f, 134.6f, "general", 3, Palette.PropCrateWood);
            Find(root, "fuse", -38.4f, 104.6f, "garage");
            Find(root, "wire", 20f, 78f, "scrap", 0.2f, 0.9f);
            Find(root, "gunpowder", 5.6f, 68.6f, "weapon");
            Find(root, "energy_drink", -2.4f, 89.4f, "food");
            Find(root, "fuel_can", -44.6f, 88f, "garage");
            Find(root, "wrench", 22f, 115.6f, "garage");
            Find(root, "screw", -6f, 122f, "general");
        }

        private static void BuildPower()
        {
            BuildPowerFront();
            BuildPowerHall();
            BuildControlRoom();
            BuildPowerNorth();
            BuildTransformerYard();

            for (int i = 0; i < 26; i++) Mark(i % 3 == 0 ? _stain : i % 3 == 1 ? _wetPatch : _rustStain, Rand(-50f, 34f), i % 2 == 0 ? Rand(61f, 82f) : Rand(112f, 136f), Rand(1.6f, 3.6f), Rand(1.4f, 3f), Rand(0f, 360f), 0.003f + i % 5 * 0.001f);
            for (int i = 0; i < 24; i++) GrassTuft(i % 2 == 0 ? Rand(-51f, -44f) : Rand(10f, 35f), Rand(100f, 136f));
            foreach (var (x, z, a, b) in new[]
            {
                (-14.6f, 62f, -15.4f, 63.4f), (-34.4f, 62.6f, -33f, 63.8f), (-33.6f, 81.6f, -32f, 80.6f), (-9f, 81.8f, -10.2f, 80.6f), (-49.6f, 79.6f, -48.2f, 78.6f), (-49.8f, 103f, -48.4f, 103f), (-44f, 113f, -42.8f, 114.2f),
                (-30f, 121f, -29f, 122.4f), (-6f, 118f, -6f, 119.6f), (12f, 109f, 13.4f, 110f), (30f, 118f, 28.6f, 119f), (28f, 134.4f, 29.4f, 133.4f), (9f, 99.6f, 9f, 101f), (8.8f, 77f, 8.8f, 78.6f)
            }) Lamp(x, z, a, b);
        }

        // ------------------------------------------------------------------ fence, gate and the yard in front

        private static void BuildPowerFront()
        {
            TinFence(PowerWest, PowerGate - 5f, PowerSouth, true);
            TinFence(PowerGate + 5f, PowerEast, PowerSouth, true);
            TinFence(PowerSouth, 71.6f, PowerWest, false);
            TinFence(77.4f, 137.4f, PowerWest, false);
            TinFence(PowerSouth, 100.6f, PowerEast, false);
            TinFence(106.4f, 137.4f, PowerEast, false);
            foreach (var (x, z) in new[] { (PowerGate - 4.6f, PowerSouth), (PowerGate + 4.6f, PowerSouth), (PowerWest, 72f), (PowerWest, 77f), (PowerEast, 101f), (PowerEast, 106f) })
            {
                bool main = z == PowerSouth;
                float high = main ? 4.2f : 2.6f;
                PropKit p = Put(x, z);
                p.Box(_brick, new Vector3(0f, high * 0.5f, 0f), new Vector3(0.9f, high, 0.9f), 0.03f);
                p.Box(_wall, new Vector3(0f, 0.24f, 0f), new Vector3(1.06f, 0.48f, 1.06f), 0.03f);
                p.Box(_wall, new Vector3(0f, high + 0.06f, 0f), new Vector3(1.1f, 0.14f, 1.1f), 0.03f);
                p.Box(_hazard, new Vector3(0f, 1f, -0.46f), new Vector3(0.8f, 0.6f, 0.02f), 0f);
                if (!main) p.Ball(_bulb, new Vector3(0f, high + 0.26f, 0f), Vector3.one * 0.3f, 12);
                Block(x, z, 0.9f, high, 0.9f);
            }
            Put(PowerGate, PowerSouth).Box(_dark, new Vector3(0f, 4f, 0f), new Vector3(9.6f, 0.24f, 0.24f), 0.03f);
            Neon("Power", new Vector3(PowerGate, 4.8f, PowerSouth - 0.1f), 6.4f, 1.6f, 1.5f, 4f, Palette.ArmorBlue, 8f, 13f);
            WaySign(-16.4f, 58.9f, _noEntry);
            PropKit k = Put(-4.6f, 61.4f, -72f); // the wing of the gate that still hangs
            for (int i = 0; i < 9; i++) k.Box(_dark, new Vector3(-1.8f + i * 0.45f, 1.1f, 0f), new Vector3(0.06f, 2f, 0.06f), 0.01f);
            foreach (float y in new[] { 0.2f, 1.1f, 2.05f }) k.Box(_dark, new Vector3(0f, y, 0f), new Vector3(3.8f, 0.1f, 0.1f), 0.01f);
            k.Box(_hazard, new Vector3(0f, 1.5f, -0.05f), new Vector3(1.6f, 0.4f, 0.03f), 0f);
            Block(-4.6f, 61.4f, 3.8f, 2.1f, 0.3f, -72f);

            // Guards at the gate
            Prop(GuardBooth, 1f, 65f, 0f, new Vector3(4.2f, 2.8f, 4.2f), 1.4f);
            Barrier(-10.6f, 64f, 12f);
            Barrier(-6.4f, 66.4f, -8f);
            Sack(4.6f, 71f, 86f);
            Parked(8f, 63.6f, 88f, _black);

            // The open yard between x -32 and -12: only its rim holds something to hide behind
            foreach (var (x, z, yaw) in new[] { (-33.4f, 66f, 86f), (-30f, 81.4f, 4f), (-11.4f, 80.8f, -6f), (-24f, 62.4f, 3f) }) Barrier(x, z, yaw);
            foreach (var (x, z, yaw) in new[] { (-33.2f, 73.6f, 84f), (-10.4f, 73f, 95f), (-17.6f, 80.6f, 6f) }) Sack(x, z, yaw);
            PowerDrum(-29.4f, 63.6f, 25f, 0.95f);
            PowerDrum(-10.6f, 77.4f, 80f, 0.8f);
            PowerDrum(-32.6f, 78.4f, -20f, 1.05f);
            Pallets(-15.4f, 82f, 5f);
            Barrels(-34.6f, 69.6f);
            for (int i = 0; i < 4; i++) // where the lorries turned
            {
                Mark(_lane, -30f + i * 5.4f, 64.6f, 3.4f, 0.18f, 0f);
                Mark(_lane, -30f + i * 5.4f, 79.4f, 3.4f, 0.18f, 0f);
            }
            Mark(_stencilSlow, -8f, 69.6f, 3.4f, 2f, 0f);
            Mark(_stencilPaw, -22f, 72f, 5f, 5f, 0f, 0.002f);

            ParkedTruck(-41f, 65f, 88f);
            Box(-40.6f, 81.2f, 90f, _teal);
            Box(-46f, 67.8f, 2f, _olive);
            Pallets(-37.6f, 77f, -8f);
            TyrePile(-35.6f, 62f, 3);
            Prop(Forklift, -38f, 71.6f, 205f, new Vector3(1.5f, 2f, 3.2f));
            Bin(-48.8f, 81.4f, 90f, _green);
            Barrels(9.2f, 80.6f);
            Pallets(6.4f, 80.6f, 7f);
            Drinks(-26.6f, 83.1f, _sea);

            // Oil for the start, west of the hall
            foreach (float z in new[] { 91f, 97.6f })
            {
                Prop(StorageTank, -47.4f, z, 0f, new Vector3(2f, 2.4f, 5.4f));
                Put(-47.4f, z).Tube(_steel, 0.09f, new Vector3(0.9f, 1.4f, 0f), new Vector3(2f, 1.4f, 0f), new Vector3(2f, 2.7f, 0f), new Vector3(5.2f, 2.7f, 0f));
            }
            Barrels(-49.8f, 86.4f);
            PowerDrum(-48.6f, 107.4f, 60f, 0.9f);
            Pallets(-44f, 106.6f, 12f);
        }

        /// <summary>Wooden drum with what is left of a heavy cable, on its rims.</summary>
        private static void PowerDrum(float x, float z, float yaw, float r)
        {
            PropKit k = Put(x, z, yaw, PadTop);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_woodLight, new Vector3(s * 0.48f, r, 0f), new Vector3(s * 0.58f, r, 0f), r, -1f, 24);
                k.Ring(_dark, new Vector3(s * 0.53f, r, 0f), Vector3.right, r - 0.02f, 0.05f, 24);
                for (int i = 0; i < 3; i++) k.Box(_woodDark, new Vector3(s * 0.6f, r, 0f), new Vector3(0.03f, r * 1.84f, 0.14f), 0.01f, Quaternion.Euler(i * 60f, 0f, 0f));
                k.Cyl(_steel, new Vector3(s * 0.56f, r, 0f), new Vector3(s * 0.66f, r, 0f), 0.13f, -1f, 12);
            }
            for (int i = 0; i < 7; i++) k.Ring(_black, new Vector3(-0.39f + i * 0.13f, r, 0f), Vector3.right, r * 0.66f, 0.075f, 22);
            k.Cyl(_woodDark, new Vector3(-0.48f, r, 0f), new Vector3(0.48f, r, 0f), r * 0.6f, -1f, 18);
            k.Tube(_black, 0.06f, new Vector3(0.2f, r * 1.2f, -r * 0.6f), new Vector3(0.25f, 0.4f, -r * 0.95f), new Vector3(0.5f, 0.05f, -r - 0.4f), new Vector3(1.2f, 0.05f, -r - 0.3f));
            Block(x, z, 1.3f, r * 2f, r * 1.8f, yaw);
        }

        // ------------------------------------------------------------------ turbine hall

        private static void BuildPowerHall()
        {
            Rect r = BenSatLayout.Turbines;
            _piers = 20f;
            Hall(r, _brick, _yard, new[] { (-20f, 5f), (-2f, 2.4f) }, new[] { (-31f, 3f) }, new[] { (97f, 3.2f) }, new[] { (103f, 3f) });
            Run(false, ControlWall, r.yMin + 0.5f, r.yMax - 0.5f, _plaster, (92f, 2.4f), (105.6f, 2.4f));
            _piers = 4.6f;
            float face = r.yMin - 0.02f, back = r.yMax - 0.52f;
            foreach (var (x, pane) in new[] { (-38f, _winDark), (-32.4f, _winWarm), (-14.4f, _winDark), (-10f, _winWarm) }) Window(Put(x, face), new Vector3(0f, 2.1f, 0f), 3f, 1.3f, pane);
            AirConditioner(Put(-5.4f, face), new Vector3(0f, 2.7f, -0.35f));
            Window(Put(1.6f, face), new Vector3(0f, 1.9f, 0f), 2f, 1.3f, _winCat);
            Put(-24.4f, face).Picture(_posters[0], new Vector3(0f, 1.8f, -0.1f), 1f, 1.4f, Quaternion.Euler(0f, 0f, 2f));
            foreach (float x in new[] { -39f, -21f, -9.6f }) Window(Put(x, back), new Vector3(0f, 2.7f, 0f), 2f, 0.8f, x == -21f ? _winWarm : _winDark);

            PowerTurbine(-26f, 91.6f, 0f);
            PowerTurbine(-24f, 102f, 180f);
            foreach (float z in new[] { 91.6f, 102f }) // painted walkways around both sets
                foreach (float s in new[] { -1f, 1f })
                    for (int i = 0; i < 4; i++) Mark(_lane, -31.4f + i * 4f, z + s * 2.2f, 3.2f, 0.16f, 0f, 0.03f);
            for (int i = 0; i < 12; i++) Mark(_stain, Rand(-40f, -10f), Rand(86f, 108f), Rand(1.4f, 2.8f), Rand(1.2f, 2.4f), Rand(0f, 360f), 0.028f);

            // Travelling crane on the tops of the walls
            const float bridge = -17f;
            var top = new PropKit().At(bridge, 0f, r.center.y);
            foreach (float s in new[] { -0.7f, 0.7f }) top.Box(_amber, new Vector3(s, 3.95f, 0f), new Vector3(0.3f, 0.5f, r.height - 0.2f), 0.03f);
            foreach (float s in new[] { -1f, 1f })
            {
                top.Box(_dark, new Vector3(0f, 3.7f, s * (r.height * 0.5f - 0.3f)), new Vector3(2.6f, 0.36f, 0.5f), 0.04f);
                top.Box(_hazard, new Vector3(0f, 3.95f, s * (r.height * 0.5f + 0f)), new Vector3(1.7f, 0.36f, 0.02f), 0f);
            }
            top.Box(_red, new Vector3(0f, 4.4f, 3.4f), new Vector3(1.9f, 0.5f, 1.6f), 0.06f);
            top.Cyl(_dark, new Vector3(-0.5f, 4.75f, 3.4f), new Vector3(0.5f, 4.75f, 3.4f), 0.3f, -1f, 16);
            top.Cyl(_black, new Vector3(0f, 4.2f, 3.4f), new Vector3(0f, 2.9f, 3.4f), 0.03f, -1f, 6);
            top.Box(_amber, new Vector3(0f, 2.8f, 3.4f), new Vector3(0.36f, 0.4f, 0.3f), 0.05f);
            top.Ring(_steel, new Vector3(0f, 2.45f, 3.4f), Vector3.right, 0.17f, 0.045f, 14);
            Cover("Power_Crane", top, new Vector3(bridge, 4f, r.center.y), new Vector3(2.6f, 1.6f, r.height));

            // Workshop corner in the west
            Prop(k => GarageBench(k, 0), -37.6f, 108.6f, 0f, new Vector3(7f, 1.2f, 1.6f), 0.6f);
            Rack(-40.7f, 89.4f, 90f);
            Prop(p => SortingBench(p, false), -38.6f, 101.6f, 90f, new Vector3(2.7f, 1.04f, 0.85f));
            Barrels(-40.4f, 104.8f, false);
            TyrePile(-36.4f, 85.8f, 2);
            PropKit c = Put(-36.6f, 95.6f, 12f, PadTop); // blade wheel taken out of a turbine
            c.Box(_woodDark, new Vector3(0f, 0.1f, 0f), new Vector3(1.9f, 0.2f, 0.9f), 0.02f);
            PowerWheel(c, new Vector3(0f, 1.05f, 0f), 0.88f);
            Block(-36.6f, 95.6f, 1.9f, 1.9f, 0.9f, 12f);
            Cardboard(K(new Vector3(-11.6f, 0f, 88.8f)), new Vector3(-11.6f, PadTop, 88.6f), 0.8f, 18f);
            Pallets(-9.9f, 96f, 6f); // clear of the wet floor (BenSatLayout.Leak)
            PowerSwitchboard(-14f, back);
            foreach (var (x, z) in new[] { (-34f, 97f), (-13.6f, 95f), (-26f, 97f), (-31f, 87f) })
                CableLantern(new Vector3(x, 3.4f, r.yMin + 0.3f), new Vector3(x, 3.4f, r.yMax - 0.3f), new Vector3(x, 3.7f, z));
        }

        /// <summary>Turbine, coupling, generator and exciter on one foundation, 14 m along X.</summary>
        private static void PowerTurbine(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, PadTop);
            const float axis = 1.35f;
            Vector3 On(float at, float y = 0f, float side = 0f) => new Vector3(at, axis + y, side);
            k.Box(_wall, new Vector3(0f, 0.22f, 0f), new Vector3(14f, 0.44f, 3.2f), 0.04f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_hazard, new Vector3(0f, 0.3f, s * 1.605f), new Vector3(13.9f, 0.24f, 0.02f), 0f);
                k.Box(_hazard, new Vector3(s * 7.005f, 0.3f, 0f), new Vector3(0.02f, 0.24f, 3.1f), 0f);
            }
            // High pressure, then the wide low pressure casing
            k.Cyl(_teal, On(-6f), On(-3.6f), 0.78f, 0.92f, 26, 0.05f);
            k.Cyl(_teal, On(-3.3f), On(-1.7f), 0.95f, 1.3f, 28, 0.04f);
            k.Cyl(_teal, On(-1.7f), On(0f), 1.3f, -1f, 28, 0.04f);
            k.Cyl(_teal, On(0f), On(1.3f), 1.3f, 0.95f, 28, 0.04f);
            foreach (var (at, radius) in new[] { (-6f, 0.82f), (-4.8f, 0.9f), (-3.6f, 1f), (-3.3f, 1f), (-1.7f, 1.34f), (0f, 1.34f), (1.3f, 1f) })
            {
                k.Ring(_dark, On(at), Vector3.right, radius, 0.05f, 28);
                for (int i = 0; i < 12; i++) // bolts of the flanges
                {
                    float a = i * Mathf.PI / 6f;
                    k.Ball(_steel, On(at, Mathf.Cos(a) * (radius + 0.04f), Mathf.Sin(a) * (radius + 0.04f)), Vector3.one * 0.09f, 6);
                }
            }
            foreach (float s in new[] { -1f, 1f }) k.Box(_dark, On(-2.4f, 0f, s * 1.12f), new Vector3(7f, 0.12f, 0.16f), 0.02f); // split of the casing
            foreach (float at in new[] { -5.4f, -2.5f, 0.6f }) k.Box(_dark, new Vector3(at, 0.66f, 0f), new Vector3(0.5f, 0.6f, 2f), 0.04f);
            k.Cyl(_steel, On(1.2f), On(2.5f), 0.2f, -1f, 16);
            k.Cyl(_red, On(1.6f), On(2.1f), 0.44f, -1f, 20);
            // Generator
            k.Box(_green, On(4.1f, -0.1f), new Vector3(3f, 1.9f, 2.3f), 0.22f);
            for (int i = 0; i < 7; i++) k.Box(_green, On(2.95f + i * 0.38f, -0.06f), new Vector3(0.12f, 2f, 2.42f), 0.03f);
            k.Box(_steel, On(4.1f, 0.98f), new Vector3(2.4f, 0.26f, 1.3f), 0.05f);
            for (int i = 0; i < 5; i++) k.Box(_dark, On(3.2f + i * 0.45f, 1.12f), new Vector3(0.22f, 0.04f, 1.1f), 0.01f);
            k.Picture(_stencilPaw, On(4.1f, -0.1f, yaw == 0f ? -1.225f : 1.225f), 0.9f, 0.9f, yaw == 0f ? Quaternion.identity : Quaternion.Euler(0f, 180f, 0f));
            k.Cyl(_dark, On(5.6f), On(6.5f), 0.62f, 0.5f, 22, 0.04f);
            k.Cyl(_brass, On(6.5f), On(6.62f), 0.3f, -1f, 18);
            for (int i = -1; i <= 1; i++) k.Tube(_black, 0.07f, On(4.6f + i * 0.4f, 1f, 0.5f), On(4.6f + i * 0.4f, 1.35f, 0.9f), On(4.6f + i * 0.4f, 0.4f, 1.42f), On(4.6f + i * 0.4f, -1.2f, 1.42f));
            // Steam in and out, with hand wheels
            k.Tube(_rustPaint, 0.24f, On(-4.6f, 0.7f, 0f), On(-4.6f, 1.35f, 0.2f), On(-4.6f, 1.3f, 1.2f), On(-4.6f, -1f, 1.36f));
            k.Tube(_steel, 0.2f, On(-6f, 0.1f, 0f), On(-6.6f, 0.1f, 0f), On(-6.7f, 1f, 0f), On(-6.7f, 1f, -1.1f), On(-6.7f, -1.1f, -1.2f));
            k.Tube(_rustPaint, 0.18f, On(-0.8f, 1.2f, 0f), On(-0.8f, 1.62f, -0.2f), On(-2.8f, 1.6f, -0.3f), On(-3f, 0.8f, -0.3f));
            Valve(k, On(-4.6f, 1.66f, 0.6f), 0.28f);
            Valve(k, On(-6.7f, 1.3f, -0.5f), 0.24f);
            foreach (float s in new[] { -1f, 1f }) k.Ring(_steel, On(-4.6f, 1.33f, 0.7f + s * 0.22f), Vector3.forward, 0.27f, 0.035f, 16);
            // Gauges on a stand towards the camera
            float front = yaw == 0f ? -1.36f : 1.36f;
            Quaternion look = (yaw == 0f ? Quaternion.identity : Quaternion.Euler(0f, 180f, 0f)) * Quaternion.Euler(28f, 0f, 0f);
            k.Box(_cream, On(1.9f, -0.12f, front), new Vector3(1.7f, 0.72f, 0.12f), 0.03f, look);
            k.Box(_dark, On(1.9f, -0.66f, front * 0.98f), new Vector3(1.2f, 0.7f, 0.1f), 0.02f);
            for (int i = 0; i < 4; i++) PowerDial(k, On(1.9f, -0.12f, front) + look * new Vector3(-0.6f + i * 0.4f, 0.1f, -0.07f), look, 0.15f, i * 47f - 60f);
            for (int i = 0; i < 5; i++) k.Ball(i == 1 ? _tail : i == 3 ? _bulb : _bulbCool, On(1.9f, -0.12f, front) + look * new Vector3(-0.6f + i * 0.3f, -0.22f, -0.07f), Vector3.one * 0.08f, 7);
            Block(x, z, 14f, 2.8f, 3.2f, yaw);
        }

        /// <summary>Wheel full of blades, seen from the front.</summary>
        private static void PowerWheel(PropKit k, Vector3 c, float r)
        {
            k.Cyl(_dark, c + Vector3.back * 0.12f, c + Vector3.forward * 0.12f, r * 0.42f, -1f, 22);
            k.Cyl(_brass, c + Vector3.back * 0.18f, c + Vector3.forward * 0.18f, r * 0.14f, -1f, 14);
            for (int i = 0; i < 28; i++)
            {
                Quaternion q = Quaternion.Euler(0f, 0f, i * 360f / 28f);
                k.Box(_steel, c + q * new Vector3(0f, r * 0.7f, 0f), new Vector3(0.05f, r * 0.58f, 0.2f), 0.01f, q * Quaternion.Euler(0f, 32f, 0f));
            }
            k.Ring(_steel, c, Vector3.forward, r, 0.035f, 30);
        }

        private static void PowerDial(PropKit k, Vector3 p, Quaternion look, float r, float turn)
        {
            k.Cyl(_dark, p, p + look * Vector3.back * 0.03f, r, -1f, 18);
            k.Cyl(_ice, p + look * Vector3.back * 0.03f, p + look * Vector3.back * 0.036f, r * 0.84f, -1f, 18, 0f);
            Quaternion q = look * Quaternion.Euler(0f, 0f, turn);
            k.Box(_red, p + look * Vector3.back * 0.045f + q * new Vector3(0f, r * 0.3f, 0f), new Vector3(r * 0.12f, r * 0.8f, 0.008f), 0f, q);
        }

        /// <summary>The main breakers of the town: cabinets along a wall behind them. The red one in the middle is the main switch, its lever is made in BuildBreaker.</summary>
        private static void PowerSwitchboard(float x, float back)
        {
            PropKit k = Put(x, back - 0.4f, 0f, PadTop);
            for (int i = 0; i < 5; i++)
            {
                float a = (i - 2) * 1.3f;
                bool main = i == 2;
                k.Box(main ? _red : _sea, new Vector3(a, 1.2f, 0f), new Vector3(1.26f, 2.4f, 0.7f), 0.04f);
                k.Box(_dark, new Vector3(a, 0.08f, 0f), new Vector3(1.28f, 0.16f, 0.74f), 0.02f);
                if (main) continue;
                k.Box(_dark, new Vector3(a, 1.1f, -0.36f), new Vector3(1f, 1f, 0.03f), 0.01f);
                for (int b = 0; b < 6; b++) k.Box(b == i ? _tail : b % 2 == 0 ? _cream : _amber, new Vector3(a - 0.3f + b % 3 * 0.3f, 1.3f - b / 3 * 0.44f, -0.4f), new Vector3(0.12f, 0.26f, 0.08f), 0.02f);
                foreach (float s in new[] { -0.28f, 0.28f }) PowerDial(k, new Vector3(a + s, 1.96f, -0.35f), Quaternion.identity, 0.2f, a * 40f + s * 200f);
            }
            MainSwitchPanel(k);
            for (int i = 0; i < 6; i++) k.Tube(_black, 0.05f, new Vector3(-2.8f + i * 1.12f, 2.4f, 0.1f), new Vector3(-2.8f + i * 1.12f, 2.8f, 0.2f), new Vector3(-2.7f + i * 1.12f, 3.3f, 0.36f));
            Block(x, back - 0.4f, 6.6f, 2.4f, 0.8f);
            Mark(_zebra, x, back - 1.5f, 6.4f, 0.22f, 0f, 0.03f);
            PointLight("Switchboard", new Vector3(x, 2.6f, back - 2.4f), Palette.ArmorBlue, 5f, 7f);
        }

        // ------------------------------------------------------------------ control room

        private static void BuildControlRoom()
        {
            Rect r = BenSatLayout.Turbines;
            float back = r.yMax - 0.52f;
            Put(-2.1f, r.center.y).Box(_checker, new Vector3(0f, PadTop + 0.02f, 0f), new Vector3(11.2f, 0.03f, r.height - 1f), 0f);
            // The board of the whole net, on the wall
            PropKit k = Put(-3.6f, back);
            k.Box(_dark, new Vector3(0f, 2.05f, -0.05f), new Vector3(7f, 2.2f, 0.14f), 0.03f);
            k.Box(_mint, new Vector3(0f, 2.05f, -0.13f), new Vector3(6.8f, 2f, 0.03f), 0.01f);
            foreach (var (x0, y0, x1, y1) in new[] { (-3f, 2.7f, 3f, 2.7f), (-3f, 1.5f, 1.2f, 1.5f), (-2.2f, 1.5f, -2.2f, 2.7f), (-0.6f, 1.5f, -0.6f, 2.7f), (1.2f, 1.5f, 1.2f, 2.7f), (2.4f, 2f, 2.4f, 2.7f) })
                k.Box(x0 == x1 ? _amber : _red, new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, -0.155f), new Vector3(Mathf.Abs(x1 - x0) + 0.05f, Mathf.Abs(y1 - y0) + 0.05f, 0.02f), 0f);
            foreach (var (a, b, lit) in new[] { (-3f, 2.7f, _bulb), (-2.2f, 2.1f, _tail), (-0.6f, 2.1f, _bulbCool), (1.2f, 2.1f, _tail), (2.4f, 2f, _bulb), (3f, 2.7f, _bulbCool), (-3f, 1.5f, _bulbCool) }) k.Ball(lit, new Vector3(a, b, -0.17f), new Vector3(0.18f, 0.18f, 0.08f), 9);
            for (int i = 0; i < 3; i++) PowerDial(k, new Vector3(-1.4f + i * 1.7f, 2.4f, -0.15f), Quaternion.identity, 0.24f, i * 70f - 60f);

            foreach (float x in new[] { -5.2f, -1.6f }) PowerConsole(x, 100.6f);
            foreach (float x in new[] { -6.7f, -4.86f }) Prop(ServerRack, x, 95.6f, 0f, new Vector3(1.76f, 2.6f, 1.36f), 1.3f + PadTop);
            Prop(CommandDesk, 0.8f, 95f, 0f, new Vector3(3.6f, 1.16f, 1.6f), 0.58f);
            foreach (var (x, z) in new[] { (-5.2f, 98.8f), (-1.6f, 98.8f), (0.6f, 93.4f) }) PowerChair(x, z);
            // Where the shift rested
            _base = 0.02f;
            Rug(-1.8f, 88.2f, 4.2f, 2.8f, _fabricSage);
            _base = 0f;
            Sofa(K(new Vector3(-5.6f, 0f, 86f)), new Vector3(-5.6f, PadTop, 85.6f), 0f, 2.6f, _fabricRust, _fabricCream);
            Block(-5.6f, 85.6f, 2.6f, 0.9f, 1.2f);
            Desk(1.8f, 89.8f);
            Block(1.8f, 89.8f, 1.6f, 0.9f, 0.8f);
            Drinks(2.6f, 86.1f, _red);
            TreeBox(-6.6f, 89.2f);
            for (int i = 0; i < 9; i++) Paper(Rand(-7f, 3f), Rand(86f, 106f), 0.03f);
            PointLight("Screens", new Vector3(-3.4f, 2.2f, 98.6f), Palette.ArmorBlue, 6f, 9f);
            foreach (float z in new[] { 90f, 102.6f }) CableLantern(new Vector3(ControlWall + 0.2f, 3.4f, z), new Vector3(r.xMax - 0.2f, 3.4f, z), new Vector3(-2f, 3.6f, z));
        }

        /// <summary>Desk with a sloping top: screens, lamps and levers.</summary>
        private static void PowerConsole(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            Quaternion lean = Quaternion.Euler(24f, 0f, 0f);
            k.Box(_teal, new Vector3(0f, 0.42f, 0.1f), new Vector3(3.2f, 0.84f, 0.9f), 0.04f);
            k.Box(_cream, new Vector3(0f, 0.9f, -0.12f), new Vector3(3.3f, 0.1f, 1.2f), 0.03f, Quaternion.Euler(-12f, 0f, 0f));
            for (int i = 0; i < 14; i++)
            {
                var p = new Vector3(-1.44f + i * 0.222f, 0.94f, i % 2 == 0 ? -0.42f : -0.2f);
                if (i % 4 == 3) k.Cyl(_red, p, p + new Vector3(0f, 0.16f, -0.05f), 0.02f, 0.045f, 7);
                else k.Ball(i % 4 == 0 ? _tail : i % 4 == 1 ? _bulbCool : _bulb, p, Vector3.one * 0.09f, 7);
            }
            foreach (float s in new[] { -0.8f, 0.8f })
            {
                k.Box(_black, new Vector3(s, 1.3f, 0.34f), new Vector3(1.3f, 0.86f, 0.5f), 0.06f, lean);
                k.Picture(_screen, new Vector3(s, 1.3f, 0.34f) + lean * new Vector3(0f, 0f, -0.256f), 1.12f, 0.68f, lean);
            }
            Block(x, z, 3.3f, 1.5f, 1.3f);
        }

        private static void PowerChair(float x, float z)
        {
            PropKit k = Put(x, z, x * 37f, PadTop);
            k.Cyl(_dark, new Vector3(0f, 0.04f, 0f), new Vector3(0f, 0.48f, 0f), 0.05f, -1f, 8);
            for (int i = 0; i < 5; i++) k.Box(_dark, Quaternion.Euler(0f, i * 72f, 0f) * new Vector3(0f, 0.07f, 0.17f), new Vector3(0.07f, 0.06f, 0.36f), 0.01f, Quaternion.Euler(0f, i * 72f, 0f));
            k.Box(_fabricRust, new Vector3(0f, 0.52f, 0f), new Vector3(0.56f, 0.12f, 0.54f), 0.05f);
            k.Box(_fabricRust, new Vector3(0f, 0.92f, 0.26f), new Vector3(0.52f, 0.56f, 0.1f), 0.05f, Quaternion.Euler(8f, 0f, 0f));
            Block(x, z, 0.5f, 0.9f, 0.5f);
        }

        // ------------------------------------------------------------------ boiler, coal, chimney, cooling towers, pumps

        private static void BuildPowerNorth()
        {
            // Boiler against the back of the hall, its smoke goes to the chimney
            const float bx = -16.4f, bz = 113.6f;
            PropKit k = Put(bx, bz, 0f, PadTop);
            k.Box(_brick, new Vector3(0f, 1.2f, 0f), new Vector3(11f, 2.4f, 5f), 0.04f);
            k.Box(_wall, new Vector3(0f, 0.2f, 0f), new Vector3(11.2f, 0.4f, 5.2f), 0.03f);
            k.Box(_dark, new Vector3(0f, 2.44f, 0f), new Vector3(11.2f, 0.14f, 5.2f), 0.03f);
            Block(bx, bz, 11.1f, 2.6f, 5.1f);
            var top = new PropKit().At(bx, PadTop, bz);
            foreach (float z in new[] { -1.2f, 1.2f })
            {
                top.Cyl(_rustPaint, new Vector3(-5f, 3.4f, z), new Vector3(5f, 3.4f, z), 1.02f, -1f, 26, 0.12f);
                foreach (float a in new[] { -4f, -1.4f, 1.4f, 4f }) top.Ring(_dark, new Vector3(a, 3.4f, z), Vector3.right, 1.03f, 0.05f, 26);
            }
            top.Box(_tread, new Vector3(0f, 4.36f, 0f), new Vector3(9.6f, 0.05f, 0.8f), 0.01f);
            top.Tube(_steel, 0.2f, new Vector3(3f, 4.3f, 1.2f), new Vector3(3f, 5f, 1f), new Vector3(3f, 5f, -2f), new Vector3(3f, 3.4f, -3.4f));
            top.Tube(_steel, 0.2f, new Vector3(-2f, 4.3f, 1.2f), new Vector3(-2f, 5f, 1f), new Vector3(-2f, 5f, -2f), new Vector3(-2f, 3.4f, -3.4f));
            top.Box(_rust, new Vector3(-6.8f, 3.3f, 0.8f), new Vector3(3.8f, 1.1f, 1.4f), 0.04f); // smoke duct
            Valve(top, new Vector3(1.6f, 4.55f, 0f), 0.36f);
            Cover("Power_Boiler", top, new Vector3(bx - 1f, 3.9f, bz), new Vector3(13f, 2.6f, 5f));

            PowerChimney(-26.4f, 114.6f);
            PowerTower(-15f, 128f, 6.8f);
            PowerTower(3f, 128f, 6.8f);

            // Coal with its conveyor to the hall
            k = Put(-42.4f, 127f, 0f, PadTop);
            k.Lump(_soil, new Vector3(0f, 0.1f, 0f), new Vector3(10.4f, 4.2f, 8.6f), 3f, 0.05f, 18);
            for (int i = 0; i < 340; i++)
            {
                float a = i * 2.4f, t = Mathf.Sqrt(i / 340f), s = Rand(0.3f, 0.78f);
                k.Lump(i % 7 == 0 ? _dark : i % 3 == 0 ? _soil : _rubber, new Vector3(Mathf.Cos(a) * t * 5.7f, Mathf.Max(0.1f, 2.15f * Mathf.Sqrt(Mathf.Max(0f, 1f - t * t * 1.05f))), Mathf.Sin(a) * t * 4.8f), new Vector3(s * 1.3f, s, s), i, 0.22f, 5, Quaternion.Euler(0f, i * 67f, 0f));
            }
            foreach (float yaw in new[] { 0f, 45f, 90f, 135f }) Block(-42.4f, 127f, yaw == 0f ? 9.6f : 8f, 1.7f, 3.4f, yaw);
            Barrels(-34.6f, 131.6f);
            PowerConveyor(-38f, 122.4f, 110.2f);
            ParkedTruck(-45f, 116.4f, 86f);
            Barrier(-33.4f, 124f, 88f);
            Pallets(-31.6f, 134.6f, 6f);
            TyrePile(-24.8f, 135.4f, 3);
            Barrels(-49.8f, 121.4f);
            Sack(-29f, 129.4f, 82f);

            // Pumps for the cooling water
            foreach (var (x, z) in new[] { (17f, 129.6f), (24.4f, 130.6f) }) PowerTank(x, z, 2.6f, 3f);
            for (int i = 0; i < 4; i++) PowerPump(14f + i * 4.4f, 121f, i);
            k = Put(0f, 0f, 0f, PadTop);
            foreach (float z in new[] { 118.6f, 119f }) k.At(0f, PadTop, 0f).Tube(_sea, 0.14f, new Vector3(12.4f, 0.3f, z), new Vector3(29f, 0.3f, z));
            Block(20.7f, 118.8f, 16.8f, 0.42f, 0.7f);
            K(new Vector3(12f, 0f, 128f)).Tube(_sea, 0.24f, new Vector3(9.4f, 0.8f, 126f), new Vector3(10.4f, 0.8f, 126f), new Vector3(10.4f, 3.2f, 126f), new Vector3(14.4f, 3.2f, 127.6f));
            Block(10.2f, 126f, 1f, 2f, 0.6f);
            Prop(Transformer, 31.6f, 112.6f, 90f, new Vector3(3.5f, 2.9f, 2.7f), 1.42f);
            Pallets(12.6f, 134.4f, -8f);
            Barrels(33.6f, 126f);
            PowerDrum(20.6f, 111.4f, 15f, 0.9f);
            PowerDrum(23f, 112.4f, -40f, 0.7f);
            ParkedVan(14f, 106.4f, 86f, _olive);
            Barrier(29.6f, 108.4f, 80f);
            Bin(6.4f, 112.6f, 4f, _rustPaint);
            Pallets(-2.4f, 113.4f, 11f);
            Barrels(1.8f, 114f);
            ScrapHeap(-46.6f, 111.8f, 1.7f);
            Pallets(27f, 114.8f, 84f);
            Bike(5f, 107.6f, 4f, _red);
            Box(-37f, 135.6f, 90f, _rustPaint);
            Sack(9f, 117.4f, 80f);
            for (int i = 0; i < 6; i++) Mark(_lane, -29f + i * 6f, 118.8f, 3.4f, 0.18f, 0f);
            for (int i = 0; i < 5; i++) Mark(_lane, 8.4f, 88f + i * 5f, 3f, 0.18f, 90f);

            // Hot water from the boiler over to the pumps
            const float west = -10.6f, east = 12.4f, line = 116.4f;
            var pipes = new PropKit().At(0f, PadTop, line);
            foreach (float a in new[] { -0.3f, 0.3f })
            {
                pipes.Tube(a < 0f ? _rustPaint : _sea, 0.17f, new Vector3(west, 2f, a - 1f), new Vector3(west + 0.7f, 2f, a - 1f), new Vector3(west + 0.7f, 3.5f, a), new Vector3(east, 3.5f, a), new Vector3(east, 0.3f, a), new Vector3(east, 0.3f, 2.4f + a));
                for (int i = 0; i < 6; i++) pipes.Ring(_dark, new Vector3(-8f + i * 3.8f, 3.5f, a), Vector3.right, 0.19f, 0.03f, 14);
            }
            foreach (float x in new[] { -5.4f, 0.4f, 6.2f, 11.4f })
            {
                PropKit post = Put(x, line, 0f, PadTop);
                foreach (float a in new[] { -0.62f, 0.62f }) post.Cyl(_dark, new Vector3(0f, 0f, a), new Vector3(0f, 3.3f, a), 0.07f, -1f, 8);
                post.Box(_steel, new Vector3(0f, 3.24f, 0f), new Vector3(0.16f, 0.12f, 1.5f), 0.02f);
                post.Cyl(_dark, new Vector3(0f, 0.4f, -0.62f), new Vector3(0f, 3f, 0.62f), 0.03f, -1f, 6);
                Block(x, line, 0.2f, 3.3f, 1.4f);
            }
            Valve(pipes, new Vector3(3.2f, 3.86f, -0.3f), 0.26f);
            Cover("Power_Pipes", pipes, new Vector3((west + east) * 0.5f, 3.5f, line), new Vector3(east - west, 0.7f, 1.2f));
        }

        /// <summary>Thick and round, with red bands and an iron crown.</summary>
        private static void PowerChimney(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(_brick, new Vector3(0f, 1f, 0f), new Vector3(3.4f, 2f, 3.4f), 0.05f);
            k.Box(_wall, new Vector3(0f, 2.05f, 0f), new Vector3(3.7f, 0.2f, 3.7f), 0.04f);
            k.Box(_dark, new Vector3(0f, 0.7f, -1.72f), new Vector3(1.1f, 1.2f, 0.08f), 0.03f);
            Block(x, z, 3.5f, 3f, 3.5f);
            var top = new PropKit().At(x, PadTop, z);
            float Wide(float y) => 1.45f - (y - 2f) * 0.045f;
            foreach (var (from, to, mat) in new[] { (2.1f, 6f, _brick), (6f, 7.2f, _red), (7.2f, 8.4f, _cream), (8.4f, 9.6f, _red), (9.6f, 10.8f, _cream), (10.8f, 12f, _red) }) top.Cyl(mat, new Vector3(0f, from, 0f), new Vector3(0f, to, 0f), Wide(from), Wide(to), 26, 0f);
            foreach (float y in new[] { 3.4f, 4.8f, 6f, 8.4f, 10.8f }) top.Ring(_dark, new Vector3(0f, y, 0f), Vector3.up, Wide(y), 0.05f, 26);
            top.Hollow(_dark, new Vector3(0f, 12f, 0f), new Vector3(0f, 12.4f, 0f), Wide(12f) + 0.12f, 0.72f, 26);
            top.Cyl(_void, new Vector3(0f, 12f, 0f), new Vector3(0f, 12.03f, 0f), 0.74f, -1f, 20, 0f);
            for (int i = 0; i < 24; i++) top.Box(_steel, new Vector3(0f, 2.4f + i * 0.4f, -Wide(2.4f + i * 0.4f) - 0.1f), new Vector3(0.5f, 0.04f, 0.05f), 0f);
            Cover("Power_Chimney", top, new Vector3(x, 7f, z), new Vector3(2.8f, 10f, 2.8f));
            PointLight("Chimney", new Vector3(x, 9f, z - 3f), Palette.DangerCoral, 4f, 7f);
            Particles("ChimneySmoke", new Vector3(x, 12.4f, z), new Vector3(0.7f, 0.01f, 0.7f), 4f, 5f, 1.1f, new Vector2(0.9f, 1.5f), Fade(Palette.SmokeGray, 0.14f), 3f, 0.3f);
        }

        /// <summary>Cooling tower on slanting legs: narrow in the middle, open at the top.</summary>
        private static void PowerTower(float x, float z, float r)
        {
            const float foot = 1.5f, high = 8.6f;
            float Wide(float y) // waist at two thirds of the height
            {
                float t = (y - 6.2f) / 5f;
                return r * 0.66f * Mathf.Sqrt(1f + t * t * 1.12f);
            }
            PropKit k = Put(x, z, 0f, PadTop);
            k.Cyl(_wall, new Vector3(0f, 0f, 0f), new Vector3(0f, 0.34f, 0f), r + 0.1f, -1f, 40, 0.04f);
            k.Cyl(_pond, new Vector3(0f, 0.34f, 0f), new Vector3(0f, 0.36f, 0f), r - 0.3f, -1f, 36, 0f);
            for (int i = 0; i < 20; i++)
            {
                float a = i * Mathf.PI / 10f, b = a + Mathf.PI / 10f, w = Wide(foot) - 0.1f;
                Vector3 At(float turn, float y, float rad) => new Vector3(Mathf.Cos(turn) * rad, y, Mathf.Sin(turn) * rad);
                k.Cyl(_wall, At(a, 0.3f, r - 0.2f), At(b, foot + 0.1f, w), 0.13f, -1f, 7);
                k.Cyl(_wall, At(b, 0.3f, r - 0.2f), At(a, foot + 0.1f, w), 0.13f, -1f, 7);
            }
            foreach (float yaw in new[] { 0f, 45f, 90f, 135f }) Block(x, z, r * 1.86f, 4f, r * 0.78f, yaw);

            var top = new PropKit().At(x, PadTop, z);
            const int rings = 9;
            for (int i = 0; i < rings; i++)
            {
                float y0 = Mathf.Lerp(foot, high, i / (float)rings), y1 = Mathf.Lerp(foot, high, (i + 1f) / rings);
                top.Cyl(i == 7 ? _red : _plaster, new Vector3(0f, y0, 0f), new Vector3(0f, y1, 0f), Wide(y0), Wide(y1), 40, 0f);
                if (i % 2 == 0) top.Ring(_wall, new Vector3(0f, y0, 0f), Vector3.up, Wide(y0) - 0.02f, 0.07f, 40);
            }
            top.Cyl(_void, new Vector3(0f, high, 0f), new Vector3(0f, high + 0.02f, 0f), Wide(high) - 0.3f, -1f, 36, 0f);
            top.Hollow(_wall, new Vector3(0f, high - 0.02f, 0f), new Vector3(0f, high + 0.5f, 0f), Wide(high) + 0.1f, Wide(high) - 0.32f, 40);
            for (int i = 0; i < 16; i++) // way up
            {
                float y = foot + 0.4f + i * 0.42f;
                top.Box(_dark, new Vector3(1.6f, y, -Mathf.Sqrt(Wide(y) * Wide(y) - 2.56f) - 0.1f), new Vector3(0.6f, 0.05f, 0.06f), 0f);
            }
            float lean = Mathf.Atan2(Wide(3.4f) - Wide(5.4f), 2f) * Mathf.Rad2Deg;
            top.Picture(_stencilPaw, new Vector3(-0.9f, 4.5f, -Wide(4.5f) - 0.12f), 1.9f, 1.9f, Quaternion.Euler(lean, 0f, 0f));
            foreach (var (a, y) in new[] { (-1.1f, 6.4f), (-2f, 7f), (-0.6f, 7.2f) })
                top.Picture(_rustStain, new Vector3(Mathf.Cos(a) * (Wide(y) + 0.1f), y, Mathf.Sin(a) * (Wide(y) + 0.1f)), 1.1f, 1.7f, Quaternion.Euler(0f, -a * Mathf.Rad2Deg - 90f, 0f));
            Cover("Power_Tower", top, new Vector3(x, 5.2f, z), new Vector3(r * 1.7f, 7f, r * 1.7f));
            Particles("TowerSteam", new Vector3(x, high + 0.4f, z), new Vector3(r * 0.9f, 0.01f, r * 0.9f), 9f, 6f, 1f, new Vector2(2f, 3.4f), Fade(Palette.HeroCream, 0.2f), 2.4f, 0.3f);
        }

        private static void PowerConveyor(float x, float from, float to)
        {
            const float low = 0.8f, high = 3.9f;
            float run = from - to, len = Mathf.Sqrt(run * run + (high - low) * (high - low));
            Quaternion lean = Quaternion.Euler(Mathf.Atan2(high - low, run) * Mathf.Rad2Deg, 0f, 0f);
            var mid = new Vector3(x, (low + high) * 0.5f, (from + to) * 0.5f);
            var k = new PropKit().At(mid, lean);
            k.Box(_rubber, new Vector3(0f, 0.06f, 0f), new Vector3(1f, 0.08f, len), 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_amber, new Vector3(s * 0.6f, 0f, 0f), new Vector3(0.14f, 0.34f, len + 0.2f), 0.02f);
                k.Cyl(_dark, new Vector3(-0.6f, 0f, s * len * 0.5f), new Vector3(0.6f, 0f, s * len * 0.5f), 0.2f, -1f, 14);
            }
            for (int i = 0; i < 26; i++) k.Lump(i % 4 == 0 ? _dark : _soil, new Vector3(Rand(-0.3f, 0.3f), 0.18f, (i / 25f - 0.5f) * (len - 0.8f)), Vector3.one * Rand(0.2f, 0.42f), i, 0.2f, 6);
            Cover("Power_Conveyor", k, mid + Vector3.up * 0.2f, new Vector3(1.4f, high - low, run));
            BoxCollider belt = Solid(mid, new Vector3(1.4f, 0.4f, len), "Street_Solid");
            belt.transform.rotation = lean;
            foreach (float t in new[] { 0.32f, 0.62f, 0.9f })
            {
                float z = Mathf.Lerp(from, to, t), y = Mathf.Lerp(low, high, t) - 0.15f;
                PropKit p = Put(x, z, 0f, PadTop);
                foreach (float s in new[] { -1f, 1f })
                {
                    p.Cyl(_dark, new Vector3(s * 0.85f, 0f, 0f), new Vector3(s * 0.55f, y, 0f), 0.07f, -1f, 8);
                    p.Cyl(_dark, new Vector3(s * 0.8f, 0.3f, 0f), new Vector3(-s * 0.6f, y - 0.2f, 0f), 0.035f, -1f, 6);
                }
                Block(x, z, 1.8f, y, 0.2f);
            }
            PropKit h = Put(x, from + 0.6f, 0f, PadTop); // hopper at the foot
            foreach (float s in new[] { -1f, 1f })
            {
                h.Box(_rust, new Vector3(s * 0.95f, 0.8f, 0f), new Vector3(0.08f, 1.1f, 1.7f), 0.02f, Quaternion.Euler(0f, 0f, -s * 18f));
                h.Box(_rust, new Vector3(0f, 0.8f, s * 0.85f), new Vector3(1.7f, 1.1f, 0.08f), 0.02f, Quaternion.Euler(s * 14f, 0f, 0f));
            }
            Block(x, from + 0.6f, 2.2f, 1.3f, 1.9f);
        }

        private static void PowerTank(float x, float z, float r, float high)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Cyl(_wall, Vector3.zero, new Vector3(0f, 0.24f, 0f), r + 0.2f, -1f, 32);
            k.Cyl(_sea, new Vector3(0f, 0.2f, 0f), new Vector3(0f, high, 0f), r, -1f, 32, 0.06f);
            foreach (float y in new[] { 0.9f, 1.8f, 2.7f }) k.Ring(_dark, new Vector3(0f, y, 0f), Vector3.up, r, 0.04f, 32);
            k.Cyl(_steel, new Vector3(0f, high, 0f), new Vector3(0f, high + 0.3f, 0f), r + 0.06f, 0.5f, 32);
            k.Cyl(_dark, new Vector3(0f, high + 0.28f, 0f), new Vector3(0f, high + 0.44f, 0f), 0.44f, -1f, 18);
            foreach (float s in new[] { -0.25f, 0.25f }) k.Cyl(_steel, new Vector3(s, 0f, -r - 0.14f), new Vector3(s, high + 0.4f, -r - 0.14f), 0.03f, -1f, 6);
            for (int i = 0; i < 8; i++) k.Cyl(_steel, new Vector3(-0.25f, 0.4f + i * 0.36f, -r - 0.14f), new Vector3(0.25f, 0.4f + i * 0.36f, -r - 0.14f), 0.02f, -1f, 5);
            k.Picture(_rustStain, new Vector3(-0.8f, high + 0.2f, 0.9f), 1.8f, 1.5f, Quaternion.Euler(96f, 30f, 0f));
            foreach (float yaw in new[] { 0f, 45f, 90f, 135f }) Block(x, z, r * 1.86f, high, r * 0.78f, yaw);
        }

        private static void PowerPump(float x, float z, int i)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(_wall, new Vector3(0f, 0.14f, 0f), new Vector3(1.7f, 0.28f, 2.6f), 0.03f);
            k.Cyl(i % 2 == 0 ? _teal : _red, new Vector3(0f, 0.72f, 0.1f), new Vector3(0f, 0.72f, 1.2f), 0.4f, -1f, 20, 0.05f);
            for (int f = 0; f < 6; f++) k.Ring(_dark, new Vector3(0f, 0.72f, 0.22f + f * 0.17f), Vector3.forward, 0.41f, 0.02f, 18);
            k.Cyl(_steel, new Vector3(0f, 0.72f, -0.3f), new Vector3(0f, 0.72f, 0.1f), 0.12f, -1f, 12);
            k.Cyl(_sea, new Vector3(0f, 0.72f, -0.8f), new Vector3(0f, 0.72f, -0.3f), 0.52f, -1f, 22, 0.05f);
            k.Tube(_sea, 0.14f, new Vector3(0f, 0.72f, -0.8f), new Vector3(0f, 0.72f, -1.4f), new Vector3(0f, 0.3f, -2f));
            k.Tube(_sea, 0.14f, new Vector3(0f, 1.1f, -0.55f), new Vector3(0f, 1.5f, -0.55f), new Vector3(0f, 1.5f, 1.8f), new Vector3(0f, 0.1f, 1.9f));
            Valve(k, new Vector3(0f, 1.7f, 0.5f), 0.24f);
            Block(x, z, 1.7f, 1.6f, 3f);
        }

        // ------------------------------------------------------------------ transformers

        private static void BuildTransformerYard()
        {
            const float w = 11f, e = 33f, s = 66f, n = 98f;
            PowerFence(w, 20f, s, true);
            PowerFence(24f, e, s, true);
            PowerFence(w, 25f, n, true);
            PowerFence(29f, e, n, true);
            PowerFence(s, 83f, w, false);
            PowerFence(86.4f, n, w, false);
            PowerFence(s, n, e, false);
            Tiles(_ballast, w + 0.2f, e - 0.2f, s + 0.2f, n - 0.2f, PadTop + 0.012f, 0.05f);
            HangSign(_noEntry, 17f, 2.3f, s - 0.1f, 2.6f, 1.2f);

            foreach (float z in new[] { 72f, 80f, 90.6f })
            {
                PowerTransformer(16f, z);
                foreach (float a in new[] { -1f, 0f, 1f }) Wire(new Vector3(16f + a * 0.9f, 3.9f, z), new Vector3(24.4f, 5f, z + a * 1.1f), 0.35f);
            }
            // Busbars on two portals, breakers below them
            foreach (float z in new[] { 69f, 81.4f, 94f }) PowerPortal(24.4f, z);
            foreach (float a in new[] { -1.4f, 0f, 1.4f })
            {
                K(new Vector3(24.4f, 0f, 75f)).Cyl(_brass, new Vector3(24.4f + a, 5f, 68.6f), new Vector3(24.4f + a, 5f, 81.4f), 0.05f, -1f, 8);
                K(new Vector3(24.4f, 0f, 88f)).Cyl(_brass, new Vector3(24.4f + a, 5f, 81.4f), new Vector3(24.4f + a, 5f, 94.4f), 0.05f, -1f, 8);
            }
            foreach (var (x, z) in new[] { (29.6f, 71f), (29.6f, 77f), (29.6f, 85f), (29.6f, 91f) }) PowerBreaker(x, z);
            PowerDrum(20.4f, 95.4f, 70f, 0.8f);
            Barrels(13.4f, 85.2f + 1.4f, false);
            Prop(p => p.Box(_sea, new Vector3(0f, 0.9f, 0f), new Vector3(1.8f, 1.8f, 0.8f), 0.05f), 21f, 76f, 0f, new Vector3(1.8f, 1.8f, 0.8f));
            PropKit k = Put(21f, 75.58f);
            k.Box(_hazard, new Vector3(0f, 1.3f, 0f), new Vector3(1.2f, 0.4f, 0.03f), 0f);
            foreach (float a in new[] { -0.4f, 0.4f }) PowerDial(k, new Vector3(a, 0.7f, 0f), Quaternion.identity, 0.2f, a * 120f);
            foreach (float z in new[] { 76f, 90f }) PointLight("Transformers", new Vector3(19.6f, 3f, z), Palette.ArmorBlue, 6f, 9f);
            for (int i = 0; i < 18; i++) GrassTuft(Rand(12f, 32f), Rand(67f, 97f));

            // Away over the roofs
            PowerPylon(30.4f, 102f);
            foreach (float a in new[] { -1.4f, 0f, 1.4f }) Wire(new Vector3(24.4f + a, 5f, 94.4f), new Vector3(30.4f + a, 7.3f, 102f), 0.4f);
            foreach (float a in new[] { -1.4f, 1.4f }) Wire(new Vector3(30.4f + a, 7.3f, 102f), new Vector3(34f + a, 8.4f, 140f), 2.2f);
            for (int i = 0; i < 3; i++) Wire(new Vector3(15f + i, 3.8f, 90.6f), new Vector3(4f, 3.6f, 94f + i * 0.5f), 0.3f);
        }

        private static void PowerInsulator(PropKit k, Vector3 foot, float high, Material mat)
        {
            int n = Mathf.Max(3, Mathf.RoundToInt(high / 0.16f));
            for (int i = 0; i < n; i++) k.Cyl(mat, foot + Vector3.up * high * i / n, foot + Vector3.up * high * (i + 0.62f) / n, 0.19f - 0.05f * i / n, 0.1f, 12, 0f);
            k.Cyl(_brass, foot + Vector3.up * high * 0.9f, foot + Vector3.up * (high + 0.16f), 0.045f, -1f, 8);
        }

        private static void PowerTransformer(float x, float z)
        {
            Transformer(Put(x, z, 0f, 1.42f));
            PropKit k = Put(x, z);
            foreach (float a in new[] { -0.9f, 0f, 0.9f }) PowerInsulator(k, new Vector3(a, 2.8f, -0.3f), 0.95f, _rustPaint);
            Block(x, z, 3.6f, 2.9f, 2.8f);
            foreach (float s in new[] { -1f, 1f })
            {
                Mark(_lane, x, z + s * 1.75f, 4f, 0.16f, 0f, 0.02f);
                Mark(_lane, x + s * 2.1f, z, 3.4f, 0.16f, 90f, 0.02f);
            }
            Mark(_stain, x + 0.4f, z - 1.9f, 3f, 1.6f, 20f, 0.018f);
        }

        /// <summary>Two lattice posts with a beam, the bars hang on it.</summary>
        private static void PowerPortal(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            const float half = 2.3f, high = 5.8f;
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_wall, new Vector3(s * half, 0.14f, 0f), new Vector3(0.7f, 0.3f, 0.7f), 0.03f);
                foreach (float a in new[] { -0.16f, 0.16f }) k.Box(_steel, new Vector3(s * half + a, high * 0.5f, 0f), new Vector3(0.07f, high, 0.07f), 0.01f);
                for (int i = 0; i < 9; i++) k.Cyl(_steel, new Vector3(s * half - 0.16f, 0.4f + i * 0.6f, 0f), new Vector3(s * half + 0.16f, 1f + i * 0.6f, 0f), 0.02f, -1f, 5);
                Block(x + s * half, z, 0.5f, 3.4f, 0.4f);
            }
            foreach (float y in new[] { high - 0.32f, high }) k.Box(_steel, new Vector3(0f, y, 0f), new Vector3(half * 2f + 0.8f, 0.07f, 0.1f), 0.01f);
            for (int i = 0; i < 9; i++) k.Cyl(_steel, new Vector3(-half + i * half / 4.5f, high - 0.32f, 0f), new Vector3(-half + (i + 1) * half / 4.5f, high, 0f), 0.02f, -1f, 5);
            foreach (float a in new[] { -1.4f, 0f, 1.4f }) for (int i = 0; i < 3; i++) k.Cyl(_rustPaint, new Vector3(a, high - 0.4f - i * 0.12f, 0f), new Vector3(a, high - 0.48f - i * 0.12f, 0f), 0.06f, 0.15f, 12, 0f);
        }

        private static void PowerBreaker(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            foreach (float a in new[] { -0.9f, 0.9f }) k.Box(_dark, new Vector3(a, 0.55f, 0f), new Vector3(0.14f, 1.1f, 0.5f), 0.02f);
            k.Box(_steel, new Vector3(0f, 1.14f, 0f), new Vector3(2.4f, 0.14f, 0.7f), 0.02f);
            k.Box(_green, new Vector3(0f, 0.62f, 0f), new Vector3(1f, 0.8f, 0.5f), 0.04f);
            k.Box(_hazard, new Vector3(0f, 0.7f, -0.26f), new Vector3(0.7f, 0.3f, 0.02f), 0f);
            foreach (float a in new[] { -0.9f, 0f, 0.9f }) PowerInsulator(k, new Vector3(a, 1.2f, 0f), 1.3f, _rustPaint);
            foreach (float a in new[] { -1f, 0f, 1f }) Wire(new Vector3(x + a * 0.9f, 2.6f, z), new Vector3(24.4f + a * 1.4f, 5f, z), 0.2f);
            Block(x, z, 2.4f, 2.4f, 0.8f);
        }

        private static void PowerPylon(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            const float high = 8.6f;
            Vector3 Leg(int i, float y)
            {
                float wide = Mathf.Lerp(1.15f, 0.22f, y / high);
                return new Vector3((i == 0 || i == 3 ? -1f : 1f) * wide, y, (i < 2 ? -1f : 1f) * wide);
            }
            for (int i = 0; i < 4; i++)
            {
                k.Cyl(_steel, Leg(i, 0f), Leg(i, high), 0.06f, -1f, 6);
                k.Box(_wall, Leg(i, 0.1f), new Vector3(0.6f, 0.3f, 0.6f), 0.03f);
                for (int l = 0; l < 7; l++)
                {
                    float y = l * high / 7f, up = (l + 1) * high / 7f;
                    k.Cyl(_steel, Leg(i, y), Leg((i + 1) % 4, up), 0.028f, -1f, 5);
                    k.Cyl(_steel, Leg((i + 1) % 4, y), Leg(i, up), 0.028f, -1f, 5);
                }
            }
            foreach (float y in new[] { 7.5f, 8.3f }) k.Box(_steel, new Vector3(0f, y, 0f), new Vector3(3.8f, 0.1f, 0.14f), 0.01f);
            foreach (float a in new[] { -1.4f, 0f, 1.4f }) for (int i = 0; i < 2; i++) k.Cyl(_rustPaint, new Vector3(a, 7.4f - i * 0.1f, 0f), new Vector3(a, 7.33f - i * 0.1f, 0f), 0.05f, 0.13f, 10, 0f);
            k.Ball(_tail, new Vector3(0f, high + 0.1f, 0f), Vector3.one * 0.26f, 10);
            k.Box(_hazard, new Vector3(0f, 1.5f, -1.02f), new Vector3(0.9f, 0.5f, 0.03f), 0f);
            Block(x, z, 2.4f, 3f, 2.4f);
        }

        /// <summary>Fence of steel bars one can look through, between two points along X or Z.</summary>
        private static void PowerFence(float from, float to, float line, bool alongX)
        {
            float len = to - from;
            int parts = Mathf.Max(1, Mathf.RoundToInt(len / 2.6f));
            float w = len / parts;
            for (int i = 0; i < parts; i++)
            {
                float at = from + (i + 0.5f) * w;
                PropKit k = alongX ? Put(at, line, 0f, PadTop) : Put(line, at, 90f, PadTop);
                k.Box(_dark, new Vector3(-w * 0.5f, 1f, 0f), new Vector3(0.1f, 2f, 0.1f), 0.02f);
                if (i == parts - 1) k.Box(_dark, new Vector3(w * 0.5f, 1f, 0f), new Vector3(0.1f, 2f, 0.1f), 0.02f);
                foreach (float y in new[] { 0.2f, 1.8f }) k.Box(_steel, new Vector3(0f, y, 0f), new Vector3(w, 0.06f, 0.05f), 0.01f);
                for (int b = 1; b < 9; b++) k.Cyl(_steel, new Vector3(-w * 0.5f + b * w / 9f, 0.1f, 0f), new Vector3(-w * 0.5f + b * w / 9f, 1.96f, 0f), 0.02f, -1f, 4, 0f);
                if (i % 3 == 1) k.Box(_hazard, new Vector3(0f, 1.3f, -0.05f), new Vector3(0.8f, 0.4f, 0.03f), 0f);
            }
            float mid = (from + to) * 0.5f;
            Block(alongX ? mid : line, alongX ? line : mid, len, 1.95f, 0.16f, alongX ? 0f : 90f);
        }
    }
}
#endif
