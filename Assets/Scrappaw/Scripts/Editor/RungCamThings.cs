#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;
namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ broken & mended bridge

        private static void BridgeEnds(PropKit k, float seed)
        {
            int s0 = Mathf.RoundToInt(Mathf.Abs(seed));

            // Intact under-deck beams outside [-1.55, +1.55] and cracked stumps sticking <= 0.25 m into the gap
            for (int end = -1; end <= 1; end += 2)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * 1.15f;
                    k.Cyl(_woodDark, new Vector3(x, -0.26f, end * 4.7f), new Vector3(x, -0.26f, end * 1.62f), 0.2f, 0.18f, 10, 0.02f);
                    bool longStump = end == s;
                    if (longStump)
                    {
                        k.Cyl(_woodDark, new Vector3(x, -0.26f, end * 1.64f), new Vector3(x + s * 0.02f, -0.36f, end * 1.36f), 0.17f, 0.07f, 8, 0.015f);
                        k.Cyl(_woodLight, new Vector3(x - s * 0.03f, -0.25f, end * 1.60f), new Vector3(x + s * 0.04f, -0.33f, end * 1.32f), 0.06f, 0.016f, 6, 0.008f);
                    }
                    else
                    {
                        k.Cyl(_woodDark, new Vector3(x, -0.26f, end * 1.64f), new Vector3(x, -0.30f, end * 1.46f), 0.17f, 0.10f, 8, 0.015f);
                    }
                }
            }

            // Intact deck planks on south (i = 0..7) and north (i = 16..23), deck top at y = 0.005
            for (int end = -1; end <= 1; end += 2)
            {
                for (int j = 0; j < 8; j++)
                {
                    int idx = end < 0 ? j : 16 + j;
                    float z = end < 0 ? -4.42f + j * 0.384f : 1.732f + j * 0.384f;
                    bool edge = (end < 0 && j == 7) || (end > 0 && j == 0);
                    float yaw = edge ? V(idx * 7 + s0, -0.4f, 0.4f) : V(idx * 7 + s0, -1.6f, 1.6f);
                    Material m = (idx + s0) % 5 == 0 ? _woodLight : (idx + s0) % 3 == 0 ? _woodFloor : _woodDark;
                    k.Box(m,
                        new Vector3(V(idx + s0, -0.06f, 0.06f), -0.035f + V(idx * 3 + s0, -0.01f, 0.01f), z),
                        new Vector3(3.5f + V(idx * 5 + s0, -0.12f, 0.1f), 0.08f, 0.35f),
                        0.018f,
                        Quaternion.Euler(0f, yaw, 0f));
                }
            }

            // Splintered plank stubs of varying length sticking at most 0.24 m into the gap
            float[] stubX = { -1.32f, -0.66f, 0.08f, 0.82f, 1.38f };
            for (int end = -1; end <= 1; end += 2)
            {
                for (int i = 0; i < stubX.Length; i++)
                {
                    int id = s0 + (end + 2) * 37 + i * 11;
                    float stick = V(id, 0.09f, 0.23f);
                    float len = stick + 0.16f;
                    float zCenter = end * (1.55f + 0.08f - stick * 0.5f);
                    float w = V(id + 3, 0.16f, 0.42f);
                    float pitch = end * V(id + 5, 5f, 13f);
                    float yaw = V(id + 7, -8f, 8f);
                    Material m = i % 3 == 0 ? _woodLight : i % 2 == 0 ? _woodFloor : _woodDark;
                    k.Box(m,
                        new Vector3(stubX[i] + V(id + 9, -0.08f, 0.08f), -0.065f - stick * 0.07f, zCenter),
                        new Vector3(w, 0.052f, len),
                        0.012f,
                        Quaternion.Euler(pitch, yaw, 0f));
                }
            }

            // Curb logs, end & gap-edge posts, rope collars and intact handrails outside [-1.55, +1.55]
            for (int end = -1; end <= 1; end += 2)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    k.Cyl(_woodDark, new Vector3(s * 1.68f, 0.07f, end * 4.35f), new Vector3(s * 1.68f, 0.07f, end * 1.62f), 0.08f, 0.07f, 8, 0.01f);
                    k.Cyl(_woodDark, new Vector3(s * 1.88f, 0.78f, end * 4.35f), new Vector3(s * 1.88f, 0.78f, end * 1.68f), 0.048f, 0.046f, 8, 0.01f);
                    foreach (float pz in new[] { end * 4.35f, end * 1.68f })
                    {
                        k.Cyl(_woodDark, new Vector3(s * 1.88f, -1.2f, pz), new Vector3(s * 1.88f, 0.85f, pz), 0.12f, 0.10f, 8, 0.02f);
                        k.Ring(_sack, new Vector3(s * 1.88f, -0.02f, pz), Vector3.up, 0.13f, 0.025f, 10);
                    }
                }
            }

            // One broken handrail hanging down from the west south-gap post
            k.Cyl(_woodDark, new Vector3(-1.88f, 0.76f, -1.66f), new Vector3(-1.80f, -0.22f, -1.36f), 0.046f, 0.042f, 8, 0.01f);
            k.Cyl(_woodLight, new Vector3(-1.80f, -0.20f, -1.36f), new Vector3(-1.77f, -0.34f, -1.32f), 0.034f, 0.01f, 6, 0.005f);
            k.Ring(_sack, new Vector3(-1.88f, 0.76f, -1.68f), Vector3.up, 0.118f, 0.022f, 10);

            // Two broken planks slanting in the water below (y in [-1.05, -0.40])
            k.Box(_woodDark, new Vector3(-0.42f, -0.72f, -0.38f), new Vector3(1.85f, 0.075f, 0.35f), 0.018f, Quaternion.Euler(10f, 24f, 15f));
            k.Box(_woodLight, new Vector3(-1.26f, -0.94f, -0.02f), new Vector3(0.32f, 0.05f, 0.15f), 0.01f, Quaternion.Euler(8f, 28f, 16f));
            k.Box(_woodFloor, new Vector3(0.48f, -0.75f, 0.42f), new Vector3(1.75f, 0.075f, 0.34f), 0.018f, Quaternion.Euler(-12f, -32f, -14f));
            k.Box(_woodLight, new Vector3(-0.24f, -0.56f, 0.86f), new Vector3(0.30f, 0.05f, 0.14f), 0.01f, Quaternion.Euler(-10f, -26f, -12f));

            // Rags of hazard tape strung between the two gap posts on each side
            BridgeHazardRag(k, -1.68f, s0 + 101);
            BridgeHazardRag(k, 1.68f, s0 + 211);

            // Original amber paw sign on the south-east end post
            k.Box(DistrictBuilder._amber, new Vector3(1.88f, 0.72f, -4.48f), new Vector3(0.34f, 0.34f, 0.05f), 0.015f, Quaternion.Euler(20f, 0f, 0f));
            k.Picture(_stencilPaw, new Vector3(1.88f, 0.73f, -4.512f), 0.27f, 0.27f, Quaternion.Euler(20f, 0f, 0f));
        }

        private static void BridgeHazardRag(PropKit k, float zEdge, int seed)
        {
            float outDir = zEdge < 0f ? -1f : 1f;
            for (int s = -1; s <= 1; s += 2)
            {
                // Knot band around each gap-edge post
                k.Cyl(_hazard, new Vector3(s * 1.88f, 0.64f, zEdge), new Vector3(s * 1.88f, 0.72f, zEdge), 0.116f, 0.116f, 8, 0f);
                // Torn drooping strip fluttering inward toward the centre between the two posts
                float segLen = s < 0 ? 0.42f : 0.38f;
                Vector3 cur = new Vector3(s * 1.78f, 0.68f, zEdge + outDir * 0.02f);
                float[] drops = { -0.07f, -0.13f, -0.18f };
                float[] zFlutters = { 0.03f, -0.02f, 0.05f };
                for (int i = 0; i < 3; i++)
                {
                    int id = seed + (s + 2) * 19 + i * 7;
                    float dx = -s * (segLen - i * 0.04f);
                    float dy = drops[i] + V(id, -0.02f, 0.02f);
                    float dz = outDir * zFlutters[i] + V(id + 2, -0.015f, 0.015f);
                    Vector3 next = cur + new Vector3(dx, dy, dz);
                    Vector3 d = next - cur;
                    float len = d.magnitude;
                    float yaw = Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg;
                    float roll = Mathf.Asin(Mathf.Clamp(d.y / len, -1f, 1f)) * Mathf.Rad2Deg;
                    Quaternion rot = Quaternion.Euler(V(id + 4, -14f, 14f), -yaw, roll);
                    k.Box(_hazard, (cur + next) * 0.5f, new Vector3(len + 0.01f, 0.088f - i * 0.008f, 0.014f), 0.003f, rot);
                    cur = next;
                }
            }
        }

        private static void BridgeMend(PropKit k, float seed)
        {
            int s0 = Mathf.RoundToInt(Mathf.Abs(seed)) + 17;

            // Two fresh light beams underneath filling z = -1.6 to +1.6, plus cross struts
            for (int s = -1; s <= 1; s += 2)
                k.Cyl(_woodLight, new Vector3(s * 1.15f, -0.20f, -1.60f), new Vector3(s * 1.15f, -0.20f, 1.60f), 0.155f, 0.15f, 10, 0.02f);
            foreach (float cz in new[] { -0.82f, 0.82f })
                k.Cyl(_woodLight, new Vector3(-1.15f, -0.22f, cz), new Vector3(1.15f, -0.22f, cz), 0.068f, 0.068f, 6, 0.01f);

            // 9 new pale planks nailed slightly crooked, with brass nail heads and one small paw stencil
            for (int i = 0; i < 9; i++)
            {
                float z = -1.36f + i * 0.34f;
                float xOff = V(i * 11 + s0, -0.07f, 0.07f);
                float yCenter = -0.033f + V(i * 3 + s0, -0.008f, 0.008f);
                float thick = 0.076f;
                float w = 3.46f + V(i * 5 + s0, -0.10f, 0.12f);
                float yaw = V(i * 7 + s0, -3.4f, 3.4f);
                Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
                Vector3 c = new Vector3(xOff, yCenter, z);
                k.Box(_woodLight, c, new Vector3(w, thick, 0.305f), 0.016f, rot);

                float topY = yCenter + thick * 0.5f;
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int n = -1; n <= 1; n += 2)
                    {
                        Vector3 localNail = new Vector3(s * 1.15f - xOff + V(i * 17 + s * 3 + n, -0.04f, 0.04f), 0f, n * 0.075f);
                        Vector3 np = c + rot * localNail;
                        np.y = topY;
                        k.Cyl(_brass, np + Vector3.down * 0.002f, np + Vector3.up * 0.012f, 0.024f, 0.022f, 6, 0.003f);
                    }
                }

                if (i == 4)
                {
                    Vector3 pawPos = c + rot * new Vector3(0.42f, 0f, 0.01f);
                    pawPos.y = topY + 0.009f;
                    k.Picture(_stencilPaw, pawPos, 0.28f, 0.28f, Quaternion.Euler(90f, yaw - 16f, 0f));
                }
            }

            // New curb logs, mid posts with knee braces, and new handrail pieces at the same height as Bridge (0.78 / 0.85)
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_woodLight, new Vector3(s * 1.68f, 0.07f, -1.56f), new Vector3(s * 1.68f, 0.07f, 1.56f), 0.072f, 0.07f, 8, 0.01f);
                k.Cyl(_woodLight, new Vector3(s * 1.88f, 0.78f, -1.60f), new Vector3(s * 1.88f, 0.78f, 1.60f), 0.048f, 0.048f, 8, 0.01f);
                k.Cyl(_woodLight, new Vector3(s * 1.88f, -0.22f, 0f), new Vector3(s * 1.88f, 0.85f, 0f), 0.088f, 0.078f, 8, 0.016f);
                k.Cyl(_woodLight, new Vector3(s * 1.20f, -0.22f, 0f), new Vector3(s * 1.86f, 0.28f, 0f), 0.052f, 0.048f, 6, 0.01f);

                // Rope lashings on the mid post
                k.Ring(_sack, new Vector3(s * 1.88f, 0.04f, 0f), Vector3.up, 0.102f, 0.022f, 10);
                k.Ring(_sack, new Vector3(s * 1.88f, 0.76f, 0f), Vector3.up, 0.095f, 0.022f, 10);

                // Rope bindings splicing fresh beams, curbs and handrails to the old ends
                for (int end = -1; end <= 1; end += 2)
                {
                    k.Ring(_sack, new Vector3(s * 1.15f, -0.20f, end * 1.54f), Vector3.forward, 0.175f, 0.026f, 12);
                    k.Ring(_sack, new Vector3(s * 1.15f, -0.20f, end * 1.44f), Vector3.forward, 0.175f, 0.026f, 12);
                    k.Ring(_sack, new Vector3(s * 1.68f, 0.07f, end * 1.48f), Vector3.forward, 0.088f, 0.020f, 10);
                    k.Ring(_sack, new Vector3(s * 1.88f, 0.78f, end * 1.54f), Vector3.forward, 0.068f, 0.022f, 10);
                }
            }
        }

        // ------------------------------------------------------------------ bear traps

        private static void TrapOpen(PropKit k)
        {
            TrapChassis(k, false);
            TrapJaw(k, -1, 0f);
            TrapJaw(k, 1, 0f);

            // Fish-shaped bait resting on the central pressure plate (max y <= 0.13)
            k.Ball(_ice, new Vector3(-0.02f, 0.098f, 0f), new Vector3(0.20f, 0.052f, 0.098f), 8);
            k.Box(_ice, new Vector3(0.10f, 0.096f, 0f), new Vector3(0.064f, 0.018f, 0.084f), 0.005f, Quaternion.Euler(0f, 45f, 0f));
            k.Box(_steel, new Vector3(-0.01f, 0.122f, 0.004f), new Vector3(0.07f, 0.014f, 0.022f), 0.004f);
            k.Ball(_dark, new Vector3(-0.082f, 0.112f, -0.026f), Vector3.one * 0.018f, 6);
        }

        private static void TrapShut(PropKit k)
        {
            TrapChassis(k, true);
            TrapJaw(k, -1, 82f);
            TrapJaw(k, 1, 82f);
        }

        private static void TrapChassis(PropKit k, bool shut)
        {
            // Main steel base crossbar, hinge lugs and brass hinge pins
            k.Box(_dark, new Vector3(0f, 0.022f, 0f), new Vector3(0.74f, 0.044f, 0.082f), 0.01f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_dark, new Vector3(s * 0.34f, 0.046f, 0f), new Vector3(0.068f, 0.092f, 0.108f), 0.012f);
                k.Cyl(_brass, new Vector3(s * 0.34f, 0.060f, -0.062f), new Vector3(s * 0.34f, 0.060f, 0.062f), 0.020f, 0.020f, 8, 0.004f);

                // Side leaf V-springs (flat when open, sprung higher when shut), total width 0.95 m
                k.Box(_rust, new Vector3(s * 0.40f, 0.026f, 0f), new Vector3(0.11f, 0.022f, 0.088f), 0.006f);
                k.Cyl(_rust, new Vector3(s * 0.452f, 0.038f, -0.044f), new Vector3(s * 0.452f, 0.038f, 0.044f), 0.023f, 0.023f, 8, 0.004f);
                float topY = shut ? 0.092f : 0.062f;
                float tiltZ = shut ? s * 32f : s * 14f;
                k.Box(_steel, new Vector3(s * 0.398f, topY, 0f), new Vector3(0.115f, 0.020f, 0.076f), 0.006f, Quaternion.Euler(0f, 0f, tiltZ));
            }

            // Round pressure plate and trigger dog
            float panY = shut ? 0.044f : 0.052f;
            k.Box(_steel, new Vector3(0f, panY, 0.06f), new Vector3(0.038f, 0.018f, 0.22f), 0.004f);
            k.Cyl(_steel, new Vector3(0f, panY, 0f), new Vector3(0f, panY + 0.022f, 0f), 0.165f, 0.16f, 14, 0.007f);
            k.Ring(_brass, new Vector3(0f, panY + 0.024f, 0f), Vector3.up, 0.142f, 0.010f, 14);

            // Short iron chain curving out to a ground peg inside the 0.95 m footprint
            Vector3[] links =
            {
                new Vector3(-0.42f, 0.032f, -0.09f),
                new Vector3(-0.43f, 0.024f, -0.17f),
                new Vector3(-0.41f, 0.024f, -0.25f),
                new Vector3(-0.37f, 0.028f, -0.31f),
                new Vector3(-0.34f, 0.044f, -0.34f)
            };
            for (int i = 0; i < links.Length; i++)
            {
                Vector3 axis = i % 2 == 0 ? Vector3.up : new Vector3(0.8f, 0.15f, -0.6f).normalized;
                k.Ring(i % 2 == 0 ? _dark : _rust, links[i], axis, 0.026f, 0.008f, 8);
            }
            k.Cyl(_woodDark, new Vector3(-0.32f, -0.02f, -0.33f), new Vector3(-0.35f, 0.138f, -0.36f), 0.025f, 0.029f, 7, 0.006f);
            k.Cyl(_rust, new Vector3(-0.328f, 0.032f, -0.338f), new Vector3(-0.336f, 0.062f, -0.346f), 0.033f, 0.033f, 7, 0.004f);
        }

        private static void TrapJaw(PropKit k, int side, float liftDeg)
        {
            const float radius = 0.34f;
            const float pivotY = 0.060f;
            Quaternion lift = Quaternion.Euler(-side * liftDeg, 0f, 0f);
            Vector3 pivot = new Vector3(0f, pivotY, 0f);
            Vector3 toothDir = lift * Vector3.up;

            // Semicircular steel jaw bar and thin outer amber warning paint ring
            const int segs = 8;
            for (int i = 0; i < segs; i++)
            {
                float a0 = i * Mathf.PI / segs;
                float a1 = (i + 1) * Mathf.PI / segs;
                Vector3 p0 = pivot + lift * new Vector3(Mathf.Cos(a0) * radius, 0f, side * Mathf.Sin(a0) * radius);
                Vector3 p1 = pivot + lift * new Vector3(Mathf.Cos(a1) * radius, 0f, side * Mathf.Sin(a1) * radius);
                k.Cyl(_steel, p0, p1, 0.016f, 0.016f, 8, 0.003f);

                float rPaint = radius + 0.022f;
                Vector3 q0 = pivot + lift * new Vector3(Mathf.Cos(a0) * rPaint, 0.010f, side * Mathf.Sin(a0) * rPaint);
                Vector3 q1 = pivot + lift * new Vector3(Mathf.Cos(a1) * rPaint, 0.010f, side * Mathf.Sin(a1) * rPaint);
                k.Cyl(DistrictBuilder._amber, q0, q1, 0.009f, 0.009f, 6, 0.002f);
            }

            // 7 bright steel teeth staggered between the two halves so they interlock when shut
            for (int t = 0; t < 7; t++)
            {
                float a = (t + (side < 0 ? 0.65f : 1.0f)) * Mathf.PI / 7.65f;
                Vector3 foot = pivot + lift * new Vector3(Mathf.Cos(a) * radius, 0.012f, side * Mathf.Sin(a) * radius);
                k.Cyl(_steel, foot, foot + toothDir * 0.072f, 0.019f, 0.003f, 5, 0.002f);
            }
        }

        // ------------------------------------------------------------------ fern thicket

        private static void Thicket(PropKit k, int kind)
        {
            int s0 = Mathf.Abs(kind) * 53 + 11;

            // 8 fern tufts framing the perimeter (3.4 x 3.0 m), lower on the south side so the cat stays half visible
            for (int t = 0; t < 8; t++)
            {
                float ang = t * 45f + kind * 14f + V(s0 + t * 7, -9f, 9f);
                float rad = ang * Mathf.Deg2Rad;
                float x = Mathf.Cos(rad) * (0.96f + V(s0 + t * 11, -0.06f, 0.06f));
                float z = Mathf.Sin(rad) * (0.78f + V(s0 + t * 13, -0.05f, 0.05f));
                bool southFront = z < -0.28f;
                float scale = southFront ? V(s0 + t * 17, 0.72f, 0.85f) : V(s0 + t * 17, 0.96f, 1.08f);
                ThicketFern(k, new Vector3(x, 0f, z), s0 + t * 31, 5, scale, !southFront);
            }

            // 3 smaller inner tufts leaving the very middle open and airy
            for (int t = 0; t < 3; t++)
            {
                float ang = t * 120f + 35f + kind * 37f + V(s0 + t * 19, -14f, 14f);
                float rad = ang * Mathf.Deg2Rad;
                float x = Mathf.Cos(rad) * V(s0 + t * 23, 0.38f, 0.54f);
                float z = Mathf.Sin(rad) * V(s0 + t * 29, 0.30f, 0.44f);
                ThicketFern(k, new Vector3(x, 0f, z), s0 + 400 + t * 27, 4, V(s0 + t * 37, 0.62f, 0.74f), false);
            }

            // 16 reed stalks clustered in 4 edge clumps (height 0.62..0.83 <= 0.85 m)
            float[] clumpAng = { 22f, 76f, 138f, 206f };
            for (int c = 0; c < 4; c++)
            {
                float a0 = (clumpAng[c] + kind * 28f) * Mathf.Deg2Rad;
                Vector3 basePos = new Vector3(Mathf.Cos(a0) * 1.12f, 0f, Mathf.Sin(a0) * 0.92f);
                for (int r = 0; r < 4; r++)
                {
                    int id = s0 + 700 + c * 17 + r * 5;
                    float oa = r * 1.57f + V(id, -0.4f, 0.4f);
                    Vector3 foot = basePos + new Vector3(Mathf.Cos(oa) * 0.10f, 0f, Mathf.Sin(oa) * 0.10f);
                    Vector3 tip = foot + new Vector3(Mathf.Cos(oa) * V(id + 2, 0.08f, 0.18f), V(id + 4, 0.62f, 0.83f), Mathf.Sin(oa) * V(id + 6, 0.08f, 0.18f));
                    k.Cyl((c + r) % 2 == 0 ? _leafWarm : _leaf, foot, tip, 0.015f, 0.005f, 5, 0.002f);
                }
            }

            // Light grass/reed blades and warm sunlit accent leaves around the edge and floor
            for (int b = 0; b < 36; b++)
            {
                int id = s0 + 900 + b * 7;
                float a = b * 10f + V(id, -8f, 8f);
                float rad = a * Mathf.Deg2Rad;
                float ring = b % 4 == 0 ? V(id + 1, 0.40f, 0.75f) : V(id + 1, 0.82f, 1.32f);
                Vector3 foot = new Vector3(Mathf.Cos(rad) * ring, 0f, Mathf.Sin(rad) * ring * 0.84f);
                Vector3 tip = foot + new Vector3(Mathf.Cos(rad) * 0.16f, V(id + 3, 0.34f, 0.74f), Mathf.Sin(rad) * 0.16f);
                k.Blade(b % 3 == 0 ? _leafWarm : _leaf, foot, tip, 0.055f);
            }
            for (int l = 0; l < 28; l++)
            {
                int id = s0 + 1200 + l * 9;
                float a = l * 13f + V(id, -10f, 10f);
                float rad = a * Mathf.Deg2Rad;
                float r = V(id + 1, 0.45f, 1.24f);
                Vector3 stem = new Vector3(Mathf.Cos(rad) * r, V(id + 2, 0.18f, 0.56f), Mathf.Sin(rad) * r * 0.82f);
                Vector3 along = new Vector3(Mathf.Cos(rad) * 0.28f, V(id + 3, 0.04f, 0.16f), Mathf.Sin(rad) * 0.28f);
                Vector3 normal = new Vector3(Mathf.Cos(rad) * 0.18f, 1f, Mathf.Sin(rad) * 0.18f - 0.15f).normalized;
                k.Leaf(l % 2 == 0 ? _leafWarm : _leaf, stem, along, normal, V(id + 4, 0.11f, 0.18f));
            }
        }

        private static void ThicketFern(PropKit k, Vector3 root, int seed, int fronds, float scale, bool tall)
        {
            float[] len = tall ? new[] { 0.38f, 0.38f, 0.28f } : new[] { 0.26f, 0.28f, 0.22f };
            float[] wid = { 0.09f, 0.16f, 0.095f };
            float[] pit = tall ? new[] { -75f, -48f, -10f } : new[] { -56f, -22f, 14f };

            for (int f = 0; f < fronds; f++)
            {
                float yaw = f * (360f / fronds) + V(seed + f * 7, -18f, 18f);
                float fScale = scale * V(seed + f * 11, 0.90f, 1.04f);
                float roll = V(seed + f * 13, -12f, 12f);
                Material mat = (f + seed) % 3 == 0 ? _leafWarm : _leaf;

                Vector3 p = root + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0.02f, 0.03f);
                for (int s = 0; s < 3; s++)
                {
                    float sl = len[s] * fScale;
                    Quaternion rot = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(pit[s], 0f, roll);
                    Vector3 dir = rot * Vector3.forward;
                    Material sm = s == 2 && (f % 2 == 0) ? _leafWarm : mat;
                    k.Box(sm, p + dir * (sl * 0.5f), new Vector3(wid[s], 0.014f - s * 0.0015f, sl), 0.004f, rot);
                    p += dir * (sl * 0.90f);
                }
            }
        }

        // ------------------------------------------------------------------ dry twig patch

        private static void TwigPatch(PropKit k, int kind)
        {
            int s0 = (Mathf.Abs(kind) & 1) * 97 + 13;

            // Subtle dead-leaf floor wash underneath (y = 0.008) to tie the dry patch together
            k.Picture(_leaves, new Vector3(0f, 0.008f, 0f), 2.3f, 1.9f, Quaternion.Euler(90f, kind * 65f + 18f, 0f));

            // 30 thin crossing dry sticks (Cyl sides 5) differing in length, thickness and height (max y <= 0.135)
            for (int i = 0; i < 30; i++)
            {
                int id = s0 + i * 17;
                bool major = i < 6;
                bool small = i >= 20;
                float len = major ? V(id, 0.88f, 1.32f) : small ? V(id, 0.26f, 0.48f) : V(id, 0.48f, 0.84f);
                float r0 = major ? V(id + 1, 0.021f, 0.030f) : small ? V(id + 1, 0.009f, 0.013f) : V(id + 1, 0.013f, 0.020f);
                float r1 = r0 * V(id + 2, 0.42f, 0.68f);

                float ang = i * 37f + V(id + 3, -22f, 22f);
                float rad = ang * Mathf.Deg2Rad;
                Vector3 dir = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad));

                float maxX = Mathf.Max(0.15f, 1.44f - Mathf.Abs(dir.x) * len * 0.5f);
                float maxZ = Mathf.Max(0.15f, 1.14f - Mathf.Abs(dir.z) * len * 0.5f);
                float cx = V(id + 4, -maxX, maxX);
                float cz = V(id + 5, -maxZ, maxZ);

                float y0 = major ? V(id + 6, 0.020f, 0.038f) : small ? V(id + 6, 0.024f, 0.088f) : V(id + 6, 0.022f, 0.068f);
                float y1 = major ? V(id + 7, 0.026f, 0.072f) : small ? V(id + 7, 0.032f, 0.112f) : V(id + 7, 0.030f, 0.098f);

                Vector3 from = new Vector3(cx - dir.x * len * 0.5f, y0, cz - dir.z * len * 0.5f);
                Vector3 to = new Vector3(cx + dir.x * len * 0.5f, y1, cz + dir.z * len * 0.5f);
                Material mat = (i + kind) % 3 == 0 ? _woodDark : _woodLight;
                k.Cyl(mat, from, to, r0, r1, 5, 0.004f);

                // Short dry side-prong on the 6 major branches so they read as snapped boughs
                if (major)
                {
                    Vector3 forkBase = Vector3.Lerp(from, to, V(id + 8, 0.35f, 0.68f));
                    float forkAng = rad + (i % 2 == 0 ? 0.65f : -0.65f);
                    float forkLen = V(id + 9, 0.24f, 0.38f);
                    Vector3 forkTip = new Vector3(
                        Mathf.Clamp(forkBase.x + Mathf.Cos(forkAng) * forkLen, -1.44f, 1.44f),
                        Mathf.Min(0.115f, forkBase.y + V(id + 10, 0.018f, 0.048f)),
                        Mathf.Clamp(forkBase.z + Mathf.Sin(forkAng) * forkLen, -1.14f, 1.14f));
                    if ((forkTip - forkBase).sqrMagnitude > 0.02f)
                        k.Cyl(_woodLight, forkBase, forkTip, r0 * 0.58f, r1 * 0.45f, 5, 0.003f);
                }
            }

            // 12 dry bark flakes scattered across the patch
            for (int b = 0; b < 12; b++)
            {
                int id = s0 + 600 + b * 11;
                Vector3 p = new Vector3(V(id, -1.28f, 1.28f), V(id + 1, 0.018f, 0.036f), V(id + 2, -0.98f, 0.98f));
                Quaternion rot = Quaternion.Euler(V(id + 3, -14f, 14f), V(id + 4, 0f, 360f), V(id + 5, -14f, 14f));
                Material m = b % 3 == 0 ? _earth : b % 3 == 1 ? _woodDark : _woodFloor;
                k.Box(m, p, new Vector3(V(id + 6, 0.13f, 0.25f), 0.016f, V(id + 7, 0.055f, 0.095f)), 0.005f, rot);
            }

            // Curled dry dead leaves (14 thin 3D leaves + 20 crisp flat leaves)
            for (int l = 0; l < 14; l++)
            {
                int id = s0 + 800 + l * 13;
                Vector3 p = new Vector3(V(id, -1.32f, 1.32f), V(id + 1, 0.018f, 0.048f), V(id + 2, -1.02f, 1.02f));
                Quaternion rot = Quaternion.Euler(V(id + 3, -22f, 22f), V(id + 4, 0f, 360f), V(id + 5, -18f, 18f));
                Material m = l % 4 == 0 ? _rustPaint : l % 3 == 0 ? _leafWarm : l % 2 == 0 ? _card : _sack;
                k.Box(m, p, new Vector3(V(id + 6, 0.11f, 0.18f), 0.009f, V(id + 7, 0.065f, 0.105f)), 0.003f, rot);
            }
            for (int l = 0; l < 20; l++)
            {
                int id = s0 + 1050 + l * 9;
                float a = V(id, 0f, Mathf.PI * 2f);
                float len = V(id + 1, 0.11f, 0.19f);
                Vector3 stem = new Vector3(V(id + 2, -1.26f, 1.26f), V(id + 3, 0.018f, 0.052f), V(id + 4, -0.98f, 0.98f));
                Vector3 along = new Vector3(Mathf.Cos(a) * len, V(id + 5, -0.01f, 0.025f), Mathf.Sin(a) * len);
                Vector3 normal = new Vector3(V(id + 6, -0.25f, 0.25f), 1f, V(id + 7, -0.35f, 0.15f)).normalized;
                Material m = l % 3 == 0 ? _card : l % 3 == 1 ? _sack : _leafWarm;
                k.Leaf(m, stem, along, normal, V(id + 8, 0.07f, 0.12f));
            }
        }
    }
}
#endif
