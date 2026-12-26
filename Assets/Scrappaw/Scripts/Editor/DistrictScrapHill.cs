#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;

namespace Scrappaw.Editor
{
    // North-east: scrapyard with a walled mound, the forge on it and a steel lookout above everything.
    public static partial class DistrictBuilder
    {
        private const float ParapetHigh = 0.55f, RailHigh = 1.05f;
        private const int SeeOver = 2; // layer "Ignore Raycast": stops cats, but neither bullets nor eyes

        private static void BuildScrapHill()
        {
            _rng = new System.Random(1949);
            BuildScrapGround();
            BuildMound();
            BuildLookout();
            BuildForge();
            BuildMoundScrap();
            BuildLowerYard();
        }

        private static TerrainPiece Piece(string name) => System.Array.Find(HemChoCuLayout.Map.pieces, p => p.name == name);

        // ------------------------------------------------------------------ ground and mound

        private static void BuildScrapGround()
        {
            for (int i = 0; i < 16; i++) Mark(i % 3 == 0 ? _rustStain : _stain, i < 8 ? Rand(40f, 85f) : Rand(39.5f, 50f), i < 8 ? Rand(91f, 101f) : Rand(91f, 120f), Rand(2f, 4.4f), Rand(2f, 4.4f), Rand(0f, 360f), 0.004f);
            for (int i = 0; i < 7; i++) Mark(_wetPatch, i < 4 ? Rand(40f, 84f) : Rand(40f, 50f), i < 4 ? Rand(91f, 100f) : Rand(100f, 119f), Rand(2f, 3.8f), Rand(1.4f, 2.8f), Rand(0f, 360f), 0.002f);
            for (int i = 0; i < 12; i++) Mark(i % 2 == 0 ? _rustStain : _stain, Rand(54f, 74f), Rand(104.5f, 119f), Rand(2f, 4f), Rand(2f, 4f), Rand(0f, 360f), 0.004f);
            Mark(_wetPatch, 57f, 107.2f, 3f, 2f, 30f, 0.002f);
            Mark(_wetPatch, 71f, 106f, 2.6f, 1.6f, 100f, 0.002f);

            // Tin fence along the avenue with two wide gaps
            foreach (var (from, to) in new[] { (89.2f, 93f), (100f, 108f), (116f, 121.8f) }) TinFence(from, to, 38f, false);
            foreach (float z in new[] { 93.1f, 99.9f, 108.1f, 115.9f })
            {
                Put(38f, z).Box(_rust, new Vector3(0f, 1.5f, 0f), new Vector3(0.3f, 3f, 0.3f), 0.03f);
                Block(38f, z, 0.36f, 3f, 0.36f);
            }
            SignBoard(_boardScrapGate, 40.6f, 100.2f, 4.2f, 0.75f, 2.9f);
            foreach (float x in new[] { 39f, 42.2f }) Block(x, 100.3f, 0.18f, 2.8f, 0.18f);
        }

        /// <summary>Painted board on two posts, tipped up to the camera.</summary>
        private static void SignBoard(Material face, float x, float z, float w, float h, float y)
        {
            Quaternion tilt = Quaternion.Euler(30f, 0f, 0f);
            PropKit k = Put(x, z);
            foreach (float s in new[] { -1f, 1f }) k.Box(_dark, new Vector3(s * w * 0.38f, y * 0.5f, 0.1f), new Vector3(0.12f, y, 0.12f), 0.02f);
            k.Box(_woodDark, new Vector3(0f, y, 0f) + tilt * new Vector3(0f, 0f, 0.05f), new Vector3(w + 0.16f, h + 0.12f, 0.08f), 0.02f, tilt);
            k.Picture(face, new Vector3(0f, y, 0f), w, h, tilt);
        }

        private static void BuildMound()
        {
            Rect r = HemChoCuLayout.Mound;
            const float h = HemChoCuLayout.MoundHeight;
            Pavement(Put(r.center.x, r.center.y, 0f, h * 0.5f), new Vector3(r.width, h, r.height), _yard, false);
            Solid(new Vector3(r.center.x, h * 0.5f, r.center.y), new Vector3(r.width, h, r.height), "Street_Mound");

            // Retaining walls with a parapet that nobody can drop over
            TerrainPiece south = Piece("RampSouth"), west = Piece("RampWest");
            const float top = h + ParapetHigh, th = 0.5f, cheek = 0.3f;
            float gapS = south.size.x * 0.5f + cheek, gapW = west.size.x * 0.5f + cheek;
            void Retain(float x0, float x1, float z0, float z1)
            {
                var c = new Vector3((x0 + x1) * 0.5f, top * 0.5f, (z0 + z1) * 0.5f);
                var s = new Vector3(x1 - x0, top, z1 - z0);
                Wall(c, s, _brick, _wall, 3.1f);
                Solid(c, s, "Street_Solid");
            }
            Retain(r.xMin, south.center.x - gapS, r.yMin, r.yMin + th);
            Retain(south.center.x + gapS, r.xMax, r.yMin, r.yMin + th);
            Retain(r.xMin, r.xMin + th, r.yMin + th, west.center.y - gapW);
            Retain(r.xMin, r.xMin + th, west.center.y + gapW, r.yMax);
            for (int i = 0; i < 6; i++) Put(new[] { 54.4f, 56.2f, 67.2f, 71.8f, 76.2f, 81.6f }[i], r.yMin - 0.09f).Cyl(_dark, new Vector3(0f, 0.7f, 0.1f), new Vector3(0f, 0.64f, -0.16f), 0.1f, -1f, 12); // drains
            foreach (float x in new[] { 67.2f, 76.2f }) Put(x, r.yMin - 0.1f).Picture(_rustStain, new Vector3(0f, 0.36f, -0.01f), 0.7f, 0.8f);

            BuildRamp(south, cheek);
            BuildRamp(west, cheek);
        }

        /// <summary>Concrete ramp with walls on both sides, worked out from its piece in the layout.</summary>
        internal static void BuildRamp(TerrainPiece p, float cheek)
        {
            float rise = p.high - p.low, run = p.size.y, w = p.size.x, angle = Mathf.Atan2(rise, run) * Mathf.Rad2Deg, len = Mathf.Sqrt(rise * rise + run * run);
            Quaternion turn = Quaternion.Euler(0f, p.yaw, 0f), slope = turn * Quaternion.Euler(-angle, 0f, 0f);
            var mid = new Vector3(p.center.x, (p.low + p.high) * 0.5f, p.center.y);
            void Tilted(Vector3 offset, Vector3 size, string name)
            {
                BoxCollider box = Solid(mid + slope * offset, size, name);
                box.transform.rotation = slope;
            }
            Tilted(new Vector3(0f, -0.3f, 0f), new Vector3(w, 0.6f, len), "Street_Ramp");
            foreach (float s in new[] { -1f, 1f }) Tilted(new Vector3(s * (w + cheek) * 0.5f, 0f, 0f), new Vector3(cheek, ParapetHigh * 2f, len), "Street_Solid");

            // Drawn in a frame whose X climbs the ramp
            Vector3 foot = mid - turn * Vector3.forward * run * 0.5f;
            foot.y = p.low;
            PropKit k = K(mid).At(foot, turn * Quaternion.Euler(0f, -90f, 0f));
            Quaternion up = Quaternion.Euler(0f, 0f, angle);
            Vector3 On(float t, float lift, float z) => new Vector3(run * t, rise * t, z) + up * Vector3.up * lift;
            k.Prism(_yard, new[] { new Vector2(0f, -0.02f), new Vector2(run, -0.02f), new Vector2(run, rise), new Vector2(0f, 0.004f) }, 0f, w, 0f);
            for (int i = 1; i < 12; i++) k.Box(_joint, On(i / 12f, 0.004f, 0f), new Vector3(0.06f, 0.008f, w - 0.7f), 0f, up);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_hazard, On(0.5f, 0.006f, s * (w * 0.5f - 0.16f)), new Vector3(len, 0.012f, 0.22f), 0f, up);
                k.Prism(_brick, new[] { new Vector2(0f, 0f), new Vector2(run, 0f), new Vector2(run, rise + ParapetHigh), new Vector2(0f, ParapetHigh) }, s * (w + cheek) * 0.5f, cheek, 0.02f);
                k.Box(_wall, On(0.5f, ParapetHigh / Mathf.Cos(angle * Mathf.Deg2Rad) * Mathf.Cos(angle * Mathf.Deg2Rad) + 0.02f, s * (w + cheek) * 0.5f), new Vector3(len + 0.1f, 0.12f, cheek + 0.2f), 0.03f, up);
                k.Box(_brick, new Vector3(-0.05f, 0.42f, s * (w + cheek) * 0.5f), new Vector3(0.5f, 0.84f, 0.5f), 0.03f);
                k.Box(_wall, new Vector3(-0.05f, 0.88f, s * (w + cheek) * 0.5f), new Vector3(0.64f, 0.12f, 0.64f), 0.03f);
                k.Ball(_bulb, new Vector3(-0.05f, 1.04f, s * (w + cheek) * 0.5f), Vector3.one * 0.22f, 10);
            }
        }

        // ------------------------------------------------------------------ lookout

        private static void BuildLookout()
        {
            Rect r = HemChoCuLayout.Lookout;
            const float low = HemChoCuLayout.MoundHeight, high = HemChoCuLayout.LookoutHeight;
            TerrainPiece stairs = Piece("LookoutStairs");
            var mid = new Vector3(r.center.x, 0f, r.center.y);
            Solid(new Vector3(mid.x, high * 0.5f, mid.z), new Vector3(r.width, high, r.height), "Street_Lookout");

            // Sheets on a frame, steel deck on top
            PropKit k = Put(mid.x, mid.z, 0f, low);
            float h = high - low;
            k.Box(_dark, new Vector3(0f, h * 0.5f - 0.05f, 0f), new Vector3(r.width - 0.24f, h - 0.1f, r.height - 0.24f), 0.02f);
            for (int side = 0; side < 3; side++)
            {
                float len = side == 0 ? r.width : r.height, off = side == 0 ? r.height * 0.5f : r.width * 0.5f;
                k = K(mid).At(new Vector3(mid.x, low, mid.z), Quaternion.Euler(0f, side * 90f, 0f));
                int n = Mathf.RoundToInt(len / 0.5f);
                for (int i = 0; i < n; i++)
                {
                    float x = (i + 0.5f - n * 0.5f) * len / n;
                    Material m = (i + side * 3) % 9 == 4 ? _rust : (i + side) % 6 == 1 ? _rustPaint : _olive;
                    k.Box(m, new Vector3(x, h * 0.5f - 0.06f, -off + 0.06f), new Vector3(len / n - 0.01f, h - 0.16f, 0.05f), 0.01f);
                    k.Box(m, new Vector3(x, h * 0.5f - 0.06f, -off + 0.02f), new Vector3(0.17f, h - 0.16f, 0.07f), 0.02f);
                }
                for (int i = 0; i <= 4; i++) k.Box(_dark, new Vector3((i / 4f - 0.5f) * (len - 0.16f), h * 0.5f, -off), new Vector3(0.18f, h, 0.18f), 0.02f);
                k.Box(_hazard, new Vector3(0f, h - 0.12f, -off - 0.045f), new Vector3(len, 0.22f, 0.02f), 0f);
            }
            k = Put(mid.x, mid.z, 0f, high);
            for (int a = 0; a < 4; a++) for (int b = 0; b < 4; b++) k.Box(_tread, new Vector3((a - 1.5f) * r.width / 4f, -0.03f, (b - 1.5f) * r.height / 4f), new Vector3(r.width / 4f - 0.03f, 0.06f, r.height / 4f - 0.03f), 0.01f);

            // Railing all around except where the stairs arrive
            float from = stairs.center.y - stairs.size.x * 0.5f, to = stairs.center.y + stairs.size.x * 0.5f;
            Railing(new Vector3(r.xMin + 0.1f, high, r.yMin + 0.1f), new Vector3(r.xMax - 0.1f, high, r.yMin + 0.1f));
            Railing(new Vector3(r.xMax - 0.1f, high, r.yMin + 0.1f), new Vector3(r.xMax - 0.1f, high, r.yMax - 0.1f));
            Railing(new Vector3(r.xMin + 0.1f, high, r.yMax - 0.1f), new Vector3(r.xMax - 0.1f, high, r.yMax - 0.1f));
            Railing(new Vector3(r.xMin + 0.1f, high, r.yMin + 0.1f), new Vector3(r.xMin + 0.1f, high, from));
            Railing(new Vector3(r.xMin + 0.1f, high, to), new Vector3(r.xMin + 0.1f, high, r.yMax - 0.1f));
            BuildLookoutStairs(stairs);

            _base = high;
            GuardBooth(Put(83.5f, 118.5f, 0f, 1.4f));
            Block(83.5f, 118.5f, 4.2f, 2.8f, 4.2f);
            foreach (float x in new[] { 77.4f, 78.8f }) Sandbags(Put(x, 112.8f, 0f, 0.46f));
            Solid(new Vector3(78.1f, high + 0.45f, 112.8f), new Vector3(2.8f, 0.9f, 0.8f), "Street_Solid");
            k = Put(84.9f, 113.2f); // the log lies on this box
            k.Box(_olive, new Vector3(0f, 0.17f, 0f), new Vector3(0.9f, 0.34f, 0.6f), 0.03f);
            foreach (float s in new[] { -0.28f, 0.28f }) k.Box(_dark, new Vector3(s, 0.175f, 0f), new Vector3(0.08f, 0.355f, 0.63f), 0.01f);
            Solid(new Vector3(84.9f, high + 0.17f, 113.2f), new Vector3(0.9f, 0.34f, 0.6f), "Street_Solid");
            AmmoBox(K(new Vector3(80.4f, 0f, 112.7f)), new Vector3(80.4f, high, 112.7f), _olive);
            AmmoBox(K(new Vector3(80.8f, 0f, 112.6f)), new Vector3(80.8f, high, 112.6f), _dark);
            k = Put(76.7f, 120.3f); // searchlight
            k.Cyl(_dark, Vector3.zero, new Vector3(0f, 1.5f, 0f), 0.07f, -1f, 10);
            k.Cyl(_olive, new Vector3(0f, 1.62f, -0.2f), new Vector3(0f, 1.8f, 0.26f), 0.32f, 0.2f, 18);
            k.Cyl(_bulb, new Vector3(0f, 1.6f, -0.24f), new Vector3(0f, 1.61f, -0.21f), 0.28f, -1f, 18, 0f);
            _base = 0f;

            Quaternion tilt = Quaternion.Euler(24f, 0f, 0f);
            k = Put(81f, r.yMin - 0.32f, 0f, low + 1.24f);
            k.Box(_woodDark, tilt * new Vector3(0f, 0f, 0.05f), new Vector3(3.36f, 0.9f, 0.08f), 0.02f, tilt);
            k.Picture(_boardLookout, Vector3.zero, 3.2f, 0.8f, tilt);
            LampPost(new Vector3(85.4f, high, 115.6f), new Vector3(84.2f, high + 4.1f, 115.2f));
        }

        /// <summary>Steel rail between two points on one floor.</summary>
        internal static void Railing(Vector3 a, Vector3 b)
        {
            float len = Vector3.Distance(a, b);
            Quaternion turn = Quaternion.LookRotation(b - a) * Quaternion.Euler(0f, -90f, 0f);
            Vector3 mid = (a + b) * 0.5f;
            PropKit k = K(mid).At(mid, turn);
            int n = Mathf.Max(1, Mathf.RoundToInt(len / 1.3f));
            for (int i = 0; i <= n; i++) k.Box(_amber, new Vector3((i / (float)n - 0.5f) * len, RailHigh * 0.5f, 0f), new Vector3(0.08f, RailHigh, 0.08f), 0.015f);
            foreach (float y in new[] { 0.55f, RailHigh }) k.Cyl(_amber, new Vector3(-len * 0.5f, y, 0f), new Vector3(len * 0.5f, y, 0f), 0.04f, -1f, 8);
            k.Box(_dark, new Vector3(0f, 0.1f, 0f), new Vector3(len, 0.18f, 0.04f), 0.01f);
            BoxCollider box = Solid(mid + Vector3.up * RailHigh * 0.5f, new Vector3(len, RailHigh, 0.12f), "Street_Railing");
            box.transform.rotation = turn;
            box.gameObject.layer = SeeOver;
        }

        private static void BuildLookoutStairs(TerrainPiece p)
        {
            float rise = p.high - p.low, run = p.size.y, w = p.size.x, angle = Mathf.Atan2(rise, run) * Mathf.Rad2Deg, len = Mathf.Sqrt(rise * rise + run * run);
            Quaternion turn = Quaternion.Euler(0f, p.yaw, 0f), slope = turn * Quaternion.Euler(-angle, 0f, 0f);
            var mid = new Vector3(p.center.x, (p.low + p.high) * 0.5f, p.center.y);
            BoxCollider way = Solid(mid + slope * new Vector3(0f, -0.3f, 0f), new Vector3(w, 0.6f, len), "Street_Ramp");
            way.transform.rotation = slope;
            Vector3 foot = mid - turn * Vector3.forward * run * 0.5f;
            foot.y = p.low;
            Quaternion frame = turn * Quaternion.Euler(0f, -90f, 0f);
            foreach (float t in new[] { 0.55f, 0.8f }) // nobody crawls in below
                Solid(foot + frame * new Vector3(run * (t + 0.08f), rise * t * 0.45f, 0f), new Vector3(run * 0.25f, rise * t * 0.9f, w), "Street_Solid");

            PropKit k = K(mid).At(foot, frame);
            k.Prism(_dark, new[] { new Vector2(0.1f, 0f), new Vector2(run, 0f), new Vector2(run, rise - 0.14f), new Vector2(0.4f, 0f) }, 0f, w - 0.16f, 0f);
            const int steps = 11;
            for (int i = 0; i < steps; i++)
            {
                float t = (i + 0.5f) / steps;
                k.Box(_tread, new Vector3(run * t, rise * t - 0.02f, 0f), new Vector3(run / steps + 0.03f, 0.05f, w - 0.1f), 0.01f);
                k.Box(_hazard, new Vector3(run * (t - 0.42f / steps), rise * t + 0.008f, 0f), new Vector3(0.05f, 0.01f, w - 0.14f), 0f);
            }
            Quaternion up = Quaternion.Euler(0f, 0f, angle);
            foreach (float s in new[] { -1f, 1f })
            {
                float z = s * (w * 0.5f - 0.04f);
                k.Box(_olive, new Vector3(run * 0.5f, rise * 0.5f - 0.05f, z), new Vector3(len, 0.26f, 0.08f), 0.02f, up);
                for (int i = 0; i <= 4; i++) k.Box(_amber, new Vector3(run * i / 4f, rise * i / 4f + RailHigh * 0.5f, z), new Vector3(0.08f, RailHigh, 0.08f), 0.015f);
                foreach (float y in new[] { 0.55f, RailHigh }) k.Cyl(_amber, new Vector3(0f, y, z), new Vector3(run, rise + y, z), 0.04f, -1f, 8);
                BoxCollider rail = Solid(mid + slope * new Vector3(s * (w * 0.5f - 0.05f), RailHigh * 0.5f, 0f), new Vector3(0.1f, RailHigh, len), "Street_Railing");
                rail.transform.rotation = slope;
                rail.gameObject.layer = SeeOver;
            }
        }

        // ------------------------------------------------------------------ forge

        private static void BuildForge()
        {
            const float floor = HemChoCuLayout.MoundHeight;
            Rect all = HemChoCuLayout.Forge, roof = HemChoCuLayout.ForgeRoof;
            _base = floor;
            PropKit k = Put(all.center.x, all.center.y);
            k.Box(_brick, new Vector3(0f, 0.012f, 0f), new Vector3(all.width, 0.03f, all.height), 0f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_wall, new Vector3(s * all.width * 0.5f, 0.02f, 0f), new Vector3(0.3f, 0.06f, all.height + 0.3f), 0.015f);
                k.Box(_wall, new Vector3(0f, 0.02f, s * all.height * 0.5f), new Vector3(all.width, 0.06f, 0.3f), 0.015f);
            }
            for (int i = 0; i < 5; i++) K(new Vector3(60f, 0f, 116f)).Picture(_stain, new Vector3(Rand(56f, 64f), floor + 0.031f + i * 0.001f, Rand(114.6f, 118f)), Rand(2f, 3.4f), Rand(1.6f, 3f), Quaternion.Euler(90f, Rand(0f, 360f), 0f));

            // Tin roof over the back half
            foreach (float x in new[] { roof.xMin + 0.2f, roof.center.x + 1.6f, roof.xMax - 0.2f })
            {
                k = Put(x, roof.yMin + 0.2f);
                k.Box(_dark, new Vector3(0f, 1.55f, 0f), new Vector3(0.2f, 3.1f, 0.2f), 0.02f);
                k.Box(_wall, new Vector3(0f, 0.12f, 0f), new Vector3(0.44f, 0.24f, 0.44f), 0.03f);
                Solid(new Vector3(x, floor + 1.5f, roof.yMin + 0.2f), new Vector3(0.24f, 3f, 0.24f), "Street_Solid");
                Put(x, roof.yMax - 0.1f).Box(_dark, new Vector3(0f, 1.7f, 0f), new Vector3(0.2f, 3.4f, 0.2f), 0.02f);
            }
            k = Put(roof.center.x, roof.center.y, 0f, 3.2f);
            Quaternion fall = Quaternion.Euler(-5f, 0f, 0f);
            int sheets = 7;
            for (int i = 0; i < sheets; i++)
            {
                float w = roof.width / sheets, x = (i + 0.5f - sheets * 0.5f) * w, lift = i % 2 * 0.012f, longer = i == 2 ? 0.45f : i == 5 ? 0.25f : 0f;
                Material m = i == 4 ? _rust : i % 3 == 1 ? _rustPaint : _teal;
                k.Box(m, new Vector3(x, 0.08f + lift, -longer * 0.5f), new Vector3(w, 0.03f, roof.height + longer), 0f, fall);
                for (int r = 0; r < 5; r++) k.Box(m, new Vector3(x - w * 0.5f + (r + 0.5f) * w / 5f, 0.115f + lift, -longer * 0.5f), new Vector3(0.12f, 0.06f, roof.height + longer), 0.02f, fall);
            }
            foreach (float z in new[] { -roof.height * 0.5f + 0.2f, 0f, roof.height * 0.5f - 0.1f }) k.Box(_dark, new Vector3(0f, z * 0.087f - 0.02f, z), new Vector3(roof.width, 0.14f, 0.14f), 0.02f);
            k.Ring(_rubber, new Vector3(-3.6f, 0.3f, 0.5f), Vector3.up, 0.34f, 0.13f, 16);
            k.Ring(_rubber, new Vector3(4.4f, 0.24f, -0.7f), Vector3.up, 0.34f, 0.13f, 16);
            Neon("Forge", new Vector3(62.4f, floor + 4.25f, roof.yMin + 0.3f), 3.6f, 1.2f, 1.5f, floor + 3.1f, Palette.PropAwningWarm, 6f, 10f);

            // Fire: brick hearth with a hood, its light is the heart of the hill
            k = Put(57.4f, 119f);
            k.Box(_brick, new Vector3(0f, 0.5f, 0f), new Vector3(2.6f, 1f, 1.8f), 0.03f);
            k.Box(_wall, new Vector3(0f, 1.02f, 0f), new Vector3(2.76f, 0.12f, 1.96f), 0.03f);
            k.Box(_void, new Vector3(0f, 1.085f, -0.1f), new Vector3(1.7f, 0.02f, 1.1f), 0f);
            for (int i = 0; i < 22; i++) k.Ball(i % 3 == 0 ? _flame : _black, new Vector3(Rand(-0.72f, 0.72f), 1.1f + Rand(0f, 0.07f), Rand(-0.55f, 0.35f)), Vector3.one * Rand(0.14f, 0.26f), 6);
            k.Box(_brick, new Vector3(0f, 1.7f, 0.72f), new Vector3(2.6f, 1.3f, 0.36f), 0.03f);
            k.Cyl(_dark, new Vector3(0f, 2.05f, 0.35f), new Vector3(0f, 2.75f, 0.45f), 1.05f, 0.36f, 20);
            k.Cyl(_rust, new Vector3(0f, 2.7f, 0.45f), new Vector3(0f, 5.1f, 0.45f), 0.3f, -1f, 16);
            k.Cyl(_dark, new Vector3(0f, 5.1f, 0.45f), new Vector3(0f, 5.3f, 0.45f), 0.42f, 0.34f, 16);
            foreach (float s in new[] { -0.5f, 0.35f }) k.Cyl(_steel, new Vector3(s, 1.16f, -0.2f), new Vector3(s * 1.5f, 1.3f, -1.15f), 0.028f, -1f, 6); // irons in the fire
            Solid(new Vector3(57.4f, floor + 1.2f, 119f), new Vector3(2.7f, 2.4f, 1.9f), "Street_Solid");
            Light fire = PointLight("Forge_Fire", new Vector3(57.4f, floor + 1.7f, 118f), Palette.PropAwningWarm, 10f, 10f);
            fire.gameObject.AddComponent<LightFlicker>().flame = true;
            Particles("Forge_Sparks", new Vector3(57.4f, floor + 1.15f, 118.9f), new Vector3(1.2f, 0.01f, 0.6f), 7f, 1.3f, 1.4f, new Vector2(0.03f, 0.07f), Palette.LanternAmber, 1f, 0.5f);
            Particles("Forge_Smoke", new Vector3(57.4f, floor + 5.3f, 119.45f), new Vector3(0.3f, 0.01f, 0.3f), 5f, 4f, 0.9f, new Vector2(0.5f, 0.9f), Fade(Palette.SmokeGray, 0.16f), 3.2f);

            // Bellows, anvil on its stump, trough to cool the iron
            k = Put(55.1f, 118f, 90f);
            k.Box(_woodDark, new Vector3(0f, 0.5f, 0f), new Vector3(0.8f, 0.1f, 1f), 0.02f);
            k.Box(_fabricRust, new Vector3(0f, 0.72f, 0f), new Vector3(0.62f, 0.36f, 0.86f), 0.12f, Quaternion.Euler(6f, 0f, 0f));
            k.Box(_woodLight, new Vector3(0f, 0.95f, 0f), new Vector3(0.76f, 0.07f, 1f), 0.02f, Quaternion.Euler(10f, 0f, 0f));
            Solid(new Vector3(55.1f, floor + 0.5f, 118f), new Vector3(1f, 1f, 0.9f), "Street_Solid");
            k = Put(60.6f, 115.4f, 12f);
            k.Cyl(_woodDark, Vector3.zero, new Vector3(0f, 0.55f, 0f), 0.44f, 0.4f, 16);
            k.Ring(_steel, new Vector3(0f, 0.42f, 0f), Vector3.up, 0.42f, 0.03f, 18);
            k.Box(_dark, new Vector3(0f, 0.62f, 0f), new Vector3(0.6f, 0.14f, 0.4f), 0.03f);
            k.Box(_dark, new Vector3(0f, 0.76f, 0f), new Vector3(0.36f, 0.18f, 0.26f), 0.03f);
            k.Box(_steel, new Vector3(0f, 0.93f, 0f), new Vector3(0.86f, 0.18f, 0.36f), 0.02f);
            k.Cyl(_steel, new Vector3(0.4f, 0.93f, 0f), new Vector3(0.84f, 0.97f, 0f), 0.14f, 0.02f, 12);
            k.Box(_flame, new Vector3(-0.14f, 1.045f, 0.02f), new Vector3(0.44f, 0.05f, 0.09f), 0.01f, Quaternion.Euler(0f, 18f, 0f));
            Block(60.6f, 115.4f, 1f, 1f, 0.8f, 12f);
            k = Put(55f, 114.7f);
            k.Box(_woodDark, new Vector3(0f, 0.34f, 0f), new Vector3(0.9f, 0.66f, 1.6f), 0.03f);
            k.Box(_pond, new Vector3(0f, 0.665f, 0f), new Vector3(0.7f, 0.03f, 1.4f), 0f);
            foreach (float s in new[] { -0.5f, 0.5f }) k.Box(_steel, new Vector3(0f, 0.36f, s), new Vector3(0.94f, 0.08f, 0.08f), 0.01f);
            Solid(new Vector3(55f, floor + 0.35f, 114.7f), new Vector3(0.9f, 0.7f, 1.6f), "Street_Solid");

            // Bench with orders and parts, tools behind it, coal
            k = Put(63.4f, 118.5f);
            k.Box(_woodLight, new Vector3(0f, 0.92f, 0f), new Vector3(3.8f, 0.12f, 1f), 0.03f);
            foreach (float s in new[] { -1f, 1f }) foreach (float e in new[] { -0.36f, 0.36f }) k.Box(_dark, new Vector3(s * 1.7f, 0.43f, e), new Vector3(0.12f, 0.86f, 0.12f), 0.02f);
            k.Box(_dark, new Vector3(0f, 0.3f, 0f), new Vector3(3.5f, 0.06f, 0.8f), 0.01f);
            for (int i = 0; i < 3; i++) k.Box(i == 1 ? _teal : _card, new Vector3(-1f + i * 0.95f, 0.52f, 0f), new Vector3(0.7f, 0.38f, 0.6f), 0.03f);
            k.Box(_teal, new Vector3(0.25f, 1.1f, 0.16f), new Vector3(0.44f, 0.24f, 0.34f), 0.04f);
            foreach (float s in new[] { -0.06f, 0.1f }) k.Box(_steel, new Vector3(0.25f + s, 1.28f, 0.16f), new Vector3(0.1f, 0.18f, 0.36f), 0.02f);
            Hammer(k, new Vector3(-0.2f, 1.02f, -0.2f), 34f);
            Solid(new Vector3(63.4f, floor + 0.5f, 118.5f), new Vector3(3.8f, 1f, 1f), "Street_Solid");
            k = Put(65.4f, 115.6f, 90f); // rack of tools
            foreach (float s in new[] { -0.9f, 0.9f }) k.Box(_woodDark, new Vector3(s, 0.7f, 0f), new Vector3(0.12f, 1.4f, 0.4f), 0.02f);
            foreach (float y in new[] { 0.5f, 1.25f }) k.Box(_woodDark, new Vector3(0f, y, 0f), new Vector3(1.9f, 0.08f, 0.14f), 0.02f);
            for (int i = 0; i < 5; i++)
            {
                float x = -0.68f + i * 0.34f;
                k.Cyl(i % 2 == 0 ? _woodLight : _steel, new Vector3(x, 0.12f, -0.16f), new Vector3(x, 1.36f, -0.06f), 0.03f, -1f, 6);
                k.Box(i % 2 == 0 ? _dark : _steel, new Vector3(x, 1.42f, -0.06f), new Vector3(0.12f, 0.14f, 0.3f), 0.02f);
            }
            Solid(new Vector3(65.4f, floor + 0.7f, 115.6f), new Vector3(0.5f, 1.4f, 2f), "Street_Solid");
            k = Put(60.3f, 120.2f);
            for (int i = 0; i < 26; i++)
            {
                float a = i * 2.4f, d = 0.16f * Mathf.Sqrt(i);
                k.Ball(_black, new Vector3(Mathf.Cos(a) * d, 0.42f - d * 0.45f, Mathf.Sin(a) * d * 0.8f), Vector3.one * Rand(0.26f, 0.4f), 6);
            }
            Solid(new Vector3(60.3f, floor + 0.3f, 120.2f), new Vector3(1.5f, 0.6f, 1.3f), "Street_Solid");
            HangingLantern(new Vector3(63.6f, floor + 2.55f, 118f), below: true);
            _base = 0f;
        }

        private static void Hammer(PropKit k, Vector3 p, float yaw)
        {
            Quaternion q = Quaternion.Euler(0f, yaw, 0f);
            k.Cyl(_woodDark, p - q * Vector3.right * 0.34f, p + q * Vector3.right * 0.3f, 0.028f, -1f, 7);
            k.Box(_dark, p + q * Vector3.right * 0.32f, new Vector3(0.14f, 0.13f, 0.34f), 0.02f, q);
        }

        // ------------------------------------------------------------------ scrap above and below

        private static void BuildMoundScrap()
        {
            _base = HemChoCuLayout.MoundHeight;
            ScrapHeap(71.6f, 119.4f, 2.6f);
            Block(71.6f, 119.4f, 4f, 1.4f, 3.6f);
            WreckStack(79.6f, 107.7f, 84f, 2, _sea, _rustPaint);
            ScrapHeap(70.6f, 110.6f, 1.9f);
            Block(70.6f, 110.6f, 2.8f, 1f, 2.6f);
            Drums((53.5f, 104.5f), (54.4f, 104.2f), (53.4f, 105.4f));
            Block(53.8f, 104.7f, 1.8f, 1f, 1.8f);
            Tyres(53.2f, 116.3f, 3);
            Tyres(53.1f, 117.3f, 2);
            Block(53.1f, 116.8f, 0.9f, 1.1f, 1.9f);
            Pallets(73.2f, 105.8f, -6f);

            // Loose ground between flat stones
            PropKit k = Put(84.3f, 105.4f);
            k.Box(_soil, new Vector3(0f, 0.012f, 0f), new Vector3(3.6f, 0.03f, 3f), 0f, Quaternion.Euler(0f, -6f, 0f));
            for (int i = 0; i < 8; i++) k.Box(_yard, new Vector3(Mathf.Cos(i * 0.8f) * 1.8f, 0.03f, Mathf.Sin(i * 0.8f) * 1.5f), new Vector3(0.6f, 0.07f, 0.5f), 0.02f, Quaternion.Euler(Rand(-6f, 6f), Rand(0f, 90f), Rand(-6f, 6f)));
            LampPost(new Vector3(67.4f, _base, 108.4f), new Vector3(65.8f, _base + 4.3f, 108.8f));
            LampPost(new Vector3(75.2f, _base, 104.2f), new Vector3(76.4f, _base + 4.3f, 105.4f));
            _base = 0f;
            foreach (var (x, i) in new[] { (68.4f, 1), (74.4f, 2) }) WallLife(Put(x, NorthEnd, 0f, 1f), i);
        }

        private static void BuildLowerYard()
        {
            WreckStack(70.4f, 98.4f, 86f, 2, _teal, _amber);
            WreckStack(77.4f, 98f, 93f, 3, _cream, _olive, _rose);
            Container(Put(84.6f, 97.8f), _rustPaint);
            Block(84.6f, 97.8f, 3.2f, 3f, 8.8f);
            Car(Put(54.2f, 100.2f, 97f), _red, true);
            Block(54.2f, 100.2f, 2.4f, 1.5f, 4.8f, 97f);
            ScrapHeap(48.4f, 104.4f, 2.5f);
            Block(48.4f, 104.4f, 3.8f, 1.4f, 3.4f);
            Tyres(40f, 102.4f, 4);
            Tyres(40.9f, 102.9f, 2);
            Block(40.4f, 102.6f, 2f, 1.4f, 1.4f);
            Tyres(45.8f, 119.6f, 3);
            Block(45.8f, 119.6f, 1f, 1.1f, 1f);
            Drums((50.4f, 116.2f), (50.9f, 117f), (49.8f, 116.9f));
            Block(50.4f, 116.7f, 1.8f, 1f, 1.7f);
            Truck(Put(72.6f, 93.7f, 90f));
            Block(72.6f, 93.7f, 2.86f, 3f, 9f, 90f);
            foreach (var (x, z, yaw) in new[] { (51.6f, 94.6f, 8f), (55.4f, 93.6f, -14f) })
            {
                JerseyBarrier(Put(x, z, yaw));
                Block(x, z, 3.4f, 1.05f, 0.74f, yaw);
            }
            Pallets(80.4f, 93.6f, 5f);
            Handcart(Put(66.4f, 101.2f, 78f));
            Block(66.4f, 101.2f, 1.4f, 0.9f, 2.4f, 78f);
            Dumpster(Put(39.9f, 91.9f, 90f), _teal);
            Block(39.7f, 106.6f, 0.9f, 1.2f, 1.6f);
            Drums((39.7f, 106.2f), (39.6f, 107f));
            Block(39.9f, 91.9f, 2.4f, 1.3f, 1.5f, 90f);

            PropKit k = Put(41f, 119.4f, 0f, 0.03f);
            k.Box(_soil, new Vector3(0f, 0.008f, 0f), new Vector3(3.6f, 0.03f, 3.2f), 0f, Quaternion.Euler(0f, 8f, 0f));
            for (int i = 0; i < 8; i++) k.Box(_yard, new Vector3(Mathf.Cos(i * 0.8f) * 1.8f, 0.03f, Mathf.Sin(i * 0.8f) * 1.6f), new Vector3(0.6f, 0.06f, 0.5f), 0.02f, Quaternion.Euler(Rand(-6f, 6f), Rand(0f, 90f), Rand(-6f, 6f)));
            foreach (var (x, i) in new[] { (42.4f, 1), (47.2f, 2) }) WallLife(Put(x, NorthEnd), i);
            for (int i = 0; i < 3; i++) WallLife(Put(86.92f, 91.4f + i * 11.4f, 90f, i == 0 ? 0f : 1f), i);

            LampPost(new Vector3(56.4f, 0f, 102f), new Vector3(56.8f, 4.3f, 99.4f));
            LampPost(new Vector3(39f, 0f, 104.6f), new Vector3(41.4f, 4.3f, 105.2f));
            LampPost(new Vector3(81.4f, 0f, 101.8f), new Vector3(80.2f, 4.4f, 100.6f));
            LampPost(new Vector3(46.8f, 0f, 116.8f), new Vector3(45.4f, 4.3f, 115.6f));
            Wire(new Vector3(25.3f, 6.6f, 116.4f), new Vector3(54.4f, 5f, 119.8f), 1.5f);
        }
    }
}
#endif
