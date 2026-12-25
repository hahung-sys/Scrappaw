#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        private static void TyreStack(PropKit k)
        {
            // Three offset rubber tyres stacked within radius 0.55 m, max height 0.75 m
            Vector3[] pos =
            {
                new Vector3(-0.04f, 0.11f, 0.03f),
                new Vector3(0.07f, 0.34f, -0.05f),
                new Vector3(-0.05f, 0.57f, 0.04f)
            };
            Vector3[] axes =
            {
                Vector3.up,
                new Vector3(0.05f, 1f, -0.04f).normalized,
                new Vector3(-0.08f, 1f, 0.06f).normalized
            };
            float[] rad = { 0.305f, 0.30f, 0.295f };
            float[] thk = { 0.115f, 0.115f, 0.11f };

            for (int t = 0; t < 3; t++)
            {
                k.Ring(_rubber, pos[t], axes[t], rad[t], thk[t], 18);
                k.Ring(_dark, pos[t] + axes[t] * (thk[t] * 0.45f), axes[t], rad[t] - thk[t] * 0.48f, 0.022f, 14);
                Quaternion rAxis = Quaternion.FromToRotation(Vector3.up, axes[t]);
                for (int i = 0; i < 8; i++)
                {
                    float a = i * 45f + t * 19f;
                    Quaternion lugR = rAxis * Quaternion.Euler(0f, a, 0f);
                    Vector3 dir = lugR * Vector3.forward;
                    k.Box(_tread, pos[t] + dir * (rad[t] + thk[t] - 0.008f), new Vector3(0.10f, thk[t] * 1.15f, 0.035f), 0.008f, lugR);
                }
            }

            // Rusted steel rim still wedged in the bottom tyre
            k.Hollow(_rust, new Vector3(-0.04f, 0.06f, 0.03f), new Vector3(-0.04f, 0.19f, 0.03f), 0.195f, 0.155f, 14);
            k.Cyl(_dark, new Vector3(-0.04f, 0.08f, 0.03f), new Vector3(-0.04f, 0.14f, 0.03f), 0.16f, -1f, 12, 0.01f);

            // Damp dirt fill inside the stack and moss patches around the rims
            k.Lump(_earth, new Vector3(0f, 0.24f, 0f), new Vector3(0.36f, 0.42f, 0.36f), 11f, 0.15f, 8);
            k.Lump(_dirt, new Vector3(-0.04f, 0.46f, 0.03f), new Vector3(0.30f, 0.18f, 0.30f), 19f, 0.16f, 8);
            k.Lump(_dirt, new Vector3(0.30f, 0.04f, -0.26f), new Vector3(0.28f, 0.10f, 0.22f), 23f, 0.18f, 7);
            k.Lump(_leaf, new Vector3(-0.24f, 0.66f, 0.18f), new Vector3(0.20f, 0.07f, 0.16f), 31f, 0.18f, 7);
            k.Lump(_leafWarm, new Vector3(0.26f, 0.43f, -0.20f), new Vector3(0.18f, 0.06f, 0.15f), 37f, 0.18f, 7);

            // Grass growing out of the hollow centre and around the base
            Tuft(k, new Vector3(-0.06f, 0.50f, 0.05f), 41, 0.22f, 0.09f);
            Tuft(k, new Vector3(0.03f, 0.49f, -0.02f), 47, 0.20f, 0.08f);
            Tuft(k, new Vector3(-0.38f, 0.01f, -0.24f), 53, 0.24f, 0.10f);
            Tuft(k, new Vector3(0.35f, 0.01f, 0.26f), 59, 0.22f, 0.09f);
            k.Picture(_leaves, new Vector3(0.10f, 0.012f, -0.26f), 0.52f, 0.46f, Quaternion.Euler(90f, 28f, 0f));
        }

        private static void RoadSign(PropKit k, int kind)
        {
            // Post 2.1 m high on a 0.3 x 0.3 m footing
            k.Box(_wall, new Vector3(0f, 0.065f, 0f), new Vector3(0.26f, 0.13f, 0.26f), 0.022f);
            for (int i = 0; i < 3; i++)
            {
                float a = i * 2.15f + 0.5f;
                k.Lump(_rock, new Vector3(Mathf.Cos(a) * 0.10f, 0.04f, Mathf.Sin(a) * 0.10f), new Vector3(0.10f, 0.07f, 0.09f), i * 7f + 3f, 0.16f, 6);
            }
            Tuft(k, new Vector3(-0.10f, 0.01f, -0.10f), 17 + kind * 5, 0.20f, 0.06f);
            k.Cyl(_woodDark, new Vector3(0f, 0.08f, 0f), new Vector3(0f, 2.04f, 0f), 0.060f, 0.052f, 8, 0.012f);
            k.Cyl(_rust, new Vector3(0f, 2.02f, 0f), new Vector3(0f, 2.10f, 0f), 0.074f, 0.056f, 8, 0.01f);
            k.Ring(_dark, new Vector3(0f, 1.32f, 0f), Vector3.up, 0.062f, 0.012f, 12);
            k.Ring(_dark, new Vector3(0f, 1.84f, 0f), Vector3.up, 0.058f, 0.012f, 12);
            k.Lump(_leaf, new Vector3(-0.02f, 2.09f, 0.01f), new Vector3(0.08f, 0.035f, 0.07f), 29f, 0.15f, 6);

            // Main sign board tilted 26 deg toward camera (-Z), _woodLight face with _amber arrow
            Quaternion tilt = Quaternion.Euler(26f, 0f, 0f);
            Vector3 c = new Vector3(0.04f, 1.62f, -0.09f);
            Vector3 At(float x, float y, float z) => c + tilt * new Vector3(x, y, z);

            k.Box(_woodDark, At(0f, 0f, 0.022f), new Vector3(1.02f, 0.54f, 0.036f), 0.014f, tilt);
            k.Box(_woodLight, c, new Vector3(0.96f, 0.48f, 0.050f), 0.015f, tilt);
            k.Box(_woodLight, At(0.48f, 0f, 0f), new Vector3(0.32f, 0.32f, 0.044f), 0.012f, tilt * Quaternion.Euler(0f, 0f, 45f));
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                    k.Ball(_rust, At(sx * 0.41f, sy * 0.18f, -0.030f), Vector3.one * 0.032f, 5);

            // Bold _amber directional arrow on the right half
            k.Box(_amber, At(0.24f, 0f, -0.032f), new Vector3(0.26f, 0.075f, 0.018f), 0.005f, tilt);
            k.Box(_amber, At(0.38f, 0.055f, -0.032f), new Vector3(0.18f, 0.065f, 0.018f), 0.005f, tilt * Quaternion.Euler(0f, 0f, -42f));
            k.Box(_amber, At(0.38f, -0.055f, -0.032f), new Vector3(0.18f, 0.065f, 0.018f), 0.005f, tilt * Quaternion.Euler(0f, 0f, 42f));

            // Small icon built from blocks on the left half (lx = -0.18)
            float ix = -0.18f;
            if (kind == 0) // Fuel station: mini pump
            {
                k.Box(_dark, At(ix, -0.145f, -0.036f), new Vector3(0.22f, 0.04f, 0.028f), 0.006f, tilt);
                k.Box(_red, At(ix, -0.01f, -0.036f), new Vector3(0.17f, 0.24f, 0.026f), 0.008f, tilt);
                k.Box(_steel, At(ix, 0.125f, -0.036f), new Vector3(0.20f, 0.04f, 0.028f), 0.006f, tilt);
                k.Box(_cream, At(ix, 0.045f, -0.050f), new Vector3(0.11f, 0.08f, 0.010f), 0.002f, tilt);
                k.Box(_black, At(ix + 0.01f, 0.045f, -0.056f), new Vector3(0.06f, 0.016f, 0.006f), 0f, tilt * Quaternion.Euler(0f, 0f, 28f));
                k.Box(_black, At(ix + 0.12f, 0.01f, -0.036f), new Vector3(0.025f, 0.18f, 0.018f), 0.006f, tilt * Quaternion.Euler(0f, 0f, -12f));
                k.Box(_steel, At(ix + 0.12f, 0.08f, -0.038f), new Vector3(0.065f, 0.028f, 0.020f), 0.005f, tilt * Quaternion.Euler(0f, 0f, 22f));
            }
            else if (kind == 1) // Supply depot: ammo crate
            {
                k.Box(_olive, At(ix, -0.01f, -0.036f), new Vector3(0.32f, 0.22f, 0.028f), 0.008f, tilt);
                for (int s = -1; s <= 1; s += 2)
                {
                    k.Box(_woodDark, At(ix + s * 0.145f, -0.01f, -0.038f), new Vector3(0.035f, 0.24f, 0.030f), 0.005f, tilt);
                    k.Box(_steel, At(ix + s * 0.07f, 0.045f, -0.052f), new Vector3(0.032f, 0.055f, 0.012f), 0.003f, tilt);
                }
                k.Box(_woodDark, At(ix, 0.095f, -0.038f), new Vector3(0.34f, 0.040f, 0.032f), 0.006f, tilt);
                k.Box(_amber, At(ix, -0.035f, -0.051f), new Vector3(0.18f, 0.045f, 0.008f), 0f, tilt);
                k.Cyl(_brass, At(ix - 0.04f, 0.12f, -0.038f), At(ix - 0.04f, 0.18f, -0.038f), 0.016f, 0.010f, 6, 0.003f);
                k.Cyl(_brass, At(ix + 0.02f, 0.12f, -0.038f), At(ix + 0.02f, 0.18f, -0.038f), 0.016f, 0.010f, 6, 0.003f);
            }
            else if (kind == 2) // Lumber yard: stacked log ends
            {
                Vector2[] logs = { new Vector2(-0.075f, -0.055f), new Vector2(0.075f, -0.055f), new Vector2(0f, 0.072f) };
                k.Box(_woodDark, At(ix, -0.14f, -0.036f), new Vector3(0.30f, 0.032f, 0.024f), 0.005f, tilt);
                foreach (Vector2 lp in logs)
                {
                    Vector3 b = At(ix + lp.x, lp.y, -0.022f), f = At(ix + lp.x, lp.y, -0.052f);
                    k.Cyl(_bark, b, f, 0.072f, -1f, 10, 0.008f);
                    k.Cyl(_cream, f + tilt * new Vector3(0f, 0f, 0.004f), f + tilt * new Vector3(0f, 0f, -0.006f), 0.054f, -1f, 10, 0.004f);
                    k.Cyl(_woodDark, f + tilt * new Vector3(0f, 0f, -0.004f), f + tilt * new Vector3(0f, 0f, -0.010f), 0.020f, -1f, 8, 0.002f);
                }
            }
            else if (kind == 3) // Boat dock: small rowboat on waves
            {
                k.Box(_teal, At(ix, -0.045f, -0.038f), new Vector3(0.28f, 0.095f, 0.028f), 0.010f, tilt);
                k.Box(_teal, At(ix + 0.14f, -0.025f, -0.038f), new Vector3(0.11f, 0.085f, 0.026f), 0.008f, tilt * Quaternion.Euler(0f, 0f, 28f));
                k.Box(_woodDark, At(ix, 0.015f, -0.040f), new Vector3(0.36f, 0.028f, 0.030f), 0.005f, tilt);
                k.Box(_woodDark, At(ix - 0.03f, 0.075f, -0.038f), new Vector3(0.024f, 0.14f, 0.020f), 0.004f, tilt);
                k.Box(_cream, At(ix + 0.03f, 0.095f, -0.040f), new Vector3(0.11f, 0.10f, 0.016f), 0.005f, tilt * Quaternion.Euler(0f, 0f, -14f));
                k.Box(_pond, At(ix - 0.08f, -0.135f, -0.036f), new Vector3(0.16f, 0.028f, 0.014f), 0.005f, tilt * Quaternion.Euler(0f, 0f, 8f));
                k.Box(_pond, At(ix + 0.09f, -0.135f, -0.036f), new Vector3(0.16f, 0.028f, 0.014f), 0.005f, tilt * Quaternion.Euler(0f, 0f, -8f));
            }
            else // Medical post: red cross on cream badge
            {
                k.Box(_dark, At(ix, 0f, -0.032f), new Vector3(0.34f, 0.34f, 0.016f), 0.006f, tilt);
                k.Box(_cream, At(ix, 0f, -0.038f), new Vector3(0.30f, 0.30f, 0.018f), 0.006f, tilt);
                k.Box(_red, At(ix, 0f, -0.050f), new Vector3(0.22f, 0.075f, 0.018f), 0.004f, tilt);
                k.Box(_red, At(ix, 0f, -0.050f), new Vector3(0.075f, 0.22f, 0.018f), 0.004f, tilt);
            }

            // Lower weathered distance slat
            Quaternion t1 = tilt * Quaternion.Euler(0f, 0f, -3f);
            Vector3 c1 = new Vector3(-0.04f, 1.16f, -0.09f);
            k.Box(_woodDark, c1, new Vector3(0.76f, 0.16f, 0.045f), 0.012f, t1);
            k.Box(_rust, c1 + t1 * new Vector3(-0.22f, 0f, -0.026f), new Vector3(0.16f, 0.09f, 0.010f), 0.003f, t1);
            k.Box(_cream, c1 + t1 * new Vector3(0.10f, 0f, -0.026f), new Vector3(0.36f, 0.08f, 0.010f), 0.003f, t1);
        }

        private static void OilPuddleTools(PropKit k)
        {
            // Dark oil spill within 1.4 x 1.0 m, max height 0.35 m
            k.Picture(_wetPatch, new Vector3(-0.04f, 0.008f, -0.02f), 1.18f, 0.84f, Quaternion.Euler(90f, 12f, 0f));
            k.Cyl(_void, new Vector3(-0.14f, 0.002f, -0.05f), new Vector3(-0.14f, 0.012f, -0.05f), 0.34f, 0.32f, 14, 0.004f);
            k.Cyl(_black, new Vector3(0.16f, 0.002f, -0.12f), new Vector3(0.16f, 0.011f, -0.12f), 0.22f, 0.20f, 12, 0.004f);
            k.Cyl(_void, new Vector3(-0.36f, 0.002f, -0.18f), new Vector3(-0.36f, 0.010f, -0.18f), 0.16f, 0.14f, 10, 0.003f);

            // Steel drip tray filled with dark oil
            Vector3 tp = new Vector3(-0.18f, 0f, 0.08f);
            Quaternion tr = Quaternion.Euler(0f, 8f, 0f);
            Vector3 T(float x, float y, float z) => tp + tr * new Vector3(x, y, z);
            k.Box(_dark, T(0f, 0.014f, 0f), new Vector3(0.56f, 0.024f, 0.40f), 0.006f, tr);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_steel, T(0f, 0.045f, s * 0.195f), new Vector3(0.58f, 0.072f, 0.026f), 0.008f, tr);
                k.Box(_steel, T(s * 0.285f, 0.045f, 0f), new Vector3(0.026f, 0.072f, 0.41f), 0.008f, tr);
                k.Ring(_rust, T(s * 0.305f, 0.058f, 0f), tr * Vector3.right, 0.038f, 0.008f, 10);
            }
            k.Box(_void, T(0f, 0.050f, 0f), new Vector3(0.53f, 0.018f, 0.36f), 0.004f, tr);
            k.Box(_carGlass, T(-0.08f, 0.060f, -0.05f), new Vector3(0.18f, 0.006f, 0.07f), 0.002f, tr * Quaternion.Euler(0f, 16f, 0f));
            k.Cyl(_rust, T(0.16f, 0.05f, 0.08f), T(0.16f, 0.16f, 0.08f), 0.046f, 0.044f, 10, 0.008f);
            k.Cyl(_brass, T(-0.18f, 0.05f, -0.10f), T(-0.18f, 0.085f, -0.10f), 0.022f, -1f, 6, 0.004f);

            // Squat 4L motor-oil jug (top at y = 0.335 <= 0.35 m)
            Vector3 jp = new Vector3(0.38f, 0f, 0.14f);
            Quaternion jr = Quaternion.Euler(0f, -22f, 0f);
            Vector3 J(float x, float y, float z) => jp + jr * new Vector3(x, y, z);
            k.Box(_red, J(0f, 0.125f, 0f), new Vector3(0.22f, 0.25f, 0.13f), 0.024f, jr);
            k.Box(_red, J(0.03f, 0.265f, 0f), new Vector3(0.14f, 0.05f, 0.11f), 0.016f, jr);
            k.Tube(_red, 0.016f, J(-0.08f, 0.22f, 0f), J(-0.08f, 0.285f, 0f), J(0.01f, 0.285f, 0f));
            k.Cyl(_black, J(0.06f, 0.28f, 0f), J(0.06f, 0.335f, 0f), 0.024f, 0.022f, 8, 0.006f);
            k.Box(_amber, J(0f, 0.12f, -0.068f), new Vector3(0.15f, 0.13f, 0.008f), 0.002f, jr);
            k.Box(_cream, J(0f, 0.14f, -0.072f), new Vector3(0.11f, 0.032f, 0.006f), 0f, jr);

            // Tipped small oil tin spilling onto the floor
            Vector3 op = new Vector3(0.34f, 0.062f, -0.22f);
            Quaternion or = Quaternion.Euler(0f, 34f, 0f);
            k.Cyl(_teal, op + or * new Vector3(-0.09f, 0f, 0f), op + or * new Vector3(0.09f, 0f, 0f), 0.062f, -1f, 10, 0.01f);
            k.Cyl(_brass, op + or * new Vector3(-0.14f, 0f, 0f), op + or * new Vector3(-0.085f, 0f, 0f), 0.018f, 0.028f, 8, 0.004f);

            // Open-end wrench and screwdriver with scattered bolts
            Vector3 wp = new Vector3(-0.04f, 0.014f, -0.34f);
            Quaternion wr = Quaternion.Euler(0f, 16f, 0f);
            k.Box(_steel, wp, new Vector3(0.34f, 0.018f, 0.040f), 0.006f, wr);
            k.Box(_red, wp, new Vector3(0.14f, 0.024f, 0.048f), 0.008f, wr);
            k.Ring(_steel, wp + wr * new Vector3(0.19f, 0f, 0f), Vector3.up, 0.036f, 0.012f, 12);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_steel, wp + wr * new Vector3(-0.195f, 0f, s * 0.026f), new Vector3(0.065f, 0.018f, 0.022f), 0.005f, wr * Quaternion.Euler(0f, s * -16f, 0f));
            Vector3 sp = new Vector3(-0.34f, 0.018f, -0.28f);
            Quaternion sr = Quaternion.Euler(0f, -38f, 0f);
            k.Cyl(_amber, sp + sr * new Vector3(-0.10f, 0f, 0f), sp + sr * new Vector3(0f, 0f, 0f), 0.022f, 0.018f, 8, 0.006f);
            k.Cyl(_steel, sp, sp + sr * new Vector3(0.16f, 0f, 0f), 0.007f, 0.006f, 6, 0.002f);
            for (int i = 0; i < 3; i++)
                k.Cyl(i == 1 ? _brass : _steel, new Vector3(0.08f + i * 0.06f, 0f, -0.24f - (i % 2) * 0.07f), new Vector3(0.08f + i * 0.06f, 0.022f, -0.24f - (i % 2) * 0.07f), 0.016f, -1f, 6, 0.003f);

            // Crumpled oily rag on the west side
            k.Lump(_fabricRust, new Vector3(-0.52f, 0.036f, 0.10f), new Vector3(0.28f, 0.07f, 0.24f), 13f, 0.22f, 8);
            k.Lump(_fabricCream, new Vector3(-0.46f, 0.048f, 0.16f), new Vector3(0.18f, 0.055f, 0.16f), 21f, 0.20f, 7);
            k.Lump(_earth, new Vector3(-0.54f, 0.056f, 0.08f), new Vector3(0.12f, 0.03f, 0.11f), 27f, 0.16f, 6);
            k.Picture(_leaves, new Vector3(0.42f, 0.012f, 0.32f), 0.36f, 0.32f, Quaternion.Euler(90f, -32f, 0f));
        }

        private static void FirewoodRick(PropKit k)
        {
            // Sleepers and two end-stake cribs within 2.4 (x) x 0.7 (z), max height 1.2 m
            for (int s = -1; s <= 1; s += 2)
                k.Cyl(_woodDark, new Vector3(-1.08f, 0.04f, s * 0.20f), new Vector3(1.08f, 0.04f, s * 0.20f), 0.042f, -1f, 7, 0.01f);

            for (int ex = -1; ex <= 1; ex += 2)
            {
                float x = ex * 1.10f;
                for (int ez = -1; ez <= 1; ez += 2)
                    k.Cyl(_bark, new Vector3(x, 0f, ez * 0.22f), new Vector3(x + ex * 0.04f, 1.12f, ez * 0.24f), 0.044f, 0.036f, 7, 0.01f);
                k.Box(_woodDark, new Vector3(x + ex * 0.02f, 0.56f, 0f), new Vector3(0.05f, 0.08f, 0.52f), 0.012f);
                k.Box(_sack, new Vector3(x + ex * 0.03f, 0.96f, 0f), new Vector3(0.06f, 0.06f, 0.50f), 0.015f);
            }

            // Six staggered rows of split logs (34 logs total, lower on the east side)
            int[] counts = { 7, 7, 6, 6, 5, 3 };
            float[] leftX = { -0.94f, -0.88f, -0.92f, -0.84f, -0.90f, -0.82f };
            int id = 1;
            for (int row = 0; row < counts.Length; row++)
            {
                float y = 0.145f + row * 0.145f;
                for (int i = 0; i < counts[row]; i++)
                {
                    float x = leftX[row] + i * 0.305f + V(id * 5 + 1, -0.025f, 0.025f);
                    float r = V(id * 5 + 2, 0.068f, 0.084f);
                    float halfL = V(id * 5 + 3, 0.25f, 0.29f);
                    float zOff = V(id * 5 + 4, -0.025f, 0.025f);
                    Material m = id % 4 == 0 ? _woodLight : id % 3 == 0 ? _woodDark : _bark;
                    k.Cyl(m, new Vector3(x, y, zOff - halfL), new Vector3(x + V(id * 7, -0.02f, 0.02f), y + V(id * 9, -0.01f, 0.01f), zOff + halfL), r, r * 0.94f, 7, 0.012f);
                    id++;
                }
            }
            // Pale split-wood wedges tucked into gaps for cut-grain contrast
            for (int i = 0; i < 3; i++)
                k.Box(_woodLight, new Vector3(-0.62f + i * 0.58f, 0.36f + (i % 2) * 0.28f, -0.02f), new Vector3(0.11f, 0.08f, 0.54f), 0.016f, Quaternion.Euler(0f, V(i * 11, -4f, 4f), 28f - i * 18f));

            // Loose tarpaulin draped over the west two-thirds and weighted down with stones
            k.Box(_fabricBlue, new Vector3(-0.34f, 1.00f, 0.01f), new Vector3(1.48f, 0.042f, 0.64f), 0.02f, Quaternion.Euler(3f, 2f, -3f));
            k.Box(_fabricBlue, new Vector3(-0.36f, 0.80f, 0.30f), new Vector3(1.42f, 0.40f, 0.036f), 0.016f, Quaternion.Euler(-8f, 2f, 0f));
            k.Box(_fabricBlue, new Vector3(-0.62f, 0.87f, -0.29f), new Vector3(0.86f, 0.26f, 0.036f), 0.016f, Quaternion.Euler(14f, 2f, -4f));
            k.Box(_fabricBlue, new Vector3(-1.10f, 0.86f, 0.01f), new Vector3(0.038f, 0.30f, 0.58f), 0.015f, Quaternion.Euler(0f, 2f, 10f));
            k.Lump(_rock, new Vector3(-0.68f, 1.08f, -0.06f), new Vector3(0.22f, 0.12f, 0.18f), 61f, 0.18f, 7);
            k.Lump(_rock, new Vector3(0.12f, 1.04f, 0.08f), new Vector3(0.18f, 0.10f, 0.16f), 67f, 0.18f, 7);
            k.Cyl(_woodLight, new Vector3(-0.38f, 1.06f, -0.18f), new Vector3(-0.10f, 1.05f, 0.20f), 0.048f, -1f, 7, 0.01f);

            // Ground chips, leaves and grass tufts
            Tuft(k, new Vector3(-1.02f, 0.01f, -0.28f), 71, 0.22f, 0.08f);
            Tuft(k, new Vector3(0.96f, 0.01f, 0.26f), 79, 0.20f, 0.08f);
            k.Picture(_leaves, new Vector3(0.45f, 0.012f, -0.24f), 0.48f, 0.30f, Quaternion.Euler(90f, 18f, 0f));
        }

        private static void CrateHeap(PropKit k)
        {
            // Three open military wooden crates with straw inside 2.0 x 1.4 m, max height 1.2 m
            void OpenCrate(Vector3 p, Vector3 sz, float yaw, Material panel, Material frame)
            {
                Quaternion r = Quaternion.Euler(0f, yaw, 0f);
                float hw = sz.x * 0.5f, hh = sz.y * 0.5f, hd = sz.z * 0.5f, t = 0.042f;
                k.Box(panel, p + r * new Vector3(0f, 0.03f, 0f), new Vector3(sz.x - 0.04f, 0.05f, sz.z - 0.04f), 0.01f, r);
                for (int s = -1; s <= 1; s += 2)
                {
                    k.Box(panel, p + r * new Vector3(0f, hh, s * (hd - t * 0.5f)), new Vector3(sz.x - 0.04f, sz.y, t), 0.012f, r);
                    k.Box(panel, p + r * new Vector3(s * (hw - t * 0.5f), hh, 0f), new Vector3(t, sz.y, sz.z - 0.04f), 0.012f, r);
                }
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int szS = -1; szS <= 1; szS += 2)
                        k.Box(frame, p + r * new Vector3(sx * (hw - 0.03f), hh, szS * (hd - 0.03f)), new Vector3(0.065f, sz.y + 0.015f, 0.065f), 0.012f, r);
                k.Box(_steel, p + r * new Vector3(-hw * 0.42f, sz.y - 0.09f, -hd - 0.008f), new Vector3(0.06f, 0.10f, 0.02f), 0.004f, r);
                k.Box(_steel, p + r * new Vector3(hw * 0.42f, sz.y - 0.09f, -hd - 0.008f), new Vector3(0.06f, 0.10f, 0.02f), 0.004f, r);
            }

            // Crate 1: large bottom-west crate, lid leaning open at back
            OpenCrate(new Vector3(-0.36f, 0f, 0.12f), new Vector3(0.88f, 0.54f, 0.62f), 6f, _woodLight, _woodDark);
            k.Picture(_stencilCargo, new Vector3(-0.33f, 0.27f, -0.20f), 0.34f, 0.26f, Quaternion.Euler(0f, 6f, 0f));
            k.Box(_woodLight, new Vector3(-0.40f, 0.56f, 0.50f), new Vector3(0.86f, 0.045f, 0.58f), 0.012f, Quaternion.Euler(68f, 6f, 0f));
            k.Lump(_sack, new Vector3(-0.34f, 0.40f, 0.08f), new Vector3(0.72f, 0.26f, 0.48f), 11f, 0.20f, 8);
            k.Cyl(_olive, new Vector3(-0.56f, 0.42f, 0.02f), new Vector3(-0.52f, 0.60f, -0.02f), 0.075f, -1f, 8, 0.01f);

            // Crate 2: medium olive military crate front-east, lid askew
            OpenCrate(new Vector3(0.42f, 0f, -0.14f), new Vector3(0.74f, 0.46f, 0.54f), -14f, _olive, _woodDark);
            k.Box(_amber, new Vector3(0.39f, 0.23f, -0.415f), new Vector3(0.28f, 0.08f, 0.012f), 0f, Quaternion.Euler(0f, -14f, 0f));
            k.Box(_olive, new Vector3(0.68f, 0.49f, -0.06f), new Vector3(0.56f, 0.042f, 0.50f), 0.012f, Quaternion.Euler(8f, 18f, -16f));
            k.Lump(_sack, new Vector3(0.38f, 0.36f, -0.16f), new Vector3(0.60f, 0.22f, 0.42f), 19f, 0.22f, 8);
            k.Box(_red, new Vector3(0.28f, 0.45f, -0.22f), new Vector3(0.22f, 0.14f, 0.14f), 0.02f, Quaternion.Euler(10f, 14f, -8f));

            // Crate 3: smaller crate stacked on Crate 1, straw overflowing
            OpenCrate(new Vector3(-0.24f, 0.54f, 0.16f), new Vector3(0.62f, 0.42f, 0.48f), -10f, _woodDark, _woodLight);
            k.Picture(_stencilPaw, new Vector3(-0.28f, 0.74f, -0.088f), 0.22f, 0.22f, Quaternion.Euler(0f, -10f, 0f));
            k.Box(_woodDark, new Vector3(-0.20f, 0.99f, 0.44f), new Vector3(0.60f, 0.040f, 0.44f), 0.012f, Quaternion.Euler(58f, -10f, 0f));
            k.Lump(_fabricCream, new Vector3(-0.24f, 0.88f, 0.14f), new Vector3(0.50f, 0.24f, 0.38f), 29f, 0.24f, 8);

            // Spilled straw, stray stalks, pry bar and base grass
            k.Lump(_sack, new Vector3(-0.08f, 0.05f, -0.44f), new Vector3(0.52f, 0.11f, 0.34f), 37f, 0.24f, 8);
            for (int i = 0; i < 6; i++)
            {
                float sx = V(i * 7 + 1, -0.55f, 0.52f), sz = V(i * 7 + 2, -0.58f, -0.22f);
                k.Box(i % 2 == 0 ? _fabricCream : _sack, new Vector3(sx, 0.03f + (i < 2 ? 0.48f : 0f), sz), new Vector3(0.28f, 0.018f, 0.024f), 0.005f, Quaternion.Euler(V(i * 9, -8f, 8f), V(i * 11, -70f, 70f), 0f));
            }
            k.Tube(_rust, 0.016f, new Vector3(0.76f, 0.02f, -0.46f), new Vector3(0.66f, 0.44f, -0.34f), new Vector3(0.60f, 0.52f, -0.30f));
            Tuft(k, new Vector3(-0.84f, 0.01f, -0.24f), 43, 0.22f, 0.08f);
            Tuft(k, new Vector3(0.82f, 0.01f, 0.34f), 53, 0.20f, 0.08f);
            k.Picture(_leaves, new Vector3(-0.66f, 0.012f, -0.46f), 0.46f, 0.38f, Quaternion.Euler(90f, 22f, 0f));
        }

        private static void RopeBuoys(PropKit k)
        {
            // Mooring post and stub bollard within 0.8 x 0.8 m, max height 1.1 m
            k.Cyl(_woodDark, new Vector3(-0.04f, 0f, 0.04f), new Vector3(0f, 1.04f, 0.02f), 0.135f, 0.122f, 10, 0.018f);
            k.Cyl(_woodLight, new Vector3(0f, 1.02f, 0.02f), new Vector3(0f, 1.07f, 0.02f), 0.112f, 0.105f, 10, 0.01f);
            k.Ring(_rust, new Vector3(-0.01f, 0.90f, 0.025f), Vector3.up, 0.128f, 0.016f, 14);
            k.Cyl(_dark, new Vector3(-0.18f, 0.80f, 0.02f), new Vector3(0.18f, 0.80f, 0.02f), 0.022f, -1f, 8, 0.005f);
            k.Cyl(_woodDark, new Vector3(-0.22f, 0f, 0.16f), new Vector3(-0.20f, 0.52f, 0.14f), 0.078f, 0.070f, 8, 0.014f);

            // Rope coils wrapped around post and piled on the ground
            for (int i = 0; i < 4; i++)
                k.Ring(_sack, new Vector3(-0.02f, 0.56f + i * 0.048f, 0.03f), Vector3.up, 0.145f, 0.025f, 16);
            k.Ring(_sack, new Vector3(0.14f, 0.032f, -0.15f), Vector3.up, 0.19f, 0.030f, 16);
            k.Ring(_sack, new Vector3(0.13f, 0.072f, -0.14f), Vector3.up, 0.14f, 0.028f, 14);
            k.Ring(_sack, new Vector3(0.14f, 0.105f, -0.15f), Vector3.up, 0.095f, 0.024f, 12);
            k.Tube(_sack, 0.020f, new Vector3(0.08f, 0.56f, -0.08f), new Vector3(0.24f, 0.28f, -0.16f), new Vector3(0.26f, 0.08f, -0.14f));

            // Red-and-cream striped buoy hanging on the south-east side
            Vector3 hb = new Vector3(0.18f, 0.44f, -0.16f);
            k.Cyl(_sack, new Vector3(0.12f, 0.80f, 0.01f), hb + Vector3.up * 0.15f, 0.014f, -1f, 6, 0.003f);
            k.Ball(_red, hb, new Vector3(0.24f, 0.27f, 0.24f), 12);
            k.Ring(_cream, hb, new Vector3(0.12f, 1f, -0.1f).normalized, 0.118f, 0.024f, 14);
            k.Ring(_dark, hb + Vector3.up * 0.14f, Vector3.forward, 0.032f, 0.009f, 10);

            // Second amber buoy resting on the west ground, tied to the stub post
            Vector3 rb = new Vector3(-0.22f, 0.11f, -0.14f);
            Quaternion rr = Quaternion.Euler(28f, -24f, 18f);
            k.Cyl(_amber, rb + rr * Vector3.down * 0.12f, rb + rr * Vector3.up * 0.12f, 0.095f, 0.085f, 10, 0.028f);
            k.Ring(_teal, rb, rr * Vector3.up, 0.094f, 0.018f, 12);
            k.Tube(_sack, 0.012f, new Vector3(-0.20f, 0.36f, 0.12f), new Vector3(-0.25f, 0.24f, -0.02f), rb + rr * Vector3.up * 0.12f);

            // Bunched fishing net scrap with cork floats and damp shore base
            k.Lump(_fabricSage, new Vector3(-0.22f, 0.46f, 0.12f), new Vector3(0.22f, 0.18f, 0.20f), 17f, 0.22f, 7);
            for (int i = 0; i < 3; i++)
                k.Cyl(_woodLight, new Vector3(-0.28f + i * 0.08f, 0.40f - i * 0.06f, 0.02f), new Vector3(-0.24f + i * 0.08f, 0.40f - i * 0.06f, 0.06f), 0.026f, -1f, 7, 0.005f);
            k.Lump(_rock, new Vector3(-0.08f, 0.04f, 0.24f), new Vector3(0.18f, 0.08f, 0.16f), 31f, 0.18f, 6);
            k.Lump(_leaf, new Vector3(-0.14f, 0.06f, 0.08f), new Vector3(0.16f, 0.06f, 0.14f), 37f, 0.18f, 6);
            k.Picture(_wetPatch, new Vector3(0f, 0.008f, -0.02f), 0.72f, 0.70f, Quaternion.Euler(90f, 15f, 0f));
            Tuft(k, new Vector3(-0.28f, 0.01f, 0.26f), 43, 0.22f, 0.07f);
            Tuft(k, new Vector3(0.26f, 0.01f, 0.22f), 49, 0.18f, 0.06f);
        }

        private static void BrokenFence(PropKit k)
        {
            // Ruined wire-mesh fence 4.0 (x) x 0.3 (z), max height 1.5 m, two leaning posts and vines
            Vector3 lBot = new Vector3(-1.82f, 0f, 0.02f), lTop = new Vector3(-1.60f, 1.44f, -0.06f);
            Vector3 rBot = new Vector3(1.82f, 0f, -0.02f), rTop = new Vector3(1.62f, 1.38f, 0.06f);
            Vector3 mBot = new Vector3(0.06f, 0f, 0f), mTop = new Vector3(0.16f, 0.62f, -0.05f);

            // Cracked concrete footings and rusted steel posts
            k.Box(_wall, new Vector3(-1.82f, 0.07f, 0.02f), new Vector3(0.24f, 0.14f, 0.22f), 0.02f, Quaternion.Euler(0f, 5f, -4f));
            k.Box(_wall, new Vector3(1.82f, 0.07f, -0.02f), new Vector3(0.24f, 0.14f, 0.22f), 0.02f, Quaternion.Euler(0f, -6f, 5f));
            k.Box(_wall, new Vector3(0.06f, 0.06f, 0f), new Vector3(0.22f, 0.12f, 0.20f), 0.02f, Quaternion.Euler(0f, 9f, -6f));
            k.Cyl(_rust, lBot, lTop, 0.044f, 0.040f, 8, 0.008f);
            k.Cyl(_rust, rBot, rTop, 0.044f, 0.040f, 8, 0.008f);
            k.Cyl(_rust, mBot, mTop, 0.040f, 0.036f, 8, 0.008f);
            k.Cyl(_dark, lTop, lTop + new Vector3(0.02f, 0.05f, -0.01f), 0.048f, 0.044f, 8, 0.006f);
            k.Cyl(_dark, rTop, rTop + new Vector3(-0.02f, 0.05f, 0.01f), 0.048f, 0.044f, 8, 0.006f);

            // Snapped top pipe rails and sagging bottom tension wire
            Vector3 lMid = new Vector3(-0.24f, 0.86f, -0.06f), rMid = new Vector3(0.36f, 0.72f, 0.04f);
            k.Cyl(_rustPaint, Vector3.Lerp(lBot, lTop, 0.90f), lMid, 0.024f, -1f, 7, 0.005f);
            k.Cyl(_rustPaint, Vector3.Lerp(rBot, rTop, 0.90f), rMid, 0.024f, -1f, 7, 0.005f);
            k.Tube(_dark, 0.010f, new Vector3(-1.78f, 0.18f, 0.01f), new Vector3(0.08f, 0.15f, -0.02f), new Vector3(1.78f, 0.18f, -0.01f));

            // Diamond chain-link wire mesh on the left and right bays
            void MeshBay(Vector3 a0, Vector3 a1, Vector3 b0, Vector3 b1, int cols)
            {
                for (int i = 0; i < cols; i++)
                {
                    float t0 = i / (float)cols, t1 = (i + 1f) / cols;
                    k.Cyl(_steel, Vector3.Lerp(a0, b0, t0), Vector3.Lerp(a1, b1, t1), 0.008f, -1f, 5, 0.002f);
                    k.Cyl(_dark, Vector3.Lerp(a0, b0, t1), Vector3.Lerp(a1, b1, t0), 0.008f, -1f, 5, 0.002f);
                }
            }
            MeshBay(new Vector3(-1.78f, 0.18f, 0.01f), Vector3.Lerp(lBot, lTop, 0.88f), new Vector3(-0.26f, 0.16f, -0.03f), lMid, 5);
            MeshBay(new Vector3(0.38f, 0.16f, 0.02f), rMid, new Vector3(1.78f, 0.18f, -0.01f), Vector3.Lerp(rBot, rTop, 0.88f), 4);

            // Torn wire curls in the breach and a crooked hazard sign on the left bay
            k.Tube(_dark, 0.008f, lMid, new Vector3(-0.08f, 0.78f, -0.09f), new Vector3(-0.16f, 0.56f, -0.04f));
            k.Tube(_dark, 0.008f, rMid, new Vector3(0.20f, 0.64f, 0.08f), new Vector3(0.26f, 0.44f, 0.02f));
            k.Box(_hazard, new Vector3(-1.12f, 0.84f, -0.055f), new Vector3(0.38f, 0.22f, 0.018f), 0.006f, Quaternion.Euler(4f, 0f, -14f));

            // Climbing woody vines and leaf clusters staying inside z in [-0.14, 0.14]
            k.Tube(_woodDark, 0.018f, new Vector3(-1.72f, 0.02f, -0.05f), new Vector3(-1.66f, 0.66f, 0.05f), new Vector3(-1.54f, 1.24f, -0.04f), new Vector3(-0.96f, 1.08f, -0.07f));
            k.Tube(_woodDark, 0.016f, new Vector3(1.74f, 0.02f, 0.04f), new Vector3(1.66f, 0.72f, -0.04f), new Vector3(1.38f, 1.16f, 0.05f), new Vector3(0.86f, 0.96f, 0.02f));
            Vector3[] foliage =
            {
                new Vector3(-1.64f, 0.76f, 0.04f), new Vector3(-1.56f, 1.28f, -0.04f), new Vector3(-1.24f, 1.16f, -0.05f),
                new Vector3(-0.92f, 1.05f, -0.06f), new Vector3(-0.56f, 0.92f, -0.05f), new Vector3(1.64f, 0.84f, -0.04f),
                new Vector3(1.44f, 1.18f, 0.04f), new Vector3(1.06f, 1.04f, 0.03f), new Vector3(0.68f, 0.86f, 0.04f)
            };
            for (int i = 0; i < foliage.Length; i++)
            {
                Material lm = i % 3 == 0 ? _leafWarm : i % 2 == 0 ? _leaf : _leafDeep;
                k.Lump(lm, foliage[i], new Vector3(0.24f, 0.16f, 0.14f), i * 11f + 5f, 0.22f, 7);
            }
            Tuft(k, new Vector3(-1.46f, 0.01f, -0.06f), 19, 0.24f, 0.07f);
            Tuft(k, new Vector3(0.18f, 0.01f, 0.05f), 29, 0.22f, 0.07f);
            Tuft(k, new Vector3(1.52f, 0.01f, -0.06f), 37, 0.24f, 0.07f);
        }

        private static void LeafyRoots(PropKit k)
        {
            // Cracked concrete slabs heaved by roots inside 2.0 x 1.4 m, max height 0.25 m
            k.Box(_asphalt, new Vector3(-0.46f, 0.024f, 0.20f), new Vector3(0.94f, 0.048f, 0.72f), 0.014f, Quaternion.Euler(3f, 5f, -4f));
            k.Box(_wall, new Vector3(0.46f, 0.022f, 0.16f), new Vector3(0.92f, 0.044f, 0.76f), 0.014f, Quaternion.Euler(-2f, -7f, 4f));
            k.Box(_asphalt, new Vector3(-0.34f, 0.020f, -0.34f), new Vector3(0.86f, 0.040f, 0.56f), 0.014f, Quaternion.Euler(-4f, -4f, -3f));
            k.Box(_wall, new Vector3(0.48f, 0.022f, -0.32f), new Vector3(0.84f, 0.042f, 0.58f), 0.014f, Quaternion.Euler(3f, 8f, 3f));
            k.Lump(_earth, new Vector3(-0.08f, 0.03f, 0.02f), new Vector3(0.86f, 0.07f, 0.64f), 7f, 0.18f, 8);
            k.Picture(_leaves, new Vector3(0.32f, 0.052f, 0.22f), 0.62f, 0.50f, Quaternion.Euler(90f, 24f, 0f));

            // Small concrete rubble chips pushed aside by the roots
            Vector3[] chips =
            {
                new Vector3(-0.72f, 0.03f, -0.14f), new Vector3(0.22f, 0.035f, -0.52f),
                new Vector3(0.76f, 0.03f, 0.02f), new Vector3(-0.18f, 0.03f, 0.54f)
            };
            for (int i = 0; i < chips.Length; i++)
                k.Lump(i % 2 == 0 ? _wall : _rock, chips[i], new Vector3(0.18f, 0.06f, 0.14f), i * 13f + 3f, 0.20f, 6);

            // Central root knot and five tapering creeping roots (all <= 0.25 m high)
            k.Lump(_bark, new Vector3(-0.10f, 0.10f, 0.06f), new Vector3(0.40f, 0.20f, 0.34f), 19f, 0.20f, 8);
            Vector3[][] roots =
            {
                new[] { new Vector3(-0.14f, 0.12f, 0.04f), new Vector3(-0.44f, 0.13f, -0.06f), new Vector3(-0.68f, 0.06f, -0.22f), new Vector3(-0.88f, 0.015f, -0.34f) },
                new[] { new Vector3(-0.04f, 0.11f, 0.02f), new Vector3(0.28f, 0.11f, -0.08f), new Vector3(0.58f, 0.055f, -0.18f), new Vector3(0.84f, 0.015f, -0.28f) },
                new[] { new Vector3(-0.04f, 0.11f, 0.10f), new Vector3(0.26f, 0.12f, 0.22f), new Vector3(0.56f, 0.06f, 0.32f), new Vector3(0.86f, 0.015f, 0.42f) },
                new[] { new Vector3(-0.16f, 0.11f, 0.12f), new Vector3(-0.42f, 0.10f, 0.28f), new Vector3(-0.64f, 0.05f, 0.38f), new Vector3(-0.84f, 0.015f, 0.46f) },
                new[] { new Vector3(-0.10f, 0.10f, -0.02f), new Vector3(-0.12f, 0.09f, -0.24f), new Vector3(-0.06f, 0.045f, -0.44f), new Vector3(-0.04f, 0.015f, -0.60f) }
            };
            for (int r = 0; r < roots.Length; r++)
            {
                Material rm = r % 2 == 0 ? _bark : _woodDark;
                for (int s = 0; s < 3; s++)
                    k.Cyl(rm, roots[r][s], roots[r][s + 1], 0.068f - s * 0.018f, 0.050f - s * 0.016f, 7, 0.008f);
            }
            // Small forked root tendrils
            k.Cyl(_woodDark, new Vector3(0.28f, 0.10f, -0.08f), new Vector3(0.46f, 0.02f, -0.46f), 0.034f, 0.014f, 6, 0.005f);
            k.Cyl(_bark, new Vector3(-0.42f, 0.09f, 0.28f), new Vector3(-0.28f, 0.02f, 0.56f), 0.032f, 0.014f, 6, 0.005f);

            // Creeping moss cushions, low leaves and short crack grass
            Vector3[] moss =
            {
                new Vector3(-0.08f, 0.16f, 0.08f), new Vector3(-0.42f, 0.08f, -0.08f), new Vector3(0.26f, 0.07f, -0.06f),
                new Vector3(0.32f, 0.08f, 0.24f), new Vector3(-0.44f, 0.07f, 0.30f), new Vector3(-0.12f, 0.06f, -0.26f),
                new Vector3(0.62f, 0.05f, 0.32f), new Vector3(-0.68f, 0.05f, -0.24f)
            };
            for (int i = 0; i < moss.Length; i++)
            {
                Material mm = i % 3 == 0 ? _leafWarm : i % 2 == 0 ? _leaf : _leafDeep;
                k.Lump(mm, moss[i], new Vector3(0.26f, 0.08f, 0.22f), i * 17f + 9f, 0.22f, 7);
                float ang = i * 47f + V(i * 5, -18f, 18f);
                Vector3 along = Quaternion.Euler(0f, ang, 0f) * new Vector3(0f, 0.035f, 0.18f);
                k.Leaf(i % 2 == 0 ? _leafWarm : _leaf, moss[i] + Vector3.up * 0.02f, along, Vector3.up, 0.095f);
            }
            Tuft(k, new Vector3(-0.34f, 0.03f, 0.02f), 61, 0.18f, 0.07f);
            Tuft(k, new Vector3(0.16f, 0.03f, 0.18f), 67, 0.17f, 0.06f);
            Tuft(k, new Vector3(0.08f, 0.02f, -0.34f), 73, 0.16f, 0.06f);
        }
    }

    public static partial class IconModels
    {
        private static void AddMedKey()
        {
            _makers["key_medroom"] = k =>
            {
                // Small steel key with split keyring, twine loop and cream medical cross tag
                k.Ring(Steel, new Vector3(0f, 0.68f, 0f), Vector3.forward, 0.25f, 0.085f, 36);
                R(Gunmetal, 0f, 0.68f, -0.045f, Vector3.forward, 0.25f, 0.022f);
                C(Steel, 0f, -0.96f, 0f, 0f, 0.42f, 0f, 0.088f);
                C(Gunmetal, 0f, 0.22f, 0f, 0f, 0.36f, 0f, 0.145f);
                R(Iron, 0f, 0.04f, 0f, Vector3.up, 0.095f, 0.018f);
                C(Steel, 0f, -1.00f, 0f, 0f, -0.92f, 0f, 0.068f, 0.088f);
                P(Steel, 0f, 0.10f,
                    0.04f, -0.92f, 0.36f, -0.92f, 0.36f, -0.80f, 0.22f, -0.80f,
                    0.22f, -0.71f, 0.34f, -0.71f, 0.34f, -0.58f, 0.04f, -0.58f);

                // Split keyring and twine loop tying the tag
                k.Ring(Steel, new Vector3(0.22f, 0.90f, 0f), Vector3.forward, 0.18f, 0.032f, 28);
                k.Ring(Tan, new Vector3(0.46f, 0.71f, -0.01f), new Vector3(0.28f, 0.22f, 1f).normalized, 0.145f, 0.024f, 24);
                S(TanDark, 0.52f, 0.64f, -0.03f, 0.07f, 0.07f, 0.07f);

                // Cream tag with brass eyelet and red cross
                k.At(new Vector3(0.64f, 0.36f, -0.02f), Quaternion.Euler(0f, -8f, 16f));
                P(Cream, 0f, 0.10f, RoundRect(0f, 0f, 0.56f, 0.78f, 0.09f), 0.02f);
                H(Brass, 0f, 0.27f, -0.055f, 0f, 0.27f, 0.055f, 0.075f, 0.042f);
                C(Void, 0f, 0.27f, -0.052f, 0f, 0.27f, 0.052f, 0.04f);
                CrossSign(Red, 0f, -0.03f, -0.058f, 0.38f);
                B(Red, 0f, -0.29f, -0.055f, 0.34f, 0.035f, 0.015f, 0.004f);
                k.At(0f, 0f, 0f);

                return new View { yaw = -16f, pitch = 14f, roll = -36f };
            };
        }
    }
}
#endif
