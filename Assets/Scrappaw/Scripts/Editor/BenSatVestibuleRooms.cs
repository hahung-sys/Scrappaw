#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The vestibule: floors, walls and doorways of all its rooms, the landing. The watch room and the hall: BenSatVestibuleRooms2.
    public static partial class BenSatBuilder
    {
        private const float VestHigh = 2.8f, VestSill = 1f, VestFloorTop = 0.03f, VestGap = 1.6f; // walls towards the camera are only a sill, doorways twice VestGap wide
        private enum VestFace { None, Brick, Mint, Tile }
        private static Material _vestTube, _vestTile, _vestChecker;

        private static void BuildVestibuleRooms()
        {
            _vestTube = Glow("Bulb_Lab", Color.Lerp(Palette.HeroCream, Palette.ArmorBlue, 0.22f), 1.9f);
            // The floors above, worn dull: under lamps this near the polish would burn white spots into them
            _vestTile = Surface("Tile_Worn", "WallTile", Palette.TileAged, 0.55f, 0.5f, 1f);
            _vestChecker = Surface("Checker_Worn", "Checker", Palette.HeroCream * 0.85f, 0.3f, 0.45f, 0.6f);
            Vector3 middle = BenSatLayout.Under(6f, -4f, 0f);
            Solid(middle + Vector3.down * 0.5f, new Vector3(68f, 1f, 32f), "Vestibule_Ground");
            VestPut(6f, -4f).Box(_earth, new Vector3(0f, -0.56f, 0f), new Vector3(150f, 1f, 130f), 0f); // black all around it
            VestFloors();
            VestWalls();
            VestGate(BenSatLayout.DoorWatch, true);
            VestGate(BenSatLayout.DoorHall, true);
            VestGate(BenSatLayout.DoorGas, true);
            VestGate(BenSatLayout.DoorStore, false);
            VestDrainGate(BenSatLayout.DoorDrain);
            VestLanding();
            VestWatchRoom();
            VestHall();
        }

        private static PropKit VestPut(float x, float z, float yaw = 0f, float y = 0f) => Put(BenSatLayout.Cellar.x + x, BenSatLayout.Cellar.y + z, yaw, y);
        private static void VestBlock(float x, float z, float w, float h, float d, float yaw = 0f) => Block(BenSatLayout.Cellar.x + x, BenSatLayout.Cellar.y + z, w, h, d, yaw);
        private static void VestMark(Material mat, float x, float z, float w, float d, float yaw, float lift = 0f) => VestPut(x, z).Picture(mat, new Vector3(0f, VestFloorTop + 0.006f + lift, 0f), w, d, Quaternion.Euler(90f, yaw, 0f));
        private static void VestPaper(float x, float z) => VestPut(x, z, Rand(0f, 360f)).Box(_paper, new Vector3(0f, VestFloorTop + 0.012f, 0f), new Vector3(0.24f, 0.006f, 0.34f), 0f);

        /// <summary>Hazard stripes in squares, because the picture does not repeat. It runs along local X of <paramref name="look"/> and is seen from its -Z.</summary>
        private static void VestStripes(PropKit k, Vector3 c, float length, float high, Quaternion look)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(length / high));
            float w = length / n;
            for (int i = 0; i < n; i++) k.Picture(_hazard, c + look * new Vector3((i + 0.5f - n * 0.5f) * w, 0f, 0f), w, high, look);
        }

        // ------------------------------------------------------------------ floors

        private static void VestFloors()
        {
            PropKit Lay(Rect r, Material mat)
            {
                PropKit k = VestPut(r.center.x, r.center.y);
                k.Box(mat, new Vector3(0f, VestFloorTop - 0.03f, 0f), new Vector3(r.width, 0.06f, r.height), 0f);
                return k;
            }
            void Grid(Rect r, float step) // joints of poured slabs
            {
                PropKit k = VestPut(r.center.x, r.center.y);
                int nx = Mathf.RoundToInt(r.width / step), nz = Mathf.RoundToInt(r.height / step);
                for (int i = 1; i < nx; i++) k.Box(_joint, new Vector3(i * r.width / nx - r.width * 0.5f, VestFloorTop, 0f), new Vector3(0.05f, 0.006f, r.height), 0f);
                for (int i = 1; i < nz; i++) k.Box(_joint, new Vector3(0f, VestFloorTop, i * r.height / nz - r.height * 0.5f), new Vector3(r.width, 0.006f, 0.05f), 0f);
            }
            Lay(BenSatLayout.Landing, _yard);
            Grid(BenSatLayout.Landing, 3f);
            Lay(BenSatLayout.WatchRoom, _vestChecker);
            Lay(BenSatLayout.Vestibule, _vestTile);
            Lay(BenSatLayout.Drain, _paving);
            Lay(BenSatLayout.GasWay, _yard);
            Grid(BenSatLayout.GasWay, 2f);
            Lay(BenSatLayout.Store, _vestTile);

            // Dirt of many years, thicker by the walls
            foreach (Rect r in new[] { BenSatLayout.Landing, BenSatLayout.WatchRoom, BenSatLayout.Vestibule, BenSatLayout.Drain, BenSatLayout.GasWay, BenSatLayout.Store })
            {
                int n = Mathf.RoundToInt(r.width * r.height / 26f);
                for (int i = 0; i < n; i++)
                {
                    float s = Rand(1.4f, 3f);
                    VestMark(i % 4 == 3 && r == BenSatLayout.Drain ? _wetPatch : i % 4 == 1 ? _rustStain : _stain, Rand(r.xMin + 1.4f, r.xMax - 1.4f), Rand(r.yMin + 1.2f, r.yMax - 1.2f), s, s * Rand(0.6f, 0.9f), Rand(0f, 180f), i % 5 * 0.001f);
                }
                foreach (float z in new[] { r.yMin + 0.55f, r.yMax - 0.55f })
                    for (float x = r.xMin + 1.2f; x < r.xMax - 1f; x += Rand(2f, 3.4f)) VestMark(_stain, x, z, 2.2f, 0.9f, Rand(-6f, 6f), 0.005f);
            }
        }

        // ------------------------------------------------------------------ walls

        private static void VestWalls()
        {
            const VestFace none = VestFace.None, brick = VestFace.Brick, mint = VestFace.Mint, tile = VestFace.Tile;
            Rect l = BenSatLayout.Landing, w = BenSatLayout.WatchRoom, h = BenSatLayout.Vestibule, d = BenSatLayout.Drain, g = BenSatLayout.GasWay, s = BenSatLayout.Store;
            const float e = 0.25f;
            // North of every room, as high as the rooms are
            VestWall(true, l.yMax, l.xMin - e, l.xMax, brick, none);
            VestWall(true, w.yMax, w.xMin, w.xMax, mint, none);
            VestWall(true, h.yMax, h.xMin - e, h.xMax + e, tile, none);
            VestWall(true, g.yMax, g.xMin + e, g.xMax - e, tile, none);
            VestWall(true, s.yMax, s.xMin - e, s.xMax + e, tile, none);
            // From west to east: first the face towards the west, then the one towards the east
            VestWall(false, l.xMin, l.yMin, l.yMax, none, brick);
            VestWall(false, w.xMin, w.yMin, BenSatLayout.DoorWatch.y - VestGap, brick, mint);
            VestWall(false, w.xMin, BenSatLayout.DoorWatch.y + VestGap, w.yMax, brick, mint);
            VestWall(false, h.xMin, h.yMin, BenSatLayout.DoorHall.y - VestGap, mint, tile);
            VestWall(false, h.xMin, BenSatLayout.DoorHall.y + VestGap, h.yMax, mint, tile);
            VestWall(false, h.xMax, h.yMin, BenSatLayout.DoorGas.y - VestGap, tile, tile);
            VestWall(false, h.xMax, BenSatLayout.DoorGas.y + VestGap, h.yMax, tile, tile);
            VestWall(false, s.xMin, s.yMin, BenSatLayout.DoorStore.y - VestGap, tile, tile);
            VestWall(false, s.xMin, BenSatLayout.DoorStore.y + VestGap, s.yMax, tile, tile);
            VestWall(false, s.xMax, s.yMin, s.yMax, tile, none);
            VestWall(false, d.xMin, d.yMin, d.yMax - e, none, brick);
            VestWall(false, d.xMax, d.yMin, d.yMax - e, brick, none);
            // South: one looks over them
            VestWall(true, l.yMin, l.xMin - e, l.xMax - e, brick, brick, true);
            VestWall(true, w.yMin, w.xMin - e, w.xMax, brick, mint, true);
            VestWall(true, h.yMin, h.xMin, BenSatLayout.DoorDrain.x - VestGap, brick, tile, true);
            VestWall(true, h.yMin, BenSatLayout.DoorDrain.x + VestGap, h.xMax + e, brick, tile, true);
            VestWall(true, g.yMin, g.xMin + e, g.xMax - e, brick, tile, true);
            VestWall(true, s.yMin, s.xMin - e, s.xMax + e, brick, tile, true);
            VestWall(true, d.yMin, d.xMin - e, d.xMax + e, brick, brick, true);
        }

        /// <summary>Old brick with a stone foot and coping like the houses above, dressed on both faces. A sill is low to the eye only.</summary>
        private static void VestWall(bool alongX, float line, float from, float to, VestFace a, VestFace b, bool sill = false)
        {
            const float thick = 0.5f;
            float high = sill ? VestSill : VestHigh, len = to - from, mid = (from + to) * 0.5f;
            Vector3 foot = BenSatLayout.Under(alongX ? mid : line, alongX ? line : mid, 0f);
            Vector3 Size(float y) => alongX ? new Vector3(len, y, thick) : new Vector3(thick, y, len);
            Wall(foot + Vector3.up * high * 0.5f, Size(high), _brick, _wall, 3.8f);
            Solid(foot + Vector3.up * VestHigh * 0.5f, Size(VestHigh), "Street_Solid"); // furniture and chests stand close to these on purpose
            float yaw = alongX ? 0f : 90f;
            if (a != VestFace.None) VestDress(Put(foot.x, foot.z, yaw), len, high, a);
            if (b != VestFace.None) VestDress(Put(foot.x, foot.z, yaw + 180f), len, high, b);
        }

        /// <summary>One face of a wall; the kit stands in the middle of the wall and looks out of it to its -Z.</summary>
        private static void VestDress(PropKit k, float len, float high, VestFace kind)
        {
            const float face = -0.25f;
            float half = len * 0.5f, top = high - 0.06f;
            bool sill = high < 2f;
            void Patch(Material mat, float x, float y, float w, float h, float deep) // torn edge made of courses
            {
                int rows = Mathf.Max(2, Mathf.RoundToInt(h / 0.145f));
                for (int i = 0; i < rows; i++)
                {
                    float in1 = Rand(0f, 0.22f), in2 = Rand(0f, 0.22f), ww = Mathf.Max(0.2f, w - in1 - in2);
                    k.Box(mat, new Vector3(x + (in1 - in2) * 0.5f, y + (i + 0.5f - rows * 0.5f) * 0.145f, face - deep * 0.5f), new Vector3(ww, 0.143f, deep), 0.008f);
                }
            }
            if (kind == VestFace.Brick)
            {
                for (int i = 0; i < Mathf.RoundToInt(len * (sill ? 1.2f : 2.6f)); i++) // bricks that stand out, and dark ones
                    k.Box(i % 3 == 0 ? _quarryDark : _brick, new Vector3(Rand(-half + 0.3f, half - 0.3f), 0.5f + Mathf.Floor(Rand(0f, (top - 0.55f) / 0.145f)) * 0.145f, face - 0.008f), new Vector3(0.26f, 0.12f, 0.03f), 0.012f);
                if (!sill) for (float x = -half + 1.2f; x < half - 0.8f; x += Rand(1.9f, 3.2f)) Patch(_plaster, x, Rand(1.5f, 2.1f), Rand(0.8f, 1.6f), Rand(0.5f, 1f), 0.026f); // what is left of the plaster
            }
            else
            {
                bool mint = kind == VestFace.Mint;
                float dado = sill ? top - 0.02f : mint ? 1.42f : 1.68f;
                k.Box(mint ? _mint : _tile, new Vector3(0f, (0.4f + dado) * 0.5f, face - 0.02f), new Vector3(len - 0.02f, dado - 0.4f, 0.05f), 0.006f);
                if (!sill)
                {
                    k.Box(mint ? _woodDark : _steel, new Vector3(0f, dado + 0.03f, face - 0.03f), new Vector3(len, 0.08f, 0.09f), 0.015f);
                    if (mint) k.Box(_plaster, new Vector3(0f, (dado + top) * 0.5f, face - 0.012f), new Vector3(len - 0.02f, top - dado, 0.03f), 0.005f);
                    else k.Box(_sea, new Vector3(0f, dado + 0.2f, face - 0.008f), new Vector3(len - 0.02f, 0.14f, 0.02f), 0.004f);
                }
                // Where tiles and plaster have come off
                for (float x = -half + Rand(0.8f, 1.8f); x < half - 0.6f; x += Rand(1.8f, 3.4f))
                {
                    if (!sill && mint) Patch(_brick, x, Rand(1.8f, 2.4f), Rand(0.5f, 1.1f), 0.3f, 0.034f);
                    else if (!mint)
                        for (int i = 0; i < 4; i++) k.Box(i == 1 ? _brick : _wall, new Vector3(x + i % 2 * 0.2f, (sill ? 0.55f : Rand(0.6f, 1.4f)) + i / 2 * 0.2f, face - 0.034f), new Vector3(0.19f, 0.19f, 0.026f), 0.004f);
                }
            }
            for (float x = -half + Rand(0.6f, 1.6f); x < half - 0.7f; x += Rand(1.6f, 2.8f))
                k.Picture(Rand(0f, 1f) < 0.55f ? _stain : _rustStain, new Vector3(x, sill ? 0.6f : Rand(0.9f, 2f), face - 0.052f - Rand(0f, 0.004f)), Rand(0.8f, 1.3f), sill ? 0.6f : Rand(0.8f, 1.4f));
            if (sill || len < 3f) return;
            // Cables in clips under the coping
            foreach (var (y, r, mat) in new[] { (2.5f, 0.028f, _black), (2.42f, 0.02f, _rustPaint) }) k.Cyl(mat, new Vector3(-half + 0.1f, y, face - 0.1f), new Vector3(half - 0.1f, y, face - 0.1f), r, -1f, 6, 0f);
            for (float x = -half + 0.5f; x < half; x += 1.3f) k.Box(_dark, new Vector3(x, 2.46f, face - 0.07f), new Vector3(0.07f, 0.2f, 0.14f), 0.01f);
        }

        // ------------------------------------------------------------------ doorways

        /// <summary>Steel frame in a wall along Z. With leaves: two heavy doors that stand open on its eastern side.</summary>
        private static void VestGate(Vector2 at, bool leaves)
        {
            PropKit k = VestPut(at.x, at.y, 90f); // local X runs to the south, -Z looks west
            foreach (float s in new[] { -1f, 1f })
            {
                float x = s * (VestGap - 0.12f);
                k.Box(_steel, new Vector3(x, 1.4f, 0f), new Vector3(0.26f, 2.8f, 0.72f), 0.03f);
                k.Box(_dark, new Vector3(x, 0.14f, 0f), new Vector3(0.34f, 0.28f, 0.82f), 0.03f);
                foreach (float f in new[] { -1f, 1f })
                {
                    Quaternion look = f < 0f ? Quaternion.identity : Quaternion.Euler(0f, 180f, 0f);
                    VestStripes(k, new Vector3(x, 1.3f, f * 0.366f), 1.9f, 0.2f, look * Quaternion.Euler(0f, 0f, 90f));
                    foreach (float y in new[] { 0.42f, 2.34f }) k.Ball(_dark, new Vector3(x, y, f * 0.365f), new Vector3(0.08f, 0.08f, 0.04f), 6);
                }
            }
            k.Box(_steel, new Vector3(0f, 2.62f, 0f), new Vector3(VestGap * 2f, 0.3f, 0.66f), 0.03f);
            k.Box(_dark, new Vector3(0f, 2.8f, 0f), new Vector3(VestGap * 2f + 0.3f, 0.1f, 0.8f), 0.03f);
            VestStripes(k, new Vector3(0f, 2.856f, 0f), 2.6f, 0.26f, FaceUp); // the camera looks down on it
            k.Box(_tread, new Vector3(0f, VestFloorTop + 0.004f, 0f), new Vector3(VestGap * 2f - 0.3f, 0.03f, 0.9f), 0.006f);
            foreach (float f in new[] { -0.56f, 0.56f }) VestStripes(k, new Vector3(0f, VestFloorTop + 0.012f, f), VestGap * 2f - 0.4f, 0.2f, FaceUp);
            k.Cyl(_dark, new Vector3(0f, 2.84f, 0f), new Vector3(0f, 2.92f, 0f), 0.13f, 0.1f, 12);
            k.Ball(_bulbCool, new Vector3(0f, 2.94f, 0f), new Vector3(0.18f, 0.16f, 0.18f), 9);
            if (!leaves) return;
            foreach (float s in new[] { -1f, 1f }) // leaves folded back against the wall
            {
                float x = s * (VestGap + 0.86f);
                const float z = 0.42f;
                k.Box(_steel, new Vector3(x, 1.24f, z), new Vector3(1.5f, 2.36f, 0.12f), 0.03f);
                foreach (float y in new[] { 0.3f, 1.24f, 2.2f }) k.Box(_dark, new Vector3(x, y, z + 0.07f), new Vector3(1.44f, 0.12f, 0.05f), 0.015f);
                foreach (float a in new[] { -0.68f, 0.68f }) k.Box(_dark, new Vector3(x + a, 1.24f, z + 0.07f), new Vector3(0.1f, 2.3f, 0.05f), 0.015f);
                k.Box(_glass, new Vector3(x, 1.76f, z + 0.07f), new Vector3(0.62f, 0.44f, 0.05f), 0.05f);
                VestStripes(k, new Vector3(x, 0.62f, z + 0.066f), 1.2f, 0.3f, Quaternion.Euler(0f, 180f, 0f));
                foreach (float y in new[] { 0.5f, 1.96f }) k.Cyl(_dark, new Vector3(s * (VestGap + 0.08f), y - 0.14f, 0.38f), new Vector3(s * (VestGap + 0.08f), y + 0.14f, 0.38f), 0.06f, -1f, 9);
                k.Tube(_steel, 0.026f, new Vector3(x + s * 0.5f, 1.02f, z + 0.08f), new Vector3(x + s * 0.5f, 1.02f, z + 0.18f), new Vector3(x + s * 0.5f, 1.44f, z + 0.18f), new Vector3(x + s * 0.5f, 1.44f, z + 0.08f));
            }
        }

        /// <summary>The way home: low posts, or they would hide the cat between them. Green lamps on both.</summary>
        private static void VestDrainGate(Vector2 at)
        {
            Material go = Glow("Bulb_Go", Palette.ExtractGreen, 1.8f);
            PropKit k = VestPut(at.x, at.y);
            foreach (float s in new[] { -1f, 1f })
            {
                float x = s * (VestGap - 0.1f);
                k.Box(_steel, new Vector3(x, 0.66f, 0f), new Vector3(0.24f, 1.32f, 0.7f), 0.03f);
                k.Box(_dark, new Vector3(x, 1.35f, 0f), new Vector3(0.34f, 0.1f, 0.8f), 0.02f);
                VestStripes(k, new Vector3(x, 0.72f, -0.356f), 0.9f, 0.18f, Quaternion.Euler(0f, 0f, 90f));
                k.Ball(go, new Vector3(x, 1.5f, 0f), Vector3.one * 0.24f, 10);
                for (int i = 0; i < 2; i++) k.Ring(_dark, new Vector3(x, 1.5f, 0f), Quaternion.Euler(0f, i * 90f, 0f) * Vector3.right, 0.15f, 0.014f, 12);
            }
            k.Box(_tread, new Vector3(0f, VestFloorTop + 0.004f, 0f), new Vector3(VestGap * 2f - 0.3f, 0.03f, 0.9f), 0.006f);
            foreach (float f in new[] { -0.56f, 0.56f }) VestStripes(k, new Vector3(0f, VestFloorTop + 0.012f, f), VestGap * 2f - 0.4f, 0.2f, FaceUp);
            for (int i = 0; i < 3; i++) // arrows to it
                foreach (float s in new[] { -1f, 1f }) k.Box(_green, new Vector3(s * 0.26f, VestFloorTop + 0.004f, 1.3f + i * 0.55f), new Vector3(0.78f, 0.01f, 0.2f), 0f, Quaternion.Euler(0f, -s * 45f, 0f));
        }

        // ------------------------------------------------------------------ lamps

        /// <summary>Lamps on one wire between two walls. The light itself stands higher than they do, or it would burn a white spot into the tiles.</summary>
        private static void VestLamps(float z, float west, float east, float power, float range, params float[] at)
        {
            Vector3 last = BenSatLayout.Under(west, z, 3.25f), end = BenSatLayout.Under(east, z, 3.25f);
            foreach (Vector3 top in new[] { last, end }) K(top).Cyl(_dark, new Vector3(top.x, VestHigh, top.z), top, 0.045f, -1f, 7);
            foreach (float x in at)
            {
                Vector3 p = BenSatLayout.Under(x, z, 2.86f);
                Wire(last, p + new Vector3(-0.72f, 0.14f, 0f), 0.05f);
                last = p + new Vector3(0.72f, 0.14f, 0f);
                VestLamp(p);
                PointLight("Vestibule_Lamp", BenSatLayout.Under(x, z, 4.3f), Color.Lerp(Palette.HeroCream, Palette.ArmorBlue, 0.3f), power, range);
            }
            Wire(last, end, 0.05f);
        }

        /// <summary>Two cold tubes under an enamel shade. Seen from above they show on both sides of it.</summary>
        private static void VestLamp(Vector3 p)
        {
            PropKit k = K(p).At(p, Quaternion.identity);
            k.Box(_sea, Vector3.zero, new Vector3(1.9f, 0.07f, 0.24f), 0.02f);
            k.Box(_dark, new Vector3(0f, 0.06f, 0f), new Vector3(1.5f, 0.09f, 0.12f), 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_dark, new Vector3(s * 0.92f, -0.03f, 0f), new Vector3(0.1f, 0.12f, 0.5f), 0.02f);
                k.Cyl(_vestTube, new Vector3(-0.86f, -0.04f, s * 0.18f), new Vector3(0.86f, -0.04f, s * 0.18f), 0.045f, -1f, 8);
            }
        }

        // ------------------------------------------------------------------ landing

        private static void VestLanding()
        {
            Rect r = BenSatLayout.Landing;
            float wall = r.yMax - 0.25f, west = r.xMin + 0.25f;
            VestLadder(BenSatLayout.Ladder.x, wall);
            VestLamps(0.6f, r.xMin, r.xMax, 34f, 15f, -20f);

            // Suits of those who come through here, their lockers, a place to wash
            PropKit k = VestPut(west, 4.6f, -90f);
            k.Box(_woodDark, new Vector3(0f, 1.98f, -0.06f), new Vector3(2.5f, 0.16f, 0.08f), 0.02f);
            for (int i = 0; i < 3; i++) VestSuit(k, new Vector3(-0.82f + i * 0.82f, 0f, -0.24f), i == 1);
            VestBlock(west + 0.24f, 4.6f, 0.48f, 1.9f, 2.4f);
            k = VestPut(west + 0.32f, 1.5f, -90f);
            VestLockers(k, 4, 2);
            VestBlock(west + 0.32f, 1.5f, 0.64f, 2f, 2.7f);
            VestSink(west + 0.3f, -2.6f);
            VestShower(-21.4f, -1.9f);

            // Goods for below: army boxes with the number, drums, a bench to pull the boots on
            foreach (var (x, z, y, yaw) in new[] { (-24.2f, -5.1f, 0f, 3f), (-24.05f, -5.12f, 0.5f, -4f) }) VestLongBox(x, z, y, yaw);
            VestBlock(-24.1f, -5.1f, 1.95f, 1.05f, 0.9f);
            foreach (var (x, z, mat) in new[] { (-22.1f, -5.2f, _amber), (-21.2f, -5.25f, _sea), (-21.65f, -4.55f, _amber) }) VestDrum(x, z, mat);
            VestBlock(-21.65f, -4.95f, 1.7f, 1.05f, 1.4f);
            Bench(BenSatLayout.Cellar.x - 18.4f, BenSatLayout.Cellar.y - 5.1f, 0f);
            foreach (float s in new[] { -0.5f, -0.24f, 0.4f, 0.66f }) VestPut(-18.4f + s, -4.55f, 10f * s).Box(_black, new Vector3(0f, 0.18f, 0f), new Vector3(0.17f, 0.32f, 0.28f), 0.05f); // rubber boots
            VestPipes(-20.75f, wall, 2.2f, 90f);

            // Fuses and bottles in the south-eastern corner
            k = VestPut(r.xMax - 0.42f, -4.1f, 90f);
            k.Box(_sea, new Vector3(0f, 1.24f, 0f), new Vector3(1.5f, 1.5f, 0.3f), 0.03f);
            k.Box(_dark, new Vector3(0f, 2.02f, 0f), new Vector3(1.6f, 0.07f, 0.4f), 0.02f);
            foreach (float s in new[] { -0.38f, 0.38f })
            {
                k.Box(_cream, new Vector3(s, 1.3f, -0.16f), new Vector3(0.62f, 1.2f, 0.03f), 0.01f);
                PowerDial(k, new Vector3(s, 1.7f, -0.175f), Quaternion.identity, 0.13f, s * 200f);
                for (int i = 0; i < 8; i++) k.Box(i == 5 ? _tail : i % 3 == 0 ? _amber : _black, new Vector3(s - 0.21f + i % 4 * 0.14f, 1.36f - i / 4 * 0.3f, -0.19f), new Vector3(0.08f, 0.18f, 0.06f), 0.012f);
                k.Tube(_black, 0.04f, new Vector3(s, 0.5f, 0.04f), new Vector3(s, 0.1f, 0.06f), new Vector3(s + 0.5f, 0.07f, -0.1f));
            }
            VoltSign(k, new Vector3(0f, 0.78f, -0.17f), Quaternion.identity, 0.16f);
            VestBlock(r.xMax - 0.42f, -4.1f, 0.36f, 2f, 1.5f);
            k = VestPut(-14.65f, -5.45f);
            foreach (var (x, z, mat) in new[] { (-0.5f, 0.02f, _sea), (0f, -0.04f, _red) }) GasBottle(k, new Vector3(x, 0f, z), mat);
            VestBlock(-14.9f, -5.45f, 0.95f, 1.5f, 0.45f);

            // A line nobody crosses without a suit
            k = VestPut(-16.2f, 0f, 90f);
            foreach (float s in new[] { -1f, 1f }) VestStripes(k, new Vector3(s * 1.7f, VestFloorTop + 0.012f, 0f), 1f, 0.2f, FaceUp);
            VestPut(-19f, 0f).Box(_amber, new Vector3(0f, VestFloorTop + 0.003f, -1.2f), new Vector3(5.2f, 0.008f, 0.1f), 0f);
            VestPut(-19f, 0f).Box(_amber, new Vector3(0f, VestFloorTop + 0.003f, 1.2f), new Vector3(5.2f, 0.008f, 0.1f), 0f);
            Stamp(VestPut(-18.6f, 0f), RedCase, new Vector3(0f, VestFloorTop + 0.006f, 0f), FaceUp, 0.95f, _amber);
            foreach (var (x, z) in new[] { (-20.2f, -3.6f), (-17.2f, -2.8f), (-23.6f, 0.4f), (-15.6f, 1.4f) }) VestPaper(x, z);
        }

        /// <summary>Way up: rungs on the wall in a cage, evening light from the open hatch on it.</summary>
        private static void VestLadder(float x, float wall)
        {
            PropKit k = VestPut(x, wall);
            const float z = -0.34f, up = 3.9f;
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_steel, new Vector3(s * 0.42f, up * 0.5f, z), new Vector3(0.09f, up, 0.12f), 0.015f);
                foreach (float y in new[] { 0.5f, 1.6f, 2.6f }) k.Box(_dark, new Vector3(s * 0.42f, y, z * 0.5f), new Vector3(0.07f, 0.09f, -z), 0.01f);
                VestStripes(k, new Vector3(s * 0.74f, 1.3f, -0.012f), 1.9f, 0.2f, Quaternion.Euler(0f, 0f, 90f));
            }
            for (int i = 0; i < 12; i++) k.Cyl(i % 4 == 0 ? _amber : _steel, new Vector3(-0.42f, 0.3f + i * 0.3f, z), new Vector3(0.42f, 0.3f + i * 0.3f, z), 0.032f, -1f, 8);
            foreach (float y in new[] { 2.5f, 3.1f, 3.7f }) // hoops that keep one from falling
            {
                var hoop = new Vector3[7];
                for (int i = 0; i < 7; i++) hoop[i] = new Vector3(-Mathf.Cos(Mathf.PI * i / 6f) * 0.44f, y, z - Mathf.Sin(Mathf.PI * i / 6f) * 0.62f);
                k.Tube(_amber, 0.022f, hoop);
            }
            foreach (float a in new[] { -0.3f, 0f, 0.3f }) k.Cyl(_amber, new Vector3(a, 2.5f, z - (a == 0f ? 0.62f : 0.47f)), new Vector3(a, 3.7f, z - (a == 0f ? 0.62f : 0.47f)), 0.018f, -1f, 6);
            k.Box(_tread, new Vector3(0f, VestFloorTop + 0.006f, -0.8f), new Vector3(1.6f, 0.03f, 1.5f), 0.006f);
            VestStripes(k, new Vector3(0f, VestFloorTop + 0.024f, -1.46f), 1.6f, 0.18f, FaceUp);
            foreach (float s in new[] { -1f, 1f }) VestStripes(k, new Vector3(s * 0.72f, VestFloorTop + 0.024f, -0.72f), 1.3f, 0.16f, Quaternion.Euler(90f, 90f, 0f));
            // Sign with an arrow
            Quaternion tilt = Quaternion.Euler(26f, 0f, 0f);
            var c = new Vector3(-1.25f, 2.1f, -0.2f);
            k.Box(_dark, c, new Vector3(0.62f, 0.62f, 0.05f), 0.02f, tilt);
            k.Box(_green, c + tilt * new Vector3(0f, 0f, -0.025f), new Vector3(0.54f, 0.54f, 0.03f), 0.01f, tilt);
            k.Box(_cream, c + tilt * new Vector3(0f, -0.07f, -0.045f), new Vector3(0.1f, 0.28f, 0.02f), 0f, tilt);
            foreach (float s in new[] { -1f, 1f }) k.Box(_cream, c + tilt * new Vector3(s * 0.08f, 0.09f, -0.045f), new Vector3(0.27f, 0.09f, 0.02f), 0f, tilt * Quaternion.Euler(0f, 0f, -s * 45f));
            foreach (float turn in new[] { -24f, 24f }) k.Picture(_shaft, new Vector3(0f, 1.9f, -0.72f), 1.5f, 3.7f, Quaternion.Euler(0f, turn, 0f));
            VestBlock(x, wall - 0.2f, 1.1f, 2.8f, 0.4f);
        }

        /// <summary>Yellow suit with hood and glass, on a hook; the wall is behind it.</summary>
        private static void VestSuit(PropKit k, Vector3 p, bool mask)
        {
            k.Tube(_steel, 0.02f, p + new Vector3(0f, 1.98f, 0.14f), p + new Vector3(0f, 1.98f, 0f), p + new Vector3(0f, 1.86f, 0f));
            k.Box(_amber, p + new Vector3(0f, 1.12f, 0f), new Vector3(0.46f, 0.7f, 0.24f), 0.09f);
            k.Ball(_amber, p + new Vector3(0f, 1.66f, 0f), new Vector3(0.36f, 0.42f, 0.3f), 11);
            k.Box(_carGlass, p + new Vector3(0f, 1.66f, -0.13f), new Vector3(0.24f, 0.16f, 0.06f), 0.03f);
            k.Box(_black, p + new Vector3(0f, 0.9f, 0f), new Vector3(0.48f, 0.06f, 0.26f), 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_amber, p + new Vector3(s * 0.24f, 1.4f, 0f), p + new Vector3(s * 0.32f, 0.86f, -0.02f), 0.08f, 0.07f, 9);
                k.Ball(_black, p + new Vector3(s * 0.33f, 0.8f, -0.02f), new Vector3(0.14f, 0.17f, 0.13f), 7);
                k.Cyl(_amber, p + new Vector3(s * 0.12f, 0.84f, 0f), p + new Vector3(s * 0.13f, 0.34f, 0f), 0.11f, 0.09f, 9);
                k.Box(_black, p + new Vector3(s * 0.13f, 0.2f, -0.03f), new Vector3(0.17f, 0.32f, 0.27f), 0.05f);
            }
            k.Box(_cream, p + new Vector3(0.1f, 1.28f, -0.125f), new Vector3(0.16f, 0.1f, 0.012f), 0f);
            if (!mask) return;
            k.Cyl(_black, p + new Vector3(0f, 1.5f, -0.14f), p + new Vector3(0f, 1.46f, -0.26f), 0.08f, -1f, 12);
            k.Cyl(_steel, p + new Vector3(0f, 1.46f, -0.26f), p + new Vector3(0f, 1.455f, -0.28f), 0.06f, -1f, 12);
        }

        /// <summary>Row of steel lockers, 0.66 m each, their backs to the wall. One stands open (-1: none).</summary>
        private static void VestLockers(PropKit k, int n, int open)
        {
            float w = n * 0.66f;
            k.Box(_dark, new Vector3(0f, 0.06f, 0f), new Vector3(w, 0.12f, 0.56f), 0.01f);
            k.Box(_sea, new Vector3(0f, 1.03f, 0.03f), new Vector3(w, 1.84f, 0.52f), 0.02f);
            k.Box(_dark, new Vector3(0f, 1.97f, 0f), new Vector3(w + 0.06f, 0.06f, 0.64f), 0.02f);
            for (int i = 0; i < n; i++)
            {
                float x = (i + 0.5f) * 0.66f - w * 0.5f;
                Quaternion q = Quaternion.identity;
                var hinge = new Vector3(x - 0.31f, 1.03f, -0.25f);
                if (i == open)
                {
                    q = Quaternion.Euler(0f, 108f, 0f);
                    k.Box(_void, new Vector3(x, 1.03f, -0.234f), new Vector3(0.58f, 1.76f, 0.01f), 0f);
                    k.Box(_fabricCream, new Vector3(x, 1.2f, -0.25f), new Vector3(0.34f, 0.9f, 0.05f), 0.02f, Quaternion.Euler(0f, 0f, 2f));
                    k.Box(_steel, new Vector3(x, 1.74f, -0.25f), new Vector3(0.56f, 0.03f, 0.04f), 0f);
                }
                Vector3 On(float a, float b, float c) => hinge + q * new Vector3(a, b, c);
                k.Box(_teal, On(0.31f, 0f, -0.02f), new Vector3(0.61f, 1.78f, 0.04f), 0.015f, q);
                for (int j = 0; j < 4; j++) k.Box(_dark, On(0.31f, 0.7f - j * 0.07f, -0.045f), new Vector3(0.34f, 0.025f, 0.012f), 0f, q);
                k.Box(_steel, On(0.52f, 0.02f, -0.06f), new Vector3(0.05f, 0.18f, 0.05f), 0.012f, q);
                k.Box(_cream, On(0.31f, 0.32f, -0.043f), new Vector3(0.2f, 0.13f, 0.012f), 0f, q);
                Stamp(k, (i + 1).ToString(), On(0.31f, 0.32f, -0.052f), q, 0.09f, _black);
            }
            k.Box(_card, new Vector3(-w * 0.28f, 2.14f, 0.04f), new Vector3(0.56f, 0.28f, 0.42f), 0.02f, Quaternion.Euler(0f, 9f, 0f));
            VestCase(k, new Vector3(w * 0.22f, 2f, 0f), -6f, _olive);
        }

        /// <summary>Flat case with corners of steel and the number on its lid.</summary>
        private static void VestCase(PropKit k, Vector3 p, float yaw, Material paint)
        {
            Matrix4x4 was = k.Frame;
            k.Shift(p, Quaternion.Euler(0f, yaw, 0f));
            k.Box(paint, new Vector3(0f, 0.13f, 0f), new Vector3(0.74f, 0.25f, 0.46f), 0.03f);
            k.Box(_dark, new Vector3(0f, 0.16f, 0f), new Vector3(0.76f, 0.025f, 0.48f), 0.005f);
            foreach (float a in new[] { -1f, 1f }) foreach (float b in new[] { -1f, 1f }) k.Box(_steel, new Vector3(a * 0.35f, 0.13f, b * 0.21f), new Vector3(0.08f, 0.27f, 0.08f), 0.015f);
            foreach (float a in new[] { -0.2f, 0.2f }) k.Box(_brass, new Vector3(a, 0.17f, -0.24f), new Vector3(0.07f, 0.09f, 0.02f), 0.005f);
            k.Tube(_black, 0.018f, new Vector3(-0.09f, 0.14f, -0.23f), new Vector3(-0.09f, 0.14f, -0.29f), new Vector3(0.09f, 0.14f, -0.29f), new Vector3(0.09f, 0.14f, -0.23f));
            Stamp(k, RedCase, new Vector3(0f, 0.262f, 0f), FaceUp, 0.15f, _cream);
            k.Frame = was;
        }

        private static void VestLongBox(float x, float z, float y, float yaw)
        {
            var p = new Vector3(BenSatLayout.Cellar.x + x, VestFloorTop + y, BenSatLayout.Cellar.y + z);
            LongCrate(K(p), p, yaw);
            Stamp(VestPut(x, z, yaw, VestFloorTop + y), RedCase, new Vector3(0f, 0.485f, 0f), FaceUp, 0.26f, _cream);
        }

        private static void VestDrum(float x, float z, Material mat)
        {
            var p = new Vector3(BenSatLayout.Cellar.x + x, VestFloorTop - 0.04f, BenSatLayout.Cellar.y + z);
            Drum(K(p), p, mat);
            PropKit k = VestPut(x, z);
            k.Box(_cream, new Vector3(0f, 0.56f, -0.375f), new Vector3(0.36f, 0.2f, 0.03f), 0.005f);
            Stamp(k, RedCase, new Vector3(0f, 0.56f, -0.394f), Quaternion.identity, 0.1f, _black);
        }

        /// <summary>Two basins and a tank against the western wall.</summary>
        private static void VestSink(float x, float z)
        {
            PropKit k = VestPut(x, z, -90f);
            k.Box(_tile, new Vector3(0f, 0.42f, 0.02f), new Vector3(2f, 0.8f, 0.52f), 0.015f);
            k.Box(_steel, new Vector3(0f, 0.85f, 0f), new Vector3(2.1f, 0.08f, 0.62f), 0.02f);
            k.Box(_tile, new Vector3(0f, 1.3f, 0.27f), new Vector3(2.1f, 0.84f, 0.05f), 0.006f);
            foreach (float s in new[] { -0.52f, 0.52f })
            {
                k.Box(_dark, new Vector3(s, 0.888f, -0.04f), new Vector3(0.74f, 0.012f, 0.42f), 0.004f);
                k.Picture(_wetPatch, new Vector3(s, 0.897f, -0.04f), 0.64f, 0.34f, FaceUp);
                k.Tube(_brass, 0.024f, new Vector3(s, 0.9f, 0.2f), new Vector3(s, 1.2f, 0.2f), new Vector3(s, 1.2f, -0.02f), new Vector3(s, 1.12f, -0.02f));
                foreach (float a in new[] { -0.1f, 0.1f }) k.Ball(a < 0f ? _red : _sea, new Vector3(s + a, 1.02f, 0.18f), Vector3.one * 0.07f, 7);
            }
            k.Cyl(_teal, new Vector3(0f, 1.42f, 0.02f), new Vector3(0f, 2.2f, 0.02f), 0.24f, -1f, 18);
            foreach (float y in new[] { 1.5f, 2.12f }) k.Ring(_dark, new Vector3(0f, y, 0.02f), Vector3.up, 0.245f, 0.02f, 18);
            k.Tube(_teal, 0.03f, new Vector3(0f, 1.44f, 0.05f), new Vector3(0f, 1.1f, 0.16f), new Vector3(-0.5f, 1.1f, 0.2f));
            VestBlock(x, z, 0.64f, 2f, 2.1f);
            VestMark(_wetPatch, x + 1f, z + 0.2f, 1.7f, 1.5f, 40f, 0.006f);
        }

        /// <summary>Whoever comes back up walks through the spray first.</summary>
        private static void VestShower(float x, float z)
        {
            PropKit k = VestPut(x, z);
            const float w = 1.2f, d = 0.95f, high = 2.35f;
            k.Box(_tread, new Vector3(0f, VestFloorTop + 0.01f, 0f), new Vector3(w * 2f + 0.2f, 0.04f, d * 2f + 0.2f), 0.01f);
            foreach (float s in new[] { -1f, 1f }) VestStripes(k, new Vector3(0f, VestFloorTop + 0.034f, s * (d + 0.02f)), w * 2f, 0.16f, FaceUp);
            k.Box(_dark, new Vector3(0f, VestFloorTop + 0.026f, 0f), new Vector3(0.6f, 0.02f, 0.6f), 0.005f);
            for (int i = 0; i < 5; i++) k.Box(_void, new Vector3(-0.2f + i * 0.1f, VestFloorTop + 0.038f, 0f), new Vector3(0.05f, 0.004f, 0.48f), 0f);
            foreach (float a in new[] { -w, w })
            {
                foreach (float b in new[] { -d, d })
                {
                    k.Cyl(_steel, new Vector3(a, 0f, b), new Vector3(a, high, b), 0.045f, -1f, 9);
                    k.Cyl(_dark, new Vector3(a, 0.03f, b), new Vector3(a, 0.12f, b), 0.1f, 0.07f, 10);
                    VestBlock(x + a, z + b, 0.12f, 2.2f, 0.12f);
                    foreach (float y in new[] { 0.8f, 1.5f })
                    {
                        Vector3 inward = new Vector3(-Mathf.Sign(a) * 0.14f, -0.02f, 0f);
                        k.Cyl(_brass, new Vector3(a, y, b), new Vector3(a, y, b) + inward, 0.03f, 0.055f, 8);
                    }
                }
                k.Cyl(_teal, new Vector3(a, high, -d), new Vector3(a, high, d), 0.05f, -1f, 9);
                k.Box(_glass, new Vector3(a, 1.2f, 0f), new Vector3(0.03f, 1.7f, d * 2f - 0.16f), 0.006f); // panes at its sides
                foreach (float y in new[] { 0.36f, 2.04f }) k.Box(_steel, new Vector3(a, y, 0f), new Vector3(0.05f, 0.05f, d * 2f), 0.01f);
                VestBlock(x + a, z, 0.08f, 2.2f, d * 2f);
            }
            foreach (float b in new[] { -d, d }) k.Cyl(_teal, new Vector3(-w, high, b), new Vector3(w, high, b), 0.05f, -1f, 9);
            k.Cyl(_teal, new Vector3(-w, high, 0f), new Vector3(w, high, 0f), 0.05f, -1f, 9);
            foreach (float a in new[] { -0.6f, 0f, 0.6f })
            {
                k.Cyl(_brass, new Vector3(a, high, 0f), new Vector3(a, high - 0.12f, 0f), 0.03f, -1f, 7);
                k.Cyl(_steel, new Vector3(a, high - 0.18f, 0f), new Vector3(a, high - 0.1f, 0f), 0.16f, 0.06f, 14);
            }
            k.Tube(_teal, 0.05f, new Vector3(-w, high, -0.7f), new Vector3(-4.01f, high, -0.7f), new Vector3(-4.01f, 2.16f, -0.7f)); // comes from the tank over the basins
            Valve(k, new Vector3(w + 0.02f, 1.3f, -d - 0.12f), 0.15f);
            VestMark(_wetPatch, x + 0.5f, z - 0.6f, 3f, 2.4f, 12f, 0.008f);
        }

        /// <summary>Three pipes that climb the wall behind them, with flanges, a valve and a dial. Never wider than its 1.4 m.</summary>
        private static void VestPipes(float x, float wall, float high, float turn)
        {
            PropKit k = VestPut(x, wall);
            for (int i = 0; i < 3; i++)
            {
                float a = -0.45f + i * 0.45f, r = i == 1 ? 0.1f : 0.07f;
                Material mat = i == 0 ? _teal : i == 1 ? _steel : _rustPaint;
                k.Tube(mat, r, new Vector3(a, 0.05f, -0.2f), new Vector3(a, high - i * 0.12f, -0.2f), new Vector3(a, high - i * 0.12f, 0.02f));
                foreach (float y in new[] { 0.5f, 1.5f }) k.Cyl(_dark, new Vector3(a, y, -0.2f), new Vector3(a, y + 0.07f, -0.2f), r + 0.05f, -1f, 12);
                k.Box(_dark, new Vector3(a, 1.1f, -0.1f), new Vector3(r * 2f + 0.08f, 0.07f, 0.22f), 0.01f);
            }
            Valve(k, new Vector3(0f, 1.2f, -0.4f), 0.17f);
            PowerDial(k, new Vector3(-0.45f, 1.8f, -0.28f), Quaternion.identity, 0.13f, turn);
            VestBlock(x, wall - 0.15f, 1.3f, 2f, 0.36f);
        }
    }
}
#endif
