#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;

namespace Scrappaw.Editor
{
    // North of the old wall: the two avenues run on, with the boarding house on the west side.
    public static partial class DistrictBuilder
    {
        private const float NorthEnd = 121.92f; // side of the new north wall that looks at the streets
        private const float MotelHigh = 3.4f, MotelLow = 2.6f, MotelOuter = 0.7f, MotelInner = 0.5f; // walls that run east and west hide the floor behind them, so inside they are lower

        private static Material _boardScrapGate, _boardLookout, _looseSoil;
        private static Material[] _roomPlates;
        private static readonly string[] RoomNames = { "201", "202", "203", "204", "206" };

        private static void LoadNorthMaterials()
        {
            _boardScrapGate = Printed("Board_ScrapGate", "Board_ScrapGate.jpg", 0.3f);
            _boardLookout = Printed("Board_Lookout", "Board_Lookout.jpg", 0.3f);
            _looseSoil = Plain("LooseSoil", Color.Lerp(Palette.WallTrim, Palette.PropCrateWood, 0.45f), 0.05f, 0f); // dug over lately: lighter than the ground around it
            _roomPlates = System.Array.ConvertAll(RoomNames, n => Printed("Board_Room" + n, "Board_Room" + n + ".jpg", 0.3f));
        }

        // ------------------------------------------------------------------ both avenues

        private static void BuildNorthStreets()
        {
            _rng = new System.Random(1968);
            foreach (float mid in new[] { HemChoCuLayout.AvenueWest, HemChoCuLayout.AvenueEast })
            {
                float inner = mid < 0f ? 1f : -1f; // towards the middle of the map
                StreetGate(Put(mid, NorthEnd));
                foreach (float off in new[] { -2.1f, 2.1f })
                {
                    JerseyBarrier(Put(mid + off, 119.6f, off * 3f));
                    Block(mid + off, 119.6f, 3.4f, 1.05f, 0.74f, off * 3f);
                }
                BuildNorthOpening(mid);
                Slab(mid + inner * 5.95f, 105.4f, 1.9f, 32.6f);

                foreach (var (x, z, w, d) in new[] { (-1.4f, 90.6f, 5f, 2.4f), (1.8f, 101f, 1.4f, 9f), (-2.2f, 112.4f, 3.2f, 4f) }) Put(mid + x, z).Box(_patch, new Vector3(0f, -0.045f, 0f), new Vector3(w, 0.1f, d), 0f);
                for (int i = 0; i < 7; i++)
                {
                    float s = Rand(1.6f, 3.8f);
                    Mark(_wetPatch, mid + Rand(-4.4f, 4.4f), Rand(91f, 118f), s, s * Rand(0.5f, 0.9f), Rand(0f, 360f), 0.002f);
                }
                for (int i = 0; i < 6; i++) Mark(_leaves, mid + Rand(-5f, 5f), Rand(90f, 120f), Rand(1.6f, 2.6f), Rand(1.6f, 2.6f), Rand(0f, 360f), 0.006f);
                foreach (float x in new[] { mid - 5f, mid + 4.3f * inner - 0.4f })
                    for (float z = 93.5f; z < 119f; z += 8f) Mark(_zebra, x, z, 6.4f, 0.14f, 90f, 0.007f);
                Mark(_stencilSlow, mid, 96f, 4.4f, 1.8f, 0f, 0.008f);
                DrainGrate(mid - inner * 5.4f, 104f);
                DrainGrate(mid + inner * 4.6f, 113f);

                // Poles carry the line of the old avenue on to the north
                Vector3 last = new Vector3(inner * -26.4f, 0f, 82f), a = new Vector3(mid + inner * 5.7f, 0f, 100f), b = new Vector3(mid + inner * 5.7f, 0f, 116.4f);
                foreach (Vector3 p in new[] { a, b }) PowerPole(p.x, p.z, -inner);
                PowerWires(last, 0f, a, 0f);
                PowerWires(a, 0f, b, 0f);
                ArmLantern(a, new Vector3(mid + inner * 2.7f, 4.3f, 100f));
                ArmLantern(b, new Vector3(mid + inner * 2.9f, 4.3f, 114.6f));

                for (int i = 0; i < 4; i++) WallLife(Put(mid + inner * 6.92f, 93.4f + i * 8.4f, inner * 90f), i + (mid < 0f ? 0 : 2));
            }
        }

        internal static void DrainGrate(float x, float z)
        {
            PropKit k = Put(x, z, 0f, GroundY(x, z));
            k.Box(_void, new Vector3(0f, 0.003f, 0f), new Vector3(0.5f, 0.012f, 0.9f), 0f);
            for (int i = 0; i < 6; i++) k.Box(_dark, new Vector3(0f, 0.012f, -0.38f + i * 0.152f), new Vector3(0.5f, 0.018f, 0.06f), 0f);
            foreach (float e in new[] { -0.27f, 0.27f }) k.Box(_dark, new Vector3(e, 0.012f, 0f), new Vector3(0.05f, 0.02f, 0.96f), 0f);
        }

        /// <summary>The same brick piers and strings of bulbs as in the old west wall.</summary>
        private static void BuildNorthOpening(float mid)
        {
            const float z = HemChoCuLayout.OldNorthWall;
            foreach (float s in new[] { -1f, 1f })
            {
                float x = mid + s * 6.5f;
                PropKit k = Put(x, z);
                k.Box(_brick, new Vector3(0f, 2.45f, 0f), new Vector3(1.1f, 4.9f, 2.4f), 0.04f);
                k.Box(_wall, new Vector3(0f, 0.24f, 0f), new Vector3(1.26f, 0.48f, 2.56f), 0.04f);
                k.Box(_wall, new Vector3(0f, 4.96f, 0f), new Vector3(1.34f, 0.16f, 2.64f), 0.04f);
                k.Box(_hazard, new Vector3(-s * 0.56f, 0.95f, 0f), new Vector3(0.02f, 0.5f, 2.2f), 0f);
                k.Box(_hazard, new Vector3(0f, 0.95f, -1.21f), new Vector3(0.95f, 0.5f, 0.02f), 0f);
                foreach (float e in new[] { -1f, 1f }) PaperLantern(k, new Vector3(0f, 3.4f, e * 1.5f), 0.28f);
                k.Box(_dark, new Vector3(0f, 4.02f, 0f), new Vector3(0.08f, 0.08f, 3.2f), 0.02f);
                k.Picture(_posters[s < 0f ? 1 : 0], new Vector3(0f, 2.05f, -1.215f), 0.85f, 1.2f, Quaternion.Euler(0f, 0f, s * 2f));
                Block(x, z, 1.1f, 4.9f, 2.4f);
            }
            foreach (float e in new[] { -0.9f, 0.9f }) BulbString(new Vector3(mid - 6f, 4.95f, z + e), new Vector3(mid + 6f, 4.95f, z + e), 13);
        }

        // ------------------------------------------------------------------ boarding house

        private static void BuildMotel()
        {
            _rng = new System.Random(1962);
            BuildMotelWalls();
            BuildMotelFront();
            BuildMotelRooms();
            BuildMotelYard();
        }

        /// <summary>Straight piece of wall between two corners, with its collider.</summary>
        internal static void MotelWall(float x0, float x1, float z0, float z1, float high, Material body, float pierEvery = 4.6f)
        {
            var c = new Vector3((x0 + x1) * 0.5f, high * 0.5f, (z0 + z1) * 0.5f);
            var s = new Vector3(x1 - x0, high, z1 - z0);
            Wall(c, s, body, _wall, pierEvery);
            Solid(c, s, "Street_Solid"); // furniture and loot stand close to these on purpose
        }

        private static void BuildMotelWalls()
        {
            const float w = HemChoCuLayout.MotelW, cw = HemChoCuLayout.CorridorW, ce = HemChoCuLayout.CorridorE, lw = HemChoCuLayout.LobbyW, e = HemChoCuLayout.MotelE;
            const float s = HemChoCuLayout.MotelS, one = HemChoCuLayout.Motel1, two = HemChoCuLayout.Motel2, n = HemChoCuLayout.MotelN;
            const float o = MotelOuter * 0.5f, i = MotelInner * 0.5f;

            // Outside: front with the open end of the corridor and the door of the lobby
            foreach (var (x0, x1) in new[] { (w - o, cw + i), (ce - i, -57f), (-54f, e + o) }) MotelWall(x0, x1, s - o, s + o, MotelHigh, _rose);
            MotelWall(w - o, e + o, n - o, n + o, MotelHigh, _rose);
            foreach (var (z0, z1) in new[] { (s + o, 108.8f), (111.2f, n - o) }) MotelWall(w - o, w + o, z0, z1, MotelHigh, _rose);
            foreach (var (z0, z1) in new[] { (s + o, 106.8f), (109.2f, n - o) }) MotelWall(e - o, e + o, z0, z1, MotelHigh, _rose);

            // Inside, north and south: both sides of the corridor, west side of the lobby
            foreach (var (z0, z1) in new[] { (s + o, 101.6f), (103.8f, 108.9f), (111.1f, 116.6f), (118.8f, n - o) }) MotelWall(cw - i, cw + i, z0, z1, MotelHigh, _plaster);
            foreach (var (z0, z1) in new[] { (s + o, 101.6f), (103.8f, 116.6f), (118.8f, n - o) }) MotelWall(ce - i, ce + i, z0, z1, MotelHigh, _plaster);
            foreach (var (z0, z1) in new[] { (s + o, 101.6f), (103.8f, n - o) }) MotelWall(lw - i, lw + i, z0, z1, MotelHigh, _plaster);

            // Inside, east and west. The gaps are filled by the cracked walls
            foreach (float z in new[] { one, two }) MotelWall(w + o, cw - i, z - i, z + i, MotelLow, _plaster);
            foreach (var (x0, x1) in new[] { (ce + i, -67.2f), (-64.8f, lw - i) }) MotelWall(x0, x1, one - i, one + i, MotelLow, _plaster);
            MotelWall(ce + i, lw - i, two - i, two + i, MotelLow, _plaster);
            foreach (var (x0, x1) in new[] { (lw + i, -56.7f), (-54.3f, e - o) }) MotelWall(x0, x1, two - i, two + i, MotelLow, _plaster);

            // Doorways, with the number of the room on top
            Doorway(cw, 102.7f, 90f, 2.2f, MotelInner, 0);
            Doorway(cw, 110f, 90f, 2.2f, MotelInner, 1);
            Doorway(cw, 117.7f, 90f, 2.2f, MotelInner, 2);
            Doorway(ce, 117.7f, 90f, 2.2f, MotelInner, 3);
            Doorway(ce, 102.7f, 90f, 2.2f, MotelInner, 4);
            Doorway(lw, 102.7f, 90f, 2.2f, MotelInner);
            Doorway(e, 108f, 90f, 2.4f, MotelOuter);
            Doorway(-55.5f, s, 0f, 3f, MotelOuter);
            Doorway(-72.5f, s, 0f, 2.5f, MotelOuter);

            // Floors: boards in the rooms, tiles where everybody walks
            void Ground(Material mat, float x0, float x1, float z0, float z1) => Put((x0 + x1) * 0.5f, (z0 + z1) * 0.5f).Box(mat, new Vector3(0f, 0.03f, 0f), new Vector3(x1 - x0, 0.044f, z1 - z0), 0f);
            Ground(_woodFloor, w + o, cw - i, s + o, one - i);
            Ground(_woodFloor, w + o, cw - i, one + i, two - i);
            Ground(_woodFloor, w + o, cw - i, two + i, n - o);
            Ground(_checker, cw, ce, s - o, n - o);
            Ground(_tile, ce + 0.01f, lw, s + o, one + i);
            Ground(_yard, ce + i, lw - i, one + i + 0.01f, two - i);
            Ground(_woodFloor, ce + 0.01f, lw - i, two + i, n - o);
            Ground(_checker, lw + 0.01f, e + o, s - o, two + i);
            Ground(_yard, lw + i, e - o, two + i + 0.01f, n - o);

            // The west wall of room 202 has come down long ago: a way out into the alley
            PropKit hole = Put(w, 110f, 90f);
            BrokenEdges(hole, 2.4f, MotelHigh, MotelOuter);
            Rubble(hole, 2.2f, 2.6f, 26);
        }

        /// <summary>Wooden frame around an opening in a wall 3.4 m high. Origin on the floor, the wall runs along local X.</summary>
        internal static void Doorway(float x, float z, float yaw, float width, float thick, int plate = -1)
        {
            PropKit k = Put(x, z, yaw);
            float t = thick + 0.14f;
            k.Box(_woodDark, new Vector3(0f, 2.9f, 0f), new Vector3(width + 0.1f, 0.24f, t), 0.03f);
            k.Box(_plaster, new Vector3(0f, 3.2f, 0f), new Vector3(width, 0.4f, thick), 0.01f);
            k.Box(_wall, new Vector3(0f, 3.44f, 0f), new Vector3(width + 0.1f, 0.12f, thick + 0.2f), 0.03f);
            foreach (float s in new[] { -1f, 1f }) k.Box(_woodDark, new Vector3(s * (width * 0.5f - 0.05f), 1.45f, 0f), new Vector3(0.12f, 2.9f, t), 0.02f);
            if (plate < 0) return;
            Quaternion tilt = Quaternion.Euler(34f, 0f, 0f); // tipped up to the camera
            k = Put(x, z);
            foreach (float s in new[] { -0.3f, 0.3f }) k.Cyl(_dark, new Vector3(s, 3.45f, 0.06f), new Vector3(s, 3.8f, 0.06f), 0.025f, -1f, 6);
            k.Box(_woodDark, new Vector3(0f, 3.86f, 0f) + tilt * new Vector3(0f, 0f, 0.035f), new Vector3(1.12f, 0.72f, 0.06f), 0.02f, tilt);
            k.Picture(_roomPlates[plate], new Vector3(0f, 3.86f, 0f), 1.04f, 0.65f, tilt);
        }

        /// <summary>Torn brick on both sides of a hole. Origin on the floor in the middle, the wall runs along local X.</summary>
        internal static void BrokenEdges(PropKit k, float width, float high, float thick)
        {
            foreach (float s in new[] { -1f, 1f })
                for (int i = 0; i < Mathf.RoundToInt(high / 0.2f); i++)
                {
                    float l = Rand(0.06f, 0.24f);
                    k.Box(_brick, new Vector3(s * (width * 0.5f - l * 0.5f + 0.04f), 0.1f + i * 0.2f, Rand(-0.02f, 0.02f)), new Vector3(l + 0.08f, 0.19f, thick - 0.08f), 0.015f);
                }
        }

        /// <summary>Bricks and lumps of plaster, low enough to walk over.</summary>
        internal static void Rubble(PropKit k, float width, float deep, int pieces)
        {
            for (int i = 0; i < pieces; i++)
            {
                float s = Rand(0.12f, 0.3f);
                var at = new Vector3(Rand(-width, width) * 0.5f, 0.05f + s * 0.2f, Rand(-deep, deep) * 0.5f);
                k.Box(i % 4 == 3 ? _plaster : i % 4 == 2 ? _wall : _brick, at, new Vector3(s * 1.5f, s * 0.6f, s), 0.03f, Quaternion.Euler(Rand(-16f, 16f), Rand(0f, 360f), Rand(-16f, 16f)));
            }
            k.Picture(_stain, new Vector3(0f, 0.062f, 0f), width * 1.3f, deep * 1.2f, Quaternion.Euler(90f, 0f, 0f));
        }

        // ------------------------------------------------------------------ street side

        private static void BuildMotelFront()
        {
            float face = HemChoCuLayout.MotelS - MotelOuter * 0.5f - 0.02f;
            void Awning(PropKit k, float x)
            {
                for (int i = 0; i < 5; i++) k.Box(i % 2 == 0 ? _fabricRust : _fabricCream, new Vector3(x - 1f + i * 0.5f, 2.62f, -0.36f), new Vector3(0.5f, 0.04f, 0.8f), 0.01f, Quaternion.Euler(-24f, 0f, 0f));
            }
            PropKit front = Put(-78f, face);
            foreach (float x in new[] { -2.1f, 1.7f })
            {
                Window(front, new Vector3(x, 1.7f, 0f), 1.7f, 1.3f, x < 0f ? _winWarm : _winCat);
                Awning(front, x);
            }
            AirConditioner(front, new Vector3(-0.2f, 2.7f, -0.35f));
            front.Tube(_dark, 0.06f, new Vector3(3.5f, 3.3f, -0.12f), new Vector3(3.5f, 0.1f, -0.12f));

            Neon("Motel", new Vector3(-66.6f, 2.55f, face - 0.4f), 7f, 1.4f, 1.5f, 0f, Palette.DangerCoral, 7f, 11f, true);
            foreach (float s in new[] { -1f, 1f }) Solid(new Vector3(-66.6f + s * 2.52f, 1.2f, face - 0.28f), new Vector3(0.24f, 2.4f, 0.3f), "Street_Solid");
            PropKit desk = Put(-59.4f, face);
            Window(desk, new Vector3(0.2f, 1.7f, 0f), 2f, 1.3f, _winWarm);
            Awning(desk, 0.2f);
            PropKit east = Put(-52f, face);
            east.Picture(_posters[2], new Vector3(-0.7f, 1.7f, -0.1f), 0.95f, 1.33f, Quaternion.Euler(0f, 0f, 2f));
            east.Tube(_dark, 0.06f, new Vector3(2f, 3.3f, -0.12f), new Vector3(2f, 0.1f, -0.12f));

            // Lights over both ways in
            foreach (float x in new[] { -56.9f, -54.1f }) PaperLantern(Put(x, face - 0.35f), new Vector3(0f, 2.7f, 0f), 0.26f);
            PaperLantern(Put(-72.5f, face - 0.35f), new Vector3(0f, 2.62f, 0f), 0.26f);
            BulbString(new Vector3(-73.8f, 3.6f, face), new Vector3(-57.2f, 3.6f, face), 15);
        }

        // ------------------------------------------------------------------ rooms

        private static void BuildMotelRooms()
        {
            void Hard(float x, float z, float w, float h, float d) => Solid(new Vector3(x, h * 0.5f, z), new Vector3(w, h, d), "Street_Solid");
            void Sleep(float x, float z, Material blanket)
            {
                var p = new Vector3(x, 0.05f, z);
                Bed(K(p), p, blanket);
                Hard(x, z, 1.85f, 0.6f, 2.88f);
            }
            void Stand(float x, float z)
            {
                NightStand(Put(x, z, 0f, 0.05f));
                Hard(x, z, 0.6f, 0.65f, 0.5f);
            }
            void Closet(float x, float z, int clothes)
            {
                Wardrobe(Put(x, z, 0f, 0.05f), clothes);
                Hard(x, z, 1.6f, 2f, 0.7f);
            }

            // 201: somebody left in a hurry
            Sleep(-80.5f, 104.4f, _fabricBlue);
            Stand(-79.1f, 105.7f);
            Closet(-75.4f, 105.65f, 0);
            Rug(-77.4f, 102.6f, 2.8f, 2f, _fabricSage);
            Shoes(-79f, 103.2f);

            // 202: the wall towards the alley is open, rain and leaves come in
            Sleep(-78f, 112f, _fabricRust);
            Stand(-76.6f, 113.2f);
            Mark(_leaves, -80f, 109.6f, 2.4f, 2.4f, 40f, 0.004f);
            Mark(_wetPatch, -80.4f, 108.2f, 2f, 1.4f, 70f, 0.003f);
            Desk(-75.3f, 107.5f);
            Hard(-75.3f, 107.5f, 1.6f, 0.9f, 0.8f);

            // 203: the last guest
            Sleep(-80.4f, 119.5f, _fabricSage);
            Closet(-75.4f, 120.65f, 1);
            Rug(-78f, 116.8f, 2.8f, 2f, _fabricRust);
            PropKit k = Put(-77.6f, 121.03f);
            k.Picture(_map, new Vector3(-1.4f, 2.2f, -0.03f), 1.5f, 1.1f);
            k.Picture(_posters[1], new Vector3(0.2f, 2.2f, -0.03f), 0.8f, 1.12f, Quaternion.Euler(0f, 0f, -3f));

            // 206: the common room, with one wall that does not look right
            var seat = new Vector3(-69.4f, 0.05f, 104.9f);
            Sofa(K(seat), seat, 180f, 2.4f, _fabricRust, _fabricCream);
            Hard(seat.x, seat.z, 2.4f, 0.95f, 1.15f);
            Mark(_rug, -69.4f, 102.4f, 3.2f, 2.2f, 0f, 0.012f);
            k = Put(-62.6f, 105.3f, 0f, 0.05f); // television on a chest of drawers
            k.Box(_woodDark, new Vector3(0f, 0.35f, 0f), new Vector3(1.8f, 0.7f, 0.7f), 0.03f);
            for (int i = 0; i < 2; i++) k.Box(_woodLight, new Vector3(-0.44f + i * 0.88f, 0.36f, -0.36f), new Vector3(0.8f, 0.5f, 0.03f), 0.01f);
            k.Box(_black, new Vector3(-0.1f, 1.06f, 0.05f), new Vector3(1.1f, 0.72f, 0.5f), 0.06f);
            k.Picture(_screen, new Vector3(-0.18f, 1.07f, -0.205f), 0.76f, 0.52f);
            foreach (float s in new[] { -1f, 1f }) k.Cyl(_steel, new Vector3(-0.1f, 1.42f, 0.1f), new Vector3(-0.1f + s * 0.34f, 1.95f, 0.1f), 0.012f, -1f, 5);
            Hard(-62.6f, 105.3f, 1.8f, 1.4f, 0.7f);
            PointLight("Glow_TV", new Vector3(-62.8f, 1.2f, 103.9f), Palette.ArmorBlue, 3.5f, 6f);
            k = Put(-66.4f, 100.6f, 0f, 0.05f);
            k.Cyl(_woodLight, new Vector3(0f, 0.62f, 0f), new Vector3(0f, 0.7f, 0f), 0.75f, -1f, 22);
            k.Cyl(_dark, new Vector3(0f, 0f, 0f), new Vector3(0f, 0.62f, 0f), 0.08f, -1f, 10);
            for (int i = 0; i < 3; i++) k.Cyl(i == 1 ? _cream : _amber, new Vector3(-0.3f + i * 0.28f, 0.7f, 0.1f * i - 0.1f), new Vector3(-0.3f + i * 0.28f, 0.88f, 0.1f * i - 0.1f), 0.08f, -1f, 10);
            Hard(-66.4f, 100.6f, 1.2f, 0.8f, 1.2f);

            // 205, bricked up with everything in it
            foreach (var (x, z, s, yaw) in new[] { (-62.2f, 112.8f, 0.9f, 8f), (-62.4f, 111.6f, 0.75f, -14f), (-63.4f, 112.9f, 0.7f, 22f) }) Cardboard(K(new Vector3(x, 0f, z)), new Vector3(x, 0f, z), s, yaw);
            var stack = new Vector3(-70f, 0.05f, 109.2f);
            Crate(K(stack), stack, 0.95f, 6f);
            Crate(K(stack), stack + Vector3.up * 0.95f, 0.65f, -10f);
            Hard(stack.x, stack.z, 1f, 1.5f, 1f);
            for (int i = 0; i < 5; i++) Mark(_stain, Rand(-70f, -62f), Rand(107.4f, 112.8f), 2f, 1.6f, Rand(0f, 360f), 0.004f);
            CandleRing(-65.8f, 110.8f);

            // 204: better than the others, and locked
            Sleep(-67.4f, 119.4f, _fabricBlue);
            Stand(-66f, 120.6f);
            Mark(_rug, -67.6f, 116.2f, 4f, 2.7f, 0f, 0.012f);
            k = Put(-65f, 121.03f);
            Window(k, new Vector3(-1.6f, 2.25f, 0f), 1.4f, 1f, _winCat);
            k.Picture(_posters[2], new Vector3(1.4f, 2.1f, -0.03f), 0.8f, 1.12f, Quaternion.Euler(0f, 0f, 2f));
            Desk(-62.5f, 115f);
            Hard(-62.5f, 115f, 1.6f, 0.9f, 0.8f);

            // Closed store behind the reception
            var box = new Vector3(-59.7f, 0.05f, 119.4f);
            LongCrate(K(box), box, 90f);
            LongCrate(K(box), box + Vector3.up * 0.5f, 84f);
            Hard(box.x, box.z, 0.8f, 1f, 1.8f);
            foreach (var (x, z, mat) in new[] { (-51f, 118f, _teal), (-51.1f, 117.1f, _rust) }) Drum(K(new Vector3(x, 0f, z)), new Vector3(x, 0.05f, z), mat);
            Hard(-51.05f, 117.5f, 0.8f, 1f, 1.7f);
            foreach (var (x, z, s, yaw) in new[] { (-59.6f, 115.4f, 0.8f, 12f), (-51.2f, 115f, 0.85f, -9f) }) Cardboard(K(new Vector3(x, 0f, z)), new Vector3(x, 0f, z), s, yaw);
            k = Put(-55.4f, 121.03f);
            k.Box(_woodLight, new Vector3(0f, 2.05f, -0.03f), new Vector3(3f, 1.1f, 0.05f), 0.01f);
            Gun(k, new Vector3(-0.5f, 2.3f, -0.1f), 1.3f, 1);
            Gun(k, new Vector3(0.4f, 1.8f, -0.1f), 1.2f, 0);

            // Lobby: desk with keys behind it, seats by the door
            CheckoutDesk(Put(-57.8f, 110.8f, 0f, 0.58f));
            Hard(-57.8f, 110.8f, 3.2f, 1.16f, 1.4f);
            k = Put(-58.8f, HemChoCuLayout.Motel2 - MotelInner * 0.5f - 0.02f);
            k.Box(_woodDark, new Vector3(0f, 1.75f, -0.03f), new Vector3(2.6f, 1.2f, 0.06f), 0.02f);
            for (int i = 0; i < 10; i++)
            {
                var hook = new Vector3(-1f + i % 5 * 0.5f, 2.05f - i / 5 * 0.55f, -0.08f);
                k.Ball(_brass, hook, Vector3.one * 0.07f, 6);
                if (i % 4 != 2) k.Box(_brass, hook + new Vector3(0f, -0.18f, 0f), new Vector3(0.09f, 0.26f, 0.03f), 0.01f);
            }
            seat = new Vector3(-51.1f, 0.05f, 102.4f);
            Sofa(K(seat), seat, -90f, 2.6f, _fabricSage, _fabricCream);
            Hard(seat.x, seat.z, 1.15f, 0.95f, 2.6f);
            Mark(_rug, -55.5f, 101.6f, 3.4f, 2.3f, 0f, 0.012f);
            Pot(-60f, 100.2f);
            Pot(-51.2f, 100.2f);
            k = Put(-60.6f, 108.6f, -90f);
            k.Picture(_clock, new Vector3(0f, 2.3f, -0.05f), 0.8f, 0.8f);

            // Lamps on cables from wall to wall, small ones in the rooms
            CableLantern(new Vector3(-61f, MotelHigh, 107.4f), new Vector3(-50f, MotelHigh, 105.2f), new Vector3(-55.5f, 3.75f, 106.3f));
            CableLantern(new Vector3(-82f, MotelHigh, 112.4f), new Vector3(-71f, MotelHigh, 107.4f), new Vector3(-72.6f, 3.75f, 108.1f));
            foreach (var (x, z) in new[] { (-79.1f, 105.7f), (-76.6f, 113.2f), (-66f, 120.6f) }) PointLight("BedLamp", new Vector3(x, 1.7f, z - 0.5f), Palette.LanternAmber, 6f, 8f);
            PointLight("BedLamp", new Vector3(-77.4f, 1.9f, 118.4f), Palette.LanternAmber, 6f, 8f);
        }

        /// <summary>Street lamp on a cable between two wall tops.</summary>
        internal static void CableLantern(Vector3 a, Vector3 b, Vector3 lamp)
        {
            Vector3 hook = lamp + Vector3.up * 0.55f;
            foreach (Vector3 end in new[] { a, b })
            {
                Vector3 top = new Vector3(end.x, hook.y + 0.15f, end.z);
                K(end).Cyl(_dark, end, top, 0.045f, -1f, 7);
                Wire(top, hook, 0.05f);
            }
            HangingLantern(lamp);
        }

        private static void NightStand(PropKit k)
        {
            k.Box(_woodDark, new Vector3(0f, 0.28f, 0f), new Vector3(0.56f, 0.56f, 0.46f), 0.03f);
            k.Box(_woodLight, new Vector3(0f, 0.34f, -0.235f), new Vector3(0.46f, 0.2f, 0.02f), 0.01f);
            k.Ball(_brass, new Vector3(0f, 0.34f, -0.26f), Vector3.one * 0.05f, 6);
            k.Cyl(_brass, new Vector3(0.08f, 0.56f, 0.04f), new Vector3(0.08f, 0.76f, 0.04f), 0.03f, -1f, 8);
            k.Cyl(_bulb, new Vector3(0.08f, 0.74f, 0.04f), new Vector3(0.08f, 0.98f, 0.04f), 0.17f, 0.11f, 14);
        }

        /// <summary>Open wardrobe, 1.6 m wide, with clothes on the rail.</summary>
        internal static void Wardrobe(PropKit k, int clothes)
        {
            k.Box(_woodDark, new Vector3(0f, 1f, 0.3f), new Vector3(1.6f, 2f, 0.06f), 0.02f);
            foreach (float s in new[] { -1f, 0f, 1f }) k.Box(_woodDark, new Vector3(s * 0.77f, 1f, 0f), new Vector3(0.06f, 2f, 0.66f), 0.02f);
            foreach (float y in new[] { 0.08f, 1.97f }) k.Box(_woodDark, new Vector3(0f, y, 0f), new Vector3(1.6f, 0.1f, 0.68f), 0.02f);
            k.Cyl(_steel, new Vector3(-0.74f, 1.74f, 0f), new Vector3(0f, 1.74f, 0f), 0.02f, -1f, 7);
            Material[] cloth = clothes == 0 ? new[] { _fabricBlue, _fabricCream, _fabricRust } : new[] { _fabricSage, _fabricGrey, _fabricCream };
            for (int i = 0; i < cloth.Length; i++) k.Box(cloth[i], new Vector3(-0.6f + i * 0.22f, 1.26f, 0f), new Vector3(0.12f, 0.86f, 0.44f), 0.05f, Quaternion.Euler(0f, 6f - i * 5f, 0f));
            for (int i = 0; i < 3; i++)
            {
                k.Box(_woodLight, new Vector3(0.38f, 0.5f + i * 0.5f, 0f), new Vector3(0.7f, 0.04f, 0.6f), 0.01f);
                k.Box(cloth[i], new Vector3(0.36f, 0.6f + i * 0.5f, 0f), new Vector3(0.5f, 0.16f, 0.42f), 0.06f);
            }
            k.Box(_woodDark, new Vector3(-0.98f, 1f, -0.62f), new Vector3(0.72f, 1.9f, 0.05f), 0.02f, Quaternion.Euler(0f, -58f, 0f)); // the door hangs open
            k.Box(_card, new Vector3(-0.3f, 2.14f, 0f), new Vector3(0.6f, 0.26f, 0.44f), 0.02f, Quaternion.Euler(0f, 8f, 0f));
        }

        internal static void Desk(float x, float z)
        {
            PropKit k = Put(x, z, 0f, 0.05f);
            k.Box(_woodLight, new Vector3(0f, 0.78f, 0f), new Vector3(1.6f, 0.08f, 0.8f), 0.02f);
            foreach (float s in new[] { -1f, 1f }) foreach (float e in new[] { -1f, 1f }) k.Box(_woodDark, new Vector3(s * 0.7f, 0.38f, e * 0.32f), new Vector3(0.09f, 0.76f, 0.09f), 0.02f);
            k.Box(_paper, new Vector3(-0.2f, 0.825f, 0.02f), new Vector3(0.34f, 0.01f, 0.44f), 0f, Quaternion.Euler(0f, 14f, 0f));
            k.Box(_red, new Vector3(0.44f, 0.85f, 0.08f), new Vector3(0.26f, 0.06f, 0.36f), 0.01f, Quaternion.Euler(0f, -9f, 0f));
            k.Cyl(_cream, new Vector3(-0.56f, 0.82f, 0.14f), new Vector3(-0.56f, 0.96f, 0.14f), 0.07f, -1f, 10);
        }

        internal static void Rug(float x, float z, float w, float d, Material cloth)
        {
            PropKit k = Put(x, z, 0f, 0.052f);
            k.Box(cloth, new Vector3(0f, 0.008f, 0f), new Vector3(w, 0.016f, d), 0.005f);
            foreach (float e in new[] { -1f, 1f }) k.Box(_fabricCream, new Vector3(e * (w * 0.5f - 0.2f), 0.012f, 0f), new Vector3(0.12f, 0.016f, d - 0.1f), 0.004f);
        }

        private static void Shoes(float x, float z)
        {
            PropKit k = Put(x, z, 20f, 0.06f);
            foreach (float s in new[] { -0.12f, 0.14f }) k.Box(_woodDark, new Vector3(s, 0.06f, s * 0.6f), new Vector3(0.15f, 0.12f, 0.32f), 0.05f, Quaternion.Euler(0f, s * 90f, 0f));
        }

        private static void CandleRing(float x, float z)
        {
            PropKit k = Put(x, z, 0f, 0.05f);
            for (int i = 0; i < 5; i++)
            {
                Vector3 p = Quaternion.Euler(0f, i * 72f, 0f) * Vector3.forward * 0.42f;
                k.Cyl(_cream, p, p + Vector3.up * (0.1f + i % 3 * 0.05f), 0.06f, -1f, 9);
            }
            k.Box(_fabricGrey, new Vector3(0f, 0.04f, 0f), new Vector3(0.5f, 0.08f, 0.5f), 0.03f, Quaternion.Euler(0f, 30f, 0f));
        }

        // ------------------------------------------------------------------ yard, alley, garden

        private static void BuildMotelYard()
        {
            for (int i = 0; i < 8; i++) Mark(_stain, Rand(-84f, -40f), Rand(92f, 98f), Rand(1.3f, 3f), Rand(1.3f, 3f), Rand(0f, 360f), 0.004f);
            for (int i = 0; i < 9; i++)
            {
                float s = Rand(1.4f, 3.2f);
                Mark(_wetPatch, i % 3 == 2 ? Rand(-48f, -40f) : Rand(-85f, -40f), i % 3 == 2 ? Rand(99f, 115f) : Rand(92f, 98f), s, s * Rand(0.5f, 0.9f), Rand(0f, 360f), 0.002f);
            }
            for (int i = 0; i < 14; i++) Mark(_leaves, i % 2 == 0 ? Rand(-49f, -39f) : Rand(-86f, -39f), i % 2 == 0 ? Rand(99f, 121f) : Rand(91f, 98f), Rand(1.6f, 2.6f), Rand(1.6f, 2.6f), Rand(0f, 360f), 0.006f);
            for (int i = 0; i < 4; i++) Mark(_leaves, Rand(-86.4f, -83.4f), Rand(99f, 121f), 2f, 2f, Rand(0f, 360f), 0.006f);

            Van(Put(-78.6f, 94.6f, 88f), _rose);
            Block(-78.6f, 94.6f, 2.4f, 1.9f, 5.6f, 88f);
            foreach (var (x, yaw, paint) in new[] { (-62.4f, 8f, _green), (-61.1f, -4f, _cream), (-59.7f, 5f, _red) })
            {
                Motorbike(new Vector3(x, 0.04f, 96.4f), yaw, paint);
                Block(x, 96.4f, 0.7f, 1.1f, 1.9f, yaw);
            }
            VendingMachine(Put(-51.6f, 97.85f, 0f, 1.2f), _sea);
            Block(-51.6f, 97.85f, 1.6f, 2.4f, 1.4f);
            PointLight("Glow_Vending", new Vector3(-51.6f, 1.4f, 96.2f), Palette.CatnipPurple, 5f, 7f);
            Bench(-68.4f, 96.2f, 180f);
            Pot(-74.6f, 97.8f);
            Pot(-70.4f, 97.8f);
            Dumpster(Put(-85.4f, 101.4f, 90f), _olive);
            Block(-85.4f, 101.4f, 2.4f, 1.3f, 1.5f, 90f);

            foreach (var (x, z) in new[] { (-39.4f, 92.8f), (-39.2f, 105.6f) })
            {
                Planter(x, z);
                Tree(x, z, 0.86f, 0.5f);
            }

            // Alley: gas bottles of the kitchen, pipes, broken paving over loose ground
            foreach (float z in new[] { 104.2f, 104.9f }) GasBottle(K(new Vector3(-83.1f, 0f, z)), new Vector3(-83.1f, 0.04f, z), z < 104.5f ? _gas : _steel);
            Block(-83.1f, 104.55f, 0.5f, 1.6f, 1.2f);
            Pallets(-85.6f, 107f, 4f);
            PropKit k = Put(-85.1f, 117.2f, 0f, 0.03f);
            k.Box(_soil, new Vector3(0f, 0.008f, 0f), new Vector3(3f, 0.03f, 3.6f), 0f, Quaternion.Euler(0f, 5f, 0f));
            for (int i = 0; i < 9; i++) k.Box(_paving, new Vector3(Mathf.Cos(i * 0.7f) * 1.55f, 0.03f, Mathf.Sin(i * 0.7f) * 1.85f), new Vector3(0.5f, 0.06f, 0.42f), 0.02f, Quaternion.Euler(Rand(-7f, 7f), Rand(0f, 90f), Rand(-7f, 7f)));
            Bucket(-83.2f, 119.8f);
            for (int i = 0; i < 4; i++) WallLife(Put(-86.92f, 95f + i * 7.4f, -90f), i + 1);

            // Washing on the line, the water tank of the house
            foreach (float z in new[] { 112.6f, 114.8f }) WashingLine(-49.3f, -45.2f, z);
            k = Put(-47.6f, 119.6f, 0f, 0.04f);
            foreach (float a in new[] { -0.7f, 0.7f }) foreach (float b in new[] { -0.7f, 0.7f }) k.Box(_dark, new Vector3(a, 0.7f, b), new Vector3(0.14f, 1.4f, 0.14f), 0.02f);
            k.Box(_dark, new Vector3(0f, 1.42f, 0f), new Vector3(1.8f, 0.1f, 1.8f), 0.02f);
            k.Cyl(_steel, new Vector3(0f, 1.47f, 0f), new Vector3(0f, 3.1f, 0f), 0.86f, -1f, 24, 0.12f);
            foreach (float y in new[] { 1.8f, 2.3f, 2.8f }) k.Ring(_steel, new Vector3(0f, y, 0f), Vector3.up, 0.87f, 0.03f, 24);
            k.Tube(_dark, 0.05f, new Vector3(-0.8f, 1.6f, 0f), new Vector3(-1.2f, 1.6f, 0f), new Vector3(-1.2f, 0.4f, 0f), new Vector3(-2f, 0.4f, 0f));
            Block(-47.6f, 119.6f, 1.9f, 3f, 1.9f);

            // Kitchen garden in the corner. One bed has been dug over lately
            k = Put(-40.9f, 119.2f, 0f, 0.03f);
            k.Box(_soil, new Vector3(0f, 0.03f, 0f), new Vector3(5.4f, 0.1f, 4.6f), 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_brick, new Vector3(0f, 0.07f, s * 2.35f), new Vector3(5.7f, 0.18f, 0.2f), 0.02f);
                k.Box(_brick, new Vector3(s * 2.78f, 0.07f, 0f), new Vector3(0.2f, 0.18f, 4.6f), 0.02f);
            }
            for (int i = 0; i < 21; i++)
            {
                var p = new Vector3(-2.2f + i % 7 * 0.72f, 0.08f, i / 7 == 0 ? -1.8f : i / 7 == 1 ? 1.7f : 2.05f);
                if (i / 7 == 2) k.Cyl(_woodLight, p, p + Vector3.up * 1.25f, 0.022f, -1f, 5);
                k.Ball(i % 3 == 0 ? _leafWarm : _leaf, p + Vector3.up * (i / 7 == 2 ? 0.75f : 0.14f), new Vector3(0.42f, i / 7 == 2 ? 0.8f : 0.34f, 0.42f), 8);
                if (i / 7 == 2 && i % 2 == 0) k.Ball(_red, p + new Vector3(0.12f, 0.7f, -0.18f), Vector3.one * 0.13f, 7);
            }
            foreach (var (x, z) in new[] { (-48f, NorthEnd), (-42f, NorthEnd) }) WallLife(Put(x, z), x < -45f ? 1 : 2);

            LampPost(new Vector3(-64.9f, 0f, 93.6f), new Vector3(-64.3f, 4.3f, 95.2f));
            LampPost(new Vector3(-38.9f, 0f, 110.4f), new Vector3(-40.9f, 4.3f, 111f));
            LampPost(new Vector3(-86.3f, 0f, 112.6f), new Vector3(-84.8f, 4.2f, 113f));
            LampPost(new Vector3(-46.6f, 0f, 93.6f), new Vector3(-46.2f, 4.3f, 95.4f));
            Wire(new Vector3(-25.3f, 6.6f, 100f), new Vector3(-49.7f, 3.6f, 104f), 1.4f);
        }

        private static void Bucket(float x, float z)
        {
            PropKit k = Put(x, z, 0f, 0.04f);
            k.Cyl(_teal, Vector3.zero, new Vector3(0f, 0.42f, 0f), 0.2f, 0.27f, 16);
            k.Cyl(_void, new Vector3(0f, 0.36f, 0f), new Vector3(0f, 0.39f, 0f), 0.23f, -1f, 14, 0f);
            k.Ring(_steel, new Vector3(0f, 0.42f, 0f), Vector3.up, 0.27f, 0.018f, 16);
        }

        /// <summary>Clothes on a rope between two posts. High enough to see the ground below.</summary>
        private static void WashingLine(float x0, float x1, float z)
        {
            foreach (float x in new[] { x0, x1 })
            {
                PropKit p = Put(x, z, 0f, 0.03f);
                p.Cyl(_dark, Vector3.zero, new Vector3(0f, 2.3f, 0f), 0.05f, -1f, 8);
                p.Box(_dark, new Vector3(0f, 2.25f, 0f), new Vector3(0.08f, 0.08f, 0.7f), 0.02f);
                Block(x, z, 0.16f, 2.2f, 0.16f);
            }
            Wire(new Vector3(x0, 2.28f, z), new Vector3(x1, 2.28f, z), 0.14f);
            int n = Mathf.RoundToInt((x1 - x0) / 0.95f);
            for (int i = 0; i < n; i++)
            {
                float x = x0 + (i + 0.5f) * (x1 - x0) / n, h = Rand(0.7f, 1.05f);
                Put(x, z).Box(Pick(_fabricRust, _fabricBlue, _fabricCream, _fabricSage), new Vector3(0f, 2.14f - h * 0.5f, 0f), new Vector3(Rand(0.55f, 0.8f), h, 0.04f), 0.015f, Quaternion.Euler(Rand(-5f, 5f), Rand(-4f, 4f), 0f));
            }
        }

        // ------------------------------------------------------------------ houses around the north

        private static float _middleFrom, _middleTo;            // what the first rows cover between the two avenues
        private static readonly float[] _sideTo = new float[2]; // how far north the rows beside the map reach, west and east

        private static void BuildNorthNeighbours()
        {
            _rng = new System.Random(1955);
            const float edge = 21.9f;
            foreach (float z in new[] { 95f, 107.5f })
                foreach (var (from, to) in new[] { (-edge, _middleFrom), (_middleTo, edge) })
                    if (to - from > 0.8f) House((from + to) * 0.5f, z, to - from - 0.1f, 11f, Rand(6.5f, 9f));
            HouseRow(-edge, edge, 118.8f, 11f, 6f, 9f);
            HouseRow(-edge, edge, 131f, 11f, 7f, 12f);
            for (int s = 0; s < 2; s++)
            {
                float side = s * 2f - 1f;
                for (float z = _sideTo[s]; z < 124f;)
                {
                    float d = Mathf.Min(Rand(5.5f, 8.5f), 126f - z);
                    if (126f - z - d < 3f) d = 126f - z;
                    House(side * 95f, z + d * 0.5f, 11f, d - 0.9f, Rand(5.5f, 9.5f), true);
                    House(side * 107.5f, z + d * 0.5f, 11.5f, d - 0.6f, Rand(6f, 11f));
                    z += d;
                }
            }
        }
    }
}
#endif
