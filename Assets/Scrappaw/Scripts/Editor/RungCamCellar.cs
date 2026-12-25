#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ cellar helpers

        private static void CellarCrate(PropKit k, Vector3 p, Vector3 size, Quaternion rot, bool stripe = true)
        {
            Vector3 c = p + rot * new Vector3(0f, size.y * 0.5f, 0f);
            k.Box(_olive, c, size, 0.02f, rot);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, c + rot * new Vector3(s * size.x * 0.36f, 0f, 0f), new Vector3(0.048f, size.y + 0.012f, size.z + 0.016f), 0.008f, rot);
                k.Box(_brass, c + rot * new Vector3(s * size.x * 0.18f, size.y * 0.22f, -size.z * 0.508f), new Vector3(0.045f, 0.075f, 0.016f), 0.004f, rot);
            }
            if (stripe)
                k.Box(_amber, c + rot * new Vector3(0f, -0.02f, -size.z * 0.506f), new Vector3(size.x * 0.42f, 0.06f, 0.01f), 0f, rot);
        }

        private static void CellarCan(PropKit k, Vector3 p, Material mat, Quaternion rot)
        {
            k.Box(mat, p + rot * new Vector3(0f, 0.19f, 0f), new Vector3(0.16f, 0.36f, 0.28f), 0.028f, rot);
            k.Box(mat, p + rot * new Vector3(0f, 0.385f, -0.02f), new Vector3(0.13f, 0.036f, 0.20f), 0.012f, rot);
            k.Cyl(_dark, p + rot * new Vector3(0f, 0.36f, 0.09f), p + rot * new Vector3(0f, 0.43f, 0.11f), 0.028f, 0.024f, 8, 0.006f);
            k.Cyl(mat, p + rot * new Vector3(0f, 0.42f, -0.09f), p + rot * new Vector3(0f, 0.42f, 0.04f), 0.014f, -1f, 6, 0.004f);
        }

        private static void CellarSkull(PropKit k, Vector3 c, Quaternion rot, float s, Material bg)
        {
            Vector3 P(float x, float y, float z) => c + rot * new Vector3(x * s, y * s, z * s);
            for (int d = -1; d <= 1; d += 2)
                k.Box(_dark, P(0f, -0.03f, -0.006f), new Vector3(0.56f * s, 0.055f * s, 0.014f), 0.005f, rot * Quaternion.Euler(0f, 0f, d * 28f));
            k.Box(_dark, P(0f, 0.07f, -0.014f), new Vector3(0.29f * s, 0.25f * s, 0.022f), 0.05f * s, rot);
            k.Box(_dark, P(0f, -0.10f, -0.014f), new Vector3(0.17f * s, 0.12f * s, 0.022f), 0.015f * s, rot);
            for (int e = -1; e <= 1; e += 2)
                k.Box(bg, P(e * 0.062f, 0.08f, -0.024f), new Vector3(0.068f * s, 0.068f * s, 0.01f), 0.008f * s, rot);
            k.Box(bg, P(0f, -0.01f, -0.024f), new Vector3(0.036f * s, 0.05f * s, 0.01f), 0.004f * s, rot);
            for (int t = -1; t <= 1; t += 2)
                k.Box(bg, P(t * 0.034f, -0.12f, -0.024f), new Vector3(0.018f * s, 0.065f * s, 0.01f), 0f, rot);
        }

        private static void CellarFish(PropKit k, Vector3 c, float len, Quaternion rot, Material mat)
        {
            Matrix4x4 saved = k.Frame;
            k.Shift(c, rot);
            k.Ball(mat, Vector3.zero, new Vector3(len * 0.72f, len * 0.26f, len * 0.14f), 8);
            k.Box(mat, new Vector3(-len * 0.42f, 0f, 0f), new Vector3(len * 0.20f, len * 0.22f, len * 0.04f), 0.005f, Quaternion.Euler(0f, 0f, 45f));
            k.Ball(_black, new Vector3(len * 0.22f, len * 0.04f, -len * 0.05f), Vector3.one * (len * 0.07f), 5);
            k.Frame = saved;
        }

        // ------------------------------------------------------------------ cellar structure

        private static void CellarWall(PropKit k, float length, float height)
        {
            float half = length * 0.5f;
            float plinthH = Mathf.Min(0.46f, height * 0.28f);
            float capH = 0.10f;
            float bodyH = Mathf.Max(0.10f, height - plinthH - capH);
            float bodyY = plinthH + bodyH * 0.5f;

            // Exposed brick plinth and mortar drip ledge visible on both -Z and +Z
            k.Box(_brick, new Vector3(0f, plinthH * 0.5f, 0f), new Vector3(length, plinthH, 0.54f), 0.018f);
            k.Box(_dark, new Vector3(0f, plinthH, 0f), new Vector3(length, 0.048f, 0.59f), 0.012f);

            // Segmented concrete wall bays with expansion seams and brick spall patches
            int segs = Mathf.Clamp(Mathf.RoundToInt(length / 2.6f), 1, 8);
            float segW = length / segs;
            for (int i = 0; i < segs; i++)
            {
                float sx = -half + (i + 0.5f) * segW;
                k.Box(i % 3 == 1 ? _patch : _wall, new Vector3(sx, bodyY, 0f), new Vector3(segW - 0.04f, bodyH, 0.50f), 0.015f);
                if (i > 0)
                    k.Box(_dark, new Vector3(-half + i * segW, bodyY, 0f), new Vector3(0.05f, bodyH, 0.52f), 0.006f);
                for (int side = -1; side <= 1; side += 2)
                {
                    if ((i + (side > 0 ? 1 : 0)) % 2 == 0)
                    {
                        float bx = sx + V(i * 7 + side + 3, -segW * 0.24f, segW * 0.24f);
                        float by = plinthH + V(i * 7 + side + 5, 0.14f, Mathf.Min(0.42f, bodyH * 0.45f));
                        k.Box(_brick, new Vector3(bx, by, side * 0.258f), new Vector3(V(i * 11 + side, 0.48f, 0.84f), 0.24f, 0.032f), 0.008f);
                    }
                    float ry = plinthH + bodyH * V(i * 9 + side + 2, 0.34f, 0.72f);
                    Quaternion rRot = side < 0 ? Quaternion.identity : Quaternion.Euler(0f, 180f, 0f);
                    k.Picture(_rustStain, new Vector3(sx + V(i * 5 + side, -0.35f, 0.35f), ry, side * 0.262f), Mathf.Min(1.25f, segW * 0.65f), Mathf.Min(1.15f, bodyH * 0.65f), rRot);
                }
            }

            // Heavy dark concrete coping on top
            k.Box(_dark, new Vector3(0f, height - capH * 0.5f, 0f), new Vector3(length, capH, 0.60f), 0.018f);

            // Steel pilasters every ~3 m on both faces, plus horizontal pipe at y = 1.8 when height > 2
            int cols = Mathf.Max(1, Mathf.RoundToInt(length / 3.0f));
            for (int i = 0; i < cols; i++)
            {
                float cx = cols == 1 ? 0f : Mathf.Lerp(-half + 0.55f, half - 0.55f, i / (float)(cols - 1));
                for (int side = -1; side <= 1; side += 2)
                {
                    k.Box(_rust, new Vector3(cx, height * 0.5f, side * 0.245f), new Vector3(0.14f, height - 0.04f, 0.105f), 0.012f);
                    k.Box(_dark, new Vector3(cx, 0.05f, side * 0.245f), new Vector3(0.22f, 0.10f, 0.11f), 0.01f);
                    k.Box(_dark, new Vector3(cx, height - 0.14f, side * 0.245f), new Vector3(0.20f, 0.08f, 0.11f), 0.01f);
                    if (height > 2f)
                        k.Ring(_dark, new Vector3(cx, 1.80f, side * 0.256f), Vector3.right, 0.048f, 0.012f, 10);
                }
            }

            if (height > 2f)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    k.Cyl(_steel, new Vector3(-half + 0.06f, 1.80f, side * 0.256f), new Vector3(half - 0.06f, 1.80f, side * 0.256f), 0.038f, -1f, 10, 0.008f);
                    k.Cyl(_rust, new Vector3(-half + 0.06f, 1.66f, side * 0.264f), new Vector3(half - 0.06f, 1.66f, side * 0.264f), 0.022f, -1f, 8, 0.005f);
                }
            }
        }

        private static void CellarFloor(PropKit k, float w, float d)
        {
            // Dark grout underlay forms all slab seams with a single box (max height strictly <= 0.03)
            k.Box(_dark, new Vector3(0f, 0.008f, 0f), new Vector3(w, 0.016f, d), 0f);

            int nx = Mathf.Max(1, Mathf.RoundToInt(w / 2.0f));
            int nz = Mathf.Max(1, Mathf.RoundToInt(d / 2.0f));
            while (nx * nz > 60)
            {
                if (nx >= nz) nx--; else nz--;
            }

            float stepX = w / nx, stepZ = d / nz;
            float slabW = Mathf.Max(0.2f, stepX - 0.055f);
            float slabD = Mathf.Max(0.2f, stepZ - 0.055f);
            for (int ix = 0; ix < nx; ix++)
                for (int iz = 0; iz < nz; iz++)
                {
                    int id = ix * 17 + iz * 31 + 5;
                    float x = -w * 0.5f + (ix + 0.5f) * stepX;
                    float z = -d * 0.5f + (iz + 0.5f) * stepZ;
                    Material mat = V(id, 0f, 1f) < 0.36f ? _patch : _asphalt;
                    k.Box(mat, new Vector3(x, 0.0185f, z), new Vector3(slabW, 0.021f, slabD), 0.004f);
                }

            // Flush drainage grates (<= 3 grates, 6 primitives each => <= 83 total at 16 x 14)
            int grates = w * d >= 80f ? 3 : (w * d >= 24f ? 2 : 1);
            for (int g = 0; g < grates; g++)
            {
                float gx = grates == 1 ? 0f : Mathf.Lerp(-w * 0.30f, w * 0.30f, g / (float)(grates - 1));
                float gz = (g % 2 == 0 ? -1f : 1f) * d * 0.18f;
                k.Box(_rust, new Vector3(gx, 0.0255f, gz), new Vector3(0.68f, 0.007f, 0.48f), 0.002f);
                k.Box(_void, new Vector3(gx, 0.027f, gz), new Vector3(0.56f, 0.005f, 0.36f), 0f);
                for (int b = 0; b < 4; b++)
                    k.Box(_dark, new Vector3(gx - 0.21f + b * 0.14f, 0.0282f, gz), new Vector3(0.042f, 0.0036f, 0.38f), 0.001f);
            }

            // Damp puddles and rust stains flush on top of slabs
            int wets = w * d >= 60f ? 5 : 3;
            for (int i = 0; i < wets; i++)
            {
                float wx = V(i * 13 + 3, -w * 0.36f, w * 0.36f);
                float wz = V(i * 13 + 7, -d * 0.36f, d * 0.36f);
                float ws = V(i * 13 + 11, 1.3f, 2.5f);
                k.Picture(_wetPatch, new Vector3(wx, 0.0298f, wz), ws, ws * V(i * 13 + 15, 0.72f, 1.15f), Quaternion.Euler(90f, V(i * 13 + 19, 0f, 180f), 0f));
            }
            for (int i = 0; i < 3; i++)
            {
                float rx = V(i * 19 + 4, -w * 0.38f, w * 0.38f);
                float rz = V(i * 19 + 8, -d * 0.38f, d * 0.38f);
                float rs = V(i * 19 + 12, 1.1f, 2.0f);
                k.Picture(_rustStain, new Vector3(rx, 0.0296f, rz), rs, rs * 0.85f, Quaternion.Euler(90f, V(i * 19 + 16, 0f, 180f), 0f));
            }
        }

        private static void CellarLadder(PropKit k)
        {
            // Hazard floor pad inside 1.2 x 0.6 footprint
            k.Box(_hazard, new Vector3(0f, 0.011f, 0f), new Vector3(1.16f, 0.022f, 0.56f), 0.006f);
            k.Box(_asphalt, new Vector3(0f, 0.014f, 0.02f), new Vector3(0.92f, 0.024f, 0.36f), 0.005f);

            // Twin steel rails (outer width 0.80, height 3.20) anchored into north wall (+Z)
            for (int s = -1; s <= 1; s += 2)
            {
                float rx = s * 0.36f;
                k.Box(_dark, new Vector3(rx, 0.032f, 0.14f), new Vector3(0.11f, 0.03f, 0.11f), 0.006f);
                k.Tube(_rust, 0.028f, new Vector3(rx, 0.03f, 0.14f), new Vector3(rx, 3.06f, 0.14f), new Vector3(rx, 3.16f, 0.20f), new Vector3(rx, 3.16f, 0.28f));
                foreach (float by in new[] { 0.58f, 1.34f, 2.10f, 2.84f })
                {
                    k.Box(_dark, new Vector3(rx, by, 0.21f), new Vector3(0.055f, 0.055f, 0.14f), 0.008f);
                    k.Box(_rust, new Vector3(rx, by, 0.282f), new Vector3(0.12f, 0.11f, 0.026f), 0.006f);
                }
            }

            // Worn steel rungs up to y = 2.66
            for (int r = 0; r < 9; r++)
            {
                float ry = 0.28f + r * 0.295f;
                k.Cyl(r % 3 == 1 ? _tread : _steel, new Vector3(-0.36f, ry, 0.14f), new Vector3(0.36f, ry, 0.14f), 0.018f, -1f, 8, 0.005f);
                k.Ring(_dark, new Vector3(-0.33f, ry, 0.14f), Vector3.right, 0.024f, 0.007f, 8);
                k.Ring(_dark, new Vector3(0.33f, ry, 0.14f), Vector3.right, 0.024f, 0.007f, 8);
            }

            // Up-arrow sign plaque framed cleanly near top of ladder
            Quaternion sTilt = Quaternion.Euler(10f, 0f, 0f);
            Vector3 sp = new Vector3(0f, 2.74f, 0.22f);
            k.Box(_dark, sp, new Vector3(0.50f, 0.44f, 0.032f), 0.01f, sTilt);
            k.Box(_green, sp + sTilt * new Vector3(0f, 0f, -0.012f), new Vector3(0.44f, 0.38f, 0.022f), 0.008f, sTilt);
            k.Box(_cream, sp + sTilt * new Vector3(0f, -0.05f, -0.026f), new Vector3(0.09f, 0.17f, 0.014f), 0.004f, sTilt);
            k.Box(_cream, sp + sTilt * new Vector3(-0.065f, 0.05f, -0.026f), new Vector3(0.17f, 0.065f, 0.014f), 0.004f, sTilt * Quaternion.Euler(0f, 0f, 45f));
            k.Box(_cream, sp + sTilt * new Vector3(0.065f, 0.05f, -0.026f), new Vector3(0.17f, 0.065f, 0.014f), 0.004f, sTilt * Quaternion.Euler(0f, 0f, -45f));

            // Small caged overhead bulb lamp with reflector hood (peak y = 3.19 <= 3.20)
            k.Tube(_dark, 0.015f, new Vector3(0f, 3.12f, 0.28f), new Vector3(0f, 3.12f, 0.04f), new Vector3(0f, 3.06f, 0.04f));
            k.Cyl(_dark, new Vector3(0f, 3.08f, 0.04f), new Vector3(0f, 3.19f, 0.04f), 0.14f, 0.045f, 12, 0.008f);
            k.Ball(_bulb, new Vector3(0f, 3.03f, 0.04f), new Vector3(0.11f, 0.12f, 0.11f), 8);
            k.Ring(_steel, new Vector3(0f, 3.02f, 0.04f), Vector3.up, 0.075f, 0.009f, 12);
        }

        private static void HatchSteps(PropKit k)
        {
            // Concrete curb framing the dark stairwell opening inside 1.8 x 1.6, max height 0.50
            k.Box(_wall, new Vector3(0f, 0.07f, 0.65f), new Vector3(1.78f, 0.14f, 0.28f), 0.02f);
            k.Box(_wall, new Vector3(0f, 0.07f, -0.65f), new Vector3(1.78f, 0.14f, 0.28f), 0.02f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_wall, new Vector3(s * 0.75f, 0.07f, 0f), new Vector3(0.28f, 0.14f, 1.06f), 0.02f);

            // Hazard warning border strips along the curb top
            k.Box(_hazard, new Vector3(0f, 0.144f, -0.68f), new Vector3(1.66f, 0.016f, 0.14f), 0.004f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_hazard, new Vector3(s * 0.78f, 0.144f, 0f), new Vector3(0.12f, 0.016f, 1.24f), 0.004f);

            // Recessed dark shaft and descending steps inside the pit
            k.Box(_void, new Vector3(0f, 0.012f, 0f), new Vector3(1.24f, 0.024f, 1.06f), 0f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_dark, new Vector3(s * 0.60f, 0.075f, 0f), new Vector3(0.04f, 0.13f, 1.04f), 0.006f);
            for (int i = 0; i < 3; i++)
            {
                float sz = -0.36f + i * 0.34f;
                float sh = 0.088f - i * 0.028f;
                k.Box(_dark, new Vector3(0f, sh * 0.5f + 0.012f, sz), new Vector3(1.14f, sh, 0.28f), 0.008f);
                k.Box(_tread, new Vector3(0f, sh + 0.014f, sz - 0.06f), new Vector3(1.10f, 0.012f, 0.14f), 0.003f);
            }

            // Heavy steel hinges along the north rim and prop rod holding lid ajar
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_dark, new Vector3(s * 0.44f - 0.08f, 0.155f, 0.54f), new Vector3(s * 0.44f + 0.08f, 0.155f, 0.54f), 0.036f, -1f, 8, 0.008f);
                k.Box(_rust, new Vector3(s * 0.44f, 0.15f, 0.62f), new Vector3(0.14f, 0.03f, 0.14f), 0.006f);
            }
            k.Cyl(_rust, new Vector3(-0.56f, 0.13f, -0.44f), new Vector3(-0.56f, 0.38f, -0.44f), 0.018f, -1f, 7, 0.004f);

            // Propped-open steel hatch lid hinged at north edge (south lip rises to y = 0.47 <= 0.50)
            Matrix4x4 saved = k.Frame;
            k.Shift(new Vector3(0f, 0.15f, 0.54f), Quaternion.Euler(14f, 0f, 0f));
            k.Box(_steel, new Vector3(0f, 0.026f, -0.56f), new Vector3(1.38f, 0.052f, 1.12f), 0.015f);
            k.Box(_rust, new Vector3(0f, 0.048f, -0.56f), new Vector3(1.24f, 0.022f, 0.98f), 0.008f);
            k.Box(_rustPaint, new Vector3(0.24f, 0.054f, -0.46f), new Vector3(0.46f, 0.014f, 0.42f), 0.004f);
            for (int i = -1; i <= 1; i++)
                k.Box(_dark, new Vector3(i * 0.42f, 0.056f, -0.56f), new Vector3(0.055f, 0.024f, 1.04f), 0.006f);
            for (int r = -1; r <= 1; r += 2)
                k.Box(_dark, new Vector3(0f, 0.056f, -0.56f + r * 0.36f), new Vector3(1.28f, 0.022f, 0.05f), 0.006f);
            // Bright amber grab handle near south edge
            k.Tube(_amber, 0.020f, new Vector3(-0.18f, 0.05f, -1.00f), new Vector3(-0.18f, 0.115f, -1.00f), new Vector3(0.18f, 0.115f, -1.00f), new Vector3(0.18f, 0.05f, -1.00f));
            k.Box(_dark, new Vector3(0.46f, 0.04f, -1.08f), new Vector3(0.12f, 0.045f, 0.08f), 0.008f);
            k.Picture(_rustStain, new Vector3(-0.22f, 0.064f, -0.56f), 0.65f, 0.62f, Quaternion.Euler(90f, 18f, 0f));
            k.Frame = saved;

            k.Picture(_leaves, new Vector3(0.68f, 0.012f, -0.72f), 0.42f, 0.16f, Quaternion.Euler(90f, -15f, 0f));
        }

        // ------------------------------------------------------------------ storage & pipes

        private static void CellarShelf(PropKit k, int kind)
        {
            if (kind == 2)
            {
                // Buckled tilted rack pivoted on its right foot + spilled cargo on floor inside 2.4 x 0.6 x 1.9
                Matrix4x4 saved = k.Frame;
                k.Shift(new Vector3(0.36f, 0.02f, 0f), Quaternion.Euler(0f, 0f, -20f));
                for (int i = 0; i < 3; i++)
                    for (int sz = -1; sz <= 1; sz += 2)
                        k.Box(_dark, new Vector3(-1.34f + i * 0.67f, 0.71f, sz * 0.24f), new Vector3(0.05f, 1.42f, 0.05f), 0.008f);
                for (int l = 0; l < 3; l++)
                    k.Box(l == 1 ? _rust : _steel, new Vector3(-0.67f, 0.16f + l * 0.56f, 0f), new Vector3(1.38f, 0.04f, 0.52f), 0.01f);
                k.Cyl(_rust, new Vector3(-1.32f, 0.18f, 0.24f), new Vector3(-0.02f, 1.28f, 0.24f), 0.015f, -1f, 6, 0.004f);
                k.Box(_card, new Vector3(-0.34f, 0.90f, -0.02f), new Vector3(0.46f, 0.30f, 0.36f), 0.018f, Quaternion.Euler(0f, 8f, -12f));
                CellarCrate(k, new Vector3(-0.98f, 0.74f, 0f), new Vector3(0.48f, 0.26f, 0.36f), Quaternion.Euler(0f, -6f, -14f));
                k.Box(_card, new Vector3(-0.42f, 1.44f, 0.02f), new Vector3(0.40f, 0.26f, 0.34f), 0.018f, Quaternion.Euler(0f, 14f, -18f));
                k.Frame = saved;

                // Spilled crates, water can, tins and puddle on floor (all within x [-1.18, 1.18], z [-0.28, 0.28])
                CellarCrate(k, new Vector3(-0.84f, 0f, -0.02f), new Vector3(0.56f, 0.30f, 0.38f), Quaternion.Euler(0f, 12f, 0f));
                k.Box(_card, new Vector3(0.68f, 0.15f, -0.02f), new Vector3(0.44f, 0.28f, 0.36f), 0.018f, Quaternion.Euler(10f, -16f, 14f));
                k.Box(_paper, new Vector3(0.68f, 0.27f, -0.08f), new Vector3(0.18f, 0.01f, 0.14f), 0f, Quaternion.Euler(10f, -16f, 14f));
                CellarCan(k, new Vector3(0.96f, 0.10f, 0.04f), _teal, Quaternion.Euler(0f, 22f, 84f));
                k.Box(_sack, new Vector3(-0.18f, 0.13f, -0.06f), new Vector3(0.50f, 0.24f, 0.34f), 0.09f, Quaternion.Euler(0f, -8f, 0f));
                Material[] tins = { _steel, _red, _amber, _steel };
                for (int i = 0; i < 4; i++)
                {
                    float tx = 0.22f + i * 0.24f;
                    float tz = (i % 2 == 0 ? -1f : 1f) * 0.14f;
                    k.Cyl(tins[i], new Vector3(tx - 0.06f, 0.055f, tz), new Vector3(tx + 0.06f, 0.055f, tz + 0.04f), 0.052f, -1f, 8, 0.008f);
                }
                k.Picture(_wetPatch, new Vector3(0.76f, 0.012f, -0.04f), 0.72f, 0.44f, Quaternion.Euler(90f, 12f, 0f));
                return;
            }

            // Upright steel rack 2.4 x 0.6 x 1.9
            foreach (float px in new[] { -1.15f, 0f, 1.15f })
                for (int sz = -1; sz <= 1; sz += 2)
                    k.Box(_dark, new Vector3(px, 0.94f, sz * 0.26f), new Vector3(0.055f, 1.88f, 0.055f), 0.01f);
            k.Cyl(_rust, new Vector3(-1.14f, 0.18f, 0.26f), new Vector3(1.14f, 1.72f, 0.26f), 0.016f, -1f, 6, 0.004f);
            k.Cyl(_rust, new Vector3(1.14f, 0.18f, 0.26f), new Vector3(-1.14f, 1.72f, 0.26f), 0.016f, -1f, 6, 0.004f);

            float[] ys = { 0.14f, 0.68f, 1.22f, 1.74f };
            for (int l = 0; l < 4; l++)
            {
                k.Box(l == 2 ? _rust : _steel, new Vector3(0f, ys[l], 0f), new Vector3(2.34f, 0.044f, 0.56f), 0.01f);
                k.Box(_dark, new Vector3(0f, ys[l] - 0.018f, -0.27f), new Vector3(2.32f, 0.032f, 0.025f), 0.005f);
            }

            if (kind == 0)
            {
                // Dry ration cartons, water jerrycans, burlap sack and tinned food
                CellarCan(k, new Vector3(-0.86f, ys[0] + 0.022f, -0.02f), _teal, Quaternion.Euler(0f, 10f, 0f));
                CellarCan(k, new Vector3(-0.56f, ys[0] + 0.022f, 0.02f), _cream, Quaternion.Euler(0f, -8f, 0f));
                k.Box(_sack, new Vector3(0.46f, ys[0] + 0.17f, 0f), new Vector3(0.68f, 0.30f, 0.42f), 0.10f, Quaternion.Euler(0f, 6f, 0f));
                k.Box(_card, new Vector3(-0.80f, ys[1] + 0.18f, 0f), new Vector3(0.56f, 0.32f, 0.40f), 0.018f, Quaternion.Euler(0f, 4f, 0f));
                k.Box(_paper, new Vector3(-0.80f, ys[1] + 0.19f, -0.205f), new Vector3(0.24f, 0.12f, 0.01f), 0f, Quaternion.Euler(0f, 4f, 0f));
                k.Box(_card, new Vector3(-0.14f, ys[1] + 0.16f, -0.02f), new Vector3(0.46f, 0.28f, 0.38f), 0.018f, Quaternion.Euler(0f, -6f, 0f));
                CellarCan(k, new Vector3(0.76f, ys[1] + 0.022f, 0f), _teal, Quaternion.Euler(0f, -12f, 0f));
                k.Box(_card, new Vector3(0.56f, ys[2] + 0.17f, 0f), new Vector3(0.60f, 0.30f, 0.40f), 0.018f, Quaternion.Euler(0f, -5f, 0f));
                k.Box(_card, new Vector3(-0.66f, ys[2] + 0.14f, 0.02f), new Vector3(0.48f, 0.24f, 0.36f), 0.016f, Quaternion.Euler(0f, 7f, 0f));
                for (int i = 0; i < 6; i++)
                {
                    float cx = -0.26f + (i % 3) * 0.15f + (i / 3) * 0.06f;
                    float cy = ys[2] + 0.022f + (i / 3) * 0.15f;
                    k.Cyl(i % 2 == 0 ? _red : _steel, new Vector3(cx, cy, -0.08f), new Vector3(cx, cy + 0.145f, -0.08f), 0.056f, -1f, 8, 0.008f);
                }
                k.Box(_card, new Vector3(-0.46f, ys[3] + 0.08f, 0f), new Vector3(0.56f, 0.12f, 0.38f), 0.014f, Quaternion.Euler(0f, 5f, 0f));
                k.Box(_cream, new Vector3(0.44f, ys[3] + 0.075f, -0.02f), new Vector3(0.44f, 0.11f, 0.34f), 0.014f, Quaternion.Euler(0f, -8f, 0f));
            }
            else
            {
                // Olive ammunition crates and metal ammo tins across all tiers
                CellarCrate(k, new Vector3(-0.62f, ys[0] + 0.022f, 0f), new Vector3(0.84f, 0.38f, 0.44f), Quaternion.Euler(0f, 3f, 0f));
                CellarCrate(k, new Vector3(0.56f, ys[0] + 0.022f, -0.02f), new Vector3(0.76f, 0.34f, 0.42f), Quaternion.Euler(0f, -5f, 0f));
                CellarCrate(k, new Vector3(-0.68f, ys[1] + 0.022f, 0.01f), new Vector3(0.72f, 0.34f, 0.42f), Quaternion.Euler(0f, -4f, 0f));
                CellarCrate(k, new Vector3(0.36f, ys[1] + 0.022f, 0f), new Vector3(0.64f, 0.30f, 0.40f), Quaternion.Euler(0f, 6f, 0f), false);
                k.Box(_dark, new Vector3(0.92f, ys[1] + 0.15f, -0.02f), new Vector3(0.28f, 0.24f, 0.36f), 0.015f, Quaternion.Euler(0f, -8f, 0f));
                CellarCrate(k, new Vector3(-0.44f, ys[2] + 0.022f, 0f), new Vector3(0.78f, 0.34f, 0.42f), Quaternion.Euler(0f, 5f, 0f));
                CellarCrate(k, new Vector3(0.58f, ys[2] + 0.022f, -0.02f), new Vector3(0.68f, 0.32f, 0.40f), Quaternion.Euler(0f, -4f, 0f));
                k.Box(_hazard, new Vector3(-0.44f, ys[2] + 0.20f, -0.215f), new Vector3(0.24f, 0.09f, 0.01f), 0f, Quaternion.Euler(0f, 5f, 0f));
                k.Box(_olive, new Vector3(-0.56f, ys[3] + 0.08f, 0f), new Vector3(0.56f, 0.12f, 0.38f), 0.014f, Quaternion.Euler(0f, -6f, 0f));
                k.Box(_olive, new Vector3(0.42f, ys[3] + 0.08f, 0f), new Vector3(0.62f, 0.12f, 0.38f), 0.014f, Quaternion.Euler(0f, 4f, 0f));
            }
        }

        private static void PipeCluster(PropKit k)
        {
            // Back mounting frame inside 2.6 x 0.6 x 2.2
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_dark, new Vector3(s * 1.12f, 0.03f, 0.12f), new Vector3(0.26f, 0.06f, 0.30f), 0.012f);
                k.Box(_dark, new Vector3(s * 1.12f, 1.08f, 0.24f), new Vector3(0.08f, 2.12f, 0.08f), 0.012f);
            }
            foreach (float ry in new[] { 0.56f, 1.32f, 1.98f })
                k.Box(_rust, new Vector3(0f, ry, 0.24f), new Vector3(2.34f, 0.065f, 0.06f), 0.01f);

            // Vertical pressure cylinder on the left with saddle feet
            Vector3 tk = new Vector3(-0.82f, 0.22f, 0.02f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_dark, new Vector3(tk.x + s * 0.13f, 0.11f, tk.z), new Vector3(0.08f, 0.22f, 0.26f), 0.012f);
            k.Cyl(_rustPaint, tk, tk + Vector3.up * 1.24f, 0.21f, -1f, 14, 0.025f);
            k.Ball(_rust, tk + Vector3.up * 1.24f, new Vector3(0.41f, 0.18f, 0.41f), 10);
            foreach (float cy in new[] { 0.48f, 1.16f })
                k.Ring(_dark, new Vector3(tk.x, cy, tk.z), Vector3.up, 0.218f, 0.018f, 14);
            k.Picture(_rustStain, new Vector3(tk.x, 0.78f, tk.z - 0.218f), 0.32f, 0.46f);

            // Main heavy rusted overhead manifold pipe
            k.Tube(_rust, 0.095f,
                new Vector3(-1.18f, 0.02f, 0.04f), new Vector3(-1.18f, 1.84f, 0.04f),
                new Vector3(1.16f, 1.84f, 0.04f), new Vector3(1.16f, 0.02f, 0.04f));
            foreach (float fx in new[] { -0.35f, 0.45f })
                k.Ring(_dark, new Vector3(fx, 1.84f, 0.04f), Vector3.right, 0.125f, 0.026f, 14);
            k.Cyl(_steel, new Vector3(-0.82f, 1.48f, 0.04f), new Vector3(-0.82f, 1.84f, 0.04f), 0.062f, -1f, 10, 0.01f);

            // Mid steel and teal pipes with T-junctions and clamps
            k.Tube(_steel, 0.066f,
                new Vector3(-0.62f, 0.96f, -0.02f), new Vector3(0.92f, 0.96f, -0.02f),
                new Vector3(0.92f, 2.14f, -0.02f));
            k.Ring(_dark, new Vector3(0.92f, 2.14f, -0.02f), Vector3.up, 0.095f, 0.022f, 12);
            k.Tube(_teal, 0.048f,
                new Vector3(-0.62f, 1.38f, 0.08f), new Vector3(0.68f, 1.38f, 0.08f),
                new Vector3(0.68f, 0.44f, -0.04f), new Vector3(1.16f, 0.44f, -0.04f));
            k.Cyl(_steel, new Vector3(0.14f, 0.02f, -0.02f), new Vector3(0.14f, 0.96f, -0.02f), 0.056f, -1f, 10, 0.01f);
            foreach (float rx in new[] { -0.26f, 0.56f })
                k.Ring(_dark, new Vector3(rx, 0.96f, -0.02f), Vector3.right, 0.086f, 0.02f, 12);

            // Prominent red handwheel valve facing -Z
            Vector3 vh = new Vector3(0.14f, 0.96f, -0.20f);
            k.Cyl(_brass, new Vector3(0.14f, 0.96f, -0.02f), vh, 0.042f, 0.032f, 10, 0.008f);
            k.Ring(_red, vh, Vector3.forward, 0.175f, 0.025f, 16);
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f + 0.35f;
                k.Cyl(_red, vh, vh + new Vector3(Mathf.Cos(a) * 0.17f, Mathf.Sin(a) * 0.17f, 0f), 0.016f, -1f, 6, 0.004f);
            }
            k.Ball(_brass, vh + Vector3.back * 0.018f, Vector3.one * 0.055f, 7);

            // Pressure gauge with _pumpDial angled slightly up toward camera
            Vector3 gp = new Vector3(-0.22f, 1.44f, -0.14f);
            k.Cyl(_brass, new Vector3(-0.22f, 1.02f, -0.02f), new Vector3(-0.22f, 1.32f, -0.10f), 0.022f, -1f, 8, 0.004f);
            k.Cyl(_brass, gp + new Vector3(0f, 0f, 0.06f), gp + new Vector3(0f, 0f, -0.04f), 0.135f, -1f, 14, 0.012f);
            k.Ring(_dark, gp + new Vector3(0f, 0f, -0.042f), Vector3.forward, 0.132f, 0.016f, 14);
            k.Picture(_pumpDial, gp + new Vector3(0f, 0f, -0.048f), 0.21f, 0.21f);

            // Secondary brass valve and floor drip puddle
            k.Cyl(_brass, new Vector3(0.68f, 0.52f, -0.04f), new Vector3(0.68f, 0.52f, -0.16f), 0.025f, -1f, 8, 0.005f);
            k.Ring(_brass, new Vector3(0.68f, 0.52f, -0.16f), Vector3.forward, 0.085f, 0.015f, 12);
            k.Picture(_wetPatch, new Vector3(0.14f, 0.012f, -0.08f), 0.86f, 0.42f, Quaternion.Euler(90f, -10f, 0f));
        }

        // ------------------------------------------------------------------ hazards & airlock

        private static void GasLeak(PropKit k)
        {
            // Upright amber chemical drum on left (footprint 1.6 x 1.0, max height 1.0)
            Vector3 d0 = new Vector3(-0.44f, 0f, 0.08f);
            k.Cyl(_amber, d0, d0 + Vector3.up * 0.90f, 0.30f, -1f, 14, 0.022f);
            foreach (float ry in new[] { 0.04f, 0.31f, 0.61f, 0.89f })
                k.Ring(ry > 0.2f && ry < 0.7f ? _dark : _rust, d0 + Vector3.up * ry, Vector3.up, 0.308f, 0.018f, 14);
            k.Cyl(_dark, d0 + new Vector3(-0.10f, 0.90f, -0.06f), d0 + new Vector3(-0.10f, 0.95f, -0.06f), 0.046f, -1f, 8, 0.008f);
            k.Cyl(_brass, d0 + new Vector3(0.11f, 0.90f, 0.08f), d0 + new Vector3(0.11f, 0.94f, 0.08f), 0.032f, -1f, 8, 0.006f);
            CellarSkull(k, d0 + new Vector3(0f, 0.46f, -0.308f), Quaternion.identity, 0.62f, _amber);

            // Tipped green drum on right leaking chemical sludge
            Matrix4x4 saved = k.Frame;
            k.Shift(new Vector3(0.26f, 0.295f, -0.02f), Quaternion.Euler(0f, -22f, 90f));
            k.Cyl(_green, new Vector3(0f, -0.42f, 0f), new Vector3(0f, 0.42f, 0f), 0.285f, -1f, 14, 0.022f);
            foreach (float ry in new[] { -0.39f, -0.14f, 0.14f, 0.39f })
                k.Ring(Mathf.Abs(ry) < 0.2f ? _dark : _rust, new Vector3(0f, ry, 0f), Vector3.up, 0.292f, 0.017f, 14);
            k.Cyl(_void, new Vector3(-0.08f, 0.415f, -0.06f), new Vector3(-0.08f, 0.435f, -0.06f), 0.058f, -1f, 8, 0.004f);
            k.Ball(_green, new Vector3(-0.12f, 0.44f, -0.06f), new Vector3(0.14f, 0.09f, 0.14f), 7);
            // Skull on upper-south flank visible from 52-deg camera
            CellarSkull(k, new Vector3(0.24f, 0f, -0.18f), Quaternion.Euler(0f, -54f, -90f), 0.56f, _green);
            k.Frame = saved;

            // Oozing green trickle and spreading toxic puddle inside [-0.78..0.78] x [-0.48..0.48]
            k.Cyl(_green, new Vector3(-0.14f, 0.20f, -0.18f), new Vector3(-0.14f, 0.02f, -0.24f), 0.048f, 0.075f, 8, 0.01f);
            k.Cyl(_green, new Vector3(-0.06f, 0.002f, -0.22f), new Vector3(-0.06f, 0.018f, -0.22f), 0.38f, 0.36f, 14, 0.006f);
            k.Cyl(_green, new Vector3(-0.34f, 0.002f, -0.26f), new Vector3(-0.34f, 0.016f, -0.26f), 0.26f, 0.24f, 12, 0.005f);
            k.Cyl(_green, new Vector3(0.26f, 0.002f, -0.28f), new Vector3(0.26f, 0.015f, -0.28f), 0.24f, 0.22f, 12, 0.005f);
            k.Cyl(_green, new Vector3(-0.08f, 0.002f, 0.08f), new Vector3(-0.08f, 0.014f, 0.08f), 0.22f, 0.20f, 10, 0.004f);
            for (int b = 0; b < 5; b++)
            {
                float bx = V(b * 7 + 1, -0.44f, 0.34f);
                float bz = V(b * 7 + 3, -0.40f, -0.10f);
                float bs = V(b * 7 + 5, 0.055f, 0.11f);
                k.Ball(_green, new Vector3(bx, 0.022f, bz), new Vector3(bs, bs * 0.65f, bs), 6);
            }
            k.Picture(_wetPatch, new Vector3(-0.04f, 0.010f, -0.18f), 1.32f, 0.72f, Quaternion.Euler(90f, 8f, 0f));
            k.Box(_woodDark, new Vector3(0.62f, 0.045f, -0.34f), new Vector3(0.22f, 0.08f, 0.10f), 0.012f, Quaternion.Euler(0f, 24f, 0f));
        }

        private static void GasSign(PropKit k)
        {
            // Portable steel frame inside 0.9 x 0.3 x 1.7
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_dark, new Vector3(s * 0.34f, 0.025f, 0f), new Vector3(0.12f, 0.05f, 0.28f), 0.012f);
                k.Cyl(_rust, new Vector3(s * 0.34f, 0.04f, 0.03f), new Vector3(s * 0.34f, 1.66f, 0.03f), 0.026f, 0.022f, 8, 0.006f);
                k.Box(_dark, new Vector3(s * 0.34f, 0.06f, 0.03f), new Vector3(0.09f, 0.04f, 0.09f), 0.008f);
            }
            k.Cyl(_rust, new Vector3(-0.34f, 0.24f, 0.03f), new Vector3(0.34f, 0.24f, 0.03f), 0.018f, -1f, 7, 0.004f);

            // Main amber sign tilted slightly toward the 52-deg camera
            Quaternion tilt = Quaternion.Euler(12f, 0f, 0f);
            Vector3 sc = new Vector3(0f, 1.24f, -0.02f);
            k.Box(_dark, sc, new Vector3(0.86f, 0.76f, 0.046f), 0.014f, tilt);
            k.Box(_amber, sc + tilt * new Vector3(0f, 0.02f, -0.008f), new Vector3(0.78f, 0.66f, 0.044f), 0.012f, tilt);
            k.Box(_hazard, sc + tilt * new Vector3(0f, -0.26f, -0.032f), new Vector3(0.76f, 0.11f, 0.012f), 0.003f, tilt);
            CellarSkull(k, sc + tilt * new Vector3(0f, 0.08f, -0.034f), tilt, 0.92f, _amber);
            // Small rusted rain lip at top (<= 1.69 <= 1.70)
            k.Box(_rust, sc + tilt * new Vector3(0f, 0.40f, -0.03f), new Vector3(0.88f, 0.026f, 0.12f), 0.006f, Quaternion.Euler(22f, 0f, 0f));

            // Lower hazard crossbar plaque
            Vector3 lc = new Vector3(0f, 0.66f, -0.01f);
            k.Box(_dark, lc, new Vector3(0.84f, 0.18f, 0.042f), 0.01f, tilt);
            k.Box(_hazard, lc + tilt * new Vector3(0f, 0f, -0.024f), new Vector3(0.78f, 0.12f, 0.012f), 0.003f, tilt);

            // Warning barrier tape tied to the posts with fluttering loose ends inside 0.9 x 0.3
            k.Box(_hazard, new Vector3(0f, 0.44f, -0.02f), new Vector3(0.72f, 0.06f, 0.014f), 0.003f, Quaternion.Euler(4f, 0f, -5f));
            for (int s = -1; s <= 1; s += 2)
            {
                k.Ring(_amber, new Vector3(s * 0.34f, 0.46f, 0.02f), Vector3.up, 0.038f, 0.014f, 10);
                k.Box(s < 0 ? _hazard : _amber, new Vector3(s * 0.39f, 0.34f, -0.05f), new Vector3(0.06f, 0.28f, 0.012f), 0.003f, Quaternion.Euler(14f, s * 18f, s * -16f));
                k.Box(s < 0 ? _amber : _hazard, new Vector3(s * 0.37f, 0.88f, -0.06f), new Vector3(0.055f, 0.24f, 0.012f), 0.003f, Quaternion.Euler(18f, s * -14f, s * -12f));
            }
        }

        private static void AirLock(PropKit k)
        {
            // Threshold sill (<= 0.04 m high) with hazard warning stripe; center opening 2.6 m wide (x in [-1.3, +1.3])
            k.Box(_dark, new Vector3(0f, 0.016f, 0f), new Vector3(3.18f, 0.032f, 0.48f), 0.008f);
            k.Box(_hazard, new Vector3(0f, 0.034f, 0f), new Vector3(2.58f, 0.008f, 0.24f), 0.002f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_tread, new Vector3(0f, 0.033f, s * 0.17f), new Vector3(2.58f, 0.006f, 0.09f), 0.002f);

            // Left & right pressurized teal bulkhead jambs (x in [-1.6..-1.3] and [+1.3..+1.6])
            for (int s = -1; s <= 1; s += 2)
            {
                float px = s * 1.45f;
                k.Box(_teal, new Vector3(px, 1.24f, 0f), new Vector3(0.28f, 2.42f, 0.46f), 0.02f);
                k.Box(_rust, new Vector3(px, 0.18f, 0f), new Vector3(0.30f, 0.30f, 0.48f), 0.015f);
                for (int f = -1; f <= 1; f += 2)
                    k.Box(_dark, new Vector3(px, 1.24f, f * 0.225f), new Vector3(0.24f, 2.38f, 0.045f), 0.01f);
                // Thick rubber airtight seal flush at x = +-1.30
                k.Box(_rubber, new Vector3(s * 1.315f, 1.06f, 0f), new Vector3(0.03f, 2.04f, 0.22f), 0.01f);
                // Corner gusset bracket at upper jamb
                k.Box(_dark, new Vector3(s * 1.35f, 2.02f, 0f), new Vector3(0.10f, 0.14f, 0.38f), 0.012f);
                // Heavy hinge barrels / dog clamps on outer face
                foreach (float hy in new[] { 0.56f, 1.26f, 1.88f })
                    k.Cyl(_steel, new Vector3(px - s * 0.04f, hy - 0.08f, -0.225f), new Vector3(px - s * 0.04f, hy + 0.08f, -0.225f), 0.025f, -1f, 8, 0.006f);
            }

            // Heavy top header lintel spanning x = -1.6..+1.6, y = 2.08..2.50
            k.Box(_teal, new Vector3(0f, 2.28f, 0f), new Vector3(3.20f, 0.40f, 0.48f), 0.022f);
            k.Box(_dark, new Vector3(0f, 2.47f, 0f), new Vector3(3.20f, 0.06f, 0.50f), 0.012f);
            k.Box(_dark, new Vector3(0f, 2.095f, 0f), new Vector3(2.64f, 0.05f, 0.46f), 0.01f);
            k.Box(_rubber, new Vector3(0f, 2.065f, 0f), new Vector3(2.60f, 0.03f, 0.22f), 0.01f);
            for (int f = -1; f <= 1; f += 2)
            {
                k.Box(_hazard, new Vector3(0f, 2.15f, f * 0.242f), new Vector3(2.54f, 0.085f, 0.014f), 0.003f);
                // Central status lamp on both -Z and +Z lintel faces
                k.Box(_dark, new Vector3(0f, 2.32f, f * 0.225f), new Vector3(0.32f, 0.16f, 0.045f), 0.012f);
                k.Ball(_bulb, new Vector3(0f, 2.32f, f * 0.232f), new Vector3(0.18f, 0.10f, 0.036f), 8);
                k.Ring(_steel, new Vector3(0f, 2.32f, f * 0.232f), Vector3.forward, 0.085f, 0.01f, 12);
            }

            // Side indicator beacons, pressure control box and conduit
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_dark, new Vector3(s * 1.45f, 2.30f, -0.20f), new Vector3(s * 1.45f, 2.30f, -0.24f), 0.065f, -1f, 10, 0.008f);
                k.Ball(_bulb, new Vector3(s * 1.45f, 2.30f, -0.235f), new Vector3(0.085f, 0.085f, 0.03f), 8);
            }
            k.Box(_dark, new Vector3(1.45f, 1.24f, -0.21f), new Vector3(0.20f, 0.34f, 0.075f), 0.012f);
            k.Picture(_pumpDial, new Vector3(1.45f, 1.30f, -0.249f), 0.12f, 0.12f);
            k.Box(_red, new Vector3(1.45f, 1.15f, -0.245f), new Vector3(0.08f, 0.05f, 0.02f), 0.005f);
            k.Cyl(_steel, new Vector3(-1.45f, 0.34f, -0.232f), new Vector3(-1.45f, 2.24f, -0.232f), 0.018f, -1f, 8, 0.004f);
        }

        private static void FanUnit(PropKit k)
        {
            // Heavy steel skid base with rubber vibration feet inside 1.6 x 0.9 x 1.5
            for (int s = -1; s <= 1; s += 2)
                k.Box(_dark, new Vector3(0f, 0.065f, s * 0.34f), new Vector3(1.54f, 0.07f, 0.14f), 0.015f);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    k.Cyl(_rubber, new Vector3(sx * 0.66f, 0f, sz * 0.34f), new Vector3(sx * 0.66f, 0.04f, sz * 0.34f), 0.065f, -1f, 8, 0.01f);
            k.Box(_hazard, new Vector3(-0.12f, 0.068f, -0.412f), new Vector3(1.10f, 0.045f, 0.012f), 0.002f);

            // Main military olive air-filter housing with side service hatch
            Vector3 body = new Vector3(-0.12f, 0.63f, 0.02f);
            k.Box(_olive, body, new Vector3(1.26f, 1.06f, 0.78f), 0.03f);
            k.Box(_rust, body + new Vector3(0f, 0.53f, 0f), new Vector3(1.28f, 0.04f, 0.80f), 0.01f);
            k.Box(_teal, body + new Vector3(-0.635f, -0.02f, 0f), new Vector3(0.035f, 0.74f, 0.58f), 0.012f);
            for (int i = -2; i <= 2; i++)
                k.Box(_dark, body + new Vector3(i * 0.24f, 0.18f, 0.395f), new Vector3(0.16f, 0.46f, 0.02f), 0.005f);
            k.Picture(_rustStain, body + new Vector3(-0.24f, 0.556f, -0.08f), 0.62f, 0.54f, Quaternion.Euler(90f, 16f, 0f));

            // Circular fan recess, pitched steel blades and wire grille on -Z face
            Vector3 fc = new Vector3(-0.14f, 0.64f, -0.37f);
            k.Cyl(_void, fc + new Vector3(0f, 0f, 0.02f), fc + new Vector3(0f, 0f, -0.01f), 0.39f, -1f, 18, 0f);
            k.Hollow(_dark, fc + new Vector3(0f, 0f, 0.01f), fc + new Vector3(0f, 0f, -0.07f), 0.44f, 0.385f, 20);
            k.Cyl(_rust, fc + new Vector3(0f, 0f, 0.01f), fc + new Vector3(0f, 0f, -0.055f), 0.095f, 0.08f, 12, 0.01f);
            for (int b = 0; b < 6; b++)
            {
                float ang = b * 60f + 15f;
                Quaternion br = Quaternion.Euler(0f, 0f, ang) * Quaternion.Euler(22f, 0f, 0f);
                Vector3 radial = Quaternion.Euler(0f, 0f, ang) * Vector3.up * 0.21f;
                k.Box(_steel, fc + radial + new Vector3(0f, 0f, -0.028f), new Vector3(0.11f, 0.29f, 0.016f), 0.005f, br);
            }
            k.Ring(_dark, fc + new Vector3(0f, 0f, -0.072f), Vector3.forward, 0.22f, 0.011f, 16);
            k.Ring(_dark, fc + new Vector3(0f, 0f, -0.072f), Vector3.forward, 0.36f, 0.012f, 18);
            for (int g = 0; g < 4; g++)
            {
                float a = g * Mathf.PI * 0.25f;
                Vector3 d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.40f;
                k.Cyl(_dark, fc - d + new Vector3(0f, 0f, -0.074f), fc + d + new Vector3(0f, 0f, -0.074f), 0.008f, -1f, 6, 0.002f);
            }

            // Upward steel exhaust duct (peaks at y = 1.49 <= 1.50)
            k.Box(_dark, new Vector3(-0.14f, 1.21f, 0.06f), new Vector3(0.54f, 0.10f, 0.54f), 0.018f);
            k.Hollow(_steel, new Vector3(-0.14f, 1.24f, 0.06f), new Vector3(-0.14f, 1.49f, 0.06f), 0.22f, 0.19f, 18);
            k.Ring(_rust, new Vector3(-0.14f, 1.47f, 0.06f), Vector3.up, 0.23f, 0.018f, 18);
            k.Cyl(_void, new Vector3(-0.14f, 1.28f, 0.06f), new Vector3(-0.14f, 1.32f, 0.06f), 0.185f, -1f, 14, 0f);

            // Electrical control box on east (+X) side with meter, buttons and conduit
            Vector3 eb = new Vector3(0.64f, 0.68f, -0.04f);
            k.Box(_dark, eb, new Vector3(0.26f, 0.58f, 0.46f), 0.02f);
            k.Box(_steel, eb + new Vector3(0f, 0.02f, -0.232f), new Vector3(0.20f, 0.48f, 0.014f), 0.006f);
            k.Picture(_pumpDial, eb + new Vector3(0f, 0.12f, -0.242f), 0.13f, 0.13f);
            k.Ball(_red, eb + new Vector3(-0.045f, -0.04f, -0.242f), Vector3.one * 0.042f, 6);
            k.Ball(_green, eb + new Vector3(0.045f, -0.04f, -0.242f), Vector3.one * 0.042f, 6);
            k.Ball(_bulb, eb + new Vector3(0f, 0.22f, -0.242f), Vector3.one * 0.044f, 6);
            k.Box(_hazard, eb + new Vector3(0f, -0.15f, -0.242f), new Vector3(0.16f, 0.06f, 0.008f), 0f);
            k.Tube(_amber, 0.016f, eb + new Vector3(0.13f, 0.06f, 0f), eb + new Vector3(0.15f, 0.06f, 0f), eb + new Vector3(0.15f, 0.16f, -0.04f));
            k.Tube(_steel, 0.018f, eb + new Vector3(0f, 0.29f, 0.06f), eb + new Vector3(0f, 0.42f, 0.06f), new Vector3(0.46f, 1.10f, 0.02f));
        }

        // ------------------------------------------------------------------ sewer

        private static void SewerCollar(PropKit k)
        {
            // Deep void opening of radius 1.0, max collar height strictly <= 0.12
            k.Cyl(_void, new Vector3(0f, 0.002f, 0f), new Vector3(0f, 0.026f, 0f), 1.00f, 1.00f, 24, 0f);
            k.Hollow(_dark, new Vector3(0f, 0.006f, 0f), new Vector3(0f, 0.072f, 0f), 1.02f, 0.96f, 24);

            // Rusted cast-iron seating collar around the 1.0 m hole
            k.Hollow(_rust, new Vector3(0f, 0.01f, 0f), new Vector3(0f, 0.105f, 0f), 1.12f, 0.995f, 24);
            k.Ring(_dark, new Vector3(0f, 0.105f, 0f), Vector3.up, 1.055f, 0.015f, 24);
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 0.25f + 0.2f;
                k.Cyl(_dark, new Vector3(Mathf.Cos(a) * 1.07f, 0.095f, Mathf.Sin(a) * 1.07f), new Vector3(Mathf.Cos(a) * 1.07f, 0.118f, Mathf.Sin(a) * 1.07f), 0.024f, -1f, 6, 0.004f);
            }
            for (int s = -1; s <= 1; s += 2)
                k.Box(_steel, new Vector3(s * 0.26f, 0.092f, 1.08f), new Vector3(0.10f, 0.052f, 0.12f), 0.01f);

            // Mortar bed and ring of 18 individual bricks around the steel collar
            k.Hollow(_wall, new Vector3(0f, 0.004f, 0f), new Vector3(0f, 0.065f, 0f), 1.38f, 1.10f, 24);
            for (int i = 0; i < 18; i++)
            {
                float deg = i * 20f;
                float rad = deg * Mathf.Deg2Rad;
                float r = 1.24f + V(i * 5 + 1, -0.015f, 0.015f);
                float h = V(i * 5 + 2, 0.088f, 0.110f);
                Quaternion rot = Quaternion.Euler(0f, -deg + V(i * 5 + 3, -3f, 3f), 0f);
                k.Box(i % 6 == 2 ? _wall : _brick, new Vector3(Mathf.Cos(rad) * r, h * 0.5f, Mathf.Sin(rad) * r), new Vector3(0.24f, h, 0.36f), 0.02f, rot);
            }

            // Subtle damp patches and cellar moss tucked against the outer bricks
            k.Picture(_wetPatch, new Vector3(-0.88f, 0.014f, -0.92f), 0.68f, 0.52f, Quaternion.Euler(90f, 34f, 0f));
            k.Picture(_wetPatch, new Vector3(0.96f, 0.014f, -0.78f), 0.62f, 0.48f, Quaternion.Euler(90f, -22f, 0f));
            k.Ball(_leafDeep, new Vector3(-1.32f, 0.045f, -0.36f), new Vector3(0.22f, 0.09f, 0.24f), 6);
            k.Ball(_leafDeep, new Vector3(1.18f, 0.045f, 0.64f), new Vector3(0.24f, 0.085f, 0.20f), 6);
        }

        private static void SewerLid(PropKit k)
        {
            // Round iron lid radius 0.95, thickness 0.10 centered at origin (y in [-0.05, +0.05])
            k.Cyl(_dark, new Vector3(0f, -0.05f, 0f), new Vector3(0f, 0.032f, 0f), 0.95f, 0.93f, 24, 0.012f);
            k.Ring(_rust, new Vector3(0f, 0.032f, 0f), Vector3.up, 0.905f, 0.018f, 24);
            k.Ring(_rust, new Vector3(0f, 0.036f, 0f), Vector3.up, 0.50f, 0.014f, 20);
            k.Cyl(_dark, new Vector3(0f, 0.028f, 0f), new Vector3(0f, 0.044f, 0f), 0.36f, 0.34f, 18, 0.008f);

            // Radial cast-iron tread ribs and outer lug studs
            for (int i = 0; i < 12; i++)
            {
                float deg = i * 30f;
                float rad = deg * Mathf.Deg2Rad;
                Quaternion rot = Quaternion.Euler(0f, -deg, 0f);
                k.Box(i % 2 == 0 ? _rust : _dark, new Vector3(Mathf.Cos(rad) * 0.70f, 0.039f, Mathf.Sin(rad) * 0.70f), new Vector3(0.34f, 0.018f, 0.042f), 0.005f, rot);

                float mid = (deg + 15f) * Mathf.Deg2Rad;
                k.Box(i % 3 == 0 ? _rustPaint : _steel, new Vector3(Mathf.Cos(mid) * 0.72f, 0.038f, Mathf.Sin(mid) * 0.72f), new Vector3(0.065f, 0.016f, 0.065f), 0.004f, Quaternion.Euler(0f, -deg - 15f, 0f));
                k.Box(_rust, new Vector3(Mathf.Cos(mid) * 0.43f, 0.038f, Mathf.Sin(mid) * 0.43f), new Vector3(0.08f, 0.015f, 0.036f), 0.004f, Quaternion.Euler(0f, -deg - 15f, 0f));
            }

            // Twin recessed pry-bar lifting slots with steel pins
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_void, new Vector3(s * 0.72f, 0.036f, 0f), new Vector3(0.09f, 0.02f, 0.18f), 0.004f);
                k.Cyl(_steel, new Vector3(s * 0.72f, 0.041f, -0.075f), new Vector3(s * 0.72f, 0.041f, 0.075f), 0.011f, -1f, 6, 0.003f);
            }

            // Cat paw stencil lying face-up on the center medallion
            k.Picture(_stencilPaw, new Vector3(0f, 0.048f, 0f), 0.56f, 0.56f, Quaternion.Euler(90f, 0f, 0f));
            k.Picture(_rustStain, new Vector3(-0.36f, 0.046f, 0.24f), 0.58f, 0.52f, Quaternion.Euler(90f, 28f, 0f));
        }

        private static void SewerScenery(PropKit k)
        {
            // Strictly inside x [-3.1, 3.1], z [3.9, 4.9], y [0, 2.4]
            // Deep dark sewer tunnel void backing and concrete headwall cap
            k.Box(_void, new Vector3(0f, 1.08f, 4.82f), new Vector3(2.48f, 2.12f, 0.12f), 0f);
            k.Box(_wall, new Vector3(0f, 2.32f, 4.44f), new Vector3(6.16f, 0.16f, 0.86f), 0.025f);
            k.Box(_dark, new Vector3(0f, 2.22f, 4.42f), new Vector3(6.14f, 0.055f, 0.88f), 0.01f);

            // Flanking brick headwalls and arch piers
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_brick, new Vector3(s * 2.12f, 1.12f, 4.46f), new Vector3(1.94f, 2.22f, 0.78f), 0.025f);
                k.Box(_wall, new Vector3(s * 2.12f, 0.15f, 4.42f), new Vector3(1.96f, 0.30f, 0.84f), 0.02f);
                k.Box(_brick, new Vector3(s * 1.24f, 0.54f, 4.38f), new Vector3(0.32f, 1.08f, 0.76f), 0.02f);
                k.Box(_dark, new Vector3(s * 1.24f, 1.08f, 4.34f), new Vector3(0.38f, 0.08f, 0.82f), 0.012f);
            }

            // Semicircular brick arch voussoirs (apex at y = 2.37 <= 2.40, front z = 3.96 >= 3.90)
            for (int i = 0; i < 11; i++)
            {
                float deg = 12f + i * 15.6f;
                float rad = deg * Mathf.Deg2Rad;
                float r = 1.20f;
                float ax = Mathf.Cos(rad) * r;
                float ay = 1.02f + Mathf.Sin(rad) * r;
                Material vm = i == 5 ? _wall : (i % 3 == 0 ? _rustPaint : _brick);
                float d = i == 5 ? 0.72f : 0.66f;
                k.Box(vm, new Vector3(ax, ay, 4.32f), new Vector3(0.30f, 0.28f, d), 0.022f, Quaternion.Euler(0f, 0f, deg - 90f));
            }
            // Partial rusted iron tunnel grate bars (one bent open in center)
            for (int b = -3; b <= 3; b++)
            {
                float bx = b * 0.30f;
                float topY = 1.02f + Mathf.Sqrt(Mathf.Max(0.04f, 1.06f * 1.06f - bx * bx));
                if (b == 0)
                    k.Cyl(_rust, new Vector3(0f, topY, 4.54f), new Vector3(0.14f, 1.18f, 4.32f), 0.024f, -1f, 7, 0.005f);
                else
                    k.Cyl(_rust, new Vector3(bx, 0.06f, 4.54f), new Vector3(bx, topY, 4.54f), 0.024f, -1f, 7, 0.005f);
            }
            k.Cyl(_dark, new Vector3(-1.04f, 0.96f, 4.54f), new Vector3(1.04f, 0.96f, 4.54f), 0.022f, -1f, 7, 0.005f);

            // Flowing water channel with pond surface and foam highlights
            for (int s = -1; s <= 1; s += 2)
                k.Box(_wall, new Vector3(s * 1.02f, 0.06f, 4.39f), new Vector3(0.18f, 0.12f, 0.94f), 0.015f);
            k.Box(_pond, new Vector3(0f, 0.024f, 4.39f), new Vector3(1.88f, 0.048f, 0.94f), 0.006f);
            for (int f = 0; f < 3; f++)
                k.Box(_ice, new Vector3(-0.36f + f * 0.36f, 0.050f, 4.08f + (f % 2) * 0.26f), new Vector3(0.14f, 0.008f, 0.28f), 0.003f);
            k.Picture(_wetPatch, new Vector3(0f, 0.052f, 4.18f), 1.60f, 0.46f, Quaternion.Euler(90f, 6f, 0f));

            // Big outfall drain pipe on left wall pouring water + horizontal pipe on right
            Vector3 lp = new Vector3(-2.18f, 1.24f, 4.22f);
            k.Hollow(_rust, lp + new Vector3(0f, 0f, 0.24f), lp + new Vector3(0f, 0f, -0.26f), 0.25f, 0.20f, 16);
            k.Cyl(_void, lp + new Vector3(0f, 0f, 0.18f), lp + new Vector3(0f, 0f, -0.06f), 0.195f, -1f, 12, 0f);
            k.Ring(_dark, lp + new Vector3(0f, 0f, -0.22f), Vector3.forward, 0.265f, 0.026f, 16);
            k.Cyl(_pond, new Vector3(-2.18f, 1.06f, 3.98f), new Vector3(-2.18f, 0.04f, 3.96f), 0.045f, 0.065f, 8, 0.008f);
            k.Cyl(_pond, new Vector3(-2.18f, 0.01f, 3.98f), new Vector3(-2.18f, 0.026f, 3.98f), 0.32f, 0.30f, 12, 0.005f);

            k.Cyl(_steel, new Vector3(1.52f, 1.82f, 4.02f), new Vector3(3.04f, 1.82f, 4.02f), 0.075f, -1f, 10, 0.01f);
            foreach (float rx in new[] { 1.82f, 2.72f })
                k.Ring(_dark, new Vector3(rx, 1.82f, 4.02f), Vector3.right, 0.095f, 0.018f, 12);
            k.Ring(_red, new Vector3(2.26f, 1.82f, 3.93f), Vector3.forward, 0.11f, 0.018f, 12);

            // Green graphic arrow sign on right wall pointing left toward tunnel (no text)
            Vector3 sg = new Vector3(2.18f, 1.14f, 4.04f);
            k.Box(_dark, sg, new Vector3(0.96f, 0.56f, 0.05f), 0.012f);
            k.Box(_green, sg + new Vector3(0f, 0f, -0.012f), new Vector3(0.88f, 0.48f, 0.04f), 0.01f);
            k.Box(_cream, sg + new Vector3(0.10f, 0f, -0.036f), new Vector3(0.38f, 0.10f, 0.014f), 0.004f);
            k.Box(_cream, sg + new Vector3(-0.14f, 0.075f, -0.036f), new Vector3(0.22f, 0.075f, 0.014f), 0.004f, Quaternion.Euler(0f, 0f, 42f));
            k.Box(_cream, sg + new Vector3(-0.14f, -0.075f, -0.036f), new Vector3(0.22f, 0.075f, 0.014f), 0.004f, Quaternion.Euler(0f, 0f, -42f));

            // Overhead caged lamp, rust stains and damp moss
            k.Box(_dark, new Vector3(-2.18f, 1.98f, 4.04f), new Vector3(0.22f, 0.18f, 0.08f), 0.015f);
            k.Ball(_bulb, new Vector3(-2.18f, 1.98f, 3.98f), new Vector3(0.13f, 0.11f, 0.08f), 8);
            k.Ball(_leafDeep, new Vector3(-1.42f, 0.34f, 3.98f), new Vector3(0.34f, 0.16f, 0.14f), 6);
            k.Ball(_leafDeep, new Vector3(1.48f, 0.32f, 3.98f), new Vector3(0.30f, 0.14f, 0.12f), 6);
            k.Picture(_rustStain, new Vector3(-2.18f, 0.72f, 4.05f), 0.85f, 0.85f);
        }

        // ------------------------------------------------------------------ hidden trader

        private static void TraderStall(PropKit k)
        {
            // Counter built of ammo crates + wood planks inside 3.6 x 1.4 x 2.0 (keeps (0,0,1.3) behind clear)
            CellarCrate(k, new Vector3(-1.16f, 0f, -0.14f), new Vector3(1.04f, 0.78f, 0.82f), Quaternion.identity);
            CellarCrate(k, new Vector3(0f, 0f, -0.12f), new Vector3(1.06f, 0.78f, 0.82f), Quaternion.identity, false);
            CellarCrate(k, new Vector3(1.16f, 0f, -0.14f), new Vector3(1.04f, 0.78f, 0.82f), Quaternion.identity);
            k.Picture(_stencilPaw, new Vector3(-1.16f, 0.38f, -0.562f), 0.34f, 0.34f);

            // Plank tabletop and draped _fabricRust counter cloth with stitch patch
            for (int i = 0; i < 3; i++)
                k.Box(i == 1 ? _woodFloor : _woodLight, new Vector3(0f, 0.812f, -0.44f + i * 0.31f), new Vector3(3.48f, 0.056f, 0.28f), 0.012f);
            k.Box(_fabricRust, new Vector3(-0.22f, 0.855f, -0.14f), new Vector3(1.76f, 0.032f, 0.96f), 0.014f);
            k.Box(_fabricRust, new Vector3(-0.22f, 0.56f, -0.60f), new Vector3(1.70f, 0.58f, 0.042f), 0.018f, Quaternion.Euler(-4f, 0f, 0f));
            k.Box(_fabricCream, new Vector3(-0.68f, 0.52f, -0.625f), new Vector3(0.32f, 0.24f, 0.016f), 0.006f, Quaternion.Euler(-4f, 0f, 8f));

            // Back canopy poles and patched _fabricSage tarp (z <= 0.66, y <= 1.98)
            for (int s = -1; s <= 1; s += 2)
            {
                float px = s * 1.66f;
                k.Cyl(_woodDark, new Vector3(px, 0f, 0.56f), new Vector3(px, 1.92f, 0.56f), 0.048f, 0.040f, 8, 0.01f);
                k.Cyl(_woodLight, new Vector3(px, 1.88f, 0.58f), new Vector3(px, 1.96f, -0.36f), 0.032f, 0.028f, 8, 0.008f);
                k.Cyl(_woodDark, new Vector3(px, 1.32f, 0.56f), new Vector3(px, 1.92f, 0.02f), 0.024f, -1f, 6, 0.005f);
            }
            k.Cyl(_woodDark, new Vector3(-1.74f, 1.96f, -0.34f), new Vector3(1.74f, 1.96f, -0.34f), 0.030f, -1f, 8, 0.008f);
            k.Cyl(_woodDark, new Vector3(-1.74f, 1.88f, 0.58f), new Vector3(1.74f, 1.88f, 0.58f), 0.034f, -1f, 8, 0.008f);

            Quaternion tarpRot = Quaternion.Euler(5f, 0f, 0f);
            k.Box(_fabricSage, new Vector3(0f, 1.93f, 0.14f), new Vector3(3.46f, 0.042f, 0.96f), 0.018f, tarpRot);
            k.Box(_sack, new Vector3(-0.78f, 1.958f, 0.22f), new Vector3(0.68f, 0.02f, 0.46f), 0.008f, tarpRot * Quaternion.Euler(0f, 7f, 0f));
            k.Box(_fabricCream, new Vector3(0.84f, 1.956f, 0.08f), new Vector3(0.56f, 0.02f, 0.42f), 0.008f, tarpRot * Quaternion.Euler(0f, -9f, 0f));
            k.Box(_fabricSage, new Vector3(0f, 1.84f, -0.36f), new Vector3(3.42f, 0.16f, 0.032f), 0.012f, Quaternion.Euler(-12f, 0f, 0f));

            // Hanging warm _bulb lantern on front-left arm
            Vector3 ln = new Vector3(-1.42f, 1.50f, -0.34f);
            k.Cyl(_dark, ln + Vector3.up * 0.14f, ln + Vector3.up * 0.46f, 0.012f, -1f, 6, 0.003f);
            k.Cyl(_rust, ln + Vector3.up * 0.08f, ln + Vector3.up * 0.16f, 0.125f, 0.04f, 10, 0.008f);
            k.Ball(_bulb, ln, new Vector3(0.115f, 0.15f, 0.115f), 8);
            k.Cyl(_dark, ln + Vector3.down * 0.13f, ln + Vector3.down * 0.07f, 0.105f, 0.082f, 10, 0.008f);
            k.Ring(_steel, ln, Vector3.up, 0.088f, 0.01f, 12);

            // Display 1: medicine boxes with red cross & bottle (left)
            Vector3 md = new Vector3(-1.14f, 0.855f, -0.18f);
            Quaternion mRot = Quaternion.Euler(0f, 10f, 0f);
            k.Box(_cream, md + new Vector3(0f, 0.09f, 0f), new Vector3(0.42f, 0.18f, 0.30f), 0.018f, mRot);
            k.Box(_red, md + new Vector3(0f, 0.185f, 0f), new Vector3(0.16f, 0.012f, 0.055f), 0.003f, mRot);
            k.Box(_red, md + new Vector3(0f, 0.185f, 0f), new Vector3(0.055f, 0.012f, 0.16f), 0.003f, mRot);
            k.Box(_red, md + mRot * new Vector3(0f, 0.09f, -0.154f), new Vector3(0.11f, 0.036f, 0.01f), 0.002f, mRot);
            k.Box(_red, md + mRot * new Vector3(0f, 0.09f, -0.154f), new Vector3(0.036f, 0.11f, 0.01f), 0.002f, mRot);
            k.Cyl(_green, md + new Vector3(0.30f, 0f, -0.06f), md + new Vector3(0.30f, 0.16f, -0.06f), 0.042f, 0.028f, 8, 0.008f);

            // Display 2: brass ammo belt strip (center-left)
            Vector3 ab = new Vector3(-0.38f, 0.88f, -0.26f);
            k.Box(_dark, ab, new Vector3(0.56f, 0.024f, 0.12f), 0.008f, Quaternion.Euler(0f, -8f, 0f));
            for (int c = 0; c < 7; c++)
            {
                float cx = -0.60f + c * 0.072f;
                float cz = -0.26f + (c - 3) * 0.01f;
                k.Cyl(_brass, new Vector3(cx, 0.90f, cz + 0.06f), new Vector3(cx, 0.90f, cz - 0.07f), 0.018f, 0.012f, 7, 0.004f);
            }

            // Display 3: stylized rubber gas mask with goggles & filter snout (center)
            Vector3 gm = new Vector3(0.24f, 0.95f, -0.14f);
            k.Ball(_rubber, gm, new Vector3(0.24f, 0.18f, 0.28f), 10);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Ring(_steel, gm + new Vector3(s * 0.065f, 0.065f, -0.04f), new Vector3(0f, 0.7f, -0.7f).normalized, 0.052f, 0.012f, 12);
                k.Cyl(_carGlass, gm + new Vector3(s * 0.065f, 0.055f, -0.03f), gm + new Vector3(s * 0.065f, 0.075f, -0.05f), 0.044f, -1f, 10, 0.004f);
            }
            k.Cyl(_olive, gm + new Vector3(0f, -0.01f, -0.10f), gm + new Vector3(0f, -0.04f, -0.24f), 0.068f, 0.074f, 10, 0.01f);
            k.Ring(_dark, gm + new Vector3(0f, -0.04f, -0.23f), Vector3.forward, 0.072f, 0.012f, 10);

            // Display 4: brass cashbox (right-center) and burlap sacks (right)
            Vector3 cb = new Vector3(0.80f, 0.93f, -0.14f);
            Quaternion cRot = Quaternion.Euler(0f, -12f, 0f);
            k.Box(_brass, cb, new Vector3(0.36f, 0.16f, 0.26f), 0.018f, cRot);
            k.Box(_dark, cb + cRot * new Vector3(0f, 0.03f, -0.132f), new Vector3(0.08f, 0.06f, 0.018f), 0.005f, cRot);
            k.Box(_dark, cb + new Vector3(0f, 0.082f, 0f), new Vector3(0.37f, 0.014f, 0.05f), 0.004f, cRot);

            k.Box(_sack, new Vector3(1.34f, 1.03f, -0.04f), new Vector3(0.42f, 0.36f, 0.36f), 0.11f, Quaternion.Euler(6f, 14f, -5f));
            k.Ring(_dark, new Vector3(1.32f, 1.20f, -0.04f), Vector3.up, 0.085f, 0.015f, 10);
            k.Box(_sack, new Vector3(1.42f, 0.25f, -0.46f), new Vector3(0.46f, 0.46f, 0.36f), 0.12f, Quaternion.Euler(-10f, -14f, 6f));
        }

        private static void TraderNook(PropKit k)
        {
            // Woven floor mat grounding the living nook inside 3.0 x 1.4 x 0.9
            k.Box(_sack, new Vector3(0f, 0.011f, 0f), new Vector3(2.88f, 0.022f, 1.32f), 0.008f);

            // Low slatted pallet base + plump _fabricBlue mattress, blanket and pillow (left)
            for (int i = 0; i < 4; i++)
                k.Box(_woodDark, new Vector3(-1.26f + i * 0.48f, 0.038f, 0.06f), new Vector3(0.14f, 0.036f, 0.96f), 0.008f);
            k.Box(_fabricBlue, new Vector3(-0.54f, 0.13f, 0.06f), new Vector3(1.72f, 0.15f, 1.00f), 0.06f, Quaternion.Euler(0f, 2f, 0f));
            k.Box(_fabricRust, new Vector3(-0.16f, 0.22f, 0.04f), new Vector3(0.92f, 0.095f, 1.02f), 0.04f, Quaternion.Euler(0f, -3f, 0f));
            k.Box(_fabricCream, new Vector3(-1.14f, 0.245f, 0.08f), new Vector3(0.38f, 0.125f, 0.62f), 0.055f, Quaternion.Euler(0f, 9f, 5f));

            // Big expedition backpack leaning upright at back-right (peak y = 0.86 <= 0.90)
            Vector3 bp = new Vector3(0.94f, 0.34f, 0.28f);
            Quaternion bRot = Quaternion.Euler(-10f, -14f, 0f);
            k.Box(_fabricSage, bp, new Vector3(0.56f, 0.62f, 0.34f), 0.10f, bRot);
            k.Box(_olive, bp + bRot * new Vector3(0f, 0.28f, -0.02f), new Vector3(0.58f, 0.16f, 0.36f), 0.06f, bRot);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_sack, bp + bRot * new Vector3(s * 0.32f, -0.06f, 0f), new Vector3(0.14f, 0.34f, 0.22f), 0.045f, bRot);
                k.Box(_woodDark, bp + bRot * new Vector3(s * 0.14f, 0.06f, -0.175f), new Vector3(0.055f, 0.44f, 0.022f), 0.006f, bRot);
                k.Box(_brass, bp + bRot * new Vector3(s * 0.14f, 0.04f, -0.188f), new Vector3(0.068f, 0.055f, 0.018f), 0.005f, bRot);
            }
            // Bedroll strapped on top of pack and hanging tin mug
            k.Cyl(_fabricRust, bp + bRot * new Vector3(-0.30f, 0.41f, 0.02f), bp + bRot * new Vector3(0.30f, 0.41f, 0.02f), 0.105f, -1f, 10, 0.022f);
            k.Cyl(_steel, bp + bRot * new Vector3(-0.36f, -0.12f, -0.12f), bp + bRot * new Vector3(-0.36f, -0.01f, -0.12f), 0.045f, -1f, 8, 0.008f);

            // Low crate side-table (front-right) holding kettle and stack of books
            Vector3 tb = new Vector3(0.92f, 0.022f, -0.34f);
            k.Box(_woodDark, tb + new Vector3(0f, 0.15f, 0f), new Vector3(0.84f, 0.30f, 0.56f), 0.02f);
            k.Box(_woodLight, tb + new Vector3(0f, 0.315f, 0f), new Vector3(0.88f, 0.036f, 0.60f), 0.012f);

            // Steel kettle with spout, lid and arched handle
            Vector3 kt = tb + new Vector3(-0.20f, 0.42f, -0.02f);
            k.Ball(_steel, kt, new Vector3(0.24f, 0.18f, 0.24f), 10);
            k.Cyl(_rustPaint, kt + Vector3.up * 0.075f, kt + Vector3.up * 0.115f, 0.075f, 0.055f, 10, 0.008f);
            k.Ball(_brass, kt + Vector3.up * 0.13f, Vector3.one * 0.042f, 6);
            k.Ring(_dark, kt + Vector3.up * 0.07f, Vector3.forward, 0.115f, 0.013f, 14);
            k.Tube(_steel, 0.018f, kt + new Vector3(-0.10f, -0.02f, -0.02f), kt + new Vector3(-0.18f, 0.05f, -0.04f), kt + new Vector3(-0.21f, 0.11f, -0.05f));

            // Stack of books with visible paper pages and a small glowing candle
            Material[] covers = { _teal, _red, _amber, _woodDark };
            for (int b = 0; b < 4; b++)
            {
                float by = tb.y + 0.355f + b * 0.054f;
                float bw = 0.30f - b * 0.022f, bd = 0.22f - b * 0.014f;
                Quaternion br = Quaternion.Euler(0f, V(b * 7 + 2, -16f, 16f), 0f);
                Vector3 bc = new Vector3(tb.x + 0.20f + V(b * 7 + 4, -0.02f, 0.02f), by, tb.z - 0.02f);
                k.Box(covers[b], bc, new Vector3(bw, 0.048f, bd), 0.008f, br);
                k.Box(_paper, bc + br * new Vector3(0.012f, 0f, -0.008f), new Vector3(bw - 0.015f, 0.032f, bd - 0.015f), 0.003f, br);
            }
            k.Cyl(_cream, tb + new Vector3(0.02f, 0.333f, -0.20f), tb + new Vector3(0.02f, 0.44f, -0.20f), 0.024f, -1f, 8, 0.005f);
            k.Ball(_bulb, tb + new Vector3(0.02f, 0.47f, -0.20f), new Vector3(0.036f, 0.055f, 0.036f), 6);

            // Cat fish bowl on the floor front-center with two fish and a spare fishbone
            Vector3 fb = new Vector3(0.16f, 0.022f, -0.44f);
            k.Hollow(_cream, fb, fb + Vector3.up * 0.10f, 0.16f, 0.125f, 14);
            k.Cyl(_pond, fb + Vector3.up * 0.01f, fb + Vector3.up * 0.06f, 0.13f, -1f, 12, 0f);
            k.Ring(_red, fb + Vector3.up * 0.085f, Vector3.up, 0.162f, 0.012f, 14);
            CellarFish(k, fb + new Vector3(-0.03f, 0.095f, -0.01f), 0.22f, Quaternion.Euler(14f, 24f, 12f), _steel);
            CellarFish(k, fb + new Vector3(0.05f, 0.085f, 0.02f), 0.20f, Quaternion.Euler(-10f, -38f, -14f), _ice);
            k.Cyl(_paper, fb + new Vector3(-0.28f, 0.012f, -0.04f), fb + new Vector3(-0.16f, 0.012f, 0.02f), 0.008f, -1f, 5, 0.002f);
            for (int r = -1; r <= 1; r++)
                k.Cyl(_paper, fb + new Vector3(-0.22f + r * 0.03f, 0.012f, -0.04f), fb + new Vector3(-0.22f + r * 0.03f, 0.012f, 0.02f), 0.006f, -1f, 5, 0.001f);
        }
    }
}
#endif
