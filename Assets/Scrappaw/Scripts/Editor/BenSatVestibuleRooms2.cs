#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The watch room under its camera, and the hall in front of the great door.
    public static partial class BenSatBuilder
    {
        // ------------------------------------------------------------------ watch room

        /// <summary>
        /// The camera hangs in the middle of the northern wall and sees 11 m to the south. From door to door there are three shadows:
        /// behind the racks in the west, behind the cabinets in the middle and behind the screens in the east, with a few steps between them.
        /// </summary>
        private static void VestWatchRoom()
        {
            Rect r = BenSatLayout.WatchRoom;
            float cx = BenSatLayout.Cellar.x, cz = BenSatLayout.Cellar.y, wall = r.yMax - 0.25f;
            VestCameraLook(wall);

            // West: servers. They hide what stands behind them, so they turn thin
            const float racks = 2.6f;
            foreach (float x in new[] { -12.82f, -11.02f, -9.22f })
            {
                Vector3 p = BenSatLayout.Under(x, racks, VestFloorTop + 1.3f);
                var k = new PropKit().At(p, Quaternion.identity);
                ServerRack(k);
                k.At(p + new Vector3(0f, 0.62f, -0.72f), Quaternion.identity).Box(_cream, Vector3.zero, new Vector3(0.62f, 0.24f, 0.02f), 0.004f);
                Stamp(k, RedCase, new Vector3(0f, 0f, -0.016f), Quaternion.identity, 0.15f, _black);
                Cover("Vestibule_Rack", k, p, new Vector3(1.8f, 2.7f, 1.4f));
                VestBlock(x, racks, 1.78f, 2.6f, 1.36f);
            }
            for (int i = 0; i < 3; i++) // their cables go up the wall
                VestPut(-12.9f + i * 0.2f, wall).Tube(i == 1 ? _amber : i == 0 ? _black : _sea, 0.04f, new Vector3(0f, 2.62f, -0.12f), new Vector3(0f, 0.12f, -0.12f), new Vector3(0f, 0.1f, -1.4f), new Vector3(0.3f, 0.1f, -3.4f));
            _base = -0.4f; // lower than in the red house: this wall is not as high
            RedMapBoard(cx - 9.9f, cz + wall);
            _base = 0f;

            // Middle: cabinets with the files of everybody they took
            VestFiles(VestPut(-6.15f, -0.5f), 5);
            VestBlock(-6.15f, -0.5f, 2.66f, 1.95f, 0.66f);
            // East: screens of steel and wired glass, a fence between them and the wall. Behind it they keep the guns
            foreach (float x in new[] { -1.72f, -0.44f }) VestScreen(x, 0.1f);
            VestBlock(-1.08f, 0.1f, 2.56f, 2f, 0.16f);
            PowerFence(cx + 0.24f, cx + 1.74f, cz + 0.1f, true);
            VestGunRack(r.xMax - 0.25f, 2.5f);

            // Under the camera: consoles, the wall of screens, chairs pushed back
            PowerConsole(cx - 7.2f, cz + 5.7f);
            PowerConsole(cx - 3.05f, cz + 5.7f);
            VestScreens(-3.05f, wall);
            PowerChair(cx - 6.2f, cz + 4.3f); // not nearer to the racks: the way to what lies behind them goes past it
            PowerChair(cx - 2.3f, cz + 4.4f);
            PointLight("Vestibule_Screens", BenSatLayout.Under(-5f, 4.4f, 2.7f), Palette.ArmorBlue, 11f, 9f);

            // South: where the watch rests. Low things, the sill is behind them
            RedCot(cx - 6.2f, cz - 7.05f, false);
            VestTable(-9.4f, -7f);
            foreach (var (x, yaw) in new[] { (-10.5f, 80f), (-8.3f, -70f) }) SchoolChair(cx + x, cz - 7f, yaw);
            VestLongBox(-1.6f, -7.1f, 0f, 2f);
            VestCaseAt(-1.6f, -7.12f, 0.5f, 8f, _sea);
            VestBlock(-1.6f, -7.1f, 1.95f, 0.8f, 0.9f);
            VestLamps(-2.6f, r.xMin, r.xMax, 38f, 16f, -5.6f);

            // The edge of what the camera sees, painted by somebody who was tired of the siren
            PropKit line = VestPut(BenSatLayout.WatchCamera.x, BenSatLayout.WatchCamera.y);
            for (int i = -10; i <= 10; i++)
            {
                if (i % 5 == 4) continue; // worn off
                Quaternion q = Quaternion.Euler(0f, 180f + i * 3.6f, 0f);
                line.Box(_rustPaint, q * new Vector3(0f, 0f, 11f) + Vector3.up * (VestFloorTop + 0.004f), new Vector3(0.42f, 0.008f, 0.1f), 0f, q);
            }
            foreach (var (x, z) in new[] { (-8.4f, -3.4f), (-3.2f, 1.6f), (-5.2f, 2.8f), (0.4f, -5.2f), (-11.8f, -2.4f), (-8.6f, 4.4f), (-0.6f, 3.6f) }) VestPaper(x, z);
        }

        /// <summary>Bracket on the wall, and the housing on the part that the script turns. Its lens is the only thing in _bulbCool there.</summary>
        private static void VestCameraLook(float wall)
        {
            Vector2 c = BenSatLayout.WatchCamera;
            PropKit k = VestPut(c.x, wall);
            float back = c.y - wall; // the head hangs so far in front of the wall
            k.Box(_dark, new Vector3(0f, 2.36f, -0.03f), new Vector3(0.96f, 0.8f, 0.07f), 0.02f);
            VestStripes(k, new Vector3(0f, 1.9f, -0.012f), 1.6f, 0.2f, Quaternion.identity);
            foreach (float a in new[] { -0.4f, 0.4f }) foreach (float y in new[] { 2.04f, 2.68f }) k.Ball(_steel, new Vector3(a, y, -0.07f), Vector3.one * 0.07f, 6);
            k.Tube(_steel, 0.055f, new Vector3(0f, 2.12f, -0.05f), new Vector3(0f, 2.12f, back), new Vector3(0f, 2.36f, back));
            k.Cyl(_dark, new Vector3(0f, 2.24f, back), new Vector3(0f, 2.34f, back), 0.13f, 0.1f, 14);
            k.Tube(_black, 0.03f, new Vector3(0.2f, 2.3f, -0.06f), new Vector3(0.62f, 2.3f, -0.08f), new Vector3(0.62f, 1.5f, -0.08f), new Vector3(1.5f, 1.5f, -0.08f));

            foreach (SecurityCamera eye in Object.FindObjectsByType<SecurityCamera>(FindObjectsSortMode.None))
            {
                var h = new PropKit();
                Quaternion down = Quaternion.Euler(24f, 0f, 0f);
                Vector3 On(float x, float y, float z) => down * new Vector3(x, y, z);
                h.Cyl(_dark, new Vector3(0f, -0.16f, 0f), new Vector3(0f, 0f, 0f), 0.1f, -1f, 12);
                foreach (float s in new[] { -1f, 1f }) h.Box(_dark, On(s * 0.225f, 0.02f, 0.06f), new Vector3(0.04f, 0.24f, 0.2f), 0.012f, down);
                h.Box(_sea, On(0f, 0.06f, 0.12f), new Vector3(0.4f, 0.34f, 0.8f), 0.05f, down);
                h.Box(_cream, On(0f, 0.26f, 0.2f), new Vector3(0.5f, 0.05f, 1.02f), 0.02f, down); // sun shade, a habit
                foreach (float s in new[] { -1f, 1f }) h.Box(_cream, On(s * 0.235f, 0.2f, 0.2f), new Vector3(0.035f, 0.16f, 1.02f), 0.01f, down);
                VestStripes(h, On(0f, 0.29f, 0.56f), 0.48f, 0.16f, down * FaceUp);
                h.Box(_dark, On(0f, 0.06f, -0.3f), new Vector3(0.34f, 0.28f, 0.08f), 0.02f, down);
                h.Cyl(_black, On(0f, 0.05f, 0.5f), On(0f, 0.05f, 0.68f), 0.15f, 0.17f, 18);
                h.Ring(_steel, On(0f, 0.05f, 0.68f), down * Vector3.forward, 0.16f, 0.018f, 18);
                h.Ball(_bulbCool, On(0f, 0.05f, 0.64f), new Vector3(0.25f, 0.25f, 0.14f), 12);
                h.Ball(_tail, On(0.13f, 0.17f, 0.53f), Vector3.one * 0.06f, 7);
                h.Tube(_black, 0.026f, On(0f, 0.02f, -0.32f), On(0f, -0.06f, -0.4f), new Vector3(0f, -0.2f, -0.12f));
                h.Build("Look", eye.head, _meshes);
            }
        }

        /// <summary>Filing cabinets back to back with boxes on them, 0.52 m each, seen from the south. One drawer was emptied.</summary>
        private static void VestFiles(PropKit k, int n)
        {
            for (int i = 0; i < n; i++)
            {
                float x = (i - (n - 1) * 0.5f) * 0.52f;
                Material paint = i % 3 == 1 ? _teal : _sea;
                k.Box(paint, new Vector3(x, 0.8f, 0.02f), new Vector3(0.5f, 1.56f, 0.58f), 0.02f);
                k.Box(_dark, new Vector3(x, 0.05f, 0.02f), new Vector3(0.48f, 0.1f, 0.56f), 0.01f);
                for (int d = 0; d < 4; d++)
                {
                    bool pulled = i == 3 && d == 2;
                    var c = new Vector3(x, 0.28f + d * 0.37f, pulled ? -0.42f : -0.28f);
                    k.Box(paint, c, new Vector3(0.44f, 0.33f, pulled ? 0.32f : 0.05f), 0.015f);
                    k.Box(_cream, c + new Vector3(0f, 0.07f, pulled ? -0.165f : -0.028f), new Vector3(0.2f, 0.09f, 0.012f), 0f);
                    k.Box(_steel, c + new Vector3(0f, -0.05f, pulled ? -0.18f : -0.045f), new Vector3(0.18f, 0.03f, 0.04f), 0.008f);
                    if (pulled) for (int f = 0; f < 5; f++) k.Box(f % 2 == 0 ? _card : _paper, c + new Vector3(0f, 0.17f, -0.1f + f * 0.05f), new Vector3(0.36f, 0.16f, 0.015f), 0f, Quaternion.Euler(f * 6f - 12f, 0f, 0f));
                }
            }
            float w = n * 0.52f * 0.5f;
            foreach (var (x, h, yaw) in new[] { (-w + 0.34f, 0.32f, 7f), (-0.16f, 0.26f, -5f), (w - 0.36f, 0.34f, 3f) })
            {
                Quaternion q = Quaternion.Euler(0f, yaw, 0f);
                k.Box(_card, new Vector3(x, 1.58f + h * 0.5f, 0.02f), new Vector3(0.54f, h, 0.42f), 0.02f, q);
                k.Box(_card, new Vector3(x, 1.58f + h, 0.02f), new Vector3(0.58f, 0.07f, 0.46f), 0.015f, q);
                Stamp(k, RedCase, new Vector3(x, 1.62f + h, 0.02f), Quaternion.Euler(90f, yaw, 0f), 0.13f, _red);
            }
        }

        /// <summary>Screen on feet, 1.26 m wide: sheet steel below, wired glass above.</summary>
        private static void VestScreen(float x, float z)
        {
            PropKit k = VestPut(x, z);
            foreach (float s in new[] { -0.61f, 0.61f })
            {
                k.Box(_steel, new Vector3(s, 1f, 0f), new Vector3(0.07f, 2f, 0.09f), 0.015f);
                k.Box(_dark, new Vector3(s, 0.05f, 0f), new Vector3(0.1f, 0.08f, 0.62f), 0.015f);
            }
            k.Box(_sea, new Vector3(0f, 0.66f, 0f), new Vector3(1.16f, 1.1f, 0.05f), 0.015f);
            foreach (float y in new[] { 0.12f, 1.24f, 1.97f }) k.Box(_steel, new Vector3(0f, y, 0f), new Vector3(1.24f, 0.07f, 0.09f), 0.015f);
            k.Box(_glass, new Vector3(0f, 1.6f, 0f), new Vector3(1.16f, 0.66f, 0.03f), 0.006f);
            for (int i = 1; i < 7; i++) k.Cyl(_dark, new Vector3(-0.58f + i * 0.166f, 1.27f, -0.02f), new Vector3(-0.58f + i * 0.166f, 1.94f, -0.02f), 0.007f, -1f, 4, 0f);
            for (int i = 1; i < 4; i++) k.Cyl(_dark, new Vector3(-0.58f, 1.27f + i * 0.17f, -0.02f), new Vector3(0.58f, 1.27f + i * 0.17f, -0.02f), 0.007f, -1f, 4, 0f);
            VestStripes(k, new Vector3(0f, 0.98f, -0.03f), 1.1f, 0.18f, Quaternion.identity);
            Stamp(k, RedCase, new Vector3(0f, 0.58f, -0.032f), Quaternion.identity, 0.26f, _cream);
        }

        /// <summary>Guns behind the fence, on the eastern wall.</summary>
        private static void VestGunRack(float wall, float z)
        {
            PropKit k = VestPut(wall, z, 90f);
            k.Box(_woodDark, new Vector3(0f, 1.2f, -0.05f), new Vector3(2.5f, 1.7f, 0.08f), 0.02f);
            foreach (float y in new[] { 0.5f, 1.02f, 1.54f })
            {
                foreach (float a in new[] { -0.9f, 0f, 0.9f }) k.Box(_steel, new Vector3(a, y + 0.02f, -0.16f), new Vector3(0.05f, 0.06f, 0.18f), 0.01f);
                if (y > 1.4f) continue;
                foreach (float a in new[] { -0.55f, 0.6f }) if (y > 0.6f || a < 0f) Gun(k, new Vector3(a, y + 0.14f, -0.18f), 0.95f, a < 0f ? 0 : 1); // two places are empty
            }
            k.Box(_dark, new Vector3(0f, 0.2f, -0.26f), new Vector3(2.5f, 0.38f, 0.44f), 0.02f);
            for (int i = 0; i < 5; i++) AmmoBox(k, new Vector3(-0.94f + i * 0.46f, 0.39f, -0.26f), i % 2 == 0 ? _olive : _sea);
            foreach (var (a, b) in new[] { (-0.7f, 0), (0.1f, 1), (0.8f, 2) }) k.Ball(b == 1 ? _black : _olive, new Vector3(a, 1.68f, -0.2f), new Vector3(0.34f, 0.26f, 0.36f), 10); // helmets on the upper shelf
            k.Box(_woodLight, new Vector3(0f, 1.56f, -0.2f), new Vector3(2.5f, 0.05f, 0.36f), 0.01f);
            VestBlock(wall - 0.24f, z, 0.5f, 1.8f, 2.5f);
        }

        /// <summary>Six screens in an iron frame on the wall. One of them has died.</summary>
        private static void VestScreens(float x, float wall)
        {
            PropKit k = VestPut(x, wall);
            Quaternion lean = Quaternion.Euler(12f, 0f, 0f);
            k.Box(_dark, new Vector3(0f, 2.08f, -0.05f), new Vector3(2.9f, 1.36f, 0.08f), 0.02f);
            for (int i = 0; i < 6; i++)
            {
                var c = new Vector3((i % 3 - 1) * 0.94f, i < 3 ? 2.4f : 1.77f, -0.26f);
                k.Box(_black, c, new Vector3(0.88f, 0.58f, 0.32f), 0.05f, lean);
                k.Picture(i == 4 ? _winDark : _screen, c + lean * new Vector3(0f, 0f, -0.166f), 0.74f, 0.45f, lean);
                k.Ball(i == 4 ? _tail : _bulbCool, c + lean * new Vector3(0.38f, -0.24f, -0.16f), Vector3.one * 0.04f, 6);
            }
        }

        private static void VestTable(float x, float z)
        {
            PropKit k = VestPut(x, z);
            const float top = 0.76f;
            k.Box(_woodLight, new Vector3(0f, top - 0.03f, 0f), new Vector3(1.4f, 0.06f, 0.8f), 0.02f);
            foreach (float a in new[] { -0.62f, 0.62f }) foreach (float b in new[] { -0.32f, 0.32f }) k.Box(_dark, new Vector3(a, top * 0.5f, b), new Vector3(0.06f, top, 0.06f), 0.01f);
            for (int i = 0; i < 7; i++) k.Box(i % 3 == 0 ? _red : _paper, new Vector3(-0.3f + i * 0.09f, top + 0.004f + i * 0.001f, (i % 3 - 1) * 0.1f), new Vector3(0.1f, 0.004f, 0.15f), 0f, Quaternion.Euler(0f, i * 53f, 0f)); // cards
            foreach (var (a, b, mat) in new[] { (-0.52f, 0.18f, _sea), (0.5f, -0.14f, _red) })
            {
                k.Cyl(mat, new Vector3(a, top, b), new Vector3(a, top + 0.12f, b), 0.055f, -1f, 12);
                k.Ring(mat, new Vector3(a + 0.07f, top + 0.06f, b), Vector3.forward, 0.035f, 0.01f, 10);
                k.Cyl(_food, new Vector3(a, top + 0.1f, b), new Vector3(a, top + 0.123f, b), 0.045f, -1f, 10, 0f);
            }
            k.Box(_olive, new Vector3(0.42f, top + 0.12f, 0.2f), new Vector3(0.36f, 0.22f, 0.14f), 0.02f); // field radio
            k.Cyl(_steel, new Vector3(0.56f, top + 0.2f, 0.2f), new Vector3(0.66f, top + 0.74f, 0.22f), 0.01f, -1f, 5);
            VestBlock(x, z, 1.4f, 0.8f, 0.8f);
        }

        private static void VestCaseAt(float x, float z, float y, float yaw, Material paint) => VestCase(VestPut(x, z, 0f, VestFloorTop + y), Vector3.zero, yaw, paint);

        // ------------------------------------------------------------------ hall

        private static void VestHall()
        {
            Rect r = BenSatLayout.Vestibule;
            float cx = BenSatLayout.Cellar.x, cz = BenSatLayout.Cellar.y, wall = r.yMax - 0.25f, mid = BenSatLayout.PressureDoor.x;
            // Floor: dark bands around the hall and up to the door, the number of the house in a ring
            PropKit k = VestPut(mid, 0.5f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_dark, new Vector3(s * 2.1f, VestFloorTop, 0f), new Vector3(0.22f, 0.012f, r.height - 0.5f), 0f);
                k.Box(_dark, new Vector3(s * 8f, VestFloorTop, 0f), new Vector3(0.22f, 0.012f, r.height - 0.5f), 0f);
                k.Box(_sea, new Vector3(s * 1.84f, VestFloorTop, 0f), new Vector3(0.1f, 0.012f, r.height - 0.5f), 0f);
            }
            k = VestPut(mid, 3.1f);
            foreach (var (rad, mat, y) in new[] { (1.72f, _sea, 0.008f), (1.56f, _cream, 0.011f) }) k.Cyl(mat, Vector3.up * 0.01f, Vector3.up * (VestFloorTop + y), rad, -1f, 44, 0f);
            for (int i = 0; i < 12; i++) k.Box(_sea, Quaternion.Euler(0f, i * 30f, 0f) * new Vector3(0f, 0f, 1.4f) + Vector3.up * (VestFloorTop + 0.012f), new Vector3(0.1f, 0.006f, 0.2f), 0f, Quaternion.Euler(0f, i * 30f, 0f));
            Stamp(k, RedCase, Vector3.up * (VestFloorTop + 0.012f), FaceUp, 0.72f, _red);
            VestMark(_stain, mid - 0.6f, 2.8f, 2.8f, 2f, 20f, 0.012f);
            VestMark(_stain, mid + 0.7f, -4.6f, 3.4f, 2.2f, -14f, 0.008f);

            VestPressureDoor(mid, wall);
            foreach (float s in new[] { -1f, 1f }) foreach (float z in new[] { -1.6f, 2.3f }) VestPillar(mid + s * 3.4f, z);

            // West: where people waited, one behind the other. Benches, rails, numbers on the wall
            foreach (float x in new[] { 3.9f, 6.3f }) Bench(cx + x, cz + 8.2f, 180f);
            for (int i = 0; i < 4; i++) // plates over the benches
            {
                PropKit plate = VestPut(2.9f + i * 1.05f, wall);
                plate.Box(_cream, new Vector3(0f, 2.16f, -0.05f), new Vector3(0.44f, 0.44f, 0.05f), 0.01f);
                Stamp(plate, (i + 1).ToString(), new Vector3(0f, 2.16f, -0.08f), Quaternion.identity, 0.28f, _black);
            }
            Railing(BenSatLayout.Under(3.4f, 6.7f, VestFloorTop), BenSatLayout.Under(7.8f, 6.7f, VestFloorTop));
            foreach (float s in new[] { -1.15f, 1.15f }) Railing(BenSatLayout.Under(mid + s, -3f, VestFloorTop), BenSatLayout.Under(mid + s, -0.4f, VestFloorTop));
            // Stretchers like those in the red house
            RedCot(cx + 3.75f, cz + 2.1f, true);
            RedCot(cx + 3.75f, cz + 3.5f, false);
            RedDripStand(cx + 2.7f, cz + 2.8f);
            RedCarrier(cx + 2.72f, cz + 5.1f, 0f, -90f, false);
            RedCarrier(cx + 2.7f, cz + 5.1f, 0.56f, -84f, true);
            VestBlock(2.72f, 5.1f, 0.74f, 1.1f, 0.56f);

            // East: the counter where they were written down, the cabinet that works the door
            VestCounter(18.1f, 3.9f);
            PowerChair(cx + 19.2f, cz + 3.6f);
            VestDoorCabinet(16.15f, wall);

            // South: what was to go through the door next
            VestTrolley(7.1f, -6.9f, 88f);
            VestLongBox(18.9f, -3.9f, 0f, 87f);
            VestLongBox(18.92f, -3.9f, 0.5f, 93f);
            VestBlock(18.9f, -3.9f, 0.9f, 1.05f, 1.95f);
            RedCool(cx + 14.2f, cz - 7.15f, 0f);
            RedCool(cx + 14.22f, cz - 7.13f, 0.42f);
            RedCool(cx + 14.95f, cz - 7.1f, 0f);
            VestBlock(14.55f, -7.12f, 1.4f, 0.85f, 0.5f);
            foreach (var (x, z) in new[] { (5.6f, 0.4f), (9f, 5.6f), (13.6f, -5.6f), (17f, 1.8f), (12.4f, 1f), (8.2f, -3.2f), (17.2f, 5.4f), (5f, 7.4f) }) VestPaper(x, z);

            VestLamps(0.4f, r.xMin, r.xMax, 30f, 14.5f, 5.6f, 16.4f);
        }

        /// <summary>What still carries the vault: brick in a corset of steel, a stone foot, the first bricks of its ribs.</summary>
        private static void VestPillar(float x, float z)
        {
            PropKit k = VestPut(x, z);
            const float high = 2.5f, w = 0.6f;
            k.Box(_brick, new Vector3(0f, high * 0.5f, 0f), new Vector3(w, high, w), 0.03f);
            k.Box(_wall, new Vector3(0f, 0.18f, 0f), new Vector3(w + 0.14f, 0.36f, w + 0.14f), 0.03f);
            k.Box(_wall, new Vector3(0f, high, 0f), new Vector3(w + 0.16f, 0.14f, w + 0.16f), 0.03f);
            foreach (float a in new[] { -1f, 1f })
            {
                foreach (float b in new[] { -1f, 1f }) k.Box(_dark, new Vector3(a * w * 0.5f, 1.36f, b * w * 0.5f), new Vector3(0.1f, 2f, 0.1f), 0.015f);
            }
            for (int i = 0; i < 7; i++) // where the ribs broke off
                k.Box(i % 3 == 0 ? _wall : _brick, new Vector3(-0.2f + i % 3 * 0.2f, high + (i < 5 ? 0.13f : 0.26f), i % 2 * 0.24f - 0.12f + Rand(-0.03f, 0.03f)), new Vector3(0.26f, 0.13f, 0.2f), 0.02f, Quaternion.Euler(0f, Rand(-16f, 16f), 0f));
            foreach (float y in new[] { 0.8f, 1.5f, 2.2f }) k.Box(_dark, new Vector3(0f, y, 0f), new Vector3(w + 0.12f, 0.08f, w + 0.12f), 0.012f);
            for (int i = 0; i < 4; i++) VestStripes(k, Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(0f, 1.14f, -w * 0.5f - 0.012f), 0.5f, 0.25f, Quaternion.Euler(0f, i * 90f, 0f));
            VestBlock(x, z, 0.74f, 2.5f, 0.74f);
        }

        private static List<Vector2> VestRound(float w, float h, float r, float y)
        {
            var pts = new List<Vector2>();
            for (int c = 0; c < 4; c++)
                for (int i = 0; i <= 5; i++)
                {
                    float a = (c * 90f + i * 18f) * Mathf.Deg2Rad;
                    pts.Add(new Vector2((c == 0 || c == 3 ? 1f : -1f) * (w * 0.5f - r) + Mathf.Cos(a) * r, y + (c < 2 ? 1f : -1f) * (h * 0.5f - r) + Mathf.Sin(a) * r));
                }
            return pts;
        }

        /// <summary>
        /// The way to the institute: a round-cornered plug of steel, 5 x 2.8 m, in a frame that sticks out of the old brick. Bolts all around,
        /// a wheel that turns nothing any more, two red lamps that never go out.
        /// </summary>
        private static void VestPressureDoor(float x, float wall)
        {
            PropKit k = VestPut(x, wall);
            const float mid = 1.52f;
            // Frame: concrete, steel, a rim of hazard paint
            k.Box(_wall, new Vector3(0f, 1.8f, 0.05f), new Vector3(7.3f, 3.6f, 0.5f), 0.06f);
            k.Box(_wall, new Vector3(0f, 3.66f, 0f), new Vector3(7.6f, 0.16f, 0.72f), 0.03f);
            k.Prism(_dark, VestRound(6.3f, 3.36f, 0.9f, mid + 0.1f), -0.28f, 0.3f, 0.05f);
            List<Vector2> rim = VestRound(5.86f, 3.12f, 0.8f, mid + 0.04f);
            float gone = 0f;
            for (int i = 0; i < rim.Count; i++)
            {
                Vector2 a = rim[i], d = rim[(i + 1) % rim.Count] - a;
                float len = d.magnitude;
                if (len < 0.01f) continue;
                int n = Mathf.Max(1, Mathf.RoundToInt(len / 0.24f));
                for (int j = 0; j < n; j++, gone += 1f)
                {
                    Vector2 p = a + d * ((j + 0.5f) / n);
                    if (p.y < 0.12f) continue;
                    k.Box((int)gone % 2 == 0 ? _amber : _black, new Vector3(p.x, p.y, -0.44f), new Vector3(len / n + 0.012f, 0.26f, 0.05f), 0.006f, Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
                }
            }
            k.Prism(_void, VestRound(5.3f, 2.92f, 0.62f, mid), -0.42f, 0.06f, 0.01f);
            // The plug and its armour
            k.Prism(_steel, VestRound(5f, 2.76f, 0.55f, mid), -0.5f, 0.26f, 0.05f);
            k.Prism(_steel, VestRound(4.5f, 2.3f, 0.42f, mid), -0.63f, 0.06f, 0.02f);
            k.Prism(_sea, VestRound(4.36f, 2.16f, 0.38f, mid), -0.655f, 0.05f, 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_dark, new Vector3(0f, mid + s * 0.72f, -0.72f), new Vector3(4.5f, 0.2f, 0.12f), 0.03f);
                k.Box(_dark, new Vector3(s * 0.98f, mid, -0.72f), new Vector3(0.18f, 2.2f, 0.12f), 0.03f);
                for (int i = 0; i < 9; i++) k.Ball(_steel, new Vector3(-2f + i * 0.5f, mid + s * 0.72f, -0.785f), new Vector3(0.1f, 0.1f, 0.06f), 7);
                Stamp(k, RedCase, new Vector3(s * 1.71f, mid, -0.69f), Quaternion.identity, 0.34f, _cream);
                k.Picture(_rustStain, new Vector3(s * 1.7f, mid - 0.4f, -0.688f), 1.1f, 1.2f);
                // Bolts that run into the frame: three on each side, two above and below
                foreach (float y in new[] { -0.84f, 0f, 0.84f })
                {
                    k.Cyl(_brass, new Vector3(s * 2.26f, mid + y, -0.7f), new Vector3(s * 2.86f, mid + y, -0.7f), 0.075f, -1f, 12);
                    k.Box(_dark, new Vector3(s * 2.34f, mid + y, -0.7f), new Vector3(0.18f, 0.28f, 0.22f), 0.03f);
                    k.Box(_steel, new Vector3(s * 2.84f, mid + y, -0.6f), new Vector3(0.26f, 0.36f, 0.34f), 0.04f);
                }
                foreach (float a in new[] { -0.5f, 0.5f })
                {
                    if (s < 0f) continue;
                    k.Cyl(_brass, new Vector3(a * 2.8f, mid + 1.02f, -0.7f), new Vector3(a * 2.8f, mid + 1.6f, -0.7f), 0.07f, -1f, 12);
                    k.Box(_steel, new Vector3(a * 2.8f, mid + 1.58f, -0.6f), new Vector3(0.36f, 0.24f, 0.34f), 0.04f);
                }
                // Cylinders that would lift it
                k.Cyl(_teal, new Vector3(s * 3.32f, 0.3f, -0.42f), new Vector3(s * 3.32f, 1.7f, -0.42f), 0.17f, -1f, 18);
                foreach (float y in new[] { 0.36f, 1f, 1.62f }) k.Cyl(_dark, new Vector3(s * 3.32f, y - 0.05f, -0.42f), new Vector3(s * 3.32f, y + 0.05f, -0.42f), 0.21f, -1f, 18);
                k.Cyl(_steel, new Vector3(s * 3.32f, 1.7f, -0.42f), new Vector3(s * 3.32f, 2.86f, -0.42f), 0.085f, -1f, 14);
                k.Box(_dark, new Vector3(s * 3.32f, 2.94f, -0.36f), new Vector3(0.44f, 0.2f, 0.5f), 0.03f);
                k.Box(_wall, new Vector3(s * 3.32f, 0.15f, -0.4f), new Vector3(0.62f, 0.3f, 0.66f), 0.04f);
                k.Tube(_black, 0.035f, new Vector3(s * 3.5f, 1.5f, -0.44f), new Vector3(s * 3.7f, 1.3f, -0.4f), new Vector3(s * 3.7f, 0.5f, -0.3f), new Vector3(s * 3.62f, 0.08f, -0.1f));
                // Red lamps in cages on the frame
                var lamp = new Vector3(s * 2.1f, 3.76f, -0.1f);
                k.Cyl(_dark, lamp, lamp + Vector3.up * 0.09f, 0.24f, 0.2f, 16);
                k.Ball(_tail, lamp + Vector3.up * 0.22f, new Vector3(0.32f, 0.36f, 0.32f), 12);
                for (int i = 0; i < 4; i++)
                {
                    Vector3 side = Quaternion.Euler(0f, 45f + i * 90f, 0f) * Vector3.forward * 0.21f, foot = lamp + Vector3.up * 0.06f;
                    k.Tube(_dark, 0.018f, foot + side, foot + side + Vector3.up * 0.22f, foot + side * 0.4f + Vector3.up * 0.4f, foot + Vector3.up * 0.42f);
                }
            }
            // Wheel in the middle, on a hub with a clock of pressure over it
            var hub = new Vector3(0f, mid, -0.7f);
            k.Cyl(_dark, hub, hub + Vector3.back * 0.16f, 0.62f, 0.56f, 32);
            for (int i = 0; i < 12; i++) k.Ball(_steel, hub + Quaternion.Euler(0f, 0f, i * 30f) * new Vector3(0.52f, 0f, 0f) + Vector3.back * 0.16f, new Vector3(0.08f, 0.08f, 0.05f), 6);
            k.Cyl(_steel, hub + Vector3.back * 0.14f, hub + Vector3.back * 0.42f, 0.13f, 0.1f, 16);
            k.Ring(_red, hub + Vector3.back * 0.38f, Vector3.forward, 0.6f, 0.055f, 32);
            for (int i = 0; i < 3; i++) k.Box(_red, hub + Vector3.back * 0.38f, new Vector3(1.16f, 0.08f, 0.06f), 0.02f, Quaternion.Euler(0f, 0f, i * 60f + 15f));
            k.Ball(_brass, hub + Vector3.back * 0.44f, new Vector3(0.2f, 0.2f, 0.12f), 12);
            PowerDial(k, new Vector3(0f, mid + 0.94f, -0.78f), Quaternion.identity, 0.17f, 118f);

            // Board over it, tipped up to the camera
            Quaternion tilt = Quaternion.Euler(28f, 0f, 0f);
            var board = new Vector3(0f, 4.02f, -0.12f);
            k.Box(_dark, board, new Vector3(3f, 0.86f, 0.1f), 0.03f, tilt);
            k.Box(_cream, board + tilt * new Vector3(0f, 0f, -0.05f), new Vector3(2.86f, 0.72f, 0.03f), 0.01f, tilt);
            Stamp(k, RedCase, board + tilt * new Vector3(0f, 0f, -0.075f), tilt, 0.5f, _black);
            foreach (float s in new[] { -1f, 1f })
            {
                VestStripes(k, board + tilt * new Vector3(s * 1.2f, 0f, -0.07f), 0.64f, 0.32f, tilt * Quaternion.Euler(0f, 0f, 90f));
                k.Cyl(_dark, new Vector3(s * 1.1f, 3.7f, 0f), new Vector3(s * 1.1f, 4f, 0f), 0.04f, -1f, 7);
            }
            // Floor in front: tread plate in a frame of paint
            k.Box(_tread, new Vector3(0f, VestFloorTop + 0.01f, -1.36f), new Vector3(5.4f, 0.04f, 1.3f), 0.008f);
            VestStripes(k, new Vector3(0f, VestFloorTop + 0.034f, -2.1f), 5.88f, 0.24f, FaceUp);
            foreach (float s in new[] { -1f, 1f }) VestStripes(k, new Vector3(s * 2.82f, VestFloorTop + 0.034f, -1.36f), 1.28f, 0.24f, Quaternion.Euler(90f, 90f, 0f));
            k.Box(_woodDark, new Vector3(0f, 0.34f, -0.71f), new Vector3(1.66f, 0.38f, 0.04f), 0.01f);
            k.Picture(_noEntry, new Vector3(0f, 0.34f, -0.735f), 1.58f, 0.33f);
            VestBlock(x, wall - 0.44f, 7.2f, 3f, 0.88f);
            PointLight("Vestibule_Door", BenSatLayout.Under(x, wall - 2.2f, 2.9f), Palette.DangerCoral, 9f, 9f);
        }

        /// <summary>Motors and switches of the door, lines run over to it.</summary>
        private static void VestDoorCabinet(float x, float wall)
        {
            PropKit k = VestPut(x, wall - 0.36f);
            k.Box(_dark, new Vector3(0f, 0.08f, 0f), new Vector3(1.3f, 0.16f, 0.66f), 0.02f);
            k.Box(_sea, new Vector3(0f, 1.1f, 0f), new Vector3(1.24f, 1.96f, 0.6f), 0.04f);
            k.Box(_dark, new Vector3(0f, 2.1f, 0f), new Vector3(1.34f, 0.07f, 0.7f), 0.02f);
            k.Box(_cream, new Vector3(0f, 1.46f, -0.31f), new Vector3(1.04f, 0.9f, 0.04f), 0.012f);
            foreach (float s in new[] { -0.27f, 0.27f }) PowerDial(k, new Vector3(s, 1.66f, -0.33f), Quaternion.identity, 0.17f, s * 300f);
            for (int i = 0; i < 5; i++) k.Ball(i == 2 ? _bulb : _tail, new Vector3(-0.36f + i * 0.18f, 1.36f, -0.34f), Vector3.one * 0.075f, 7);
            for (int i = 0; i < 4; i++) k.Box(i == 1 ? _red : _black, new Vector3(-0.3f + i * 0.2f, 1.16f, -0.35f), new Vector3(0.07f, 0.18f, 0.08f), 0.015f);
            VoltSign(k, new Vector3(0f, 0.64f, -0.31f), Quaternion.identity, 0.2f);
            VestStripes(k, new Vector3(0f, 0.28f, -0.312f), 1.1f, 0.16f, Quaternion.identity);
            for (int i = 0; i < 3; i++) k.Tube(i == 1 ? _amber : _black, 0.045f, new Vector3(-0.3f + i * 0.2f, 2.1f, 0.06f), new Vector3(-0.3f + i * 0.2f, 2.3f + i * 0.1f, 0.1f), new Vector3(-1.75f, 2.3f + i * 0.1f, 0.1f));
            VestBlock(x, wall - 0.36f, 1.3f, 2.1f, 0.68f);
        }

        /// <summary>Counter along the eastern side: scales, a microscope, the book, tubes in a rack.</summary>
        private static void VestCounter(float x, float z)
        {
            PropKit k = VestPut(x, z, 90f); // seen from the west; local X runs to the south
            const float top = 1f;
            k.Box(_tile, new Vector3(0f, 0.5f, 0.04f), new Vector3(2.5f, 0.86f, 0.62f), 0.015f);
            k.Box(_dark, new Vector3(0f, 0.06f, 0.04f), new Vector3(2.52f, 0.12f, 0.66f), 0.015f);
            k.Box(_steel, new Vector3(0f, top - 0.04f, 0f), new Vector3(2.64f, 0.08f, 0.82f), 0.025f);
            foreach (float a in new[] { -1.22f, 0f, 1.22f }) k.Box(_steel, new Vector3(a, 0.5f, -0.28f), new Vector3(0.07f, 0.88f, 0.05f), 0.012f);
            k.Box(_red, new Vector3(0.62f, 0.56f, -0.285f), new Vector3(0.34f, 0.1f, 0.02f), 0f);
            k.Box(_red, new Vector3(0.62f, 0.56f, -0.285f), new Vector3(0.1f, 0.34f, 0.021f), 0f);
            Stamp(k, RedCase, new Vector3(-0.62f, 0.56f, -0.29f), Quaternion.identity, 0.24f, _black);
            // On it, turned to the camera
            Quaternion south = Quaternion.Euler(0f, -90f, 0f);
            Matrix4x4 was = k.Frame;
            k.Shift(new Vector3(-0.8f, top, 0f), south); // microscope
            k.Box(_black, new Vector3(0f, 0.03f, 0f), new Vector3(0.24f, 0.05f, 0.34f), 0.015f);
            k.Tube(_steel, 0.03f, new Vector3(0f, 0.05f, 0.12f), new Vector3(0f, 0.3f, 0.14f), new Vector3(0f, 0.36f, 0f));
            k.Cyl(_cream, new Vector3(0f, 0.18f, -0.03f), new Vector3(0f, 0.48f, 0.07f), 0.045f, -1f, 12);
            k.Cyl(_black, new Vector3(0f, 0.48f, 0.07f), new Vector3(0f, 0.56f, 0.1f), 0.032f, -1f, 10);
            k.Box(_dark, new Vector3(0f, 0.13f, -0.03f), new Vector3(0.18f, 0.02f, 0.18f), 0.004f);
            k.Frame = was;
            k.Shift(new Vector3(-0.12f, top, -0.04f), south); // the book
            foreach (float s in new[] { -1f, 1f })
            {
                Quaternion page = Quaternion.Euler(0f, 0f, s * -4f);
                k.Box(_paper, new Vector3(s * 0.15f, 0.025f, 0f), new Vector3(0.29f, 0.04f, 0.4f), 0.008f, page);
                for (int i = 0; i < 5; i++) k.Box(i == 3 && s < 0f ? _red : _black, new Vector3(s * 0.15f, 0.047f, 0.12f - i * 0.06f), new Vector3(0.2f, 0.004f, 0.016f), 0f, page);
            }
            k.Frame = was;
            k.Shift(new Vector3(0.52f, top, 0.06f), south); // tubes
            foreach (float y in new[] { 0.012f, 0.07f }) k.Box(_steel, new Vector3(0f, y, 0f), new Vector3(0.5f, 0.02f, 0.2f), 0.006f);
            for (int i = 0; i < 10; i++)
            {
                if (i == 6) continue;
                var p = new Vector3(-0.2f + i % 5 * 0.1f, 0.02f, i / 5 * 0.1f - 0.05f);
                k.Cyl(i % 3 == 1 ? _amber : _red, p, p + Vector3.up * 0.13f, 0.03f, -1f, 8);
                k.Cyl(_cream, p + Vector3.up * 0.13f, p + Vector3.up * 0.18f, 0.034f, -1f, 8);
            }
            k.Frame = was;
            k.Shift(new Vector3(1.02f, top, 0f), south); // cold lamp on an arm
            k.Cyl(_dark, Vector3.zero, new Vector3(0f, 0.05f, 0f), 0.12f, 0.09f, 14);
            k.Tube(_steel, 0.02f, new Vector3(0f, 0.04f, 0f), new Vector3(0.04f, 0.42f, 0f), new Vector3(-0.14f, 0.58f, 0f));
            k.Cyl(_cream, new Vector3(-0.2f, 0.48f, 0f), new Vector3(-0.15f, 0.62f, 0f), 0.16f, 0.06f, 16);
            k.Ball(_bulbCool, new Vector3(-0.2f, 0.48f, 0f), new Vector3(0.22f, 0.08f, 0.22f), 10);
            k.Frame = was;
            VestBlock(x, z, 0.84f, 1.05f, 2.6f);
        }

        /// <summary>Flat trolley with cases on it, pushed by a bar at its end. 1.9 m along local Z.</summary>
        private static void VestTrolley(float x, float z, float yaw)
        {
            PropKit k = VestPut(x, z, yaw);
            k.Box(_steel, new Vector3(0f, 0.32f, 0f), new Vector3(0.86f, 0.07f, 1.8f), 0.02f);
            k.Box(_dark, new Vector3(0f, 0.27f, 0f), new Vector3(0.7f, 0.06f, 1.6f), 0.01f);
            foreach (float a in new[] { -0.34f, 0.34f }) foreach (float b in new[] { -0.7f, 0.7f }) Wheel(k, new Vector3(a, 0.14f, b), 0.14f, 0.07f);
            k.Tube(_amber, 0.03f, new Vector3(-0.36f, 0.34f, -0.86f), new Vector3(-0.36f, 1.06f, -1f), new Vector3(0.36f, 1.06f, -1f), new Vector3(0.36f, 0.34f, -0.86f));
            VestCase(k, new Vector3(0f, 0.355f, 0.5f), 4f, _cream);
            VestCase(k, new Vector3(0.02f, 0.355f, -0.06f), -3f, _olive);
            VestCase(k, new Vector3(0f, 0.61f, 0.24f), -90f, _sea);
            GasBottle(k, new Vector3(-0.16f, 0.34f, -0.58f), _sea);
            GasBottle(k, new Vector3(0.24f, 0.34f, -0.58f), _red);
            VestBlock(x, z, 0.9f, 1.1f, 2f, yaw);
        }
    }
}
#endif
