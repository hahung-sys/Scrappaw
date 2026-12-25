#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ army helpers

        private static void AmmoCrate(PropKit k, Vector3 p, Vector3 size, Quaternion rot, bool striped = true)
        {
            Vector3 c = p + rot * new Vector3(0f, size.y * 0.5f, 0f);
            k.Box(_olive, c, size, 0.02f, rot);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, c + rot * new Vector3(s * size.x * 0.36f, 0f, 0f), new Vector3(0.055f, size.y + 0.014f, size.z + 0.018f), 0.01f, rot);
                k.Box(_brass, c + rot * new Vector3(s * size.x * 0.20f, size.y * 0.22f, -size.z * 0.51f), new Vector3(0.05f, 0.09f, 0.02f), 0.005f, rot);
            }
            if (striped)
                k.Box(_amber, c + rot * new Vector3(0f, -0.02f, -size.z * 0.508f), new Vector3(size.x * 0.42f, 0.07f, 0.012f), 0f, rot);
        }

        private static void ArmyWheel(PropKit k, Vector3 c, float r, float w)
        {
            Vector3 dx = Vector3.right * (w * 0.5f);
            Vector3 rim = Vector3.right * (w * 0.5f + 0.016f);
            k.Cyl(_rubber, c - dx, c + dx, r, -1f, 14, 0.055f);
            k.Cyl(_olive, c - rim, c + rim, r * 0.54f, -1f, 10, 0.015f);
            k.Cyl(_dark, c - rim * 1.06f, c + rim * 1.06f, r * 0.22f, -1f, 8, 0.01f);
        }

        // ------------------------------------------------------------------ army depot & bunker

        private static void ArmyHut(PropKit k)
        {
            // Cracked concrete slab floor (<= 0.04 m high); center and two loot zones stay clear
            k.Box(_asphalt, new Vector3(0f, 0.008f, -0.06f), new Vector3(11.68f, 0.016f, 6.72f), 0f);
            for (int i = 0; i < 6; i++)
                k.Box(_wall, new Vector3(-4.80f + i * 1.92f, 0.024f, -0.06f), new Vector3(1.86f, 0.024f, 6.62f), 0.006f);
            k.Picture(_wetPatch, new Vector3(-1.4f, 0.038f, -0.9f), 2.2f, 1.8f, Quaternion.Euler(90f, 16f, 0f));
            k.Picture(_rustStain, new Vector3(2.2f, 0.038f, -1.6f), 1.9f, 1.5f, Quaternion.Euler(90f, -24f, 0f));
            k.Picture(_leaves, new Vector3(-4.2f, 0.039f, -2.5f), 1.5f, 1.3f, Quaternion.Euler(90f, 35f, 0f));

            // Concrete plinth and steel frame walls: north full, west full, east north half only (z 0..3.5)
            k.Box(_wall, new Vector3(0f, 0.19f, 3.36f), new Vector3(12.00f, 0.38f, 0.28f), 0.02f);
            k.Box(_wall, new Vector3(-5.86f, 0.19f, 0f), new Vector3(0.28f, 0.38f, 7.00f), 0.02f);
            k.Box(_wall, new Vector3(5.86f, 0.19f, 1.75f), new Vector3(0.28f, 0.38f, 3.50f), 0.02f);

            Material[] wallMats = { _olive, _olive, _rust, _olive, _olive, _olive };
            for (int i = 0; i < 6; i++)
                k.Box(wallMats[i], new Vector3(-4.85f + i * 1.94f, 1.48f, 3.36f), new Vector3(1.90f, 2.22f, 0.16f), 0.015f);
            for (int i = 0; i < 4; i++)
                k.Box(i == 2 ? _rust : _olive, new Vector3(-5.86f, 1.48f, -2.58f + i * 1.72f), new Vector3(0.16f, 2.22f, 1.68f), 0.015f);
            for (int i = 0; i < 2; i++)
                k.Box(i == 0 ? _rust : _olive, new Vector3(5.86f, 1.48f, 0.90f + i * 1.70f), new Vector3(0.16f, 2.22f, 1.66f), 0.015f);

            // Steel wall columns, horizontal girts, barred north window and decals
            Vector2[] cols = { new Vector2(-5.86f, -3.38f), new Vector2(-5.86f, 0.08f), new Vector2(-5.86f, 3.36f), new Vector2(-2.0f, 3.36f), new Vector2(2.0f, 3.36f), new Vector2(5.86f, 3.36f), new Vector2(5.86f, 0.08f) };
            foreach (Vector2 c in cols)
                k.Box(_dark, new Vector3(c.x, 1.32f, c.y), new Vector3(0.26f, 2.64f, 0.26f), 0.02f);
            k.Box(_dark, new Vector3(0f, 2.54f, 3.36f), new Vector3(11.96f, 0.14f, 0.24f), 0.015f);
            k.Box(_dark, new Vector3(-5.86f, 2.54f, 0f), new Vector3(0.24f, 0.14f, 6.96f), 0.015f);
            k.Box(_dark, new Vector3(5.86f, 2.54f, 1.75f), new Vector3(0.24f, 0.14f, 3.46f), 0.015f);

            k.Box(_dark, new Vector3(0.70f, 1.88f, 3.27f), new Vector3(1.56f, 0.72f, 0.09f), 0.015f);
            k.Picture(_winDark, new Vector3(0.70f, 1.88f, 3.215f), 1.40f, 0.56f);
            for (int b = -2; b <= 2; b++)
                k.Cyl(_steel, new Vector3(0.70f + b * 0.28f, 1.56f, 3.20f), new Vector3(0.70f + b * 0.28f, 2.20f, 3.20f), 0.016f, -1f, 6, 0.004f);
            k.Picture(_stencilCargo, new Vector3(-2.1f, 1.48f, 3.265f), 1.15f, 0.55f);
            k.Picture(_posters[2], new Vector3(-5.76f, 1.52f, -1.65f), 0.72f, 0.96f, Quaternion.Euler(0f, -90f, -2f));

            // North gable arch infill + visible curved steel ribs + corrugated roof over z 1.0..3.7
            var archPts = new Vector2[9];
            archPts[0] = new Vector2(-5.86f, 2.58f);
            for (int s = 0; s <= 6; s++)
            {
                float t = -1f + s / 3f;
                archPts[s + 1] = new Vector2(t * 5.86f, 2.60f + 1.24f * (1f - t * t));
            }
            archPts[8] = new Vector2(5.86f, 2.58f);
            k.Prism(_olive, archPts, 3.36f, 0.20f, 0.015f);
            k.Box(_dark, new Vector3(0f, 3.28f, 3.25f), new Vector3(1.10f, 0.42f, 0.08f), 0.015f);

            float[] ribZs = { 0.08f, 1.05f, 2.35f, 3.52f };
            for (int s = 0; s < 6; s++)
            {
                float t0 = -1f + s / 3f, t1 = -1f + (s + 1) / 3f;
                float x0 = t0 * 5.86f, y0 = 2.60f + 1.24f * (1f - t0 * t0);
                float x1 = t1 * 5.86f, y1 = 2.60f + 1.24f * (1f - t1 * t1);
                float dx = x1 - x0, dy = y1 - y0, chord = Mathf.Sqrt(dx * dx + dy * dy);
                Vector3 mid = new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, 0f);
                Quaternion aRot = Quaternion.Euler(0f, 0f, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg);
                Vector3 outN = aRot * Vector3.up;
                foreach (float rz in ribZs)
                    k.Box(_dark, new Vector3(mid.x, mid.y, rz), new Vector3(chord + 0.08f, 0.13f, 0.11f), 0.015f, aRot);
                for (int band = 0; band < 2; band++)
                {
                    Material rm = (s * 3 + band) % 7 == 1 ? _rust : _olive;
                    float bz = band == 0 ? 1.68f : 3.02f;
                    float bump = (s % 2) * 0.014f;
                    k.Box(rm, new Vector3(mid.x, mid.y, bz) + outN * (0.085f + bump), new Vector3(chord + 0.12f, 0.036f, 1.38f), 0.01f, aRot);
                }
            }
            foreach (float pt in new[] { -0.62f, 0f, 0.62f })
                k.Box(_steel, new Vector3(pt * 5.86f, 2.66f + 1.24f * (1f - pt * pt), 1.84f), new Vector3(0.08f, 0.08f, 3.58f), 0.01f);
            k.Picture(_rustStain, new Vector3(-0.9f, 3.93f, 2.25f), 2.4f, 1.8f, Quaternion.Euler(90f, 12f, 0f));
            k.Picture(_leaves, new Vector3(1.4f, 3.91f, 2.65f), 1.8f, 1.4f, Quaternion.Euler(90f, -22f, 0f));

            // Interior along north wall (leaves x -5..-3.4 z 1.8..2.9 and x 3.6..5.2 z 1.8..2.9 empty)
            // Steel shelving rack with ammo crates (x -2.95..-1.05, z 2.5..3.15)
            Vector3 rk = new Vector3(-2.0f, 0.036f, 2.82f);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    k.Box(_dark, rk + new Vector3(sx * 0.92f, 0.96f, sz * 0.30f), new Vector3(0.06f, 1.92f, 0.06f), 0.01f);
            for (int l = 0; l < 3; l++)
                k.Box(_steel, rk + new Vector3(0f, 0.36f + l * 0.64f, 0f), new Vector3(1.90f, 0.045f, 0.66f), 0.01f);
            AmmoCrate(k, rk + new Vector3(-0.46f, 0.38f, -0.02f), new Vector3(0.72f, 0.38f, 0.48f), Quaternion.Euler(0f, 4f, 0f));
            AmmoCrate(k, rk + new Vector3(0.44f, 0.38f, 0.02f), new Vector3(0.66f, 0.34f, 0.44f), Quaternion.Euler(0f, -6f, 0f));
            AmmoCrate(k, rk + new Vector3(-0.34f, 1.02f, 0f), new Vector3(0.62f, 0.34f, 0.44f), Quaternion.Euler(0f, -3f, 0f));
            k.Box(_red, rk + new Vector3(0.46f, 1.18f, -0.02f), new Vector3(0.46f, 0.28f, 0.32f), 0.02f, Quaternion.Euler(0f, 8f, 0f));
            AmmoCrate(k, rk + new Vector3(0.08f, 1.66f, 0f), new Vector3(0.76f, 0.30f, 0.46f), Quaternion.Euler(0f, 5f, 0f), false);

            // Command map table with radio, map sheet and glowing lamp (x -0.35..1.75, z 2.2..3.05)
            Vector3 tb = new Vector3(0.70f, 0.036f, 2.62f);
            k.Box(_woodLight, tb + new Vector3(0f, 0.80f, 0f), new Vector3(2.06f, 0.07f, 0.88f), 0.02f);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    k.Box(_dark, tb + new Vector3(sx * 0.92f, 0.39f, sz * 0.36f), new Vector3(0.07f, 0.78f, 0.07f), 0.012f);
            k.Box(_paper, tb + new Vector3(-0.18f, 0.842f, -0.04f), new Vector3(1.04f, 0.014f, 0.66f), 0f, Quaternion.Euler(0f, 3f, 0f));
            k.Box(_olive, tb + new Vector3(0.66f, 0.98f, 0.08f), new Vector3(0.44f, 0.28f, 0.28f), 0.02f, Quaternion.Euler(0f, -12f, 0f));
            k.Cyl(_steel, tb + new Vector3(0.78f, 1.12f, 0.12f), tb + new Vector3(0.84f, 1.76f, 0.14f), 0.01f, 0.006f, 5, 0.002f);
            k.Cyl(_dark, tb + new Vector3(-0.76f, 0.84f, 0.20f), tb + new Vector3(-0.76f, 1.20f, 0.20f), 0.02f, -1f, 6, 0.005f);
            k.Ball(_bulb, tb + new Vector3(-0.76f, 1.16f, 0.20f), Vector3.one * 0.11f, 7);
            k.Cyl(_woodDark, new Vector3(0.42f, 0.45f, 1.74f), new Vector3(0.42f, 0.50f, 1.74f), 0.20f, -1f, 10, 0.015f);
            for (int i = 0; i < 3; i++)
                k.Cyl(_dark, new Vector3(0.42f + Mathf.Cos(i * 2.1f) * 0.15f, 0.036f, 1.74f + Mathf.Sin(i * 2.1f) * 0.15f), new Vector3(0.42f, 0.46f, 1.74f), 0.02f, -1f, 6, 0.005f);

            // Stacked sandbags against north wall (x 2.15..3.35) and south-west wall (z -0.8..0.8)
            for (int i = 0; i < 6; i++)
            {
                int row = i / 2, col = i % 2;
                k.Box(i % 2 == 0 ? _sack : _fabricSage, new Vector3(2.42f + col * 0.62f + (row % 2) * 0.10f, 0.15f + row * 0.21f, 2.86f), new Vector3(0.62f, 0.22f, 0.36f), 0.085f, Quaternion.Euler(0f, V(i * 5 + 1, -6f, 6f), 0f));
            }
            for (int i = 0; i < 4; i++)
                k.Box(i % 2 == 0 ? _sack : _fabricCream, new Vector3(-5.42f, 0.15f + (i / 2) * 0.21f, -0.35f + (i % 2) * 0.68f), new Vector3(0.36f, 0.22f, 0.64f), 0.085f, Quaternion.Euler(0f, V(i * 7 + 3, -5f, 5f), 0f));
            Tuft(k, new Vector3(-5.88f, 0f, -3.44f), 13, 0.30f, 0.14f);
            Tuft(k, new Vector3(5.86f, 0f, -0.10f), 27, 0.26f, 0.12f);
        }

        private static void HatchPortal(PropKit k)
        {
            // Concrete apron and stepped headwall portal (footprint 8 x 5.5, max height 3.2)
            k.Box(_wall, new Vector3(0f, 0.02f, -2.02f), new Vector3(5.60f, 0.04f, 1.38f), 0.01f);
            k.Box(_wall, new Vector3(0f, 1.44f, -1.16f), new Vector3(4.36f, 2.88f, 0.92f), 0.04f);
            k.Box(_wall, new Vector3(0f, 2.74f, -1.58f), new Vector3(4.56f, 0.36f, 0.36f), 0.03f);
            k.Box(_hazard, new Vector3(0f, 2.52f, -1.72f), new Vector3(3.04f, 0.16f, 0.04f), 0.005f);
            k.Box(_hazard, new Vector3(0f, 0.06f, -1.72f), new Vector3(3.04f, 0.08f, 0.08f), 0.008f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_wall, new Vector3(s * 1.72f, 1.36f, -1.58f), new Vector3(0.56f, 2.68f, 0.34f), 0.03f);

            // Recessed steel door frame and two heavy closed blast doors at z ~ -1.60
            k.Box(_dark, new Vector3(0f, 1.30f, -1.56f), new Vector3(2.94f, 2.38f, 0.24f), 0.02f);
            k.Box(_void, new Vector3(0f, 1.28f, -1.65f), new Vector3(0.05f, 2.26f, 0.08f), 0f);
            for (int s = -1; s <= 1; s += 2)
            {
                float dx = s * 0.69f;
                k.Box(s < 0 ? _steel : _rust, new Vector3(dx, 1.28f, -1.63f), new Vector3(1.32f, 2.22f, 0.11f), 0.025f);
                k.Box(s < 0 ? _rust : _steel, new Vector3(dx, 1.28f, -1.68f), new Vector3(1.06f, 1.84f, 0.035f), 0.015f);
                k.Box(_dark, new Vector3(dx, 2.16f, -1.70f), new Vector3(1.16f, 0.08f, 0.03f), 0.008f);
                k.Box(_dark, new Vector3(dx, 0.40f, -1.70f), new Vector3(1.16f, 0.08f, 0.03f), 0.008f);
                for (int h = 0; h < 3; h++)
                    k.Cyl(_dark, new Vector3(s * 1.34f, 0.42f + h * 0.84f, -1.71f), new Vector3(s * 1.34f, 0.66f + h * 0.84f, -1.71f), 0.048f, -1f, 8, 0.01f);
            }

            // Paw stencil, handwheel, heavy chain with big padlock, and unlit status lamp
            k.Picture(_stencilPaw, new Vector3(-0.68f, 1.38f, -1.708f), 0.56f, 0.56f);
            k.Picture(_rustStain, new Vector3(0.68f, 0.86f, -1.706f), 0.90f, 1.10f);
            Vector3 wh = new Vector3(0.54f, 1.26f, -1.77f);
            k.Cyl(_dark, wh + new Vector3(0f, 0f, 0.10f), wh - new Vector3(0f, 0f, 0.03f), 0.065f, -1f, 10, 0.01f);
            k.Ring(_rustPaint, wh, Vector3.forward, 0.27f, 0.032f, 16);
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f + 0.4f;
                k.Cyl(_dark, wh, wh + new Vector3(Mathf.Cos(a) * 0.26f, Mathf.Sin(a) * 0.26f, 0f), 0.022f, -1f, 6, 0.005f);
            }
            k.Box(_dark, new Vector3(-0.24f, 1.22f, -1.73f), new Vector3(0.08f, 0.26f, 0.08f), 0.015f);
            for (int i = 0; i < 7; i++)
                k.Ring(i % 2 == 0 ? _dark : _rust, new Vector3(-0.22f + i * 0.11f, 1.20f - Mathf.Sin(i * 0.52f) * 0.06f, -1.78f), i % 2 == 0 ? Vector3.forward : Vector3.up, 0.052f, 0.018f, 10);
            k.Ring(_steel, new Vector3(0f, 1.18f, -1.80f), Vector3.forward, 0.078f, 0.022f, 12);
            k.Box(_brass, new Vector3(0f, 1.03f, -1.80f), new Vector3(0.18f, 0.21f, 0.08f), 0.02f);
            k.Box(_void, new Vector3(0f, 1.01f, -1.842f), new Vector3(0.03f, 0.07f, 0.012f), 0f);
            // Status light turned off
            k.Box(_dark, new Vector3(1.12f, 2.74f, -1.78f), new Vector3(0.24f, 0.20f, 0.14f), 0.02f);
            k.Ball(_red, new Vector3(1.12f, 2.74f, -1.85f), new Vector3(0.14f, 0.14f, 0.10f), 8);
            k.Ring(_steel, new Vector3(1.12f, 2.74f, -1.84f), Vector3.forward, 0.082f, 0.012f, 10);

            // Two flared concrete wing walls
            for (int s = -1; s <= 1; s += 2)
            {
                Quaternion wRot = Quaternion.Euler(0f, s * 32f, 0f);
                k.Box(_wall, new Vector3(s * 2.52f, 1.08f, -1.78f), new Vector3(1.30f, 2.16f, 0.34f), 0.03f, wRot);
                k.Box(_wall, new Vector3(s * 3.32f, 0.66f, -2.28f), new Vector3(1.02f, 1.32f, 0.32f), 0.03f, wRot);
                k.Box(_earth, new Vector3(s * 2.94f, 0.12f, -2.04f), new Vector3(2.10f, 0.24f, 0.42f), 0.03f, wRot);
                k.Lump(_leafDeep, new Vector3(s * 2.38f, 2.14f, -1.68f), new Vector3(0.74f, 0.30f, 0.56f), s * 4f + 7f, 0.14f, 7);
            }

            // Earthen mound behind the headwall covered in moss, turf and rocks (inside 8 x 5.5)
            k.Lump(_dirt, new Vector3(0f, 1.28f, 0.72f), new Vector3(5.80f, 2.75f, 3.10f), 11f, 0.12f, 10);
            k.Lump(_earth, new Vector3(-2.15f, 0.92f, 0.65f), new Vector3(2.75f, 2.05f, 2.85f), 23f, 0.13f, 9);
            k.Lump(_dirt, new Vector3(2.15f, 0.96f, 0.72f), new Vector3(2.75f, 2.12f, 2.80f), 37f, 0.13f, 9);
            k.Lump(_leafDeep, new Vector3(-0.65f, 2.24f, 0.68f), new Vector3(3.60f, 0.96f, 2.45f), 41f, 0.14f, 9);
            k.Lump(_leaf, new Vector3(1.35f, 2.12f, 0.85f), new Vector3(2.75f, 0.92f, 2.25f), 53f, 0.14f, 9);
            k.Lump(_leafWarm, new Vector3(-2.45f, 1.46f, 0.55f), new Vector3(1.75f, 0.74f, 1.85f), 61f, 0.15f, 8);
            k.Lump(_rock, new Vector3(-2.85f, 0.42f, -1.25f), new Vector3(0.76f, 0.62f, 0.64f), 71f, 0.16f, 7);
            k.Lump(_rock, new Vector3(2.95f, 0.40f, -1.18f), new Vector3(0.72f, 0.56f, 0.60f), 79f, 0.16f, 7);

            // Roof ventilation pipe with rusted cowl (peaks at y = 3.18 <= 3.20)
            k.Cyl(_wall, new Vector3(1.05f, 2.28f, 0.12f), new Vector3(1.05f, 2.66f, 0.12f), 0.28f, 0.24f, 10, 0.02f);
            k.Cyl(_rust, new Vector3(1.05f, 2.62f, 0.12f), new Vector3(1.05f, 3.04f, 0.12f), 0.15f, -1f, 12, 0.015f);
            k.Ring(_dark, new Vector3(1.05f, 2.86f, 0.12f), Vector3.up, 0.17f, 0.024f, 12);
            k.Cyl(_rustPaint, new Vector3(1.05f, 3.04f, 0.12f), new Vector3(1.05f, 3.18f, 0.12f), 0.28f, 0.06f, 12, 0.012f);
            k.Hollow(_dark, new Vector3(-1.18f, 2.38f, 0.35f), new Vector3(-1.18f, 2.94f, 0.35f), 0.12f, 0.09f, 12);
            k.Cyl(_rust, new Vector3(-1.18f, 2.96f, 0.35f), new Vector3(-1.18f, 3.08f, 0.35f), 0.20f, 0.05f, 10, 0.01f);

            Tuft(k, new Vector3(-3.45f, 0f, -2.55f), 19, 0.32f, 0.14f);
            Tuft(k, new Vector3(3.40f, 0f, -2.52f), 31, 0.28f, 0.12f);
            Tuft(k, new Vector3(-1.72f, 2.58f, -1.25f), 43, 0.26f, 0.14f);
            Tuft(k, new Vector3(0.45f, 2.68f, -0.45f), 59, 0.28f, 0.16f);
        }

        private static void ArmyTruck(PropKit k)
        {
            // Military 6x6 canvas truck: 2.5 (x) x 7.0 (z) x 2.8 (y), front facing +Z
            k.Box(_dark, new Vector3(0f, 0.62f, -0.04f), new Vector3(1.18f, 0.22f, 6.56f), 0.03f);
            k.Box(_dark, new Vector3(0f, 0.64f, 3.36f), new Vector3(2.34f, 0.24f, 0.18f), 0.04f);
            k.Box(_dark, new Vector3(0f, 0.60f, -3.36f), new Vector3(2.26f, 0.18f, 0.14f), 0.03f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_tread, new Vector3(s * 1.12f, 0.66f, 1.18f), new Vector3(0.22f, 0.06f, 0.96f), 0.015f);
                k.Ring(_rust, new Vector3(s * 0.68f, 0.64f, 3.44f), Vector3.right, 0.075f, 0.022f, 10);
            }

            // Six large rubber wheels (1 front axle, 2 tandem rear axles)
            foreach (float wz in new[] { 2.34f, -1.24f, -2.42f })
                for (int s = -1; s <= 1; s += 2)
                    ArmyWheel(k, new Vector3(s * 1.04f, 0.54f, wz), 0.54f, 0.34f);

            // Long military hood, fenders, slatted grille and headlights (+Z nose)
            k.Box(_olive, new Vector3(0f, 1.24f, 2.56f), new Vector3(1.56f, 0.80f, 1.48f), 0.10f);
            k.Box(_rust, new Vector3(-0.22f, 1.65f, 2.58f), new Vector3(0.86f, 0.04f, 1.12f), 0.015f);
            k.Box(_dark, new Vector3(0f, 1.22f, 3.31f), new Vector3(1.26f, 0.54f, 0.06f), 0.015f);
            for (int i = -2; i <= 2; i++)
                k.Box(_olive, new Vector3(i * 0.24f, 1.22f, 3.34f), new Vector3(0.05f, 0.48f, 0.03f), 0.008f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_olive, new Vector3(s * 0.98f, 1.16f, 2.38f), new Vector3(0.46f, 0.14f, 1.38f), 0.04f);
                k.Box(_olive, new Vector3(s * 0.98f, 0.92f, 3.08f), new Vector3(0.44f, 0.44f, 0.14f), 0.03f);
                k.Cyl(_bulb, new Vector3(s * 0.88f, 1.14f, 3.22f), new Vector3(s * 0.88f, 1.14f, 3.33f), 0.12f, -1f, 10, 0.015f);
                k.Ring(_dark, new Vector3(s * 0.88f, 1.14f, 3.33f), Vector3.forward, 0.13f, 0.018f, 10);
            }

            // Boxy cab, glass, roof, mirrors and vertical exhaust stack
            k.Box(_olive, new Vector3(0f, 1.26f, 1.18f), new Vector3(2.26f, 0.82f, 1.30f), 0.08f);
            k.Box(_carGlass, new Vector3(0f, 1.92f, 1.20f), new Vector3(2.04f, 0.62f, 1.14f), 0.08f);
            k.Box(_olive, new Vector3(0f, 2.28f, 1.16f), new Vector3(2.14f, 0.16f, 1.26f), 0.06f);
            k.Box(_rust, new Vector3(0.32f, 2.365f, 1.18f), new Vector3(0.84f, 0.03f, 0.72f), 0.01f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_olive, new Vector3(s * 1.00f, 1.94f, 1.74f), new Vector3(0.11f, 0.64f, 0.11f), 0.02f);
                k.Box(_olive, new Vector3(s * 1.00f, 1.94f, 0.60f), new Vector3(0.12f, 0.64f, 0.14f), 0.02f);
                k.Box(_dark, new Vector3(s * 1.17f, 1.82f, 1.68f), new Vector3(0.12f, 0.24f, 0.06f), 0.015f);
                k.Box(_steel, new Vector3(s * 1.15f, 1.36f, 0.96f), new Vector3(0.04f, 0.05f, 0.20f), 0.01f);
            }
            k.Cyl(_rust, new Vector3(1.12f, 0.82f, 0.48f), new Vector3(1.12f, 2.48f, 0.48f), 0.055f, 0.048f, 8, 0.01f);
            k.Picture(_rustStain, new Vector3(-0.25f, 2.38f, 1.14f), 1.25f, 0.95f, Quaternion.Euler(90f, 18f, 0f));

            // Cargo bed with wooden floor, slatted olive sides, half-dropped tailgate and crates inside
            k.Box(_woodDark, new Vector3(0f, 0.94f, -1.46f), new Vector3(2.34f, 0.14f, 3.74f), 0.02f);
            k.Box(_olive, new Vector3(0f, 1.34f, 0.36f), new Vector3(2.34f, 0.70f, 0.10f), 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_olive, new Vector3(s * 1.14f, 1.26f, -1.46f), new Vector3(0.10f, 0.56f, 3.74f), 0.02f);
                k.Box(_woodDark, new Vector3(s * 1.14f, 1.66f, -1.46f), new Vector3(0.08f, 0.14f, 3.70f), 0.015f);
                k.Box(_tail, new Vector3(s * 0.96f, 0.88f, -3.35f), new Vector3(0.26f, 0.12f, 0.05f), 0.015f);
            }
            // Tailgate tilted slightly open towards -Z so wooden crates inside are clearly visible
            k.Box(_rustPaint, new Vector3(0f, 1.12f, -3.36f), new Vector3(2.24f, 0.42f, 0.09f), 0.02f, Quaternion.Euler(-22f, 0f, 0f));
            k.Picture(_stencilCargo, new Vector3(0f, 1.12f, -3.418f), 0.96f, 0.34f, Quaternion.Euler(-22f, 0f, 0f));

            // Wooden crates and sacks inside the cargo bed
            Vector3[] crateP = { new Vector3(-0.46f, 1.01f, -2.52f), new Vector3(0.50f, 1.01f, -2.44f), new Vector3(0.06f, 1.01f, -1.18f), new Vector3(-0.42f, 1.64f, -2.42f) };
            Vector3[] crateS = { new Vector3(0.92f, 0.62f, 0.96f), new Vector3(0.84f, 0.56f, 0.88f), new Vector3(1.10f, 0.68f, 1.04f), new Vector3(0.72f, 0.46f, 0.70f) };
            for (int i = 0; i < 4; i++)
            {
                Quaternion cr = Quaternion.Euler(0f, V(i * 9 + 2, -10f, 10f), 0f);
                k.Box(i % 2 == 0 ? _woodLight : _woodDark, crateP[i] + new Vector3(0f, crateS[i].y * 0.5f, 0f), crateS[i], 0.025f, cr);
                k.Box(_woodDark, crateP[i] + cr * new Vector3(0f, crateS[i].y * 0.5f, -crateS[i].z * 0.49f), new Vector3(crateS[i].x * 0.92f, 0.08f, 0.04f), 0.01f, cr);
            }
            AmmoCrate(k, new Vector3(0.52f, 1.57f, -2.42f), new Vector3(0.68f, 0.34f, 0.48f), Quaternion.Euler(0f, 12f, 0f));
            k.Box(_sack, new Vector3(-0.56f, 1.24f, -0.52f), new Vector3(0.74f, 0.42f, 0.62f), 0.14f, Quaternion.Euler(0f, 14f, 0f));

            // Exposed steel canopy bows and torn _fabricSage tarpaulin (top <= 2.78 <= 2.8)
            foreach (float bz in new[] { 0.28f, -0.88f, -2.04f, -3.18f })
            {
                k.Tube(_dark, 0.032f,
                    new Vector3(-1.14f, 1.62f, bz), new Vector3(-1.12f, 2.38f, bz),
                    new Vector3(-0.62f, 2.72f, bz), new Vector3(0.62f, 2.72f, bz),
                    new Vector3(1.12f, 2.38f, bz), new Vector3(1.14f, 1.62f, bz));
            }
            // Intact front-half tarp + torn strips and flaps over the rear half
            k.Box(_fabricSage, new Vector3(0f, 2.74f, -0.44f), new Vector3(1.42f, 0.05f, 1.56f), 0.02f);
            k.Box(_fabricSage, new Vector3(0.28f, 2.73f, -2.36f), new Vector3(0.92f, 0.05f, 1.48f), 0.02f, Quaternion.Euler(0f, 5f, -3f));
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_fabricSage, new Vector3(s * 0.90f, 2.55f, -0.68f), new Vector3(0.66f, 0.05f, 1.98f), 0.02f, Quaternion.Euler(0f, 0f, -s * 34f));
                k.Box(_fabricSage, new Vector3(s * 1.15f, 2.02f, -0.62f), new Vector3(0.05f, 0.78f, 1.88f), 0.02f);
            }
            k.Box(_fabricSage, new Vector3(1.15f, 2.04f, -2.42f), new Vector3(0.05f, 0.72f, 1.46f), 0.02f);
            k.Box(_fabricSage, new Vector3(0.90f, 2.55f, -2.46f), new Vector3(0.64f, 0.05f, 1.38f), 0.02f, Quaternion.Euler(0f, 0f, -34f));
            // Torn dangling canvas rags on the open west/rear edges
            k.Box(_fabricSage, new Vector3(-1.14f, 2.08f, -2.18f), new Vector3(0.05f, 0.56f, 0.44f), 0.015f, Quaternion.Euler(14f, 0f, 16f));
            k.Box(_fabricGrey, new Vector3(-0.78f, 2.52f, -2.72f), new Vector3(0.46f, 0.045f, 0.52f), 0.015f, Quaternion.Euler(-12f, 8f, 28f));
            k.Box(_fabricSage, new Vector3(0.18f, 2.46f, -3.22f), new Vector3(0.66f, 0.48f, 0.045f), 0.015f, Quaternion.Euler(-24f, 0f, 9f));
            k.Picture(_leaves, new Vector3(-0.88f, 0.018f, -2.85f), 0.95f, 0.95f, Quaternion.Euler(90f, 24f, 0f));
            Tuft(k, new Vector3(1.12f, 0f, 1.64f), 17, 0.26f, 0.12f);
        }

        private static void SandbagWall(PropKit k)
        {
            // Staggered sandbag barricade: 3.6 (x) x 0.8 (z) x 1.0 (y), with one torn bag spilling sand
            Material[] mats = { _sack, _fabricCream, _sack, _fabricSage };
            int idx = 0;
            for (int row = 0; row < 4; row++)
            {
                bool odd = row % 2 == 1;
                int cols = row == 3 ? 4 : (odd ? 4 : 5);
                float span = cols == 5 ? 2.76f : 2.12f;
                float y = 0.115f + row * 0.22f;
                int depths = row < 3 ? 2 : 1;

                for (int d = 0; d < depths; d++)
                {
                    float zBase = depths == 1 ? 0.02f : (d == 0 ? -0.185f : 0.185f);
                    for (int c = 0; c < cols; c++)
                    {
                        if (row == 3 && c == 3) continue; // torn bag sits here instead
                        float t = cols == 1 ? 0.5f : c / (float)(cols - 1);
                        float x = Mathf.Lerp(-span * 0.5f, span * 0.5f, t) + V(idx * 5 + 1, -0.03f, 0.03f);
                        float z = zBase + V(idx * 5 + 2, -0.02f, 0.02f);
                        float w = V(idx * 5 + 3, 0.62f, 0.70f);
                        float h = V(idx * 5 + 4, 0.21f, 0.24f);
                        Quaternion rot = Quaternion.Euler(V(idx * 7 + 1, -3f, 3f), V(idx * 7 + 2, -6f, 6f), V(idx * 7 + 3, -3f, 3f));
                        k.Box(mats[(idx + row) % mats.Length], new Vector3(x, y, z), new Vector3(w, h, 0.34f), 0.09f, rot);
                        idx++;
                    }
                }
                if (odd && row < 3) // cross-laid end header bags
                {
                    for (int s = -1; s <= 1; s += 2)
                        k.Box(_sack, new Vector3(s * 1.56f, y, 0f), new Vector3(0.36f, 0.23f, 0.66f), 0.09f, Quaternion.Euler(0f, V(row * 13 + s, -5f, 5f), 0f));
                }
            }

            // Torn sandbag on top-right spilling a trickle and mound of sand on the south face
            k.Box(_sack, new Vector3(0.84f, 0.78f, 0.04f), new Vector3(0.42f, 0.20f, 0.34f), 0.08f, Quaternion.Euler(6f, -8f, -10f));
            k.Box(_fabricCream, new Vector3(1.18f, 0.73f, -0.06f), new Vector3(0.30f, 0.12f, 0.30f), 0.04f, Quaternion.Euler(22f, 14f, -24f));
            k.Box(_void, new Vector3(1.03f, 0.78f, -0.10f), new Vector3(0.14f, 0.09f, 0.08f), 0.02f, Quaternion.Euler(14f, -12f, 0f));
            k.Lump(_dirt, new Vector3(1.04f, 0.72f, -0.18f), new Vector3(0.28f, 0.14f, 0.22f), 11f, 0.15f, 7);
            k.Lump(_dirt, new Vector3(1.06f, 0.48f, -0.29f), new Vector3(0.26f, 0.30f, 0.16f), 19f, 0.16f, 7);
            k.Lump(_dirt, new Vector3(1.08f, 0.10f, -0.31f), new Vector3(0.68f, 0.20f, 0.16f), 29f, 0.15f, 8);
            k.Ball(_earth, new Vector3(0.88f, 0.05f, -0.34f), new Vector3(0.34f, 0.10f, 0.12f), 7);

            // Stabilizing wooden stakes behind and small grass tufts at the foot
            foreach (float sx in new[] { -1.32f, 0.12f, 1.44f })
                k.Cyl(_woodDark, new Vector3(sx, 0f, 0.34f), new Vector3(sx + V((int)(sx * 10), -0.03f, 0.03f), 0.94f, 0.34f), 0.040f, 0.032f, 7, 0.01f);
            k.Picture(_leaves, new Vector3(-0.72f, 0.014f, -0.34f), 0.56f, 0.12f, Quaternion.Euler(90f, 8f, 0f));
            Tuft(k, new Vector3(-1.68f, 0f, -0.32f), 5, 0.24f, 0.12f);
            Tuft(k, new Vector3(1.66f, 0f, -0.30f), 17, 0.22f, 0.10f);
            Tuft(k, new Vector3(-0.22f, 0f, -0.34f), 23, 0.19f, 0.08f);
        }

        private static void CamoNet(PropKit k)
        {
            // 6 (x) x 4 (z) x 2.6 (y) camo canopy on 4 corner poles; underneath stays completely clear
            const float px = 2.66f, pz = 1.66f, topY = 2.52f;
            float NetY(float x, float z)
            {
                float u = Mathf.Clamp(x / px, -1f, 1f), v = Mathf.Clamp(z / pz, -1f, 1f);
                return topY - 0.56f * (1f - u * u) * (1f - v * v);
            }

            // Four poles, base plates, sandbag anchors, spreader caps and corner guy ropes
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    Vector3 foot = new Vector3(sx * px, 0f, sz * pz);
                    Vector3 head = new Vector3(sx * px, topY, sz * pz);
                    k.Box(_dark, foot + Vector3.up * 0.025f, new Vector3(0.24f, 0.05f, 0.24f), 0.012f);
                    k.Cyl(_olive, foot, head, 0.052f, 0.042f, 8, 0.01f);
                    k.Box(_woodDark, head + Vector3.up * 0.03f, new Vector3(0.22f, 0.06f, 0.22f), 0.015f);
                    Vector3 peg = new Vector3(sx * 2.94f, 0.06f, sz * 1.94f);
                    k.Cyl(_sack, head + Vector3.down * 0.06f, peg, 0.011f, -1f, 5, 0.003f);
                    k.Cyl(_woodDark, new Vector3(peg.x, 0f, peg.z), peg + Vector3.up * 0.10f, 0.022f, 0.016f, 6, 0.005f);
                    k.Box(_sack, foot + new Vector3(-sx * 0.08f, 0.10f, -sz * 0.06f), new Vector3(0.32f, 0.14f, 0.22f), 0.055f, Quaternion.Euler(0f, sx * sz * 28f, 0f));
                }

            // Sagging perimeter & cross support ropes
            for (int seg = 0; seg < 6; seg++)
            {
                float t0 = -1f + seg / 3f, t1 = -1f + (seg + 1) / 3f;
                for (int sz = -1; sz <= 1; sz += 2)
                    k.Cyl(_sack, new Vector3(t0 * px, NetY(t0 * px, sz * pz), sz * pz), new Vector3(t1 * px, NetY(t1 * px, sz * pz), sz * pz), 0.014f, -1f, 5, 0.004f);
                k.Cyl(_sack, new Vector3(t0 * px, NetY(t0 * px, t0 * pz), t0 * pz), new Vector3(t1 * px, NetY(t1 * px, t1 * pz), t1 * pz), 0.012f, -1f, 5, 0.003f);
                k.Cyl(_sack, new Vector3(t0 * px, NetY(t0 * px, -t0 * pz), -t0 * pz), new Vector3(t1 * px, NetY(t1 * px, -t1 * pz), -t1 * pz), 0.012f, -1f, 5, 0.003f);
            }
            for (int seg = 0; seg < 4; seg++)
            {
                float t0 = -1f + seg * 0.5f, t1 = -1f + (seg + 1) * 0.5f;
                for (int sx = -1; sx <= 1; sx += 2)
                    k.Cyl(_sack, new Vector3(sx * px, NetY(sx * px, t0 * pz), t0 * pz), new Vector3(sx * px, NetY(sx * px, t1 * pz), t1 * pz), 0.014f, -1f, 5, 0.004f);
            }

            // Patchy sagging camouflage net made of many small ragged pieces with intentional gaps
            Material[] netMats = { _fabricSage, _olive, _fabricSage, _leafDeep, _olive, _sack };
            for (int ix = 0; ix < 7; ix++)
                for (int iz = 0; iz < 5; iz++)
                {
                    int id = ix * 11 + iz * 7 + 3;
                    if ((ix + iz * 2) % 5 == 2 && ix > 0 && ix < 6) continue; // open light holes
                    float x = Mathf.Lerp(-px + 0.16f, px - 0.16f, ix / 6f) + V(id + 1, -0.14f, 0.14f);
                    float z = Mathf.Lerp(-pz + 0.14f, pz - 0.14f, iz / 4f) + V(id + 2, -0.12f, 0.12f);
                    float y = NetY(x, z);
                    float slopeX = (NetY(x + 0.1f, z) - NetY(x - 0.1f, z)) * 5f;
                    float slopeZ = (NetY(x, z + 0.1f) - NetY(x, z - 0.1f)) * 5f;
                    Quaternion slopeRot = Quaternion.FromToRotation(Vector3.up, new Vector3(-slopeX, 1f, -slopeZ).normalized);
                    Quaternion rot = slopeRot * Quaternion.Euler(0f, V(id + 3, -32f, 32f), 0f);
                    float pw = V(id + 4, 0.56f, 0.88f), pd = V(id + 5, 0.52f, 0.80f);
                    k.Box(netMats[id % netMats.Length], new Vector3(x, y, z), new Vector3(pw, 0.028f, pd), 0.01f, rot);
                }

            // Hanging ragged camo fringe tabs along north, west and east rims
            for (int i = 0; i < 6; i++)
            {
                float fx = Mathf.Lerp(-2.25f, 2.25f, i / 5f);
                float fh = V(i * 9 + 1, 0.34f, 0.56f);
                k.Box(i % 2 == 0 ? _fabricSage : _olive, new Vector3(fx, NetY(fx, pz) - fh * 0.5f, pz + 0.04f), new Vector3(0.46f, fh, 0.025f), 0.008f, Quaternion.Euler(V(i * 9 + 2, 6f, 16f), 0f, V(i * 9 + 3, -10f, 10f)));
            }
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 3; i++)
                {
                    float fz = -0.95f + i * 0.95f;
                    float fh = V(i * 11 + s + 4, 0.32f, 0.52f);
                    k.Box(i == 1 ? _olive : _fabricSage, new Vector3(s * (px + 0.04f), NetY(s * px, fz) - fh * 0.5f, fz), new Vector3(0.025f, fh, 0.44f), 0.008f, Quaternion.Euler(0f, 0f, -s * V(i * 11 + 6, 8f, 18f)));
                }
            Tuft(k, new Vector3(-2.74f, 0f, -1.72f), 9, 0.25f, 0.12f);
            Tuft(k, new Vector3(2.74f, 0f, -1.72f), 21, 0.24f, 0.10f);
        }

        private static void FloodLight(PropKit k)
        {
            // Portable floodlight mast: 0.7 x 0.7 base, 2.6 m tall, generator at foot, twin lamps at top
            k.Box(_dark, new Vector3(0f, 0.035f, 0f), new Vector3(0.66f, 0.07f, 0.66f), 0.02f);
            k.Box(_hazard, new Vector3(0f, 0.04f, -0.335f), new Vector3(0.52f, 0.055f, 0.015f), 0f);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    k.Cyl(_rubber, new Vector3(sx * 0.28f, 0f, sz * 0.28f), new Vector3(sx * 0.28f, 0.04f, sz * 0.28f), 0.055f, -1f, 8, 0.01f);

            // Small diesel generator sitting on the base skid (z ~ -0.05)
            Vector3 gp = new Vector3(0f, 0.07f, -0.04f);
            k.Box(_olive, gp + new Vector3(0f, 0.17f, 0f), new Vector3(0.46f, 0.30f, 0.38f), 0.03f);
            k.Box(_rustPaint, gp + new Vector3(0f, 0.36f, 0f), new Vector3(0.44f, 0.09f, 0.36f), 0.025f);
            k.Cyl(_red, gp + new Vector3(-0.12f, 0.40f, -0.08f), gp + new Vector3(-0.12f, 0.45f, -0.08f), 0.038f, -1f, 8, 0.008f);
            k.Box(_dark, gp + new Vector3(0f, 0.18f, -0.196f), new Vector3(0.32f, 0.20f, 0.02f), 0.008f);
            k.Picture(_pumpDial, gp + new Vector3(-0.07f, 0.20f, -0.209f), 0.10f, 0.10f);
            k.Ball(_red, gp + new Vector3(0.08f, 0.22f, -0.21f), Vector3.one * 0.035f, 6);
            k.Ball(_green, gp + new Vector3(0.08f, 0.15f, -0.21f), Vector3.one * 0.035f, 6);
            k.Cyl(_rust, gp + new Vector3(0.24f, 0.24f, 0.04f), gp + new Vector3(0.31f, 0.24f, 0.04f), 0.055f, -1f, 8, 0.01f);
            // Roll cage framing the generator
            for (int sx = -1; sx <= 1; sx += 2)
                k.Tube(_dark, 0.018f,
                    gp + new Vector3(sx * 0.27f, 0f, -0.23f), gp + new Vector3(sx * 0.27f, 0.45f, -0.23f),
                    gp + new Vector3(sx * 0.27f, 0.45f, 0.23f), gp + new Vector3(sx * 0.27f, 0f, 0.23f));
            k.Cyl(_dark, gp + new Vector3(-0.27f, 0.45f, -0.23f), gp + new Vector3(0.27f, 0.45f, -0.23f), 0.018f, -1f, 6, 0.004f);

            // Telescoping steel mast rising behind generator (z = 0.21) with crank and coiled cable
            Vector3 mb = new Vector3(0f, 0.07f, 0.21f);
            k.Cyl(_olive, mb, mb + Vector3.up * 1.42f, 0.046f, 0.042f, 10, 0.01f);
            k.Cyl(_steel, mb + Vector3.up * 1.40f, mb + Vector3.up * 2.30f, 0.030f, 0.028f, 10, 0.008f);
            k.Cyl(_dark, mb + Vector3.up * 1.36f, mb + Vector3.up * 1.46f, 0.058f, -1f, 10, 0.01f);
            k.Tube(_steel, 0.014f, mb + new Vector3(0.05f, 1.08f, 0f), mb + new Vector3(0.16f, 1.08f, 0f), mb + new Vector3(0.16f, 0.94f, 0f), mb + new Vector3(0.24f, 0.94f, 0f));
            for (int s = -1; s <= 1; s += 2)
                k.Cyl(_dark, new Vector3(s * 0.26f, 0.07f, -0.18f), mb + Vector3.up * 0.78f, 0.018f, -1f, 6, 0.004f);
            for (int c = 0; c < 5; c++)
                k.Ring(_black, mb + Vector3.up * (0.64f + c * 0.34f), Vector3.up, 0.056f, 0.012f, 10);

            // Top crossbar and twin tilted floodlight heads (max height 2.58 <= 2.60)
            Vector3 bar = new Vector3(0f, 2.34f, 0.14f);
            k.Box(_dark, bar, new Vector3(0.62f, 0.065f, 0.07f), 0.015f);
            k.Box(_dark, new Vector3(0f, 2.34f, 0.18f), new Vector3(0.10f, 0.10f, 0.14f), 0.015f);
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 lp = new Vector3(s * 0.21f, 2.46f, 0.10f);
                Quaternion lr = Quaternion.Euler(22f, s * 10f, 0f);
                k.Box(_steel, new Vector3(s * 0.21f, 2.40f, 0.12f), new Vector3(0.05f, 0.10f, 0.05f), 0.01f);
                k.Box(_olive, lp, new Vector3(0.24f, 0.20f, 0.16f), 0.025f, lr);
                k.Box(_dark, lp + lr * new Vector3(0f, 0f, -0.085f), new Vector3(0.22f, 0.18f, 0.03f), 0.01f, lr);
                k.Box(_bulb, lp + lr * new Vector3(0f, 0f, -0.095f), new Vector3(0.18f, 0.14f, 0.022f), 0.008f, lr);
                k.Box(_rust, lp + lr * new Vector3(0f, 0.10f, -0.11f), new Vector3(0.24f, 0.022f, 0.10f), 0.006f, lr);
                for (int g = -1; g <= 1; g += 2)
                    k.Cyl(_steel, lp + lr * new Vector3(-0.09f, g * 0.04f, -0.112f), lp + lr * new Vector3(0.09f, g * 0.04f, -0.112f), 0.006f, -1f, 5, 0.002f);
            }
        }

        private static void MapBoard(PropKit k)
        {
            // Tactical map board on two legs: 1.8 (x) x 0.5 (z) x 1.8 (y), tilted towards -Z camera
            for (int s = -1; s <= 1; s += 2)
            {
                float lx = s * 0.74f;
                k.Box(_woodDark, new Vector3(lx, 0.045f, 0f), new Vector3(0.10f, 0.09f, 0.48f), 0.018f);
                k.Box(_woodDark, new Vector3(lx, 0.86f, 0.04f), new Vector3(0.085f, 1.66f, 0.085f), 0.015f);
                k.Cyl(_woodDark, new Vector3(lx, 0.08f, -0.20f), new Vector3(lx, 0.64f, 0.02f), 0.026f, -1f, 6, 0.006f);
                k.Cyl(_woodDark, new Vector3(lx, 0.08f, 0.20f), new Vector3(lx, 0.64f, 0.06f), 0.026f, -1f, 6, 0.006f);
                k.Box(_rust, new Vector3(lx, 0.095f, 0.04f), new Vector3(0.11f, 0.06f, 0.13f), 0.01f);
            }
            // Lower brace rail and map-roll tray
            k.Box(_woodLight, new Vector3(0f, 0.42f, 0.02f), new Vector3(1.44f, 0.055f, 0.16f), 0.012f);
            k.Cyl(_paper, new Vector3(-0.46f, 0.485f, 0.01f), new Vector3(0.14f, 0.485f, 0.03f), 0.038f, -1f, 8, 0.008f);
            k.Ring(_red, new Vector3(-0.16f, 0.485f, 0.02f), Vector3.right, 0.042f, 0.009f, 10);
            k.Cyl(_amber, new Vector3(0.32f, 0.46f, -0.02f), new Vector3(0.54f, 0.46f, 0.02f), 0.012f, -1f, 6, 0.003f);

            // Framed corkboard tilted +16 deg around X so front (-Z) faces the 52-deg camera
            Quaternion tilt = Quaternion.Euler(16f, 0f, 0f);
            Vector3 bc = new Vector3(0f, 1.22f, 0.01f);
            k.Box(_card, bc, new Vector3(1.64f, 0.98f, 0.045f), 0.01f, tilt);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, bc + tilt * new Vector3(0f, s * 0.50f, 0f), new Vector3(1.74f, 0.075f, 0.07f), 0.015f, tilt);
                k.Box(_woodDark, bc + tilt * new Vector3(s * 0.84f, 0f, 0f), new Vector3(0.075f, 1.06f, 0.07f), 0.015f, tilt);
            }
            // Small rusted rain hood over top edge (<= 1.79 m high)
            k.Box(_rust, bc + tilt * new Vector3(0f, 0.55f, -0.06f), new Vector3(1.78f, 0.032f, 0.16f), 0.008f, Quaternion.Euler(26f, 0f, 0f));

            // Pinned map sheet, contour blobs, side briefing notes and intel photo
            Vector3 L(float x, float y, float z) => bc + tilt * new Vector3(x, y, z);
            k.Box(_paper, L(-0.12f, 0.02f, -0.030f), new Vector3(0.92f, 0.72f, 0.010f), 0f, tilt * Quaternion.Euler(0f, 0f, 2f));
            k.Box(_leafWarm, L(-0.32f, 0.14f, -0.038f), new Vector3(0.32f, 0.22f, 0.006f), 0.002f, tilt * Quaternion.Euler(0f, 0f, 18f));
            k.Box(_pond, L(-0.02f, -0.10f, -0.038f), new Vector3(0.28f, 0.18f, 0.006f), 0.002f, tilt * Quaternion.Euler(0f, 0f, -12f));
            k.Box(_earth, L(0.14f, 0.16f, -0.038f), new Vector3(0.22f, 0.16f, 0.006f), 0.002f, tilt * Quaternion.Euler(0f, 0f, 8f));
            k.Box(_paper, L(0.56f, 0.14f, -0.032f), new Vector3(0.34f, 0.42f, 0.010f), 0f, tilt * Quaternion.Euler(0f, 0f, -4f));
            k.Picture(_posters[0], L(0.56f, -0.22f, -0.036f), 0.28f, 0.34f, tilt * Quaternion.Euler(0f, 0f, 5f));
            k.Box(_paper, L(-0.66f, -0.22f, -0.032f), new Vector3(0.24f, 0.28f, 0.010f), 0f, tilt * Quaternion.Euler(0f, 0f, -6f));

            // Pushpins and taut _red connecting strings across tactical waypoints
            Vector2[] pins =
            {
                new Vector2(-0.42f, 0.20f), new Vector2(-0.18f, -0.08f), new Vector2(0.12f, 0.18f),
                new Vector2(0.22f, -0.18f), new Vector2(0.54f, 0.22f), new Vector2(-0.62f, -0.18f)
            };
            for (int i = 0; i < pins.Length; i++)
                k.Ball(i % 2 == 0 ? _red : _amber, L(pins[i].x, pins[i].y, -0.048f), Vector3.one * 0.048f, 6);
            int[,] links = { { 0, 1 }, { 1, 2 }, { 2, 3 }, { 2, 4 }, { 0, 5 }, { 1, 3 } };
            for (int i = 0; i < links.GetLength(0); i++)
            {
                Vector2 a = pins[links[i, 0]], b = pins[links[i, 1]];
                k.Cyl(_red, L(a.x, a.y, -0.044f), L(b.x, b.y, -0.044f), 0.008f, -1f, 5, 0.002f);
            }
            Tuft(k, new Vector3(-0.78f, 0f, -0.20f), 31, 0.22f, 0.10f);
            Tuft(k, new Vector3(0.76f, 0f, 0.18f), 47, 0.20f, 0.10f);
        }
    }
}
#endif
