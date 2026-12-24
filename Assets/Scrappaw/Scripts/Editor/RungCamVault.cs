#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ sawmill strong room

        private static void AmmoTin(PropKit k, Vector3 p, float yaw, Material mat)
        {
            Quaternion r = Quaternion.Euler(0f, yaw, 0f);
            k.Box(mat, p + new Vector3(0f, 0.085f, 0f), new Vector3(0.32f, 0.17f, 0.18f), 0.015f, r);
            k.Box(mat, p + new Vector3(0f, 0.185f, 0f), new Vector3(0.34f, 0.036f, 0.2f), 0.01f, r);
            k.Box(_brass, p + r * new Vector3(0f, 0.12f, -0.096f), new Vector3(0.06f, 0.07f, 0.016f), 0.005f, r);
            k.Box(_amber, p + r * new Vector3(0f, 0.07f, -0.095f), new Vector3(0.18f, 0.035f, 0.012f), 0f, r);
            k.Box(_dark, p + r * new Vector3(0f, 0.214f, 0f), new Vector3(0.11f, 0.02f, 0.035f), 0.006f, r);
        }

        private static void StrongDoor(PropKit k)
        {
            // Sliding steel door panel: 3.3 m wide (x), 2.4 m high (y), 0.3 m deep (z), origin at bottom centre
            // Core slab and outer perimeter rim
            k.Box(_dark, new Vector3(0f, 1.2f, 0f), new Vector3(3.24f, 2.3f, 0.16f), 0.025f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_steel, new Vector3(s * 1.59f, 1.2f, 0f), new Vector3(0.12f, 2.36f, 0.22f), 0.02f);
                k.Box(_rust, new Vector3(s * 1.12f, 2.38f, 0f), new Vector3(0.32f, 0.04f, 0.18f), 0.01f); // top slide shoes
                k.Cyl(_steel, new Vector3(s * 1.12f, 2.36f, -0.06f), new Vector3(s * 1.12f, 2.36f, 0.06f), 0.038f, -1f, 8, 0.005f);
            }
            k.Box(_steel, new Vector3(0f, 0.06f, 0f), new Vector3(3.3f, 0.12f, 0.22f), 0.02f);
            k.Box(_steel, new Vector3(0f, 2.3f, 0f), new Vector3(3.3f, 0.12f, 0.22f), 0.02f);

            // Riveted armor plates on the south (-Z) face (front face at z = -0.104)
            float[] plateXs = { -1.0f, 0f, 1.0f };
            float[] plateYs = { 0.72f, 1.68f };
            float[] plateHs = { 0.8f, 1.02f };
            for (int r = 0; r < 2; r++)
                for (int c = 0; c < 3; c++)
                {
                    Material pm = (r == 0 && c == 2) ? _rustPaint : (r == 1 && c == 1) ? _dark : _steel;
                    float pw = c == 1 ? 0.96f : 0.94f;
                    float px = plateXs[c], py = plateYs[r], ph = plateHs[r];
                    k.Box(pm, new Vector3(px, py, -0.092f), new Vector3(pw, ph, 0.024f), 0.01f);
                    for (int ax = -1; ax <= 1; ax += 2)
                        for (int ay = -1; ay <= 1; ay += 2)
                            k.Box(_dark, new Vector3(px + ax * (pw * 0.43f), py + ay * (ph * 0.41f), -0.108f),
                                new Vector3(0.032f, 0.032f, 0.016f), 0.008f);
                }
            // Horizontal mid-rib and back stiffeners
            k.Box(_rust, new Vector3(0f, 1.145f, -0.096f), new Vector3(3.04f, 0.055f, 0.026f), 0.008f);
            k.Box(_steel, new Vector3(0f, 1.2f, 0.092f), new Vector3(3.02f, 2.08f, 0.022f), 0.012f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_dark, new Vector3(0f, 1.2f + s * 0.56f, 0.106f), new Vector3(2.96f, 0.09f, 0.022f), 0.008f);

            // Central wheel lock on -Z side (Ring + spokes + hub, max front z = -0.148)
            var hub = new Vector3(0f, 1.22f, -0.124f);
            k.Cyl(_dark, new Vector3(0f, 1.22f, -0.082f), new Vector3(0f, 1.22f, -0.108f), 0.42f, -1f, 16, 0.008f);
            k.Cyl(_rust, new Vector3(0f, 1.22f, -0.102f), new Vector3(0f, 1.22f, -0.14f), 0.088f, -1f, 10, 0.008f);
            k.Ring(_steel, hub, Vector3.forward, 0.32f, 0.024f, 18);
            for (int i = 0; i < 3; i++)
            {
                Vector3 d = Quaternion.Euler(0f, 0f, i * 60f) * Vector3.right * 0.31f;
                k.Cyl(_steel, hub - d, hub + d, 0.018f, -1f, 8, 0.004f);
            }
            k.Ball(_brass, new Vector3(0f, 1.22f, -0.132f), new Vector3(0.11f, 0.11f, 0.032f), 8);

            // Brass keyhole plate beside the wheel lock on -Z side
            var kp = new Vector3(0.64f, 1.22f, -0.112f);
            k.Box(_brass, kp, new Vector3(0.2f, 0.28f, 0.024f), 0.012f);
            k.Cyl(_void, kp + new Vector3(0f, 0.035f, -0.01f), kp + new Vector3(0f, 0.035f, -0.018f), 0.028f, -1f, 8, 0f);
            k.Box(_void, kp + new Vector3(0f, -0.025f, -0.015f), new Vector3(0.026f, 0.095f, 0.008f), 0f);
            for (int ax = -1; ax <= 1; ax += 2)
                for (int ay = -1; ay <= 1; ay += 2)
                    k.Box(_dark, kp + new Vector3(ax * 0.072f, ay * 0.108f, -0.014f), new Vector3(0.02f, 0.02f, 0.01f), 0.004f);

            // Heavy pull handle on left side (-Z)
            for (int s = -1; s <= 1; s += 2)
                k.Cyl(_dark, new Vector3(-1.32f, 1.22f + s * 0.22f, -0.102f), new Vector3(-1.32f, 1.22f + s * 0.22f, -0.134f), 0.016f, -1f, 6, 0.003f);
            k.Cyl(_steel, new Vector3(-1.32f, 0.96f, -0.134f), new Vector3(-1.32f, 1.48f, -0.134f), 0.016f, -1f, 8, 0.004f);

            // Hazard stripes at the bottom, paw stencil and rust stain on -Z side
            k.Box(_hazard, new Vector3(0f, 0.22f, -0.114f), new Vector3(2.96f, 0.18f, 0.012f), 0f);
            k.Picture(_stencilPaw, new Vector3(-0.98f, 1.68f, -0.112f), 0.58f, 0.58f);
            k.Picture(_rustStain, new Vector3(0.96f, 0.72f, -0.112f), 0.76f, 0.54f, Quaternion.Euler(0f, 0f, -8f));
        }

        // ------------------------------------------------------------------ signal tower equipment

        private static void SignalDesk(PropKit k)
        {
            // Radio control stand: 1.9 m (x) x 1.1 m (z), 1.5 m high, operated from south (-Z)
            // Plinth, recessed lower body and upper console sides
            k.Box(_dark, new Vector3(0f, 0.05f, 0.12f), new Vector3(1.82f, 0.1f, 0.84f), 0.02f);
            k.Box(_hazard, new Vector3(0f, 0.05f, -0.308f), new Vector3(1.74f, 0.065f, 0.01f), 0f);
            k.Box(_olive, new Vector3(0f, 0.58f, 0.45f), new Vector3(1.78f, 0.96f, 0.08f), 0.02f); // back panel
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_olive, new Vector3(s * 0.86f, 0.58f, 0.14f), new Vector3(0.08f, 0.96f, 0.7f), 0.02f); // lower sides
                k.Box(_dark, new Vector3(s * 0.87f, 0.92f, -0.12f), new Vector3(0.07f, 0.34f, 0.66f), 0.02f); // upper cheeks
            }
            k.Box(_dark, new Vector3(-0.04f, 0.44f, 0.13f), new Vector3(0.06f, 0.68f, 0.66f), 0.012f); // bay divider
            k.Box(_olive, new Vector3(0f, 1.07f, 0.31f), new Vector3(1.82f, 0.06f, 0.38f), 0.015f); // flat rear top deck

            // Rust patches bolted on sides and rear deck
            k.Box(_rustPaint, new Vector3(-0.908f, 0.52f, 0.06f), new Vector3(0.016f, 0.36f, 0.32f), 0.006f);
            k.Box(_rust, new Vector3(0.908f, 0.66f, 0.22f), new Vector3(0.016f, 0.28f, 0.26f), 0.006f);
            k.Picture(_rustStain, new Vector3(-0.34f, 1.108f, 0.31f), 0.72f, 0.32f, Quaternion.Euler(90f, 12f, 0f));

            // Slanted control panel tilted -35 deg towards the south camera
            Quaternion slope = Quaternion.Euler(-35f, 0f, 0f);
            Vector3 up = slope * Vector3.up;
            var pc = new Vector3(0f, 0.92f, -0.14f);
            k.Box(_dark, pc, new Vector3(1.74f, 0.065f, 0.64f), 0.02f, slope);
            k.Box(_olive, pc + up * 0.035f, new Vector3(1.64f, 0.016f, 0.56f), 0.008f, slope);
            k.Box(_rustPaint, pc + slope * new Vector3(0.56f, 0.045f, -0.14f), new Vector3(0.36f, 0.014f, 0.2f), 0.005f, slope); // patched tin corner

            // Glowing screen on left-center of slanted panel
            Vector3 scrPos = pc + slope * new Vector3(-0.42f, 0.055f, 0.06f);
            k.Box(_black, scrPos, new Vector3(0.56f, 0.036f, 0.34f), 0.012f, slope);
            k.Picture(_screen, scrPos + up * 0.026f, 0.48f, 0.27f, slope * Quaternion.Euler(90f, 0f, 0f));

            // 3 analog dials with brass/dark bezels and needles
            for (int i = 0; i < 3; i++)
            {
                Vector3 dc = pc + slope * new Vector3(0.04f + i * 0.22f, 0.046f, 0.14f);
                k.Cyl(_cream, dc, dc + up * 0.02f, 0.078f, -1f, 12, 0.004f);
                k.Ring(i == 1 ? _brass : _dark, dc + up * 0.02f, up, 0.082f, 0.012f, 14);
                k.Box(_red, dc + up * 0.026f, new Vector3(0.014f, 0.008f, 0.062f), 0.002f,
                    slope * Quaternion.Euler(0f, -38f + i * 42f, 0f));
            }

            // Rotary knobs below screen + toggle switches + small glowing lamps
            for (int i = 0; i < 4; i++)
            {
                Vector3 kn = pc + slope * new Vector3(-0.62f + i * 0.15f, 0.045f, -0.18f);
                k.Cyl(i % 2 == 0 ? _black : _brass, kn, kn + up * 0.045f, 0.036f, 0.03f, 10, 0.006f);
                k.Box(_cream, kn + up * 0.048f, new Vector3(0.01f, 0.008f, 0.028f), 0f, slope * Quaternion.Euler(0f, i * 40f - 50f, 0f));
            }
            for (int i = 0; i < 5; i++)
            {
                Vector3 sw = pc + slope * new Vector3(0.02f + i * 0.085f, 0.046f, -0.14f);
                k.Cyl(_steel, sw, sw + up * 0.022f, 0.018f, -1f, 6, 0.003f);
                Vector3 tip = sw + slope * new Vector3(0f, 0.075f, i % 2 == 0 ? -0.025f : 0.025f);
                k.Cyl(i == 0 ? _red : _steel, sw + up * 0.016f, tip, 0.009f, -1f, 6, 0.002f);
            }
            Material[] leds = { _bulbCool, _bulbCool, _tail, _bulbCool, _tail };
            for (int i = 0; i < leds.Length; i++)
            {
                Vector3 lp = pc + slope * new Vector3(0.02f + i * 0.085f, 0.056f, -0.02f);
                k.Ball(leds[i], lp, Vector3.one * 0.044f, 6);
            }

            // Big red control lever on the right side of the panel
            Vector3 lvBase = pc + slope * new Vector3(0.68f, 0.06f, 0.04f);
            k.Box(_dark, lvBase, new Vector3(0.14f, 0.06f, 0.28f), 0.012f, slope);
            k.Box(_void, lvBase + up * 0.032f, new Vector3(0.04f, 0.012f, 0.21f), 0f, slope);
            Vector3 lvTip = lvBase + slope * new Vector3(0f, 0.27f, -0.07f);
            k.Cyl(_steel, lvBase + up * 0.01f, lvTip, 0.018f, -1f, 8, 0.004f);
            k.Ball(_red, lvTip, Vector3.one * 0.11f, 8);

            // Open fuse bay on lower-left (-Z side) with brass clips and open door staying within footprint
            k.Box(_dark, new Vector3(-0.46f, 0.44f, 0.04f), new Vector3(0.72f, 0.62f, 0.04f), 0f);
            k.Box(_olive, new Vector3(-0.46f, 0.12f, -0.08f), new Vector3(0.76f, 0.05f, 0.28f), 0.01f);
            k.Box(_olive, new Vector3(-0.46f, 0.74f, -0.08f), new Vector3(0.76f, 0.05f, 0.28f), 0.01f);
            var fHinge = new Vector3(-0.8f, 0.43f, -0.21f);
            Quaternion fDoor = Quaternion.Euler(0f, 104f, 0f);
            Vector3 fCenter = fHinge + fDoor * new Vector3(0.16f, 0f, 0f);
            k.Box(_olive, fCenter, new Vector3(0.32f, 0.58f, 0.035f), 0.012f, fDoor);
            k.Box(_paper, fCenter + fDoor * new Vector3(0f, 0.04f, 0.022f), new Vector3(0.2f, 0.28f, 0.008f), 0f, fDoor);
            k.Box(_steel, fCenter + fDoor * new Vector3(0.11f, 0f, -0.024f), new Vector3(0.03f, 0.14f, 0.024f), 0.006f, fDoor);
            foreach (float fy in new[] { 0.32f, 0.55f })
            {
                k.Box(_steel, new Vector3(-0.46f, fy, 0.01f), new Vector3(0.62f, 0.032f, 0.03f), 0.005f);
                for (int i = 0; i < 4; i++)
                {
                    float fx = -0.68f + i * 0.145f;
                    k.Box(_brass, new Vector3(fx, fy + 0.072f, -0.02f), new Vector3(0.044f, 0.028f, 0.048f), 0.006f);
                    k.Box(_brass, new Vector3(fx, fy - 0.072f, -0.02f), new Vector3(0.044f, 0.028f, 0.048f), 0.006f);
                    if (fy < 0.4f && i == 2) continue; // missing fuse
                    k.Cyl(i % 2 == 0 ? _cream : _amber, new Vector3(fx, fy - 0.068f, -0.022f),
                        new Vector3(fx, fy + 0.068f, -0.022f), 0.022f, -1f, 8, 0.004f);
                }
            }

            // Car battery shelf on lower-right with thick red & black cables
            k.Box(_woodDark, new Vector3(0.42f, 0.22f, 0.06f), new Vector3(0.8f, 0.055f, 0.56f), 0.012f);
            k.Box(_rust, new Vector3(0.42f, 0.22f, -0.225f), new Vector3(0.8f, 0.045f, 0.018f), 0.005f);
            var bat = new Vector3(0.44f, 0.39f, 0.04f);
            k.Box(_black, bat, new Vector3(0.44f, 0.28f, 0.28f), 0.02f);
            k.Box(_red, bat + new Vector3(0f, 0.146f, 0f), new Vector3(0.45f, 0.03f, 0.29f), 0.01f);
            for (int i = 0; i < 6; i++)
                k.Cyl(_dark, bat + new Vector3(-0.15f + i * 0.06f, 0.16f, 0.04f),
                    bat + new Vector3(-0.15f + i * 0.06f, 0.18f, 0.04f), 0.018f, -1f, 6, 0.003f);
            Vector3 posT = bat + new Vector3(-0.14f, 0.16f, -0.08f);
            Vector3 negT = bat + new Vector3(0.14f, 0.16f, -0.08f);
            k.Cyl(_brass, posT, posT + Vector3.up * 0.055f, 0.022f, -1f, 8, 0.004f);
            k.Cyl(_brass, negT, negT + Vector3.up * 0.055f, 0.022f, -1f, 8, 0.004f);
            // Red cable from + terminal up into console & over to fuse bay
            k.Cyl(_red, posT + Vector3.up * 0.04f, new Vector3(0.18f, 0.66f, -0.14f), 0.018f, -1f, 6, 0.003f);
            k.Cyl(_red, new Vector3(0.18f, 0.66f, -0.14f), new Vector3(-0.08f, 0.64f, -0.06f), 0.018f, -1f, 6, 0.003f);
            // Black cable from - terminal up into rear console
            k.Cyl(_black, negT + Vector3.up * 0.04f, new Vector3(0.66f, 0.65f, -0.06f), 0.018f, -1f, 6, 0.003f);
            k.Cyl(_black, new Vector3(0.66f, 0.65f, -0.06f), new Vector3(0.62f, 0.78f, 0.18f), 0.018f, -1f, 6, 0.003f);

            // Small rotating dish on top-right rear deck (total height <= 1.48 m)
            var tBase = new Vector3(0.48f, 1.1f, 0.32f);
            k.Cyl(_dark, tBase, tBase + Vector3.up * 0.06f, 0.14f, -1f, 12, 0.008f);
            k.Ring(_brass, tBase + Vector3.up * 0.055f, Vector3.up, 0.115f, 0.014f, 14);
            k.Cyl(_steel, tBase + Vector3.up * 0.05f, tBase + Vector3.up * 0.16f, 0.032f, -1f, 8, 0.005f);
            Quaternion dRot = Quaternion.Euler(-34f, -18f, 0f);
            Vector3 dUp = dRot * Vector3.up;
            Vector3 dPos = tBase + Vector3.up * 0.16f;
            k.Cyl(_cream, dPos, dPos + dUp * 0.08f, 0.06f, 0.18f, 14, 0.008f);
            k.Ring(_rust, dPos + dUp * 0.08f, dUp, 0.18f, 0.014f, 14);
            Vector3 dFeed = dPos + dUp * 0.21f;
            k.Ball(_red, dFeed, Vector3.one * 0.055f, 6);
            for (int i = 0; i < 3; i++)
            {
                Vector3 rim = dPos + dUp * 0.075f + dRot * Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward * 0.165f;
                k.Cyl(_steel, rim, dFeed, 0.008f, -1f, 5, 0.002f);
            }

            // Whip antenna and notepad on left side of top deck
            k.Cyl(_dark, new Vector3(-0.74f, 1.1f, 0.36f), new Vector3(-0.74f, 1.17f, 0.36f), 0.036f, -1f, 8, 0.005f);
            k.Cyl(_steel, new Vector3(-0.74f, 1.16f, 0.36f), new Vector3(-0.78f, 1.48f, 0.38f), 0.01f, 0.006f, 6, 0.002f);
            k.Box(_paper, new Vector3(-0.28f, 1.112f, 0.3f), new Vector3(0.24f, 0.02f, 0.18f), 0.004f, Quaternion.Euler(0f, 14f, 0f));
        }

        private static void SmallFishPatch(PropKit k, Vector3 center, Quaternion rot, Material mat, float w, float h, bool emblem)
        {
            Vector3 n = rot * Vector3.up;
            k.Box(mat, center, new Vector3(w, 0.014f, h), 0.005f, rot);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    k.Box(_steel, center + rot * new Vector3(sx * w * 0.4f, 0.009f, sz * h * 0.4f),
                        new Vector3(0.018f, 0.01f, 0.018f), 0.004f, rot);
            if (!emblem) return;
            // Simple canned-fish silhouette stamped on the flattened tin
            k.Box(_cream, center + n * 0.01f, new Vector3(w * 0.46f, 0.008f, h * 0.36f), 0.004f, rot);
            k.Box(_cream, center + rot * new Vector3(w * 0.28f, 0.01f, 0f),
                new Vector3(w * 0.22f, 0.008f, h * 0.28f), 0.003f, rot * Quaternion.Euler(0f, 45f, 0f));
            k.Box(_dark, center + rot * new Vector3(-w * 0.14f, 0.016f, h * 0.04f),
                new Vector3(0.018f, 0.006f, 0.018f), 0.002f, rot);
        }

        private static void Dish(PropKit k)
        {
            // Satellite dish: 1.6 m across on a 1.2 m pole, tilted 35 deg to the south, patched with fish tins
            // Concrete base footing, steel flange and gussets
            k.Box(_wall, new Vector3(0f, 0.07f, 0f), new Vector3(0.68f, 0.14f, 0.68f), 0.03f);
            k.Box(_rust, new Vector3(0f, 0.16f, 0f), new Vector3(0.42f, 0.05f, 0.42f), 0.012f);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    k.Cyl(_dark, new Vector3(sx * 0.16f, 0.18f, sz * 0.16f), new Vector3(sx * 0.16f, 0.215f, sz * 0.16f), 0.022f, -1f, 6, 0.004f);
            for (int i = 0; i < 3; i++)
            {
                float a = (i * 120f + 30f) * Mathf.Deg2Rad;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                k.Cyl(_dark, dir * 0.18f + Vector3.up * 0.17f, dir * 0.07f + Vector3.up * 0.46f, 0.02f, -1f, 6, 0.004f);
            }

            // 1.2 m vertical mast pole with cable clamp and junction box
            k.Cyl(_steel, new Vector3(0f, 0.16f, 0f), new Vector3(0f, 1.22f, 0f), 0.072f, 0.066f, 12, 0.012f);
            k.Cyl(_rust, new Vector3(0f, 0.62f, 0f), new Vector3(0f, 0.72f, 0f), 0.082f, -1f, 10, 0.008f);
            k.Box(_dark, new Vector3(0.1f, 0.56f, -0.02f), new Vector3(0.12f, 0.18f, 0.12f), 0.015f);

            // Pivot yoke and elevation jack at top of pole
            k.Cyl(_dark, new Vector3(0f, 1.15f, 0f), new Vector3(0f, 1.27f, 0f), 0.105f, -1f, 12, 0.012f);
            k.Cyl(_rust, new Vector3(-0.14f, 1.26f, 0.02f), new Vector3(0.14f, 1.26f, 0.02f), 0.036f, -1f, 8, 0.006f);
            k.Cyl(_steel, new Vector3(0f, 0.88f, 0.08f), new Vector3(0f, 1.2f, 0.28f), 0.022f, -1f, 6, 0.004f);
            k.Cyl(_brass, new Vector3(0f, 1.02f, 0.17f), new Vector3(0f, 1.08f, 0.21f), 0.034f, -1f, 8, 0.005f);

            // Concave 1.6 m parabolic dish tilted 35 deg towards the south (-Z)
            Quaternion tilt = Quaternion.Euler(-35f, 0f, 0f);
            Vector3 up = tilt * Vector3.up;
            var center = new Vector3(0f, 1.28f, 0.08f);
            k.Cyl(_dark, center - up * 0.1f, center + up * 0.015f, 0.2f, 0.17f, 12, 0.012f);
            k.Ring(_rust, center + up * 0.02f, up, 0.48f, 0.022f, 14);
            for (int i = 0; i < 12; i++)
            {
                Quaternion spin = tilt * Quaternion.Euler(0f, i * 30f, 0f);
                float lift = (i % 2) * 0.008f;
                Material mIn = i % 5 == 0 ? _rust : _cream;
                Material mOut = i % 6 == 2 ? _rust : i % 4 == 1 ? _rustPaint : _cream;
                k.Box(mIn, center + spin * new Vector3(0f, 0.032f + lift, 0.28f), new Vector3(0.24f, 0.024f, 0.36f), 0.006f, spin * Quaternion.Euler(-10f, 0f, 0f));
                k.Box(mOut, center + spin * new Vector3(0f, 0.118f + lift, 0.59f), new Vector3(0.41f, 0.024f, 0.36f), 0.006f, spin * Quaternion.Euler(-20f, 0f, 0f));
            }
            k.Ring(_cream, center + up * 0.185f, up, 0.774f, 0.026f, 20);
            k.Picture(_rustStain, center + tilt * new Vector3(-0.22f, 0.14f, 0.24f), 0.62f, 0.56f, tilt * Quaternion.Euler(90f, 20f, 0f));

            // Patched with flattened fish tins riveted over worn spots on the dish face
            Quaternion p0Rot = tilt * Quaternion.Euler(0f, 165f, 0f) * Quaternion.Euler(-20f, 12f, 0f);
            SmallFishPatch(k, center + tilt * Quaternion.Euler(0f, 165f, 0f) * new Vector3(0f, 0.142f, 0.55f), p0Rot, _red, 0.28f, 0.22f, true);
            Quaternion p1Rot = tilt * Quaternion.Euler(0f, 235f, 0f) * Quaternion.Euler(-18f, -15f, 0f);
            SmallFishPatch(k, center + tilt * Quaternion.Euler(0f, 235f, 0f) * new Vector3(0f, 0.138f, 0.52f), p1Rot, _teal, 0.26f, 0.2f, true);
            Quaternion p2Rot = tilt * Quaternion.Euler(0f, 55f, 0f) * Quaternion.Euler(-12f, 22f, 0f);
            SmallFishPatch(k, center + tilt * Quaternion.Euler(0f, 55f, 0f) * new Vector3(0f, 0.068f, 0.34f), p2Rot, _amber, 0.22f, 0.18f, false);
            Quaternion p3Rot = tilt * Quaternion.Euler(0f, 118f, 0f) * Quaternion.Euler(-19f, -8f, 0f);
            SmallFishPatch(k, center + tilt * Quaternion.Euler(0f, 118f, 0f) * new Vector3(0f, 0.142f, 0.58f), p3Rot, _steel, 0.24f, 0.17f, false);

            // Tripod struts, LNB feed horn and coax cable running down the pole
            Vector3 feed = center + up * 0.68f;
            k.Cyl(_dark, feed - up * 0.08f, feed + up * 0.06f, 0.065f, 0.048f, 10, 0.008f);
            k.Cyl(_cream, feed + up * 0.055f, feed + up * 0.11f, 0.048f, 0.036f, 10, 0.006f);
            k.Ball(_red, feed + up * 0.115f, Vector3.one * 0.075f, 6);
            for (int i = 0; i < 3; i++)
            {
                Vector3 rim = center + tilt * Quaternion.Euler(0f, i * 120f + 60f, 0f) * new Vector3(0f, 0.17f, 0.72f);
                k.Cyl(_steel, rim, feed - up * 0.02f, 0.015f, -1f, 6, 0.003f);
            }
            Vector3 c0 = feed - up * 0.04f;
            Vector3 c1 = center + tilt * new Vector3(0f, 0.14f, -0.7f);
            var c2 = new Vector3(0.08f, 0.96f, 0.04f);
            var c3 = new Vector3(0.1f, 0.56f, -0.02f);
            var c4 = new Vector3(0.11f, 0.04f, -0.04f);
            k.Cyl(_black, c0, c1, 0.012f, -1f, 5, 0.002f);
            k.Cyl(_black, c1, c2, 0.014f, -1f, 5, 0.002f);
            k.Cyl(_black, c2, c3, 0.014f, -1f, 5, 0.002f);
            k.Cyl(_black, c3, c4, 0.014f, -1f, 5, 0.002f);
        }

        private static void FishSkeleton(PropKit k, Vector3 top, float len, float sway)
        {
            Quaternion r = Quaternion.Euler(0f, sway * 2f, sway);
            Vector3 dn = r * Vector3.down;
            // Twine + skull at top
            k.Cyl(_dark, top + Vector3.up * 0.08f, top, 0.008f, -1f, 5, 0.002f);
            Vector3 head = top + dn * 0.07f;
            k.Ball(_cream, head, new Vector3(0.12f, 0.13f, 0.07f), 6);
            k.Ball(_void, head + new Vector3(0.02f, 0.015f, -0.032f), Vector3.one * 0.032f, 6);
            // Spine + ribs + forked tail fin
            Vector3 tail = top + dn * len;
            k.Cyl(_cream, head + dn * 0.05f, tail, 0.014f, 0.009f, 6, 0.002f);
            for (int i = 0; i < 4; i++)
            {
                float t = 0.28f + i * 0.145f;
                float rw = (0.14f - i * 0.02f) * (len / 0.58f);
                Vector3 rp = top + dn * (len * t);
                for (int s = -1; s <= 1; s += 2)
                    k.Box(_paper, rp + r * new Vector3(s * rw * 0.5f, -0.012f, 0f),
                        new Vector3(rw, 0.016f, 0.018f), 0.004f, r * Quaternion.Euler(0f, 0f, s * -16f));
            }
            for (int s = -1; s <= 1; s += 2)
                k.Box(_cream, tail + r * new Vector3(s * 0.048f, -0.045f, 0f),
                    new Vector3(0.032f, 0.11f, 0.016f), 0.004f, r * Quaternion.Euler(0f, 0f, s * 28f));
        }

        private static void HunterTrophies(PropKit k)
        {
            // Boss's corner: 3.0 m (x: -1.5..+1.5) x 1.2 m (z: -0.6..+0.6), height <= 1.6 m
            // 1. Timber trophy rack on north-left (x = -1.42..+0.42, z = +0.18..+0.54, y = 0..1.56)
            float[] postXs = { -1.36f, 0.34f };
            foreach (float px in postXs)
            {
                k.Box(_woodDark, new Vector3(px, 0.77f, 0.38f), new Vector3(0.1f, 1.54f, 0.1f), 0.015f);
                k.Box(_woodDark, new Vector3(px, 0.05f, 0.36f), new Vector3(0.12f, 0.09f, 0.42f), 0.015f);
                k.Box(_woodLight, new Vector3(px, 0.24f, 0.25f), new Vector3(0.07f, 0.36f, 0.07f), 0.01f, Quaternion.Euler(34f, 0f, 0f));
            }
            k.Box(_woodDark, new Vector3(-0.51f, 1.48f, 0.38f), new Vector3(1.86f, 0.09f, 0.1f), 0.015f);
            k.Box(_woodLight, new Vector3(-0.51f, 0.78f, 0.41f), new Vector3(1.74f, 0.06f, 0.06f), 0.012f);

            // 3 dangling fish skeletons on left-to-center of rack
            FishSkeleton(k, new Vector3(-1.12f, 1.38f, 0.35f), 0.6f, -4f);
            FishSkeleton(k, new Vector3(-0.78f, 1.38f, 0.34f), 0.52f, 5f);
            FishSkeleton(k, new Vector3(-0.46f, 1.38f, 0.35f), 0.64f, -3f);

            // Paw banner hanging on the right section of the rack
            var ban = new Vector3(-0.02f, 1.04f, 0.35f);
            k.Cyl(_woodLight, ban + new Vector3(-0.28f, 0.38f, 0f), ban + new Vector3(0.28f, 0.38f, 0f), 0.018f, -1f, 6, 0.003f);
            for (int s = -1; s <= 1; s += 2)
                k.Cyl(_brass, ban + new Vector3(s * 0.2f, 0.38f, 0f), ban + new Vector3(s * 0.2f, 0.45f, 0.02f), 0.01f, -1f, 5, 0.002f);
            k.Box(_fabricRust, ban + new Vector3(0f, 0.06f, 0f), new Vector3(0.5f, 0.62f, 0.022f), 0.008f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_fabricRust, ban + new Vector3(s * 0.135f, -0.29f, 0f), new Vector3(0.22f, 0.16f, 0.022f), 0.008f, Quaternion.Euler(0f, 0f, s * 14f));
            k.Box(_red, ban + new Vector3(0f, 0.33f, -0.014f), new Vector3(0.48f, 0.055f, 0.008f), 0f);
            k.Picture(_stencilPaw, ban + new Vector3(0f, 0.06f, -0.018f), 0.4f, 0.4f);

            // 2. Wooden stool with a plump cushion on front-left (x = -0.88, z = -0.22)
            var st = new Vector3(-0.88f, 0f, -0.22f);
            for (int i = 0; i < 4; i++)
            {
                float a = (i * 90f + 45f) * Mathf.Deg2Rad;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                k.Cyl(_woodDark, st + dir * 0.22f, st + dir * 0.16f + Vector3.up * 0.43f, 0.026f, 0.024f, 7, 0.005f);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_woodDark, st + new Vector3(-0.16f, 0.18f, s * 0.14f), st + new Vector3(0.16f, 0.18f, s * 0.14f), 0.016f, -1f, 6, 0.003f);
                k.Cyl(_woodDark, st + new Vector3(s * 0.14f, 0.18f, -0.16f), st + new Vector3(s * 0.14f, 0.18f, 0.16f), 0.016f, -1f, 6, 0.003f);
            }
            k.Cyl(_woodLight, st + Vector3.up * 0.41f, st + Vector3.up * 0.46f, 0.23f, -1f, 14, 0.012f);
            k.Box(_fabricBlue, st + Vector3.up * 0.515f, new Vector3(0.4f, 0.11f, 0.4f), 0.05f, Quaternion.Euler(0f, 14f, 0f));
            k.Ball(_brass, st + Vector3.up * 0.57f, new Vector3(0.05f, 0.024f, 0.05f), 6);

            // 3. Crate with a field radio on front-right (x = +0.92, z = -0.18)
            var cr = new Vector3(0.92f, 0f, -0.18f);
            k.Box(_woodLight, cr + new Vector3(0f, 0.28f, 0f), new Vector3(0.76f, 0.52f, 0.54f), 0.015f);
            for (int ax = -1; ax <= 1; ax += 2)
                for (int az = -1; az <= 1; az += 2)
                    k.Box(_woodDark, cr + new Vector3(ax * 0.37f, 0.28f, az * 0.26f), new Vector3(0.08f, 0.56f, 0.08f), 0.012f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, cr + new Vector3(0f, 0.28f + s * 0.24f, -0.27f), new Vector3(0.8f, 0.075f, 0.06f), 0.01f);
                k.Box(_woodDark, cr + new Vector3(0f, 0.28f + s * 0.24f, 0.27f), new Vector3(0.8f, 0.075f, 0.06f), 0.01f);
                k.Box(_woodDark, cr + new Vector3(s * 0.37f, 0.54f, 0f), new Vector3(0.08f, 0.06f, 0.58f), 0.01f);
            }
            k.Picture(_stencilCargo, cr + new Vector3(0f, 0.28f, -0.282f), 0.52f, 0.18f);

            // Radio sitting on top of the crate
            var rad = cr + new Vector3(0.05f, 0.56f, -0.02f);
            Quaternion rRot = Quaternion.Euler(0f, -12f, 0f);
            k.Box(_olive, rad + Vector3.up * 0.14f, new Vector3(0.52f, 0.28f, 0.26f), 0.022f, rRot);
            k.Box(_dark, rad + rRot * new Vector3(-0.11f, 0.14f, -0.132f), new Vector3(0.22f, 0.17f, 0.018f), 0.006f, rRot);
            for (int i = 0; i < 4; i++)
                k.Box(_steel, rad + rRot * new Vector3(-0.11f, 0.085f + i * 0.038f, -0.142f), new Vector3(0.18f, 0.014f, 0.01f), 0.003f, rRot);
            k.Box(_winWarm, rad + rRot * new Vector3(0.12f, 0.19f, -0.134f), new Vector3(0.18f, 0.065f, 0.012f), 0f, rRot);
            for (int i = 0; i < 2; i++)
            {
                Vector3 kb = rad + rRot * new Vector3(0.07f + i * 0.1f, 0.095f, -0.132f);
                k.Cyl(_brass, kb, kb + rRot * Vector3.back * 0.032f, 0.026f, -1f, 8, 0.004f);
            }
            k.Ball(_tail, rad + rRot * new Vector3(0.21f, 0.22f, -0.136f), Vector3.one * 0.034f, 6);
            // Radio handset on top + telescoping whip antenna (max y <= 1.54)
            k.Box(_black, rad + rRot * new Vector3(-0.04f, 0.305f, 0f), new Vector3(0.26f, 0.045f, 0.065f), 0.015f, rRot * Quaternion.Euler(0f, 16f, 0f));
            for (int s = -1; s <= 1; s += 2)
                k.Cyl(_black, rad + rRot * new Vector3(-0.04f + s * 0.11f, 0.28f, s * 0.03f),
                    rad + rRot * new Vector3(-0.04f + s * 0.11f, 0.315f, s * 0.03f), 0.038f, -1f, 8, 0.006f);
            k.Cyl(_steel, rad + rRot * new Vector3(0.2f, 0.28f, 0.06f), rad + rRot * new Vector3(0.24f, 0.96f, 0.1f), 0.011f, 0.005f, 6, 0.002f);

            // 4. Open ammo box and brass ammunition belts (coiled on ground + draped over crate edge)
            AmmoTin(k, new Vector3(0.08f, 0f, -0.24f), 16f, _olive);
            // Belt 1: snaking across the ground in front of the rack/crate
            for (int i = 0; i < 13; i++)
            {
                float t = i / 12f;
                float bx = -0.22f + t * 0.64f;
                float bz = -0.34f + Mathf.Sin(t * Mathf.PI * 1.4f) * 0.12f;
                float yaw = Mathf.Cos(t * Mathf.PI * 1.4f) * 28f;
                Quaternion br = Quaternion.Euler(0f, yaw, 0f);
                var bp = new Vector3(bx, 0.018f, bz);
                k.Box(_fabricGrey, bp, new Vector3(0.056f, 0.016f, 0.055f), 0.003f, br);
                k.Cyl(_brass, bp + br * new Vector3(0f, 0.008f, -0.036f), bp + br * new Vector3(0f, 0.008f, 0.042f), 0.014f, 0.008f, 6, 0.002f);
            }
            // Belt 2: draped over the west edge of the radio crate down to the ground
            Vector3[] drape =
            {
                cr + new Vector3(-0.22f, 0.57f, -0.18f), cr + new Vector3(-0.34f, 0.57f, -0.22f),
                cr + new Vector3(-0.42f, 0.5f, -0.22f), cr + new Vector3(-0.43f, 0.39f, -0.22f),
                cr + new Vector3(-0.43f, 0.28f, -0.22f), cr + new Vector3(-0.43f, 0.17f, -0.22f),
                cr + new Vector3(-0.42f, 0.07f, -0.24f), cr + new Vector3(-0.36f, 0.02f, -0.3f)
            };
            for (int i = 0; i < drape.Length; i++)
            {
                Vector3 p = drape[i];
                k.Box(_dark, p, new Vector3(0.022f, 0.06f, 0.05f), 0.004f);
                k.Cyl(_brass, p + new Vector3(0f, 0f, -0.042f), p + new Vector3(0f, 0f, 0.042f), 0.014f, 0.008f, 6, 0.002f);
            }

            // 5. Tin sign on a rusty post (north-right, tilted to camera) with a one-eyed cat face
            k.Cyl(_rust, new Vector3(1.02f, 0f, 0.42f), new Vector3(1.02f, 1.46f, 0.42f), 0.034f, -1f, 8, 0.006f);
            k.Box(_wall, new Vector3(1.02f, 0.06f, 0.42f), new Vector3(0.24f, 0.12f, 0.24f), 0.02f);

            var signC = new Vector3(1.02f, 1.18f, 0.34f);
            Quaternion sRot = Quaternion.Euler(24f, -8f, 0f);
            Vector3 sBack = sRot * Vector3.back; // faces towards camera (-Z)
            k.Box(_amber, signC, new Vector3(0.76f, 0.56f, 0.028f), 0.012f, sRot);
            // Rusty border frame around the tin sign
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_rust, signC + sRot * new Vector3(0f, s * 0.265f, -0.008f), new Vector3(0.76f, 0.036f, 0.022f), 0.006f, sRot);
                k.Box(_rust, signC + sRot * new Vector3(s * 0.365f, 0f, -0.008f), new Vector3(0.036f, 0.56f, 0.022f), 0.006f, sRot);
            }

            // One-eyed cat face made of simple shapes on the -Z face of the tin sign
            Vector3 face = signC + sBack * 0.022f;
            k.Cyl(_black, face - sBack * 0.006f, face + sBack * 0.012f, 0.165f, -1f, 14, 0.005f); // cat head
            for (int s = -1; s <= 1; s += 2)
            {
                // Pointed cat ears
                Quaternion earRot = sRot * Quaternion.Euler(0f, 0f, s * -16f);
                k.Box(_black, face + sRot * new Vector3(s * 0.105f, 0.145f, -0.004f), new Vector3(0.11f, 0.12f, 0.016f), 0.005f, earRot * Quaternion.Euler(0f, 0f, 45f));
                k.Box(_fabricRust, face + sRot * new Vector3(s * 0.105f, 0.145f, -0.012f), new Vector3(0.055f, 0.06f, 0.008f), 0.003f, earRot * Quaternion.Euler(0f, 0f, 45f));
                // Whiskers (3 per side)
                for (int w = -1; w <= 1; w++)
                {
                    Vector3 w0 = face + sRot * new Vector3(s * 0.08f, -0.035f + w * 0.024f, -0.014f);
                    Vector3 w1 = face + sRot * new Vector3(s * 0.25f, -0.03f + w * 0.048f, -0.014f);
                    k.Cyl(_cream, w0, w1, 0.007f, -1f, 5, 0.002f);
                }
            }
            // Good left eye (bright yellow-amber disc + vertical dark slit pupil)
            Vector3 lEye = face + sRot * new Vector3(-0.062f, 0.025f, -0.016f);
            k.Cyl(_bulb, lEye + sBack * -0.004f, lEye + sBack * 0.008f, 0.04f, -1f, 10, 0.002f);
            k.Box(_void, lEye + sBack * 0.012f, new Vector3(0.014f, 0.055f, 0.006f), 0f, sRot);
            // Eye patch over the right eye + diagonal strap
            k.Box(_dark, face + sRot * new Vector3(0.01f, 0.055f, -0.015f), new Vector3(0.32f, 0.024f, 0.01f), 0.003f, sRot * Quaternion.Euler(0f, 0f, -24f));
            Vector3 rEye = face + sRot * new Vector3(0.064f, 0.022f, -0.02f);
            k.Box(_red, rEye, new Vector3(0.092f, 0.082f, 0.014f), 0.012f, sRot * Quaternion.Euler(0f, 0f, -6f));
            k.Box(_cream, rEye + sBack * 0.01f, new Vector3(0.052f, 0.012f, 0.006f), 0.002f, sRot * Quaternion.Euler(0f, 0f, 38f));
            k.Box(_cream, rEye + sBack * 0.01f, new Vector3(0.052f, 0.012f, 0.006f), 0.002f, sRot * Quaternion.Euler(0f, 0f, -38f));
            // Nose and little smirk
            k.Box(_red, face + sRot * new Vector3(0f, -0.032f, -0.016f), new Vector3(0.036f, 0.028f, 0.01f), 0.004f, sRot * Quaternion.Euler(0f, 0f, 45f));
            k.Box(_cream, face + sRot * new Vector3(0f, -0.075f, -0.016f), new Vector3(0.07f, 0.014f, 0.008f), 0.003f, sRot * Quaternion.Euler(0f, 0f, 8f));
        }
    }
}
#endif
