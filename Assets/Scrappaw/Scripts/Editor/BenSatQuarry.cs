#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The quarry in the south-west: two steps down, machines, the hatch of G3.
    public static partial class BenSatBuilder
    {
        private static Material _quarryStone, _quarryDark, _quarryFloor;

        private static void GroundQuarry()
        {
            _quarryStone = Surface("QuarryStone", "WallConcrete", Color.Lerp(Palette.SmokeGray, Palette.HouseOchre, 0.3f) * 1.6f, 0.3f, 0.35f, 1.5f);
            _quarryDark = Surface("QuarryStoneDark", "WallConcrete", Color.Lerp(Palette.SmokeGray, Palette.WallTrim, 0.35f) * 1.3f, 0.3f, 0.35f, 1.5f);
            _quarryFloor = Surface("QuarryFloor", "Asphalt", new Color(2.5f, 2.22f, 1.92f), 0.5f, 0.25f, 1.8f);
            Rect rim = BenSatLayout.QuarryRim, pit = BenSatLayout.QuarryPit, north = Outline("QuarryRampNorth"), east = Outline("QuarryRampEast"), inNorth = Outline("PitRampNorth"), inEast = Outline("PitRampEast");
            LevelAround(_quarryFloor, rim, BenSatLayout.Terrace, pit, inNorth, inEast);
            LevelAround(_ballast, pit, BenSatLayout.Pit);
            foreach (string ramp in new[] { "QuarryRampNorth", "QuarryRampEast", "PitRampNorth", "PitRampEast" }) CutRamp(Terrain(ramp), _ballast);

            // Crushed stone all around the hole
            foreach (Rect r in new[]
            {
                Rect.MinMaxRect(-137f, -131.4f, rim.xMin, -69f), Rect.MinMaxRect(rim.xMin, -131.4f, rim.xMax, rim.yMin), Rect.MinMaxRect(rim.xMax, -131.4f, -66f, east.yMin), Rect.MinMaxRect(rim.xMax, east.yMax, -66f, -69f),
                Rect.MinMaxRect(east.xMax, east.yMin, -66f, east.yMax), Rect.MinMaxRect(rim.xMin, rim.yMax, north.xMin, -69f), Rect.MinMaxRect(north.xMax, rim.yMax, rim.xMax, -69f), Rect.MinMaxRect(north.xMin, north.yMax, north.xMax, -69f)
            })
            {
                Raise(r.xMin, r.xMax, r.yMin, r.yMax);
                Tiles(_ballast, r.xMin, r.xMax, r.yMin, r.yMax, PadTop, 0.1f);
            }
        }

        private static void LootQuarry(Transform root)
        {
            Chest(root, "Hòm Súng Đáy Mỏ", -119.2f, -115.8f, "weapon", 3, Palette.GearOlive, true);
            Chest(root, "Thùng Đồ Nghề Thợ Mỏ", -78f, -88.4f, "garage", 3, Palette.PropGasRed);
            Chest(root, "Thùng Sắt Vụn Máy Nghiền", -91.6f, -77.8f, "scrap", 3, Palette.PropCrateWood);
            Chest(root, "Ba Lô Thợ Mỏ", -84.4f, -72f, "food", 2, Palette.PropAwningWarm);
            Find(root, "fuel_can", -101.8f, -92.4f, "garage", 0.2f, 0.9f);
            Find(root, "gunpowder", -93.4f, -115.4f, "weapon");
            Find(root, "metal_pipe", -127.6f, -88.6f, "garage");
            Find(root, "wrench", -81.6f, -108.6f, "garage");
            Find(root, "cloth", -71.4f, -119.4f, "general");
        }

        private static void BuildQuarry()
        {
            Rect rim = BenSatLayout.QuarryRim, pit = BenSatLayout.QuarryPit, north = Outline("QuarryRampNorth"), east = Outline("QuarryRampEast"), inNorth = Outline("PitRampNorth"), inEast = Outline("PitRampEast");
            foreach (var (r, a, b, low, high) in new[] { (rim, north, east, BenSatLayout.Terrace, 0f), (pit, inNorth, inEast, BenSatLayout.Pit, BenSatLayout.Terrace) })
            {
                QuarryFace(r.xMin, a.xMin, r.yMax, true, -1f, low, high); // facing the camera
                QuarryFace(a.xMax, r.xMax, r.yMax, true, -1f, low, high);
                QuarryFace(r.xMin, r.xMax, r.yMin, true, 1f, low, high);
                QuarryFace(r.yMin, r.yMax, r.xMin, false, 1f, low, high);
                QuarryFace(r.yMin, b.yMin, r.xMax, false, -1f, low, high);
                QuarryFace(b.yMax, r.yMax, r.xMax, false, -1f, low, high);
            }
            BuildQuarryRim();
            BuildQuarryTerrace();
            BuildQuarryPit();
            _base = 0f;
        }

        /// <summary>Broken rock along one side of a step, and the solid that keeps cats from climbing it. <paramref name="side"/>: where the lower floor lies.</summary>
        private static void QuarryFace(float from, float to, float line, bool alongX, float side, float low, float high)
        {
            const float solid = 0.3f;
            float mid = (from + to) * 0.5f, tall = high - low;
            var at = new Vector3(alongX ? mid : line + side * solid * 0.5f, (low + high) * 0.5f, alongX ? line + side * solid * 0.5f : mid);
            Solid(at, alongX ? new Vector3(to - from, tall, solid) : new Vector3(solid, tall, to - from), "QuarryFace");
            bool plain = alongX && side > 0f; // turned away from the camera: only its upper edge shows
            int n = Mathf.Max(1, Mathf.RoundToInt((to - from) / 1.5f));
            float w = (to - from) / n;
            for (int i = 0; i < n; i++)
            {
                float a = from + (i + 0.5f) * w;
                PropKit k = Put(alongX ? a : line, alongX ? line : a, alongX ? (side < 0f ? 0f : 180f) : (side < 0f ? 90f : -90f), low); // local -Z is the open side
                for (int l = 0; l < (plain ? 1 : 3); l++)
                {
                    float h = plain ? tall : tall / 3f, y = plain ? tall * 0.5f : (l + 0.5f) * h, outward = plain ? 0.26f : 0.34f - l * 0.07f + Rand(-0.07f, 0.07f), shift = plain ? 0f : Rand(-0.25f, 0.25f);
                    k.Box((i + l) % 4 == 1 ? _quarryDark : _quarryStone, new Vector3(shift, y - 0.005f, 0.2f - outward * 0.5f), new Vector3(w + Rand(0.04f, 0.3f), h - 0.01f, 0.4f + outward), 0.07f, Quaternion.Euler(0f, Rand(-4f, 4f), Rand(-2f, 2f)));
                }
                if (plain) continue;
                k.Lump(i % 3 == 0 ? _quarryDark : _quarryStone, new Vector3(Rand(-0.5f, 0.5f), 0.06f, -0.4f), new Vector3(Rand(0.4f, 0.9f), Rand(0.25f, 0.5f), Rand(0.3f, 0.55f)), i + line, 0.16f, 7);
                if (i % 2 == 0) k.Lump(_quarryStone, new Vector3(Rand(-0.6f, 0.6f), 0.03f, -0.75f), Vector3.one * Rand(0.14f, 0.3f), i * 3.1f, 0.16f, 6);
            }
        }

        // ------------------------------------------------------------------ street level

        private static void BuildQuarryRim()
        {
            // Fence with two gates: to Phố Ga above the northern ramp, to the garden of the station above the eastern one
            TinFence(-137f, -109f, -69.5f, true);
            TinFence(-99f, -66f, -69.5f, true);
            TinFence(-117.8f, -105.2f, -65.9f, false);
            TinFence(-94.8f, -69.5f, -65.9f, false);
            foreach (var (x, z) in new[] { (-108.6f, -69.5f), (-99.4f, -69.5f), (-65.9f, -104.8f), (-65.9f, -95.2f) })
            {
                PropKit p = Put(x, z);
                p.Box(_brick, new Vector3(0f, 2f, 0f), new Vector3(0.8f, 4f, 0.8f), 0.03f);
                p.Box(_wall, new Vector3(0f, 0.24f, 0f), new Vector3(0.96f, 0.48f, 0.96f), 0.03f);
                p.Box(_wall, new Vector3(0f, 4.06f, 0f), new Vector3(1f, 0.14f, 1f), 0.03f);
                p.Box(_hazard, new Vector3(0f, 1f, -0.41f), new Vector3(0.7f, 0.6f, 0.02f), 0f);
                Block(x, z, 0.8f, 4f, 0.8f);
            }
            Put(-104f, -69.5f).Box(_dark, new Vector3(0f, 3.8f, 0f), new Vector3(8.6f, 0.22f, 0.22f), 0.03f);
            HangSign(_quarryBoard, -104f, 4.6f, -69.6f, 5f, 3.8f);
            foreach (float s in new[] { -1f, 1f }) PointLight("QuarrySign", new Vector3(-104f + s * 2f, 4.6f, -71.4f), Palette.LanternAmber, 4f, 7f);
            WaySign(-69f, -93.6f, _quarryBoard);
            QuarryWarning(-97.6f, -74.9f, 0f);
            QuarryWarning(-110.6f, -74.9f, 0f);
            QuarryWarning(-74.8f, -106f, 0f);

            // Hut of the foreman, his lorry, stores along the fence
            Prop(GuardBooth, -88.6f, -72.4f, 0f, new Vector3(4.2f, 2.8f, 4.2f), 1.4f);
            Prop(p => StorageTank(p), -79.4f, -72.2f, 90f, new Vector3(2f, 2.4f, 5.4f));
            ParkedTruck(-70.6f, -83f, 178f);
            Pallets(-68f, -73f, 6f);
            Barrels(-72.4f, -72.4f);
            Bin(-93.8f, -71.6f, 2f, _olive);
            QuarryHeap(-70.4f, -112f, 2.3f);
            QuarryHeap(-70.6f, -127.6f, 2.8f);
            QuarryHeap(-117.6f, -72.4f, 1.8f);
            QuarryHeap(-126f, -72.6f, 2f);
            QuarryStoneBlock(-122f, -72f, 12f, 1.6f, 1f, 1.3f);
            QuarryStoneBlock(-73.4f, -122f, -20f, 1.8f, 1.1f, 1.4f);
            Barrier(-71.4f, -107f, 8f);
            Barrier(-112.6f, -72.4f, 84f);
            TyrePile(-133.6f, -72f, 4);
            TyrePile(-68f, -90f, 3);
            Pallets(-135.6f, -104f, 4f);
            Barrels(-135.8f, -91.6f);
            Prop(QuarryBarrow, -74f, -91.6f, 24f, new Vector3(0.9f, 0.9f, 1.9f));
            QuarryRocks(-135.3f, -116f, 1.1f);
            QuarryRocks(-68.6f, -119.4f, 1.3f);
            QuarryRocks(-79f, -128.6f, 1.5f);
            QuarryRocks(-104f, -128.8f, 1.3f);
            QuarryRocks(-135.3f, -83f, 1.1f);
            QuarryLamp(-98f, -71.2f, -99.6f, -72.4f);
            QuarryLamp(-68.2f, -106.4f, -69.8f, -105f);
            QuarryLamp(-135.4f, -98f, -133.6f, -98f);
            QuarryLamp(-74.6f, -77f, -76.2f, -78.4f);
            QuarryLamp(-90f, -128.4f, -90f, -126.4f);

            // Loose rock below the walls of the map
            for (int i = 0; i < 26; i++) QuarryBoulder(-136.3f + Rand(0f, 0.7f), -129f + i * 2.25f, Rand(0.7f, 1.5f));
            for (int i = 0; i < 24; i++) QuarryBoulder(-134f + i * 2.75f, -130.9f + Rand(0f, 0.6f), Rand(0.7f, 1.6f));
            for (int i = 0; i < 34; i++) GrassTuft(i % 2 == 0 ? Rand(-136f, -133f) : Rand(-75f, -67f), Rand(-129f, -71f));
            for (int i = 0; i < 12; i++) Mark(i % 2 == 0 ? _stain : _wetPatch, i < 6 ? Rand(-74f, -68f) : Rand(-130f, -80f), i < 6 ? Rand(-128f, -72f) : Rand(-75f, -70f), Rand(1.6f, 3f), Rand(1.2f, 2.4f), Rand(0f, 360f), 0.003f + i % 4 * 0.001f);
        }

        // ------------------------------------------------------------------ first step

        private static void BuildQuarryTerrace()
        {
            _base = BenSatLayout.Terrace;
            // Crusher in the north-east; its belt throws the stone on a heap
            QuarryCrusher(-83f, -83.6f);
            QuarryBelt(new Vector3(-85f, 0.7f, -83.6f), new Vector3(-94.6f, 3f, -86.4f));
            QuarryHeap(-96f, -86.8f, 2f);
            Pallets(-79f, -79.4f, 5f);
            Barrels(-87.4f, -78f);

            // Lorry that never left, in the south
            Prop(QuarryDumper, -91f, -122.6f, 92f, new Vector3(2.8f, 2.3f, 7.2f));
            QuarryHeap(-83.4f, -122.4f, 1.8f);
            QuarryStoneBlock(-98.4f, -124f, 14f, 1.8f, 1.2f, 1.2f);
            QuarryRails(-120.6f, -78.4f, -119.2f);
            foreach (float x in new[] { -113.4f, -111.2f, -87f }) Prop(QuarryTub, x, -119.2f, 0f, new Vector3(1.9f, 1.2f, 1.2f), 0.1f);
            QuarryRocks(-105.6f, -124.6f, 1.2f);
            QuarryRocks(-125.6f, -106f, 1.2f);
            QuarryRocks(-130f, -88f, 1.3f);
            QuarryRocks(-99.6f, -79f, 1.3f);
            QuarryRocks(-84.4f, -114.6f, 1.3f);
            QuarryTracks(-104f, -76.6f, -108.6f, -80.6f);
            QuarryTracks(-77.4f, -101.4f, -83f, -107f);
            QuarryStoneBlock(-112.4f, -123.6f, -8f, 2.2f, 1.2f, 1.5f);
            QuarryStoneBlock(-110.4f, -123.8f, 30f, 1.3f, 0.8f, 1.2f);
            Barrels(-116.4f, -122.4f);

            // East side
            QuarryStoneBlock(-79f, -96f, 8f, 1.7f, 1.1f, 1.5f);
            QuarryStoneBlock(-81f, -112.6f, -14f, 2f, 1.2f, 1.4f);
            Barrier(-83f, -100f, 86f);
            TyrePile(-77.4f, -113f, 4);
            QuarryHeap(-86f, -96.6f, 1.6f);

            // West side: the shelter where they ate
            QuarryShelter(-127.4f, -101f);
            QuarryStoneBlock(-126f, -92f, 24f, 1.9f, 1.1f, 1.5f);
            QuarryStoneBlock(-124.6f, -110f, -12f, 1.7f, 1f, 1.4f);
            QuarryHeap(-128.4f, -82f, 2.4f);
            Prop(QuarryBarrow, -122.8f, -86.6f, 40f, new Vector3(0.9f, 0.9f, 1.9f));
            Pallets(-119f, -79f, 10f);
            QuarryStoneBlock(-106.4f, -84.6f, 5f, 1.8f, 1.2f, 1.4f);
            Barrier(-117.4f, -87.6f, 84f);

            // The hatch: a slab in the corner, the old drain in the rock behind it
            PropKit k = Put(-127f, -121f);
            k.Box(_yard, new Vector3(0f, -0.02f, 0f), new Vector3(8.6f, 0.06f, 8.2f), 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_hazard, new Vector3(s * 4.1f, 0.013f, 0f), new Vector3(0.26f, 0.01f, 7.8f), 0f);
                k.Box(_hazard, new Vector3(0f, 0.013f, s * 3.9f), new Vector3(7.9f, 0.01f, 0.26f), 0f);
            }
            k = Put(-131.5f, -121f);
            k.Hollow(_wall, new Vector3(-0.3f, 0.62f, 0f), new Vector3(0.55f, 0.62f, 0f), 0.62f, 0.48f, 24);
            k.Cyl(_void, new Vector3(0f, 0.62f, 0f), new Vector3(0.1f, 0.62f, 0f), 0.5f, -1f, 20, 0f);
            for (int i = -2; i <= 2; i++) k.Cyl(_rust, new Vector3(0.45f, 0.16f + Mathf.Abs(i) * 0.03f, i * 0.18f), new Vector3(0.45f, 1.08f - Mathf.Abs(i) * 0.03f, i * 0.18f), 0.025f, -1f, 6);
            Block(-131.4f, -121f, 0.9f, 1.2f, 1.3f);
            Mark(_wetPatch, -129.8f, -121f, 2.4f, 1.6f, 0f, 0.016f);
            QuarryLamp(-130.8f, -116.4f, -129.4f, -117.6f);
            QuarryWarning(-123f, -116.4f, 0f);
            Barrels(-131f, -125f, false);

            QuarryLamp(-88.8f, -92.6f, -88.8f, -94.4f);
            QuarryLamp(-120f, -83.4f, -118.6f, -83.4f);
            QuarryLamp(-100.6f, -124.9f, -100.6f, -123f);
            QuarryLamp(-78f, -104.8f, -79.6f, -104.8f);
            Rect store = BenSatLayout.BlastStore;
            for (int i = 0; i < 26; i++)
            {
                bool wide = i % 2 == 0;
                float x = wide ? Rand(-130f, -78f) : i % 4 == 1 ? Rand(-130f, -124f) : Rand(-83f, -78f), z = wide ? (i % 4 == 0 ? Rand(-83f, -78f) : Rand(-124f, -120f)) : Rand(-114f, -84f);
                float w = Rand(1.4f, 3f), d = Rand(1.2f, 2.4f), yaw = Rand(0f, 360f), size = Rand(0.14f, 0.3f);
                if (x > store.xMin - 1.6f && x < store.xMax + 0.6f && z > store.yMin - 1f && z < store.yMax + 0.6f) continue; // the powder store stands there
                Mark(i % 3 == 0 ? _wetPatch : _stain, x, z, w, d, yaw, 0.003f + i % 5 * 0.001f);
                Put(x + 1f, z + 0.6f).Lump(i % 2 == 0 ? _quarryStone : _quarryDark, new Vector3(0f, 0.05f, 0f), Vector3.one * size, i, 0.16f, 6);
            }
        }

        // ------------------------------------------------------------------ bottom

        private static void BuildQuarryPit()
        {
            _base = BenSatLayout.Pit;
            QuarryExcavator(-98f, -95.6f, 152f);
            QuarryHeap(-116.6f, -107f, 2.6f);
            QuarryHeap(-103f, -115.2f, 2f);
            QuarryHeap(-119.4f, -92.8f, 1.7f);
            foreach (var (x, z, yaw, w, h, d) in new[] { (-110.6f, -112f, 10f, 2.2f, 1.2f, 1.5f), (-108.8f, -113f, 40f, 1.4f, 0.9f, 1.2f), (-110.4f, -100.4f, -18f, 2.1f, 1.2f, 1.6f), (-96f, -112.8f, 6f, 2f, 1.2f, 1.5f), (-105f, -96.8f, 24f, 1.7f, 1.1f, 1.4f), (-93.6f, -102.4f, 80f, 1.8f, 1.1f, 1.4f), (-119.6f, -100f, 0f, 1.8f, 1.2f, 1.5f), (-100f, -108.6f, -30f, 1.9f, 1.1f, 1.4f) })
                QuarryStoneBlock(x, z, yaw, w, h, d);
            QuarryRocks(-115.4f, -103f, 1.4f);
            QuarryRocks(-101f, -103.4f, 1.1f);
            QuarryRocks(-92.4f, -112f, 1.2f);
            QuarryRocks(-107.6f, -115.6f, 1.2f);
            QuarryRocks(-107f, -93f, 1.1f);
            QuarryTracks(-101f, -97f, -112.6f, -108.6f);
            Prop(QuarryBarrow, -113.4f, -110f, 110f, new Vector3(0.9f, 0.9f, 1.9f));
            Barrels(-104.8f, -91.8f);
            Pallets(-114.4f, -115.6f, 8f);
            foreach (var (x, z, a, b, yaw) in new[] { (-107f, -106f, 7.4f, 5f, 20f), (-113f, -96f, 5f, 3.6f, 70f), (-99f, -111.6f, 5.6f, 3.4f, -10f), (-94f, -107.4f, 4f, 3f, 40f), (-104f, -99.6f, 4.4f, 3f, 110f) }) Mark(_wetPatch, x, z, a, b, yaw, 0.004f);
            for (int i = 0; i < 12; i++) Mark(_stain, Rand(-120f, -92f), Rand(-116f, -92f), Rand(1.6f, 3f), Rand(1.4f, 2.6f), Rand(0f, 360f), 0.003f);
            for (int i = 0; i < 36; i++) Put(Rand(-121f, -91f), Rand(-117f, -91f)).Lump(i % 3 == 0 ? _quarryDark : _quarryStone, new Vector3(0f, 0.04f, 0f), Vector3.one * Rand(0.12f, 0.32f), i * 1.7f, 0.16f, 6);
            QuarryLamp(-108.4f, -91f, -107.4f, -92.4f);
            QuarryLamp(-121.2f, -112f, -119.6f, -112.6f);
            QuarryLamp(-104.6f, -109.6f, -104.6f, -107.8f);
            QuarryLamp(-91.2f, -115.6f, -92.8f, -114.6f);
        }

        // ------------------------------------------------------------------ models

        private static void QuarryLamp(float x, float z, float toX, float toZ) => LampPost(new Vector3(x, _base, z), new Vector3(toX, _base + 4.3f, toZ));

        private static void QuarryWarning(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw);
            foreach (float s in new[] { -0.8f, 0.8f }) k.Cyl(_dark, new Vector3(s, 0f, 0.1f), new Vector3(s, 1.7f, 0.1f), 0.045f, -1f, 8);
            Quaternion tilt = Quaternion.Euler(28f, 0f, 0f);
            k.Box(_woodDark, new Vector3(0f, 1.62f, 0f), new Vector3(2.16f, 0.58f, 0.07f), 0.02f, tilt);
            k.Picture(_noEntry, new Vector3(0f, 1.62f, 0f) + tilt * new Vector3(0f, 0f, -0.04f), 2.04f, 0.425f, tilt);
            k.Box(_hazard, new Vector3(0f, 0.95f, 0.06f), new Vector3(1.9f, 0.26f, 0.05f), 0f);
            Block(x, z, 1.9f, 1.8f, 0.24f, yaw);
        }

        /// <summary>Boulder against a wall, half in it.</summary>
        private static void QuarryBoulder(float x, float z, float size)
        {
            PropKit k = Put(x, z, x * 40f + z * 23f);
            k.Lump(Rand(0f, 1f) < 0.3f ? _quarryDark : _quarryStone, new Vector3(0f, size * 0.22f, 0f), new Vector3(size * 1.3f, size, size * 1.1f), x + z, 0.17f, 9);
            Block(x, z, size, size * 0.6f + 0.3f, size * 0.9f);
        }

        /// <summary>Rock the blast broke out, high enough to hide behind.</summary>
        private static void QuarryStoneBlock(float x, float z, float yaw, float w, float h, float d)
        {
            PropKit k = Put(x, z, yaw);
            Material m = Rand(0f, 1f) < 0.25f ? _quarryDark : _quarryStone;
            k.Lump(m, new Vector3(-0.1f * w, h * 0.42f, 0f), new Vector3(w * 1.02f, h * 1.22f, d * 1.16f), x + z, 0.14f, 10, Quaternion.Euler(0f, Rand(-14f, 14f), Rand(-9f, 9f)));
            k.Lump(m, new Vector3(0.3f * w, h * 0.3f, -0.06f * d), new Vector3(w * 0.66f, h * 0.95f, d * 1.04f), x - z, 0.15f, 9, Quaternion.Euler(0f, Rand(0f, 90f), Rand(-10f, 10f)));
            foreach (var (a, b, s) in new[] { (0.52f, -0.5f, 0.6f), (-0.56f, -0.3f, 0.46f), (-0.2f, -0.66f, 0.34f), (0.6f, 0.3f, 0.4f) })
                k.Lump(s > 0.5f ? _quarryDark : _quarryStone, new Vector3(w * a, s * 0.2f, d * b), new Vector3(s * 1.2f, s * 0.8f, s), x * a + z * b, 0.17f, 7);
            Block(x, z, w, h, d, yaw);
        }

        /// <summary>Boulders lying together.</summary>
        private static void QuarryRocks(float x, float z, float size)
        {
            PropKit k = Put(x, z, x * 31f);
            foreach (var (a, b, s) in new[] { (0f, 0f, 1f), (0.72f, 0.2f, 0.7f), (-0.62f, 0.34f, 0.62f), (0.2f, -0.66f, 0.46f), (-0.5f, -0.5f, 0.34f) })
                k.Lump(s < 0.65f && s > 0.4f ? _quarryDark : _quarryStone, new Vector3(a, s * 0.3f, b) * size, new Vector3(s * 1.15f, s * 0.95f, s) * size, x + a * 9f + z, 0.16f, 9);
            Block(x, z, size * 1.7f, size * 0.75f, size * 1.2f, x * 31f);
        }

        /// <summary>What the chains of the excavator left in the dust.</summary>
        private static void QuarryTracks(float x0, float z0, float x1, float z1)
        {
            var way = new Vector3(x1 - x0, 0f, z1 - z0);
            int n = Mathf.RoundToInt(way.magnitude / 0.36f);
            PropKit k = Put(x0, z0, Quaternion.LookRotation(way).eulerAngles.y);
            for (int i = 0; i < n; i++)
                foreach (float s in new[] { -1.2f, 1.2f })
                    if (Rand(0f, 1f) < 0.86f) k.Box(_soil, new Vector3(s + Mathf.Sin(i * 0.12f) * 0.1f, 0.002f, i * 0.36f), new Vector3(0.6f, 0.012f, 0.15f), 0f);
        }

        /// <summary>Narrow rails along X.</summary>
        private static void QuarryRails(float x0, float x1, float z)
        {
            PropKit k = Put((x0 + x1) * 0.5f, z);
            float len = x1 - x0;
            for (int i = 0; i * 0.9f < len; i++) k.Box(_woodDark, new Vector3(-len * 0.5f + 0.4f + i * 0.9f, 0.02f, Rand(-0.04f, 0.04f)), new Vector3(0.24f, 0.07f, 1.3f), 0.02f, Quaternion.Euler(0f, Rand(-4f, 4f), 0f));
            foreach (float s in new[] { -0.36f, 0.36f }) k.Box(_rust, new Vector3(0f, 0.08f, s), new Vector3(len, 0.07f, 0.07f), 0.01f);
            foreach (float e in new[] { -0.5f, 0.5f })
            {
                k.Box(_hazard, new Vector3(e * len, 0.42f, 0f), new Vector3(0.2f, 0.26f, 1.2f), 0.02f);
                foreach (float s in new[] { -0.4f, 0.4f }) k.Box(_woodDark, new Vector3(e * len, 0.28f, s), new Vector3(0.18f, 0.56f, 0.18f), 0.02f);
                Block((x0 + x1) * 0.5f + e * len, z, 0.3f, 0.7f, 1.2f);
            }
        }

        /// <summary>Tub full of stone on the rails.</summary>
        private static void QuarryTub(PropKit k)
        {
            foreach (float a in new[] { -0.5f, 0.5f })
                foreach (float s in new[] { -0.36f, 0.36f }) k.Cyl(_dark, new Vector3(a, 0.28f, s - 0.05f), new Vector3(a, 0.28f, s + 0.05f), 0.18f, -1f, 14);
            k.Box(_dark, new Vector3(0f, 0.42f, 0f), new Vector3(1.6f, 0.12f, 0.66f), 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_rustPaint, new Vector3(0f, 0.82f, s * 0.5f), new Vector3(1.6f, 0.74f, 0.07f), 0.02f, Quaternion.Euler(s * 14f, 0f, 0f));
                k.Box(_rustPaint, new Vector3(s * 0.78f, 0.82f, 0f), new Vector3(0.07f, 0.74f, 1.06f), 0.02f);
                k.Box(_dark, new Vector3(s * 0.92f, 0.44f, 0f), new Vector3(0.24f, 0.1f, 0.12f), 0.02f);
            }
            k.Box(_dark, new Vector3(0f, 0.6f, 0f), new Vector3(1.5f, 0.5f, 0.9f), 0f);
            for (int i = 0; i < 12; i++) k.Lump(i % 4 == 0 ? _quarryDark : _quarryStone, new Vector3(Rand(-0.56f, 0.56f), 1.02f + Rand(0f, 0.14f), Rand(-0.32f, 0.32f)), Vector3.one * Rand(0.28f, 0.48f), i * 1.3f, 0.17f, 6);
        }

        /// <summary>Wheelbarrow with sand or stone. Wheel towards +Z.</summary>
        private static void QuarryBarrow(PropKit k)
        {
            k.Ring(_rubber, new Vector3(0f, 0.24f, 0.85f), Vector3.right, 0.18f, 0.06f, 16);
            k.Cyl(_steel, new Vector3(-0.08f, 0.24f, 0.85f), new Vector3(0.08f, 0.24f, 0.85f), 0.1f, -1f, 10);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Tube(_steel, 0.032f, new Vector3(s * 0.1f, 0.24f, 0.85f), new Vector3(s * 0.26f, 0.42f, 0.2f), new Vector3(s * 0.32f, 0.62f, -1f));
                k.Cyl(_rubber, new Vector3(s * 0.31f, 0.59f, -0.82f), new Vector3(s * 0.32f, 0.62f, -1.02f), 0.045f, -1f, 8);
                k.Cyl(_steel, new Vector3(s * 0.28f, 0.48f, -0.3f), new Vector3(s * 0.32f, 0.02f, -0.36f), 0.03f, -1f, 7);
                k.Box(_green, new Vector3(s * 0.38f, 0.66f, 0.1f), new Vector3(0.05f, 0.36f, 1f), 0.015f, Quaternion.Euler(0f, 0f, s * -18f));
                k.Box(_green, new Vector3(0f, 0.66f, 0.1f + s * 0.52f), new Vector3(0.78f, 0.36f, 0.05f), 0.015f, Quaternion.Euler(s * 18f, 0f, 0f));
            }
            k.Box(_green, new Vector3(0f, 0.5f, 0.1f), new Vector3(0.7f, 0.06f, 0.98f), 0.02f);
            k.Lump(_ballast, new Vector3(0f, 0.72f, 0.1f), new Vector3(0.74f, 0.4f, 1f), 3f, 0.08f, 10);
            k.Box(_steel, new Vector3(0.1f, 0.9f, -0.1f), new Vector3(0.24f, 0.03f, 0.3f), 0.01f, Quaternion.Euler(-30f, 20f, 0f));
            k.Cyl(_woodLight, new Vector3(0.1f, 0.95f, -0.2f), new Vector3(0.3f, 1.12f, -1f), 0.025f, -1f, 7);
        }

        private static void QuarryHeap(float x, float z, float r)
        {
            PropKit k = Put(x, z, x * 13f);
            k.Lump(_ballast, new Vector3(0f, 0.05f, 0f), new Vector3(r * 2f, r * 1.05f, r * 1.9f), x, 0.08f, 16);
            int n = Mathf.RoundToInt(r * r * 17f);
            for (int i = 0; i < n; i++)
            {
                float a = i * 2.4f, t = Mathf.Sqrt((i + 0.5f) / n), d = t * r * 1.02f, s = Rand(0.26f, 0.58f) * (0.75f + t * 0.35f);
                k.Lump(i % 5 == 0 ? _quarryDark : i % 5 == 1 ? _ballast : _quarryStone, new Vector3(Mathf.Cos(a) * d, r * 0.5f * Mathf.Sqrt(Mathf.Max(0f, 1f - t * t)) + 0.05f, Mathf.Sin(a) * d * 0.95f), new Vector3(s * 1.2f, s, s), i * 0.7f, 0.17f, 6);
            }
            Block(x, z, r * 1.65f, Mathf.Max(0.8f, r * 0.45f), r * 1.55f);
        }

        /// <summary>Beam from one point to another.</summary>
        private static void QuarryBeam(PropKit k, Material m, Vector3 a, Vector3 b, float w, float h, float bevel = 0.04f)
            => k.Box(m, (a + b) * 0.5f, new Vector3(w, h, Vector3.Distance(a, b)), bevel, Quaternion.LookRotation(b - a));

        private static void QuarryExcavator(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw);
            foreach (float s in new[] { -1f, 1f }) // tracks
            {
                k.Box(_rubber, new Vector3(s * 1.2f, 0.42f, 0f), new Vector3(0.62f, 0.8f, 4.2f), 0.26f);
                k.Box(_dark, new Vector3(s * 1.2f, 0.42f, 0f), new Vector3(0.66f, 0.34f, 3.2f), 0.05f);
                for (int i = 0; i < 5; i++) k.Cyl(_steel, new Vector3(s * 1.5f, 0.32f, -1.4f + i * 0.7f), new Vector3(s * 1.56f, 0.32f, -1.4f + i * 0.7f), 0.2f, -1f, 12);
                for (int i = 0; i < 13; i++) k.Box(_dark, new Vector3(s * 1.2f, 0.83f, -1.7f + i * 0.283f), new Vector3(0.6f, 0.05f, 0.1f), 0.01f);
            }
            k.Box(_dark, new Vector3(0f, 0.6f, 0f), new Vector3(1.9f, 0.4f, 1.8f), 0.05f);
            k.Cyl(_dark, new Vector3(0f, 0.75f, 0f), new Vector3(0f, 1.05f, 0f), 1.05f, -1f, 26);
            k.Box(_amber, new Vector3(0f, 1.2f, -0.5f), new Vector3(2.8f, 0.3f, 3.6f), 0.06f); // upper carriage
            k.Box(_amber, new Vector3(0.1f, 1.85f, -1.2f), new Vector3(2.5f, 1.1f, 1.9f), 0.12f);
            k.Box(_dark, new Vector3(0f, 1.62f, -2.4f), new Vector3(2.76f, 1.1f, 0.6f), 0.16f);
            k.Box(_hazard, new Vector3(0f, 1.5f, -2.71f), new Vector3(2.3f, 0.34f, 0.02f), 0f);
            for (int i = 0; i < 6; i++) k.Box(_dark, new Vector3(0.45f, 2.42f, -1.9f + i * 0.24f), new Vector3(1.4f, 0.04f, 0.1f), 0.01f);
            k.Cyl(_dark, new Vector3(0.9f, 2.3f, -0.6f), new Vector3(0.9f, 2.9f, -0.6f), 0.09f, -1f, 10);
            k.Picture(_stencilPaw, new Vector3(-0.6f, 2.412f, -1.3f), 0.9f, 0.9f, Quaternion.Euler(90f, 0f, 0f));
            k.Box(_amber, new Vector3(-0.85f, 1.65f, 0.55f), new Vector3(1.06f, 0.7f, 1.4f), 0.06f); // cab
            k.Box(_carGlass, new Vector3(-0.85f, 2.35f, 0.55f), new Vector3(0.98f, 0.8f, 1.32f), 0.04f);
            foreach (float a in new[] { -0.5f, 0.5f }) foreach (float b in new[] { -0.66f, 0.66f }) k.Box(_amber, new Vector3(-0.85f + a, 2.35f, 0.55f + b), new Vector3(0.09f, 0.86f, 0.09f), 0.02f);
            k.Box(_amber, new Vector3(-0.85f, 2.8f, 0.55f), new Vector3(1.2f, 0.12f, 1.56f), 0.05f);
            k.Ball(_tail, new Vector3(-0.85f, 2.94f, 0.2f), Vector3.one * 0.22f, 10);
            foreach (float a in new[] { -1.2f, -0.5f }) k.Ball(_bulb, new Vector3(a, 2.7f, 1.32f), Vector3.one * 0.16f, 8);

            Vector3 root = new Vector3(0.35f, 1.5f, 0.8f), knee = new Vector3(0.35f, 4.1f, 2.9f), elbow = new Vector3(0.35f, 3.7f, 5f), wrist = new Vector3(0.35f, 0.95f, 5.7f);
            QuarryBeam(k, _amber, root, knee, 0.42f, 0.56f);
            QuarryBeam(k, _amber, knee + new Vector3(0f, 0.04f, -0.16f), elbow, 0.4f, 0.48f);
            QuarryBeam(k, _amber, elbow + new Vector3(0f, 0.5f, -0.12f), wrist, 0.32f, 0.4f);
            foreach (Vector3 p in new[] { knee, elbow, wrist }) k.Cyl(_dark, p - Vector3.right * 0.28f, p + Vector3.right * 0.28f, 0.16f, -1f, 12);
            foreach (float s in new[] { -0.3f, 0.3f })
            {
                k.Cyl(_dark, new Vector3(0.35f + s, 1.4f, 1.4f), new Vector3(0.35f + s, 2.3f, 2.1f), 0.1f, -1f, 10);
                k.Cyl(_steel, new Vector3(0.35f + s, 2.3f, 2.1f), new Vector3(0.35f + s, 3.1f, 2.6f), 0.06f, -1f, 8);
            }
            k.Cyl(_dark, new Vector3(0.35f, 4.4f, 3.1f), new Vector3(0.35f, 4.35f, 4.2f), 0.1f, -1f, 10);
            k.Cyl(_steel, new Vector3(0.35f, 4.35f, 4.2f), new Vector3(0.35f, 4.2f, 4.9f), 0.06f, -1f, 8);
            // Bucket, its teeth in the ground
            Quaternion q = Quaternion.Euler(-22f, 0f, 0f);
            foreach (float s in new[] { -0.55f, 0.55f }) k.Box(_dark, new Vector3(0.35f + s, 0.5f, 5.5f), new Vector3(0.08f, 0.9f, 0.9f), 0.03f, q);
            k.Box(_dark, new Vector3(0.35f, 0.5f, 5.92f), new Vector3(1.1f, 0.95f, 0.1f), 0.03f, q);
            k.Box(_dark, new Vector3(0.35f, 0.9f, 5.65f), new Vector3(1.1f, 0.1f, 0.6f), 0.03f, q);
            k.Box(_dark, new Vector3(0.35f, 0.1f, 5.6f), new Vector3(1.1f, 0.1f, 0.7f), 0.03f, q);
            for (int i = 0; i < 5; i++) k.Box(_steel, new Vector3(-0.12f + i * 0.235f, 0.06f, 5.18f), new Vector3(0.12f, 0.08f, 0.34f), 0.02f, q);
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Block(x, z, 3.1f, 2.9f, 4.8f, yaw);
            Vector3 b0 = new Vector3(x, 0f, z) + turn * new Vector3(0.35f, 0f, 5.6f);
            Block(b0.x, b0.z, 1.3f, 1.2f, 1.1f, yaw);
            PointLight("Excavator", new Vector3(x, _base + 3.2f, z) + turn * new Vector3(-0.85f, 0f, 2.4f), Palette.LanternAmber, 5f, 8f);
        }

        /// <summary>Lorry with a tub of stone. Front towards +Z.</summary>
        private static void QuarryDumper(PropKit k)
        {
            foreach (float s in new[] { -1f, 1f })
                foreach (float z in new[] { 2.3f, -1.1f, -2.4f }) Wheel(k, new Vector3(s * 1.12f, 0.56f, z), 0.56f, 0.44f);
            k.Box(_dark, new Vector3(0f, 0.8f, -0.1f), new Vector3(1.6f, 0.3f, 6.8f), 0.04f);
            k.Box(_olive, new Vector3(0f, 1.42f, 2.6f), new Vector3(2.4f, 1.0f, 1.5f), 0.1f);
            k.Box(_carGlass, new Vector3(0f, 2.05f, 2.5f), new Vector3(2.2f, 0.62f, 1.3f), 0.06f);
            foreach (float a in new[] { -1.08f, 1.08f }) foreach (float b in new[] { 1.86f, 3.14f }) k.Box(_olive, new Vector3(a, 2.05f, b), new Vector3(0.12f, 0.66f, 0.12f), 0.02f);
            k.Box(_olive, new Vector3(0f, 2.4f, 2.5f), new Vector3(2.4f, 0.12f, 1.5f), 0.05f);
            for (int i = 0; i < 5; i++) k.Box(_dark, new Vector3(0f, 1.14f + i * 0.13f, 3.37f), new Vector3(1.3f, 0.05f, 0.04f), 0f);
            foreach (float s in new[] { -0.92f, 0.92f }) k.Ball(_bulb, new Vector3(s, 1.3f, 3.36f), new Vector3(0.3f, 0.3f, 0.12f), 10);
            k.Box(_dark, new Vector3(0f, 0.76f, 3.42f), new Vector3(2.5f, 0.3f, 0.24f), 0.05f);
            foreach (float s in new[] { -1f, 1f }) // tub
            {
                k.Box(_rustPaint, new Vector3(s * 1.28f, 1.75f, -1.15f), new Vector3(0.12f, 1.1f, 4.7f), 0.03f, Quaternion.Euler(0f, 0f, s * -7f));
                for (int i = 0; i < 6; i++) k.Box(_rust, new Vector3(s * 1.37f, 1.75f, -3.2f + i * 0.82f), new Vector3(0.12f, 1.1f, 0.12f), 0.02f, Quaternion.Euler(0f, 0f, s * -7f));
            }
            k.Box(_rustPaint, new Vector3(0f, 1.8f, 1.2f), new Vector3(2.6f, 1.2f, 0.12f), 0.03f);
            k.Box(_rustPaint, new Vector3(0f, 1.6f, -3.5f), new Vector3(2.6f, 0.8f, 0.12f), 0.03f);
            k.Box(_rustPaint, new Vector3(0f, 1.22f, -1.15f), new Vector3(2.5f, 0.12f, 4.7f), 0.03f);
            k.Box(_ballast, new Vector3(0f, 1.65f, -1.15f), new Vector3(2.4f, 0.7f, 4.5f), 0f);
            for (int i = 0; i < 26; i++) k.Lump(i % 4 == 0 ? _quarryDark : _quarryStone, new Vector3(Rand(-0.95f, 0.95f), 2.05f + Rand(0f, 0.2f), Rand(-3.1f, 0.8f)), Vector3.one * Rand(0.3f, 0.62f), i, 0.17f, 6);
            k.Picture(_rustStain, new Vector3(0f, 2.465f, 2.5f), 1.2f, 1f, Quaternion.Euler(90f, 0f, 0f));
        }

        /// <summary>Jaw crusher: hopper full of rock on a steel frame, a flywheel on each side.</summary>
        private static void QuarryCrusher(float x, float z)
        {
            PropKit k = Put(x, z);
            foreach (float a in new[] { -1.5f, 1.5f })
                foreach (float b in new[] { -1.3f, 1.3f })
                {
                    k.Box(_wall, new Vector3(a, 0.12f, b), new Vector3(0.6f, 0.26f, 0.6f), 0.03f);
                    k.Box(_dark, new Vector3(a, 0.9f, b), new Vector3(0.24f, 1.6f, 0.24f), 0.02f);
                }
            k.Box(_dark, new Vector3(0f, 0.7f, 0f), new Vector3(3f, 0.3f, 2.4f), 0.04f);
            k.Box(_teal, new Vector3(0f, 1.65f, 0f), new Vector3(2.7f, 1.6f, 2.3f), 0.08f);
            k.Box(_hazard, new Vector3(0f, 1.1f, -1.16f), new Vector3(2.5f, 0.34f, 0.02f), 0f);
            for (int i = 0; i < 4; i++) k.Box(_teal, new Vector3(-1f + i * 0.66f, 1.8f, -1.18f), new Vector3(0.12f, 1.1f, 0.12f), 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Ring(_rust, new Vector3(0.5f, 1.7f, s * 1.36f), Vector3.forward, 0.72f, 0.1f, 24);
                k.Cyl(_dark, new Vector3(0.5f, 1.7f, s * 1.2f), new Vector3(0.5f, 1.7f, s * 1.46f), 0.16f, -1f, 12);
                for (int i = 0; i < 3; i++) k.Box(_rust, new Vector3(0.5f, 1.7f, s * 1.36f), new Vector3(1.4f, 0.1f, 0.06f), 0.01f, Quaternion.Euler(0f, 0f, i * 60f));
                k.Box(_rustPaint, new Vector3(0f, 2.86f, s * 1.32f), new Vector3(3.4f, 0.95f, 0.1f), 0.02f, Quaternion.Euler(s * 26f, 0f, 0f)); // hopper
                k.Box(_rustPaint, new Vector3(s * 1.62f, 2.86f, 0f), new Vector3(0.1f, 0.95f, 2.9f), 0.02f, Quaternion.Euler(0f, 0f, s * -26f));
            }
            k.Box(_ballast, new Vector3(0f, 2.7f, 0f), new Vector3(2.9f, 0.5f, 2.4f), 0f);
            for (int i = 0; i < 16; i++) k.Lump(i % 4 == 0 ? _quarryDark : _quarryStone, new Vector3(Rand(-1.2f, 1.2f), 3f + Rand(0f, 0.2f), Rand(-0.95f, 0.95f)), Vector3.one * Rand(0.35f, 0.7f), i * 2.3f, 0.17f, 6);
            k.Box(_green, new Vector3(1.95f, 1f, 0f), new Vector3(0.8f, 0.7f, 1f), 0.06f); // motor
            for (int i = 0; i < 5; i++) k.Box(_dark, new Vector3(1.95f, 1.36f, -0.36f + i * 0.18f), new Vector3(0.7f, 0.05f, 0.06f), 0f);
            Block(x, z, 3.5f, 3.2f, 3.1f);
            Block(x + 1.95f, z, 0.9f, 1.4f, 1.1f);
            PointLight("Crusher", new Vector3(x - 4.2f, _base + 2.6f, z - 1.8f), Palette.LanternAmber, 5f, 8f); // beside the powder store, not in its wall
        }

        /// <summary>Conveyor between two points, given above the floor it stands on.</summary>
        private static void QuarryBelt(Vector3 from, Vector3 to)
        {
            var lift = new Vector3(0f, _base, 0f);
            Vector3 a = from + lift, b = to + lift, mid = (a + b) * 0.5f;
            Quaternion q = Quaternion.LookRotation(b - a);
            float len = Vector3.Distance(a, b);
            PropKit k = K(mid).At(mid, q);
            foreach (float s in new[] { -1f, 1f }) k.Box(_teal, new Vector3(s * 0.5f, 0f, 0f), new Vector3(0.1f, 0.26f, len), 0.02f);
            k.Box(_rubber, new Vector3(0f, 0.08f, 0f), new Vector3(0.86f, 0.06f, len + 0.3f), 0.02f);
            k.Box(_dark, new Vector3(0f, -0.1f, 0f), new Vector3(0.86f, 0.04f, len), 0.01f);
            foreach (float e in new[] { -0.5f, 0.5f }) k.Cyl(_steel, new Vector3(-0.56f, 0f, e * len), new Vector3(0.56f, 0f, e * len), 0.14f, -1f, 14);
            for (int i = 0; i < 20; i++) k.Lump(i % 4 == 0 ? _quarryDark : _quarryStone, new Vector3(Rand(-0.26f, 0.26f), 0.17f, Rand(-0.48f, 0.46f) * len), Vector3.one * Rand(0.14f, 0.3f), i * 1.9f, 0.17f, 6);
            Solid(mid, new Vector3(1.1f, 0.4f, len), "QuarryBelt").transform.rotation = q;
            foreach (float t in new[] { 0.38f, 0.76f })
            {
                Vector3 p = Vector3.Lerp(from, to, t);
                k = Put(p.x, p.z, Quaternion.LookRotation(new Vector3(b.x - a.x, 0f, b.z - a.z)).eulerAngles.y);
                foreach (float s in new[] { -0.5f, 0.5f }) k.Cyl(_dark, new Vector3(s * 1.5f, 0f, 0f), new Vector3(s, p.y, 0f), 0.05f, -1f, 8);
                k.Cyl(_dark, new Vector3(-0.62f, p.y * 0.45f, 0f), new Vector3(0.62f, p.y * 0.45f, 0f), 0.035f, -1f, 7);
            }
            Vector3 low = Vector3.Lerp(from, to, 0.3f); // nobody crawls in where it is low
            Block(low.x, low.z, 1.1f, from.y, len * 0.6f, Quaternion.LookRotation(new Vector3(b.x - a.x, 0f, b.z - a.z)).eulerAngles.y);
        }

        /// <summary>Cloth over four posts, a table below.</summary>
        private static void QuarryShelter(float x, float z)
        {
            const float w = 5f, d = 4.4f, high = 2.7f;
            PropKit k = Put(x, z);
            foreach (float a in new[] { -1f, 1f })
                foreach (float b in new[] { -1f, 1f })
                {
                    k.Cyl(_woodDark, new Vector3(a * w * 0.5f, 0f, b * d * 0.5f), new Vector3(a * w * 0.5f, high + b * 0.2f, b * d * 0.5f), 0.08f, -1f, 8);
                    Block(x + a * w * 0.5f, z + b * d * 0.5f, 0.24f, 2.4f, 0.24f);
                }
            Table(x, z);
            var top = new PropKit().At(x, _base, z);
            Quaternion q = Quaternion.Euler(-5f, 0f, 0f);
            for (int i = 0; i < 6; i++) top.Box(i % 2 == 0 ? _fabricRust : _fabricCream, new Vector3((i - 2.5f) * 0.92f, high + 0.08f, 0f), new Vector3(0.92f, 0.05f, d + 0.8f), 0.01f, q);
            foreach (float a in new[] { -1f, 0f, 1f }) top.Box(_woodDark, new Vector3(a * w * 0.5f, high - 0.02f, 0f), new Vector3(0.1f, 0.12f, d + 0.6f), 0.02f, q);
            top.Picture(_leaves, new Vector3(0.8f, high + 0.13f, 0.4f), 1.8f, 1.8f, Quaternion.Euler(85f, 0f, 0f));
            Cover("QuarryShelter", top, new Vector3(x, _base + high, z), new Vector3(w + 0.6f, 0.7f, d + 0.8f));
            PointLight("Shelter", new Vector3(x, _base + 2.2f, z - 0.4f), Palette.LanternAmber, 5f, 7f);
        }
    }
}
#endif
