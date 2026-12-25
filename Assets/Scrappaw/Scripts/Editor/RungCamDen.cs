#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ helpers

        private static void DenBone(PropKit k, Vector3 p, float len, Quaternion rot, Material mat)
        {
            float hl = len * 0.44f, r = len * 0.085f, kb = len * 0.155f;
            k.Cyl(mat, p + rot * new Vector3(-hl, 0f, 0f), p + rot * new Vector3(hl, 0f, 0f), r, r, 7, 0.004f);
            for (int e = -1; e <= 1; e += 2)
                for (int s = -1; s <= 1; s += 2)
                    k.Ball(mat, p + rot * new Vector3(e * hl, 0f, s * kb * 0.42f), Vector3.one * kb, 6);
        }

        private static void DenFishBone(PropKit k, Vector3 p, float len, Quaternion rot)
        {
            float hl = len * 0.42f;
            k.Cyl(_paper, p + rot * new Vector3(-hl, 0f, 0f), p + rot * new Vector3(hl, 0f, 0f), 0.011f, 0.009f, 6, 0.003f);
            for (int i = -1; i <= 1; i++)
                k.Cyl(_paper, p + rot * new Vector3(i * len * 0.15f, 0f, -len * 0.18f), p + rot * new Vector3(i * len * 0.15f, 0f, len * 0.18f), 0.008f, 0.008f, 5, 0.002f);
            k.Ball(_cream, p + rot * new Vector3(-hl - 0.02f, 0.008f, 0f), new Vector3(len * 0.22f, len * 0.13f, len * 0.20f), 6);
            k.Box(_paper, p + rot * new Vector3(hl + 0.02f, 0f, 0f), new Vector3(len * 0.16f, 0.014f, len * 0.24f), 0.004f, rot * Quaternion.Euler(0f, 45f, 0f));
        }

        private static void DenFern(PropKit k, Vector3 p, int seed, float scale)
        {
            for (int f = 0; f < 5; f++)
            {
                float yaw = f * 72f + V(seed + f * 7, -18f, 18f);
                Quaternion rot = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(V(seed + f * 11, -36f, -14f), 0f, 0f);
                Vector3 along = rot * new Vector3(0f, 0f, V(seed + f * 13, 0.40f, 0.56f) * scale);
                Vector3 norm = (rot * Vector3.up + Vector3.up * 0.4f).normalized;
                k.Leaf(f % 2 == 0 ? _leafDeep : _leaf, p + Vector3.up * 0.04f, along, norm, 0.16f * scale);
            }
        }

        private static void DenLog(PropKit k, Vector3 a, Vector3 b, float r, float rTo = -1f, int sides = 10)
        {
            if (rTo < 0f) rTo = r;
            Vector3 d = (b - a).normalized;
            k.Cyl(_bark, a, b, r, rTo, sides, 0.016f);
            k.Cyl(_woodLight, a - d * 0.006f, a + d * 0.012f, r * 0.86f, r * 0.86f, sides, 0.004f);
            k.Cyl(_woodLight, b - d * 0.012f, b + d * 0.006f, rTo * 0.86f, rTo * 0.86f, sides, 0.004f);
        }

        private static void DenAxe(PropKit k, Vector3 headPos, Quaternion rot, float handleLen)
        {
            Vector3 grip = headPos + rot * new Vector3(0f, -handleLen, 0f);
            k.Cyl(_woodLight, grip, headPos + rot * new Vector3(0f, 0.08f, 0f), 0.024f, 0.020f, 8, 0.006f);
            k.Cyl(_fabricRust, Vector3.Lerp(grip, headPos, 0.08f), Vector3.Lerp(grip, headPos, 0.28f), 0.027f, 0.025f, 8, 0.004f);
            k.Box(_rust, headPos + rot * new Vector3(-0.02f, 0.01f, 0f), new Vector3(0.11f, 0.085f, 0.050f), 0.012f, rot);
            k.Box(_steel, headPos + rot * new Vector3(0.065f, 0.01f, 0f), new Vector3(0.11f, 0.135f, 0.022f), 0.008f, rot * Quaternion.Euler(0f, 0f, -6f));
        }

        // ------------------------------------------------------------------ timber yard & beast den

        private static void BeastDen(PropKit k)
        {
            // Rock horseshoe around north, west and east; inner x[-2.5..2.5], z[-4..1.5] stays strictly empty
            Vector3[] rPos =
            {
                new Vector3(-4.45f, 0.52f, -2.55f), new Vector3(-4.80f, 1.02f, -0.95f),
                new Vector3(-4.50f, 1.38f,  0.80f), new Vector3(-4.25f, 1.56f,  2.35f),
                new Vector3( 4.40f, 0.56f, -2.45f), new Vector3( 4.75f, 1.06f, -0.85f),
                new Vector3( 4.55f, 1.40f,  0.85f), new Vector3( 4.25f, 1.54f,  2.35f),
                new Vector3(-5.55f, 0.44f, -1.55f), new Vector3(-5.55f, 0.64f,  0.75f),
                new Vector3( 5.55f, 0.48f, -1.35f), new Vector3( 5.50f, 0.68f,  0.90f),
                new Vector3(-2.95f, 1.24f,  2.74f), new Vector3( 2.95f, 1.24f,  2.74f),
                new Vector3(-2.30f, 2.34f,  2.72f), new Vector3( 0.00f, 2.50f,  2.74f),
                new Vector3( 2.32f, 2.32f,  2.70f), new Vector3(-1.25f, 1.32f,  3.26f),
                new Vector3( 1.25f, 1.35f,  3.26f), new Vector3(-3.75f, 2.28f,  1.65f),
                new Vector3( 3.75f, 2.26f,  1.70f)
            };
            Vector3[] rSize =
            {
                new Vector3(2.25f, 1.28f, 1.95f), new Vector3(2.55f, 2.10f, 2.45f),
                new Vector3(2.70f, 2.52f, 2.45f), new Vector3(2.45f, 2.60f, 2.30f),
                new Vector3(2.20f, 1.34f, 1.95f), new Vector3(2.55f, 2.15f, 2.45f),
                new Vector3(2.65f, 2.55f, 2.45f), new Vector3(2.45f, 2.58f, 2.30f),
                new Vector3(1.40f, 1.05f, 1.65f), new Vector3(1.45f, 1.45f, 1.85f),
                new Vector3(1.40f, 1.10f, 1.65f), new Vector3(1.50f, 1.48f, 1.80f),
                new Vector3(1.92f, 2.15f, 1.72f), new Vector3(1.92f, 2.15f, 1.72f),
                new Vector3(2.68f, 1.52f, 1.70f), new Vector3(3.08f, 1.32f, 1.72f),
                new Vector3(2.68f, 1.52f, 1.68f), new Vector3(2.75f, 2.45f, 1.12f),
                new Vector3(2.75f, 2.48f, 1.12f), new Vector3(1.75f, 1.45f, 1.70f),
                new Vector3(1.75f, 1.42f, 1.70f)
            };
            for (int i = 0; i < rPos.Length; i++)
                k.Lump(_rock, rPos[i], rSize[i], 11f + i * 3.7f, 0.135f, 9, Quaternion.Euler(0f, V(i * 5 + 1, -24f, 24f), 0f));

            // Deep dark cave interior at the north arch (z > 1.5)
            k.Box(_void, new Vector3(0f, 1.08f, 2.68f), new Vector3(3.80f, 2.05f, 0.42f), 0.08f);
            k.Box(_void, new Vector3(0f, 0.015f, 2.32f), new Vector3(3.55f, 0.02f, 0.98f), 0.005f);

            // Hanging roots draping over the north stone brow
            float[] rx = { -2.20f, -1.05f, -0.15f, 0.85f, 2.05f };
            for (int i = 0; i < rx.Length; i++)
            {
                float drop = V(i * 9 + 2, 1.55f, 2.02f);
                float bend = V(i * 9 + 3, -0.18f, 0.18f);
                k.Tube(_bark, 0.052f - (i % 2) * 0.01f,
                    new Vector3(rx[i], 2.95f, 2.52f),
                    new Vector3(rx[i] + bend * 0.5f, 2.48f, 2.05f),
                    new Vector3(rx[i] + bend, drop, 1.94f));
            }
            k.Tube(_bark, 0.075f, new Vector3(-3.65f, 2.65f, 1.95f), new Vector3(-3.20f, 1.75f, 1.55f), new Vector3(-3.35f, 0.25f, 1.20f));
            k.Tube(_bark, 0.070f, new Vector3(3.65f, 2.62f, 1.98f), new Vector3(3.18f, 1.68f, 1.62f), new Vector3(3.32f, 0.22f, 1.25f));

            // Moss cushions along upper ledges and flank rocks
            Vector3[] moss =
            {
                new Vector3(-1.35f, 3.06f, 2.58f), new Vector3(0.45f, 3.12f, 2.64f), new Vector3(2.15f, 2.96f, 2.56f),
                new Vector3(-3.65f, 2.48f, 0.95f), new Vector3(3.68f, 2.42f, 1.05f), new Vector3(-3.75f, 1.02f, -2.05f),
                new Vector3(3.70f, 1.08f, -1.95f), new Vector3(-4.15f, 1.88f, -0.75f), new Vector3(4.15f, 1.92f, -0.65f)
            };
            for (int i = 0; i < moss.Length; i++)
                k.Lump(i % 3 == 0 ? _leaf : _leafDeep, moss[i], new Vector3(V(i * 7 + 1, 0.72f, 1.22f), 0.24f, V(i * 7 + 2, 0.62f, 1.05f)), 40f + i, 0.16f, 7);

            // Dry grass nest tucked against the north back wall (z > 1.55) and gnawed bones
            for (int i = 0; i < 6; i++)
            {
                float a = i * 60f + 15f;
                Vector3 np = new Vector3(-0.35f + Mathf.Cos(a * Mathf.Deg2Rad) * 0.68f, 0.08f, 2.02f + Mathf.Sin(a * Mathf.Deg2Rad) * 0.24f);
                k.Box(_sack, np, new Vector3(0.62f, 0.14f, 0.34f), 0.055f, Quaternion.Euler(0f, -a + 18f, V(i * 4, -5f, 5f)));
            }
            k.Ball(_sack, new Vector3(-0.35f, 0.05f, 2.04f), new Vector3(1.38f, 0.12f, 0.56f), 8);
            DenBone(k, new Vector3(0.82f, 0.05f, 1.96f), 0.38f, Quaternion.Euler(0f, 26f, 0f), _cream);
            DenBone(k, new Vector3(-1.38f, 0.05f, 1.88f), 0.32f, Quaternion.Euler(0f, -42f, 0f), _cream);
            DenBone(k, new Vector3(1.26f, 0.05f, 2.14f), 0.28f, Quaternion.Euler(0f, 74f, 0f), _cream);
            DenBone(k, new Vector3(-3.08f, 0.05f, -2.55f), 0.34f, Quaternion.Euler(0f, -18f, 0f), _cream);
            DenBone(k, new Vector3(3.04f, 0.05f, -2.28f), 0.30f, Quaternion.Euler(0f, 38f, 0f), _cream);

            // Ferns and grass tufts around the outer rock skirts
            Vector3[] ferns = { new Vector3(-3.35f, 0f, -3.15f), new Vector3(3.30f, 0f, -3.10f), new Vector3(-5.65f, 0f, -2.55f), new Vector3(5.60f, 0f, -2.30f) };
            for (int i = 0; i < ferns.Length; i++) DenFern(k, ferns[i], 200 + i * 29, 0.95f);
            Vector3[] tufts =
            {
                new Vector3(-3.25f, 0f, -3.45f), new Vector3(3.18f, 0f, -3.42f), new Vector3(-5.85f, 0f, -0.35f),
                new Vector3(5.82f, 0f, -0.25f), new Vector3(-3.15f, 0f, -1.65f), new Vector3(3.15f, 0f, -1.55f)
            };
            for (int i = 0; i < tufts.Length; i++) Tuft(k, tufts[i], 300 + i * 17, V(i * 3 + 1, 0.34f, 0.50f), 0.16f);
        }

        private static void BoneHeap(PropKit k)
        {
            // Low dirt mound and dry leaf bed inside 1.6 x 1.2 m footprint, height <= 0.5 m
            k.Picture(_leaves, new Vector3(0f, 0.012f, 0f), 1.25f, 0.92f, Quaternion.Euler(90f, 14f, 0f));
            k.Lump(_dirt, new Vector3(0f, 0.07f, 0.03f), new Vector3(1.16f, 0.24f, 0.84f), 5.2f, 0.14f, 8);
            k.Lump(_earth, new Vector3(-0.12f, 0.12f, 0.08f), new Vector3(0.76f, 0.22f, 0.58f), 8.4f, 0.15f, 7);
            for (int i = 0; i < 4; i++)
                k.Box(_sack, new Vector3(V(i * 5 + 1, -0.34f, 0.34f), 0.16f, V(i * 5 + 2, -0.20f, 0.24f)), new Vector3(0.32f, 0.04f, 0.14f), 0.015f, Quaternion.Euler(V(i * 5 + 3, -14f, 14f), i * 48f, 0f));

            // Toy-style piled dog bones (no gore)
            Vector3[] bPos =
            {
                new Vector3(-0.18f, 0.24f,  0.14f), new Vector3( 0.16f, 0.22f,  0.18f),
                new Vector3( 0.02f, 0.34f,  0.04f), new Vector3(-0.24f, 0.30f, -0.02f),
                new Vector3( 0.22f, 0.28f, -0.04f), new Vector3(-0.04f, 0.40f,  0.12f),
                new Vector3( 0.04f, 0.14f, -0.28f)
            };
            Vector3[] bRot =
            {
                new Vector3(12f,  28f,  18f), new Vector3(-16f, -34f, -14f),
                new Vector3( 8f,  72f, -22f), new Vector3( 22f, -12f,  26f),
                new Vector3(-18f, 44f, -16f), new Vector3(-10f,  16f,   8f),
                new Vector3( 4f, -24f,   4f)
            };
            for (int i = 0; i < bPos.Length; i++)
                DenBone(k, bPos[i], V(i * 7 + 1, 0.28f, 0.38f), Quaternion.Euler(bRot[i]), i % 3 == 0 ? _paper : _cream);

            // Three cartoon fish skeletons on top and front
            DenFishBone(k, new Vector3(-0.08f, 0.38f, -0.08f), 0.32f, Quaternion.Euler(18f, 22f, -14f));
            DenFishBone(k, new Vector3( 0.28f, 0.18f,  0.22f), 0.28f, Quaternion.Euler(-12f, -48f, 10f));
            DenFishBone(k, new Vector3(-0.42f, 0.05f,  0.16f), 0.26f, Quaternion.Euler(0f, 64f, 0f));

            // Torn old boot tossed on the front-west side
            Vector3 sh = new Vector3(-0.42f, 0.08f, -0.22f);
            Quaternion sr = Quaternion.Euler(8f, 34f, -72f);
            k.Box(_rubber, sh + sr * new Vector3(0f, -0.045f, 0f), new Vector3(0.13f, 0.036f, 0.30f), 0.014f, sr);
            k.Box(_rubber, sh + sr * new Vector3(0f, -0.065f, -0.11f), new Vector3(0.12f, 0.024f, 0.11f), 0.008f, sr * Quaternion.Euler(24f, 0f, 0f));
            k.Box(_fabricGrey, sh + sr * new Vector3(0f, 0.03f, -0.02f), new Vector3(0.12f, 0.10f, 0.25f), 0.035f, sr);
            k.Box(_void, sh + sr * new Vector3(0f, -0.02f, -0.12f), new Vector3(0.09f, 0.032f, 0.05f), 0.006f, sr);
            k.Cyl(_fabricGrey, sh + sr * new Vector3(0f, 0.04f, 0.06f), sh + sr * new Vector3(0f, 0.22f, 0.06f), 0.062f, 0.068f, 8, 0.012f);
            k.Tube(_sack, 0.008f, sh + new Vector3(0.04f, 0.04f, -0.05f), sh + new Vector3(0.14f, -0.04f, -0.10f), sh + new Vector3(0.22f, -0.05f, -0.04f));

            // Crushed open fish tin on the front-east side
            Vector3 cn = new Vector3(0.42f, 0.08f, -0.20f);
            Quaternion cr = Quaternion.Euler(78f, -32f, 0f);
            k.Hollow(_steel, cn + cr * new Vector3(0f, -0.08f, 0f), cn + cr * new Vector3(0f, 0.08f, 0f), 0.082f, 0.072f, 12);
            k.Cyl(_teal, cn + cr * new Vector3(0f, -0.055f, 0f), cn + cr * new Vector3(0f, 0.045f, 0f), 0.084f, 0.084f, 12, 0.004f);
            k.Cyl(_rust, cn + cr * new Vector3(0f, -0.082f, 0f), cn + cr * new Vector3(0f, -0.068f, 0f), 0.080f, 0.080f, 10, 0.004f);
            k.Box(_steel, cn + cr * new Vector3(0f, 0.12f, 0.075f), new Vector3(0.13f, 0.012f, 0.13f), 0.004f, cr * Quaternion.Euler(-48f, 0f, 0f));

            Tuft(k, new Vector3(-0.60f, 0f, 0.34f), 41, 0.26f, 0.10f);
            Tuft(k, new Vector3( 0.58f, 0f, 0.32f), 47, 0.24f, 0.12f);
        }

        private static void LogCrane(PropKit k)
        {
            // Heavy timber skid base inside 2.4 x 2.4 m footprint, total height <= 4.6 m
            for (int s = -1; s <= 1; s += 2)
                DenLog(k, new Vector3(s * 0.94f, 0.10f, -1.08f), new Vector3(s * 0.94f, 0.10f, 1.08f), 0.10f, 0.095f, 9);
            foreach (float z in new[] { -0.90f, 0.06f, 0.94f })
                k.Box(_woodDark, new Vector3(0f, 0.21f, z), new Vector3(2.12f, 0.13f, 0.18f), 0.02f);

            // Stone ballast crib at the north rear for counterweight
            k.Box(_woodFloor, new Vector3(0f, 0.29f, 0.66f), new Vector3(1.66f, 0.05f, 0.72f), 0.01f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, new Vector3(s * 0.80f, 0.52f, 0.66f), new Vector3(0.08f, 0.44f, 0.72f), 0.015f);
                k.Box(_woodDark, new Vector3(0f, 0.52f, 0.66f + s * 0.34f), new Vector3(1.62f, 0.44f, 0.08f), 0.015f);
            }
            for (int i = 0; i < 5; i++)
                k.Lump(_rock, new Vector3(-0.48f + i * 0.24f, 0.52f + (i % 2) * 0.10f, 0.66f + V(i * 5, -0.10f, 0.10f)), new Vector3(0.40f, 0.34f, 0.38f), 60f + i, 0.16f, 7);

            // Rough bark A-frame legs leaning south toward the hoist point (apex y = 4.54)
            Vector3 apex = new Vector3(0f, 4.24f, -0.68f);
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 foot = new Vector3(s * 0.92f, 0.18f, -0.36f);
                Vector3 tip = apex + (apex - foot).normalized * 0.30f;
                DenLog(k, foot, tip, 0.095f, 0.072f, 9);
                k.Cyl(_bark, new Vector3(s * 0.88f, 0.22f, 0.76f), Vector3.Lerp(foot, apex, 0.38f), 0.064f, 0.058f, 8, 0.01f);
                k.Box(_rust, foot + Vector3.up * 0.06f, new Vector3(0.24f, 0.18f, 0.24f), 0.015f);
            }
            DenLog(k, new Vector3(0f, 0.26f, 0.92f), apex + new Vector3(0f, 0.16f, -0.06f), 0.088f, 0.068f, 9);
            k.Box(_woodDark, new Vector3(0f, 1.38f, -0.46f), new Vector3(1.42f, 0.11f, 0.11f), 0.015f);
            k.Box(_woodDark, new Vector3(0f, 2.86f, -0.57f), new Vector3(0.84f, 0.10f, 0.10f), 0.015f);
            k.Ring(_sack, apex + Vector3.up * 0.02f, Vector3.up, 0.135f, 0.032f, 14);
            k.Ring(_sack, apex + Vector3.down * 0.06f, Vector3.up, 0.145f, 0.030f, 14);

            // Hand winch drum, ratchet gear and crank mounted on the front A-frame
            Vector3 wn = new Vector3(0f, 1.12f, -0.26f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_rust, wn + new Vector3(s * 0.64f, 0f, -0.08f), new Vector3(0.08f, 0.24f, 0.30f), 0.015f);
            k.Cyl(_woodLight, wn + Vector3.left * 0.58f, wn + Vector3.right * 0.58f, 0.105f, 0.105f, 12, 0.012f);
            for (int i = -2; i <= 2; i++)
                k.Ring(_sack, wn + Vector3.right * (i * 0.075f), Vector3.right, 0.118f, 0.026f, 14);
            k.Cyl(_dark, wn + Vector3.right * 0.56f, wn + Vector3.right * 0.63f, 0.175f, 0.175f, 12, 0.012f);
            k.Tube(_rust, 0.022f, wn + Vector3.right * 0.64f, wn + Vector3.right * 0.78f, wn + new Vector3(0.78f, -0.28f, 0f), wn + new Vector3(0.98f, -0.28f, 0f));
            k.Cyl(_woodLight, wn + new Vector3(0.84f, -0.28f, 0f), wn + new Vector3(1.00f, -0.28f, 0f), 0.034f, 0.034f, 8, 0.008f);

            // Top pulley, hoist rope, iron log tongs and suspended timber log
            Vector3 pul = new Vector3(0f, 4.02f, -0.72f);
            k.Cyl(_dark, pul + Vector3.left * 0.045f, pul + Vector3.right * 0.045f, 0.13f, 0.13f, 12, 0.012f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_rust, pul + new Vector3(s * 0.06f, 0.04f, 0f), new Vector3(0.025f, 0.30f, 0.14f), 0.006f);
            k.Cyl(_sack, wn + new Vector3(0f, 0.10f, -0.02f), pul + new Vector3(0f, 0.04f, 0.08f), 0.016f, 0.016f, 6, 0.004f);
            k.Cyl(_sack, pul + new Vector3(0f, -0.08f, -0.04f), new Vector3(0f, 1.98f, -0.76f), 0.018f, 0.018f, 6, 0.004f);
            k.Ring(_rust, new Vector3(0f, 1.92f, -0.76f), Vector3.forward, 0.075f, 0.020f, 12);
            for (int s = -1; s <= 1; s += 2)
                k.Tube(_dark, 0.024f, new Vector3(0f, 1.88f, -0.76f), new Vector3(0f, 1.66f, -0.76f + s * 0.24f), new Vector3(0f, 1.42f, -0.76f + s * 0.16f));
            DenLog(k, new Vector3(-0.92f, 1.44f, -0.78f), new Vector3(0.92f, 1.54f, -0.74f), 0.19f, 0.175f, 12);

            // Base moss, leaves and grass tufts
            k.Picture(_leaves, new Vector3(-0.45f, 0.014f, -0.55f), 0.78f, 0.78f, Quaternion.Euler(90f, 22f, 0f));
            Tuft(k, new Vector3(-1.04f, 0f, -0.96f), 71, 0.32f, 0.12f);
            Tuft(k, new Vector3( 1.02f, 0f,  0.92f), 79, 0.30f, 0.10f);
        }

        private static void LogCart(PropKit k)
        {
            // Narrow-gauge railway sleepers and twin rails inside 2.0 x 4.6 m footprint
            for (int i = 0; i < 8; i++)
            {
                float z = -2.10f + i * 0.60f;
                k.Box(i % 3 == 0 ? _bark : _woodDark, new Vector3(V(i * 5 + 1, -0.04f, 0.04f), 0.035f, z), new Vector3(1.74f, 0.07f, 0.16f), 0.015f, Quaternion.Euler(0f, V(i * 5 + 2, -2.5f, 2.5f), 0f));
            }
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_rust, new Vector3(s * 0.56f, 0.095f, 0f), new Vector3(0.085f, 0.05f, 4.52f), 0.008f);
                k.Box(_steel, new Vector3(s * 0.56f, 0.130f, 0f), new Vector3(0.052f, 0.028f, 4.52f), 0.006f);
            }

            // Flanged iron wheels, axles and axle boxes
            foreach (float wz in new[] { -1.14f, 1.14f })
            {
                k.Cyl(_dark, new Vector3(-0.68f, 0.34f, wz), new Vector3(0.68f, 0.34f, wz), 0.042f, 0.042f, 8, 0.006f);
                for (int s = -1; s <= 1; s += 2)
                {
                    float wx = s * 0.56f;
                    k.Cyl(_rust, new Vector3(wx - 0.045f, 0.34f, wz), new Vector3(wx + 0.045f, 0.34f, wz), 0.20f, 0.20f, 14, 0.014f);
                    k.Cyl(_steel, new Vector3(wx - s * 0.048f, 0.34f, wz), new Vector3(wx - s * 0.068f, 0.34f, wz), 0.23f, 0.23f, 14, 0.008f);
                    k.Cyl(_dark, new Vector3(wx - 0.065f, 0.34f, wz), new Vector3(wx + 0.065f, 0.34f, wz), 0.075f, 0.075f, 10, 0.01f);
                    k.Box(_rust, new Vector3(s * 0.68f, 0.39f, wz), new Vector3(0.11f, 0.15f, 0.16f), 0.015f);
                }
            }

            // Heavy timber flatbed frame, couplers, brake lever and side stakes
            for (int s = -1; s <= 1; s += 2)
                k.Box(_woodDark, new Vector3(s * 0.66f, 0.52f, 0f), new Vector3(0.16f, 0.15f, 3.44f), 0.02f);
            for (int i = 0; i < 6; i++)
                k.Box(i % 2 == 0 ? _woodFloor : _woodLight, new Vector3(0f, 0.56f, -1.42f + i * 0.568f), new Vector3(1.52f, 0.06f, 0.44f), 0.012f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_rust, new Vector3(0f, 0.52f, s * 1.74f), new Vector3(1.56f, 0.14f, 0.08f), 0.015f);
                k.Ring(_dark, new Vector3(0f, 0.50f, s * 1.84f), Vector3.up, 0.09f, 0.022f, 12);
            }
            k.Picture(_stencilCargo, new Vector3(-0.748f, 0.52f, -0.35f), 0.46f, 0.14f, Quaternion.Euler(0f, 90f, 0f));
            k.Cyl(_rust, new Vector3(0.76f, 0.54f, -1.56f), new Vector3(0.84f, 1.06f, -1.68f), 0.018f, 0.016f, 6, 0.004f);
            k.Cyl(_red, new Vector3(0.83f, 0.98f, -1.66f), new Vector3(0.85f, 1.12f, -1.70f), 0.028f, 0.026f, 8, 0.006f);
            foreach (float sz in new[] { -1.16f, 0f, 1.16f })
                for (int s = -1; s <= 1; s += 2)
                {
                    k.Cyl(_woodDark, new Vector3(s * 0.74f, 0.46f, sz), new Vector3(s * 0.74f, 1.38f, sz), 0.044f, 0.038f, 8, 0.01f);
                    k.Box(_rust, new Vector3(s * 0.74f, 0.54f, sz), new Vector3(0.11f, 0.16f, 0.11f), 0.012f);
                }

            // Five timber logs stacked 3-over-2 (height <= 1.42 m) lashed with rope straps
            Vector2[] logXY = { new Vector2(-0.44f, 0.78f), new Vector2(0f, 0.79f), new Vector2(0.44f, 0.78f), new Vector2(-0.22f, 1.12f), new Vector2(0.22f, 1.13f) };
            for (int i = 0; i < 5; i++)
            {
                float z0 = -1.94f + V(i * 7 + 1, -0.14f, 0.18f);
                float z1 =  1.94f + V(i * 7 + 2, -0.18f, 0.14f);
                float r = V(i * 7 + 3, 0.185f, 0.205f);
                DenLog(k, new Vector3(logXY[i].x, logXY[i].y, z0), new Vector3(logXY[i].x + V(i * 7 + 4, -0.02f, 0.02f), logXY[i].y, z1), r, r * 0.96f, 11);
            }
            foreach (float tz in new[] { -0.78f, 0.78f })
                k.Tube(_sack, 0.022f, new Vector3(-0.74f, 0.56f, tz), new Vector3(-0.62f, 1.04f, tz), new Vector3(-0.22f, 1.33f, tz), new Vector3(0.22f, 1.34f, tz), new Vector3(0.62f, 1.04f, tz), new Vector3(0.74f, 0.56f, tz));

            k.Picture(_leaves, new Vector3(-0.32f, 0.012f, -1.62f), 0.72f, 0.72f, Quaternion.Euler(90f, 28f, 0f));
            Tuft(k, new Vector3(-0.84f, 0f, -1.82f), 91, 0.28f, 0.10f);
            Tuft(k, new Vector3( 0.84f, 0f,  1.80f), 97, 0.26f, 0.12f);
        }

        private static void LoggerCabin(PropKit k)
        {
            // Plank floor (top at y = 0.036 <= 0.04); center floor and NE x[1.2..3], z[1.4..2.4] stay completely clear
            for (int i = 0; i < 11; i++)
                k.Box(i % 4 == 0 ? _woodDark : i % 3 == 1 ? _woodLight : _woodFloor, new Vector3(0f, 0.018f, -2.35f + i * 0.47f), new Vector3(6.32f, 0.034f, 0.44f), 0.008f);

            // Stacked horizontal round log walls (_bark): north z=2.55, west x=-3.30, east north-half x=3.30 z=0..2.55
            for (int c = 0; c < 9; c++)
            {
                float y = 0.16f + c * 0.278f;
                float oy = y + 0.12f;
                DenLog(k, new Vector3(-3.48f, y, 2.55f), new Vector3(3.48f, y, 2.55f), 0.145f, 0.142f, 9);
                DenLog(k, new Vector3(-3.30f, oy, -2.72f), new Vector3(-3.30f, oy, 2.72f), 0.145f, 0.142f, 9);
                DenLog(k, new Vector3( 3.30f, oy,  0.00f), new Vector3( 3.30f, oy, 2.72f), 0.145f, 0.142f, 9);
            }
            // North wall warm window (west of the reserved NE chest corner)
            k.Box(_woodDark, new Vector3(-0.35f, 1.52f, 2.38f), new Vector3(1.06f, 0.84f, 0.10f), 0.015f);
            k.Picture(_winWarm, new Vector3(-0.35f, 1.52f, 2.322f), 0.90f, 0.68f);
            k.Box(_woodLight, new Vector3(-0.35f, 1.08f, 2.31f), new Vector3(1.16f, 0.07f, 0.16f), 0.012f);

            // Rafters and plank-and-moss roof covering z = 0.8..3.0
            Quaternion rSlope = Quaternion.Euler(-4.5f, 0f, 0f);
            for (int i = 0; i < 6; i++)
                k.Cyl(_bark, new Vector3(-3.20f + i * 1.28f, 2.66f, 0.05f), new Vector3(-3.20f + i * 1.28f, 2.90f, 2.98f), 0.062f, 0.058f, 7, 0.01f);
            for (int i = 0; i < 10; i++)
            {
                float x = -3.15f + i * 0.70f;
                Material pm = i % 4 == 0 ? _woodDark : i % 3 == 1 ? _woodLight : _woodFloor;
                k.Box(pm, new Vector3(x, 2.84f + (i % 2) * 0.018f, 1.90f), new Vector3(0.74f, 0.055f, 2.20f), 0.012f, rSlope);
            }
            k.Box(_woodDark, new Vector3(0f, 2.99f, 2.92f), new Vector3(7.00f, 0.10f, 0.16f), 0.02f);
            Vector3[] rMoss = { new Vector3(-2.35f, 2.92f, 1.55f), new Vector3(-0.55f, 2.98f, 2.32f), new Vector3(1.45f, 2.94f, 1.65f), new Vector3(2.65f, 3.00f, 2.48f) };
            for (int i = 0; i < rMoss.Length; i++)
                k.Lump(i % 2 == 0 ? _leafDeep : _leaf, rMoss[i], new Vector3(1.15f, 0.18f, 0.82f), 80f + i * 3f, 0.18f, 7, rSlope);
            k.Picture(_leaves, new Vector3(-1.35f, 2.95f, 2.05f), 1.45f, 1.25f, rSlope * Quaternion.Euler(90f, -22f, 0f));

            // Bunk bed along the west wall (x[-3.08..-2.02], z[-1.15..0.95])
            Vector3 bk = new Vector3(-2.54f, 0.04f, -0.10f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                    k.Box(_woodDark, bk + new Vector3(a * 0.48f, 0.88f, b * 0.98f), new Vector3(0.09f, 1.76f, 0.09f), 0.015f);
            foreach (float by in new[] { 0.32f, 1.28f })
                k.Box(_woodDark, bk + new Vector3(0f, by, 0f), new Vector3(1.04f, 0.10f, 2.04f), 0.02f);
            k.Box(_fabricCream, bk + new Vector3(0f, 0.44f, 0f), new Vector3(0.94f, 0.14f, 1.92f), 0.045f);
            k.Box(_fabricRust, bk + new Vector3(0.02f, 0.53f, -0.22f), new Vector3(0.98f, 0.10f, 1.24f), 0.04f);
            k.Box(_fabricBlue, bk + new Vector3(0f, 0.57f, 0.68f), new Vector3(0.62f, 0.14f, 0.34f), 0.05f, Quaternion.Euler(-8f, 6f, 0f));
            k.Box(_fabricCream, bk + new Vector3(0f, 1.39f, 0f), new Vector3(0.92f, 0.13f, 1.90f), 0.045f);
            k.Box(_fabricSage, bk + new Vector3(0f, 1.49f, 0.24f), new Vector3(0.92f, 0.11f, 1.12f), 0.04f);
            for (int r = 0; r < 4; r++)
                k.Box(_woodLight, bk + new Vector3(0.50f, 0.32f + r * 0.33f, -0.52f), new Vector3(0.05f, 0.05f, 0.40f), 0.01f);

            // Cast-iron wood stove, stovepipe and stacked logs in the NW corner
            Vector3 st = new Vector3(-2.35f, 0.04f, 1.88f);
            k.Box(_brick, st + new Vector3(0f, 0.03f, 0f), new Vector3(1.08f, 0.06f, 0.92f), 0.015f);
            k.Box(_dark, st + new Vector3(0f, 0.42f, 0f), new Vector3(0.72f, 0.68f, 0.64f), 0.035f);
            k.Box(_rust, st + new Vector3(0f, 0.77f, 0f), new Vector3(0.78f, 0.05f, 0.70f), 0.015f);
            k.Box(_void, st + new Vector3(0f, 0.36f, -0.31f), new Vector3(0.32f, 0.24f, 0.05f), 0.01f);
            k.Ball(_bulb, st + new Vector3(-0.05f, 0.32f, -0.29f), new Vector3(0.14f, 0.10f, 0.08f), 6);
            k.Ball(_tail, st + new Vector3( 0.07f, 0.31f, -0.29f), new Vector3(0.12f, 0.09f, 0.08f), 6);
            k.Cyl(_dark, st + new Vector3(0.16f, 0.78f, 0.12f), st + new Vector3(0.16f, 3.34f, 0.12f), 0.082f, 0.082f, 10, 0.01f);
            k.Cyl(_rust, st + new Vector3(0.16f, 3.30f, 0.12f), st + new Vector3(0.16f, 3.42f, 0.12f), 0.135f, 0.06f, 10, 0.008f);
            k.Cyl(_steel, st + new Vector3(-0.15f, 0.79f, -0.06f), st + new Vector3(-0.15f, 0.98f, -0.06f), 0.12f, 0.10f, 10, 0.012f);
            for (int i = 0; i < 3; i++)
                DenLog(k, st + new Vector3(0.72f, 0.10f + (i == 2 ? 0.11f : 0f), -0.18f + (i % 2) * 0.15f), st + new Vector3(1.16f, 0.10f + (i == 2 ? 0.11f : 0f), -0.16f + (i % 2) * 0.15f), 0.065f, 0.060f, 7);

            // Wall-mounted logging axe on the north wall (x = 0.65, safely west of x = 1.2)
            k.Box(_woodLight, new Vector3(0.65f, 1.56f, 2.38f), new Vector3(0.64f, 0.12f, 0.05f), 0.012f);
            DenAxe(k, new Vector3(0.46f, 1.66f, 2.32f), Quaternion.Euler(0f, 0f, -64f), 0.66f);

            // Pair of muddy logger boots by the SW entrance and base tufts
            for (int s = 0; s < 2; s++)
            {
                Vector3 bt = new Vector3(-2.68f + s * 0.28f, 0.04f, -1.78f - s * 0.08f);
                Quaternion br = Quaternion.Euler(0f, s == 0 ? 16f : -14f, 0f);
                k.Box(_rubber, bt + br * new Vector3(0f, 0.055f, -0.05f), new Vector3(0.13f, 0.11f, 0.29f), 0.035f, br);
                k.Cyl(_rubber, bt + new Vector3(0f, 0.06f, 0.02f), bt + new Vector3(0f, 0.38f, 0.02f), 0.068f, 0.074f, 8, 0.012f);
                k.Cyl(_earth, bt + new Vector3(0f, 0.01f, 0.02f), bt + new Vector3(0f, 0.07f, 0.02f), 0.076f, 0.074f, 8, 0.008f);
            }
            Tuft(k, new Vector3(-3.36f, 0f, -2.55f), 111, 0.30f, 0.12f);
            Tuft(k, new Vector3( 3.36f, 0f, -0.18f), 117, 0.28f, 0.10f);
        }

        private static void ChopBlock(PropKit k)
        {
            // Ground leaf scatter and sturdy chopping stump (0.9 m diameter)
            k.Picture(_leaves, new Vector3(0f, 0.012f, 0f), 1.32f, 1.32f, Quaternion.Euler(90f, 18f, 0f));
            k.Cyl(_bark, Vector3.zero, new Vector3(0f, 0.61f, 0f), 0.44f, 0.38f, 12, 0.02f);
            k.Cyl(_woodLight, new Vector3(0f, 0.59f, 0f), new Vector3(0f, 0.635f, 0f), 0.355f, 0.355f, 12, 0.008f);
            k.Cyl(_woodFloor, new Vector3(0f, 0.625f, 0f), new Vector3(0f, 0.640f, 0f), 0.22f, 0.22f, 12, 0.004f);
            for (int r = 0; r < 5; r++)
            {
                float a = r * 72f + V(r * 7 + 1, -14f, 14f);
                Vector3 dir = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), 0f, Mathf.Sin(a * Mathf.Deg2Rad));
                k.Cyl(_bark, dir * 0.34f + Vector3.up * 0.22f, dir * 0.54f + Vector3.up * 0.04f, 0.095f, 0.055f, 7, 0.012f);
            }
            k.Box(_woodDark, new Vector3(-0.08f, 0.642f, -0.06f), new Vector3(0.24f, 0.010f, 0.022f), 0f, Quaternion.Euler(0f, 24f, 0f));
            k.Box(_woodDark, new Vector3( 0.06f, 0.642f,  0.10f), new Vector3(0.20f, 0.010f, 0.018f), 0f, Quaternion.Euler(0f, -38f, 0f));
            k.Lump(_leafDeep, new Vector3(-0.34f, 0.14f, 0.26f), new Vector3(0.28f, 0.16f, 0.24f), 21f, 0.16f, 7);

            // Logging axe buried diagonally into the top of the stump
            DenAxe(k, new Vector3(0.06f, 0.68f, 0.02f), Quaternion.Euler(14f, -22f, -142f), 0.62f);

            // Split firewood billets scattered around within radius 1.0 m
            for (int i = 0; i < 9; i++)
            {
                float ang = i * 40f + V(i * 11 + 3, -14f, 14f);
                float dist = i < 3 ? 0.68f : V(i * 13 + 5, 0.58f, 0.78f);
                float y = i == 2 ? 0.15f : 0.055f;
                float yaw = ang + 90f + V(i * 17 + 1, -28f, 28f);
                Vector3 lp = new Vector3(Mathf.Cos(ang * Mathf.Deg2Rad) * dist, y, Mathf.Sin(ang * Mathf.Deg2Rad) * dist);
                Quaternion lr = Quaternion.Euler(V(i * 19, -8f, 8f), yaw, V(i * 23, -18f, 18f));
                float len = V(i * 29 + 2, 0.30f, 0.38f);
                k.Box(_bark, lp, new Vector3(0.11f, 0.08f, len), 0.025f, lr);
                k.Box(_woodLight, lp + lr * new Vector3(0f, 0.032f, 0f), new Vector3(0.10f, 0.032f, len - 0.01f), 0.008f, lr);
            }
            // Two billets propped leaning against the stump and wood-chip scatter
            for (int i = 0; i < 2; i++)
            {
                float a = -125f + i * 32f;
                Vector3 dir = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), 0f, Mathf.Sin(a * Mathf.Deg2Rad));
                k.Cyl(_bark, dir * 0.58f + Vector3.up * 0.03f, dir * 0.42f + Vector3.up * 0.36f, 0.058f, 0.052f, 7, 0.01f);
            }
            for (int i = 0; i < 6; i++)
            {
                float a = i * 58f + 18f;
                float d = V(i * 31 + 1, 0.46f, 0.84f);
                k.Box(_woodLight, new Vector3(Mathf.Cos(a * Mathf.Deg2Rad) * d, 0.016f, Mathf.Sin(a * Mathf.Deg2Rad) * d), new Vector3(0.09f, 0.020f, 0.05f), 0.005f, Quaternion.Euler(0f, a * 1.4f, 0f));
            }
            Tuft(k, new Vector3(-0.74f, 0f, 0.44f), 131, 0.28f, 0.10f);
            Tuft(k, new Vector3( 0.72f, 0f, 0.48f), 139, 0.26f, 0.12f);
        }

        private static void ClawPost(PropKit k)
        {
            // Snapped dead tree trunk (2.0 m tall, footprint strictly inside 0.7 x 0.7 m)
            k.Cyl(_bark, Vector3.zero, new Vector3(0.02f, 1.05f, 0.01f), 0.19f, 0.16f, 10, 0.018f);
            k.Cyl(_bark, new Vector3(0.02f, 1.02f, 0.01f), new Vector3(-0.02f, 1.84f, -0.01f), 0.16f, 0.135f, 10, 0.016f);
            for (int i = 0; i < 4; i++)
            {
                float a = i * 90f + 22f;
                Vector3 d = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), 0f, Mathf.Sin(a * Mathf.Deg2Rad));
                k.Cyl(i % 2 == 0 ? _woodLight : _bark, new Vector3(-0.02f, 1.78f, -0.01f) + d * 0.05f, new Vector3(-0.02f, 1.90f + (i % 2) * 0.09f, -0.01f) + d * 0.07f, 0.052f, 0.014f, 6, 0.005f);
                k.Cyl(_bark, d * 0.13f + Vector3.up * 0.16f, d * 0.28f + Vector3.up * 0.03f, 0.068f, 0.038f, 7, 0.01f);
            }
            // Broken side branch stub
            DenLog(k, new Vector3(0.08f, 1.44f, 0f), new Vector3(0.28f, 1.56f, -0.04f), 0.046f, 0.028f, 7);

            // Deep parallel beast claw gouges across the south and side faces
            float[] gy = { 0.70f, 1.04f, 1.34f };
            float[] ga = { -18f, 24f, -6f };
            for (int g = 0; g < 3; g++)
            {
                Quaternion faceRot = Quaternion.Euler(0f, ga[g], 0f);
                for (int s = -1; s <= 1; s++)
                {
                    Quaternion slash = faceRot * Quaternion.Euler(0f, 0f, g == 1 ? -32f : 28f);
                    Vector3 sc = faceRot * new Vector3(s * 0.042f, gy[g] + s * 0.016f, -0.155f);
                    k.Box(_woodLight, sc, new Vector3(0.024f, 0.24f, 0.020f), 0.004f, slash);
                    k.Box(_void, sc + faceRot * new Vector3(0f, 0f, -0.008f), new Vector3(0.011f, 0.20f, 0.010f), 0f, slash);
                }
                k.Box(_bark, faceRot * new Vector3(0.05f, gy[g] - 0.14f, -0.17f), new Vector3(0.045f, 0.10f, 0.016f), 0.004f, faceRot * Quaternion.Euler(34f, 0f, 16f));
            }

            // Territory marker: tattered _fabricRust cloth tied around upper post with bone charm
            k.Ring(_fabricRust, new Vector3(-0.01f, 1.60f, -0.01f), Vector3.up, 0.145f, 0.026f, 14);
            k.Ball(_fabricRust, new Vector3(0.04f, 1.58f, -0.155f), new Vector3(0.09f, 0.08f, 0.08f), 7);
            k.Box(_fabricRust, new Vector3(0.06f, 1.38f, -0.19f), new Vector3(0.11f, 0.36f, 0.022f), 0.008f, Quaternion.Euler(14f, -10f, 10f));
            k.Box(_fabricRust, new Vector3(0.15f, 1.44f, -0.15f), new Vector3(0.085f, 0.28f, 0.020f), 0.008f, Quaternion.Euler(18f, -26f, 22f));
            k.Box(_fabricRust, new Vector3(-0.04f, 1.42f, -0.18f), new Vector3(0.075f, 0.24f, 0.018f), 0.007f, Quaternion.Euler(10f, 14f, -14f));
            k.Cyl(_sack, new Vector3(0.22f, 1.52f, -0.03f), new Vector3(0.22f, 1.34f, -0.04f), 0.008f, 0.008f, 5, 0.002f);
            DenBone(k, new Vector3(0.22f, 1.32f, -0.04f), 0.16f, Quaternion.Euler(0f, 18f, 12f), _cream);

            // Base stones, moss, wood splinters and grass tufts
            k.Lump(_rock, new Vector3(-0.20f, 0.05f, -0.16f), new Vector3(0.18f, 0.12f, 0.16f), 51f, 0.14f, 6);
            k.Lump(_leafDeep, new Vector3(0.18f, 0.08f, 0.16f), new Vector3(0.20f, 0.14f, 0.18f), 53f, 0.16f, 6);
            k.Box(_woodLight, new Vector3(-0.10f, 0.015f, -0.26f), new Vector3(0.10f, 0.018f, 0.035f), 0.004f, Quaternion.Euler(0f, 34f, 0f));
            Tuft(k, new Vector3( 0.22f, 0f, -0.20f), 151, 0.26f, 0.08f);
            Tuft(k, new Vector3(-0.22f, 0f,  0.20f), 157, 0.28f, 0.08f);
        }
    }
}
#endif
