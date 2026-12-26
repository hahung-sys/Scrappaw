#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The ends of the vestibule: the strong room in the market above, the broker's corner, the gas, the store and the drain.
    public static partial class BenSatBuilder
    {
        private const float EndsPaint = 0.05f; // what lies flat on the floors of the vestibule
        private static Material _endsGreen;     // lamps on the way home, and what the gas glows with
        private static Material EndsGrey => Surface("Street_Grey", "PaintSoft", Palette.TurtleMetal * 1.1f, 0.4f, 0.8f, 0.8f); // painted steel: bare one is black in the shade

        private static Material EndsWet => Overlay("DrainPuddle", "Puddle.png", Fade(Color.Lerp(Palette.SmokeGray, Palette.ArmorBlue, 0.42f) * 0.8f, 0.74f), 0.97f); // like the leak in the power station, but a material of its own: that one is made shinier

        private static void BuildVestibuleEnds()
        {
            _endsGreen = Glow("Bulb_Go", Palette.ExtractGreen, 1.8f);
            EndsShaft();
            EndsBroker();
            EndsGas();
            EndsStore();
            EndsDrain();
        }

        // Places below are given like those in BenSatLayout, from the middle of the vestibule
        private static PropKit EndsPut(float x, float z, float yaw = 0f, float y = 0f) => Put(BenSatLayout.Cellar.x + x, BenSatLayout.Cellar.y + z, yaw, y);
        private static void EndsBlock(float x, float z, float w, float h, float d, float yaw = 0f) => Block(BenSatLayout.Cellar.x + x, BenSatLayout.Cellar.y + z, w, h, d, yaw);
        private static void EndsMark(Material mat, float x, float z, float w, float d, float yaw, float lift = 0f) => EndsPut(x, z).Picture(mat, new Vector3(0f, EndsPaint + lift, 0f), w, d, Quaternion.Euler(90f, yaw, 0f));

        // ------------------------------------------------------------------ strong room in the market

        /// <summary>Door of the strong room: 2.2 x 2.8 m, the origin in its middle, seen from both sides.</summary>
        internal static void SteelRoomDoor(PropKit k)
        {
            Material grey = EndsGrey;
            k.Box(grey, Vector3.zero, new Vector3(2.18f, 2.78f, 0.2f), 0.04f);
            foreach (float f in new[] { -1f, 1f })
            {
                Quaternion q = Quaternion.Euler(0f, f < 0f ? 0f : 180f, 0f);
                float z = f * 0.11f;
                foreach (float s in new[] { -1f, 1f })
                {
                    k.Box(_dark, new Vector3(s * 1.01f, 0f, z), new Vector3(0.15f, 2.76f, 0.05f), 0.015f);
                    k.Box(_dark, new Vector3(0f, s * 1.31f, z), new Vector3(2.14f, 0.15f, 0.05f), 0.015f);
                    for (int i = 0; i < 6; i++) k.Ball(_steel, new Vector3(s * 1.01f, -1.1f + i * 0.44f, f * 0.138f), new Vector3(0.07f, 0.07f, 0.04f), 7);
                    for (int i = 0; i < 4; i++) k.Ball(_steel, new Vector3(-0.66f + i * 0.44f, s * 1.31f, f * 0.138f), new Vector3(0.07f, 0.07f, 0.04f), 7);
                    // Bolts that the wheel draws back, in their guides
                    k.Box(_dark, new Vector3(s * 0.6f, 0f, f * 0.13f), new Vector3(0.7f, 0.1f, 0.05f), 0.015f);
                    k.Box(_dark, new Vector3(0f, s * 0.62f, f * 0.13f), new Vector3(0.1f, 0.58f, 0.05f), 0.015f);
                    k.Box(grey, new Vector3(s * 0.7f, 0f, f * 0.145f), new Vector3(0.12f, 0.24f, 0.05f), 0.015f);
                    k.Box(grey, new Vector3(0f, s * 0.7f, f * 0.145f), new Vector3(0.24f, 0.12f, 0.05f), 0.015f);
                }
                foreach (float y in new[] { -0.84f, 0.84f }) k.Cyl(_dark, new Vector3(1.02f, y - 0.17f, f * 0.12f), new Vector3(1.02f, y + 0.17f, f * 0.12f), 0.065f, -1f, 10);
                // The wheel
                k.Cyl(_dark, new Vector3(0f, 0f, f * 0.1f), new Vector3(0f, 0f, f * 0.165f), 0.26f, -1f, 22);
                k.Ring(_cream, new Vector3(0f, 0f, f * 0.21f), Vector3.forward, 0.4f, 0.036f, 26);
                for (int i = 0; i < 3; i++) k.Box(_cream, new Vector3(0f, 0f, f * 0.21f), new Vector3(0.78f, 0.055f, 0.04f), 0.015f, Quaternion.Euler(0f, 0f, i * 60f + 15f));
                k.Ball(_dark, new Vector3(0f, 0f, f * 0.215f), new Vector3(0.16f, 0.16f, 0.07f), 10);
                // Slit to look through, keyhole, stripe, number
                k.Box(_dark, new Vector3(0f, 1.06f, f * 0.125f), new Vector3(0.66f, 0.2f, 0.05f), 0.02f);
                k.Box(_carGlass, new Vector3(0f, 1.06f, f * 0.15f), new Vector3(0.52f, 0.09f, 0.012f), 0f);
                k.Box(_brass, new Vector3(-0.76f, -0.32f, f * 0.12f), new Vector3(0.15f, 0.26f, 0.04f), 0.015f);
                k.Box(_void, new Vector3(-0.76f, -0.34f, f * 0.142f), new Vector3(0.035f, 0.09f, 0.004f), 0f);
                k.Box(_hazard, new Vector3(0f, -1.12f, f * 0.112f), new Vector3(1.86f, 0.2f, 0.02f), 0f);
                var plate = new Vector3(0.56f, 0.62f, f * 0.112f);
                k.Box(_cream, plate, new Vector3(0.5f, 0.24f, 0.024f), 0.008f);
                Stamp(k, RedCase, plate + new Vector3(0f, 0f, f * 0.015f), q, 0.14f, _black);
                k.Picture(_rustStain, new Vector3(-0.5f, -0.72f, f * 0.126f), 0.8f, 0.7f, q);
                k.Picture(_rustStain, new Vector3(0.7f, 0.2f, f * 0.126f), 0.5f, 0.9f, q);
            }
        }

        private static void EndsShaft()
        {
            Rect s = BenSatLayout.Shaft;
            const float high = 3.4f, half = 1.1f, thick = 0.5f;
            float door = BenSatLayout.ShaftDoor, line = s.yMin + thick * 0.5f;
            MotelWall(s.xMin, door - half, s.yMin, s.yMin + thick, high, _brick, 20f);
            MotelWall(door + half, s.xMax, s.yMin, s.yMin + thick, high, _brick, 20f);
            MotelWall(s.xMin, s.xMin + thick, s.yMin + thick, s.yMax, high, _brick, 20f);

            // Steel frame around the door, its stripes and its lamp
            PropKit k = Put(door, line);
            k.Box(_dark, new Vector3(0f, 2.93f, 0f), new Vector3(2.5f, 0.28f, 0.7f), 0.03f);
            k.Box(_brick, new Vector3(0f, 3.2f, 0f), new Vector3(2.2f, 0.4f, thick), 0.01f);
            k.Box(_wall, new Vector3(0f, 3.44f, 0f), new Vector3(2.3f, 0.12f, 0.7f), 0.03f);
            foreach (float a in new[] { -1f, 1f })
            {
                k.Box(_dark, new Vector3(a * 1.09f, 1.45f, 0f), new Vector3(0.1f, 2.9f, 0.7f), 0.02f);
                k.Box(_dark, new Vector3(a * 1.31f, 1.5f, -0.335f), new Vector3(0.36f, 2.98f, 0.04f), 0.012f);
                k.Box(_hazard, new Vector3(a * 1.31f, 1.3f, -0.36f), new Vector3(0.24f, 1.7f, 0.012f), 0f);
                foreach (float y in new[] { 0.3f, 2.3f, 2.76f }) k.Ball(_steel, new Vector3(a * 1.31f, y, -0.36f), new Vector3(0.09f, 0.09f, 0.05f), 7);
            }
            k.Box(_cream, new Vector3(0f, 3.17f, -0.27f), new Vector3(1f, 0.34f, 0.04f), 0.01f);
            Stamp(k, RedCase, new Vector3(0f, 3.17f, -0.295f), Quaternion.identity, 0.22f, _red);
            foreach (float a in new[] { -0.82f, 0.82f })
            {
                k.Box(_dark, new Vector3(a, 3.17f, -0.28f), new Vector3(0.22f, 0.22f, 0.08f), 0.02f);
                k.Ball(_tail, new Vector3(a, 3.17f, -0.35f), new Vector3(0.17f, 0.17f, 0.14f), 10);
                k.Ring(_dark, new Vector3(a, 3.17f, -0.36f), Vector3.forward, 0.1f, 0.014f, 14);
            }

            // Plates riveted over the bricks towards the market, cables that come out of the wall
            EndsPlates(Put((door + 1.56f + s.xMax - 0.46f) * 0.5f, s.yMin), s.xMax - 0.46f - door - 1.56f, 3);
            EndsPlates(Put(s.xMin, 112.3f, 90f), 5.4f, 4);
            k = Put(-94.6f, s.yMin - 0.05f);
            Stamp(k, RedCase, new Vector3(0.06f, 1.75f, -0.03f), Quaternion.identity, 0.46f, _black);
            foreach (var (a, l) in new[] { (-0.5f, 0.24f), (0.34f, 0.34f) }) k.Box(_black, new Vector3(a, 1.52f - l * 0.5f, -0.03f), new Vector3(0.035f, l, 0.008f), 0f);
            k.Box(_cream, new Vector3(1.24f, 1.5f, -0.1f), new Vector3(0.44f, 0.6f, 0.2f), 0.03f); // the box they are switched on with
            k.Box(_dark, new Vector3(1.24f, 1.6f, -0.21f), new Vector3(0.3f, 0.22f, 0.02f), 0.01f);
            foreach (float a in new[] { -0.07f, 0.07f }) k.Ball(a < 0f ? _tail : _endsGreen, new Vector3(1.24f + a, 1.61f, -0.225f), new Vector3(0.07f, 0.07f, 0.04f), 8);
            VoltSign(k, new Vector3(1.24f, 1.35f, -0.21f), Quaternion.identity, 0.1f);
            for (int i = 0; i < 3; i++) k.Tube(i == 1 ? _steel : _black, 0.028f, new Vector3(1.12f + i * 0.12f, 1.78f, -0.1f), new Vector3(1.12f + i * 0.12f, 3f + i * 0.08f, -0.1f), new Vector3(-1.36f, 3f + i * 0.08f, -0.1f));
            foreach (float a in new[] { -1f, 0.1f }) k.Box(_dark, new Vector3(a, 3.08f, -0.1f), new Vector3(0.07f, 0.34f, 0.1f), 0.01f);

            // Inside: worn plates from the door to the hatch, the prints of what was dragged over them
            foreach (var (x, z, w, d) in new[] { (-98.2f, 110.3f, 1.8f, 1.6f), (-97.9f, 111.95f, 1.8f, 1.6f), (-96.4f, 111.6f, 1.1f, 1.7f) })
            {
                PropKit p = Put(x, z, 0f, PadTop + 0.02f);
                p.Box(_tread, new Vector3(0f, 0.012f, 0f), new Vector3(w, 0.024f, d), 0.006f);
                foreach (float a in new[] { -1f, 1f }) foreach (float b in new[] { -1f, 1f }) p.Cyl(_dark, new Vector3(a * (w * 0.5f - 0.1f), 0.02f, b * (d * 0.5f - 0.1f)), new Vector3(a * (w * 0.5f - 0.1f), 0.032f, b * (d * 0.5f - 0.1f)), 0.035f, -1f, 7);
            }
            foreach (float a in new[] { -0.24f, 0.24f }) Put(-97.4f + a, 111.4f, 52f, PadTop + 0.05f).Box(_joint, Vector3.zero, new Vector3(0.05f, 0.006f, 2.6f), 0f);
            Mark(_stain, -96.6f, 110.4f, 2.6f, 1.8f, 24f, 0.03f);
            EndsHatch(BenSatLayout.Hatch.x, BenSatLayout.Hatch.y);

            // Army goods along the walls, boxes with the number of the institute
            MarketAmmo(-98.4f, 114.95f, 0f);
            MarketAmmo(-93.05f, 110.4f, 90f);
            RedCool(-96.75f, 115.12f, 0f);
            RedCool(-96.73f, 115.12f, 0.42f);
            Block(-96.75f, 115.12f, 0.6f, 0.85f, 0.5f);
            RedCarrier(-99.3f, 113.1f, 0f, -90f, false);
            Block(-99.3f, 113.1f, 0.72f, 0.6f, 0.54f);
            k = Put(-96.25f, s.yMax);
            Stamp(k, RedCase, new Vector3(0f, 2.4f, -0.014f), Quaternion.identity, 0.5f, _cream);
            k.Box(_cream, new Vector3(0f, 2.04f, -0.014f), new Vector3(1.5f, 0.05f, 0.01f), 0f);
            EndsCageLamp(Put(BenSatLayout.Hatch.x, s.yMax), new Vector3(0f, 2.75f, -0.1f), _bulbCool);
            foreach (var (x, z) in new[] { (-97f, 113.4f), (-95.9f, 110.2f), (-98.9f, 111.2f) }) Paper(x, z, 0.05f);
        }

        /// <summary>Riveted steel sheets on a wall that faces -Z, w metres wide.</summary>
        private static void EndsPlates(PropKit k, float w, int n)
        {
            float each = w / n;
            Material grey = EndsGrey;
            for (int i = 0; i < n; i++)
            {
                float x = (i + 0.5f - n * 0.5f) * each;
                k.Box(grey, new Vector3(x, 1.62f, -0.02f), new Vector3(each - 0.05f, 2.3f, 0.05f), 0.015f);
                foreach (float a in new[] { -1f, 1f })
                    for (int j = 0; j < 4; j++) k.Ball(_dark, new Vector3(x + a * (each * 0.5f - 0.12f), 0.62f + j * 0.667f, -0.05f), new Vector3(0.07f, 0.07f, 0.04f), 6);
                if (i % 2 == 0) k.Picture(_rustStain, new Vector3(x + 0.1f, 1f, -0.049f), each * 0.8f, 1f);
            }
            k.Box(_dark, new Vector3(0f, 2.8f, -0.03f), new Vector3(w, 0.1f, 0.08f), 0.015f);
            k.Box(_hazard, new Vector3(0f, 0.55f, -0.05f), new Vector3(w - 0.04f, 0.18f, 0.016f), 0f);
        }

        /// <summary>Lamp in a cage on a wall that faces -Z. The light itself is made by whoever hangs it.</summary>
        private static void EndsCageLamp(PropKit k, Vector3 p, Material glow)
        {
            k.Box(_dark, p + new Vector3(0f, 0f, 0.06f), new Vector3(0.26f, 0.4f, 0.08f), 0.02f);
            k.Cyl(_dark, p + new Vector3(0f, 0.17f, -0.06f), p + new Vector3(0f, 0.23f, -0.06f), 0.13f, 0.1f, 12);
            k.Ball(glow, p + new Vector3(0f, 0.02f, -0.06f), new Vector3(0.18f, 0.28f, 0.18f), 10);
            foreach (float y in new[] { -0.08f, 0.08f }) k.Ring(_dark, p + new Vector3(0f, y, -0.06f), Vector3.up, 0.115f, 0.012f, 12);
            for (int i = 0; i < 4; i++)
            {
                Vector3 side = Quaternion.Euler(0f, 45f + i * 90f, 0f) * Vector3.forward * 0.115f;
                k.Tube(_dark, 0.01f, p + side + new Vector3(0f, 0.18f, -0.06f), p + side + new Vector3(0f, -0.1f, -0.06f), p + new Vector3(0f, -0.17f, -0.06f));
            }
        }

        /// <summary>The hatch: a steel collar, the ladder that goes down in it, cold light from below and the lid thrown back.</summary>
        private static void EndsHatch(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop + 0.02f);
            k.Box(_tread, new Vector3(0f, 0.012f, 0f), new Vector3(2.5f, 0.024f, 2.3f), 0.006f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_hazard, new Vector3(s * 1.12f, 0.028f, 0f), new Vector3(0.2f, 0.012f, 2.26f), 0f);
                k.Box(_hazard, new Vector3(0f, 0.028f, s * 1.02f), new Vector3(2.04f, 0.012f, 0.2f), 0f);
                // Collar
                k.Box(_steel, new Vector3(s * 0.7f, 0.18f, 0f), new Vector3(0.14f, 0.36f, 1.42f), 0.02f);
                k.Box(_steel, new Vector3(0f, 0.18f, s * 0.64f), new Vector3(1.26f, 0.36f, 0.14f), 0.02f);
                k.Box(_dark, new Vector3(s * 0.7f, 0.37f, 0f), new Vector3(0.22f, 0.05f, 1.5f), 0.015f);
                k.Box(_dark, new Vector3(0f, 0.37f, s * 0.64f), new Vector3(1.2f, 0.05f, 0.22f), 0.015f);
                for (int i = 0; i < 4; i++) k.Ball(_steel, new Vector3(s * 0.7f, 0.395f, -0.54f + i * 0.36f), new Vector3(0.07f, 0.04f, 0.07f), 6);
                k.Box(_dark, new Vector3(s * 0.615f, 0.2f, 0f), new Vector3(0.03f, 0.32f, 1.14f), 0f);
                // Bow to hold on to while climbing out
                k.Tube(_amber, 0.03f, new Vector3(s * 0.7f, 0.36f, -0.52f), new Vector3(s * 0.7f, 0.92f, -0.46f), new Vector3(s * 0.7f, 0.96f, -0.16f), new Vector3(s * 0.7f, 0.38f, -0.02f));
            }
            k.Box(_hazard, new Vector3(0f, 0.2f, -0.715f), new Vector3(1.3f, 0.17f, 0.012f), 0f);
            // Looking down: the ladder runs away into the dark, at its foot the lamps are on
            k.Box(_void, new Vector3(0f, 0.032f, 0f), new Vector3(1.24f, 0.016f, 1.14f), 0f);
            k.Box(_dark, new Vector3(0f, 0.2f, 0.56f), new Vector3(1.22f, 0.32f, 0.03f), 0f);
            k.Box(_bulbCool, new Vector3(0f, 0.044f, -0.3f), new Vector3(0.52f, 0.012f, 0.2f), 0f);
            k.Box(_sea, new Vector3(0f, 0.042f, -0.24f), new Vector3(0.8f, 0.01f, 0.42f), 0f);
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 top = new Vector3(s * 0.3f, 0.34f, 0.5f), bend = new Vector3(s * 0.29f, 0.09f, 0.44f), foot = new Vector3(s * 0.2f, 0.07f, -0.34f);
                k.Tube(_steel, 0.032f, top, bend, foot);
            }
            for (int i = 0; i < 6; i++)
            {
                float t = i / 5f, w = Mathf.Lerp(0.29f, 0.2f, t);
                Vector3 c = i == 0 ? new Vector3(0f, 0.25f, 0.48f) : new Vector3(0f, 0.09f - t * 0.02f, Mathf.Lerp(0.5f, -0.3f, Mathf.Sqrt(t)));
                k.Cyl(_steel, c - Vector3.right * w, c + Vector3.right * w, 0.026f - t * 0.008f, -1f, 7);
            }

            // The lid, leaning on two struts; its inside looks at the camera
            foreach (float s in new[] { -0.4f, 0.4f }) k.Cyl(_dark, new Vector3(s - 0.12f, 0.42f, 0.74f), new Vector3(s + 0.12f, 0.42f, 0.74f), 0.06f, -1f, 10);
            Matrix4x4 was = k.Frame;
            k.Shift(new Vector3(0f, 0.42f, 0.74f), Quaternion.Euler(104f, 0f, 0f));
            Quaternion look = Quaternion.LookRotation(Vector3.up, Vector3.back); // drawn on its underside, read from the south
            k.Box(EndsGrey, new Vector3(0f, 0f, -0.68f), new Vector3(1.44f, 0.1f, 1.32f), 0.03f);
            k.Box(_rubber, new Vector3(0f, -0.055f, -0.68f), new Vector3(1.26f, 0.03f, 1.14f), 0.01f);
            k.Box(_dark, new Vector3(0f, -0.07f, -0.68f), new Vector3(1.12f, 0.03f, 1f), 0.01f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_steel, new Vector3(s * 0.44f, -0.09f, -0.68f), new Vector3(0.09f, 0.05f, 0.98f), 0.015f);
                foreach (float e in new[] { -0.26f, -1.1f }) k.Box(_amber, new Vector3(s * 0.62f, -0.07f, e), new Vector3(0.14f, 0.07f, 0.16f), 0.02f); // dogs that hold it shut
            }
            k.Cyl(_dark, new Vector3(0f, -0.08f, -0.5f), new Vector3(0f, -0.19f, -0.5f), 0.07f, -1f, 12);
            k.Ring(_red, new Vector3(0f, -0.2f, -0.5f), Vector3.up, 0.24f, 0.034f, 22);
            for (int i = 0; i < 3; i++) k.Box(_red, new Vector3(0f, -0.2f, -0.5f), new Vector3(0.46f, 0.035f, 0.045f), 0.01f, Quaternion.Euler(0f, i * 60f, 0f));
            k.Box(_cream, new Vector3(0f, -0.09f, -1f), new Vector3(0.66f, 0.02f, 0.3f), 0.006f);
            Stamp(k, RedCase, new Vector3(0f, -0.104f, -1f), look, 0.18f, _black);
            k.Frame = was;
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_dark, new Vector3(s * 0.66f, 0.4f, 0.3f), new Vector3(s * 0.66f, 1.12f, 0.86f), 0.022f, -1f, 7);
                k.Cyl(_steel, new Vector3(s * 0.66f, 0.4f, 0.3f), new Vector3(s * 0.66f, 0.78f, 0.595f), 0.036f, -1f, 9);
            }
            Block(x, z + 0.08f, 1.6f, 1.2f, 1.6f);
            PointLight("StrongRoom", new Vector3(x, 1.5f, z - 0.35f), Color.Lerp(Palette.ArmorBlue, Palette.HeroCream, 0.25f), 6f, 7f);
        }

        // ------------------------------------------------------------------ the broker

        private static void EndsBroker()
        {
            float wall = BenSatLayout.Landing.yMax - 0.34f;
            const float cx = -17.3f;
            // Rug and light: the only warm corner down here
            PropKit k = EndsPut(cx, 3.9f, 0f, EndsPaint - 0.02f);
            k.Box(_fabricRust, new Vector3(0f, 0.012f, 0f), new Vector3(3.6f, 0.024f, 2.5f), 0.006f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_fabricCream, new Vector3(s * 1.6f, 0.02f, 0f), new Vector3(0.1f, 0.02f, 2.4f), 0.004f);
                k.Box(_fabricBlue, new Vector3(s * 1.42f, 0.02f, 0f), new Vector3(0.14f, 0.018f, 2.4f), 0.004f);
                for (int i = 0; i < 12; i++) k.Box(_fabricCream, new Vector3(s * 1.86f, 0.006f, -1.15f + i * 0.21f), new Vector3(0.14f, 0.01f, 0.04f), 0f);
            }

            EndsBrokerTable(-15.55f, 3.75f);
            EndsBrokerCase(-19.3f, 4.35f);

            // Suitcases packed for leaving
            void Case(float x, float z, float yaw, float y, Vector3 s, Material skin, bool straps)
            {
                PropKit c = EndsPut(x, z, yaw, y);
                c.Box(skin, new Vector3(0f, s.y * 0.5f, 0f), s, 0.05f);
                c.Box(_dark, new Vector3(0f, s.y * 0.58f, 0f), new Vector3(s.x + 0.015f, 0.025f, s.z + 0.015f), 0.004f);
                foreach (float a in new[] { -1f, 1f })
                {
                    foreach (float b in new[] { -1f, 1f }) foreach (float h in new[] { 0.05f, s.y - 0.05f }) c.Box(_brass, new Vector3(a * (s.x * 0.5f - 0.04f), h, b * (s.z * 0.5f - 0.04f)), new Vector3(0.11f, 0.11f, 0.11f), 0.02f);
                    c.Box(_brass, new Vector3(a * s.x * 0.27f, s.y * 0.58f, -s.z * 0.5f - 0.012f), new Vector3(0.08f, 0.1f, 0.03f), 0.008f);
                    if (straps) c.Box(_woodDark, new Vector3(a * s.x * 0.36f, s.y * 0.5f, 0f), new Vector3(0.07f, s.y + 0.02f, s.z + 0.025f), 0.01f);
                }
                c.Tube(_dark, 0.02f, new Vector3(-0.1f, s.y * 0.58f, -s.z * 0.5f), new Vector3(-0.09f, s.y * 0.58f, -s.z * 0.5f - 0.07f), new Vector3(0.09f, s.y * 0.58f, -s.z * 0.5f - 0.07f), new Vector3(0.1f, s.y * 0.58f, -s.z * 0.5f));
            }
            Case(-19.2f, 6.05f, 6f, 0.03f, new Vector3(1.2f, 0.42f, 0.74f), _rustPaint, true);
            Case(-19.25f, 6.05f, -5f, 0.45f, new Vector3(1.02f, 0.34f, 0.64f), _olive, false);
            Case(-19.14f, 6.02f, 11f, 0.79f, new Vector3(0.8f, 0.28f, 0.5f), _woodDark, true);
            Case(-18.2f, 6.3f, 82f, 0.03f, new Vector3(0.72f, 0.56f, 0.24f), _teal, false);
            EndsBlock(-19.2f, 6.05f, 1.3f, 1.05f, 0.85f);
            EndsBlock(-18.2f, 6.3f, 0.34f, 0.6f, 0.75f);
            k = EndsPut(-19.1f, 6f, 24f, 1.07f); // a wireless on top, he likes to know who is coming
            k.Box(_cream, new Vector3(0f, 0.13f, 0f), new Vector3(0.44f, 0.26f, 0.2f), 0.035f);
            k.Box(_dark, new Vector3(-0.09f, 0.13f, -0.1f), new Vector3(0.2f, 0.19f, 0.02f), 0.01f);
            k.Box(_bulb, new Vector3(0.12f, 0.18f, -0.102f), new Vector3(0.14f, 0.05f, 0.012f), 0f);
            k.Cyl(_brass, new Vector3(0.12f, 0.08f, -0.09f), new Vector3(0.12f, 0.08f, -0.13f), 0.035f, -1f, 10);
            k.Cyl(_steel, new Vector3(0.18f, 0.25f, 0.06f), new Vector3(0.36f, 0.68f, 0.06f), 0.01f, -1f, 5);

            // Coat rack in the corner: a second hat, a scarf, an umbrella
            k = EndsPut(-15.05f, 6.1f);
            k.Cyl(_woodDark, new Vector3(0f, 0.05f, 0f), new Vector3(0f, 1.95f, 0f), 0.05f, 0.04f, 10);
            k.Ball(_brass, new Vector3(0f, 1.99f, 0f), Vector3.one * 0.12f, 8);
            for (int i = 0; i < 4; i++)
            {
                Quaternion q = Quaternion.Euler(0f, 45f + i * 90f, 0f);
                k.Tube(_woodDark, 0.03f, new Vector3(0f, 0.22f, 0f), q * new Vector3(0f, 0.12f, 0.2f), q * new Vector3(0f, 0.03f, 0.34f));
                k.Tube(_woodDark, 0.024f, new Vector3(0f, 1.7f, 0f), q * new Vector3(0f, 1.7f, 0.2f), q * new Vector3(0f, 1.86f, 0.28f));
                k.Ball(_brass, q * new Vector3(0f, 1.88f, 0.28f), Vector3.one * 0.06f, 6);
            }
            k.Box(_fabricGrey, new Vector3(0.12f, 1.14f, -0.2f), new Vector3(0.62f, 1.06f, 0.2f), 0.08f, Quaternion.Euler(0f, -8f, 0f));
            k.Box(_fabricGrey, new Vector3(-0.2f, 1.2f, -0.24f), new Vector3(0.17f, 0.8f, 0.17f), 0.07f, Quaternion.Euler(0f, 0f, -5f));
            k.Box(_fabricGrey, new Vector3(0.42f, 1.2f, -0.2f), new Vector3(0.17f, 0.8f, 0.17f), 0.07f, Quaternion.Euler(0f, 0f, 5f));
            for (int i = 0; i < 3; i++) k.Ball(_brass, new Vector3(0.1f, 1.38f - i * 0.24f, -0.31f), new Vector3(0.05f, 0.05f, 0.03f), 6);
            k.Box(_fabricRust, new Vector3(0.02f, 1.4f, -0.33f), new Vector3(0.12f, 0.74f, 0.05f), 0.02f, Quaternion.Euler(0f, 0f, 4f));
            Quaternion hat = Quaternion.Euler(-14f, 0f, 10f);
            var at = new Vector3(-0.22f, 1.95f, -0.16f);
            k.Cyl(_fabricCream, at, at + hat * new Vector3(0f, 0.025f, 0f), 0.27f, -1f, 20);
            k.Cyl(_fabricCream, at, at + hat * new Vector3(0f, 0.2f, 0f), 0.165f, 0.14f, 18, 0.04f);
            k.Cyl(_black, at + hat * new Vector3(0f, 0.025f, 0f), at + hat * new Vector3(0f, 0.08f, 0f), 0.17f, 0.166f, 18, 0f);
            k.Cyl(_black, new Vector3(-0.32f, 0.06f, -0.12f), new Vector3(-0.18f, 1f, -0.02f), 0.035f, 0.055f, 9);
            k.Ring(_woodLight, new Vector3(-0.17f, 1.1f, -0.02f), Vector3.forward, 0.06f, 0.016f, 12);
            EndsBlock(-15.05f, 6.05f, 0.7f, 2f, 0.6f);

            // What he keeps on the wall: a map with his ways, two faces that are looked for, a small shelf
            k = EndsPut(-16.9f, wall);
            k.Box(_woodDark, new Vector3(0f, 1.72f, -0.03f), new Vector3(1.4f, 1.02f, 0.05f), 0.015f);
            k.Picture(_map, new Vector3(0f, 1.72f, -0.062f), 1.28f, 0.9f);
            Vector3[] pins = { new Vector3(-0.44f, 1.96f, -0.08f), new Vector3(-0.1f, 1.62f, -0.08f), new Vector3(0.3f, 1.84f, -0.08f), new Vector3(0.48f, 1.46f, -0.08f) };
            for (int i = 0; i < pins.Length; i++)
            {
                k.Ball(_red, pins[i], Vector3.one * 0.06f, 7);
                if (i > 0) k.Cyl(_red, pins[i - 1], pins[i], 0.011f, -1f, 5);
            }
            k.Picture(_posters[0], new Vector3(1.12f, 1.7f, -0.02f), 0.6f, 0.84f, Quaternion.Euler(0f, 0f, -4f));
            BulbString(BenSatLayout.Under(-20.2f, wall - 0.12f, 2.62f), BenSatLayout.Under(-14.5f, wall - 0.12f, 2.62f), 9);

            // Folding stool he never sits on for long
            k = EndsPut(-16.35f, 5.75f, 18f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_steel, new Vector3(-0.2f, 0.02f, s * 0.17f), new Vector3(0.2f, 0.46f, s * 0.17f), 0.018f, -1f, 6);
                k.Cyl(_steel, new Vector3(0.2f, 0.02f, s * 0.15f), new Vector3(-0.2f, 0.46f, s * 0.15f), 0.018f, -1f, 6);
            }
            k.Box(_fabricSage, new Vector3(0f, 0.47f, 0f), new Vector3(0.46f, 0.05f, 0.4f), 0.02f);
            k.Box(_paper, new Vector3(0.02f, 0.505f, 0f), new Vector3(0.3f, 0.02f, 0.24f), 0.004f, Quaternion.Euler(0f, 24f, 0f));
            EndsBlock(-16.35f, 5.75f, 0.45f, 0.5f, 0.4f);

            // Lamp on its cable, off to the side so that it hides nobody
            EndsLamp(-15.9f, 3.1f, 2.5f, _teal, _bulb);
            PointLight("BrokerLamp", BenSatLayout.Under(-16.7f, 3.2f, 2.3f), Palette.BulbWarm, 8f, 9f);
        }

        /// <summary>Wide tin shade on a cable, as they hang everywhere in the town.</summary>
        private static void EndsLamp(float x, float z, float y, Material shade, Material bulb)
        {
            PropKit k = EndsPut(x, z, 0f, y);
            k.Cyl(_black, new Vector3(0f, 0.2f, 0f), new Vector3(0f, 0.9f, 0f), 0.015f, -1f, 5);
            k.Cyl(_dark, new Vector3(0f, 0.13f, 0f), new Vector3(0f, 0.25f, 0f), 0.09f, 0.05f, 12);
            k.Cyl(shade, new Vector3(0f, -0.06f, 0f), new Vector3(0f, 0.14f, 0f), 0.36f, 0.1f, 20, 0.01f);
            k.Ball(bulb, new Vector3(0f, -0.08f, 0f), new Vector3(0.21f, 0.18f, 0.21f), 10);
        }

        /// <summary>Folding table with what he offers today, and his cash.</summary>
        private static void EndsBrokerTable(float x, float z)
        {
            PropKit k = EndsPut(x, z);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_steel, new Vector3(s * 0.84f, 0.02f, -0.36f), new Vector3(s * 0.84f, 0.78f, 0.36f), 0.024f, -1f, 7);
                k.Cyl(_steel, new Vector3(s * 0.8f, 0.02f, 0.36f), new Vector3(s * 0.8f, 0.78f, -0.36f), 0.024f, -1f, 7);
                k.Ball(_dark, new Vector3(s * 0.82f, 0.4f, 0f), Vector3.one * 0.08f, 7);
                k.Cyl(_steel, new Vector3(-0.84f, 0.06f, s * 0.36f), new Vector3(0.84f, 0.06f, s * 0.36f), 0.018f, -1f, 6);
            }
            k.Box(_dark, new Vector3(0f, 0.78f, 0f), new Vector3(2f, 0.05f, 0.96f), 0.012f);
            for (int i = 0; i < 4; i++) k.Box(_woodLight, new Vector3(0f, 0.815f, -0.36f + i * 0.24f), new Vector3(1.98f, 0.04f, 0.225f), 0.01f);
            k.Box(_fabricBlue, new Vector3(0.05f, 0.842f, -0.02f), new Vector3(1.36f, 0.016f, 1.02f), 0.005f);
            k.Box(_fabricBlue, new Vector3(0.05f, 0.7f, -0.52f), new Vector3(1.34f, 0.3f, 0.025f), 0.01f, Quaternion.Euler(-4f, 0f, 0f));
            for (int i = 0; i < 3; i++) k.Box(_fabricCream, new Vector3(0.05f, 0.6f + i * 0.04f, -0.538f + i * 0.001f), new Vector3(1.3f, 0.014f, 0.012f), 0f, Quaternion.Euler(-4f, 0f, 0f));
            const float top = 0.852f;

            // First-aid cases
            foreach (var (a, b, y, yaw) in new[] { (-0.38f, 0.2f, 0f, 8f), (-0.36f, 0.2f, 0.19f, -9f) })
            {
                Quaternion q = Quaternion.Euler(0f, yaw, 0f);
                var c = new Vector3(a, top + y + 0.09f, b);
                k.Box(_cream, c, new Vector3(0.46f, 0.18f, 0.32f), 0.03f, q);
                k.Box(_red, c + q * new Vector3(0f, 0.092f, 0f), new Vector3(0.18f, 0.008f, 0.06f), 0f, q);
                k.Box(_red, c + q * new Vector3(0f, 0.092f, 0f), new Vector3(0.06f, 0.008f, 0.18f), 0f, q);
                k.Box(_red, c + q * new Vector3(0f, 0.01f, -0.163f), new Vector3(0.13f, 0.045f, 0.01f), 0f, q);
                k.Box(_red, c + q * new Vector3(0f, 0.01f, -0.163f), new Vector3(0.045f, 0.13f, 0.01f), 0f, q);
            }
            // Breathing mask on a block of wood
            k.Box(_woodDark, new Vector3(0.18f, top + 0.05f, 0.16f), new Vector3(0.24f, 0.1f, 0.22f), 0.02f);
            var m = new Vector3(0.18f, top + 0.24f, 0.14f);
            k.Ball(_rubber, m, new Vector3(0.32f, 0.34f, 0.32f), 12);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_steel, m + new Vector3(s * 0.075f, 0.05f, -0.11f), m + new Vector3(s * 0.085f, 0.06f, -0.17f), 0.068f, -1f, 12);
                k.Cyl(_carGlass, m + new Vector3(s * 0.085f, 0.06f, -0.17f), m + new Vector3(s * 0.086f, 0.061f, -0.176f), 0.055f, -1f, 12, 0f);
            }
            k.Cyl(_olive, m + new Vector3(0f, -0.07f, -0.12f), m + new Vector3(0f, -0.1f, -0.25f), 0.07f, 0.08f, 12);
            // Injectors in their tray, two fuses
            k.Box(_steel, new Vector3(-0.38f, top + 0.012f, -0.24f), new Vector3(0.44f, 0.024f, 0.26f), 0.008f);
            for (int i = 0; i < 3; i++)
            {
                var a = new Vector3(-0.54f + i * 0.15f, top + 0.055f, -0.24f);
                k.Cyl(i == 1 ? _red : _amber, a + Vector3.back * 0.09f, a + Vector3.forward * 0.05f, 0.035f, -1f, 9);
                k.Cyl(_cream, a + Vector3.forward * 0.05f, a + Vector3.forward * 0.09f, 0.02f, -1f, 7);
                k.Cyl(_steel, a + Vector3.back * 0.09f, a + Vector3.back * 0.13f, 0.012f, -1f, 5);
            }
            for (int i = 0; i < 2; i++)
            {
                Vector3 a = new Vector3(0.1f, top + 0.05f, -0.2f - i * 0.14f), b = a + new Vector3(0.24f, 0f, 0.03f);
                k.Cyl(_cream, a, b, 0.045f, -1f, 10);
                k.Cyl(_brass, a - (b - a) * 0.2f, a + (b - a) * 0.12f, 0.052f, -1f, 10);
                k.Cyl(_brass, b - (b - a) * 0.12f, b + (b - a) * 0.2f, 0.052f, -1f, 10);
            }
            // The dear key on a cushion, a red cross on its tag
            k.Box(_fabricRust, new Vector3(0.6f, top + 0.035f, -0.16f), new Vector3(0.36f, 0.07f, 0.34f), 0.03f, Quaternion.Euler(0f, 10f, 0f));
            k.Ring(_dark, new Vector3(0.56f, top + 0.085f, -0.06f), Vector3.up, 0.05f, 0.016f, 12);
            k.Cyl(_dark, new Vector3(0.56f, top + 0.085f, -0.11f), new Vector3(0.56f, top + 0.085f, -0.28f), 0.017f, -1f, 6);
            k.Box(_dark, new Vector3(0.59f, top + 0.085f, -0.26f), new Vector3(0.06f, 0.025f, 0.05f), 0.004f);
            k.Box(_paper, new Vector3(0.67f, top + 0.08f, -0.12f), new Vector3(0.13f, 0.01f, 0.17f), 0f);
            foreach (float s in new[] { -1f, 1f }) k.Box(_red, new Vector3(0.67f, top + 0.087f, -0.12f), new Vector3(0.17f, 0.006f, 0.03f), 0f, Quaternion.Euler(0f, s * 52f, 0f));
            // Purses, coins in little towers, the book of debts
            foreach (var (a, b, r) in new[] { (0.62f, 0.26f, 0.13f), (0.82f, 0.18f, 0.11f) })
            {
                k.Ball(_sack, new Vector3(a, top + r * 0.8f, b), new Vector3(r * 2f, r * 1.7f, r * 2f), 11);
                k.Cyl(_sack, new Vector3(a, top + r * 1.5f, b), new Vector3(a, top + r * 2.2f, b), r * 0.35f, r * 0.62f, 10);
                k.Ring(_red, new Vector3(a, top + r * 1.62f, b), Vector3.up, r * 0.4f, 0.014f, 12);
            }
            for (int i = 0; i < 5; i++)
            {
                float a = 0.84f + i % 2 * 0.075f, b = -0.02f - i * 0.075f;
                k.Cyl(_brass, new Vector3(a, top, b), new Vector3(a, top + 0.03f + i % 3 * 0.03f, b), 0.034f, -1f, 10, 0.004f);
            }
            k.Box(_red, new Vector3(-0.82f, top - 0.005f, -0.04f), new Vector3(0.28f, 0.05f, 0.38f), 0.01f, Quaternion.Euler(0f, 6f, 0f));
            k.Box(_paper, new Vector3(-0.815f, top - 0.002f, -0.05f), new Vector3(0.26f, 0.036f, 0.37f), 0.004f, Quaternion.Euler(0f, 6f, 0f));
            k.Cyl(_brass, new Vector3(-0.86f, top + 0.032f, -0.12f), new Vector3(-0.76f, top + 0.032f, 0.06f), 0.012f, -1f, 6);
            EndsBlock(x, z, 2f, 0.95f, 1f);
        }

        /// <summary>Open suitcase on a trestle: watches in rows, a drawer full of notes.</summary>
        private static void EndsBrokerCase(float x, float z)
        {
            PropKit k = EndsPut(x, z, -14f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_woodDark, new Vector3(s * 0.42f, 0.02f, -0.3f), new Vector3(s * 0.42f, 0.56f, 0.3f), 0.03f, -1f, 7);
                k.Cyl(_woodDark, new Vector3(s * 0.38f, 0.02f, 0.3f), new Vector3(s * 0.38f, 0.56f, -0.3f), 0.03f, -1f, 7);
                k.Cyl(_woodDark, new Vector3(-0.44f, 0.56f, s * 0.3f), new Vector3(0.44f, 0.56f, s * 0.3f), 0.026f, -1f, 7);
            }
            Material skin = _woodDark;
            void Shell(Matrix4x4 at)
            {
                Matrix4x4 was = k.Frame;
                k.Frame = at;
                k.Box(skin, new Vector3(0f, 0.02f, 0f), new Vector3(1.1f, 0.04f, 0.74f), 0.012f);
                k.Box(_fabricRust, new Vector3(0f, 0.045f, 0f), new Vector3(1.02f, 0.02f, 0.66f), 0f);
                foreach (float s in new[] { -1f, 1f })
                {
                    k.Box(skin, new Vector3(s * 0.535f, 0.1f, 0f), new Vector3(0.035f, 0.2f, 0.74f), 0.01f);
                    k.Box(skin, new Vector3(0f, 0.1f, s * 0.355f), new Vector3(1.1f, 0.2f, 0.035f), 0.01f);
                    foreach (float e in new[] { -1f, 1f }) k.Box(_brass, new Vector3(s * 0.52f, 0.17f, e * 0.34f), new Vector3(0.1f, 0.09f, 0.1f), 0.015f);
                }
                k.Frame = was;
            }
            Matrix4x4 bottom = k.Frame * Matrix4x4.Translate(new Vector3(0f, 0.58f, 0f));
            Matrix4x4 lid = bottom * Matrix4x4.TRS(new Vector3(0f, 0.2f, 0.36f), Quaternion.Euler(-72f, 0f, 0f), Vector3.one) * Matrix4x4.Translate(new Vector3(0f, 0f, 0.36f)); // stands up behind it
            Shell(bottom);
            Shell(lid);
            Matrix4x4 old = k.Frame;
            k.Frame = bottom;
            for (int i = 0; i < 8; i++)
            {
                float a = -0.4f + i % 4 * 0.15f, b = -0.17f + i / 4 * 0.3f;
                k.Box(i % 2 == 0 ? _rubber : _woodDark, new Vector3(a, 0.065f, b), new Vector3(0.05f, 0.02f, 0.25f), 0f);
                k.Cyl(i % 3 == 0 ? _steel : _brass, new Vector3(a, 0.06f, b), new Vector3(a, 0.095f, b), 0.052f, -1f, 12);
                k.Cyl(_ice, new Vector3(a, 0.095f, b), new Vector3(a, 0.099f, b), 0.04f, -1f, 12, 0f);
            }
            for (int i = 0; i < 6; i++) // notes in bundles
            {
                var p = new Vector3(0.26f + i % 2 * 0.17f, 0.1f + i % 3 * 0.02f, -0.22f + i / 2 * 0.21f);
                k.Box(i % 4 == 1 ? _sea : _mint, p, new Vector3(0.14f, 0.1f + i % 3 * 0.03f, 0.18f), 0.006f);
                k.Box(_paper, p, new Vector3(0.146f, 0.104f + i % 3 * 0.03f, 0.05f), 0f);
            }
            k.Frame = lid;
            k.Box(_paper, new Vector3(-0.24f, 0.06f, 0.02f), new Vector3(0.3f, 0.01f, 0.36f), 0f, Quaternion.Euler(0f, 7f, 0f));
            for (int i = 0; i < 4; i++) k.Box(_dark, new Vector3(-0.24f, 0.068f, 0.12f - i * 0.07f), new Vector3(0.2f, 0.004f, 0.016f), 0f, Quaternion.Euler(0f, 7f, 0f));
            for (int i = 0; i < 3; i++) // passports with other names
            {
                var p = new Vector3(0.12f + i * 0.14f, 0.066f, 0.05f - i * 0.05f);
                k.Box(i == 1 ? _red : _teal, p, new Vector3(0.12f, 0.02f, 0.18f), 0.004f, Quaternion.Euler(0f, i * 9f - 6f, 0f));
                k.Cyl(_brass, p + Vector3.up * 0.01f, p + Vector3.up * 0.015f, 0.03f, -1f, 9, 0f);
            }
            k.Frame = old;
            EndsBlock(x, z, 1.15f, 0.85f, 0.8f, -14f);
        }

        // ------------------------------------------------------------------ the gas

        /// <summary>Amber triangle with a cat's skull, a corner up; read from -Z.</summary>
        private static void EndsSkullSign(PropKit k, Vector3 at, Quaternion look, float r)
        {
            Matrix4x4 was = k.Frame;
            k.Shift(at, look * Quaternion.Euler(0f, 0f, 90f));
            k.Cyl(_black, Vector3.zero, Vector3.back * 0.03f, r, -1f, 3, 0.004f);
            k.Cyl(_amber, Vector3.back * 0.03f, Vector3.back * 0.036f, r * 0.84f, -1f, 3, 0f);
            k.Frame = was;
            k.Shift(at, look);
            k.Ball(_black, new Vector3(0f, 0.02f, -0.036f) * r + Vector3.back * 0.02f, new Vector3(0.62f * r, 0.5f * r, 0.03f), 12);
            k.Box(_black, new Vector3(0f, -0.25f * r, -0.04f), new Vector3(0.3f * r, 0.2f * r, 0.014f), 0f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_black, new Vector3(s * 0.19f * r, 0.23f * r, -0.04f), new Vector3(0.18f, 0.18f, 0f) * r + Vector3.forward * 0.014f, 0f, Quaternion.Euler(0f, 0f, 45f)); // ears
                k.Ball(_amber, new Vector3(s * 0.14f * r, 0.02f * r, -0.055f), new Vector3(0.16f * r, 0.18f * r, 0.012f), 8);
                k.Box(_amber, new Vector3(s * 0.05f * r, -0.27f * r, -0.05f), new Vector3(0.03f * r, 0.15f * r, 0.008f), 0f);
            }
            k.Box(_amber, new Vector3(0f, -0.1f * r, -0.056f), new Vector3(0.07f, 0.07f, 0f) * r + Vector3.forward * 0.006f, 0f, Quaternion.Euler(0f, 0f, 45f));
            k.Frame = was;
        }

        /// <summary>Board on two feet in front of what one should not breathe.</summary>
        private static void EndsWarning(float x, float z, float yaw)
        {
            PropKit k = EndsPut(x, z, yaw);
            Quaternion tilt = Quaternion.Euler(16f, 0f, 0f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_steel, new Vector3(s * 0.32f, 0.03f, 0f), new Vector3(s * 0.32f, 1.5f, 0f), 0.028f, -1f, 8);
                k.Box(_dark, new Vector3(s * 0.32f, 0.04f, 0f), new Vector3(0.1f, 0.06f, 0.46f), 0.015f);
            }
            k.Box(_dark, new Vector3(0f, 1.2f, -0.05f), new Vector3(0.86f, 0.84f, 0.05f), 0.015f, tilt);
            k.Box(_cream, new Vector3(0f, 1.2f, -0.05f) + tilt * new Vector3(0f, 0f, -0.02f), new Vector3(0.78f, 0.76f, 0.03f), 0.01f, tilt);
            EndsSkullSign(k, new Vector3(0f, 1.2f, -0.05f) + tilt * new Vector3(0f, 0.02f, -0.036f), tilt, 0.38f);
            k.Box(_hazard, new Vector3(0f, 0.6f, -0.03f), new Vector3(0.8f, 0.15f, 0.03f), 0f);
            EndsBlock(x, z, 0.8f, 1.5f, 0.4f, yaw);
        }

        private static void EndsGasDrum(float x, float z, Material paint, bool open, float turn)
        {
            PropKit k = EndsPut(x, z, turn, 0.02f);
            Drum(k, Vector3.zero, paint);
            k.Cyl(_cream, new Vector3(0f, 0.42f, 0f), new Vector3(0f, 0.66f, 0f), 0.386f, -1f, 22, 0f);
            EndsSkullSign(k, new Vector3(0f, 0.53f, -0.375f), Quaternion.identity, 0.17f);
            if (!open) return;
            k.Cyl(_dark, new Vector3(0f, 0.98f, 0f), new Vector3(0f, 1.005f, 0f), 0.35f, -1f, 20, 0f);
            k.Cyl(_endsGreen, new Vector3(0f, 1f, 0f), new Vector3(0f, 1.012f, 0f), 0.31f, -1f, 18, 0f);
            foreach (var (a, b, s) in new[] { (0.1f, 0.08f, 0.13f), (-0.14f, -0.04f, 0.09f), (0.02f, -0.16f, 0.07f) }) k.Ball(_green, new Vector3(a, 1.015f, b), new Vector3(s, s * 0.7f, s), 8);
        }

        private static void EndsPuddle(float x, float z, float size, float yaw)
        {
            PropKit k = EndsPut(x, z, yaw, EndsPaint - 0.02f);
            foreach (var (a, b, r) in new[] { (0f, 0f, 0.5f), (0.42f, 0.12f, 0.32f), (-0.36f, 0.2f, 0.28f), (-0.2f, -0.34f, 0.24f), (0.74f, -0.06f, 0.14f) })
                k.Cyl(_green, new Vector3(a, 0f, b) * size, new Vector3(a * size, 0.022f + r * 0.012f, b * size), r * size, r * size * 0.94f, 16, 0.008f);
            for (int i = 0; i < 5; i++)
            {
                float s = 0.06f + i % 3 * 0.035f;
                k.Ball(i % 2 == 0 ? _endsGreen : _green, new Vector3(Mathf.Sin(i * 2.4f) * 0.34f, 0.032f, Mathf.Cos(i * 2.4f) * 0.28f) * size, new Vector3(s, s * 0.6f, s), 7);
            }
        }

        private static void EndsGas()
        {
            Rect g = BenSatLayout.GasWay;
            float wall = g.yMax - 0.34f, mid = g.center.x;
            PropKit k = EndsPut(mid, wall);
            // The big pipe has burst in the middle: petals of torn steel, and out of it comes what they made here
            const float y = 1.95f, z = -0.36f;
            foreach (float s in new[] { -1f, 1f })
            {
                k.Hollow(_rust, new Vector3(s * 3.6f, y, z), new Vector3(s * 0.42f, y, z), 0.24f, 0.2f, 20);
                k.Cyl(_void, new Vector3(s * 0.8f, y, z), new Vector3(s * 0.78f, y, z), 0.2f, -1f, 14, 0f);
                for (int i = 0; i < 7; i++)
                {
                    Quaternion around = Quaternion.Euler(i * 360f / 7f + s * 9f, 0f, 0f);
                    float l = 0.2f + i % 3 * 0.07f;
                    k.Box(i % 3 == 0 ? _dark : _rust, new Vector3(s * (0.4f - l * 0.35f), y, z) + around * new Vector3(0f, 0.27f + l * 0.2f, 0f), new Vector3(l, 0.025f, 0.16f), 0.006f, around * Quaternion.Euler(0f, 0f, s * -(34f + i % 2 * 16f)));
                }
                foreach (float a in new[] { 1.1f, 2.5f }) // flanges with bolts, brackets
                {
                    k.Cyl(_dark, new Vector3(s * a - 0.05f, y, z), new Vector3(s * a + 0.05f, y, z), 0.33f, -1f, 20);
                    for (int i = 0; i < 6; i++) k.Ball(_steel, new Vector3(s * a - 0.06f, y, z) + Quaternion.Euler(i * 60f, 0f, 0f) * new Vector3(0f, 0.28f, 0f), new Vector3(0.05f, 0.06f, 0.06f), 6);
                    k.Box(_dark, new Vector3(s * (a + 0.4f), y - 0.02f, -0.1f), new Vector3(0.1f, 0.66f, 0.2f), 0.02f);
                    k.Box(_dark, new Vector3(s * (a + 0.4f), y - 0.3f, -0.3f), new Vector3(0.1f, 0.08f, 0.5f), 0.02f);
                }
                k.Box(_hazard, new Vector3(s * 1.8f, y, z - 0.245f), new Vector3(0.7f, 0.16f, 0.012f), 0f);
            }
            for (int i = 0; i < 3; i++) k.Cyl(_green, new Vector3(-0.3f + i * 0.28f, y - 0.24f, z - 0.02f), new Vector3(-0.3f + i * 0.28f, y - 0.5f - i % 2 * 0.24f, z - 0.02f), 0.045f, 0.012f, 7);
            // Thinner ones above and below, a valve and two dials
            k.Tube(_teal, 0.09f, new Vector3(-3.6f, 1.38f, -0.16f), new Vector3(1.5f, 1.38f, -0.16f), new Vector3(1.5f, 0.62f, -0.16f), new Vector3(3.6f, 0.62f, -0.16f));
            k.Tube(_steel, 0.06f, new Vector3(-3.6f, 2.45f, -0.12f), new Vector3(3.6f, 2.45f, -0.12f));
            k.Tube(_steel, 0.06f, new Vector3(-2.9f, 2.45f, -0.12f), new Vector3(-2.9f, 0.05f, -0.12f));
            foreach (float a in new[] { -2.9f, -1.6f, 0f, 1.5f, 2.6f }) k.Ring(_dark, new Vector3(a, a > 1.6f ? 0.62f : 1.38f, -0.16f), Vector3.right, 0.11f, 0.025f, 14);
            Valve(k, new Vector3(-1.6f, 1.38f, -0.42f), 0.2f);
            Valve(k, new Vector3(2.6f, 0.62f, -0.42f), 0.17f);
            foreach (var (a, turn) in new[] { (-0.72f, -70f), (0.72f, 110f) })
            {
                k.Cyl(_brass, new Vector3(a, 1.38f, -0.16f), new Vector3(a, 1.6f, -0.24f), 0.025f, -1f, 7);
                PowerDial(k, new Vector3(a, 1.64f, -0.26f), Quaternion.Euler(24f, 0f, 0f), 0.15f, turn);
            }
            foreach (float a in new[] { -3f, 3.05f }) EndsSkullSign(k, new Vector3(a, 1.02f, -0.02f), Quaternion.identity, 0.3f);
            k.Picture(_rustStain, new Vector3(0f, 1f, -0.03f), 2f, 1.6f);
            for (int i = 0; i < 5; i++) k.Box(_green, new Vector3(-0.8f + i * 0.4f, 0.75f + i % 2 * 0.2f, -0.012f), new Vector3(0.06f + i % 3 * 0.03f, 0.9f - i % 3 * 0.24f, 0.014f), 0.006f); // it runs down the wall

            // Drums at both walls. Between them 3 m stay free
            foreach (var (x, dz, paint, open, turn) in new[]
            {
                (22.15f, 2.2f, _amber, false, 12f), (23f, 2.26f, _teal, true, -8f), (25.6f, 2.24f, _amber, true, -16f), (22.05f, -2.24f, _teal, false, 170f), (25.75f, -2.2f, _amber, false, 24f), (26.6f, -2.28f, _teal, true, -20f)
            }) EndsGasDrum(x, dz, paint, open, turn);
            EndsBlock(22.57f, 2.23f, 1.65f, 1f, 0.8f);
            EndsBlock(25.6f, 2.24f, 0.8f, 1f, 0.8f);
            EndsBlock(22.05f, -2.24f, 0.8f, 1f, 0.8f);
            EndsBlock(26.18f, -2.24f, 1.65f, 1f, 0.8f);
            // One has fallen over and run out
            k = EndsPut(23.75f, -2.2f, 0f, 0.4f);
            k.Shift(Vector3.zero, Quaternion.Euler(0f, 7f, 90f) * Quaternion.Euler(0f, 60f, 0f));
            Drum(k, new Vector3(0f, -0.52f, 0f), _rust);
            k.Cyl(_void, new Vector3(0f, 0.482f, 0f), new Vector3(0f, 0.5f, 0f), 0.33f, -1f, 18, 0f);
            EndsBlock(23.75f, -2.2f, 1.1f, 0.8f, 0.8f, 7f);
            EndsPuddle(23f, -1.55f, 1.15f, 20f);
            EndsPuddle(24.1f, 1.7f, 1.3f, 190f);
            EndsPuddle(26.4f, 0.7f, 0.7f, 60f);
            EndsMark(EndsWet, 24.6f, 0.2f, 3.4f, 2.2f, 14f, 0.004f);
            EndsMark(_rustStain, 22.2f, 0.6f, 2.4f, 1.8f, 70f, 0.003f);

            // Their pump, still plugged in, its hose thrown down
            k = EndsPut(27.1f, 2.28f);
            k.Box(_dark, new Vector3(0f, 0.08f, 0f), new Vector3(1.04f, 0.14f, 0.66f), 0.02f);
            k.Box(_cream, new Vector3(0f, 0.56f, 0f), new Vector3(0.98f, 0.84f, 0.6f), 0.05f);
            k.Cyl(_dark, new Vector3(-0.2f, 0.58f, -0.29f), new Vector3(-0.2f, 0.58f, -0.33f), 0.27f, -1f, 20);
            for (int i = 0; i < 6; i++) k.Box(_steel, new Vector3(-0.2f, 0.58f, -0.335f), new Vector3(0.46f, 0.05f, 0.012f), 0f, Quaternion.Euler(0f, 0f, i * 30f));
            Stamp(k, RedCase, new Vector3(0f, 0.99f, 0f), FaceUp, 0.2f, _black);
            foreach (float a in new[] { 0f, 0.12f }) k.Ball(a > 0f ? _tail : _endsGreen, new Vector3(0.24f + a, 0.8f, -0.3f), new Vector3(0.07f, 0.07f, 0.05f), 8);
            k.Tube(_rubber, 0.06f, new Vector3(0.3f, 0.36f, -0.3f), new Vector3(0.34f, 0.12f, -0.46f), new Vector3(0.1f, 0.08f, -0.62f), new Vector3(-0.34f, 0.08f, -0.52f), new Vector3(-0.7f, 0.08f, -0.7f));
            EndsBlock(27.1f, 2.28f, 1.05f, 1f, 0.7f);

            EndsWarning(20.75f, 2.2f, -8f);
            EndsWarning(20.75f, -2.25f, 6f);
            // Tape that somebody tore through
            foreach (float s in new[] { -1f, 1f })
            {
                k = EndsPut(20.75f, s * 1.62f, 0f, EndsPaint);
                k.Box(_hazard, new Vector3(0.5f, 0.005f, -s * 0.2f), new Vector3(1.2f, 0.01f, 0.12f), 0f, Quaternion.Euler(0f, s * 32f, 0f));
            }

            Vector3 burst = BenSatLayout.Under(mid, wall + z, y);
            PointLight("Gas_Glow", BenSatLayout.Under(mid, 0.4f, 1.6f), Palette.ExtractGreen, 8f, 8.5f);
            Rect bad = BenSatLayout.Gas;
            Particles("Gas", BenSatLayout.Under(bad.center.x, bad.center.y, 0.3f), new Vector3(bad.width - 0.6f, bad.height - 0.8f, 0.1f), 10f, 4.5f, 0.16f, new Vector2(1.6f, 3f), Fade(Palette.ExtractGreen, 0.11f), 1.5f, 0.35f);
            ParticleSystem jet = Particles("GasJet", burst, new Vector3(0.3f, 0.2f, 0.1f), 10f, 1.7f, 1f, new Vector2(0.4f, 0.9f), Fade(Palette.ExtractGreen, 0.2f), 2.4f, 0.3f);
            jet.transform.rotation = Quaternion.Euler(20f, 180f, 0f); // blows down into the corridor
        }

        // ------------------------------------------------------------------ the store

        /// <summary>Steel rack with samples: 0 cool boxes, 1 jars, 2 files and carriers. Open to -Z, w metres wide.</summary>
        private static void EndsRack(float x, float z, float yaw, float w, params int[] boards)
        {
            PropKit k = EndsPut(x, z, yaw);
            const float deep = 0.62f, step = 0.62f;
            float high = boards.Length * step + 0.1f;
            foreach (float s in new[] { -1f, 1f })
            {
                foreach (float e in new[] { -1f, 1f }) k.Box(_dark, new Vector3(s * (w * 0.5f - 0.03f), high * 0.5f, e * (deep * 0.5f - 0.03f)), new Vector3(0.06f, high, 0.06f), 0.01f);
                k.Cyl(_dark, new Vector3(s * (w * 0.5f - 0.03f), 0.16f, -deep * 0.5f + 0.03f), new Vector3(s * (w * 0.5f - 0.03f), high - 0.1f, deep * 0.5f - 0.03f), 0.014f, -1f, 5);
                k.Cyl(_steel, new Vector3(s * (w * 0.5f - 0.06f), 0.16f, deep * 0.5f - 0.02f), new Vector3(-s * (w * 0.5f - 0.06f), high - 0.1f, deep * 0.5f - 0.02f), 0.012f, -1f, 5);
            }
            for (int l = 0; l < boards.Length; l++)
            {
                float y = 0.14f + l * step;
                k.Box(_steel, new Vector3(0f, y, 0f), new Vector3(w, 0.05f, deep), 0.012f);
                k.Box(_hazard, new Vector3(0f, y, -deep * 0.5f - 0.004f), new Vector3(w * 0.3f, 0.04f, 0.008f), 0f);
                y += 0.025f;
                if (boards[l] == 0)
                {
                    int n = Mathf.FloorToInt((w - 0.1f) / 0.6f);
                    for (int i = 0; i < n; i++)
                    {
                        if (n > 2 && i == (l * 2 + 1) % n) continue; // one is always missing
                        Quaternion q = Quaternion.Euler(0f, Rand(-6f, 6f), 0f);
                        var p = new Vector3((i + 0.5f - n * 0.5f) * 0.6f, y, -0.02f);
                        k.Box(_cream, p + Vector3.up * 0.13f, new Vector3(0.5f, 0.25f, 0.42f), 0.03f, q);
                        k.Box(i % 2 == 0 ? _sea : _teal, p + Vector3.up * 0.29f, new Vector3(0.54f, 0.09f, 0.46f), 0.025f, q);
                        k.Box(_steel, p + q * new Vector3(0f, 0.22f, -0.22f), new Vector3(0.09f, 0.12f, 0.02f), 0.005f, q);
                        if (l == boards.Length - 1) Stamp(k, RedCase, p + Vector3.up * 0.341f, q * FaceUp, 0.13f, _black);
                        else k.Box(_red, p + q * new Vector3(-0.15f, 0.12f, -0.214f), new Vector3(0.1f, 0.1f, 0.01f), 0f, q);
                    }
                }
                else if (boards[l] == 1)
                {
                    int n = Mathf.FloorToInt((w - 0.16f) / 0.25f);
                    for (int i = 0; i < n * 2; i++)
                    {
                        if (Rand(0f, 1f) < 0.2f) continue;
                        var p = new Vector3((i % n + 0.5f - n * 0.5f) * 0.25f + Rand(-0.02f, 0.02f), y, i / n * 0.26f - 0.15f);
                        float h = Rand(0.2f, 0.3f);
                        k.Cyl(_glass, p, p + Vector3.up * h, 0.085f, -1f, 12, 0.01f);
                        k.Cyl(Pick(_amber, _sea, _green, _rustPaint, _endsGreen), p + Vector3.up * 0.02f, p + Vector3.up * h * Rand(0.5f, 0.8f), 0.089f, -1f, 12, 0f);
                        k.Cyl(_dark, p + Vector3.up * h, p + Vector3.up * (h + 0.05f), 0.09f, -1f, 12);
                    }
                }
                else
                {
                    int n = Mathf.FloorToInt((w - 0.2f) / 0.13f);
                    for (int i = 0; i < n; i++)
                    {
                        if (i > n * 0.6f) break;
                        float h = Rand(0.32f, 0.42f);
                        var p = new Vector3(-w * 0.5f + 0.16f + i * 0.13f, y + h * 0.5f, 0.03f);
                        k.Box(Pick(_card, _teal, _olive, _card, _rustPaint), p, new Vector3(0.11f, h, 0.36f), 0.01f, Quaternion.Euler(0f, 0f, i == Mathf.FloorToInt(n * 0.6f) ? 12f : 0f));
                        k.Box(_paper, p + new Vector3(0f, 0.02f, -0.183f), new Vector3(0.07f, 0.13f, 0.006f), 0f);
                    }
                    var c = new Vector3(w * 0.5f - 0.36f, y + 0.15f, 0f);
                    k.Box(_card, c, new Vector3(0.46f, 0.3f, 0.44f), 0.015f, Quaternion.Euler(0f, 8f, 0f));
                    k.Box(_hazard, c, new Vector3(0.468f, 0.06f, 0.448f), 0f, Quaternion.Euler(0f, 8f, 0f));
                }
            }
            EndsBlock(x, z, w, high, deep + 0.04f, yaw);
        }

        /// <summary>Laboratory freezer: a white chest with two lids, frost along their edge.</summary>
        private static void EndsFreezer(float x, float z, bool open)
        {
            PropKit k = EndsPut(x, z);
            k.Box(_dark, new Vector3(0f, 0.08f, 0f), new Vector3(2.3f, 0.16f, 0.94f), 0.02f);
            k.Box(_cream, new Vector3(0f, 0.48f, 0f), new Vector3(2.4f, 0.72f, 1.04f), 0.06f);
            k.Box(_sea, new Vector3(0f, 0.3f, -0.525f), new Vector3(2.2f, 0.12f, 0.02f), 0f);
            k.Box(_steel, new Vector3(0f, 0.86f, 0f), new Vector3(2.44f, 0.06f, 1.08f), 0.02f);
            k.Box(_ice, new Vector3(0f, 0.885f, 0f), new Vector3(2.3f, 0.03f, 0.96f), 0.01f);
            foreach (float s in new[] { -1f, 1f })
            {
                if (open && s > 0f)
                {
                    // Somebody left it open: trays in the ice, its light still on
                    k.Box(_void, new Vector3(0.58f, 0.9f, 0f), new Vector3(1f, 0.02f, 0.84f), 0f);
                    for (int i = 0; i < 8; i++)
                    {
                        var p = new Vector3(0.22f + i % 4 * 0.24f, 0.9f, -0.2f + i / 4 * 0.36f);
                        k.Box(_ice, p, new Vector3(0.21f, 0.05f, 0.3f), 0.015f);
                        if (i != 5) k.Cyl(i % 3 == 0 ? _red : i % 3 == 1 ? _sea : _amber, p, p + Vector3.up * 0.1f, 0.06f, -1f, 10);
                    }
                    k.Box(_bulbCool, new Vector3(0.58f, 0.92f, 0.44f), new Vector3(0.94f, 0.04f, 0.03f), 0f);
                    Quaternion up = Quaternion.Euler(-76f, 0f, 0f);
                    k.Box(_cream, new Vector3(0.58f, 0.9f, 0.5f) + up * new Vector3(0f, 0.04f, 0.46f), new Vector3(1.1f, 0.08f, 0.94f), 0.03f, up);
                    k.Box(_ice, new Vector3(0.58f, 0.9f, 0.5f) + up * new Vector3(0f, 0.085f, 0.46f), new Vector3(0.96f, 0.02f, 0.8f), 0.01f, up);
                    continue;
                }
                k.Box(_cream, new Vector3(s * 0.58f, 0.94f, 0f), new Vector3(1.1f, 0.08f, 0.96f), 0.03f);
                k.Tube(_steel, 0.02f, new Vector3(s * 0.58f - 0.16f, 0.97f, -0.38f), new Vector3(s * 0.58f - 0.16f, 1.02f, -0.38f), new Vector3(s * 0.58f + 0.16f, 1.02f, -0.38f), new Vector3(s * 0.58f + 0.16f, 0.97f, -0.38f));
                Stamp(k, RedCase, new Vector3(s * 0.58f, 0.985f, 0.06f), FaceUp, 0.24f, s < 0f ? _black : _red);
            }
            PowerDial(k, new Vector3(-0.96f, 0.66f, -0.52f), Quaternion.identity, 0.09f, 120f);
            k.Ball(_bulbCool, new Vector3(-0.76f, 0.66f, -0.525f), new Vector3(0.06f, 0.06f, 0.04f), 8);
            for (int i = 0; i < 4; i++) k.Cyl(_ice, new Vector3(-0.5f + i * 0.36f, 0.86f, -0.54f), new Vector3(-0.5f + i * 0.36f, 0.72f - i % 2 * 0.06f, -0.54f), 0.028f, 0.006f, 6);
            EndsBlock(x, z, 2.44f, 1f, 1.08f);
        }

        private static void EndsStore()
        {
            Rect r = BenSatLayout.Store;
            float north = r.yMax - 0.34f, east = r.xMax - 0.3f, south = r.yMin + 0.3f;
            // Against the walls
            EndsRack(29.66f, north - 0.36f, 0f, 2.4f, 2, 0, 0);
            EndsRack(east - 0.38f, 1.1f, 90f, 2.6f, 0, 1, 1);
            EndsRack(east - 0.38f, -1.55f, 90f, 2.1f, 2, 1, 0);
            EndsFreezer(30.6f, south + 0.62f, false);
            EndsFreezer(33.7f, south + 0.62f, true);

            // Table in the middle: what they looked at last
            const float tx = 32.6f, tz = 0.3f;
            PropKit k = EndsPut(tx, tz);
            foreach (float s in new[] { -1f, 1f }) foreach (float e in new[] { -1f, 1f }) k.Cyl(_steel, new Vector3(s * 1.26f, 0.03f, e * 0.38f), new Vector3(s * 1.26f, 0.86f, e * 0.38f), 0.04f, -1f, 9);
            k.Box(_steel, new Vector3(0f, 0.28f, 0f), new Vector3(2.5f, 0.04f, 0.8f), 0.01f);
            k.Box(_steel, new Vector3(0f, 0.88f, 0f), new Vector3(2.8f, 0.07f, 1f), 0.02f);
            k.Box(_ice, new Vector3(0f, 0.918f, 0f), new Vector3(2.66f, 0.012f, 0.86f), 0f);
            foreach (float a in new[] { -0.9f, -0.2f, 0.62f })
            {
                k.Box(a < 0f ? _cream : _olive, new Vector3(a, 0.46f, 0.02f), new Vector3(0.54f, 0.32f, 0.46f), 0.03f, Quaternion.Euler(0f, a * 14f, 0f));
                k.Box(_dark, new Vector3(a, 0.6f, 0.02f), new Vector3(0.57f, 0.05f, 0.49f), 0.01f, Quaternion.Euler(0f, a * 14f, 0f));
            }
            const float top = 0.925f;
            // Microscope
            k.Box(_dark, new Vector3(-0.95f, top + 0.03f, 0.05f), new Vector3(0.26f, 0.05f, 0.34f), 0.015f);
            k.Box(_dark, new Vector3(-0.95f, top + 0.22f, 0.17f), new Vector3(0.08f, 0.38f, 0.09f), 0.02f, Quaternion.Euler(-6f, 0f, 0f));
            k.Box(_steel, new Vector3(-0.95f, top + 0.14f, 0.02f), new Vector3(0.22f, 0.03f, 0.2f), 0.006f);
            k.Cyl(_cream, new Vector3(-0.95f, top + 0.2f, 0.03f), new Vector3(-0.95f, top + 0.5f, -0.06f), 0.045f, -1f, 12);
            k.Cyl(_dark, new Vector3(-0.95f, top + 0.5f, -0.06f), new Vector3(-0.95f, top + 0.57f, -0.08f), 0.055f, -1f, 12);
            k.Ball(_bulbCool, new Vector3(-0.95f, top + 0.08f, 0.02f), new Vector3(0.09f, 0.05f, 0.09f), 8);
            // Tubes in a rack, one lies beside it
            foreach (float y in new[] { 0.02f, 0.09f }) k.Box(_steel, new Vector3(-0.38f, top + y, 0.16f), new Vector3(0.62f, 0.02f, 0.2f), 0.006f);
            for (int i = 0; i < 12; i++)
            {
                if (i == 4 || i == 9) continue;
                var p = new Vector3(-0.63f + i % 6 * 0.1f, top + 0.02f, 0.11f + i / 6 * 0.1f);
                k.Cyl(i % 5 == 1 ? _endsGreen : i % 4 == 2 ? _glass : _red, p, p + Vector3.up * 0.15f, 0.03f, -1f, 8);
                k.Cyl(_cream, p + Vector3.up * 0.15f, p + Vector3.up * 0.2f, 0.034f, -1f, 8);
            }
            k.Cyl(_red, new Vector3(-0.5f, top + 0.03f, -0.22f), new Vector3(-0.32f, top + 0.03f, -0.28f), 0.03f, -1f, 8);
            // The list, a screen that still runs, a cool box half packed
            k.Box(_woodDark, new Vector3(0f, top + 0.012f, -0.2f), new Vector3(0.34f, 0.024f, 0.44f), 0.006f, Quaternion.Euler(0f, 12f, 0f));
            k.Box(_paper, new Vector3(0f, top + 0.028f, -0.21f), new Vector3(0.29f, 0.01f, 0.37f), 0f, Quaternion.Euler(0f, 12f, 0f));
            for (int i = 0; i < 4; i++) k.Box(i == 3 ? _red : _black, new Vector3(-0.01f + i * 0.012f, top + 0.035f, -0.1f - i * 0.06f), new Vector3(0.2f, 0.004f, 0.016f), 0f, Quaternion.Euler(0f, 12f, 0f));
            k.Box(_cream, new Vector3(0.4f, top + 0.21f, 0.14f), new Vector3(0.52f, 0.42f, 0.4f), 0.05f, Quaternion.Euler(0f, -10f, 0f));
            k.Box(_dark, new Vector3(0.365f, top + 0.23f, -0.055f), new Vector3(0.42f, 0.31f, 0.03f), 0.02f, Quaternion.Euler(0f, -10f, 0f));
            k.Picture(_screen, new Vector3(0.36f, top + 0.23f, -0.074f), 0.36f, 0.25f, Quaternion.Euler(0f, -10f, 0f));
            k.Box(_cream, new Vector3(1.02f, top + 0.16f, 0.02f), new Vector3(0.5f, 0.3f, 0.44f), 0.03f, Quaternion.Euler(0f, 6f, 0f));
            k.Box(_ice, new Vector3(1.02f, top + 0.3f, 0.02f), new Vector3(0.42f, 0.04f, 0.36f), 0.01f, Quaternion.Euler(0f, 6f, 0f));
            for (int i = 0; i < 4; i++) k.Cyl(i == 2 ? _amber : _red, new Vector3(0.9f + i % 2 * 0.2f, top + 0.3f, -0.05f + i / 2 * 0.15f), new Vector3(0.9f + i % 2 * 0.2f, top + 0.4f, -0.05f + i / 2 * 0.15f), 0.045f, -1f, 9);
            EndsBlock(tx, tz, 2.8f, 0.95f, 1f);

            // Carriers for cats at the western wall, one of them open and empty
            RedCarrier(BenSatLayout.Cellar.x + 28.85f, BenSatLayout.Cellar.y + 2.75f, 0f, -90f, false);
            RedCarrier(BenSatLayout.Cellar.x + 28.83f, BenSatLayout.Cellar.y + 2.75f, 0.56f, -84f, true);
            EndsBlock(28.85f, 2.75f, 0.72f, 1.1f, 0.54f);
            RedCarrier(BenSatLayout.Cellar.x + 28.85f, BenSatLayout.Cellar.y - 2.7f, 0f, -98f, false);
            EndsBlock(28.85f, -2.7f, 0.72f, 0.6f, 0.54f);

            // The chest that matters carries their seals, their number is on the wall over it
            RedSeals(EndsPut(36.4f, 4.4f), new Vector3(1.15f, 0.7176f, 1.15f));
            k = EndsPut(34.4f, north);
            k.Box(_cream, new Vector3(0f, 1.46f, -0.14f), new Vector3(2.3f, 1.06f, 0.14f), 0.02f); // plate over the brick pier, or it would cut the number in two
            foreach (float a in new[] { -1f, 1f }) foreach (float b in new[] { -0.44f, 0.44f }) k.Ball(_dark, new Vector3(a * 1.06f, 1.46f + b, -0.215f), new Vector3(0.08f, 0.08f, 0.05f), 7);
            Stamp(k, RedCase, new Vector3(0f, 1.5f, -0.224f), Quaternion.identity, 0.6f, _red);
            foreach (var (a, l) in new[] { (-0.62f, 0.3f), (0.24f, 0.42f), (0.7f, 0.22f) }) RedDrip(k, new Vector3(a, 1.22f, -0.224f), l);
            k = EndsPut(32.2f, north); // thermometer and the shelf light of the medicine cabinet
            k.Box(_cream, new Vector3(0f, 1.95f, -0.03f), new Vector3(0.24f, 0.66f, 0.04f), 0.015f);
            k.Cyl(_red, new Vector3(0f, 1.72f, -0.06f), new Vector3(0f, 1.95f, -0.06f), 0.018f, -1f, 6);
            k.Ball(_red, new Vector3(0f, 1.7f, -0.06f), Vector3.one * 0.07f, 8);
            for (int i = 0; i < 6; i++) k.Box(_dark, new Vector3(0.07f, 1.76f + i * 0.08f, -0.053f), new Vector3(i % 2 == 0 ? 0.07f : 0.04f, 0.012f, 0.006f), 0f);
            k = EndsPut(36.4f, north);
            EndsSkullSign(k, new Vector3(0f, 1.9f, -0.02f), Quaternion.identity, 0.34f);
            // Cold air comes out of a duct along the wall
            k = EndsPut(33.1f, north);
            for (int i = 0; i < 4; i++)
            {
                k.Box(_steel, new Vector3(-3.3f + i * 2.2f, 2.56f, -0.2f), new Vector3(2.16f, 0.32f, 0.36f), 0.02f);
                k.Box(_dark, new Vector3(-2.2f + i * 2.2f, 2.56f, -0.2f), new Vector3(0.08f, 0.38f, 0.42f), 0.015f);
                for (int j = 0; j < 4; j++) k.Box(_void, new Vector3(-3.3f + i * 2.2f, 2.47f + j * 0.055f, -0.384f), new Vector3(0.7f, 0.025f, 0.01f), 0f);
            }
            foreach (var (x, z) in new[] { (30f, 2.4f), (31.4f, 2.7f), (34.9f, -1.8f), (31.6f, -1.6f) }) Put(BenSatLayout.Cellar.x + x, BenSatLayout.Cellar.y + z, Rand(0f, 360f), EndsPaint).Box(_paper, new Vector3(0f, 0.004f, 0f), new Vector3(0.3f, 0.006f, 0.4f), 0f);
            EndsMark(EndsWet, 33.6f, -3f, 2.6f, 1.4f, 8f);
            EndsMark(_stain, 30.6f, 1.2f, 2.2f, 1.6f, 40f);

            EndsTube(34.4f, north - 0.24f, 2.34f);
            PointLight("StoreLamp", BenSatLayout.Under(33.6f, 1.9f, 2.35f), Color.Lerp(Palette.HeroCream, Palette.ArmorBlue, 0.4f), 12f, 12f);
        }

        /// <summary>Two cold tubes under a tin tray, on two wires.</summary>
        private static void EndsTube(float x, float z, float y)
        {
            PropKit k = EndsPut(x, z, 0f, y);
            k.Box(_dark, new Vector3(0f, 0.06f, 0f), new Vector3(1.5f, 0.05f, 0.26f), 0.015f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_bulbCool, new Vector3(-0.68f, 0f, s * 0.09f), new Vector3(0.68f, 0f, s * 0.09f), 0.035f, -1f, 8);
                k.Box(_cream, new Vector3(s * 0.71f, 0.01f, 0f), new Vector3(0.07f, 0.09f, 0.28f), 0.01f);
                k.Cyl(_black, new Vector3(s * 0.6f, 0.08f, 0f), new Vector3(s * 0.6f, 0.8f, 0f), 0.01f, -1f, 4);
            }
        }

        // ------------------------------------------------------------------ the drain

        private static void EndsDrain()
        {
            Rect r = BenSatLayout.Drain;
            float north = r.yMax - 0.34f, east = r.xMax - 0.3f, west = r.xMin + 0.3f;
            // Open channel along the eastern wall. Its water comes out of the wall in the north and leaves through a grate in the south
            float cx = east - 0.86f, from = r.yMin + 0.4f, to = north, mid = (from + to) * 0.5f, run = to - from;
            PropKit k = EndsPut(cx, mid);
            Material water = Surface("DrainWater", "PaintSoft", Color.Lerp(Palette.PropContainer, Palette.SmokeGray, 0.2f) * 0.8f, 0.8f, 0.9f, 0.35f); // painted like the canal of the market quarter
            k.Box(water, new Vector3(0f, 0.1f, 0f), new Vector3(1.4f, 0.1f, run), 0f);
            foreach (float s in new[] { -1f, 1f }) k.Box(_wall, new Vector3(s * 0.78f, 0.15f, 0f), new Vector3(0.22f, 0.3f, run), 0.03f);
            for (int i = 0; i < 6; i++) k.Box(_brick, new Vector3(-0.79f, 0.06f + i % 2 * 0.09f, -run * 0.5f + 0.9f + i * 1.5f), new Vector3(0.23f, 0.08f, 0.5f), 0.01f);
            // Gratings one can cross on, scum and rubbish that has caught on them
            foreach (float a in new[] { -2.3f, 1.2f })
            {
                foreach (float s in new[] { -1f, 1f }) k.Box(_dark, new Vector3(0f, 0.3f, a + s * 0.5f), new Vector3(1.6f, 0.07f, 0.08f), 0.015f);
                for (int i = 0; i < 11; i++) k.Box(_steel, new Vector3(-0.7f + i * 0.14f, 0.3f, a), new Vector3(0.045f, 0.05f, 0.96f), 0.008f);
                k.Box(_hazard, new Vector3(0f, 0.338f, a - 0.5f), new Vector3(1.5f, 0.008f, 0.07f), 0f);
            }
            foreach (var (a, b, w) in new[] { (-0.3f, 1.86f, 0.3f), (0.1f, 1.9f, 0.4f), (0.44f, 1.8f, 0.24f), (-0.44f, -1.66f, 0.24f), (0.3f, -1.7f, 0.34f), (0.52f, 3f, 0.2f), (-0.5f, -3.7f, 0.26f), (-0.2f, -3.9f, 0.2f) })
                k.Cyl(_green, new Vector3(a, 0.146f, b), new Vector3(a, 0.156f, b), w * 0.5f, w * 0.46f, 9, 0.003f);
            foreach (var (a, b, w) in new[] { (0.2f, 3f, 0.34f), (-0.2f, 2.6f, 0.24f), (0.1f, -0.2f, 0.3f), (-0.24f, -3.1f, 0.26f) }) // rings that run outwards
                foreach (float more in new[] { 1f, 1.5f }) k.Ring(_sea, new Vector3(a, 0.147f, b), Vector3.up, w * more * 0.6f, 0.008f, 18);
            k.Cyl(_rustPaint, new Vector3(-0.16f, 0.17f, 2.04f), new Vector3(0.14f, 0.17f, 2.16f), 0.055f, -1f, 9); // bottle
            k.Cyl(_rustPaint, new Vector3(0.14f, 0.17f, 2.16f), new Vector3(0.26f, 0.17f, 2.21f), 0.03f, 0.024f, 8);
            k.Box(_woodLight, new Vector3(0.28f, 0.16f, -1.3f), new Vector3(0.7f, 0.05f, 0.16f), 0.012f, Quaternion.Euler(0f, 17f, 3f));
            k.Box(_paper, new Vector3(-0.3f, 0.156f, 0.2f), new Vector3(0.24f, 0.01f, 0.32f), 0f, Quaternion.Euler(0f, 40f, 0f));
            // Railing with stripes, one bar of it bent
            for (int i = 0; i < 5; i++)
            {
                var foot = new Vector3(-0.78f, 0.28f, -run * 0.5f + 0.3f + i * (run - 0.6f) / 4f);
                k.Cyl(_steel, foot, foot + Vector3.up * 0.72f, 0.035f, -1f, 8);
                k.Cyl(_dark, foot, foot + Vector3.up * 0.05f, 0.08f, -1f, 10);
                k.Ball(_steel, foot + Vector3.up * 0.72f, Vector3.one * 0.09f, 8);
                if (i == 4) break;
                Vector3 next = foot + Vector3.forward * (run - 0.6f) / 4f;
                foreach (float h in new[] { 0.36f, 0.7f })
                {
                    if (i == 1 && h > 0.5f) k.Tube(_amber, 0.028f, foot + Vector3.up * h, (foot + next) * 0.5f + new Vector3(-0.1f, h - 0.16f, 0.1f), next + Vector3.up * h);
                    else k.Cyl(h > 0.5f ? _amber : _steel, foot + Vector3.up * h, next + Vector3.up * h, 0.028f, -1f, 8);
                }
            }
            EndsBlock(cx, mid, 1.84f, 1f, run);
            // Outfall in the northern wall
            k = EndsPut(cx, north);
            k.Cyl(_wall, new Vector3(0f, 1.15f, 0.02f), new Vector3(0f, 1.15f, -0.1f), 0.68f, -1f, 26);
            k.Hollow(_rust, new Vector3(0f, 1.15f, 0f), new Vector3(0f, 1.15f, -0.5f), 0.5f, 0.42f, 26);
            k.Cyl(_void, new Vector3(0f, 1.15f, -0.1f), new Vector3(0f, 1.15f, -0.12f), 0.43f, -1f, 22, 0f);
            for (int i = 0; i < 8; i++) k.Ball(_dark, new Vector3(0f, 1.15f, -0.1f) + Quaternion.Euler(0f, 0f, i * 45f + 22f) * new Vector3(0f, 0.59f, 0f), new Vector3(0.1f, 0.1f, 0.06f), 7);
            foreach (float a in new[] { -0.2f, 0f, 0.2f }) k.Cyl(_dark, new Vector3(a, 1.15f - Mathf.Sqrt(0.176f - a * a), -0.36f), new Vector3(a, 1.15f + Mathf.Sqrt(0.176f - a * a), -0.36f), 0.022f, -1f, 6);
            Quaternion fall = Quaternion.Euler(10f, 0f, 0f);
            k.Box(water, new Vector3(0f, 0.8f, -0.4f), new Vector3(0.52f, 0.06f, 0.4f), 0.02f);
            k.Box(water, new Vector3(0f, 0.46f, -0.64f), new Vector3(0.5f, 0.7f, 0.07f), 0.03f, fall);
            foreach (float a in new[] { -0.17f, 0.02f, 0.18f }) k.Box(_ice, new Vector3(a, 0.48f, -0.68f), new Vector3(0.035f, 0.56f, 0.02f), 0.008f, fall);
            for (int i = 0; i < 7; i++) k.Ball(_ice, new Vector3(-0.34f + i * 0.11f, 0.16f, -0.74f + i % 3 * 0.09f), new Vector3(0.18f, 0.07f, 0.16f), 7);
            k.Picture(_rustStain, new Vector3(-0.1f, 0.55f, -0.03f), 1.2f, 1f);

            // The wall to the hall is only a sill, so its pipes run low on both sides of the door and dive into the floor beside it
            k = EndsPut(r.center.x, north);
            k.Tube(_rust, 0.13f, new Vector3(-5.6f, 0.74f, -0.2f), new Vector3(-2.3f, 0.74f, -0.2f), new Vector3(-2.3f, 0.02f, -0.2f));
            k.Tube(_teal, 0.07f, new Vector3(-5.6f, 0.44f, -0.16f), new Vector3(-2.62f, 0.44f, -0.16f), new Vector3(-2.62f, 0.02f, -0.16f));
            k.Tube(_rust, 0.13f, new Vector3(3.6f, 0.74f, 0.1f), new Vector3(3.6f, 0.74f, -0.2f), new Vector3(2.3f, 0.74f, -0.2f), new Vector3(2.3f, 0.02f, -0.2f));
            foreach (float a in new[] { -4.9f, -3.6f, 3f })
            {
                k.Ring(_dark, new Vector3(a, 0.74f, -0.2f), Vector3.right, 0.16f, 0.032f, 16);
                k.Box(_dark, new Vector3(a, 0.74f, -0.05f), new Vector3(0.08f, 0.3f, 0.12f), 0.015f);
            }
            Valve(k, new Vector3(-3f, 0.74f, -0.46f), 0.2f);
            // Head wall of the outfall, higher than the sill it stands in
            PropKit head = EndsPut(cx, north);
            head.Box(_brick, new Vector3(0f, 1.05f, 0.24f), new Vector3(1.9f, 2.1f, 0.46f), 0.03f);
            head.Box(_wall, new Vector3(0f, 2.16f, 0.24f), new Vector3(2.1f, 0.18f, 0.62f), 0.04f);
            foreach (float a in new[] { -1f, 1f }) head.Box(_wall, new Vector3(a * 0.9f, 1.05f, 0.2f), new Vector3(0.2f, 2.1f, 0.52f), 0.03f);

            // The way home: board with an arrow, green lamps beside it
            var sign = new Vector3(-2.95f, 1.66f, -0.06f);
            foreach (float a in new[] { -2.02f, -3.88f }) // stands on two posts behind the pipes
            {
                k.Cyl(_dark, new Vector3(a, 0f, -0.04f), new Vector3(a, 2.02f, -0.04f), 0.05f, -1f, 9);
                k.Ball(_dark, new Vector3(a, 2.03f, -0.04f), Vector3.one * 0.12f, 8);
            }
            foreach (float y in new[] { 1.44f, 1.88f }) k.Cyl(_steel, new Vector3(-3.88f, y, -0.03f), new Vector3(-2.02f, y, -0.03f), 0.026f, -1f, 7);
            k.Box(_dark, sign, new Vector3(1.36f, 0.66f, 0.07f), 0.02f);
            k.Box(_green, sign + Vector3.back * 0.03f, new Vector3(1.26f, 0.56f, 0.04f), 0.015f);
            EndsG5(k, sign + new Vector3(-0.3f, 0f, -0.056f), Quaternion.identity, 0.34f, _cream);
            k.Box(_cream, sign + new Vector3(0.34f, 0.06f, -0.055f), new Vector3(0.09f, 0.28f, 0.012f), 0f); // down, into the drain
            foreach (float s in new[] { -1f, 1f }) k.Box(_cream, sign + new Vector3(0.34f + s * 0.07f, -0.09f, -0.055f), new Vector3(0.24f, 0.085f, 0.012f), 0f, Quaternion.Euler(0f, 0f, s * 45f));
            EndsCageLamp(k, new Vector3(-2.02f, 1.7f, -0.1f), _endsGreen);
            EndsCageLamp(k, new Vector3(-3.88f, 1.7f, -0.1f), _endsGreen);

            // Arrow of paint on the floor, from the door to the lid
            k = EndsPut(r.center.x, -9.75f, 0f, EndsPaint);
            k.Box(_cream, new Vector3(0f, 0.003f, 0.2f), new Vector3(0.18f, 0.006f, 1f), 0f);
            foreach (float s in new[] { -1f, 1f }) k.Box(_cream, new Vector3(s * 0.2f, 0.004f, -0.24f), new Vector3(0.66f, 0.006f, 0.18f), 0f, Quaternion.Euler(0f, s * -45f, 0f));
            Vector2 e = BenSatLayout.DrainExit;
            foreach (var (x, z, w, d, yaw) in new[] { (e.x - 2.4f, e.y + 1.4f, 2.6f, 1.8f, 20f), (e.x + 2.2f, e.y - 1.8f, 2.4f, 1.6f, -30f), (e.x + 1.2f, e.y + 3.4f, 1.8f, 1.2f, 60f), (6.6f, -15.2f, 1.6f, 1.4f, 0f) }) EndsMark(EndsWet, x, z, w, d, yaw);
            EndsMark(_rustStain, e.x - 0.6f, e.y - 2.8f, 2.4f, 1.4f, 10f, 0.003f);
            // Gutter with a grate that leads into the channel
            k = EndsPut(13.35f, -11.3f, 0f, EndsPaint - 0.01f);
            k.Box(_dark, new Vector3(0f, 0.005f, 0f), new Vector3(1.7f, 0.014f, 0.4f), 0.004f);
            for (int i = 0; i < 14; i++) k.Box(_void, new Vector3(-0.74f + i * 0.114f, 0.014f, 0f), new Vector3(0.055f, 0.004f, 0.3f), 0f);

            // Bench with rubber boots under it, hooks with suits, a case that was too heavy
            k = EndsPut(west + 0.34f, -12.2f, -90f);
            foreach (float a in new[] { -0.2f, 0f, 0.2f }) k.Box(_woodLight, new Vector3(0f, 0.47f, a * 0.8f), new Vector3(2.3f, 0.06f, 0.14f), 0.015f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_dark, new Vector3(s * 0.94f, 0.24f, 0f), new Vector3(0.08f, 0.44f, 0.44f), 0.015f);
                k.Cyl(_steel, new Vector3(-0.94f, 0.12f, 0f), new Vector3(0.94f, 0.12f, 0f), 0.02f, -1f, 6);
            }
            foreach (float a in new[] { -0.5f, -0.28f, 0.3f, 0.52f })
            {
                k.Cyl(a < 0f ? _olive : _amber, new Vector3(a, 0.05f, 0f), new Vector3(a, 0.36f, 0f), 0.075f, 0.085f, 10);
                k.Box(_rubber, new Vector3(a, 0.07f, -0.08f), new Vector3(0.15f, 0.1f, 0.3f), 0.04f);
            }
            k.Box(_woodDark, new Vector3(0f, 1.72f, 0.3f), new Vector3(2.3f, 0.12f, 0.05f), 0.015f);
            for (int i = 0; i < 4; i++)
            {
                float a = -0.86f + i * 0.57f;
                k.Tube(_steel, 0.018f, new Vector3(a, 1.72f, 0.28f), new Vector3(a, 1.7f, 0.16f), new Vector3(a, 1.78f, 0.13f));
                if (i == 2) continue;
                Material suit = i == 1 ? _amber : _cream;
                k.Box(suit, new Vector3(a, 1.26f, 0.17f), new Vector3(0.42f, 0.8f, 0.16f), 0.07f);
                foreach (float s in new[] { -1f, 1f }) k.Box(suit, new Vector3(a + s * 0.25f, 1.3f, 0.17f), new Vector3(0.12f, 0.6f, 0.13f), 0.05f, Quaternion.Euler(0f, 0f, s * 6f));
                k.Box(_teal, new Vector3(a, 1.22f, 0.08f), new Vector3(0.43f, 0.06f, 0.02f), 0.005f);
                k.Box(suit, new Vector3(a, 1.68f, 0.19f), new Vector3(0.24f, 0.12f, 0.14f), 0.05f, Quaternion.Euler(20f, 0f, 0f));
            }
            EndsBlock(west + 0.34f, -12.2f, 2.3f, 0.6f, 0.62f, -90f);
            CrateAt(EndsPut(6.05f, -9.3f, 14f), Vector3.zero, 0.8f);
            EndsBlock(6.05f, -9.3f, 0.9f, 0.8f, 0.9f, 14f);
            RedCool(BenSatLayout.Cellar.x + 6.05f, BenSatLayout.Cellar.y - 9.3f, 0.74f);
            k = EndsPut(7.55f, -9.05f, -6f);
            Drum(k, Vector3.zero, _teal);
            EndsBlock(7.55f, -9.05f, 0.8f, 1f, 0.8f);
            foreach (var (x, z) in new[] { (5.6f, -17.2f), (14.2f, -8.7f), (5.6f, -14.1f) }) // moss where it always drips
            {
                k = EndsPut(x, z, x * 30f, 0.02f);
                foreach (var (a, b, s) in new[] { (0f, 0f, 0.4f), (0.24f, 0.1f, 0.26f), (-0.2f, 0.14f, 0.22f), (0.06f, -0.2f, 0.2f) }) k.Ball(_leaf, new Vector3(a, 0.02f, b), new Vector3(s, s * 0.32f, s * 0.8f), 8);
            }

            PointLight("DrainLamp", BenSatLayout.Under(e.x - 1.2f, e.y + 2.6f, 2.4f), Color.Lerp(Palette.ExtractGreen, Palette.HeroCream, 0.45f), 11f, 12f);
        }

        /// <summary>The number of the exit, read from -Z.</summary>
        private static void EndsG5(PropKit k, Vector3 p, Quaternion q, float high, Material paint)
        {
            float t = high * 0.18f, w = high * 0.54f, edge = (high - t) * 0.5f;
            void Bar(float x, float y, float sx, float sy) => k.Box(paint, p + q * new Vector3(x, y, 0f), new Vector3(sx, sy, 0.012f), 0f, q);
            float g = -high * 0.42f, five = high * 0.42f;
            Bar(g, edge, w + t, t);
            Bar(g, -edge, w + t, t);
            Bar(g - w * 0.5f, 0f, t, high);
            Bar(g + w * 0.5f, -high * 0.22f, t, high * 0.46f);
            Bar(g + w * 0.3f, -high * 0.04f, w * 0.5f, t);
            Bar(five, edge, w + t, t);
            Bar(five, 0f, w + t, t);
            Bar(five, -edge, w + t, t);
            Bar(five - w * 0.5f, high * 0.25f, t, high * 0.5f);
            Bar(five + w * 0.5f, -high * 0.25f, t, high * 0.5f);
        }
    }
}
#endif
