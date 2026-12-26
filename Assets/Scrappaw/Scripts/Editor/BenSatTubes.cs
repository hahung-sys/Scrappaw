#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // Tube houses and the alleys between them.
    public static partial class BenSatBuilder
    {
        private const float TubeInner = 2.6f;   // height of the walls inside; low, or they would hide the rooms behind them
        private const float TubeMid = 5.9f;     // from the front of a house to the wall behind its front room
        private const float TubeHole = 17.2f;   // where the wall between the two neighbours is broken

        private static void GroundTubes()
        {
            Pad(-134f, -68f, -7f, 42f, _paving);
            // Poured concrete down the two alleys
            Tiles(_yard, -133.6f, -68.4f, 7.4f, 13.6f, PadTop + 0.012f, 0.05f);
            Tiles(_yard, -133.6f, -68.4f, 26.4f, 30.6f, PadTop + 0.012f, 0.05f);
            foreach (var (x, z) in new[] { (-118.5f, 11f), (-92.6f, 11.4f), (-76.4f, 28.4f), (-111.2f, 28.6f) }) DrainGrate(x, z);
        }

        private static void LootTubes(Transform root)
        {
            Chest(root, "Tủ Áo Nhà Cô Ba", -106.1f, 24.1f, "motel", 3, Palette.PropCrateWood);
            Chest(root, "Chạn Bếp Nhà Ống", -125.4f, 17.2f, "food", 3, Palette.PropAwningSage);
            Chest(root, "Tủ Thuốc Bà Tám", -95.3f, 34.2f, "meds", 3, Palette.HeroCream);
            Chest(root, "Thùng Đồ Dọn Nhà", -120.4f, 29.1f, "general", 3, Palette.PropCrateWood);
            Find(root, "fish_can", -113.4f, 2.4f, "food");
            Find(root, "bandage", -98.4f, 16.6f, "meds");
            Find(root, "old_watch", -106f, 17.4f, "motel");
            Find(root, "cloth", -118.4f, 3f, "general");
            Find(root, "tape", -88.3f, 34f, "general");
        }

        private static void BuildTubes()
        {
            // Three rows, all low, so that the alley behind each of them stays in view
            LowRow(-132f, -120.5f, 1f, 12f);
            LowRow(-109.4f, -99.5f, 1f, 12f);
            LowRow(-95.5f, -82.5f, 1f, 12f);
            LowRow(-78.5f, -69f, 1f, 12f);
            LowRow(-121f, -108.1f, 20f, 12f);
            LowRow(-90.9f, -78f, 20f, 12f);
            LowRow(-74.5f, -69f, 20f, 12f);
            LowRow(-132f, -113f, 36.5f, 11f);
            LowRow(-109.5f, -97.1f, 36.5f, 11f);
            LowRow(-74.5f, -69f, 36.5f, 11f);

            TubeHouse(BenSatLayout.TubeFront, _sea, _checker, 1f, 0, true, true);
            TubeHouse(BenSatLayout.TubeWest, _ochre, _tile, 1f, 1, true, true);
            TubeHouse(BenSatLayout.TubeMiddle, _rose, _checker, -1f, 2, true, false, 1);
            TubeHouse(BenSatLayout.TubeBroken, _mint, _tile, 1f, 3, false, true, -1);
            TubeHouse(BenSatLayout.TubeNorth, _plaster, _woodFloor, -1f, 1, true, true);

            BuildTubeStreet();
            BuildTubeAlleys();
        }

        // ------------------------------------------------------------------ houses one can enter

        /// <summary>Front room, kitchen and bedroom without a roof. The door and the kitchen lie on the side of -s.</summary>
        /// <param name="kind">0 sofa, 1 room for a crate, 2 crate in the bedroom, 3 looted.</param>
        /// <param name="hole">1: the east wall is broken through; -1: the west wall belongs to the neighbour.</param>
        private static void TubeHouse(Rect r, Material body, Material floor, float s, int kind, bool front, bool back, int hole = 0)
        {
            float c = r.center.x, z0 = r.yMin, z1 = r.yMax, mid = z0 + TubeMid, door = c - 1.5f * s, left = hole < 0 ? r.xMin + 0.4f : r.xMin;
            var none = new (float, float)[0];
            _piers = 20f;
            Put(c, r.center.y).Box(floor, new Vector3(0f, PadTop + 0.008f, 0f), new Vector3(r.width - 0.4f, 0.03f, r.height - 0.4f), 0f);
            Run(true, z0 + 0.25f, left, r.xMax, body, front ? new[] { (door, 2.2f) } : none);
            Run(true, z1 - 0.25f, left, r.xMax, body, back ? new[] { (c - 1.4f * s, 1.9f) } : none);
            if (hole >= 0) Run(false, r.xMin + 0.25f, z0 + 0.5f, z1 - 0.5f, body);
            if (hole <= 0) Run(false, r.xMax - 0.25f, z0 + 0.5f, z1 - 0.5f, body);
            else
            {
                Run(false, r.xMax - 0.25f, z0 + 0.5f, TubeHole - 1.2f, body);
                Run(false, r.xMax - 0.25f, TubeHole + 1.2f, z1 - 0.5f, body);
                PropKit torn = Put(r.xMax - 0.25f, TubeHole, 90f, PadTop);
                BrokenEdges(torn, 2.4f, 3.4f, 0.5f);
                Rubble(torn, 2.2f, 2.6f, 26);
            }

            // Wall behind the front room, wall between kitchen and bedroom
            float west = left + (hole < 0 ? 0f : 0.5f), east = r.xMax - 0.5f, gapA = c - 1.5f * s - 0.95f, gapB = gapA + 1.9f, split = c + 0.1f * s;
            MotelWall(west, gapA, mid - 0.13f, mid + 0.13f, TubeInner, _plaster, 20f);
            MotelWall(gapB, east, mid - 0.13f, mid + 0.13f, TubeInner, _plaster, 20f);
            MotelWall(split - 0.13f, split + 0.13f, mid + 2.1f, z1 - 0.5f, TubeInner, _plaster, 20f);
            foreach (float x in new[] { gapA, gapB }) Put(x, mid).Box(_woodDark, new Vector3(0f, 1.3f, 0f), new Vector3(0.14f, 2.6f, 0.38f), 0.02f);
            Put(split, mid + 2.1f).Box(_woodDark, new Vector3(0f, 1.3f, 0f), new Vector3(0.38f, 2.6f, 0.14f), 0.02f);

            // Street side
            float face = z0 - 0.02f, inside = z1 - 0.52f;
            if (front)
            {
                Window(Put(c + 1.6f * s, face), new Vector3(0f, 1.75f, 0f), 1.9f, 1.4f, kind == 1 ? _winCat : _winWarm);
                Awning(c + 1.6f * s, face, 2.5f, kind % 2 == 0 ? _fabricRust : _fabricSage);
                PropKit k = Put(door + 1.35f * s, z0 - 0.3f);   // lantern beside the door
                k.Cyl(_dark, new Vector3(0f, 3.3f, 0.3f), new Vector3(0f, 3.3f, -0.12f), 0.03f, -1f, 6);
                PaperLantern(k, new Vector3(0f, 2.75f, -0.1f), 0.24f);
            }
            else FrontWall(c, face, 6.4f, 1);
            Window(Put(c + 1.6f * s, inside), new Vector3(0f, 1.95f, 0f), 1.3f, 1.2f, _winDark);

            // Front room
            TubeAltar(c + 1.55f * s, mid - 0.46f);
            Rug(c + 0.9f * s, z0 + 3.1f, 2.6f, 2f, kind % 2 == 0 ? _fabricRust : _fabricBlue);
            if (kind == 0)
            {
                var seat = new Vector3(c + 2.4f * s, PadTop, z0 + 2.7f);
                Sofa(K(seat), seat, -90f * s, 2.3f, _fabricSage, _fabricCream);
                Block(seat.x, seat.z, 1.15f, 0.95f, 2.3f);
                TubeTable(c + 0.95f * s, z0 + 2.7f);
            }
            if (kind == 3) // somebody was here before: overturned things, boxes, papers
            {
                Luggage(c + 2f * s, z0 + 1.7f, 40f);
                var box = new Vector3(c + 2.3f * s, PadTop, z0 + 3.4f);
                Cardboard(K(box), box, 0.8f, 24f);
                Block(box.x, box.z, 0.9f, 0.5f, 0.9f);
                TubeStool(Put(c + 0.4f * s, z0 + 1.6f, 30f, PadTop + 0.18f), Quaternion.Euler(90f, 0f, 0f), _red);
            }
            for (int i = 0; i < 5; i++) Paper(Rand(c - 2.4f, c + 2.4f), Rand(z0 + 1f, z1 - 1f), 0.03f);

            // Kitchen along the outer wall, then the bedroom
            TubeKitchen(c - 2.62f * s, z1 - 2.5f, 90f * s);
            if (kind == 2)
            {
                PropKit m = Put(c + 1.6f * s, mid + 1.4f, 78f, PadTop); // a mattress on the floor
                m.Box(_fabricCream, new Vector3(0f, 0.1f, 0f), new Vector3(1.1f, 0.18f, 2.1f), 0.07f);
                m.Box(_fabricBlue, new Vector3(0.1f, 0.2f, 0.3f), new Vector3(1.05f, 0.1f, 1.2f), 0.045f, Quaternion.Euler(0f, 12f, 0f));
            }
            else
            {
                var bed = new Vector3(c + 2.05f * s, PadTop, z1 - 2f);
                Bed(K(bed), bed, kind == 1 ? _fabricRust : _fabricBlue);
                Block(bed.x, bed.z, 1.8f, 0.8f, 2.9f);
            }
            PointLight("TubeLamp", new Vector3(c + 0.6f * s, 2.5f, mid + 2.2f), Palette.LanternAmber, 6f, 8f);
        }

        /// <summary>Red and gold house altar with a portrait, candles, incense and fruit.</summary>
        private static void TubeAltar(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(_woodDark, new Vector3(0f, 0.52f, 0f), new Vector3(1.9f, 1.02f, 0.56f), 0.03f);
            for (int i = 0; i < 4; i++) k.Box(i % 2 == 0 ? _red : _woodLight, new Vector3(-0.66f + i * 0.44f, 0.54f, -0.29f), new Vector3(0.4f, 0.8f, 0.04f), 0.015f);
            k.Box(_brass, new Vector3(0f, 1.06f, 0f), new Vector3(2f, 0.07f, 0.64f), 0.02f);
            k.Box(_red, new Vector3(0f, 1.105f, 0f), new Vector3(1.2f, 0.02f, 0.6f), 0.005f);
            // The portrait of a cat
            Quaternion lean = Quaternion.Euler(14f, 0f, 0f);
            Vector3 p = new Vector3(0f, 1.52f, 0.14f);
            k.Box(_brass, p, new Vector3(0.66f, 0.8f, 0.06f), 0.02f, lean);
            k.Box(_cream, p + lean * new Vector3(0f, 0f, -0.035f), new Vector3(0.54f, 0.68f, 0.02f), 0.005f, lean);
            k.Ball(_dark, p + lean * new Vector3(0f, -0.05f, -0.04f), new Vector3(0.36f, 0.32f, 0.05f), 12);
            k.Ball(_dark, p + lean * new Vector3(0f, -0.3f, -0.04f), new Vector3(0.44f, 0.2f, 0.05f), 10);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_dark, p + lean * new Vector3(s * 0.12f, 0.12f, -0.045f), new Vector3(0.11f, 0.11f, 0.03f), 0.01f, lean * Quaternion.Euler(0f, 0f, 45f));
                k.Cyl(_brass, new Vector3(s * 0.52f, 1.1f, -0.02f), new Vector3(s * 0.52f, 1.2f, -0.02f), 0.09f, 0.05f, 10);
                k.Cyl(_red, new Vector3(s * 0.52f, 1.2f, -0.02f), new Vector3(s * 0.52f, 1.46f, -0.02f), 0.045f, -1f, 8);
                k.Ball(_bulb, new Vector3(s * 0.52f, 1.52f, -0.02f), new Vector3(0.07f, 0.12f, 0.07f), 7);
                PaperLantern(k, new Vector3(s * 0.8f, 1.38f, 0.06f), 0.15f);
            }
            k.Cyl(_brass, new Vector3(0f, 1.11f, -0.16f), new Vector3(0f, 1.24f, -0.16f), 0.08f, 0.12f, 12);
            for (int i = -1; i <= 1; i++) k.Cyl(_rust, new Vector3(i * 0.03f, 1.22f, -0.16f), new Vector3(i * 0.06f, 1.46f, -0.16f), 0.008f, -1f, 4);
            for (int i = 0; i < 4; i++) k.Ball(i == 3 ? _leafWarm : _amber, new Vector3(0.24f + i % 3 * 0.1f, i == 3 ? 1.26f : 1.16f, -0.18f), Vector3.one * 0.12f, 7);
            Block(x, z, 2f, 1.1f, 0.6f);
            PointLight("TubeAltar", new Vector3(x, 1.9f, z - 0.7f), Palette.DangerCoral, 4.5f, 6f);
        }

        /// <summary>Tiled worktop with a stove, a basin and a rice cooker, 2.6 m along local X. Its back is at +Z.</summary>
        private static void TubeKitchen(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, -yaw, PadTop);
            k.Box(_plaster, new Vector3(0f, 0.42f, 0f), new Vector3(2.6f, 0.84f, 0.66f), 0.02f);
            for (int i = 0; i < 4; i++) k.Box(i % 2 == 0 ? _teal : _woodLight, new Vector3(-0.96f + i * 0.64f, 0.42f, -0.34f), new Vector3(0.58f, 0.66f, 0.04f), 0.015f);
            k.Box(_tile, new Vector3(0f, 0.88f, 0f), new Vector3(2.7f, 0.08f, 0.74f), 0.015f);
            k.Box(_black, new Vector3(-0.7f, 0.96f, 0f), new Vector3(0.9f, 0.1f, 0.5f), 0.02f);
            foreach (float s in new[] { -0.92f, -0.48f }) k.Ring(_flame, new Vector3(s, 1.02f, 0f), Vector3.up, 0.12f, 0.016f, 12);
            k.Cyl(_steel, new Vector3(-0.92f, 1.03f, 0f), new Vector3(-0.92f, 1.28f, 0f), 0.18f, -1f, 14);
            k.Cyl(_black, new Vector3(-0.48f, 1.03f, 0f), new Vector3(-0.48f, 1.13f, 0f), 0.1f, 0.22f, 14);
            k.Box(_winDark, new Vector3(0.32f, 0.91f, 0f), new Vector3(0.62f, 0.05f, 0.44f), 0.02f);
            k.Tube(_steel, 0.022f, new Vector3(0.32f, 0.92f, 0.28f), new Vector3(0.32f, 1.22f, 0.28f), new Vector3(0.32f, 1.2f, 0.06f));
            k.Cyl(_cream, new Vector3(0.96f, 0.92f, 0f), new Vector3(0.96f, 1.16f, 0f), 0.19f, -1f, 14, 0.04f);
            k.Ball(_red, new Vector3(0.96f, 1.2f, 0f), Vector3.one * 0.07f, 6);
            Block(x, z, 2.7f, 0.95f, 0.74f, -yaw);
        }

        /// <summary>Plastic stool; its middle is the origin.</summary>
        private static void TubeStool(PropKit k, Quaternion q, Material paint)
        {
            k.Box(paint, q * new Vector3(0f, 0.19f, 0f), new Vector3(0.36f, 0.05f, 0.36f), 0.02f, q);
            foreach (float a in new[] { -1f, 1f }) foreach (float b in new[] { -1f, 1f }) k.Box(paint, q * new Vector3(a * 0.15f, -0.01f, b * 0.15f), new Vector3(0.05f, 0.38f, 0.05f), 0.01f, q);
        }

        /// <summary>Low folding table with a teapot and stools around it.</summary>
        private static void TubeTable(float x, float z, bool stools = false)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(_steel, new Vector3(0f, 0.52f, 0f), new Vector3(1f, 0.05f, 0.8f), 0.015f);
            foreach (float a in new[] { -1f, 1f }) foreach (float b in new[] { -1f, 1f }) k.Cyl(_dark, new Vector3(a * 0.42f, 0f, b * 0.32f), new Vector3(a * 0.42f, 0.5f, b * 0.32f), 0.02f, -1f, 6);
            k.Ball(_ice, new Vector3(0.1f, 0.64f, 0.06f), new Vector3(0.22f, 0.18f, 0.22f), 10);
            k.Cyl(_ice, new Vector3(0.18f, 0.63f, 0.06f), new Vector3(0.3f, 0.7f, 0.06f), 0.025f, 0.015f, 6);
            foreach (var (a, b) in new[] { (-0.24f, 0.14f), (-0.1f, -0.2f), (0.32f, -0.18f) }) k.Cyl(_sea, new Vector3(a, 0.55f, b), new Vector3(a, 0.62f, b), 0.05f, 0.065f, 9);
            Block(x, z, 1f, 0.6f, 0.8f);
            if (!stools) return;
            foreach (var (a, b, paint) in new[] { (-0.85f, 0.1f, _red), (0.85f, -0.1f, _sea), (0.1f, 0.75f, _red) }) TubeStool(Put(x + a, z + b, a * 40f, PadTop + 0.2f), Quaternion.identity, paint);
        }

        // ------------------------------------------------------------------ in front of the houses and between them

        private static void BuildTubeStreet()
        {
            foreach (float x in new[] { -130.6f, -122f, -108.4f, -101f, -88.4f, -84f, -70.6f }) Pot(x, -5.6f);
            Bike(-126.4f, -5.9f, 84f, _red);
            Bike(-104.6f, -5.9f, 94f, _teal);
            Bike(-91.4f, -5.9f, 88f, _amber);
            Bench(-75f, -5.7f, 0f);
            TubeWash(-120.5f, -116.5f, 3f);
            TubeWash(-99.5f, -95.5f, 1.2f);
            TubeWash(-82.5f, -78.5f, 4f);
        }

        private static void BuildTubeAlleys()
        {
            // First alley: poles with their tangle of cables, lanterns from roof to roof
            Vector3? prev = null;
            foreach (float x in new[] { -120.3f, -93.6f, -73.6f })
            {
                PowerPole(x, x == -93.6f ? 7.7f : 13.4f, 1f, 90f);
                var at = new Vector3(x, 0f, x == -93.6f ? 7.7f : 13.4f);
                if (prev.HasValue) PowerWires(prev.Value, 90f, at, 90f);
                prev = at;
            }
            TubeLanterns(new Vector3(-129f, 3.9f, 7f), new Vector3(-124.4f, 3.6f, 14f));
            TubeLanterns(new Vector3(-117.6f, 3.9f, 14f), new Vector3(-108f, 3.8f, 7f));
            TubeLanterns(new Vector3(-105.6f, 3.8f, 7f), new Vector3(-100.6f, 3.6f, 14f));
            TubeLanterns(new Vector3(-88f, 3.8f, 14f), new Vector3(-80.4f, 3.8f, 7f));
            TubeLanterns(new Vector3(-104f, 3.8f, 26f), new Vector3(-99f, 3.8f, 31f));
            TubeLanterns(new Vector3(-126f, 3.8f, 26f), new Vector3(-117f, 3.8f, 31f));
            foreach (var (x, z0, z1) in new[] { (-122.4f, 7f, 14f), (-97f, 7f, 14f), (-76.4f, 7f, 14f), (-112f, 26f, 31f), (-88.6f, 26f, 31f) })
            {
                Wire(new Vector3(x, 4f, z0), new Vector3(x, 4f, z1), 0.1f);
                HangingLantern(new Vector3(x, 3.4f, (z0 + z1) * 0.5f));
            }

            // Street kitchen under a cloth, with its low tables
            TubeCook(-86.4f, 12.6f);
            TubeTable(-82.4f, 12.4f, true);
            TubeTable(-79.8f, 11.4f, true);

            // Against the backs of the first row, and by the doors of the second
            foreach (var (x, z) in new[] { (-130.8f, 7.9f), (-129.8f, 7.8f), (-107.2f, 7.8f), (-106.2f, 8f), (-83.6f, 7.8f), (-70.2f, 7.8f), (-118.8f, 13.2f), (-117.8f, 13.3f), (-71f, 13.2f) }) TubeJar(x, z);
            foreach (var (x, z) in new[] { (-131.2f, 13.2f), (-124.8f, 13.3f), (-115.4f, 13.3f), (-108.6f, 13.3f), (-100.8f, 13.3f), (-95.2f, 13.3f), (-86f, 7.8f), (-101.6f, 7.8f) }) Pot(x, z);
            Bike(-126.4f, 12.5f, 76f, _sea);
            Bike(-111.6f, 13.1f, 92f, _green);
            Bike(-103.4f, 8f, 86f, _red);
            Bin(-98.4f, 12.7f, 0f, _teal);
            Prop(Handcart, -89.8f, 7.95f, 90f, new Vector3(1.4f, 0.9f, 2.4f));
            TubeGas(-83.8f, 13.4f);
            TubeBoxes(-122f, 8f);
            TubeBoxes(-76.6f, 13f);

            // Second alley: washing, water jars, a cat of stone, rubbish
            TubeWashLine(-108.6f, -104.6f, 29.6f);
            TubeWashLine(-126.4f, -122.6f, 29.8f);
            foreach (var (x, z) in new[] { (-131f, 27f), (-117f, 26.9f), (-116f, 26.8f), (-107f, 26.9f), (-97.8f, 30.3f), (-86f, 26.9f), (-72.4f, 30.2f), (-71.4f, 30.3f) }) TubeJar(x, z);
            foreach (var (x, z) in new[] { (-130.6f, 30.3f), (-115.8f, 30.3f), (-89.9f, 30.3f), (-77.2f, 26.7f), (-70f, 26.7f), (-100.4f, 30.3f) }) Pot(x, z);
            Bike(-103f, 30.2f, 92f, _amber);
            Bike(-83f, 26.9f, 88f, _rose);
            Barrels(-73f, 27f, false);
            TubeGas(-111.4f, 26.7f);
            StoneCat(Put(-133f, 28.6f, 90f, PadTop), Vector3.zero);
            Block(-133f, 28.6f, 1.2f, 1.7f, 1.2f);

            // Cross alleys: clothes from wall to wall, things leaning on the walls, never on both sides
            TubeWash(-124f, -121f, 17.6f);
            TubeWash(-124f, -121f, 22.4f);
            TubeWash(-94.4f, -90.9f, 19f);
            TubeWash(-78f, -74.5f, 17f);
            TubeWash(-78f, -74.5f, 35f);
            TubeWash(-113f, -109.5f, 34.4f);
            TubeWash(-113f, -109.5f, 39f);
            TubeWash(-90f, -86.5f, 38.6f);
            foreach (var (x, z) in new[] { (-120.0f, -1f), (-96f, 4.6f), (-79f, 0.6f), (-91.4f, 23.4f), (-121.5f, 20f), (-75f, 22f), (-110f, 36.6f) }) TubeJar(x, z);
            foreach (var (x, z) in new[] { (-117f, 5.8f), (-96f, 5.7f), (-79f, 1.7f), (-94f, 16f), (-86.9f, 36f), (-75f, 38.4f) }) Pot(x, z);
            foreach (var (x, z) in new[] { (-118.4f, 9f), (-101f, 9.6f), (-85f, 9.4f), (-73f, 11f), (-122f, 28f), (-99.6f, 28f), (-79f, 28.6f), (-92.4f, 21f), (-111.4f, 33f) })
                Mark(Rand(0f, 1f) < 0.5f ? _wetPatch : _stain, x, z, Rand(1.6f, 2.8f), Rand(1.4f, 2.2f), Rand(0f, 180f), 0.02f);
            for (int i = 0; i < 14; i++) Paper(Rand(-130f, -71f), i % 2 == 0 ? Rand(8.4f, 12.6f) : Rand(27f, 30f), 0.02f);
            foreach (var (x, z) in new[] { (-128f, 9.6f), (-109.6f, 9f), (-95f, 29f), (-72f, 28.6f), (-88.4f, 40f) }) Mark(_leaves, x, z, 1.8f, 1.6f, x * 20f, 0.022f);
        }

        /// <summary>Glazed water jar with a wooden lid and a ladle.</summary>
        private static void TubeJar(float x, float z)
        {
            PropKit k = Put(x, z, x * 50f, PadTop);
            Material glaze = Mathf.RoundToInt(Mathf.Abs(x * 2f)) % 3 == 0 ? _dark : _rustPaint;
            k.Cyl(glaze, Vector3.zero, new Vector3(0f, 0.5f, 0f), 0.27f, 0.43f, 18);
            k.Cyl(glaze, new Vector3(0f, 0.5f, 0f), new Vector3(0f, 0.86f, 0f), 0.43f, 0.33f, 18);
            k.Ring(glaze, new Vector3(0f, 0.87f, 0f), Vector3.up, 0.34f, 0.04f, 18);
            k.Ring(_brass, new Vector3(0f, 0.6f, 0f), Vector3.up, 0.41f, 0.015f, 18);
            k.Cyl(_woodLight, new Vector3(0.05f, 0.9f, 0f), new Vector3(0.05f, 0.95f, 0f), 0.37f, -1f, 16);
            k.Box(_woodDark, new Vector3(0.05f, 0.97f, 0f), new Vector3(0.1f, 0.05f, 0.5f), 0.01f);
            k.Ball(_red, new Vector3(-0.1f, 1f, 0.1f), new Vector3(0.18f, 0.1f, 0.18f), 8);
            Block(x, z, 0.86f, 0.95f, 0.86f);
        }

        /// <summary>Clothes that hang on a line, facing the camera.</summary>
        private static void TubeClothes(float x0, float x1, float y, float z)
        {
            int n = Mathf.Max(3, Mathf.RoundToInt((x1 - x0) / 0.8f));
            for (int i = 0; i < n; i++)
            {
                if (Rand(0f, 1f) < 0.15f) continue;
                float x = x0 + (i + 0.5f) * (x1 - x0) / n, h = Rand(0.55f, 0.95f), w = Rand(0.45f, 0.66f);
                Material m = Pick(_fabricRust, _fabricBlue, _fabricCream, _fabricSage, _fabricGrey);
                PropKit k = Put(x, z, Rand(-5f, 5f));
                float top = y - 0.07f - Mathf.Sin((x - x0) / (x1 - x0) * Mathf.PI) * 0.12f;
                k.Box(m, new Vector3(0f, top - h * 0.5f, 0f), new Vector3(w, h, 0.04f), 0.015f, Quaternion.Euler(Rand(-5f, 5f), 0f, 0f));
                if (i % 2 == 0) foreach (float s in new[] { -1f, 1f }) k.Box(m, new Vector3(s * (w * 0.5f + 0.07f), top - 0.17f, 0f), new Vector3(0.24f, 0.2f, 0.04f), 0.015f, Quaternion.Euler(0f, 0f, s * -34f)); // sleeves
            }
        }

        /// <summary>Washing between two houses, over the heads.</summary>
        private static void TubeWash(float x0, float x1, float z)
        {
            Wire(new Vector3(x0, 3.1f, z), new Vector3(x1, 3.1f, z), 0.12f);
            TubeClothes(x0 + 0.3f, x1 - 0.3f, 3.1f, z);
        }

        private static void TubeWashLine(float x0, float x1, float z)
        {
            foreach (float x in new[] { x0, x1 })
            {
                PropKit p = Put(x, z, 0f, 0.03f);
                p.Cyl(_dark, Vector3.zero, new Vector3(0f, 2.3f, 0f), 0.05f, -1f, 8);
                p.Box(_dark, new Vector3(0f, 2.25f, 0f), new Vector3(0.08f, 0.08f, 0.7f), 0.02f);
                Block(x, z, 0.16f, 2.2f, 0.16f);
            }
            Wire(new Vector3(x0, 2.28f, z), new Vector3(x1, 2.28f, z), 0.12f);
            TubeClothes(x0 + 0.2f, x1 - 0.2f, 2.28f, z);
        }

        /// <summary>Paper lanterns on a rope between two roofs.</summary>
        private static void TubeLanterns(Vector3 a, Vector3 b)
        {
            Wire(a, b, 0.35f);
            int n = Mathf.RoundToInt(Vector3.Distance(a, b) / 1.9f);
            for (int i = 1; i <= n; i++)
            {
                float t = i / (n + 1f);
                Vector3 p = Vector3.Lerp(a, b, t) + Vector3.down * (Mathf.Sin(t * Mathf.PI) * 0.35f + 0.42f);
                PaperLantern(K(p), p, 0.2f + i % 2 * 0.05f);
            }
        }

        /// <summary>Cart with a pot of soup under a striped cloth.</summary>
        private static void TubeCook(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(_woodDark, new Vector3(0f, 0.6f, 0f), new Vector3(2.8f, 0.7f, 1.1f), 0.03f);
            for (int i = 0; i < 6; i++) k.Box(i % 2 == 0 ? _red : _woodLight, new Vector3(-1.15f + i * 0.46f, 0.62f, -0.57f), new Vector3(0.42f, 0.6f, 0.04f), 0.015f);
            k.Box(_steel, new Vector3(0f, 0.98f, 0f), new Vector3(3f, 0.07f, 1.25f), 0.02f);
            foreach (float s in new[] { -1f, 1f }) Wheel(k, new Vector3(s * 1.46f, 0.3f, 0.1f), 0.3f, 0.1f);
            k.Cyl(_steel, new Vector3(-0.8f, 1f, 0f), new Vector3(-0.8f, 1.5f, 0f), 0.36f, -1f, 20);
            k.Cyl(_food, new Vector3(-0.8f, 1.44f, 0f), new Vector3(-0.8f, 1.52f, 0f), 0.31f, -1f, 18, 0f);
            for (int i = 0; i < 9; i++) k.Cyl(i % 4 == 1 ? _sea : _ice, new Vector3(0.1f + i % 3 * 0.32f, 1.02f + i / 3 * 0.08f, 0.25f), new Vector3(0.1f + i % 3 * 0.32f, 1.1f + i / 3 * 0.08f, 0.25f), 0.08f, 0.14f, 12);
            for (int i = 0; i < 6; i++) k.Ball(i % 2 == 0 ? _leaf : _amber, new Vector3(0.05f + i * 0.2f, 1.08f, -0.3f), new Vector3(0.2f, 0.14f, 0.2f), 7);
            foreach (float s in new[] { -1f, 1f }) foreach (float e in new[] { -0.5f, 0.55f }) k.Cyl(_woodDark, new Vector3(s * 1.4f, 0.9f, e), new Vector3(s * 1.4f, 2.6f, e), 0.035f, -1f, 7);
            for (int i = 0; i < 7; i++) k.Box(i % 2 == 0 ? _fabricRust : _fabricCream, new Vector3(-1.35f + i * 0.45f, 2.62f, 0.3f), new Vector3(0.45f, 0.04f, 1.5f), 0.01f, Quaternion.Euler(7f, 0f, 0f));
            k.Cyl(_black, new Vector3(-0.2f, 2.3f, -0.4f), new Vector3(-0.2f, 2.6f, -0.4f), 0.012f, -1f, 5);
            k.Ball(_bulb, new Vector3(-0.2f, 2.24f, -0.4f), new Vector3(0.15f, 0.18f, 0.15f), 8);
            Block(x, z, 3.1f, 1.05f, 1.3f);
            Particles("TubeSteam", new Vector3(x - 0.8f, 1.6f, z), new Vector3(0.4f, 0.01f, 0.4f), 6f, 2.2f, 0.5f, new Vector2(0.25f, 0.5f), new Color(Palette.HeroCream.r, Palette.HeroCream.g, Palette.HeroCream.b, 0.14f), 3f);
            PointLight("TubeCook", new Vector3(x, 2.1f, z - 1.2f), Palette.PropAwningWarm, 7f, 9f);
        }

        private static void TubeGas(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            GasBottle(k, new Vector3(-0.24f, 0f, 0f), _red);
            GasBottle(k, new Vector3(0.24f, 0f, 0.06f), _teal);
            Block(x, z, 0.95f, 1.6f, 0.5f);
        }

        /// <summary>Things carried out of a house and left behind.</summary>
        private static void TubeBoxes(float x, float z)
        {
            CrateAt(Put(x - 0.4f, z, 8f, PadTop), Vector3.zero, 0.85f);
            CrateAt(Put(x - 0.36f, z, -14f, PadTop + 0.85f), Vector3.zero, 0.6f);
            var p = new Vector3(x + 0.55f, PadTop, z - 0.05f);
            Cardboard(K(p), p, 0.75f, 16f);
            Block(x, z, 1.9f, 1f, 0.95f);
        }
    }
}
#endif
