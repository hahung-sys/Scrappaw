#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ forest gas station & garage

        private static void ForestCanopy(PropKit k)
        {
            // Steel roof frame (13 x 7.5, y = 0 is bottom of frame, no columns)
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_dark, new Vector3(0f, 0.16f, s * 3.15f), new Vector3(12.50f, 0.30f, 0.22f), 0.02f);
                k.Box(_rust, new Vector3(0f, 0.22f, s * 1.10f), new Vector3(12.40f, 0.16f, 0.14f), 0.015f);
                k.Box(_rust, new Vector3(s * 3.00f, 0.04f, 0f), new Vector3(0.64f, 0.08f, 0.64f), 0.015f);
            }
            for (int i = -2; i <= 2; i++)
                k.Box(i % 2 == 0 ? _dark : _rust, new Vector3(i * 2.90f, 0.14f, 0f), new Vector3(0.20f, 0.26f, 6.90f), 0.018f);

            // Recessed under-canopy strip lights (one hanging crooked and dead)
            for (int i = 0; i < 4; i++)
            {
                float lx = -4.20f + i * 2.80f;
                bool broken = i == 2;
                Quaternion lr = broken ? Quaternion.Euler(4f, 0f, -11f) : Quaternion.identity;
                float ly = broken ? -0.02f : 0.04f;
                k.Box(_dark, new Vector3(lx, ly, 0f), new Vector3(1.16f, 0.08f, 0.32f), 0.015f, lr);
                k.Box(broken ? _void : _bulb, new Vector3(lx, ly - 0.03f, 0f), new Vector3(0.98f, 0.04f, 0.14f), 0.008f, lr);
            }

            // Red perimeter fascia with cream stripe and rusted corner caps
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_red, new Vector3(0f, 0.34f, s * 3.64f), new Vector3(12.92f, 0.54f, 0.16f), 0.02f);
                k.Box(_cream, new Vector3(0f, 0.36f, s * 3.726f), new Vector3(12.90f, 0.12f, 0.024f), 0.006f);
                k.Box(_red, new Vector3(s * 6.39f, 0.34f, 0f), new Vector3(0.16f, 0.54f, 7.16f), 0.02f);
                k.Box(_cream, new Vector3(s * 6.476f, 0.36f, 0f), new Vector3(0.024f, 0.12f, 7.16f), 0.006f);
                for (int b = -1; b <= 1; b += 2)
                    k.Box(_rust, new Vector3(s * 6.38f, 0.34f, b * 3.63f), new Vector3(0.22f, 0.58f, 0.22f), 0.02f);
            }

            // Corrugated roof deck (_teal mixed with _rust/_rustPaint), leaving 2 torn holes
            Material[] deckMats = { _teal, _teal, _teal, _rust, _teal, _teal, _teal, _teal, _rust, _teal, _teal, _teal };
            for (int r = 0; r < 2; r++)
            {
                float rz = r == 0 ? -1.72f : 1.72f;
                for (int c = 0; c < 12; c++)
                {
                    if ((c == 2 && r == 1) || (c == 8 && r == 0)) continue;
                    float rx = -5.50f + c * 1.00f;
                    Material m = deckMats[(c + r * 5) % deckMats.Length];
                    k.Box(m, new Vector3(rx, 0.48f + ((c + r) % 2) * 0.016f, rz), new Vector3(1.03f, 0.036f, 3.44f), 0.010f);
                }
            }
            // Curled torn tin flap beside the SE hole
            k.Box(_rust, new Vector3(1.92f, 0.56f, -1.65f), new Vector3(0.54f, 0.028f, 1.35f), 0.008f, Quaternion.Euler(4f, 6f, -24f));

            // South-edge fuel sign (7.0 x 1.09) tilted 30 deg toward camera
            Quaternion signRot = Quaternion.Euler(30f, 0f, 0f);
            Vector3 signC = new Vector3(0f, 0.96f, -3.36f);
            k.Box(_dark, signC, new Vector3(7.18f, 1.20f, 0.09f), 0.02f, signRot);
            k.Box(_rust, signC + signRot * new Vector3(0f, 0.58f, -0.02f), new Vector3(7.22f, 0.07f, 0.13f), 0.012f, signRot);
            k.Picture(_boardForest, signC + signRot * new Vector3(0f, 0f, -0.052f), 7.0f, 1.09f, signRot);
            for (int i = -1; i <= 1; i++)
                k.Cyl(_dark, new Vector3(i * 2.80f, 0.48f, -2.42f), signC + signRot * new Vector3(i * 2.80f, 0.34f, 0.04f), 0.032f, -1f, 6, 0.006f);

            // Stains, fallen leaves, and deep moss taking over the NW corner
            k.Picture(_rustStain, new Vector3(-0.6f, 0.525f, 1.45f), 2.8f, 2.2f, Quaternion.Euler(90f, 18f, 0f));
            k.Picture(_leaves, new Vector3(-3.8f, 0.528f, -1.25f), 2.2f, 1.9f, Quaternion.Euler(90f, -32f, 0f));
            k.Picture(_leaves, new Vector3(4.1f, 0.528f, 1.60f), 2.1f, 1.8f, Quaternion.Euler(90f, 44f, 0f));
            Vector3[] mossP =
            {
                new Vector3(-5.65f, 0.58f, 2.95f), new Vector3(-4.75f, 0.56f, 3.15f), new Vector3(-5.85f, 0.55f, 1.95f),
                new Vector3(-4.20f, 0.54f, 2.45f), new Vector3(-5.20f, 0.54f, 1.15f), new Vector3(-3.35f, 0.53f, 3.22f)
            };
            for (int i = 0; i < mossP.Length; i++)
                k.Lump(i % 3 == 2 ? _leaf : _leafDeep, mossP[i], new Vector3(V(i * 5 + 1, 1.1f, 1.65f), V(i * 5 + 2, 0.16f, 0.28f), V(i * 5 + 3, 0.95f, 1.45f)), i * 2.3f, 0.18f, 8);

            // Fallen broken tree branch resting across the east roof
            k.Cyl(_bark, new Vector3(1.55f, 0.62f, 3.25f), new Vector3(4.35f, 0.66f, -0.15f), 0.22f, 0.15f, 9, 0.02f);
            k.Cyl(_bark, new Vector3(4.35f, 0.66f, -0.15f), new Vector3(5.65f, 0.58f, -2.05f), 0.15f, 0.065f, 8, 0.015f);
            k.Cyl(_bark, new Vector3(2.95f, 0.65f, 1.55f), new Vector3(5.25f, 0.72f, 2.25f), 0.11f, 0.045f, 7, 0.012f);
            k.Cyl(_bark, new Vector3(3.85f, 0.64f, 0.42f), new Vector3(2.55f, 0.58f, -1.25f), 0.095f, 0.04f, 7, 0.012f);
            k.Lump(_leafDeep, new Vector3(5.35f, 0.80f, 2.15f), new Vector3(1.10f, 0.46f, 0.95f), 4.1f, 0.20f, 8);
            k.Lump(_leafWarm, new Vector3(5.55f, 0.68f, -1.85f), new Vector3(0.95f, 0.38f, 0.86f), 6.7f, 0.20f, 8);
            k.Lump(_leaf, new Vector3(2.65f, 0.66f, -1.15f), new Vector3(0.84f, 0.34f, 0.78f), 8.2f, 0.18f, 8);
        }

        private static void CanopyPost(PropKit k)
        {
            // Concrete plinth, bolted steel flange, and lower bumper collar (0.5 x 0.5, height 4.0)
            k.Box(_wall, new Vector3(0f, 0.07f, 0f), new Vector3(0.48f, 0.14f, 0.48f), 0.025f);
            k.Box(_dark, new Vector3(0f, 0.165f, 0f), new Vector3(0.42f, 0.05f, 0.42f), 0.012f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                    k.Cyl(_rust, new Vector3(a * 0.155f, 0.18f, b * 0.155f), new Vector3(a * 0.155f, 0.225f, b * 0.155f), 0.022f, -1f, 6, 0.005f);
            k.Box(_rust, new Vector3(0f, 0.36f, 0f), new Vector3(0.32f, 0.32f, 0.32f), 0.02f);
            k.Box(_hazard, new Vector3(0f, 0.40f, 0f), new Vector3(0.33f, 0.12f, 0.33f), 0.01f);

            // Main red-painted square steel column with peeling rust and faded cream band
            k.Box(_red, new Vector3(0f, 2.16f, 0f), new Vector3(0.25f, 3.60f, 0.25f), 0.025f);
            for (int s = 0; s < 4; s++)
            {
                Quaternion rot = Quaternion.Euler(0f, s * 90f, 0f);
                k.Box(_cream, rot * new Vector3(V(s * 7 + 1, -0.02f, 0.02f), 1.66f, -0.129f), new Vector3(0.19f, 0.14f, 0.012f), 0.004f, rot);
                for (int p = 0; p < 3; p++)
                {
                    int id = s * 13 + p * 5;
                    float py = 0.72f + p * 1.08f + V(id + 1, -0.24f, 0.24f);
                    Material pm = (s + p) % 3 == 0 ? _rust : (s + p) % 3 == 1 ? _rustPaint : _steel;
                    k.Box(pm, rot * new Vector3(V(id + 2, -0.04f, 0.04f), py, -0.130f), new Vector3(V(id + 3, 0.08f, 0.18f), V(id + 4, 0.14f, 0.38f), 0.010f), 0.004f, rot);
                }
            }

            // Side steel conduit pipe and junction box
            k.Cyl(_steel, new Vector3(0.155f, 0.19f, -0.05f), new Vector3(0.155f, 3.88f, -0.05f), 0.018f, -1f, 7, 0.004f);
            foreach (float cy in new[] { 0.85f, 2.05f, 3.25f })
                k.Box(_dark, new Vector3(0.155f, cy, -0.05f), new Vector3(0.055f, 0.045f, 0.065f), 0.008f);
            k.Box(_dark, new Vector3(0.175f, 1.38f, -0.05f), new Vector3(0.09f, 0.16f, 0.12f), 0.012f);

            // Top capital plate and gussets (top exactly at y = 4.0)
            k.Box(_dark, new Vector3(0f, 3.96f, 0f), new Vector3(0.46f, 0.08f, 0.46f), 0.015f);
            for (int s = 0; s < 4; s++)
            {
                Quaternion rot = Quaternion.Euler(0f, s * 90f, 0f);
                k.Box(_rust, rot * new Vector3(0f, 3.82f, -0.15f), new Vector3(0.06f, 0.22f, 0.14f), 0.01f, rot * Quaternion.Euler(32f, 0f, 0f));
            }

            // Climbing vine spiraling up the shaft with _leafDeep clusters (inside 0.5 x 0.5)
            Vector3[] vine = new Vector3[13];
            for (int i = 0; i < vine.Length; i++)
            {
                float t = i / (float)(vine.Length - 1);
                float a = t * Mathf.PI * 4.6f + 0.4f;
                vine[i] = new Vector3(Mathf.Cos(a) * 0.158f, 0.12f + t * 3.48f, Mathf.Sin(a) * 0.158f);
            }
            k.Tube(_bark, 0.017f, vine);
            for (int i = 1; i < vine.Length; i++)
            {
                Vector3 p = vine[i];
                float sz = V(i * 9 + 1, 0.11f, 0.165f);
                k.Lump(i % 4 == 0 ? _leaf : _leafDeep, p, new Vector3(sz, sz * 0.78f, sz), i * 1.9f, 0.20f, 7);
            }
            Tuft(k, new Vector3(-0.18f, 0f, -0.18f), 11, 0.22f, 0.05f);
            Tuft(k, new Vector3(0.18f, 0f, 0.16f), 19, 0.19f, 0.05f);
        }

        private static void PumpIsland(PropKit k)
        {
            // Flat stadium-shaped concrete slab (9.0 x 1.3, height 0.16)
            k.Box(_wall, new Vector3(0f, 0.08f, 0f), new Vector3(7.70f, 0.16f, 1.30f), 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_wall, new Vector3(s * 3.85f, 0f, 0f), new Vector3(s * 3.85f, 0.16f, 0f), 0.65f, 0.65f, 16, 0.02f);
                k.Ring(_hazard, new Vector3(s * 3.85f, 0.075f, 0f), Vector3.up, 0.626f, 0.024f, 18);
                k.Ring(_rust, new Vector3(s * 3.85f, 0.138f, 0f), Vector3.up, 0.630f, 0.018f, 18);
                k.Box(_hazard, new Vector3(0f, 0.078f, s * 0.640f), new Vector3(7.68f, 0.132f, 0.020f), 0.005f);
                k.Box(_hazard, new Vector3(0f, 0.158f, s * 0.585f), new Vector3(7.66f, 0.006f, 0.105f), 0.002f);
            }

            // Flush concrete expansion slabs and pump sump bases at x = -3 and x = +3 (kept flat and clear)
            foreach (float sx in new[] { -1.45f, 0f, 1.45f })
                k.Box(_patch, new Vector3(sx, 0.156f, 0f), new Vector3(1.36f, 0.008f, 1.02f), 0.003f);
            for (int s = -1; s <= 1; s += 2)
            {
                float px = s * 3.0f;
                k.Box(_dark, new Vector3(px, 0.158f, 0f), new Vector3(0.86f, 0.007f, 0.62f), 0.002f);
                for (int a = -1; a <= 1; a += 2)
                    for (int b = -1; b <= 1; b += 2)
                        k.Cyl(_rust, new Vector3(px + a * 0.36f, 0.156f, b * 0.24f), new Vector3(px + a * 0.36f, 0.164f, b * 0.24f), 0.022f, -1f, 6, 0.003f);
            }

            // Flat surface cracks (outside pump zones r = 0.6 at x = -3 and +3)
            Vector4[] cracks =
            {
                new Vector4(-1.62f, 0.12f, 0.54f, 22f), new Vector4(-1.26f, -0.18f, 0.48f, -34f),
                new Vector4(-0.98f, -0.44f, 0.36f, 18f), new Vector4(0.84f, 0.26f, 0.52f, -28f),
                new Vector4(1.22f, -0.06f, 0.46f, 32f), new Vector4(1.52f, -0.34f, 0.38f, -16f),
                new Vector4(3.98f, 0.14f, 0.42f, 40f), new Vector4(-4.04f, -0.12f, 0.38f, -35f)
            };
            foreach (Vector4 c in cracks)
                k.Box(_black, new Vector3(c.x, 0.159f, c.y), new Vector3(c.z, 0.006f, 0.028f), 0f, Quaternion.Euler(0f, c.w, 0f));

            // Stains and fallen leaves lying flat on the deck
            k.Picture(_wetPatch, new Vector3(-1.35f, 0.164f, -0.10f), 1.10f, 0.85f, Quaternion.Euler(90f, 12f, 0f));
            k.Picture(_rustStain, new Vector3(1.25f, 0.164f, 0.08f), 1.05f, 0.80f, Quaternion.Euler(90f, -24f, 0f));
            k.Picture(_leaves, new Vector3(4.02f, 0.164f, -0.12f), 0.72f, 0.72f, Quaternion.Euler(90f, 38f, 0f));
            k.Picture(_leaves, new Vector3(-4.05f, 0.164f, 0.14f), 0.68f, 0.68f, Quaternion.Euler(90f, -45f, 0f));

            // Chipped concrete pebbles and grass sprouting from cracks and edges (clear of x = +-3)
            k.Ball(_rock, new Vector3(4.24f, 0.04f, -0.42f), new Vector3(0.18f, 0.09f, 0.14f), 6);
            k.Ball(_wall, new Vector3(-1.58f, 0.035f, -0.56f), new Vector3(0.15f, 0.07f, 0.12f), 6);
            k.Lump(_leafDeep, new Vector3(-1.34f, 0.16f, 0.34f), new Vector3(0.28f, 0.08f, 0.22f), 2.1f, 0.18f, 6);
            k.Lump(_leafDeep, new Vector3(1.38f, 0.16f, -0.38f), new Vector3(0.26f, 0.08f, 0.20f), 5.4f, 0.18f, 6);
            Tuft(k, new Vector3(-1.28f, 0.15f, -0.22f), 21, 0.18f, 0.08f);
            Tuft(k, new Vector3(1.18f, 0.15f, 0.16f), 27, 0.16f, 0.08f);
            Tuft(k, new Vector3(-4.22f, 0f, -0.46f), 31, 0.24f, 0.07f);
            Tuft(k, new Vector3(4.18f, 0f, 0.44f), 37, 0.22f, 0.07f);
            Tuft(k, new Vector3(-1.72f, 0f, -0.58f), 41, 0.22f, 0.06f);
            Tuft(k, new Vector3(1.68f, 0f, -0.58f), 47, 0.20f, 0.06f);
        }

        private static void ForestGarage(PropKit k)
        {
            // Concrete floor (10 x 7, top y = 0.032 <= 0.04) and flat center inspection pit
            k.Box(_wall, new Vector3(0f, 0.016f, -0.06f), new Vector3(9.64f, 0.032f, 6.72f), 0.008f);
            k.Box(_hazard, new Vector3(0f, 0.019f, -0.55f), new Vector3(1.78f, 0.035f, 3.10f), 0.004f);
            k.Box(_dark, new Vector3(0f, 0.020f, -0.55f), new Vector3(1.46f, 0.036f, 2.78f), 0.004f);
            k.Box(_void, new Vector3(0f, 0.021f, -0.65f), new Vector3(1.22f, 0.036f, 2.24f), 0f);
            for (int i = 0; i < 3; i++)
                k.Box(_tread, new Vector3(0f, 0.036f, 0.46f + i * 0.14f), new Vector3(1.38f, 0.007f, 0.09f), 0.002f);
            k.Picture(_wetPatch, new Vector3(1.55f, 0.035f, -1.55f), 1.35f, 1.15f, Quaternion.Euler(90f, 28f, 0f));

            // Brick lower dado + sill (west full, north full, east half z = 0..3.5; NW x:-4.4..-2.6 z:2..3.2 stays clear)
            k.Box(_brick, new Vector3(0f, 0.52f, 3.36f), new Vector3(9.96f, 1.04f, 0.28f), 0.02f);
            k.Box(_brick, new Vector3(-4.84f, 0.52f, 0f), new Vector3(0.28f, 1.04f, 6.96f), 0.02f);
            k.Box(_brick, new Vector3(4.84f, 0.52f, 1.75f), new Vector3(0.28f, 1.04f, 3.46f), 0.02f);
            k.Box(_wall, new Vector3(0f, 1.06f, 3.36f), new Vector3(9.96f, 0.08f, 0.31f), 0.012f);
            k.Box(_wall, new Vector3(-4.84f, 1.06f, 0f), new Vector3(0.31f, 0.08f, 6.96f), 0.012f);
            k.Box(_wall, new Vector3(4.84f, 1.06f, 1.75f), new Vector3(0.31f, 0.08f, 3.46f), 0.012f);

            // Upper corrugated tin panels and steel posts
            Material[] wallTin = { _teal, _steel, _teal, _teal, _rust, _steel, _teal, _teal };
            for (int i = 0; i < 8; i++)
                k.Box(wallTin[i], new Vector3(-4.27f + i * 1.22f, 1.84f, 3.37f), new Vector3(1.20f, 1.48f, 0.16f), 0.012f);
            for (int i = 0; i < 5; i++)
                k.Box(wallTin[(i + 2) % 8], new Vector3(-4.85f, 1.84f, -2.68f + i * 1.34f), new Vector3(0.16f, 1.48f, 1.32f), 0.012f);
            for (int i = 0; i < 3; i++)
                k.Box(wallTin[(i + 4) % 8], new Vector3(4.85f, 1.84f, 0.64f + i * 1.12f), new Vector3(0.16f, 1.48f, 1.10f), 0.012f);
            Vector2[] posts = { new Vector2(-4.84f, -3.34f), new Vector2(-4.84f, 0f), new Vector2(-4.84f, 3.36f), new Vector2(0f, 3.36f), new Vector2(4.84f, 3.36f), new Vector2(4.84f, 0.14f) };
            foreach (Vector2 p in posts)
                k.Box(_dark, new Vector3(p.x, 1.32f, p.y), new Vector3(0.28f, 2.64f, 0.28f), 0.02f);
            k.Picture(_stencilCargo, new Vector3(-3.45f, 1.86f, 3.28f), 0.85f, 0.45f);
            k.Picture(_posters[2], new Vector3(-4.75f, 1.72f, -1.75f), 0.64f, 0.88f, Quaternion.Euler(0f, -90f, 2f));

            // Exposed steel rafters (z = -0.8..3.48) and half-roof over north half (z = 1.0..3.48)
            Quaternion rRot = Quaternion.Euler(2.8f, 0f, 0f);
            for (int i = 0; i < 7; i++)
                k.Box(_dark, new Vector3(-4.65f + i * 1.55f, 2.74f, 1.34f), new Vector3(0.10f, 0.13f, 4.28f), 0.014f, rRot);
            foreach (float pz in new[] { -0.52f, 1.25f, 3.12f })
                k.Box(_rust, new Vector3(0f, 2.82f + (3.0f - pz) * 0.048f, pz), new Vector3(9.84f, 0.07f, 0.09f), 0.01f, rRot);
            for (int i = 0; i < 9; i++)
                k.Box(wallTin[i % 8], new Vector3(-4.40f + i * 1.10f, 2.91f + (i % 2) * 0.016f, 2.24f), new Vector3(1.14f, 0.032f, 2.48f), 0.01f, rRot);
            k.Picture(_rustStain, new Vector3(0.8f, 2.96f, 2.25f), 2.4f, 1.8f, rRot * Quaternion.Euler(90f, 15f, 0f));
            k.Lump(_leafDeep, new Vector3(-4.15f, 3.00f, 2.95f), new Vector3(1.10f, 0.22f, 0.90f), 3.3f, 0.18f, 7);

            // Hanging workshop pendant lamps from rafters
            for (int s = -1; s <= 1; s += 2)
            {
                float lx = s * 1.85f;
                k.Cyl(_dark, new Vector3(lx, 2.34f, 0.45f), new Vector3(lx, 2.76f, 0.45f), 0.014f, -1f, 6, 0.003f);
                k.Cyl(_green, new Vector3(lx, 2.22f, 0.45f), new Vector3(lx, 2.36f, 0.45f), 0.22f, 0.06f, 12, 0.008f);
                k.Ball(_bulb, new Vector3(lx, 2.20f, 0.45f), Vector3.one * 0.12f, 7);
            }

            // Workbench with tools and pegboard against north wall (x = -0.1..3.1, clear of NW crate zone)
            Vector3 wb = new Vector3(1.50f, 0.032f, 2.78f);
            k.Box(_woodLight, wb + new Vector3(0f, 0.86f, 0f), new Vector3(3.16f, 0.08f, 0.78f), 0.02f);
            k.Box(_woodDark, wb + new Vector3(0f, 0.26f, 0f), new Vector3(2.96f, 0.05f, 0.66f), 0.012f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                    k.Box(_dark, wb + new Vector3(a * 1.46f, 0.42f, b * 0.30f), new Vector3(0.08f, 0.84f, 0.08f), 0.012f);
            k.Box(_teal, wb + new Vector3(-1.26f, 0.99f, -0.32f), new Vector3(0.24f, 0.18f, 0.26f), 0.02f);
            k.Cyl(_steel, wb + new Vector3(-1.26f, 0.98f, -0.46f), wb + new Vector3(-1.26f, 0.98f, -0.54f), 0.022f, -1f, 6, 0.004f);
            k.Box(_red, wb + new Vector3(0.88f, 1.04f, 0.04f), new Vector3(0.58f, 0.28f, 0.30f), 0.02f, Quaternion.Euler(0f, -8f, 0f));
            k.Cyl(_amber, wb + new Vector3(-0.32f, 0.90f, 0.10f), wb + new Vector3(-0.32f, 1.12f, 0.10f), 0.065f, 0.055f, 8, 0.008f);
            k.Cyl(_red, wb + new Vector3(-0.14f, 0.90f, -0.06f), wb + new Vector3(-0.14f, 1.07f, -0.06f), 0.055f, 0.018f, 8, 0.006f);
            k.Box(_woodDark, new Vector3(1.50f, 1.72f, 3.24f), new Vector3(2.50f, 0.86f, 0.04f), 0.012f);
            for (int t = 0; t < 5; t++)
                k.Box(t % 2 == 0 ? _steel : _red, new Vector3(0.62f + t * 0.44f, 1.74f + (t % 2) * 0.06f, 3.20f), new Vector3(0.07f, 0.38f - t * 0.03f, 0.025f), 0.008f);

            // Tire rack along south-west wall (z = -2.4..0.2, well south of reserved NW zone)
            for (int s = -1; s <= 1; s += 2)
                k.Box(_dark, new Vector3(-4.32f, 0.96f, -1.10f + s * 1.26f), new Vector3(0.62f, 1.92f, 0.08f), 0.012f);
            foreach (float ry in new[] { 0.42f, 1.24f })
                for (int s = -1; s <= 1; s += 2)
                    k.Box(_rust, new Vector3(-4.32f + s * 0.22f, ry, -1.10f), new Vector3(0.06f, 0.06f, 2.52f), 0.01f);
            for (int r = 0; r < 2; r++)
                for (int i = 0; i < 4; i++)
                    k.Ring(_rubber, new Vector3(-4.32f, 0.72f + r * 0.82f, -2.02f + i * 0.58f), Vector3.forward, 0.29f, 0.11f, 14);

            // Oil drum against east wall + spare leaning tire + base grass
            k.Cyl(_rust, new Vector3(4.30f, 0.032f, 2.48f), new Vector3(4.30f, 0.90f, 2.48f), 0.30f, -1f, 14, 0.018f);
            k.Ring(_rustPaint, new Vector3(4.30f, 0.36f, 2.48f), Vector3.up, 0.306f, 0.018f, 14);
            k.Ring(_rubber, new Vector3(4.42f, 0.38f, 1.05f), new Vector3(0.95f, 0.30f, 0.10f).normalized, 0.28f, 0.10f, 14);
            Tuft(k, new Vector3(-4.92f, 0f, -3.15f), 51, 0.28f, 0.07f);
            Tuft(k, new Vector3(4.92f, 0f, 0.20f), 57, 0.26f, 0.07f);
        }

        private static void GasShop(PropKit k)
        {
            // Checkered shop floor (8 x 6, top y = 0.032 <= 0.04) and welcome mat
            k.Box(_checker, new Vector3(0f, 0.016f, -0.06f), new Vector3(7.66f, 0.032f, 5.72f), 0.008f);
            k.Box(_sack, new Vector3(0.15f, 0.034f, -2.52f), new Vector3(1.18f, 0.012f, 0.62f), 0.004f);
            k.Picture(_leaves, new Vector3(-0.95f, 0.036f, -2.10f), 0.95f, 0.85f, Quaternion.Euler(90f, 22f, 0f));

            // Brick plinth + peeling _cream/_teal wood walls (west full, north full, east half z = 0..3)
            k.Box(_brick, new Vector3(0f, 0.36f, 2.86f), new Vector3(7.96f, 0.72f, 0.26f), 0.02f);
            k.Box(_brick, new Vector3(-3.86f, 0.36f, 0f), new Vector3(0.26f, 0.72f, 5.96f), 0.02f);
            k.Box(_brick, new Vector3(3.86f, 0.36f, 1.50f), new Vector3(0.26f, 0.72f, 2.96f), 0.02f);
            k.Box(_cream, new Vector3(0f, 1.65f, 2.86f), new Vector3(7.92f, 1.86f, 0.22f), 0.02f);
            k.Box(_cream, new Vector3(-3.86f, 1.65f, 0f), new Vector3(0.22f, 1.86f, 5.92f), 0.02f);
            k.Box(_cream, new Vector3(3.86f, 1.65f, 1.50f), new Vector3(0.22f, 1.86f, 2.92f), 0.02f);
            // Teal dado trim and peeling wood/paint patches
            k.Box(_teal, new Vector3(0f, 0.98f, 2.86f), new Vector3(7.96f, 0.52f, 0.25f), 0.015f);
            k.Box(_teal, new Vector3(-3.86f, 0.98f, 0f), new Vector3(0.25f, 0.52f, 5.96f), 0.015f);
            k.Box(_teal, new Vector3(3.86f, 0.98f, 1.50f), new Vector3(0.25f, 0.52f, 2.96f), 0.015f);
            k.Box(_woodDark, new Vector3(-2.45f, 1.62f, 2.74f), new Vector3(0.95f, 0.62f, 0.025f), 0.008f);
            k.Box(_rustPaint, new Vector3(-3.73f, 1.24f, 0.95f), new Vector3(0.025f, 0.54f, 0.88f), 0.008f);
            k.Box(_woodLight, new Vector3(3.73f, 1.78f, 0.78f), new Vector3(0.025f, 0.48f, 0.68f), 0.008f);

            // Corner timber posts, _winCat window on north wall, and poster on west wall
            Vector2[] posts = { new Vector2(-3.86f, -2.86f), new Vector2(-3.86f, 0f), new Vector2(-3.86f, 2.86f), new Vector2(0f, 2.86f), new Vector2(3.86f, 2.86f), new Vector2(3.86f, 0.14f) };
            foreach (Vector2 p in posts)
                k.Box(_woodDark, new Vector3(p.x, 1.31f, p.y), new Vector3(0.28f, 2.62f, 0.28f), 0.02f);
            k.Box(_woodDark, new Vector3(-0.65f, 1.66f, 2.74f), new Vector3(1.26f, 0.96f, 0.10f), 0.015f);
            k.Picture(_winCat, new Vector3(-0.65f, 1.66f, 2.68f), 1.08f, 0.80f);
            k.Box(_woodLight, new Vector3(-0.65f, 1.18f, 2.68f), new Vector3(1.36f, 0.07f, 0.16f), 0.012f);
            k.Picture(_posters[1], new Vector3(-3.73f, 1.68f, -1.95f), 0.62f, 0.86f, Quaternion.Euler(0f, -90f, -3f));

            // Rafters and half-roof over north half (z = 0.8..3.0)
            Quaternion rRot = Quaternion.Euler(3.0f, 0f, 0f);
            for (int i = 0; i < 6; i++)
                k.Box(_woodDark, new Vector3(-3.65f + i * 1.46f, 2.72f, 1.12f), new Vector3(0.10f, 0.12f, 3.72f), 0.014f, rRot);
            Material[] roofMats = { _teal, _teal, _teal, _rust, _teal, _teal, _teal, _teal };
            for (int i = 0; i < 8; i++)
                k.Box(roofMats[i], new Vector3(-3.50f + i * 1.00f, 2.88f + (i % 2) * 0.016f, 1.90f), new Vector3(1.04f, 0.032f, 2.18f), 0.01f, rRot);
            k.Picture(_rustStain, new Vector3(-0.5f, 2.93f, 1.92f), 2.0f, 1.5f, rRot * Quaternion.Euler(90f, -16f, 0f));
            k.Lump(_leafDeep, new Vector3(2.85f, 2.98f, 2.55f), new Vector3(1.05f, 0.20f, 0.82f), 7.1f, 0.18f, 7);

            // Checkout counter with vintage cash register (NW interior, clear of NE x:1.8..3.4 z:1.6..2.6)
            Vector3 ct = new Vector3(-1.72f, 0.032f, 1.48f);
            k.Box(_cream, ct + new Vector3(0f, 0.44f, 0f), new Vector3(2.04f, 0.88f, 0.66f), 0.02f);
            k.Box(_teal, ct + new Vector3(0f, 0.42f, -0.335f), new Vector3(1.86f, 0.62f, 0.024f), 0.008f);
            k.Box(_woodLight, ct + new Vector3(0f, 0.91f, 0f), new Vector3(2.14f, 0.07f, 0.76f), 0.02f);
            Vector3 reg = ct + new Vector3(0.36f, 0.95f, -0.02f);
            k.Box(_dark, reg + new Vector3(0f, 0.11f, 0f), new Vector3(0.46f, 0.22f, 0.40f), 0.02f);
            k.Box(_steel, reg + new Vector3(0f, 0.25f, 0.06f), new Vector3(0.42f, 0.16f, 0.24f), 0.02f, Quaternion.Euler(18f, 0f, 0f));
            k.Box(_brass, reg + new Vector3(0f, 0.06f, -0.21f), new Vector3(0.18f, 0.035f, 0.03f), 0.008f);
            k.Box(_paper, reg + new Vector3(0f, 0.22f, -0.11f), new Vector3(0.30f, 0.08f, 0.12f), 0.006f, Quaternion.Euler(-35f, 0f, 0f));
            k.Box(_red, reg + new Vector3(0.12f, 0.39f, 0.08f), new Vector3(0.14f, 0.10f, 0.025f), 0.005f);
            k.Box(_paper, ct + new Vector3(-0.56f, 0.96f, -0.06f), new Vector3(0.34f, 0.025f, 0.24f), 0.004f, Quaternion.Euler(0f, 14f, 0f));

            // Drinks cooler with broken glass door (north wall x = 0.85, strictly west of NE crate zone x = 1.8)
            Vector3 fr = new Vector3(0.85f, 0.032f, 2.34f);
            k.Box(_cream, fr + new Vector3(0f, 0.94f, 0.04f), new Vector3(0.92f, 1.88f, 0.66f), 0.03f);
            k.Box(_red, fr + new Vector3(0f, 1.74f, -0.28f), new Vector3(0.86f, 0.24f, 0.06f), 0.015f);
            k.Box(_void, fr + new Vector3(0f, 0.92f, -0.28f), new Vector3(0.76f, 1.32f, 0.06f), 0.008f);
            for (int l = 0; l < 3; l++)
                k.Box(_steel, fr + new Vector3(0f, 0.46f + l * 0.42f, -0.26f), new Vector3(0.74f, 0.025f, 0.14f), 0.005f);
            k.Cyl(_green, fr + new Vector3(-0.18f, 0.48f, -0.24f), fr + new Vector3(-0.18f, 0.72f, -0.24f), 0.042f, 0.022f, 8, 0.006f);
            k.Cyl(_amber, fr + new Vector3(0.14f, 0.90f, -0.24f), fr + new Vector3(0.14f, 1.10f, -0.24f), 0.040f, 0.024f, 8, 0.006f);
            // Ajar door frame with jagged broken glass shards and floor splinters
            Quaternion doorR = Quaternion.Euler(0f, -24f, 0f);
            Vector3 hinge = fr + new Vector3(-0.42f, 0.92f, -0.32f);
            k.Box(_steel, hinge + doorR * new Vector3(0.03f, 0f, 0f), new Vector3(0.06f, 1.36f, 0.06f), 0.01f, doorR);
            k.Box(_steel, hinge + doorR * new Vector3(0.80f, 0f, 0f), new Vector3(0.06f, 1.36f, 0.06f), 0.01f, doorR);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_steel, hinge + doorR * new Vector3(0.41f, s * 0.65f, 0f), new Vector3(0.82f, 0.06f, 0.06f), 0.01f, doorR);
            k.Box(_carGlass, hinge + doorR * new Vector3(0.24f, 0.44f, 0f), new Vector3(0.38f, 0.34f, 0.016f), 0.004f, doorR * Quaternion.Euler(0f, 0f, -14f));
            k.Box(_carGlass, hinge + doorR * new Vector3(0.56f, -0.46f, 0f), new Vector3(0.36f, 0.30f, 0.016f), 0.004f, doorR * Quaternion.Euler(0f, 0f, 18f));
            for (int i = 0; i < 3; i++)
                k.Box(_ice, fr + new Vector3(-0.18f + i * 0.22f, 0.010f, -0.58f - (i % 2) * 0.14f), new Vector3(0.13f, 0.010f, 0.09f), 0.002f, Quaternion.Euler(0f, i * 37f, 0f));

            // Mostly empty convenience shelf along west wall (z = -2.0..0.4)
            Vector3 sh = new Vector3(-3.36f, 0.032f, -0.80f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_dark, sh + new Vector3(0f, 0.94f, s * 1.18f), new Vector3(0.56f, 1.88f, 0.06f), 0.01f);
            for (int l = 0; l < 4; l++)
                k.Box(_woodLight, sh + new Vector3(0f, 0.28f + l * 0.48f, 0f), new Vector3(0.54f, 0.04f, 2.34f), 0.008f);
            k.Box(_card, sh + new Vector3(0.04f, 0.43f, -0.68f), new Vector3(0.34f, 0.24f, 0.36f), 0.012f, Quaternion.Euler(0f, 11f, 0f));
            k.Cyl(_red, sh + new Vector3(0.06f, 0.78f, 0.42f), sh + new Vector3(0.06f, 0.96f, 0.42f), 0.06f, -1f, 8, 0.006f);
            k.Cyl(_amber, sh + new Vector3(0.02f, 0.78f, 0.60f), sh + new Vector3(0.02f, 0.94f, 0.60f), 0.055f, -1f, 8, 0.006f);
            k.Box(_teal, sh + new Vector3(0.04f, 1.38f, -0.22f), new Vector3(0.24f, 0.22f, 0.28f), 0.01f, Quaternion.Euler(0f, -14f, 0f));
            k.Cyl(_green, sh + new Vector3(0.04f, 1.80f, 0.32f), sh + new Vector3(0.10f, 1.80f, 0.56f), 0.045f, 0.022f, 7, 0.005f);
            Tuft(k, new Vector3(-3.92f, 0f, -2.55f), 61, 0.24f, 0.06f);
            Tuft(k, new Vector3(3.92f, 0f, 0.22f), 67, 0.22f, 0.06f);
        }

        private static void PriceTotem(PropKit k)
        {
            // Roadside concrete base (1.9 x 0.7, height 3.6)
            k.Box(_wall, new Vector3(0f, 0.12f, 0f), new Vector3(1.86f, 0.24f, 0.66f), 0.025f);
            k.Box(_patch, new Vector3(0f, 0.29f, 0f), new Vector3(1.68f, 0.12f, 0.56f), 0.018f);
            k.Box(_hazard, new Vector3(0f, 0.12f, -0.336f), new Vector3(1.56f, 0.09f, 0.016f), 0.004f);

            // Twin rusted steel support posts and cross-rails
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_dark, new Vector3(s * 0.76f, 0.32f, 0.06f), new Vector3(s * 0.76f, 3.48f, 0.06f), 0.068f, 0.062f, 10, 0.012f);
                k.Cyl(_rustPaint, new Vector3(s * 0.76f, 0.34f, 0.06f), new Vector3(s * 0.76f, 0.68f, 0.06f), 0.078f, -1f, 10, 0.012f);
            }
            k.Box(_rust, new Vector3(0f, 0.78f, 0.08f), new Vector3(1.52f, 0.09f, 0.09f), 0.012f);
            k.Box(_rust, new Vector3(0f, 2.94f, 0.08f), new Vector3(1.52f, 0.09f, 0.09f), 0.012f);

            // Top retro red brand crown (peaks at y = 3.59 <= 3.6)
            k.Box(_red, new Vector3(0f, 3.30f, 0.04f), new Vector3(1.68f, 0.46f, 0.22f), 0.03f);
            k.Box(_cream, new Vector3(0f, 3.30f, -0.076f), new Vector3(1.60f, 0.12f, 0.018f), 0.005f);
            k.Box(_rust, new Vector3(0f, 3.555f, 0.04f), new Vector3(1.74f, 0.07f, 0.28f), 0.015f);
            k.Picture(_stencilPaw, new Vector3(0f, 3.30f, -0.088f), 0.30f, 0.30f);

            // Price cabinet tilted 14 deg toward camera with 3:4 _fuelPrices (1.32 x 1.76)
            Quaternion tilt = Quaternion.Euler(14f, 0f, 0f);
            Vector3 boardC = new Vector3(0f, 1.88f, -0.02f);
            k.Box(_teal, boardC, new Vector3(1.52f, 1.96f, 0.16f), 0.025f, tilt);
            k.Box(_dark, boardC + tilt * new Vector3(0f, 0f, -0.068f), new Vector3(1.38f, 1.82f, 0.03f), 0.01f, tilt);
            k.Picture(_fuelPrices, boardC + tilt * new Vector3(0f, 0f, -0.088f), 1.32f, 1.76f, tilt);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_rust, boardC + tilt * new Vector3(0f, s * 0.96f, -0.02f), new Vector3(1.56f, 0.07f, 0.20f), 0.012f, tilt);

            // Two small gooseneck sign lamps (one glowing, one dark)
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 baseP = new Vector3(s * 0.46f, 2.98f, 0.04f);
                Vector3 tipP = new Vector3(s * 0.46f, 2.94f, -0.26f);
                k.Tube(_dark, 0.016f, baseP, new Vector3(s * 0.46f, 3.06f, -0.14f), tipP);
                k.Cyl(_rust, tipP + Vector3.down * 0.06f, tipP, 0.085f, 0.032f, 8, 0.008f);
                k.Ball(s < 0 ? _bulb : _void, tipP + Vector3.down * 0.06f, Vector3.one * 0.075f, 6);
            }

            // Climbing vines along west post and lower east post + base tufts
            Vector3[] westVine =
            {
                new Vector3(-0.78f, 0.24f, -0.08f), new Vector3(-0.84f, 0.86f, 0.08f), new Vector3(-0.72f, 1.54f, 0.14f),
                new Vector3(-0.82f, 2.26f, -0.02f), new Vector3(-0.78f, 2.92f, -0.06f), new Vector3(-0.46f, 3.12f, -0.08f)
            };
            k.Tube(_bark, 0.020f, westVine);
            k.Tube(_bark, 0.016f, new Vector3(0.78f, 0.24f, 0.08f), new Vector3(0.84f, 0.72f, -0.04f), new Vector3(0.74f, 1.24f, -0.06f));
            for (int i = 0; i < westVine.Length; i++)
                k.Lump(i % 3 == 1 ? _leaf : _leafDeep, westVine[i], new Vector3(0.24f, 0.20f, 0.22f), i * 2.1f, 0.20f, 7);
            k.Lump(_leafDeep, new Vector3(0.80f, 0.76f, -0.05f), new Vector3(0.22f, 0.20f, 0.20f), 9.2f, 0.20f, 7);
            k.Lump(_leafDeep, new Vector3(0.74f, 1.22f, -0.06f), new Vector3(0.20f, 0.18f, 0.18f), 11.4f, 0.20f, 7);
            Tuft(k, new Vector3(-0.82f, 0f, -0.26f), 71, 0.28f, 0.07f);
            Tuft(k, new Vector3(0.78f, 0f, 0.24f), 79, 0.24f, 0.06f);
        }

        private static void TowTruck(PropKit k)
        {
            // Slight list toward flat rear-west tire (2.2 wide x 5.6 long x 2.2 high, front +Z)
            Quaternion tilt = Quaternion.Euler(-1.5f, 0f, 3.0f);
            Vector3 sink = new Vector3(0f, -0.03f, 0f);
            Vector3 P(float x, float y, float z) => sink + tilt * new Vector3(x, y, z);
            Quaternion R(float rx, float ry, float rz) => tilt * Quaternion.Euler(rx, ry, rz);

            // Chassis, bumpers, and rear hazard bar
            k.Box(_dark, P(0f, 0.48f, -0.02f), new Vector3(1.82f, 0.22f, 5.10f), 0.035f, tilt);
            k.Box(_dark, P(0f, 0.54f, 2.62f), new Vector3(2.10f, 0.18f, 0.18f), 0.035f, tilt);
            k.Box(_steel, P(0f, 0.52f, -2.62f), new Vector3(2.08f, 0.18f, 0.16f), 0.035f, tilt);
            k.Box(_hazard, P(0f, 0.52f, -2.71f), new Vector3(1.74f, 0.12f, 0.02f), 0.004f, tilt);

            // Rusty amber hood, grille, headlights, and bullbar
            k.Box(_amber, P(0f, 0.84f, 1.80f), new Vector3(2.06f, 0.58f, 1.44f), 0.13f, tilt);
            k.Box(_rustPaint, P(0f, 1.13f, 1.84f), new Vector3(1.52f, 0.08f, 1.24f), 0.035f, tilt);
            k.Box(_dark, P(0f, 0.84f, 2.53f), new Vector3(1.22f, 0.34f, 0.05f), 0.015f, tilt);
            for (int i = -1; i <= 1; i++)
                k.Box(_steel, P(0f, 0.84f + i * 0.09f, 2.56f), new Vector3(1.14f, 0.026f, 0.02f), 0.005f, tilt);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_bulb, P(s * 0.78f, 0.86f, 2.49f), P(s * 0.78f, 0.86f, 2.56f), 0.12f, -1f, 10, 0.014f);
                k.Cyl(_steel, P(s * 0.58f, 0.58f, 2.66f), P(s * 0.54f, 1.06f, 2.66f), 0.026f, -1f, 6, 0.006f);
            }
            k.Cyl(_steel, P(-0.56f, 1.04f, 2.66f), P(0.56f, 1.04f, 2.66f), 0.026f, -1f, 6, 0.006f);

            // Cab body, glass, roof, mirrors, and warning lightbar
            k.Box(_amber, P(0f, 0.88f, 0.52f), new Vector3(2.08f, 0.64f, 1.22f), 0.10f, tilt);
            k.Box(_rustPaint, P(-1.045f, 0.86f, 0.52f), new Vector3(0.024f, 0.48f, 0.92f), 0.008f, tilt);
            k.Box(_carGlass, P(0f, 1.46f, 0.48f), new Vector3(1.88f, 0.58f, 1.06f), 0.11f, tilt);
            k.Box(_amber, P(0f, 1.80f, 0.44f), new Vector3(1.92f, 0.14f, 1.14f), 0.06f, tilt);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_amber, P(s * 0.90f, 1.48f, 0.96f), new Vector3(0.10f, 0.60f, 0.10f), 0.02f, R(-18f, 0f, 0f));
                k.Box(_amber, P(s * 0.90f, 1.48f, -0.02f), new Vector3(0.10f, 0.58f, 0.12f), 0.02f, tilt);
                k.Box(_dark, P(s * 1.01f, 1.24f, 0.94f), new Vector3(0.14f, 0.18f, 0.06f), 0.015f, tilt);
                k.Cyl(_bulb, P(s * 0.42f, 1.91f, 0.44f), P(s * 0.42f, 2.05f, 0.44f), 0.085f, 0.075f, 10, 0.012f);
            }
            k.Box(_dark, P(0f, 1.89f, 0.44f), new Vector3(1.16f, 0.06f, 0.18f), 0.015f, tilt);
            k.Picture(_rustStain, P(-0.15f, 1.88f, 0.42f), 1.10f, 0.85f, tilt * Quaternion.Euler(90f, 16f, 0f));

            // Rear wrecker bed, side tool lockers, tail lights, and headache rack
            k.Box(_tread, P(0f, 0.62f, -1.34f), new Vector3(2.06f, 0.10f, 2.40f), 0.02f, tilt);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_amber, P(s * 0.85f, 0.86f, -1.34f), new Vector3(0.36f, 0.44f, 2.34f), 0.03f, tilt);
                k.Box(_rustPaint, P(s * 1.035f, 0.86f, -1.48f), new Vector3(0.02f, 0.30f, 0.96f), 0.008f, tilt);
                k.Box(_tail, P(s * 0.84f, 0.84f, -2.53f), new Vector3(0.26f, 0.13f, 0.04f), 0.012f, tilt);
                k.Cyl(_dark, P(s * 0.86f, 0.66f, -0.22f), P(s * 0.86f, 1.82f, -0.22f), 0.042f, -1f, 8, 0.008f);
            }
            k.Cyl(_dark, P(-0.86f, 1.80f, -0.22f), P(0.86f, 1.80f, -0.22f), 0.042f, -1f, 8, 0.008f);
            k.Box(_paper, P(0f, 0.58f, -2.72f), new Vector3(0.42f, 0.12f, 0.02f), 0f, tilt);

            // Winch drum, A-frame tow boom, pulley, cable, and hanging steel hook
            k.Cyl(_steel, P(-0.34f, 0.82f, -0.78f), P(0.34f, 0.82f, -0.78f), 0.16f, -1f, 12, 0.015f);
            k.Ring(_dark, P(-0.12f, 0.82f, -0.78f), tilt * Vector3.right, 0.165f, 0.022f, 14);
            k.Ring(_dark, P(0.12f, 0.82f, -0.78f), tilt * Vector3.right, 0.165f, 0.022f, 14);
            Vector3 apex = P(0f, 2.08f, -2.38f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_rust, P(s * 0.48f, 0.72f, -0.56f), apex, 0.056f, 0.048f, 8, 0.01f);
                k.Cyl(_dark, P(s * 0.48f, 0.72f, -1.68f), P(s * 0.22f, 1.46f, -1.56f), 0.036f, -1f, 7, 0.008f);
            }
            k.Cyl(_dark, P(-0.24f, 1.44f, -1.54f), P(0.24f, 1.44f, -1.54f), 0.034f, -1f, 7, 0.006f);
            k.Cyl(_steel, apex - tilt * Vector3.right * 0.06f, apex + tilt * Vector3.right * 0.06f, 0.105f, -1f, 12, 0.012f);
            k.Cyl(_dark, P(0f, 0.96f, -0.78f), apex, 0.014f, -1f, 6, 0.003f);
            Vector3 hookTop = P(0f, 1.12f, -2.44f);
            k.Cyl(_dark, apex, hookTop, 0.014f, -1f, 6, 0.003f);
            k.Ball(_red, hookTop, Vector3.one * 0.14f, 8);
            k.Tube(_steel, 0.026f, hookTop + Vector3.down * 0.06f, hookTop + new Vector3(0f, -0.18f, 0.02f), hookTop + new Vector3(0f, -0.26f, -0.08f), hookTop + new Vector3(0f, -0.18f, -0.15f));

            // Three intact wheels + one squashed flat rear-west wheel
            Vector3[] goodWheels = { new Vector3(-0.94f, 0.43f, 1.66f), new Vector3(0.94f, 0.43f, 1.66f), new Vector3(0.94f, 0.43f, -1.48f) };
            foreach (Vector3 w in goodWheels)
            {
                Vector3 wc = P(w.x, w.y, w.z);
                Vector3 dx = tilt * Vector3.right * 0.14f;
                Vector3 hx = tilt * Vector3.right * 0.152f;
                k.Cyl(_rubber, wc - dx, wc + dx, 0.42f, -1f, 14, 0.045f);
                k.Cyl(_steel, wc - hx, wc + hx, 0.22f, -1f, 10, 0.012f);
            }
            // Flat rear-west tire bulging flat on the ground with low sagged rim
            k.Ball(_rubber, new Vector3(-0.93f, 0.105f, -1.48f), new Vector3(0.32f, 0.21f, 0.92f), 10);
            k.Cyl(_rubber, new Vector3(-1.07f, 0.27f, -1.48f), new Vector3(-0.79f, 0.27f, -1.48f), 0.31f, -1f, 12, 0.035f);
            k.Cyl(_rust, new Vector3(-1.08f, 0.26f, -1.48f), new Vector3(-0.78f, 0.26f, -1.48f), 0.21f, -1f, 10, 0.012f);

            // Light grass & fallen leaves around the parked wreck
            k.Picture(_leaves, P(0.18f, 0.678f, -1.90f), 0.85f, 0.85f, tilt * Quaternion.Euler(90f, -35f, 0f));
            Tuft(k, new Vector3(-0.92f, 0f, -2.04f), 83, 0.24f, 0.06f);
            Tuft(k, new Vector3(0.90f, 0f, 2.18f), 89, 0.22f, 0.06f);
        }
    }
}
#endif
