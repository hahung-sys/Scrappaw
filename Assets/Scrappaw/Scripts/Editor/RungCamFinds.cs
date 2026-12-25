#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ forest finds

        private static void DeadTree(PropKit k)
        {
            // Curved dead trunk inside 0.9 x 0.9 base footprint, reaching broken crown below y = 4.6
            Vector3[] spine =
            {
                new Vector3(0f, 0f, 0f),
                new Vector3(0.05f, 0.95f, -0.04f),
                new Vector3(-0.04f, 1.95f, 0.05f),
                new Vector3(0.05f, 2.95f, -0.02f),
                new Vector3(-0.02f, 3.85f, 0.06f),
                new Vector3(0.05f, 4.42f, 0.05f)
            };
            float[] rad = { 0.28f, 0.23f, 0.19f, 0.16f, 0.125f, 0.082f };
            for (int i = 0; i < spine.Length - 1; i++)
                k.Cyl(_bark, spine[i], spine[i + 1], rad[i], rad[i + 1], 10, 0.015f);
            k.Cyl(_woodLight, spine[5] + Vector3.down * 0.03f, spine[5] + new Vector3(0.02f, 0.12f, 0.01f), 0.072f, 0.018f, 7, 0.005f);

            Vector3 TrunkAt(float y)
            {
                for (int i = 0; i < spine.Length - 1; i++)
                    if (y <= spine[i + 1].y || i == spine.Length - 2)
                        return Vector3.Lerp(spine[i], spine[i + 1], Mathf.InverseLerp(spine[i].y, spine[i + 1].y, y));
                return spine[spine.Length - 1];
            }

            // Exposed roots, base stones, moss and tufts strictly within 0.9 x 0.9
            for (int i = 0; i < 5; i++)
            {
                float a = i * 72f + V(i * 7 + 1, -12f, 12f);
                Vector3 d = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), 0f, Mathf.Sin(a * Mathf.Deg2Rad));
                Vector3 knee = d * 0.25f + Vector3.up * V(i * 7 + 2, 0.14f, 0.22f);
                k.Cyl(_bark, d * 0.12f + Vector3.up * 0.44f, knee, 0.085f, 0.062f, 7, 0.012f);
                k.Cyl(_bark, knee, d * 0.40f + Vector3.up * 0.03f, 0.062f, 0.032f, 7, 0.008f);
                if (i % 2 == 0)
                    k.Lump(_leafDeep, d * 0.28f + Vector3.up * 0.11f, new Vector3(0.18f, 0.09f, 0.16f), i + 3f, 0.2f, 7);
                Tuft(k, d * 0.36f, i * 13 + 5, V(i * 13 + 6, 0.16f, 0.26f), 0.22f);
            }
            k.Lump(_rock, new Vector3(-0.30f, 0.06f, -0.26f), new Vector3(0.18f, 0.12f, 0.16f), 11f, 0.22f, 7);
            k.Lump(_rock, new Vector3(0.28f, 0.05f, -0.24f), new Vector3(0.15f, 0.10f, 0.14f), 17f, 0.22f, 7);
            k.Picture(_leaves, new Vector3(0.05f, 0.012f, -0.10f), 0.72f, 0.72f, Quaternion.Euler(90f, 28f, 0f));

            // Tree hollow facing -Z and peeling bark strips showing pale deadwood
            Vector3 hol = TrunkAt(1.48f) + new Vector3(-0.02f, 0f, -0.15f);
            k.Ball(_void, hol, new Vector3(0.19f, 0.30f, 0.14f), 9);
            k.Ring(_bark, hol + new Vector3(0f, 0f, -0.02f), Vector3.forward, 0.125f, 0.034f, 12);
            k.Lump(_leaf, hol + new Vector3(-0.10f, -0.16f, -0.04f), new Vector3(0.14f, 0.08f, 0.10f), 21f, 0.18f, 6);
            for (int i = 0; i < 6; i++)
            {
                float y = 0.75f + i * 0.56f;
                float a = (i * 115f + 30f) * Mathf.Deg2Rad;
                Vector3 c = TrunkAt(y);
                float r = Mathf.Lerp(0.23f, 0.13f, y / 4.4f);
                Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Quaternion rot = Quaternion.Euler(V(i * 9 + 1, -14f, 14f), -a * Mathf.Rad2Deg + 90f, V(i * 9 + 2, -16f, 16f));
                k.Box(_woodLight, c + d * (r - 0.01f), new Vector3(0.09f, 0.34f, 0.03f), 0.008f, rot);
                k.Box(i % 2 == 0 ? _bark : _woodDark, c + d * (r + 0.025f), new Vector3(0.10f, 0.38f, 0.028f), 0.008f, rot * Quaternion.Euler(14f, 0f, 0f));
            }

            // Exactly 6 nearly-horizontal branches; top surface at each perch point matches its exact y
            Vector3[] perches =
            {
                new Vector3(-1.5f, 3.0f, -0.5f),
                new Vector3( 1.4f, 3.3f, -0.4f),
                new Vector3(-0.9f, 3.9f,  0.5f),
                new Vector3( 1.0f, 4.2f,  0.4f),
                new Vector3( 0.2f, 3.5f, -1.3f),
                new Vector3(-0.3f, 4.6f, -0.2f)
            };
            for (int i = 0; i < perches.Length; i++)
            {
                Vector3 p = perches[i];
                float rTip = 0.052f;
                Vector3 root = TrunkAt(Mathf.Min(4.36f, p.y - 0.15f));
                Vector3 delta = new Vector3(p.x - root.x, 0f, p.z - root.z);
                Vector3 dir = delta.normalized;
                Vector3 side = new Vector3(-dir.z, 0f, dir.x);
                Vector3 elbow = new Vector3(Mathf.Lerp(root.x, p.x, 0.52f), p.y - rTip, Mathf.Lerp(root.z, p.z, 0.52f)) + side * V(i * 17 + 3, -0.06f, 0.06f);
                Vector3 tip = new Vector3(p.x, p.y - rTip, p.z);
                Vector3 stub = tip + dir * 0.08f + Vector3.down * 0.015f;

                k.Cyl(_bark, root, elbow, 0.086f - i * 0.004f, 0.060f, 8, 0.012f);
                k.Ball(_bark, elbow, Vector3.one * 0.125f, 7);
                k.Cyl(_bark, elbow, tip, rTip, rTip, 8, 0.008f);
                k.Cyl(_woodLight, tip - dir * 0.01f, stub, rTip * 0.90f, 0.016f, 7, 0.004f);
                if (i < 4)
                    k.Lump(_leaf, Vector3.Lerp(root, elbow, 0.45f) + Vector3.up * 0.055f, new Vector3(0.14f, 0.05f, 0.12f), i * 5f + 2f, 0.18f, 6);
            }
        }

        private static void CrowBody(PropKit k)
        {
            // Feet and legs grounded at y = 0, facing -Z (total length 0.55, height 0.42, no wings)
            for (int s = -1; s <= 1; s += 2)
            {
                float fx = s * 0.062f;
                Vector3 ankle = new Vector3(fx, 0.014f, 0.015f);
                Vector3 knee = new Vector3(fx, 0.135f, 0.038f);
                k.Cyl(_dark, ankle, knee, 0.013f, 0.015f, 7, 0.003f);
                k.Ball(_dark, ankle, Vector3.one * 0.030f, 6);
                k.Cyl(_black, knee, new Vector3(fx * 0.9f, 0.185f, 0.025f), 0.028f, 0.038f, 7, 0.006f);
                for (int t = -1; t <= 1; t++)
                    k.Cyl(_dark, ankle, new Vector3(fx + t * 0.028f, 0.010f, -0.052f + Mathf.Abs(t) * 0.012f), 0.010f, 0.007f, 6, 0.002f);
                k.Cyl(_dark, ankle, new Vector3(fx, 0.010f, 0.068f), 0.010f, 0.007f, 6, 0.002f);
            }

            // Plump toy-like torso, chest puff and ruffled neck
            k.Ball(_black, new Vector3(0f, 0.21f, 0.028f), new Vector3(0.21f, 0.185f, 0.265f), 12);
            k.Ball(_black, new Vector3(0f, 0.225f, -0.052f), new Vector3(0.185f, 0.165f, 0.185f), 10);
            k.Ball(_dark, new Vector3(0f, 0.262f, 0.022f), new Vector3(0.195f, 0.135f, 0.215f), 10);
            k.Cyl(_black, new Vector3(0f, 0.265f, -0.042f), new Vector3(0f, 0.320f, -0.092f), 0.082f, 0.070f, 10, 0.012f);
            for (int i = -1; i <= 1; i++)
                k.Box(_dark, new Vector3(i * 0.042f, 0.258f, -0.125f), new Vector3(0.042f, 0.058f, 0.026f), 0.010f, Quaternion.Euler(22f, i * -18f, 0f));

            // Big toy-like head (crown right at y = 0.42), stout beak (tip at z = -0.275) and brass eyes
            k.Ball(_black, new Vector3(0f, 0.345f, -0.105f), new Vector3(0.164f, 0.150f, 0.168f), 12);
            k.Box(_black, new Vector3(0f, 0.402f, -0.052f), new Vector3(0.048f, 0.032f, 0.072f), 0.010f, Quaternion.Euler(18f, 0f, 0f));
            k.Box(_dark, new Vector3(0f, 0.365f, -0.172f), new Vector3(0.058f, 0.032f, 0.036f), 0.010f);
            k.Cyl(_dark, new Vector3(0f, 0.346f, -0.168f), new Vector3(0f, 0.326f, -0.275f), 0.036f, 0.009f, 8, 0.005f);
            k.Cyl(_dark, new Vector3(0f, 0.320f, -0.168f), new Vector3(0f, 0.314f, -0.255f), 0.026f, 0.008f, 8, 0.004f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Ball(_dark, new Vector3(s * 0.068f, 0.362f, -0.138f), new Vector3(0.044f, 0.046f, 0.046f), 8);
                k.Ball(_brass, new Vector3(s * 0.074f, 0.362f, -0.144f), new Vector3(0.034f, 0.036f, 0.036f), 8);
                k.Ball(_void, new Vector3(s * 0.084f, 0.362f, -0.153f), Vector3.one * 0.018f, 6);
            }

            // Fanned tail extending toward +Z (rear tip at z = +0.275)
            k.Ball(_black, new Vector3(0f, 0.185f, 0.132f), new Vector3(0.132f, 0.095f, 0.115f), 8);
            for (int i = -2; i <= 2; i++)
            {
                float yaw = i * 13f;
                Quaternion rot = Quaternion.Euler(14f, yaw, i * -4f);
                Vector3 tailPos = new Vector3(i * 0.028f, 0.170f - Mathf.Abs(i) * 0.006f, 0.205f - Mathf.Abs(i) * 0.008f);
                k.Box(i % 2 == 0 ? _black : _dark, tailPos, new Vector3(0.048f, 0.016f, 0.140f), 0.006f, rot);
            }
        }

        private static void CrowWing(PropKit k)
        {
            // Origin at shoulder joint (0,0,0), span +X = 0.55, chord along Z = 0.30 (-0.13 .. +0.17)
            k.Ball(_black, new Vector3(0.032f, 0f, -0.010f), new Vector3(0.088f, 0.052f, 0.112f), 8);
            k.Cyl(_black, new Vector3(0f, 0f, -0.058f), new Vector3(0.22f, 0.014f, -0.096f), 0.025f, 0.020f, 8, 0.006f);
            k.Cyl(_black, new Vector3(0.22f, 0.014f, -0.096f), new Vector3(0.41f, 0.008f, -0.055f), 0.020f, 0.012f, 8, 0.005f);
            k.Box(_dark, new Vector3(0.24f, 0.022f, -0.108f), new Vector3(0.095f, 0.014f, 0.038f), 0.005f, Quaternion.Euler(0f, 14f, 4f));

            // Inner wing web and layered upper covert feathers
            k.Box(_black, new Vector3(0.11f, 0.006f, -0.005f), new Vector3(0.19f, 0.026f, 0.135f), 0.010f, Quaternion.Euler(3f, 6f, 3f));
            k.Box(_black, new Vector3(0.26f, 0.010f, -0.018f), new Vector3(0.17f, 0.022f, 0.125f), 0.009f, Quaternion.Euler(2f, -8f, -2f));
            k.Box(_black, new Vector3(0.37f, 0.006f, -0.012f), new Vector3(0.11f, 0.018f, 0.095f), 0.008f, Quaternion.Euler(2f, -14f, -3f));
            for (int i = 0; i < 6; i++)
            {
                float x = 0.06f + i * 0.056f;
                float z = -0.042f + (i < 3 ? -i * 0.010f : (i - 3) * 0.012f);
                k.Box(_black, new Vector3(x, 0.018f, z), new Vector3(0.062f, 0.014f, 0.088f), 0.005f, Quaternion.Euler(4f, -4f - i * 3f, 0f));
            }

            // Secondary trailing feathers along the +Z edge
            for (int i = 0; i < 7; i++)
            {
                float t = i / 6f;
                float x = Mathf.Lerp(0.05f, 0.34f, t);
                float len = Mathf.Lerp(0.165f, 0.185f, Mathf.Sin(t * Mathf.PI));
                float yaw = Mathf.Lerp(6f, -16f, t);
                k.Box(_dark, new Vector3(x, -0.002f, 0.072f + (len - 0.165f) * 0.4f), new Vector3(0.052f, 0.013f, len), 0.005f, Quaternion.Euler(3f, yaw, 0f));
            }

            // Primary splayed flight feathers reaching exactly x = 0.55
            float[] px = { 0.39f, 0.42f, 0.445f, 0.462f, 0.455f, 0.435f };
            float[] pz = { 0.090f, 0.058f, 0.024f, -0.008f, -0.036f, -0.062f };
            float[] pl = { 0.150f, 0.165f, 0.180f, 0.176f, 0.168f, 0.145f };
            float[] pyaw = { -32f, -24f, -16f, -8f, -2f, 6f };
            for (int i = 0; i < px.Length; i++)
                k.Box(_dark, new Vector3(px[i], -0.003f + i * 0.001f, pz[i]), new Vector3(pl[i], 0.012f, 0.044f), 0.005f, Quaternion.Euler(0f, pyaw[i], -2f));
        }

        private static void CanPost(PropKit k)
        {
            // Dirt mound, wedged stones and tufts strictly inside 0.3 x 0.3 footprint
            k.Lump(_dirt, new Vector3(0f, 0.032f, 0f), new Vector3(0.26f, 0.075f, 0.26f), 4f, 0.16f, 8);
            for (int i = 0; i < 3; i++)
            {
                float a = i * 120f + 25f;
                Vector3 d = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), 0f, Mathf.Sin(a * Mathf.Deg2Rad));
                k.Lump(_rock, d * 0.095f + Vector3.up * 0.04f, new Vector3(0.09f, 0.07f, 0.08f), i + 7f, 0.2f, 6);
                Tuft(k, d * 0.115f, i * 11 + 3, V(i * 11 + 4, 0.12f, 0.19f), 0.18f);
            }

            // Hastily hammered wooden stake (height 1.0) with mushroomed top and side notch
            k.Cyl(_woodDark, new Vector3(0f, 0f, 0f), new Vector3(0.014f, 0.92f, -0.008f), 0.056f, 0.048f, 8, 0.012f);
            k.Cyl(_woodLight, new Vector3(0.014f, 0.90f, -0.008f), new Vector3(0.016f, 0.995f, -0.008f), 0.054f, 0.044f, 8, 0.010f);
            k.Box(_bark, new Vector3(-0.042f, 0.34f, -0.025f), new Vector3(0.024f, 0.24f, 0.036f), 0.006f, Quaternion.Euler(0f, 18f, 6f));
            k.Box(_woodLight, new Vector3(0.046f, 0.66f, 0.012f), new Vector3(0.022f, 0.16f, 0.032f), 0.005f, Quaternion.Euler(0f, -12f, -7f));
            k.Lump(_leafDeep, new Vector3(-0.045f, 0.16f, -0.035f), new Vector3(0.065f, 0.08f, 0.055f), 19f, 0.2f, 6);

            // Rope wraps and knot at y = 0.55 to match CanString ends, held by a bent rusty nail
            foreach (float y in new[] { 0.525f, 0.550f, 0.575f })
                k.Ring(_sack, new Vector3(0.008f, y, -0.005f), Vector3.up, 0.054f, 0.013f, 12);
            k.Ball(_sack, new Vector3(0.010f, 0.550f, -0.064f), new Vector3(0.056f, 0.050f, 0.046f), 7);
            k.Cyl(_sack, new Vector3(-0.004f, 0.535f, -0.068f), new Vector3(-0.032f, 0.395f, -0.088f), 0.012f, 0.009f, 6, 0.003f);
            k.Cyl(_sack, new Vector3(0.024f, 0.535f, -0.068f), new Vector3(0.046f, 0.425f, -0.082f), 0.012f, 0.009f, 6, 0.003f);
            k.Cyl(_rust, new Vector3(0.010f, 0.605f, -0.048f), new Vector3(0.014f, 0.618f, -0.095f), 0.007f, 0.006f, 5, 0.002f);

            // Red warning rag tied near top (stays within 0.3 x 0.3)
            k.Ring(_red, new Vector3(0.012f, 0.78f, -0.006f), Vector3.up, 0.052f, 0.016f, 12);
            k.Ball(_red, new Vector3(0.058f, 0.775f, -0.024f), new Vector3(0.048f, 0.044f, 0.046f), 7);
            k.Box(_red, new Vector3(0.095f, 0.705f, -0.048f), new Vector3(0.085f, 0.145f, 0.018f), 0.006f, Quaternion.Euler(12f, -24f, 22f));
            k.Box(_red, new Vector3(0.082f, 0.665f, -0.012f), new Vector3(0.068f, 0.115f, 0.016f), 0.005f, Quaternion.Euler(-10f, 14f, 16f));
        }

        private static void CanString(PropKit k)
        {
            // Sagging alarm rope along X (-3.2 to +3.2): y = 0.42 at middle, y = 0.55 at ends, diameter 0.03
            float LineY(float x)
            {
                float u = x / 3.2f;
                return 0.42f + 0.13f * u * u;
            }
            const int segs = 16;
            Vector3 prev = new Vector3(-3.2f, LineY(-3.2f), 0f);
            for (int i = 1; i <= segs; i++)
            {
                float x = Mathf.Lerp(-3.2f, 3.2f, i / (float)segs);
                Vector3 cur = new Vector3(x, LineY(x), 0f);
                k.Cyl(_sack, prev, cur, 0.015f, -1f, 6, 0.003f);
                prev = cur;
            }
            for (int s = -1; s <= 1; s += 2)
                k.Ring(_sack, new Vector3(s * 3.16f, 0.55f, 0f), Vector3.forward, 0.032f, 0.014f, 10);

            // 9 alternating tin cans hanging along the rope
            Material[] mats = { _steel, _rustPaint, _red };
            for (int i = 0; i < 9; i++)
            {
                float x = -2.56f + i * 0.64f + V(i * 7 + 1, -0.04f, 0.04f);
                float wy = LineY(x);
                float drop = V(i * 7 + 2, 0.055f, 0.095f);
                float r = V(i * 7 + 3, 0.054f, 0.066f);
                float h = V(i * 7 + 4, 0.135f, 0.165f);
                Vector3 top = new Vector3(x, wy - drop, V(i * 7 + 5, -0.02f, 0.02f));
                Vector3 bot = top + new Vector3(V(i * 7 + 6, -0.024f, 0.024f), -h, V(i * 7 + 7, -0.020f, 0.020f));

                k.Cyl(_sack, new Vector3(x, wy, 0f), top, 0.009f, -1f, 5, 0.002f);
                TinCan(k, mats[i % 3], bot, top, r, i % 3 == 0);
            }

            // 4 hanging scrap-metal rattles tucked between the cans
            float[] sx = { -2.24f, -0.96f, 0.96f, 2.24f };
            for (int i = 0; i < sx.Length; i++)
            {
                float x = sx[i];
                float wy = LineY(x);
                float drop = V(i * 13 + 2, 0.08f, 0.13f);
                Vector3 p = new Vector3(x, wy - drop, 0f);
                k.Cyl(_sack, new Vector3(x, wy, 0f), p, 0.008f, -1f, 5, 0.002f);
                if (i == 0)
                    k.Ring(_rust, p + Vector3.down * 0.055f, new Vector3(0.2f, 0f, 1f).normalized, 0.055f, 0.015f, 12);
                else if (i == 1)
                    k.Box(_steel, p + Vector3.down * 0.06f, new Vector3(0.095f, 0.115f, 0.016f), 0.005f, Quaternion.Euler(8f, 18f, -14f));
                else if (i == 2)
                    k.Cyl(_rustPaint, p + new Vector3(0f, -0.055f, -0.012f), p + new Vector3(0f, -0.055f, 0.012f), 0.056f, -1f, 10, 0.004f);
                else
                    k.Box(_dark, p + Vector3.down * 0.065f, new Vector3(0.055f, 0.130f, 0.022f), 0.006f, Quaternion.Euler(-6f, -22f, 18f));
            }
        }

        private static void CanStringDown(PropKit k)
        {
            // Snapped alarm rope lying in two sinuous halves on the ground (everything <= 0.20 m high)
            Vector3[] left =
            {
                new Vector3(-3.12f, 0.018f,  0.03f), new Vector3(-2.60f, 0.018f, -0.14f),
                new Vector3(-2.05f, 0.018f,  0.12f), new Vector3(-1.48f, 0.018f,  0.22f),
                new Vector3(-0.96f, 0.018f, -0.06f), new Vector3(-0.55f, 0.018f, -0.22f),
                new Vector3(-0.26f, 0.018f, -0.12f)
            };
            Vector3[] right =
            {
                new Vector3( 0.24f, 0.018f,  0.16f), new Vector3( 0.68f, 0.018f,  0.24f),
                new Vector3( 1.18f, 0.018f, -0.04f), new Vector3( 1.72f, 0.018f, -0.18f),
                new Vector3( 2.26f, 0.018f,  0.08f), new Vector3( 2.74f, 0.018f,  0.14f),
                new Vector3( 3.12f, 0.018f, -0.04f)
            };
            for (int i = 0; i < left.Length - 1; i++)
            {
                k.Cyl(_sack, left[i], left[i + 1], 0.015f, -1f, 6, 0.003f);
                k.Cyl(_sack, right[i], right[i + 1], 0.015f, -1f, 6, 0.003f);
            }
            k.Ball(_sack, left[left.Length - 1], new Vector3(0.045f, 0.032f, 0.045f), 6);
            k.Ball(_sack, right[0], new Vector3(0.045f, 0.032f, 0.045f), 6);

            // 9 fallen tin cans rolled on their sides (max height ~ 0.14 <= 0.20)
            Material[] mats = { _steel, _rustPaint, _red };
            for (int i = 0; i < 9; i++)
            {
                float x = -2.62f + i * 0.65f + V(i * 11 + 1, -0.14f, 0.14f);
                float z = V(i * 11 + 2, -0.34f, 0.34f);
                float r = V(i * 11 + 3, 0.054f, 0.066f);
                float h = V(i * 11 + 4, 0.135f, 0.165f);
                float yaw = V(i * 11 + 5, 0f, 360f) * Mathf.Deg2Rad;
                Vector3 dir = new Vector3(Mathf.Cos(yaw), 0f, Mathf.Sin(yaw));
                Vector3 c = new Vector3(x, r, z);
                TinCan(k, mats[i % 3], c - dir * (h * 0.5f), c + dir * (h * 0.5f), r, i % 3 == 0);
                k.Cyl(_sack, c + dir * (h * 0.45f), c + dir * (h * 0.85f) + Vector3.down * (r - 0.015f), 0.008f, -1f, 5, 0.002f);
            }

            // Fallen scrap metal pieces and low forest litter (<= 0.18 high)
            k.Ring(_rust, new Vector3(-1.82f, 0.016f, -0.26f), Vector3.up, 0.056f, 0.015f, 12);
            k.Box(_steel, new Vector3(-0.74f, 0.012f, 0.28f), new Vector3(0.11f, 0.018f, 0.12f), 0.005f, Quaternion.Euler(0f, 32f, 0f));
            k.Cyl(_rustPaint, new Vector3(0.86f, 0.004f, -0.24f), new Vector3(0.86f, 0.022f, -0.24f), 0.058f, -1f, 10, 0.004f);
            k.Box(_dark, new Vector3(2.04f, 0.014f, -0.28f), new Vector3(0.13f, 0.022f, 0.055f), 0.006f, Quaternion.Euler(0f, -24f, 0f));
            k.Picture(_leaves, new Vector3(-1.25f, 0.010f, 0.05f), 0.65f, 0.65f, Quaternion.Euler(90f, 18f, 0f));
            k.Picture(_leaves, new Vector3(1.45f, 0.010f, -0.06f), 0.62f, 0.62f, Quaternion.Euler(90f, -42f, 0f));
            Tuft(k, new Vector3(-2.35f, 0f, 0.24f), 41, 0.16f, 0.20f);
            Tuft(k, new Vector3(0.12f, 0f, -0.28f), 47, 0.15f, 0.22f);
            Tuft(k, new Vector3(2.42f, 0f, -0.22f), 53, 0.16f, 0.18f);
        }

        private static void CampGateFrame(PropKit k)
        {
            // Two heavy wooden pillars at x = -1.45 and +1.45 (width <= 0.4 each, total 3.2 x 0.5 x 2.4)
            for (int s = -1; s <= 1; s += 2)
            {
                float px = s * 1.45f;
                k.Cyl(_woodDark, new Vector3(px, 0f, 0f), new Vector3(px, 2.16f, 0f), 0.132f, 0.118f, 10, 0.016f);
                k.Cyl(_woodLight, new Vector3(px, 2.14f, 0f), new Vector3(px, 2.40f, 0f), 0.118f, 0.014f, 10, 0.006f);
                k.Ring(_dark, new Vector3(px, 0.26f, 0f), Vector3.up, 0.135f, 0.014f, 14);
                k.Ring(_dark, new Vector3(px, 1.88f, 0f), Vector3.up, 0.124f, 0.014f, 14);

                // Side prop stake & stones strictly outside the clear central opening (-1.25..+1.25)
                float sx = px + s * 0.105f;
                k.Cyl(_woodDark, new Vector3(sx, 0f, 0.12f), new Vector3(px + s * 0.055f, 1.24f, 0.04f), 0.048f, 0.038f, 7, 0.010f);
                k.Cyl(_woodLight, new Vector3(px + s * 0.055f, 1.23f, 0.04f), new Vector3(px + s * 0.048f, 1.38f, 0.03f), 0.038f, 0.008f, 7, 0.004f);
                k.Ring(_sack, new Vector3(px + s * 0.025f, 0.96f, 0.02f), Vector3.up, 0.148f, 0.018f, 12);
                k.Lump(_rock, new Vector3(px + s * 0.04f, 0.065f, -0.15f), new Vector3(0.18f, 0.13f, 0.15f), s + 9f, 0.20f, 7);
                k.Lump(_rock, new Vector3(px + s * 0.06f, 0.055f, 0.16f), new Vector3(0.16f, 0.11f, 0.14f), s + 17f, 0.20f, 7);
                k.Lump(_leafDeep, new Vector3(px, 0.14f, -0.12f), new Vector3(0.14f, 0.08f, 0.10f), s + 25f, 0.18f, 6);
                Tuft(k, new Vector3(px + s * 0.08f, 0f, -0.18f), 61 + s * 5, 0.22f, 0.20f);
                Tuft(k, new Vector3(px - s * 0.04f, 0f, 0.19f), 71 + s * 5, 0.20f, 0.22f);

                // High corner knee braces and rope lashings to the overhead beam
                k.Cyl(_woodDark, new Vector3(px - s * 0.08f, 1.80f, 0f), new Vector3(px - s * 0.34f, 2.08f, 0f), 0.036f, 0.034f, 7, 0.008f);
                k.Ring(_sack, new Vector3(px, 2.04f, 0f), new Vector3(s * 0.5f, 0.7f, 0.5f).normalized, 0.145f, 0.022f, 12);
                k.Ring(_sack, new Vector3(px, 2.08f, 0f), new Vector3(-s * 0.5f, 0.7f, 0.5f).normalized, 0.145f, 0.022f, 12);
            }

            // Thin overhead lintel beam with jagged pointed ends and hanging cloth marker
            k.Cyl(_woodDark, new Vector3(-1.58f, 2.09f, 0f), new Vector3(1.58f, 2.09f, 0f), 0.062f, 0.058f, 8, 0.012f);
            k.Cyl(_woodLight, new Vector3(-1.58f, 2.09f, 0f), new Vector3(-1.60f, 2.09f, 0f), 0.058f, 0.036f, 8, 0.004f);
            k.Cyl(_woodLight, new Vector3(1.58f, 2.09f, 0f), new Vector3(1.60f, 2.09f, 0f), 0.056f, 0.034f, 8, 0.004f);
            k.Box(_red, new Vector3(-1.02f, 1.97f, -0.05f), new Vector3(0.08f, 0.18f, 0.02f), 0.006f, Quaternion.Euler(10f, 8f, -12f));
            k.Box(_steel, new Vector3(0.92f, 1.98f, -0.04f), new Vector3(0.10f, 0.12f, 0.014f), 0.004f, Quaternion.Euler(6f, -10f, 8f));

            // Hinge pintles on left pillar (-1.45) and latch keeper staple on right pillar (+1.45)
            foreach (float hy in new[] { 0.40f, 1.28f })
            {
                k.Box(_dark, new Vector3(-1.31f, hy, 0f), new Vector3(0.14f, 0.055f, 0.045f), 0.008f);
                k.Cyl(_rust, new Vector3(-1.25f, hy - 0.01f, 0f), new Vector3(-1.25f, hy + 0.09f, 0f), 0.018f, -1f, 8, 0.004f);
            }
            k.Box(_dark, new Vector3(1.31f, 0.86f, -0.055f), new Vector3(0.12f, 0.14f, 0.050f), 0.010f);
            k.Box(_void, new Vector3(1.27f, 0.86f, -0.062f), new Vector3(0.04f, 0.09f, 0.042f), 0.004f);
        }

        private static void CampGateLeaf(PropKit k)
        {
            // Origin at hinge (left edge, ground); extends +X = 2.5, height 1.7, thickness 0.16 (z in [-0.08, +0.08])
            const int stakes = 11;
            for (int i = 0; i < stakes; i++)
            {
                float x = 0.11f + i * 0.228f;
                float r = V(i * 7 + 1, 0.042f, 0.050f);
                float shoulderY = V(i * 7 + 2, 1.38f, 1.48f);
                float tipY = Mathf.Min(1.70f, shoulderY + V(i * 7 + 3, 0.16f, 0.22f));
                k.Cyl(_woodDark, new Vector3(x, 0.04f, 0f), new Vector3(x, shoulderY, 0f), r, r * 0.94f, 7, 0.010f);
                k.Cyl(_woodLight, new Vector3(x, shoulderY - 0.01f, 0f), new Vector3(x, tipY, 0f), r * 0.94f, 0.008f, 7, 0.004f);
                if (i % 3 == 1)
                {
                    foreach (float ry in new[] { 0.40f, 1.28f })
                        k.Box(_sack, new Vector3(x, ry, -0.012f), new Vector3(r * 2.15f, 0.095f, 0.118f), 0.016f);
                }
            }

            // Horizontal rails and diagonal brace on the inner (-Z) side
            foreach (float ry in new[] { 0.40f, 1.28f })
                k.Box(_woodDark, new Vector3(1.25f, ry, -0.036f), new Vector3(2.44f, 0.095f, 0.044f), 0.012f);
            Vector3 bA = new Vector3(0.12f, 0.42f, -0.038f), bB = new Vector3(2.38f, 1.26f, -0.038f);
            float bLen = Vector3.Distance(bA, bB);
            float bAng = Mathf.Atan2(bB.y - bA.y, bB.x - bA.x) * Mathf.Rad2Deg;
            k.Box(_woodLight, (bA + bB) * 0.5f, new Vector3(bLen, 0.082f, 0.038f), 0.010f, Quaternion.Euler(0f, 0f, bAng));

            // Heavy iron hinge straps right at the hinge origin (x = 0)
            foreach (float hy in new[] { 0.40f, 1.28f })
            {
                k.Cyl(_dark, new Vector3(0.02f, hy - 0.045f, 0f), new Vector3(0.02f, hy + 0.045f, 0f), 0.022f, -1f, 8, 0.004f);
                k.Box(_rust, new Vector3(0.24f, hy, -0.062f), new Vector3(0.44f, 0.060f, 0.018f), 0.005f);
                k.Box(_dark, new Vector3(0.24f, hy, 0.056f), new Vector3(0.44f, 0.060f, 0.018f), 0.005f);
            }

            // Heavy wooden latch bolt with red pull handle ONLY on the -Z (inside) face
            k.Box(_woodLight, new Vector3(2.14f, 0.86f, -0.056f), new Vector3(0.66f, 0.095f, 0.042f), 0.012f);
            k.Box(_dark, new Vector3(1.98f, 0.86f, -0.058f), new Vector3(0.055f, 0.145f, 0.044f), 0.008f);
            k.Box(_dark, new Vector3(2.34f, 0.86f, -0.058f), new Vector3(0.055f, 0.145f, 0.044f), 0.008f);
            k.Box(_red, new Vector3(1.88f, 0.86f, -0.066f), new Vector3(0.075f, 0.20f, 0.028f), 0.010f);
            k.Ball(_red, new Vector3(1.88f, 0.95f, -0.066f), Vector3.one * 0.046f, 7);

            // +Z (outside) face: warning wooden sign with bold red X and iron spikes
            k.Box(_woodDark, new Vector3(1.25f, 0.90f, 0.056f), new Vector3(0.84f, 0.66f, 0.024f), 0.008f, Quaternion.Euler(0f, 0f, -2f));
            k.Box(_woodLight, new Vector3(1.25f, 0.90f, 0.064f), new Vector3(0.76f, 0.58f, 0.016f), 0.006f, Quaternion.Euler(0f, 0f, -2f));
            for (int s = -1; s <= 1; s += 2)
                k.Box(_red, new Vector3(1.25f, 0.90f, 0.074f), new Vector3(0.62f, 0.092f, 0.012f), 0.004f, Quaternion.Euler(0f, 0f, s * 38f - 2f));
            for (int i = 0; i < 6; i++)
            {
                float nx = 0.24f + i * 0.40f;
                k.Cyl(_steel, new Vector3(nx, 1.28f, 0.040f), new Vector3(nx, 1.29f, 0.080f), 0.015f, 0.003f, 6, 0.002f);
                if (i < 5)
                    k.Cyl(_rust, new Vector3(nx + 0.18f, 0.40f, 0.040f), new Vector3(nx + 0.18f, 0.40f, 0.080f), 0.015f, 0.003f, 6, 0.002f);
            }
        }

        private static void Blockhouse(PropKit k)
        {
            // Cracked asphalt floor (<= 0.04 high) including doorway threshold; interior z in [-2.4, 1.4] stays clear
            k.Box(_asphalt, new Vector3(0f, 0.016f, 0f), new Vector3(6.24f, 0.032f, 5.24f), 0.008f);
            k.Box(_asphalt, new Vector3(0f, 0.016f, -2.80f), new Vector3(2.40f, 0.032f, 0.40f), 0.008f);
            k.Box(_patch, new Vector3(-0.85f, 0.033f, -0.55f), new Vector3(1.65f, 0.006f, 1.20f), 0f, Quaternion.Euler(0f, 12f, 0f));
            k.Box(_void, new Vector3(0.35f, 0.034f, -0.30f), new Vector3(1.55f, 0.006f, 0.035f), 0f, Quaternion.Euler(0f, 24f, 0f));
            k.Box(_void, new Vector3(-0.65f, 0.034f, 0.65f), new Vector3(1.20f, 0.006f, 0.030f), 0f, Quaternion.Euler(0f, -35f, 0f));
            k.Picture(_leaves, new Vector3(-0.45f, 0.036f, -1.65f), 1.05f, 1.05f, Quaternion.Euler(90f, 16f, 0f));
            k.Picture(_wetPatch, new Vector3(1.45f, 0.035f, -0.45f), 1.30f, 1.15f, Quaternion.Euler(90f, -22f, 0f));

            // Four 0.4-thick brick walls inside 7 x 6 x 2.6; south wall has exact 2.4 doorway at x in [-1.2, +1.2]
            k.Box(_brick, new Vector3(0f, 1.30f, 2.80f), new Vector3(6.92f, 2.58f, 0.34f), 0.02f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_brick, new Vector3(s * 2.35f, 1.30f, -2.80f), new Vector3(2.28f, 2.58f, 0.34f), 0.02f);

            // East & west walls built around horizontal bunker firing slits (_void) at z = -0.65..+0.65, y = 1.36..1.72
            for (int s = -1; s <= 1; s += 2)
            {
                float wx = s * 3.30f;
                k.Box(_brick, new Vector3(wx, 0.68f, 0f), new Vector3(0.34f, 1.36f, 5.20f), 0.02f);
                k.Box(_brick, new Vector3(wx, 2.16f, 0f), new Vector3(0.34f, 0.88f, 5.20f), 0.02f);
                k.Box(_brick, new Vector3(wx, 1.54f, -1.62f), new Vector3(0.34f, 0.38f, 1.96f), 0.015f);
                k.Box(_brick, new Vector3(wx, 1.54f, 1.62f), new Vector3(0.34f, 0.38f, 1.96f), 0.015f);
                k.Box(_void, new Vector3(wx, 1.54f, 0f), new Vector3(0.22f, 0.34f, 1.28f), 0.008f);
                k.Box(_wall, new Vector3(wx, 1.33f, 0f), new Vector3(0.40f, 0.09f, 1.48f), 0.015f);
                k.Box(_wall, new Vector3(wx, 1.75f, 0f), new Vector3(0.40f, 0.09f, 1.48f), 0.015f);
            }

            // Weathered concrete plinth, top collar and broken plaster patches exposing _brick underneath
            k.Box(_wall, new Vector3(0f, 0.16f, 2.80f), new Vector3(7.00f, 0.32f, 0.40f), 0.02f);
            k.Box(_wall, new Vector3(0f, 2.49f, 2.80f), new Vector3(7.00f, 0.22f, 0.40f), 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_wall, new Vector3(s * 2.35f, 0.16f, -2.80f), new Vector3(2.30f, 0.32f, 0.40f), 0.02f);
                k.Box(_wall, new Vector3(s * 2.35f, 2.49f, -2.80f), new Vector3(2.30f, 0.22f, 0.40f), 0.02f);
                k.Box(_wall, new Vector3(s * 3.30f, 0.16f, 0f), new Vector3(0.40f, 0.32f, 5.20f), 0.02f);
                k.Box(_wall, new Vector3(s * 3.30f, 2.49f, 0f), new Vector3(0.40f, 0.22f, 5.20f), 0.02f);
                k.Box(_wall, new Vector3(s * 2.52f, 1.38f, -2.80f), new Vector3(1.42f, 1.82f, 0.39f), 0.02f);
                k.Box(_wall, new Vector3(s * 3.30f, 0.84f, s * 1.40f), new Vector3(0.39f, 1.10f, 2.15f), 0.02f);
                k.Box(_wall, new Vector3(s * 3.30f, 1.56f, -s * 1.55f), new Vector3(0.39f, 1.55f, 1.78f), 0.02f);
                // Door jamb brick quoins along x = -1.2 and +1.2
                for (int q = 0; q < 5; q++)
                    k.Box(_brick, new Vector3(s * 1.32f, 0.56f + q * 0.42f, -2.80f), new Vector3(0.24f, 0.22f, 0.40f), 0.015f);
            }
            k.Box(_wall, new Vector3(-1.85f, 1.36f, 2.80f), new Vector3(2.75f, 1.95f, 0.39f), 0.02f);
            k.Box(_wall, new Vector3(2.05f, 1.52f, 2.80f), new Vector3(2.35f, 1.65f, 0.39f), 0.02f);
            k.Picture(_rustStain, new Vector3(0.20f, 1.45f, 2.59f), 1.85f, 1.45f);
            k.Picture(_stencilCargo, new Vector3(-2.35f, 1.42f, -3.00f), 0.72f, 0.36f);

            // Exterior vines and moss clinging to corners (strictly inside 7 x 6)
            for (int s = -1; s <= 1; s += 2)
            {
                float vx = s * 3.46f;
                k.Tube(_woodDark, 0.018f, new Vector3(vx, 0.04f, -2.2f), new Vector3(vx, 0.95f, -1.85f), new Vector3(vx, 1.85f, -2.15f), new Vector3(vx, 2.50f, -1.75f));
                for (int l = 0; l < 5; l++)
                    k.Lump(l % 2 == 0 ? _leaf : _leafDeep, new Vector3(vx, 0.48f + l * 0.46f, -2.15f + (l % 2) * 0.34f), new Vector3(0.08f, 0.24f, 0.26f), s * 7f + l, 0.22f, 6);
                k.Lump(_leafDeep, new Vector3(s * 2.85f, 0.20f, -2.92f), new Vector3(0.42f, 0.18f, 0.14f), s + 31f, 0.20f, 6);
                Tuft(k, new Vector3(s * 2.15f, 0f, -2.92f), 81 + s * 3, 0.24f, 0.16f);
            }

            // Interior along north wall ONLY (z >= 1.55): low steel shelf, rotting backpack, brass casings
            Vector3 sf = new Vector3(-1.35f, 0.032f, 2.24f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                    k.Box(_rust, sf + new Vector3(a * 0.86f, 0.44f, b * 0.24f), new Vector3(0.055f, 0.88f, 0.055f), 0.010f);
            foreach (float sy in new[] { 0.30f, 0.80f })
                k.Box(_steel, sf + new Vector3(0f, sy, 0f), new Vector3(1.80f, 0.045f, 0.56f), 0.010f);
            k.Box(_olive, sf + new Vector3(-0.46f, 0.97f, 0.02f), new Vector3(0.46f, 0.28f, 0.28f), 0.020f, Quaternion.Euler(0f, 6f, 0f));
            k.Box(_amber, sf + new Vector3(-0.46f, 0.97f, -0.125f), new Vector3(0.22f, 0.08f, 0.014f), 0f, Quaternion.Euler(0f, 6f, 0f));
            k.Cyl(_steel, sf + new Vector3(0.32f, 0.82f, -0.06f), sf + new Vector3(0.32f, 0.94f, -0.06f), 0.052f, -1f, 8, 0.008f);
            k.Box(_card, sf + new Vector3(0.42f, 0.46f, 0.02f), new Vector3(0.52f, 0.26f, 0.38f), 0.016f, Quaternion.Euler(0f, -8f, 0f));

            // Rotting military backpack slumped near NE north wall
            Vector3 bp = new Vector3(1.05f, 0.032f, 2.20f);
            Quaternion br = Quaternion.Euler(8f, -16f, 5f);
            k.Box(_fabricSage, bp + new Vector3(0f, 0.22f, 0f), new Vector3(0.48f, 0.42f, 0.32f), 0.10f, br);
            k.Box(_sack, bp + new Vector3(0f, 0.42f, -0.03f), new Vector3(0.46f, 0.14f, 0.30f), 0.05f, br * Quaternion.Euler(14f, 0f, 0f));
            k.Cyl(_fabricCream, bp + new Vector3(-0.24f, 0.48f, 0.04f), bp + new Vector3(0.24f, 0.46f, 0.06f), 0.082f, -1f, 8, 0.018f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, bp + br * new Vector3(s * 0.13f, 0.24f, -0.165f), new Vector3(0.055f, 0.32f, 0.022f), 0.006f, br);
                k.Box(_brass, bp + br * new Vector3(s * 0.13f, 0.16f, -0.175f), new Vector3(0.062f, 0.052f, 0.020f), 0.005f, br);
            }

            // Scattered brass shell casings near the north wall (z in [1.58, 2.38])
            for (int i = 0; i < 10; i++)
            {
                float cx = -0.35f + i * 0.28f + V(i * 13 + 1, -0.12f, 0.12f);
                float cz = V(i * 13 + 2, 1.58f, 2.32f);
                float yaw = V(i * 13 + 3, 0f, 360f) * Mathf.Deg2Rad;
                Vector3 d = new Vector3(Mathf.Cos(yaw), 0f, Mathf.Sin(yaw)) * 0.048f;
                Vector3 p = new Vector3(cx, 0.050f, cz);
                k.Cyl(_brass, p - d, p + d, 0.018f, 0.017f, 7, 0.003f);
            }
        }

        private static void BlockhouseRoof(PropKit k)
        {
            // Concrete roof slab 7.2 x 6.2, bottom at y = 2.60, thickness 0.30 (top at y = 2.90)
            k.Box(_wall, new Vector3(0f, 2.75f, 0f), new Vector3(7.20f, 0.30f, 6.20f), 0.035f);
            k.Box(_patch, new Vector3(1.10f, 2.902f, -0.90f), new Vector3(2.40f, 0.012f, 1.85f), 0.004f, Quaternion.Euler(0f, -8f, 0f));
            k.Picture(_rustStain, new Vector3(-0.65f, 2.908f, -0.55f), 2.30f, 1.95f, Quaternion.Euler(90f, 15f, 0f));
            k.Picture(_wetPatch, new Vector3(1.55f, 2.908f, 0.85f), 1.95f, 1.65f, Quaternion.Euler(90f, -24f, 0f));
            k.Picture(_leaves, new Vector3(0.45f, 2.910f, -1.65f), 1.75f, 1.55f, Quaternion.Euler(90f, 38f, 0f));

            // Exposed rusty rebar tips at one weathered corner (kept inside 7.2 x 6.2)
            for (int i = 0; i < 3; i++)
                k.Cyl(_rust, new Vector3(3.12f, 2.76f + i * 0.03f, -2.96f + i * 0.14f), new Vector3(3.56f, 2.79f + i * 0.02f, -3.02f + i * 0.14f), 0.014f, -1f, 6, 0.003f);

            // Uneven soil mounds covering most of the concrete roof
            Vector3[] dirtP =
            {
                new Vector3(-1.45f, 2.96f,  0.45f), new Vector3( 0.55f, 2.95f,  1.25f),
                new Vector3( 1.95f, 2.95f, -0.45f), new Vector3(-0.45f, 2.94f, -1.35f),
                new Vector3(-2.35f, 2.95f, -1.45f), new Vector3( 2.15f, 2.94f,  1.65f)
            };
            Vector3[] dirtS =
            {
                new Vector3(2.65f, 0.24f, 2.35f), new Vector3(2.75f, 0.22f, 2.15f),
                new Vector3(2.25f, 0.20f, 2.25f), new Vector3(2.45f, 0.18f, 1.85f),
                new Vector3(1.85f, 0.20f, 1.75f), new Vector3(1.75f, 0.18f, 1.65f)
            };
            for (int i = 0; i < dirtP.Length; i++)
            {
                k.Lump(_dirt, dirtP[i], dirtS[i], i * 5f + 2f, 0.15f, 9);
                k.Lump(i % 3 == 0 ? _leafWarm : _leaf, dirtP[i] + new Vector3(V(i * 7 + 1, -0.45f, 0.45f), 0.09f, V(i * 7 + 2, -0.40f, 0.40f)), new Vector3(0.68f, 0.12f, 0.58f), i + 11f, 0.22f, 7);
            }
            for (int i = 0; i < 12; i++)
            {
                float tx = V(i * 11 + 1, -3.05f, 3.05f);
                float tz = V(i * 11 + 2, -2.55f, 2.55f);
                Tuft(k, new Vector3(tx, 2.94f, tz), 100 + i * 7, V(i * 11 + 3, 0.24f, 0.44f), 0.22f);
            }

            // Rotting sandbag parapet along SW and NE roof rims (strictly inside 7.2 x 6.2)
            Material[] bagMats = { _sack, _fabricCream, _fabricSage };
            for (int i = 0; i < 7; i++)
            {
                float bx = -2.85f + i * 0.62f;
                float bz = -2.62f + V(i * 5 + 1, -0.06f, 0.06f);
                k.Box(bagMats[i % 3], new Vector3(bx, 3.01f, bz), new Vector3(0.58f, 0.22f, 0.34f), 0.075f, Quaternion.Euler(0f, V(i * 5 + 2, -8f, 8f), 0f));
                if (i % 2 == 1)
                    k.Box(bagMats[(i + 1) % 3], new Vector3(bx - 0.12f, 3.19f, bz + 0.02f), new Vector3(0.54f, 0.20f, 0.32f), 0.072f, Quaternion.Euler(2f, V(i * 5 + 3, -10f, 10f), -3f));
            }
            for (int i = 0; i < 5; i++)
            {
                float bx = 0.65f + i * 0.60f;
                float bz = 2.62f + V(i * 7 + 1, -0.06f, 0.06f);
                k.Box(bagMats[(i + 1) % 3], new Vector3(bx, 3.01f, bz), new Vector3(0.56f, 0.22f, 0.34f), 0.075f, Quaternion.Euler(0f, V(i * 7 + 2, -9f, 9f), 0f));
            }
            k.Lump(_dirt, new Vector3(-0.35f, 2.96f, -2.35f), new Vector3(0.55f, 0.16f, 0.46f), 41f, 0.20f, 7);

            // Broken brick chimney and snapped rusty flue pipe in NW roof corner
            Vector3 ch = new Vector3(-2.15f, 2.90f, 1.55f);
            k.Box(_brick, ch + new Vector3(0f, 0.26f, 0f), new Vector3(0.76f, 0.52f, 0.76f), 0.025f);
            k.Box(_void, ch + new Vector3(0f, 0.48f, 0f), new Vector3(0.42f, 0.14f, 0.42f), 0.010f);
            k.Box(_brick, ch + new Vector3(-0.22f, 0.58f, 0.22f), new Vector3(0.32f, 0.18f, 0.30f), 0.018f);
            k.Box(_brick, ch + new Vector3(0.22f, 0.55f, -0.18f), new Vector3(0.28f, 0.14f, 0.28f), 0.016f);
            k.Hollow(_rust, ch + new Vector3(0.02f, 0.42f, 0.02f), ch + new Vector3(0.14f, 1.02f, -0.06f), 0.135f, 0.105f, 14);
            k.Ring(_dark, ch + new Vector3(0.06f, 0.64f, -0.01f), Vector3.up, 0.142f, 0.016f, 14);
            // Fallen upper pipe piece and loose bricks on the roof soil
            k.Hollow(_rustPaint, ch + new Vector3(0.68f, 0.14f, -0.45f), ch + new Vector3(1.26f, 0.13f, -0.82f), 0.130f, 0.102f, 12);
            k.Box(_brick, ch + new Vector3(0.56f, 0.08f, 0.28f), new Vector3(0.24f, 0.12f, 0.14f), 0.015f, Quaternion.Euler(6f, 28f, 0f));
            k.Box(_brick, ch + new Vector3(-0.54f, 0.07f, -0.42f), new Vector3(0.22f, 0.11f, 0.13f), 0.015f, Quaternion.Euler(-4f, -42f, 8f));
        }

        // ------------------------------------------------------------------ helpers

        private static void TinCan(PropKit k, Material mat, Vector3 bot, Vector3 top, float r, bool label)
        {
            Vector3 axis = (top - bot).normalized;
            k.Cyl(mat, bot, top, r, r, 10, 0.010f);
            k.Cyl(_void, top - axis * 0.012f, top + axis * 0.002f, r * 0.80f, r * 0.80f, 10, 0.002f);
            k.Ring(_steel, top - axis * 0.006f, axis, r * 0.96f, 0.010f, 12);
            if (label)
                k.Cyl(_paper, Vector3.Lerp(bot, top, 0.25f), Vector3.Lerp(bot, top, 0.72f), r + 0.004f, r + 0.004f, 10, 0.003f);
        }
    }
}
#endif
