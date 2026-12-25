#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ old boat dock

        private static void BoatShed(PropKit k)
        {
            // Plank floor (top at y = 0.034 <= 0.04), middle kept open for movement
            k.Box(_woodDark, new Vector3(0f, 0.005f, 0f), new Vector3(7.52f, 0.010f, 5.70f), 0f);
            for (int i = 0; i < 12; i++)
                k.Box(i % 4 == 0 ? _woodDark : i % 3 == 1 ? _woodLight : _woodFloor, new Vector3(0f, 0.020f, -2.62f + i * 0.476f), new Vector3(7.48f, 0.028f, 0.44f), 0.008f);

            // Plinths, plank walls (north z=+2.86, west x=-3.86, east half x=+3.86 z=0..3) and timber posts
            k.Box(_wall, new Vector3(0f, 0.11f, 2.86f), new Vector3(7.96f, 0.22f, 0.28f), 0.02f);
            k.Box(_wall, new Vector3(-3.86f, 0.11f, 0f), new Vector3(0.28f, 0.22f, 5.96f), 0.02f);
            k.Box(_wall, new Vector3(3.86f, 0.11f, 1.49f), new Vector3(0.28f, 0.22f, 2.98f), 0.02f);
            for (int c = 0; c < 7; c++)
            {
                float y = 0.38f + c * 0.325f;
                Material pm = c % 2 == 0 ? _woodDark : _woodLight;
                k.Box(pm, new Vector3(0f, y, 2.86f), new Vector3(7.80f, 0.30f, 0.24f), 0.014f);
                k.Box(pm, new Vector3(-3.86f, y, 0f), new Vector3(0.24f, 0.30f, 5.80f), 0.014f);
                k.Box(pm, new Vector3(3.86f, y, 1.49f), new Vector3(0.24f, 0.30f, 2.82f), 0.014f);
            }
            Vector2[] posts = { new Vector2(-3.84f, -2.84f), new Vector2(-3.84f, 0f), new Vector2(-3.84f, 2.84f), new Vector2(0f, 2.84f), new Vector2(3.84f, 2.84f), new Vector2(3.84f, 0.14f) };
            foreach (Vector2 p in posts)
                k.Box(_woodDark, new Vector3(p.x, 1.31f, p.y), new Vector3(0.32f, 2.62f, 0.32f), 0.022f);

            // Rafters and patched rusted tin + leaf roof covering z = 1.0..3.3
            Quaternion roofRot = Quaternion.Euler(-4f, 0f, 0f);
            for (int i = 0; i < 7; i++)
                k.Box(_woodDark, new Vector3(-3.78f + i * 1.26f, 2.72f, 1.95f), new Vector3(0.10f, 0.12f, 2.68f), 0.014f, roofRot);
            foreach (float pz in new[] { 1.18f, 2.16f, 3.12f })
                k.Box(_woodLight, new Vector3(0f, 2.79f + (pz - 2.15f) * 0.07f, pz), new Vector3(7.96f, 0.06f, 0.09f), 0.01f, roofRot);
            Material[] roofMats = { _rust, _sack, _sack, _rust, _woodDark, _sack, _rust, _sack, _sack, _rust };
            for (int i = 0; i < 10; i++)
            {
                bool thatch = roofMats[i] == _sack;
                float x = -3.60f + i * 0.80f;
                k.Box(roofMats[i], new Vector3(x, 2.87f + (i % 2) * 0.018f, 2.15f), new Vector3(0.82f, thatch ? 0.06f : 0.032f, 2.30f), thatch ? 0.024f : 0.01f, roofRot);
            }
            k.Picture(_rustStain, new Vector3(1.1f, 2.93f, 2.15f), 1.9f, 1.5f, roofRot * Quaternion.Euler(90f, 16f, 0f));
            k.Picture(_leaves, new Vector3(-1.9f, 2.94f, 2.25f), 1.7f, 1.4f, roofRot * Quaternion.Euler(90f, -24f, 0f));
            k.Lump(_leaf, new Vector3(-3.1f, 2.96f, 2.55f), new Vector3(0.55f, 0.14f, 0.45f), 3.1f, 0.22f, 7);

            // Empty workbench table centered at (2.6, 1.6), size 1.2 x 0.8, tabletop top at y = 0.75
            k.Box(_woodLight, new Vector3(2.6f, 0.72f, 1.6f), new Vector3(1.20f, 0.06f, 0.80f), 0.015f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                    k.Box(_woodDark, new Vector3(2.6f + a * 0.50f, 0.362f, 1.6f + b * 0.31f), new Vector3(0.08f, 0.656f, 0.08f), 0.012f);
            for (int b = -1; b <= 1; b += 2)
                k.Box(_woodDark, new Vector3(2.6f, 0.22f, 1.6f + b * 0.31f), new Vector3(0.96f, 0.055f, 0.055f), 0.01f);

            // Half-built small wooden boat on two trestles along west wall (keeps NW x -3.4..-1.8 z 1.6..2.6 clear)
            foreach (float tz in new[] { -1.35f, 0.15f })
            {
                k.Box(_woodDark, new Vector3(-2.85f, 0.46f, tz), new Vector3(0.98f, 0.08f, 0.09f), 0.014f);
                for (int s = -1; s <= 1; s += 2)
                    k.Cyl(_woodDark, new Vector3(-2.85f + s * 0.46f, 0.034f, tz), new Vector3(-2.85f + s * 0.34f, 0.46f, tz), 0.036f, 0.032f, 6, 0.006f);
            }
            k.Box(_woodDark, new Vector3(-2.85f, 0.53f, -0.60f), new Vector3(0.11f, 0.07f, 2.52f), 0.012f);
            for (int r = 0; r < 6; r++)
            {
                float rz = -1.60f + r * 0.40f;
                float hw = 0.48f - Mathf.Abs(rz + 0.60f) * 0.14f;
                k.Box(_woodLight, new Vector3(-2.85f, 0.57f, rz), new Vector3(hw * 2f, 0.045f, 0.055f), 0.01f);
                for (int s = -1; s <= 1; s += 2)
                    k.Box(_woodLight, new Vector3(-2.85f + s * hw, 0.77f, rz), new Vector3(0.045f, 0.42f, 0.055f), 0.01f, Quaternion.Euler(0f, 0f, -s * 14f));
            }
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, new Vector3(-2.85f + s * 0.44f, 0.67f, -0.60f), new Vector3(0.045f, 0.19f, 2.38f), 0.01f, Quaternion.Euler(0f, 0f, -s * 14f));
                if (s > 0) k.Box(_woodLight, new Vector3(-2.85f + s * 0.50f, 0.87f, -0.95f), new Vector3(0.042f, 0.16f, 1.45f), 0.01f, Quaternion.Euler(0f, 0f, -14f));
            }

            // Hanging fishing net on north wall pegs with cork floats (x -1.2..+0.9, flush to wall)
            k.Cyl(_woodDark, new Vector3(-1.30f, 2.12f, 2.66f), new Vector3(0.98f, 2.12f, 2.66f), 0.032f, -1f, 7, 0.008f);
            for (int i = 0; i < 8; i++)
            {
                float nx = -1.16f + i * 0.29f;
                float nh = V(i * 7 + 3, 0.92f, 1.38f);
                k.Box(_fabricSage, new Vector3(nx, 2.10f - nh * 0.5f, 2.64f), new Vector3(0.18f, nh, 0.03f), 0.012f, Quaternion.Euler(V(i * 5, -5f, 5f), 0f, V(i * 9, -6f, 6f)));
                k.Ball(i % 2 == 0 ? _amber : _red, new Vector3(nx, 2.10f - (i % 3) * 0.04f, 2.61f), new Vector3(0.07f, 0.055f, 0.055f), 6);
            }
            k.Picture(_stencilCargo, new Vector3(1.52f, 1.70f, 2.73f), 0.65f, 0.45f);

            // Oars leaning against the east wall south of the table (z = 0.24..0.86)
            for (int o = 0; o < 3; o++)
            {
                float oz = 0.26f + o * 0.28f;
                Vector3 bot = new Vector3(3.48f + (o % 2) * 0.06f, 0.04f, oz);
                Vector3 top = new Vector3(3.70f, 2.02f + V(o * 11, -0.08f, 0.10f), oz + 0.04f);
                k.Cyl(_woodLight, bot, top, 0.024f, 0.022f, 6, 0.005f);
                k.Box(o == 1 ? _teal : o == 2 ? _red : _woodLight, Vector3.Lerp(bot, top, 0.20f), new Vector3(0.032f, 0.56f, 0.15f), 0.01f, Quaternion.Euler(0f, 0f, -6f));
            }

            // Coiled rope and base grass tufts inside footprint
            k.Ring(_sack, new Vector3(-3.32f, 0.08f, -2.42f), Vector3.up, 0.24f, 0.048f, 12);
            Tuft(k, new Vector3(-3.90f, 0f, -2.92f), 11, 0.26f, 0.07f);
            Tuft(k, new Vector3(3.90f, 0f, 0.04f), 19, 0.22f, 0.06f);
            k.Lump(_leafDeep, new Vector3(-3.84f, 0.07f, -1.65f), new Vector3(0.28f, 0.14f, 0.46f), 5.2f, 0.2f, 7);
        }

        private static void SunkenSampan(PropKit k)
        {
            // Grounded wooden sampan tilted 8 degrees, 8.5 (Z) x 2.6 (X) x 1.7 (Y)
            Matrix4x4 ground = k.Frame;
            k.Shift(new Vector3(0f, -0.06f, 0f), Quaternion.Euler(1.2f, 0f, -8f));

            float[] zs = { -4.08f, -2.40f, 0.0f, 2.25f, 4.06f };
            float[] wb = { 0.30f, 0.78f, 0.88f, 0.66f, 0.05f };
            float[] wt = { 0.50f, 1.02f, 1.12f, 0.90f, 0.08f };
            float[] hy = { 0.92f, 0.78f, 0.74f, 0.84f, 1.10f };

            // Keel, deck floorboards and interior curved ribs
            k.Box(_woodDark, new Vector3(0f, 0.08f, -0.02f), new Vector3(0.18f, 0.10f, 7.90f), 0.018f);
            for (int i = 0; i < 12; i++)
            {
                float z = -3.45f + i * 0.60f;
                float hw = 0.86f - Mathf.Abs(z) * 0.16f;
                if (hw < 0.20f) continue;
                k.Box(i % 3 == 0 ? _woodDark : _woodFloor, new Vector3(0f, 0.16f, z), new Vector3(hw * 2f - 0.06f, 0.045f, 0.54f), 0.01f, Quaternion.Euler(0f, V(i * 5, -1.8f, 1.8f), 0f));
                if (i % 2 == 0)
                    for (int s = -1; s <= 1; s += 2)
                        k.Box(_woodLight, new Vector3(s * (hw + 0.06f), 0.44f, z), new Vector3(0.05f, 0.56f, 0.06f), 0.01f, Quaternion.Euler(0f, 0f, -s * 18f));
            }

            // Stern transom and tapered bow prow
            k.Prism(_woodDark, new[] { new Vector2(-0.32f, 0.10f), new Vector2(0.32f, 0.10f), new Vector2(0.52f, 0.92f), new Vector2(-0.52f, 0.92f) }, -4.08f, 0.10f, 0.018f);
            k.Prism(_woodDark, new[] { new Vector2(-0.07f, 0.16f), new Vector2(0.07f, 0.16f), new Vector2(0.24f, 1.06f), new Vector2(-0.24f, 1.06f) }, 3.84f, 0.42f, 0.018f);
            k.Box(_woodLight, new Vector3(0f, 0.64f, 4.06f), new Vector3(0.10f, 0.96f, 0.14f), 0.02f, Quaternion.Euler(14f, 0f, 0f));

            // Hull strakes (broken open along lifted west side z = 0..2.25)
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < 4; i++)
                {
                    Vector3 loA = new Vector3(s * Mathf.Lerp(wb[i], wt[i], 0.28f), Mathf.Lerp(0.12f, hy[i], 0.28f), zs[i]);
                    Vector3 loB = new Vector3(s * Mathf.Lerp(wb[i + 1], wt[i + 1], 0.28f), Mathf.Lerp(0.14f, hy[i + 1], 0.28f), zs[i + 1]);
                    Vector3 hiA = new Vector3(s * Mathf.Lerp(wb[i], wt[i], 0.76f), Mathf.Lerp(0.12f, hy[i], 0.76f), zs[i]);
                    Vector3 hiB = new Vector3(s * Mathf.Lerp(wb[i + 1], wt[i + 1], 0.76f), Mathf.Lerp(0.14f, hy[i + 1], 0.76f), zs[i + 1]);
                    Vector3 topA = new Vector3(s * wt[i], hy[i], zs[i]);
                    Vector3 topB = new Vector3(s * wt[i + 1], hy[i + 1], zs[i + 1]);
                    float flare = -s * 17f;
                    BoatStrake(k, _woodDark, loA, loB, 0.34f, 0.075f, flare);
                    if (s == -1 && i == 2)
                    {
                        // Broken hull planks on port side
                        k.Box(_woodLight, new Vector3(-0.98f, 0.56f, 0.42f), new Vector3(0.06f, 0.22f, 0.88f), 0.012f, Quaternion.Euler(8f, 9f, 22f));
                        k.Box(_woodDark, new Vector3(-0.92f, 0.60f, 1.88f), new Vector3(0.06f, 0.20f, 0.76f), 0.012f, Quaternion.Euler(-12f, -14f, 14f));
                        k.Box(_woodLight, new Vector3(-0.84f, 0.32f, 1.15f), new Vector3(0.055f, 0.18f, 0.72f), 0.01f, Quaternion.Euler(6f, -18f, 36f));
                    }
                    else
                    {
                        BoatStrake(k, i == 3 ? _woodLight : _woodDark, hiA, hiB, 0.35f, 0.075f, flare);
                        BoatStrake(k, _woodLight, topA, topB, 0.08f, 0.10f, 0f);
                    }
                }
                // Painted boat eyes near the bow (+Z)
                k.Ball(_cream, new Vector3(s * 0.54f, 0.82f, 3.16f), new Vector3(0.07f, 0.15f, 0.24f), 7);
                k.Ball(_black, new Vector3(s * 0.57f, 0.82f, 3.18f), new Vector3(0.05f, 0.075f, 0.11f), 7);
                k.Box(_red, new Vector3(s * 0.32f, 0.94f, 3.60f), new Vector3(0.05f, 0.09f, 0.48f), 0.01f, Quaternion.Euler(-10f, s * -22f, 0f));
            }

            // Cross thwarts and arched _sack leaf canopy with a torn hole in the top
            foreach (float tz in new[] { -3.15f, 1.75f, 2.85f })
                k.Box(_woodLight, new Vector3(0f, 0.56f, tz), new Vector3(1.66f - Mathf.Abs(tz) * 0.22f, 0.06f, 0.38f), 0.014f);
            float[] hoopZ = { -2.30f, -1.52f, -0.74f, 0.04f, 0.82f };
            for (int h = 0; h < hoopZ.Length; h++)
            {
                for (int a = 0; a < 5; a++)
                {
                    float a0 = Mathf.Lerp(-74f, 74f, a / 5f) * Mathf.Deg2Rad;
                    float a1 = Mathf.Lerp(-74f, 74f, (a + 1) / 5f) * Mathf.Deg2Rad;
                    Vector3 p0 = new Vector3(Mathf.Sin(a0) * 1.06f, 0.68f + Mathf.Cos(a0) * 0.90f, hoopZ[h]);
                    Vector3 p1 = new Vector3(Mathf.Sin(a1) * 1.06f, 0.68f + Mathf.Cos(a1) * 0.90f, hoopZ[h]);
                    if (h == 2 && a == 2) continue;
                    k.Cyl(_woodLight, p0, p1, 0.026f, -1f, 6, 0.005f);
                    if (h < hoopZ.Length - 1)
                    {
                        bool hole = (h == 1 && (a == 1 || a == 2)) || (h == 2 && a == 2);
                        if (hole) continue;
                        float am = (a0 + a1) * 0.5f;
                        Vector3 mc = new Vector3(Mathf.Sin(am) * 1.08f, 0.68f + Mathf.Cos(am) * 0.92f, (hoopZ[h] + hoopZ[h + 1]) * 0.5f);
                        k.Box(_sack, mc, new Vector3(0.48f, 0.055f, 0.82f), 0.02f, Quaternion.Euler(0f, 0f, -am * Mathf.Rad2Deg));
                    }
                }
            }
            k.Box(_sack, new Vector3(-0.34f, 1.38f, -1.10f), new Vector3(0.36f, 0.045f, 0.52f), 0.015f, Quaternion.Euler(14f, 12f, 38f));
            k.Picture(_leaves, new Vector3(0.45f, 1.54f, -0.35f), 0.95f, 0.95f, Quaternion.Euler(90f, 20f, -24f));

            // Reset frame for grounded mud berms, moss and shoreline tufts
            k.Frame = ground;
            for (int m = 0; m < 6; m++)
            {
                float mz = -2.8f + m * 1.15f;
                float mx = m % 2 == 0 ? 0.98f : -0.92f;
                k.Lump(m % 3 == 0 ? _leafDeep : _leaf, new Vector3(mx, 0.24f + (m % 2) * 0.22f, mz), new Vector3(0.34f, 0.22f, 0.56f), m * 2.7f + 1f, 0.22f, 7);
                k.Ball(m % 2 == 0 ? _earth : _dirt, new Vector3(mx * 0.96f, 0.06f, mz - 0.25f), new Vector3(0.52f, 0.16f, 0.92f), 7);
            }
            Tuft(k, new Vector3(1.12f, 0f, -1.95f), 31, 0.30f, 0.08f);
            Tuft(k, new Vector3(-1.05f, 0f, 1.45f), 43, 0.26f, 0.07f);
            Tuft(k, new Vector3(0.92f, 0f, 2.70f), 57, 0.24f, 0.06f);
        }

        private static void NetPoles(PropKit k)
        {
            // Three bamboo/wood drying posts across 5.0 (X) x 0.6 (Z), height 2.2
            float[] px = { -2.34f, 0f, 2.34f };
            Vector3[] tops = new Vector3[3];
            for (int i = 0; i < 3; i++)
            {
                float h = V(i * 9 + 1, 2.12f, 2.20f);
                Vector3 bot = new Vector3(px[i], 0f, V(i * 9 + 2, -0.04f, 0.04f));
                Vector3 top = new Vector3(px[i] + V(i * 9 + 3, -0.05f, 0.05f), h, V(i * 9 + 4, -0.05f, 0.05f));
                tops[i] = Vector3.Lerp(bot, top, 0.94f);
                k.Cyl(_woodDark, bot, top, 0.054f, 0.042f, 8, 0.012f);
                k.Ring(_sack, tops[i], Vector3.up, 0.054f, 0.018f, 10);
                // Short stabilizing props within z = -0.28..+0.28
                float side = i == 1 ? -1f : 1f;
                k.Cyl(_woodLight, new Vector3(px[i], 0f, side * 0.26f), Vector3.Lerp(bot, top, 0.32f), 0.026f, 0.022f, 6, 0.006f);
                k.Ball(_rock, new Vector3(px[i] + (i == 0 ? 0.08f : -0.08f), 0.06f, -side * 0.12f), new Vector3(0.22f, 0.13f, 0.20f), 6);
            }

            // Top ridge pole and sagging lower guide cord
            k.Cyl(_woodLight, new Vector3(-2.48f, 2.04f, 0f), new Vector3(2.48f, 2.06f, 0f), 0.032f, 0.028f, 8, 0.008f);
            for (int span = 0; span < 2; span++)
            {
                float x0 = px[span], x1 = px[span + 1];
                Vector3 prevTop = new Vector3(x0, 2.02f, 0f);
                Vector3 prevBot = new Vector3(x0, 0.44f, 0f);
                for (int s = 1; s <= 6; s++)
                {
                    float t = s / 6f;
                    float sag = Mathf.Sin(t * Mathf.PI);
                    Vector3 curTop = new Vector3(Mathf.Lerp(x0, x1, t), 2.02f - sag * 0.14f, sag * (span == 0 ? -0.06f : 0.06f));
                    Vector3 curBot = new Vector3(Mathf.Lerp(x0, x1, t), 0.44f - sag * 0.16f, sag * (span == 0 ? 0.10f : -0.10f));
                    k.Cyl(_sack, prevTop, curTop, 0.010f, -1f, 5, 0.003f);
                    k.Cyl(_fabricSage, prevBot, curBot, 0.011f, -1f, 5, 0.003f);
                    prevTop = curTop;
                    prevBot = curBot;
                }
            }

            // Thin multi-strand _fabricSage fishing net + diagonal mesh cords + _amber/_red floats
            for (int i = 0; i < 20; i++)
            {
                float u = i / 19f;
                float x = Mathf.Lerp(-2.22f, 2.22f, u);
                float localT = (x < 0f) ? Mathf.InverseLerp(-2.34f, 0f, x) : Mathf.InverseLerp(0f, 2.34f, x);
                float sag = Mathf.Sin(localT * Mathf.PI);
                float yTop = 2.02f - sag * 0.14f;
                float yBot = 0.40f - sag * 0.16f + V(i * 11 + 1, -0.06f, 0.16f);
                float zTop = sag * (x < 0f ? -0.05f : 0.05f);
                float zBot = sag * (x < 0f ? 0.12f : -0.12f) + V(i * 11 + 2, -0.04f, 0.04f);

                if (i % 3 == 0)
                    k.Box(_fabricSage, new Vector3(x, (yTop + yBot) * 0.5f, (zTop + zBot) * 0.5f), new Vector3(0.085f, yTop - yBot, 0.014f), 0.005f, Quaternion.Euler(V(i * 7, -8f, 8f), V(i * 13, -12f, 12f), 0f));
                else
                    k.Cyl(_fabricSage, new Vector3(x, yTop, zTop), new Vector3(x + V(i * 5, -0.05f, 0.05f), yBot, zBot), 0.012f, 0.009f, 5, 0.003f);

                if (i < 19 && i % 2 == 0)
                    k.Cyl(_fabricSage, new Vector3(x, yTop - 0.35f, zTop), new Vector3(x + 0.44f, yBot + 0.32f, zBot), 0.009f, -1f, 5, 0.002f);

                // Cork and plastic floats along top and lower hems
                if (i % 2 == 0)
                {
                    Material fm = (i / 2) % 2 == 0 ? _amber : _red;
                    k.Cyl(fm, new Vector3(x - 0.045f, yTop - 0.01f, zTop), new Vector3(x + 0.045f, yTop - 0.01f, zTop), 0.036f, -1f, 8, 0.01f);
                }
                if (i % 4 == 1)
                    k.Ball((i / 4) % 2 == 0 ? _red : _amber, new Vector3(x, yBot + 0.10f, zBot), new Vector3(0.085f, 0.075f, 0.075f), 7);
            }

            // Gathered net tail, spare rope coil and tufts
            k.Lump(_fabricSage, new Vector3(-2.08f, 0.18f, 0.08f), new Vector3(0.46f, 0.24f, 0.34f), 2.4f, 0.20f, 7);
            k.Ring(_sack, new Vector3(2.14f, 0.05f, -0.08f), Vector3.up, 0.17f, 0.036f, 12);
            Tuft(k, new Vector3(-2.36f, 0f, -0.22f), 61, 0.24f, 0.06f);
            Tuft(k, new Vector3(0.10f, 0f, 0.22f), 73, 0.22f, 0.05f);
        }

        private static void Slipway(PropKit k)
        {
            // Flat boat-hauling slipway: 2.6 (X) x 6.0 (Z), max height <= 0.05 m (walkable)
            k.Box(_dirt, new Vector3(0f, 0.006f, 0f), new Vector3(2.54f, 0.012f, 5.94f), 0.004f);

            // Cross sleepers resting on the ground (top at y = 0.022)
            for (int i = 0; i < 11; i++)
            {
                float z = -2.80f + i * 0.56f;
                float yaw = V(i * 7 + 1, -1.2f, 1.2f);
                k.Box(i % 3 == 0 ? _woodDark : _woodFloor, new Vector3(V(i * 7 + 2, -0.02f, 0.02f), 0.011f, z), new Vector3(2.48f, 0.022f, 0.15f), 0.006f, Quaternion.Euler(0f, yaw, 0f));
            }

            // Twin longitudinal wooden slide rails (top at y = 0.046 <= 0.05) with rusted iron splice plates
            for (int s = -1; s <= 1; s += 2)
            {
                float rx = s * 0.88f;
                for (int seg = 0; seg < 3; seg++)
                {
                    float sz = -1.96f + seg * 1.96f;
                    Material rm = (seg + (s > 0 ? 1 : 0)) % 2 == 0 ? _woodLight : _woodDark;
                    k.Box(rm, new Vector3(rx, 0.034f, sz), new Vector3(0.15f, 0.024f, 1.92f), 0.006f);
                }
                foreach (float jz in new[] { -0.98f, 0.98f })
                    k.Box(_rust, new Vector3(rx, 0.047f, jz), new Vector3(0.17f, 0.006f, 0.24f), 0.002f);
            }

            // Low center traction planks between rails (top at y = 0.032)
            for (int c = -1; c <= 1; c += 2)
                k.Box(_woodFloor, new Vector3(c * 0.34f, 0.024f, 0f), new Vector3(0.28f, 0.016f, 5.76f), 0.005f);

            // Nine wooden log rollers with iron end collars (top at y = 0.048 <= 0.05)
            for (int r = 0; r < 9; r++)
            {
                float rz = -2.48f + r * 0.62f;
                float rOff = V(r * 13 + 3, -0.02f, 0.02f);
                k.Cyl(r % 3 == 1 ? _woodDark : _woodLight, new Vector3(-0.74f, 0.025f, rz + rOff), new Vector3(0.74f, 0.025f, rz - rOff), 0.022f, -1f, 8, 0.005f);
                for (int s = -1; s <= 1; s += 2)
                    k.Cyl(_rust, new Vector3(s * 0.66f, 0.025f, rz), new Vector3(s * 0.78f, 0.025f, rz), 0.023f, -1f, 8, 0.004f);
            }

            // Flat iron mooring plate at north end, wet stains, fallen leaves and low moss
            k.Box(_rustPaint, new Vector3(0f, 0.032f, 2.76f), new Vector3(0.56f, 0.026f, 0.28f), 0.008f);
            k.Ring(_dark, new Vector3(0f, 0.044f, 2.76f), Vector3.up, 0.08f, 0.006f, 12);
            k.Picture(_wetPatch, new Vector3(0.10f, 0.036f, -1.65f), 1.55f, 1.75f, Quaternion.Euler(90f, 12f, 0f));
            k.Picture(_leaves, new Vector3(-0.72f, 0.037f, 1.35f), 0.85f, 0.85f, Quaternion.Euler(90f, -35f, 0f));
            k.Box(_leafDeep, new Vector3(-1.12f, 0.022f, -1.10f), new Vector3(0.24f, 0.034f, 0.64f), 0.015f, Quaternion.Euler(0f, 8f, 0f));
            k.Box(_leaf, new Vector3(1.10f, 0.022f, 0.72f), new Vector3(0.22f, 0.032f, 0.52f), 0.014f, Quaternion.Euler(0f, -6f, 0f));
        }

        // ------------------------------------------------------------------ locked medical room

        private static void MedRoom(PropKit k)
        {
            // Checkered floor (top at y = 0.036 <= 0.04) and metal doorway threshold
            k.Box(_checker, new Vector3(0f, 0.018f, 0f), new Vector3(5.64f, 0.036f, 4.84f), 0.006f);
            k.Box(_tread, new Vector3(0f, 0.014f, -2.58f), new Vector3(2.20f, 0.028f, 0.42f), 0.006f);

            // Four 0.4-thick walls (height 2.7) in peeling _cream wood with _teal trim; open doorway x -1.1..+1.1
            k.Box(_cream, new Vector3(0f, 1.35f, 2.60f), new Vector3(6.40f, 2.70f, 0.40f), 0.02f);
            k.Box(_cream, new Vector3(-3.00f, 1.35f, 0f), new Vector3(0.40f, 2.70f, 5.60f), 0.02f);
            k.Box(_cream, new Vector3(3.00f, 1.35f, 0f), new Vector3(0.40f, 2.70f, 5.60f), 0.02f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_cream, new Vector3(s * 2.15f, 1.35f, -2.60f), new Vector3(2.10f, 2.70f, 0.40f), 0.02f);

            // Plinth, _teal corner/jamb posts, wainscot and top trim rails
            foreach (float py in new[] { 0.12f, 0.94f, 2.60f })
            {
                Material tm = py < 0.5f ? _wall : _teal;
                float th = py < 0.5f ? 0.24f : 0.14f;
                k.Box(tm, new Vector3(0f, py, 2.60f), new Vector3(6.40f, th, 0.43f), 0.014f);
                k.Box(tm, new Vector3(-3.00f, py, 0f), new Vector3(0.43f, th, 5.60f), 0.014f);
                k.Box(tm, new Vector3(3.00f, py, 0f), new Vector3(0.43f, th, 5.60f), 0.014f);
                for (int s = -1; s <= 1; s += 2)
                    k.Box(tm, new Vector3(s * 2.15f, py, -2.60f), new Vector3(2.10f, th, 0.43f), 0.014f);
            }
            Vector2[] trimPosts = { new Vector2(-3.0f, -2.6f), new Vector2(3.0f, -2.6f), new Vector2(-3.0f, 2.6f), new Vector2(3.0f, 2.6f), new Vector2(-1.14f, -2.6f), new Vector2(1.14f, -2.6f) };
            foreach (Vector2 p in trimPosts)
                k.Box(_teal, new Vector3(p.x, 1.35f, p.y), new Vector3(0.14f, 2.70f, 0.44f), 0.015f);

            // Peeling wood patches and _red cross signs on _cream plaques flanking the south doorway
            k.Box(_woodLight, new Vector3(-2.45f, 1.34f, -2.805f), new Vector3(0.58f, 0.24f, 0.02f), 0.006f, Quaternion.Euler(0f, 0f, 3f));
            k.Box(_woodDark, new Vector3(2.40f, 0.56f, -2.805f), new Vector3(0.72f, 0.26f, 0.02f), 0.006f);
            k.Box(_woodLight, new Vector3(-3.205f, 1.62f, -0.80f), new Vector3(0.02f, 0.34f, 0.88f), 0.006f);
            k.Picture(_rustStain, new Vector3(-2.15f, 0.55f, -2.82f), 0.95f, 0.72f);
            k.Picture(_rustStain, new Vector3(2.15f, 0.62f, -2.82f), 0.88f, 0.68f);
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 cp = new Vector3(s * 2.15f, 1.72f, -2.815f);
                k.Box(_teal, cp + new Vector3(0f, 0f, 0.005f), new Vector3(0.78f, 0.78f, 0.024f), 0.01f);
                k.Box(_cream, cp, new Vector3(0.68f, 0.68f, 0.028f), 0.01f);
                k.Box(_red, cp + new Vector3(0f, 0f, -0.014f), new Vector3(0.46f, 0.15f, 0.016f), 0.005f);
                k.Box(_red, cp + new Vector3(0f, 0f, -0.014f), new Vector3(0.15f, 0.46f, 0.016f), 0.005f);
            }
            k.Picture(_winDark, new Vector3(0f, 1.76f, 2.39f), 1.10f, 0.72f);

            // Hospital bed in NW corner (x -2.68..-1.66, z 0.46..2.32; clears x -0.9..0.9 z 1.2..2.3)
            Vector3 bd = new Vector3(-2.18f, 0.036f, 1.38f);
            k.Box(_steel, bd + new Vector3(0f, 0.42f, 0f), new Vector3(1.02f, 0.08f, 1.88f), 0.016f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                    k.Cyl(_steel, bd + new Vector3(a * 0.46f, 0f, b * 0.88f), bd + new Vector3(a * 0.46f, b > 0 ? 1.04f : 0.78f, b * 0.88f), 0.026f, -1f, 7, 0.006f);
            k.Cyl(_steel, bd + new Vector3(-0.46f, 1.02f, 0.88f), bd + new Vector3(0.46f, 1.02f, 0.88f), 0.026f, -1f, 7, 0.006f);
            k.Cyl(_steel, bd + new Vector3(-0.46f, 0.76f, -0.88f), bd + new Vector3(0.46f, 0.76f, -0.88f), 0.024f, -1f, 7, 0.006f);
            k.Box(_cream, bd + new Vector3(0f, 0.55f, 0f), new Vector3(0.96f, 0.18f, 1.76f), 0.055f);
            k.Box(_fabricSage, bd + new Vector3(0f, 0.65f, -0.24f), new Vector3(1.00f, 0.11f, 1.16f), 0.045f);
            k.Box(_fabricCream, bd + new Vector3(0f, 0.69f, 0.62f), new Vector3(0.64f, 0.15f, 0.34f), 0.05f, Quaternion.Euler(-10f, 4f, 0f));

            // IV drip stand next to bed at (-1.40, 1.76) (base x -1.60..-1.20, clear of loot zones)
            Vector3 iv = new Vector3(-1.40f, 0.036f, 1.76f);
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f + 0.4f;
                k.Cyl(_steel, iv + Vector3.up * 0.07f, iv + new Vector3(Mathf.Cos(a) * 0.20f, 0.03f, Mathf.Sin(a) * 0.20f), 0.016f, -1f, 6, 0.004f);
            }
            k.Cyl(_steel, iv + Vector3.up * 0.04f, iv + Vector3.up * 1.84f, 0.018f, 0.014f, 7, 0.004f);
            k.Tube(_steel, 0.010f, iv + new Vector3(-0.14f, 1.78f, 0f), iv + new Vector3(-0.14f, 1.86f, 0f), iv + new Vector3(0.14f, 1.86f, 0f), iv + new Vector3(0.14f, 1.78f, 0f));
            k.Box(_carGlass, iv + new Vector3(-0.14f, 1.62f, 0f), new Vector3(0.11f, 0.22f, 0.06f), 0.022f);
            k.Box(_amber, iv + new Vector3(-0.14f, 1.59f, 0f), new Vector3(0.08f, 0.11f, 0.045f), 0.012f);
            k.Tube(_paper, 0.007f, iv + new Vector3(-0.14f, 1.50f, 0f), iv + new Vector3(-0.22f, 1.18f, -0.08f), iv + new Vector3(-0.34f, 0.86f, -0.14f));

            // Glass medicine cabinet against east wall south of clear zone B (z -2.03..-0.67, x 2.17..2.75)
            Vector3 cb = new Vector3(2.46f, 0.036f, -1.35f);
            k.Box(_cream, cb + new Vector3(0.24f, 0.96f, 0f), new Vector3(0.06f, 1.92f, 1.34f), 0.012f);
            k.Box(_cream, cb + new Vector3(0f, 0.40f, 0f), new Vector3(0.54f, 0.80f, 1.34f), 0.018f);
            k.Box(_teal, cb + new Vector3(0f, 1.93f, 0f), new Vector3(0.58f, 0.08f, 1.38f), 0.015f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_cream, cb + new Vector3(0f, 1.36f, s * 0.64f), new Vector3(0.52f, 1.12f, 0.06f), 0.012f);
                k.Box(_brass, cb + new Vector3(-0.28f, 0.56f, s * 0.12f), new Vector3(0.03f, 0.14f, 0.03f), 0.006f);
            }
            k.Box(_carGlass, cb + new Vector3(-0.25f, 1.36f, 0f), new Vector3(0.03f, 1.04f, 1.20f), 0.008f);
            Material[] medMats = { _red, _amber, _teal, _green, _paper, _red, _amber, _cream };
            for (int row = 0; row < 2; row++)
            {
                float sy = 1.06f + row * 0.44f;
                k.Box(_steel, cb + new Vector3(0f, sy, 0f), new Vector3(0.46f, 0.035f, 1.22f), 0.008f);
                for (int b = 0; b < 4; b++)
                {
                    float bz = -0.44f + b * 0.29f;
                    k.Cyl(medMats[row * 4 + b], cb + new Vector3(-0.04f, sy + 0.02f, bz), cb + new Vector3(-0.04f, sy + 0.22f + (b % 2) * 0.06f, bz), 0.055f, 0.042f, 7, 0.008f);
                }
            }
            k.Picture(_posters[2], new Vector3(-2.79f, 1.56f, -1.25f), 0.64f, 0.86f, Quaternion.Euler(0f, -90f, -2f));
            Tuft(k, new Vector3(-3.16f, 0f, -2.76f), 83, 0.24f, 0.06f);
            Tuft(k, new Vector3(3.16f, 0f, -2.76f), 97, 0.22f, 0.05f);
        }

        private static void MedRoof(PropKit k)
        {
            // Separate roof for MedRoom: origin at ground, geometry at y 2.75..3.30, 6.9 (X) x 6.1 (Z)
            Quaternion slope = Quaternion.Euler(-2.6f, 0f, 0f);
            Vector3 P(float x, float y, float z) => new Vector3(0f, 3.00f, 0f) + slope * new Vector3(x, y, z);

            // Timber fascia border, rafters and south gutter (bottom stays >= 2.75)
            k.Box(_woodDark, P(0f, -0.05f, 0f), new Vector3(6.72f, 0.11f, 5.92f), 0.018f, slope);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_teal, P(0f, -0.04f, s * 2.98f), new Vector3(6.88f, 0.13f, 0.10f), 0.015f, slope);
                k.Box(_teal, P(s * 3.38f, -0.04f, 0f), new Vector3(0.10f, 0.13f, 6.06f), 0.015f, slope);
            }
            k.Box(_rust, P(0f, -0.08f, -3.01f), new Vector3(6.86f, 0.07f, 0.08f), 0.015f, slope);

            // Patched corrugated _teal and _rust metal sheets across 6.9 x 6.1
            Material[] cols = { _teal, _teal, _teal, _rust, _teal, _teal, _teal, _teal };
            for (int c = 0; c < 8; c++)
            {
                float x = -2.94f + c * 0.84f;
                for (int r = 0; r < 2; r++)
                {
                    float z = -1.48f + r * 2.96f;
                    Material m = (r == 1 && c == 3) ? _rust : (r == 0 && c == 6) ? _teal : cols[c];
                    k.Box(m, P(x, 0.030f + ((c + r) % 2) * 0.014f, z), new Vector3(0.86f, 0.036f, 3.02f), 0.010f, slope);
                }
            }
            // Extra metal patch plates
            k.Box(_rust, P(-2.15f, 0.062f, 1.35f), new Vector3(1.18f, 0.022f, 1.12f), 0.008f, slope * Quaternion.Euler(0f, 4f, 0f));
            k.Box(_teal, P(2.25f, 0.062f, -1.25f), new Vector3(1.04f, 0.022f, 0.96f), 0.008f, slope * Quaternion.Euler(0f, -5f, 0f));
            k.Box(_rust, P(1.90f, 0.060f, 1.55f), new Vector3(0.95f, 0.020f, 0.88f), 0.008f, slope);

            // Large overhead _red medical cross on a _cream square (clearly visible from top-down camera)
            Vector3 cx = P(0f, 0.068f, -0.10f);
            k.Box(_teal, cx + slope * new Vector3(0f, -0.004f, 0f), new Vector3(2.34f, 0.022f, 2.34f), 0.010f, slope);
            k.Box(_cream, cx, new Vector3(2.16f, 0.028f, 2.16f), 0.010f, slope);
            k.Box(_red, cx + slope * new Vector3(0f, 0.022f, 0f), new Vector3(1.62f, 0.026f, 0.48f), 0.008f, slope);
            k.Box(_red, cx + slope * new Vector3(0f, 0.022f, 0f), new Vector3(0.48f, 0.026f, 1.62f), 0.008f, slope);

            // Weathered stains, fallen leaves and moss clusters (top stays <= 3.30)
            k.Picture(_rustStain, P(-2.25f, 0.082f, -1.15f), 1.65f, 1.55f, slope * Quaternion.Euler(90f, 18f, 0f));
            k.Picture(_leaves, P(2.10f, 0.085f, 1.10f), 1.75f, 1.55f, slope * Quaternion.Euler(90f, -26f, 0f));
            k.Picture(_leaves, P(-1.75f, 0.085f, 1.65f), 1.45f, 1.35f, slope * Quaternion.Euler(90f, 42f, 0f));
            k.Lump(_leaf, P(-2.65f, 0.08f, 2.15f), new Vector3(0.62f, 0.11f, 0.48f), 4.1f, 0.20f, 7);
            k.Lump(_leafWarm, P(2.55f, 0.08f, -2.05f), new Vector3(0.54f, 0.10f, 0.42f), 6.3f, 0.20f, 7);
        }

        internal static void MedDoor(PropKit k)
        {
            // Heavy steel medical door: 2.2 (X) x 2.8 (Y) x 0.2 (Z), origin at exact center, double-sided
            k.Box(_cream, Vector3.zero, new Vector3(2.04f, 2.66f, 0.12f), 0.016f);

            // Outer _teal steel frame stiles, rails and middle lock bar
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_teal, new Vector3(s * 1.03f, 0f, 0f), new Vector3(0.14f, 2.80f, 0.16f), 0.015f);
                k.Box(_teal, new Vector3(0f, s * 1.33f, 0f), new Vector3(2.20f, 0.14f, 0.16f), 0.015f);
            }
            k.Box(_teal, new Vector3(0f, -0.18f, 0f), new Vector3(2.06f, 0.12f, 0.15f), 0.012f);

            // Three heavy rusted barrel hinges along the left edge
            foreach (float hy in new[] { -0.96f, 0f, 0.96f })
                k.Cyl(_dark, new Vector3(-1.05f, hy - 0.11f, 0f), new Vector3(-1.05f, hy + 0.11f, 0f), 0.048f, -1f, 8, 0.01f);

            // Double-sided panels, _red medical cross, rivets, rust scuffs and _brass lock
            for (int s = -1; s <= 1; s += 2)
            {
                float zFace = s * 0.068f;
                // Lower kickplate and framed panel trims
                k.Box(_teal, new Vector3(0f, -1.02f, zFace), new Vector3(1.84f, 0.42f, 0.022f), 0.008f);
                k.Box(_cream, new Vector3(0f, -0.58f, zFace), new Vector3(1.74f, 0.34f, 0.020f), 0.008f);
                k.Box(_cream, new Vector3(0f, 0.56f, zFace), new Vector3(1.74f, 1.18f, 0.022f), 0.010f);
                k.Box(_rustPaint, new Vector3(-0.62f, -1.04f, s * 0.080f), new Vector3(0.36f, 0.24f, 0.010f), 0.004f);

                // Bold _red medical cross on upper half
                k.Box(_red, new Vector3(0f, 0.56f, s * 0.082f), new Vector3(0.84f, 0.24f, 0.018f), 0.006f);
                k.Box(_red, new Vector3(0f, 0.56f, s * 0.082f), new Vector3(0.24f, 0.84f, 0.018f), 0.006f);

                // Brass lock plate, keyhole, lever handle and padlock body (within z = -0.10..+0.10)
                k.Box(_brass, new Vector3(0.80f, -0.16f, s * 0.080f), new Vector3(0.16f, 0.34f, 0.020f), 0.006f);
                k.Cyl(_dark, new Vector3(0.80f, -0.24f, s * 0.084f), new Vector3(0.80f, -0.24f, s * 0.096f), 0.024f, -1f, 8, 0.004f);
                k.Box(_brass, new Vector3(0.71f, -0.07f, s * 0.090f), new Vector3(0.22f, 0.045f, 0.020f), 0.008f);
                k.Box(_brass, new Vector3(0.80f, -0.35f, s * 0.084f), new Vector3(0.11f, 0.13f, 0.028f), 0.008f);

                // Corner steel rivets and weather stain
                for (int r = -1; r <= 1; r += 2)
                    k.Ball(_dark, new Vector3(r * 0.90f, 1.24f, s * 0.082f), Vector3.one * 0.036f, 5);
                k.Picture(_rustStain, new Vector3(0.36f, -0.68f, s * 0.084f), 0.72f, 0.62f, s < 0 ? Quaternion.identity : Quaternion.Euler(0f, 180f, 0f));
            }
        }
    }
}
#endif
