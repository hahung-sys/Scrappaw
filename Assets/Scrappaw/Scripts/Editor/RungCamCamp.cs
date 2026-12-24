#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;
namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ helpers

        private static void JerryCan(PropKit k, Vector3 p, Material mat, Quaternion rot)
        {
            k.Box(mat, p + rot * new Vector3(0f, 0.22f, 0f), new Vector3(0.18f, 0.42f, 0.34f), 0.03f, rot);
            k.Box(mat, p + rot * new Vector3(0f, 0.44f, -0.02f), new Vector3(0.15f, 0.04f, 0.24f), 0.015f, rot);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(mat, p + rot * new Vector3(s * 0.092f, 0.21f, 0f), new Vector3(0.012f, 0.24f, 0.035f), 0.004f, rot * Quaternion.Euler(40f, 0f, 0f));
                k.Box(mat, p + rot * new Vector3(s * 0.092f, 0.21f, 0f), new Vector3(0.012f, 0.24f, 0.035f), 0.004f, rot * Quaternion.Euler(-40f, 0f, 0f));
            }
            k.Cyl(_dark, p + rot * new Vector3(0f, 0.42f, 0.11f), p + rot * new Vector3(0f, 0.50f, 0.14f), 0.032f, 0.028f, 8, 0.008f);
            k.Cyl(mat, p + rot * new Vector3(0f, 0.48f, -0.12f), p + rot * new Vector3(0f, 0.48f, 0.05f), 0.016f, -1f, 6, 0.005f);
        }

        private static void MudWheel(PropKit k, Vector3 c, Quaternion rot, float r, float w)
        {
            Vector3 dx = rot * Vector3.right * (w * 0.5f);
            Vector3 hub = rot * Vector3.right * (w * 0.5f + 0.014f);
            k.Cyl(_rubber, c - dx, c + dx, r, -1f, 14, 0.045f);
            k.Cyl(_steel, c - hub, c + hub, r * 0.52f, -1f, 10, 0.012f);
        }

        // ------------------------------------------------------------------ bandit camp

        private static void Tent(PropKit k, float w, float d, Material cloth)
        {
            float hw = w * 0.5f, hd = d * 0.5f;
            float htw = hw - 0.34f, htd = hd - 0.28f;
            float tw = htw * 2f, rh = 1.90f, eh = 0.54f, dy = rh - eh;
            float sl = Mathf.Sqrt(htd * htd + dy * dy);
            float ang = Mathf.Atan2(dy, htd) * Mathf.Rad2Deg;
            Quaternion nSlope = Quaternion.Euler(ang, 0f, 0f);
            Quaternion sSlope = Quaternion.Euler(-ang, 0f, 0f);
            Vector3 nNorm = new Vector3(0f, Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad));

            // North roof slope and low north wall
            Vector3 nMid = new Vector3(0f, (rh + eh) * 0.5f, htd * 0.5f);
            k.Box(cloth, nMid, new Vector3(tw, 0.044f, sl + 0.04f), 0.016f, nSlope);
            k.Box(cloth, new Vector3(0f, eh * 0.5f, htd), new Vector3(tw, eh, 0.044f), 0.015f);

            // Patched canvas squares and rain stains on the north slope
            Material[] patches = { _fabricCream, _fabricSage, _sack };
            for (int i = 0; i < 3; i++)
            {
                float px = -htw * 0.58f + i * htw * 0.58f + V(i * 5 + 1, -0.14f, 0.14f);
                float f = V(i * 5 + 2, 0.22f, 0.72f);
                Vector3 pc = new Vector3(px, rh - dy * f, htd * f) + nNorm * 0.026f;
                k.Box(patches[i], pc, new Vector3(V(i * 5 + 3, 0.42f, 0.66f), 0.016f, V(i * 5 + 4, 0.34f, 0.54f)), 0.006f, nSlope * Quaternion.Euler(0f, V(i * 5 + 5, -9f, 9f), 0f));
            }
            k.Picture(_rustStain, nMid + new Vector3(-htw * 0.32f, 0f, 0f) + nNorm * 0.036f, 1.05f, 1.15f, nSlope * Quaternion.Euler(90f, 22f, 0f));
            k.Picture(_leaves, nMid + new Vector3(htw * 0.36f, 0f, 0f) + nNorm * 0.038f, 0.95f, 0.95f, nSlope * Quaternion.Euler(90f, -35f, 0f));

            // South roof rolled up high so the camera sees inside
            float rollT = 0.24f;
            float zRoll = -htd * rollT, yRoll = rh - dy * rollT;
            k.Box(cloth, new Vector3(0f, (rh + yRoll) * 0.5f, zRoll * 0.5f), new Vector3(tw, 0.044f, sl * rollT + 0.04f), 0.015f, sSlope);
            k.Cyl(cloth, new Vector3(-htw - 0.02f, yRoll - 0.04f, zRoll - 0.04f), new Vector3(htw + 0.02f, yRoll - 0.04f, zRoll - 0.04f), 0.115f, -1f, 10, 0.025f);
            for (int i = -1; i <= 1; i++)
                k.Ring(_dark, new Vector3(i * htw * 0.62f, yRoll - 0.04f, zRoll - 0.04f), Vector3.right, 0.118f, 0.016f, 12);

            // East and west gable walls (north half closed, south edge tied back)
            for (int s = -1; s <= 1; s += 2)
            {
                float gx = s * htw;
                k.Box(cloth, new Vector3(gx, eh * 0.5f, htd * 0.5f), new Vector3(0.042f, eh, htd), 0.015f);
                for (int r = 0; r < 4; r++)
                {
                    float sh = dy * 0.25f;
                    float sz = htd * (1f - (r + 0.5f) * 0.25f);
                    k.Box(cloth, new Vector3(gx, eh + (r + 0.5f) * sh, sz * 0.5f), new Vector3(0.04f, sh, sz), 0.012f);
                }
                k.Cyl(cloth, new Vector3(gx, 0.08f, -0.06f), new Vector3(gx, rh - 0.12f, -0.10f), 0.085f, 0.065f, 8, 0.02f);
            }

            // Wooden poles
            k.Cyl(_woodDark, new Vector3(-htw - 0.10f, rh, 0f), new Vector3(htw + 0.10f, rh, 0f), 0.042f, -1f, 8, 0.012f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_woodDark, new Vector3(s * htw, 0f, 0f), new Vector3(s * htw, rh + 0.08f, 0f), 0.048f, 0.040f, 8, 0.012f);
                k.Cyl(_woodLight, new Vector3(s * htw, 0f, htd), new Vector3(s * htw, eh + 0.04f, htd), 0.032f, -1f, 7, 0.01f);
            }

            // Guy ropes with pegs (strictly inside w x d)
            float pegZ = hd - 0.07f, pegX = hw - 0.07f;
            for (int i = -1; i <= 1; i++)
            {
                float gx = i * (htw - 0.16f);
                k.Cyl(_sack, new Vector3(gx, eh - 0.02f, htd), new Vector3(gx, 0.05f, pegZ), 0.010f, -1f, 5, 0.003f);
                k.Cyl(_woodDark, new Vector3(gx, 0f, pegZ - 0.02f), new Vector3(gx, 0.14f, pegZ + 0.03f), 0.020f, 0.015f, 6, 0.005f);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_sack, new Vector3(s * htw, rh - 0.02f, 0f), new Vector3(s * pegX, 0.05f, 0f), 0.010f, -1f, 5, 0.003f);
                k.Cyl(_woodDark, new Vector3(s * (pegX - 0.02f), 0f, 0f), new Vector3(s * (pegX + 0.03f), 0.15f, 0f), 0.022f, 0.016f, 6, 0.005f);
                k.Cyl(_sack, new Vector3(s * htw, yRoll - 0.04f, zRoll - 0.04f), new Vector3(s * pegX, 0.05f, -pegZ + 0.08f), 0.010f, -1f, 5, 0.003f);
                k.Cyl(_woodDark, new Vector3(s * (pegX - 0.02f), 0f, -pegZ + 0.10f), new Vector3(s * (pegX + 0.02f), 0.14f, -pegZ + 0.05f), 0.020f, 0.015f, 6, 0.005f);
            }

            // Interior: woven groundsheet, sleeping mat, blanket, pillow, crate and camp lamp
            k.Box(_sack, new Vector3(0f, 0.015f, 0.02f), new Vector3(tw - 0.44f, 0.028f, htd * 1.56f), 0.01f);
            float matX = -htw * 0.28f;
            k.Box(_fabricSage, new Vector3(matX, 0.052f, 0.24f), new Vector3(1.56f, 0.05f, 0.92f), 0.02f, Quaternion.Euler(0f, 3f, 0f));
            k.Box(_fabricBlue, new Vector3(matX + 0.20f, 0.115f, 0.22f), new Vector3(1.06f, 0.095f, 0.86f), 0.04f, Quaternion.Euler(0f, -4f, 0f));
            k.Box(_fabricCream, new Vector3(matX - 0.56f, 0.12f, 0.26f), new Vector3(0.38f, 0.12f, 0.56f), 0.05f, Quaternion.Euler(0f, 9f, 0f));
            k.Box(_fabricRust, new Vector3(matX + 0.42f, 0.155f, 0.44f), new Vector3(0.46f, 0.08f, 0.34f), 0.035f, Quaternion.Euler(0f, 18f, 0f));

            // Small wooden box with glowing hurricane lamp and tin mug
            Vector3 boxP = new Vector3(htw * 0.56f, 0.16f, 0.12f);
            k.Box(_woodDark, boxP, new Vector3(0.56f, 0.28f, 0.44f), 0.02f, Quaternion.Euler(0f, -12f, 0f));
            Vector3 lp = new Vector3(boxP.x - 0.06f, 0.30f, boxP.z - 0.02f);
            k.Cyl(_rust, lp, lp + Vector3.up * 0.08f, 0.10f, 0.085f, 10, 0.012f);
            k.Cyl(_bulb, lp + Vector3.up * 0.08f, lp + Vector3.up * 0.25f, 0.072f, 0.066f, 10, 0.01f);
            k.Cyl(_dark, lp + Vector3.up * 0.25f, lp + Vector3.up * 0.33f, 0.105f, 0.045f, 10, 0.01f);
            k.Ring(_steel, lp + Vector3.up * 0.34f, Vector3.forward, 0.075f, 0.012f, 12);
            k.Cyl(_steel, new Vector3(boxP.x + 0.14f, 0.30f, boxP.z - 0.10f), new Vector3(boxP.x + 0.14f, 0.41f, boxP.z - 0.10f), 0.045f, -1f, 8, 0.008f);
            k.Picture(_stencilPaw, new Vector3(boxP.x, 0.16f, boxP.z - 0.23f), 0.20f, 0.20f, Quaternion.Euler(0f, -12f, 0f));
        }

        private static void Pickup(PropKit k)
        {
            // Sunk ~0.24 m into mud and tilted slightly
            Quaternion tilt = Quaternion.Euler(2.4f, 0f, -4.2f);
            Vector3 sink = new Vector3(0f, -0.24f, 0f);
            Vector3 P(float x, float y, float z) => sink + tilt * new Vector3(x, y, z);
            Quaternion R(float rx, float ry, float rz) => tilt * Quaternion.Euler(rx, ry, rz);

            // Chassis and bumpers (front towards +Z)
            k.Box(_dark, P(0f, 0.44f, 0f), new Vector3(1.88f, 0.20f, 4.72f), 0.04f, tilt);
            k.Box(_dark, P(0f, 0.52f, 2.48f), new Vector3(2.14f, 0.16f, 0.14f), 0.04f, tilt);
            k.Box(_steel, P(0f, 0.52f, -2.48f), new Vector3(2.10f, 0.15f, 0.12f), 0.04f, tilt);

            // Hood, front fenders, grille, headlights and bullbar
            k.Box(_teal, P(0f, 0.78f, 1.62f), new Vector3(2.12f, 0.56f, 1.56f), 0.14f, tilt);
            k.Box(_rustPaint, P(0f, 1.07f, 1.66f), new Vector3(1.72f, 0.12f, 1.38f), 0.05f, tilt);
            k.Box(_dark, P(0f, 0.80f, 2.41f), new Vector3(1.24f, 0.30f, 0.05f), 0.015f, tilt);
            for (int i = -1; i <= 1; i++)
                k.Box(_steel, P(0f, 0.80f + i * 0.085f, 2.44f), new Vector3(1.16f, 0.025f, 0.02f), 0.005f, tilt);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_bulb, P(s * 0.78f, 0.82f, 2.38f), P(s * 0.78f, 0.82f, 2.45f), 0.13f, -1f, 10, 0.015f);
                k.Cyl(_steel, P(s * 0.62f, 0.56f, 2.52f), P(s * 0.58f, 1.04f, 2.52f), 0.026f, -1f, 6, 0.006f);
            }
            k.Cyl(_steel, P(-0.60f, 1.02f, 2.52f), P(0.60f, 1.02f, 2.52f), 0.026f, -1f, 6, 0.006f);

            // Cab body, glass, roof, pillars and mirrors
            k.Box(_teal, P(0f, 0.80f, 0.42f), new Vector3(2.14f, 0.60f, 1.24f), 0.12f, tilt);
            k.Box(_rustPaint, P(-1.075f, 0.80f, 0.42f), new Vector3(0.025f, 0.50f, 0.96f), 0.01f, tilt);
            k.Box(_carGlass, P(0f, 1.36f, 0.38f), new Vector3(1.92f, 0.58f, 1.08f), 0.12f, tilt);
            k.Box(_teal, P(0f, 1.70f, 0.34f), new Vector3(1.96f, 0.14f, 1.16f), 0.06f, tilt);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_teal, P(s * 0.92f, 1.38f, 0.88f), new Vector3(0.10f, 0.62f, 0.10f), 0.02f, R(-20f, 0f, 0f));
                k.Box(_teal, P(s * 0.92f, 1.38f, -0.14f), new Vector3(0.10f, 0.60f, 0.12f), 0.02f, tilt);
                k.Box(_steel, P(s * 1.09f, 0.84f, 0.18f), new Vector3(0.03f, 0.05f, 0.22f), 0.01f, tilt);
                k.Box(_dark, P(s * 1.11f, 1.14f, 0.86f), new Vector3(0.16f, 0.16f, 0.07f), 0.02f, tilt);
            }

            // Home-made welded steel bars across front, side and rear cab windows
            for (int i = -2; i <= 2; i++)
                k.Cyl(_steel, P(i * 0.34f, 1.10f, 0.96f), P(i * 0.34f, 1.62f, 0.96f), 0.018f, -1f, 6, 0.005f);
            k.Cyl(_steel, P(-0.84f, 1.36f, 0.98f), P(0.84f, 1.36f, 0.98f), 0.020f, -1f, 6, 0.005f);
            for (int s = -1; s <= 1; s += 2)
            {
                for (int r = 0; r < 2; r++)
                    k.Cyl(_steel, P(s * 1.00f, 1.24f + r * 0.22f, -0.08f), P(s * 1.00f, 1.24f + r * 0.22f, 0.80f), 0.016f, -1f, 6, 0.005f);
                for (int c = 0; c < 2; c++)
                    k.Cyl(_steel, P(s * 1.00f, 1.10f, 0.16f + c * 0.42f), P(s * 1.00f, 1.60f, 0.16f + c * 0.42f), 0.015f, -1f, 6, 0.005f);
            }
            for (int i = -2; i <= 2; i++)
                k.Cyl(_steel, P(i * 0.38f, 1.06f, -0.22f), P(i * 0.38f, 1.68f, -0.22f), 0.018f, -1f, 6, 0.005f);
            k.Cyl(_steel, P(-0.88f, 1.68f, -0.22f), P(0.88f, 1.68f, -0.22f), 0.022f, -1f, 6, 0.005f);

            // Open load bed and tailgate
            k.Box(_dark, P(0f, 0.58f, -1.32f), new Vector3(2.08f, 0.12f, 2.24f), 0.02f, tilt);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_teal, P(s * 0.99f, 0.88f, -1.32f), new Vector3(0.14f, 0.54f, 2.24f), 0.03f, tilt);
            k.Box(_rustPaint, P(0f, 0.86f, -2.38f), new Vector3(2.06f, 0.50f, 0.12f), 0.03f, tilt);
            k.Box(_paper, P(0f, 0.56f, -2.55f), new Vector3(0.44f, 0.13f, 0.02f), 0f, tilt);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_tail, P(s * 0.88f, 0.72f, -2.46f), new Vector3(0.28f, 0.13f, 0.04f), 0.015f, tilt);
            k.Picture(_stencilPaw, P(0.45f, 0.86f, -2.455f), 0.32f, 0.32f, tilt);
            k.Picture(_rustStain, P(-0.2f, 1.78f, 0.30f), 1.15f, 0.95f, tilt * Quaternion.Euler(90f, 18f, 0f));

            // Bed cargo: oil drum, 2 jerry cans and draped tarpaulin
            k.Cyl(_rust, P(0.48f, 0.64f, -0.78f), P(0.48f, 1.48f, -0.78f), 0.31f, -1f, 14, 0.02f);
            foreach (float y in new[] { 0.92f, 1.22f })
                k.Ring(_rustPaint, P(0.48f, y, -0.78f), tilt * Vector3.up, 0.315f, 0.02f, 14);
            JerryCan(k, P(-0.56f, 0.64f, -1.82f), _red, R(0f, 14f, 0f));
            JerryCan(k, P(-0.20f, 0.64f, -1.92f), _olive, R(0f, -10f, 0f));
            k.Box(_fabricSage, P(-0.40f, 1.00f, -0.96f), new Vector3(0.94f, 0.42f, 1.06f), 0.12f, R(4f, 7f, -5f));
            k.Box(_fabricSage, P(-1.08f, 0.82f, -0.98f), new Vector3(0.06f, 0.46f, 0.94f), 0.02f, R(0f, 3f, 8f));
            k.Cyl(_sack, P(-0.98f, 1.14f, -0.74f), P(0.14f, 0.68f, -1.42f), 0.012f, -1f, 5, 0.004f);

            // Wheels sunk into mud with soil berms and fallen leaves
            foreach (float z in new[] { 1.56f, -1.46f })
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector3 wc = P(s * 0.96f, 0.42f, z);
                    MudWheel(k, wc, tilt, 0.42f, 0.26f);
                    k.Ball(_soil, new Vector3(s * 0.94f, 0.05f, z), new Vector3(0.48f, 0.22f, 0.96f), 8);
                    k.Ball(_soil, new Vector3(s * 0.82f, 0.03f, z - 0.36f), new Vector3(0.34f, 0.14f, 0.40f), 7);
                }
            }
            k.Picture(_leaves, new Vector3(-0.76f, 0.016f, -1.52f), 0.82f, 0.82f, Quaternion.Euler(90f, 25f, 0f));
            k.Picture(_leaves, new Vector3(0.76f, 0.016f, 1.48f), 0.82f, 0.82f, Quaternion.Euler(90f, -40f, 0f));
            k.Picture(_leaves, new Vector3(0.68f, 0.018f, -1.62f), 0.72f, 0.72f, Quaternion.Euler(90f, 65f, 0f));
        }

        private static void CampFire(PropKit k)
        {
            // Ash bed and ring of stones (1.5 m across)
            k.Cyl(_earth, Vector3.zero, new Vector3(0f, 0.045f, 0f), 0.56f, 0.50f, 12, 0.01f);
            k.Ball(_black, new Vector3(0f, 0.06f, 0f), new Vector3(0.76f, 0.14f, 0.76f), 8);
            for (int i = 0; i < 11; i++)
            {
                float a = i * Mathf.PI * 2f / 11f + V(i * 3 + 1, -0.10f, 0.10f);
                float r = 0.56f + V(i * 3 + 2, -0.03f, 0.03f);
                float sx = V(i * 3 + 3, 0.24f, 0.33f), sy = V(i * 3 + 4, 0.17f, 0.25f);
                k.Ball(i % 4 == 0 ? _earth : _wall, new Vector3(Mathf.Cos(a) * r, sy * 0.42f, Mathf.Sin(a) * r), new Vector3(sx, sy, V(i * 3 + 5, 0.22f, 0.30f)), 7);
            }

            // Charred logs and glowing embers
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.26f + 0.25f;
                Vector3 outer = new Vector3(Mathf.Cos(a) * 0.46f, 0.06f, Mathf.Sin(a) * 0.46f);
                Vector3 inner = new Vector3(-Mathf.Cos(a) * 0.08f, 0.18f + (i % 2) * 0.04f, -Mathf.Sin(a) * 0.08f);
                k.Cyl(i % 2 == 0 ? _black : _woodDark, outer, inner, 0.062f, 0.050f, 7, 0.012f);
            }
            for (int i = 0; i < 9; i++)
            {
                float a = i * 0.78f;
                float r = i < 3 ? 0.08f : V(i * 4 + 1, 0.14f, 0.34f);
                float s = V(i * 4 + 2, 0.09f, 0.16f);
                k.Ball(i % 2 == 0 ? _bulb : _tail, new Vector3(Mathf.Cos(a) * r, 0.11f + (i < 3 ? 0.06f : 0f), Mathf.Sin(a) * r), new Vector3(s, s * 0.72f, s), 6);
            }

            // Tripod poles with rope binding
            Vector3 apex = new Vector3(0f, 1.38f, 0f);
            for (int i = 0; i < 3; i++)
            {
                float a = i * Mathf.PI * 2f / 3f + 0.52f;
                Vector3 foot = new Vector3(Mathf.Cos(a) * 0.64f, 0f, Mathf.Sin(a) * 0.64f);
                Vector3 tip = apex + (apex - foot).normalized * 0.16f;
                k.Cyl(_woodDark, foot, tip, 0.036f, 0.026f, 7, 0.008f);
            }
            k.Ring(_sack, apex + Vector3.down * 0.02f, Vector3.up, 0.072f, 0.022f, 12);

            // Hanging cooking pot with stew and wooden ladle
            k.Cyl(_dark, apex + Vector3.down * 0.04f, new Vector3(0f, 0.84f, 0f), 0.014f, -1f, 6, 0.004f);
            k.Ring(_steel, new Vector3(0f, 0.70f, 0f), Vector3.forward, 0.21f, 0.014f, 14);
            k.Ball(_black, new Vector3(0f, 0.56f, 0f), new Vector3(0.46f, 0.34f, 0.46f), 12);
            k.Ring(_black, new Vector3(0f, 0.71f, 0f), Vector3.up, 0.20f, 0.024f, 14);
            k.Cyl(_food, new Vector3(0f, 0.66f, 0f), new Vector3(0f, 0.70f, 0f), 0.18f, -1f, 12, 0f);
            for (int i = 0; i < 3; i++)
                k.Ball(i == 0 ? _amber : _leaf, new Vector3(Mathf.Cos(i * 2.1f) * 0.08f, 0.71f, Mathf.Sin(i * 2.1f) * 0.08f), new Vector3(0.07f, 0.03f, 0.06f), 6);
            k.Cyl(_woodLight, new Vector3(0.05f, 0.68f, 0.02f), new Vector3(0.28f, 0.96f, 0.08f), 0.018f, 0.014f, 6, 0.005f);
        }

        private static void LogBench(PropKit k)
        {
            // Two short cross-log supports
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_woodDark, new Vector3(s * 0.56f, 0.13f, -0.22f), new Vector3(s * 0.56f, 0.13f, 0.22f), 0.13f, -1f, 10, 0.018f);
                k.Box(_woodLight, new Vector3(s * 0.56f, 0.25f, -0.17f), new Vector3(0.07f, 0.09f, 0.05f), 0.01f, Quaternion.Euler(-18f, 0f, 0f));
            }
            // Split log seat: round bark belly beneath a flat light-wood cut top (height 0.45 m)
            k.Cyl(_woodDark, new Vector3(-0.88f, 0.26f, 0f), new Vector3(0.88f, 0.26f, 0f), 0.17f, 0.16f, 12, 0.02f);
            k.Box(_woodLight, new Vector3(0f, 0.415f, 0f), new Vector3(1.76f, 0.065f, 0.42f), 0.02f);
            k.Box(_dark, new Vector3(0.18f, 0.449f, 0.04f), new Vector3(0.62f, 0.008f, 0.018f), 0f, Quaternion.Euler(0f, 4f, 0f));
            k.Ball(_woodDark, new Vector3(-0.24f, 0.26f, -0.17f), new Vector3(0.14f, 0.10f, 0.08f), 6);
            k.Picture(_leaves, new Vector3(-0.52f, 0.452f, 0.02f), 0.34f, 0.34f, Quaternion.Euler(90f, 32f, 0f));
        }

        private static void Palisade(PropKit k, float length)
        {
            int n = Mathf.Max(2, Mathf.RoundToInt(length / 0.24f));
            float step = length / n;
            float x0 = -length * 0.5f + step * 0.5f;

            // Two horizontal rails on the south side
            foreach (float y in new[] { 0.42f, 1.00f })
                k.Box(_woodDark, new Vector3(0f, y, -0.105f), new Vector3(length - 0.04f, 0.075f, 0.055f), 0.015f);

            for (int i = 0; i < n; i++)
            {
                float x = x0 + i * step;
                float r = V(i * 7 + 1, 0.062f, 0.082f);
                float h = V(i * 7 + 2, 1.02f, 1.28f);
                float tipH = Mathf.Min(1.50f, h + V(i * 7 + 3, 0.16f, 0.24f));
                float leanX = V(i * 7 + 4, -0.045f, 0.045f);
                float leanZ = V(i * 7 + 5, -0.040f, 0.040f);
                Vector3 bot = new Vector3(x, 0f, V(i * 7 + 6, -0.018f, 0.018f));
                Vector3 shoulder = bot + new Vector3(leanX, h, leanZ);
                Vector3 top = bot + new Vector3(leanX * (tipH / h), tipH, leanZ * (tipH / h));

                k.Cyl(_woodDark, bot, shoulder, r, r * 0.94f, 7, 0.012f);
                k.Cyl(_woodLight, shoulder, top, r * 0.94f, 0.008f, 7, 0.005f);

                // Rope bindings at rail crossings
                if (i % 3 == 1)
                {
                    foreach (float y in new[] { 0.42f, 1.00f })
                        k.Box(_sack, new Vector3(x + leanX * (y / h), y, -0.055f), new Vector3(r * 2.2f, 0.10f, 0.19f), 0.02f, Quaternion.Euler(0f, 0f, V(i * 9 + (int)(y * 10), -10f, 10f)));
                }

                // Occasional nailed tin patch on the south face
                if (i % 5 == 2 && i > 0 && i < n - 1)
                {
                    Material pm = i % 10 == 2 ? _rust : i % 15 == 2 ? _teal : _steel;
                    float py = V(i * 11 + 1, 0.56f, 0.88f);
                    k.Box(pm, new Vector3(x, py, -0.148f), new Vector3(0.38f, 0.34f, 0.024f), 0.008f, Quaternion.Euler(0f, 0f, V(i * 11 + 2, -8f, 8f)));
                }
            }
        }

        private static void WatchFire(PropKit k)
        {
            // Stabilizing bricks under drum base (overall <= 0.8 m across)
            for (int i = 0; i < 3; i++)
            {
                float a = i * Mathf.PI * 2f / 3f + 0.4f;
                k.Box(_brick, new Vector3(Mathf.Cos(a) * 0.28f, 0.035f, Mathf.Sin(a) * 0.28f), new Vector3(0.20f, 0.07f, 0.12f), 0.015f, Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f));
            }

            // Open-top hollow oil drum with rolling ribs
            k.Hollow(_rust, new Vector3(0f, 0.06f, 0f), new Vector3(0f, 0.94f, 0f), 0.34f, 0.305f, 18);
            k.Cyl(_dark, new Vector3(0f, 0.05f, 0f), new Vector3(0f, 0.12f, 0f), 0.325f, -1f, 14, 0.01f);
            foreach (float y in new[] { 0.08f, 0.36f, 0.66f, 0.93f })
                k.Ring(_rustPaint, new Vector3(0f, y, 0f), Vector3.up, 0.346f, 0.020f, 18);

            // Punched draft holes (lower glowing with embers, upper dark)
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI * 2f / 6f + 0.2f;
                Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                k.Cyl(_black, dir * 0.332f + Vector3.up * 0.24f, dir * 0.346f + Vector3.up * 0.24f, 0.055f, -1f, 8, 0.005f);
                k.Cyl(i % 2 == 0 ? _bulb : _tail, dir * 0.338f + Vector3.up * 0.24f, dir * 0.354f + Vector3.up * 0.24f, 0.036f, -1f, 8, 0.004f);
            }
            for (int i = 0; i < 5; i++)
            {
                float a = i * Mathf.PI * 2f / 5f + 0.55f;
                Vector3 dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                k.Cyl(_void, dir * 0.334f + Vector3.up * 0.52f, dir * 0.350f + Vector3.up * 0.52f, 0.044f, -1f, 8, 0.004f);
            }

            // Ash bed, glowing embers and charred scrap wood inside
            k.Cyl(_black, new Vector3(0f, 0.48f, 0f), new Vector3(0f, 0.64f, 0f), 0.295f, -1f, 12, 0.015f);
            for (int i = 0; i < 8; i++)
            {
                float a = i * 0.85f;
                float r = i < 2 ? 0.06f : V(i * 3 + 1, 0.11f, 0.21f);
                float s = V(i * 3 + 2, 0.10f, 0.17f);
                k.Ball(i % 2 == 0 ? _bulb : _tail, new Vector3(Mathf.Cos(a) * r, 0.67f + (i < 3 ? 0.06f : 0f), Mathf.Sin(a) * r), new Vector3(s, s * 0.78f, s), 6);
            }
            k.Box(_black, new Vector3(-0.07f, 0.88f, 0.05f), new Vector3(0.08f, 0.52f, 0.04f), 0.01f, Quaternion.Euler(16f, 20f, 18f));
            k.Box(_woodDark, new Vector3(0.08f, 0.90f, -0.04f), new Vector3(0.07f, 0.56f, 0.04f), 0.01f, Quaternion.Euler(-14f, -25f, -20f));
            k.Cyl(_woodDark, new Vector3(-0.10f, 0.66f, -0.08f), new Vector3(0.14f, 1.06f, 0.09f), 0.032f, 0.024f, 6, 0.006f);
        }

        private static void SupplyPile(PropKit k)
        {
            // Wooden pallet base inside 2.2 x 1.6 m footprint
            for (int i = -1; i <= 1; i++)
                k.Box(_woodDark, new Vector3(0f, 0.04f, i * 0.56f), new Vector3(2.04f, 0.08f, 0.10f), 0.012f);
            for (int i = 0; i < 5; i++)
                k.Box(_woodLight, new Vector3(0f, 0.10f, -0.58f + i * 0.29f), new Vector3(2.08f, 0.04f, 0.23f), 0.008f);

            // Ammunition boxes
            k.Box(_olive, new Vector3(-0.44f, 0.39f, 0.22f), new Vector3(0.92f, 0.54f, 0.56f), 0.025f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, new Vector3(-0.44f + s * 0.32f, 0.39f, 0.22f), new Vector3(0.08f, 0.56f, 0.60f), 0.012f);
                k.Box(_steel, new Vector3(-0.44f + s * 0.20f, 0.52f, -0.07f), new Vector3(0.07f, 0.12f, 0.03f), 0.008f);
            }
            k.Box(_amber, new Vector3(-0.44f, 0.40f, -0.07f), new Vector3(0.32f, 0.12f, 0.02f), 0f);

            Quaternion box2Rot = Quaternion.Euler(0f, 8f, 0f);
            k.Box(_olive, new Vector3(-0.50f, 0.82f, 0.22f), new Vector3(0.62f, 0.32f, 0.42f), 0.02f, box2Rot);
            k.Box(_dark, new Vector3(-0.50f, 0.985f, 0.22f), new Vector3(0.24f, 0.03f, 0.06f), 0.008f, box2Rot);

            Quaternion tinRot = Quaternion.Euler(0f, -14f, 0f);
            k.Box(_olive, new Vector3(-0.08f, 0.25f, -0.36f), new Vector3(0.40f, 0.26f, 0.22f), 0.018f, tinRot);
            k.Box(_amber, new Vector3(-0.08f, 0.25f, -0.36f) + tinRot * new Vector3(0f, 0f, -0.116f), new Vector3(0.20f, 0.08f, 0.012f), 0f, tinRot);

            // Burlap sacks on the right
            k.Box(_sack, new Vector3(0.54f, 0.26f, 0.24f), new Vector3(0.76f, 0.28f, 0.52f), 0.10f, Quaternion.Euler(0f, -6f, 0f));
            k.Box(_fabricCream, new Vector3(0.48f, 0.53f, 0.20f), new Vector3(0.68f, 0.26f, 0.48f), 0.10f, Quaternion.Euler(0f, 11f, -3f));
            k.Box(_sack, new Vector3(0.70f, 0.40f, -0.26f), new Vector3(0.42f, 0.56f, 0.34f), 0.11f, Quaternion.Euler(10f, -15f, 5f));
            k.Cyl(_sack, new Vector3(0.68f, 0.64f, -0.22f), new Vector3(0.66f, 0.76f, -0.20f), 0.10f, 0.13f, 8, 0.015f);
            k.Ring(_dark, new Vector3(0.68f, 0.67f, -0.22f), Vector3.up, 0.095f, 0.016f, 12);

            // Two jerry cans in front-left
            JerryCan(k, new Vector3(-0.78f, 0.12f, -0.34f), _red, Quaternion.Euler(0f, 16f, 0f));
            JerryCan(k, new Vector3(-0.46f, 0.12f, -0.44f), _olive, Quaternion.Euler(0f, -8f, 0f));

            // Car battery in front-right
            Vector3 bp = new Vector3(0.28f, 0.12f, -0.42f);
            Quaternion br = Quaternion.Euler(0f, 18f, 0f);
            k.Box(_black, bp + br * new Vector3(0f, 0.13f, 0f), new Vector3(0.38f, 0.26f, 0.24f), 0.022f, br);
            k.Box(_dark, bp + br * new Vector3(0f, 0.265f, 0f), new Vector3(0.36f, 0.025f, 0.22f), 0.008f, br);
            k.Cyl(_red, bp + br * new Vector3(-0.11f, 0.27f, -0.04f), bp + br * new Vector3(-0.11f, 0.31f, -0.04f), 0.028f, -1f, 8, 0.005f);
            k.Cyl(_brass, bp + br * new Vector3(-0.11f, 0.30f, -0.04f), bp + br * new Vector3(-0.11f, 0.34f, -0.04f), 0.016f, -1f, 8, 0.004f);
            k.Cyl(_steel, bp + br * new Vector3(0.11f, 0.27f, -0.04f), bp + br * new Vector3(0.11f, 0.34f, -0.04f), 0.018f, -1f, 8, 0.004f);
            k.Box(_hazard, bp + br * new Vector3(0f, 0.14f, -0.126f), new Vector3(0.24f, 0.10f, 0.012f), 0f, br);

            // Tarpaulin draped half over the back-left side
            Quaternion tarpRot = Quaternion.Euler(5f, 6f, -4f);
            k.Box(_fabricBlue, new Vector3(-0.36f, 1.01f, 0.22f), new Vector3(1.12f, 0.055f, 0.72f), 0.025f, tarpRot);
            k.Box(_fabricBlue, new Vector3(-0.36f, 0.56f, 0.62f), new Vector3(1.10f, 0.86f, 0.05f), 0.02f, Quaternion.Euler(-8f, 6f, 0f));
            k.Box(_fabricBlue, new Vector3(-0.96f, 0.58f, 0.20f), new Vector3(0.05f, 0.84f, 0.70f), 0.02f, Quaternion.Euler(0f, 6f, 9f));
            k.Box(_fabricBlue, new Vector3(-0.42f, 0.82f, -0.12f), new Vector3(0.96f, 0.36f, 0.05f), 0.02f, Quaternion.Euler(-30f, 6f, -3f));
            k.Ball(_wall, new Vector3(-0.16f, 1.07f, 0.30f), new Vector3(0.22f, 0.14f, 0.18f), 7);
            k.Cyl(_sack, new Vector3(-0.92f, 0.96f, -0.12f), new Vector3(-0.96f, 0.14f, -0.58f), 0.011f, -1f, 5, 0.003f);
        }

        private static void WashingLine(PropKit k, float length)
        {
            float px = Mathf.Max(0.4f, length * 0.5f - 0.08f);
            Vector3[] tops = new Vector3[2];
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                Vector3 bot = new Vector3(s * px, 0f, 0f);
                Vector3 top = new Vector3(s * px + V(i * 4 + 1, -0.04f, 0.04f), 1.98f, V(i * 4 + 2, -0.04f, 0.04f));
                tops[i] = Vector3.Lerp(bot, top, 0.94f);
                k.Cyl(_woodDark, bot, top, 0.056f, 0.044f, 8, 0.012f);
                k.Cyl(_woodLight, new Vector3(s * (px - 0.24f), 0f, 0.14f), Vector3.Lerp(bot, top, 0.36f), 0.028f, -1f, 6, 0.008f);
                k.Ball(_wall, new Vector3(s * px, 0.06f, -0.06f), new Vector3(0.22f, 0.14f, 0.20f), 6);
            }

            // Sagging line along X
            float sag = Mathf.Clamp(length * 0.07f, 0.18f, 0.36f);
            Vector3 OnLine(float t) => Vector3.Lerp(tops[0], tops[1], t) + Vector3.down * (Mathf.Sin(t * Mathf.PI) * sag);
            const int segs = 10;
            Vector3 prev = tops[0];
            for (int i = 1; i <= segs; i++)
            {
                Vector3 cur = OnLine(i / (float)segs);
                k.Cyl(_sack, prev, cur, 0.011f, -1f, 5, 0.003f);
                prev = cur;
            }

            // Hanging cloths and dried fish
            Material[] clothMats = { _fabricCream, _fabricRust, _fabricBlue, _fabricSage, _fabricGrey, _red };
            int count = Mathf.Clamp(Mathf.RoundToInt(length / 0.56f), 3, 10);
            for (int i = 0; i < count; i++)
            {
                float t = Mathf.Lerp(0.12f, 0.88f, count == 1 ? 0.5f : i / (float)(count - 1));
                Vector3 p = OnLine(t);
                float wind = V(i * 5 + 1, 6f, 15f);
                if (i % 3 == 1)
                {
                    // Pair of dried fish hanging by their tails
                    for (int f = -1; f <= 1; f += 2)
                    {
                        float fx = p.x + f * 0.10f;
                        float fy = p.y - 0.20f - (f > 0 ? 0.06f : 0f);
                        Material fm = f < 0 ? _steel : _card;
                        k.Cyl(_sack, new Vector3(fx, p.y, p.z), new Vector3(fx, fy + 0.15f, p.z - 0.02f), 0.008f, -1f, 5, 0.002f);
                        k.Box(fm, new Vector3(fx, fy + 0.14f, p.z - 0.02f), new Vector3(0.11f, 0.09f, 0.018f), 0.006f, Quaternion.Euler(wind, 0f, 45f));
                        k.Ball(fm, new Vector3(fx, fy - 0.03f, p.z - 0.03f), new Vector3(0.11f, 0.34f, 0.055f), 7);
                        k.Ball(_black, new Vector3(fx + f * 0.02f, fy - 0.13f, p.z - 0.058f), Vector3.one * 0.026f, 5);
                    }
                }
                else
                {
                    Material cm = clothMats[i % clothMats.Length];
                    float cw = V(i * 5 + 2, 0.34f, 0.52f), ch = V(i * 5 + 3, 0.44f, 0.66f);
                    Quaternion cr = Quaternion.Euler(wind, V(i * 5 + 4, -8f, 8f), V(i * 5 + 5, -4f, 4f));
                    k.Box(cm, p + cr * new Vector3(0f, -ch * 0.5f, 0f), new Vector3(cw, ch, 0.026f), 0.012f, cr);
                    if (i % 2 == 0) // shirt sleeves
                    {
                        for (int s = -1; s <= 1; s += 2)
                            k.Box(cm, p + cr * new Vector3(s * (cw * 0.5f + 0.08f), -0.14f, 0f), new Vector3(0.20f, 0.15f, 0.024f), 0.01f, cr * Quaternion.Euler(0f, 0f, s * -28f));
                    }
                    for (int s = -1; s <= 1; s += 2)
                        k.Box(_woodLight, p + new Vector3(s * (cw * 0.36f), 0.02f, 0f), new Vector3(0.028f, 0.08f, 0.032f), 0.006f);
                }
            }
        }

        // ------------------------------------------------------------------ ranger post

        private static void RangerHut(PropKit k)
        {
            // Plank floor (<= 0.04 m high), middle of the floor stays clear
            k.Box(_woodDark, new Vector3(0f, 0.005f, -0.05f), new Vector3(7.60f, 0.010f, 5.66f), 0f);
            for (int i = 0; i < 12; i++)
                k.Box(i % 4 == 1 ? _woodLight : _woodFloor, new Vector3(0f, 0.023f, -2.64f + i * 0.47f), new Vector3(7.56f, 0.030f, 0.435f), 0.008f);

            // Foundation stone plinth and timber wall cores (north z=+3, west x=-4, east x=+4 z=0..3)
            k.Box(_wall, new Vector3(0f, 0.12f, 3.0f), new Vector3(8.38f, 0.24f, 0.39f), 0.02f);
            k.Box(_wall, new Vector3(-4.0f, 0.12f, 0f), new Vector3(0.39f, 0.24f, 6.00f), 0.02f);
            k.Box(_wall, new Vector3(4.0f, 0.12f, 1.5f), new Vector3(0.39f, 0.24f, 3.00f), 0.02f);

            k.Box(_woodDark, new Vector3(0f, 1.38f, 3.0f), new Vector3(8.00f, 2.40f, 0.24f), 0.02f);
            k.Box(_woodDark, new Vector3(-4.0f, 1.38f, 0f), new Vector3(0.24f, 2.40f, 5.96f), 0.02f);
            k.Box(_woodDark, new Vector3(4.0f, 1.38f, 1.5f), new Vector3(0.24f, 2.40f, 2.96f), 0.02f);

            // Horizontal plank courses along the three walls
            for (int c = 0; c < 7; c++)
            {
                float y = 0.40f + c * 0.32f;
                Material pm = c % 2 == 0 ? _woodLight : _woodDark;
                k.Box(pm, new Vector3(0f, y, 3.0f), new Vector3(7.96f, 0.295f, 0.36f), 0.016f);
                k.Box(pm, new Vector3(-4.0f, y, 0f), new Vector3(0.36f, 0.295f, 5.92f), 0.016f);
                k.Box(pm, new Vector3(4.0f, y, 1.5f), new Vector3(0.36f, 0.295f, 2.92f), 0.016f);
            }

            // Corner and mid-wall timber posts
            Vector2[] posts = { new Vector2(-4f, -2.85f), new Vector2(-4f, 0f), new Vector2(-4f, 3f), new Vector2(0f, 3f), new Vector2(4f, 3f), new Vector2(4f, 0.15f) };
            foreach (Vector2 p in posts)
                k.Box(_woodDark, new Vector3(p.x, 1.31f, p.y), new Vector3(0.40f, 2.62f, 0.40f), 0.025f);

            // Warm shuttered window on the north wall above the desk
            k.Box(_woodDark, new Vector3(1.55f, 1.62f, 2.81f), new Vector3(1.24f, 0.92f, 0.10f), 0.015f);
            k.Picture(_winWarm, new Vector3(1.55f, 1.62f, 2.752f), 1.06f, 0.74f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_green, new Vector3(1.55f + s * 0.76f, 1.62f, 2.76f), new Vector3(0.28f, 0.84f, 0.05f), 0.012f, Quaternion.Euler(0f, s * -16f, 0f));

            // Visible rafters (z = -1.0 to 3.5) and patched tin roof ONLY over z = 0.9 to 3.5
            float rAng = 2.5f;
            Quaternion roofRot = Quaternion.Euler(rAng, 0f, 0f);
            for (int i = 0; i < 7; i++)
                k.Box(_woodDark, new Vector3(-3.90f + i * 1.30f, 2.74f, 1.25f), new Vector3(0.11f, 0.13f, 4.52f), 0.015f, roofRot);
            k.Box(_woodDark, new Vector3(4.0f, 2.26f, -0.35f), new Vector3(0.12f, 0.12f, 1.08f), 0.015f, Quaternion.Euler(-38f, 0f, 0f));
            foreach (float pz in new[] { -0.82f, 1.05f, 3.18f })
                k.Box(_woodLight, new Vector3(0f, 2.83f + (3.0f - pz) * 0.043f, pz), new Vector3(8.30f, 0.07f, 0.10f), 0.012f, roofRot);

            Material[] roofMats = { _teal, _steel, _teal, _rust, _teal, _steel, _rustPaint, _teal, _dark, _steel, _teal };
            for (int i = 0; i < 11; i++)
            {
                float x = -4.00f + i * 0.80f;
                float y = 2.91f + (i % 2) * 0.018f;
                k.Box(roofMats[i], new Vector3(x, y, 2.20f), new Vector3(0.84f, 0.030f, 2.60f), 0.010f, roofRot);
            }
            k.Box(_rust, new Vector3(-1.80f, 2.955f, 1.85f), new Vector3(0.95f, 0.022f, 0.78f), 0.008f, roofRot * Quaternion.Euler(0f, 6f, 0f));
            k.Box(_cream, new Vector3(2.25f, 2.955f, 2.45f), new Vector3(0.82f, 0.022f, 0.66f), 0.008f, roofRot * Quaternion.Euler(0f, -8f, 0f));
            k.Picture(_rustStain, new Vector3(0.4f, 2.97f, 2.15f), 2.0f, 1.8f, roofRot * Quaternion.Euler(90f, 14f, 0f));
            k.Picture(_leaves, new Vector3(-2.4f, 2.975f, 2.35f), 1.6f, 1.4f, roofRot * Quaternion.Euler(90f, -28f, 0f));

            // Desk with radio, papers, warm lamp and ranger pith hat (north wall, right)
            Vector3 dp = new Vector3(1.45f, 0.04f, 2.28f);
            k.Box(_woodLight, dp + new Vector3(0f, 0.78f, 0f), new Vector3(1.88f, 0.08f, 0.86f), 0.02f);
            k.Box(_woodDark, dp + new Vector3(0.56f, 0.37f, 0f), new Vector3(0.62f, 0.74f, 0.76f), 0.02f);
            for (int i = 0; i < 2; i++)
                k.Box(_brass, dp + new Vector3(0.56f, 0.24f + i * 0.30f, -0.39f), new Vector3(0.18f, 0.035f, 0.03f), 0.008f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_woodDark, dp + new Vector3(-0.84f, 0.37f, s * 0.34f), new Vector3(0.09f, 0.74f, 0.09f), 0.015f);
            // Stool
            k.Cyl(_woodLight, new Vector3(1.10f, 0.44f, 1.62f), new Vector3(1.10f, 0.49f, 1.62f), 0.21f, -1f, 10, 0.015f);
            for (int i = 0; i < 3; i++)
            {
                float a = i * Mathf.PI * 2f / 3f;
                k.Cyl(_woodDark, new Vector3(1.10f + Mathf.Cos(a) * 0.16f, 0.04f, 1.62f + Mathf.Sin(a) * 0.16f), new Vector3(1.10f + Mathf.Cos(a) * 0.10f, 0.45f, 1.62f + Mathf.Sin(a) * 0.10f), 0.024f, -1f, 6, 0.006f);
            }
            // Radio
            Vector3 rp = dp + new Vector3(0.46f, 0.96f, 0.12f);
            k.Box(_olive, rp, new Vector3(0.48f, 0.28f, 0.26f), 0.025f, Quaternion.Euler(0f, -10f, 0f));
            k.Picture(_screen, rp + new Vector3(-0.08f, 0.03f, -0.14f), 0.20f, 0.11f, Quaternion.Euler(0f, -10f, 0f));
            for (int i = 0; i < 2; i++)
                k.Cyl(_brass, rp + new Vector3(0.10f + i * 0.08f, -0.04f, -0.11f), rp + new Vector3(0.10f + i * 0.08f, -0.04f, -0.16f), 0.022f, -1f, 8, 0.004f);
            k.Cyl(_steel, rp + new Vector3(0.18f, 0.14f, 0.06f), rp + new Vector3(0.24f, 0.92f, 0.08f), 0.010f, 0.006f, 5, 0.002f);
            k.Cyl(_black, rp + new Vector3(-0.14f, 0.17f, 0.02f), rp + new Vector3(0.08f, 0.17f, -0.02f), 0.026f, -1f, 7, 0.006f);
            // Papers, desk lamp and ranger pith hat
            k.Box(_paper, dp + new Vector3(-0.16f, 0.83f, -0.08f), new Vector3(0.36f, 0.015f, 0.28f), 0f, Quaternion.Euler(0f, 12f, 0f));
            k.Cyl(_dark, dp + new Vector3(-0.50f, 0.82f, 0.24f), dp + new Vector3(-0.50f, 1.18f, 0.24f), 0.022f, -1f, 6, 0.005f);
            k.Cyl(_green, dp + new Vector3(-0.50f, 1.12f, 0.24f), dp + new Vector3(-0.50f, 1.24f, 0.24f), 0.15f, 0.07f, 10, 0.008f);
            k.Ball(_bulb, dp + new Vector3(-0.50f, 1.11f, 0.24f), Vector3.one * 0.10f, 7);
            Vector3 hp = dp + new Vector3(-0.62f, 0.84f, -0.14f);
            k.Cyl(_olive, hp, hp + Vector3.up * 0.03f, 0.21f, 0.19f, 12, 0.008f);
            k.Ball(_olive, hp + Vector3.up * 0.08f, new Vector3(0.28f, 0.22f, 0.30f), 10);
            k.Cyl(_woodDark, hp + Vector3.up * 0.03f, hp + Vector3.up * 0.06f, 0.148f, -1f, 12, 0.004f);

            // Map board with _posters on the north wall (left-center)
            k.Box(_woodDark, new Vector3(-0.55f, 1.60f, 2.79f), new Vector3(1.76f, 1.18f, 0.05f), 0.015f);
            k.Box(_card, new Vector3(-0.55f, 1.60f, 2.76f), new Vector3(1.62f, 1.04f, 0.016f), 0f);
            k.Picture(_posters[0], new Vector3(-0.92f, 1.61f, 2.744f), 0.66f, 0.92f, Quaternion.Euler(0f, 0f, 2f));
            k.Picture(_posters[1], new Vector3(-0.16f, 1.59f, 2.742f), 0.66f, 0.92f, Quaternion.Euler(0f, 0f, -3f));
            foreach (float tx in new[] { -1.16f, -0.68f, -0.40f, 0.08f })
                k.Ball(_red, new Vector3(tx, 2.02f, 2.735f), Vector3.one * 0.045f, 5);

            // Bunk bed against the west wall
            Vector3 bk = new Vector3(-3.16f, 0.04f, 0.56f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                    k.Box(_woodDark, bk + new Vector3(a * 0.54f, 0.88f, b * 1.06f), new Vector3(0.09f, 1.76f, 0.09f), 0.015f);
            foreach (float by in new[] { 0.32f, 1.30f })
                k.Box(_woodDark, bk + new Vector3(0f, by, 0f), new Vector3(1.14f, 0.12f, 2.18f), 0.02f);
            k.Box(_fabricCream, bk + new Vector3(0f, 0.45f, 0f), new Vector3(1.02f, 0.16f, 2.04f), 0.05f);
            k.Box(_fabricSage, bk + new Vector3(0.02f, 0.54f, -0.26f), new Vector3(1.06f, 0.12f, 1.34f), 0.045f);
            k.Box(_fabricCream, bk + new Vector3(0f, 0.59f, 0.72f), new Vector3(0.68f, 0.15f, 0.36f), 0.05f, Quaternion.Euler(-8f, 5f, 0f));
            k.Box(_fabricCream, bk + new Vector3(0f, 1.42f, 0f), new Vector3(1.00f, 0.14f, 2.00f), 0.045f);
            k.Cyl(_fabricRust, bk + new Vector3(-0.36f, 1.59f, 0.58f), bk + new Vector3(0.36f, 1.59f, 0.52f), 0.13f, -1f, 10, 0.025f);
            k.Box(_fabricBlue, bk + new Vector3(0f, 1.54f, -0.38f), new Vector3(0.86f, 0.14f, 0.62f), 0.045f, Quaternion.Euler(0f, -6f, 0f));
            for (int r = 0; r < 4; r++)
                k.Box(_woodLight, bk + new Vector3(0.56f, 0.32f + r * 0.34f, -0.58f), new Vector3(0.05f, 0.05f, 0.42f), 0.01f);

            // Shelf with files against the east wall
            Vector3 sf = new Vector3(3.38f, 0.04f, 1.45f);
            k.Box(_woodDark, sf + new Vector3(0.30f, 1.04f, 0f), new Vector3(0.06f, 2.08f, 1.64f), 0.015f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_woodDark, sf + new Vector3(0f, 1.04f, s * 0.79f), new Vector3(0.62f, 2.08f, 0.07f), 0.015f);
            Material[] fileMats = { _paper, _card, _red, _teal, _amber, _olive, _cream };
            for (int l = 0; l < 4; l++)
            {
                float ly = 0.34f + l * 0.50f;
                k.Box(_woodLight, sf + new Vector3(0f, ly, 0f), new Vector3(0.60f, 0.05f, 1.56f), 0.012f);
                for (int i = 0; i < 5; i++)
                {
                    if ((l + i) % 4 == 3) continue;
                    float fz = -0.58f + i * 0.28f;
                    float fh = V(l * 7 + i + 1, 0.24f, 0.36f);
                    k.Box(fileMats[(l * 3 + i) % fileMats.Length], sf + new Vector3(-0.04f, ly + 0.025f + fh * 0.5f, fz), new Vector3(0.34f, fh, 0.14f), 0.012f, Quaternion.Euler(V(l * 7 + i + 2, -6f, 6f), 0f, 0f));
                }
            }

            // Pair of muddy ranger boots on the floor near the west wall
            for (int s = 0; s < 2; s++)
            {
                Vector3 bt = new Vector3(-3.30f + s * 0.26f, 0.04f, -1.48f - s * 0.08f);
                Quaternion br = Quaternion.Euler(0f, s == 0 ? 18f : -12f, 0f);
                k.Box(_rubber, bt + br * new Vector3(0f, 0.055f, -0.05f), new Vector3(0.13f, 0.11f, 0.28f), 0.035f, br);
                k.Cyl(_rubber, bt + new Vector3(0f, 0.06f, 0.02f), bt + new Vector3(0f, 0.36f, 0.02f), 0.066f, 0.072f, 8, 0.012f);
                k.Cyl(_earth, bt + new Vector3(0f, 0.01f, 0.02f), bt + new Vector3(0f, 0.06f, 0.02f), 0.074f, -1f, 8, 0.008f);
            }
        }

        private static void WarnSign(PropKit k, int kind)
        {
            // Post 1.9 m high with base stones
            k.Cyl(_woodDark, Vector3.zero, new Vector3(0f, 1.88f, 0f), 0.064f, 0.056f, 8, 0.014f);
            for (int i = 0; i < 3; i++)
            {
                float a = i * 2.1f + 0.4f;
                k.Ball(_wall, new Vector3(Mathf.Cos(a) * 0.13f, 0.05f, Mathf.Sin(a) * 0.13f), new Vector3(0.18f, 0.11f, 0.16f), 6);
            }

            Quaternion tilt = Quaternion.Euler(26f, 0f, 0f);
            if (kind == 0)
            {
                // Paw arrow board + hazard board
                Vector3 c0 = new Vector3(0.06f, 1.54f, -0.09f);
                k.Box(_woodLight, c0, new Vector3(1.10f, 0.44f, 0.06f), 0.016f, tilt);
                k.Box(_woodLight, c0 + tilt * new Vector3(0.55f, 0f, 0f), new Vector3(0.30f, 0.30f, 0.052f), 0.012f, tilt * Quaternion.Euler(0f, 0f, 45f));
                k.Picture(_stencilPaw, c0 + tilt * new Vector3(-0.14f, 0f, -0.038f), 0.36f, 0.36f, tilt);
                for (int i = 0; i < 2; i++)
                    k.Box(_amber, c0 + tilt * new Vector3(0.24f + i * 0.18f, 0f, -0.036f), new Vector3(0.12f, 0.12f, 0.014f), 0.004f, tilt * Quaternion.Euler(0f, 0f, 45f));

                Vector3 c1 = new Vector3(-0.06f, 1.02f, -0.09f);
                Quaternion t1 = tilt * Quaternion.Euler(0f, 0f, -4f);
                k.Box(_woodDark, c1, new Vector3(0.94f, 0.26f, 0.055f), 0.015f, t1);
                k.Box(_hazard, c1 + t1 * new Vector3(0f, 0f, -0.034f), new Vector3(0.84f, 0.16f, 0.012f), 0f, t1);
            }
            else if (kind == 1)
            {
                // Skull in _cream on _red + lower hazard plank
                Vector3 c0 = new Vector3(0f, 1.48f, -0.10f);
                k.Box(_woodDark, c0 + tilt * new Vector3(0f, 0f, 0.02f), new Vector3(0.94f, 0.78f, 0.05f), 0.018f, tilt);
                k.Box(_red, c0, new Vector3(0.86f, 0.70f, 0.055f), 0.018f, tilt);

                for (int s = -1; s <= 1; s += 2)
                {
                    Quaternion boneR = tilt * Quaternion.Euler(0f, 0f, s * 28f);
                    k.Box(_cream, c0 + tilt * new Vector3(0f, -0.02f, -0.038f), new Vector3(0.64f, 0.055f, 0.022f), 0.008f, boneR);
                    for (int e = -1; e <= 1; e += 2)
                        k.Ball(_cream, c0 + boneR * new Vector3(e * 0.31f, 0f, -0.042f), Vector3.one * 0.075f, 6);
                }
                k.Ball(_cream, c0 + tilt * new Vector3(0f, 0.08f, -0.048f), new Vector3(0.34f, 0.30f, 0.12f), 9);
                k.Box(_cream, c0 + tilt * new Vector3(0f, -0.12f, -0.046f), new Vector3(0.20f, 0.14f, 0.05f), 0.016f, tilt);
                for (int s = -1; s <= 1; s += 2)
                {
                    k.Ball(_cream, c0 + tilt * new Vector3(s * 0.12f, -0.03f, -0.044f), new Vector3(0.13f, 0.11f, 0.09f), 7);
                    k.Ball(_black, c0 + tilt * new Vector3(s * 0.072f, 0.07f, -0.100f), new Vector3(0.085f, 0.085f, 0.045f), 7);
                }
                k.Box(_black, c0 + tilt * new Vector3(0f, -0.025f, -0.092f), new Vector3(0.042f, 0.058f, 0.024f), 0.006f, tilt);
                for (int i = -1; i <= 1; i++)
                    k.Box(_black, c0 + tilt * new Vector3(i * 0.05f, -0.15f, -0.078f), new Vector3(0.018f, 0.065f, 0.016f), 0f, tilt);

                Vector3 c1 = new Vector3(0f, 0.88f, -0.10f);
                k.Box(_woodDark, c1, new Vector3(0.90f, 0.24f, 0.055f), 0.015f, tilt);
                k.Box(_hazard, c1 + tilt * new Vector3(0f, 0f, -0.034f), new Vector3(0.80f, 0.15f, 0.012f), 0f, tilt);
            }
            else
            {
                // Poster board + lower notice slat
                Vector3 c0 = new Vector3(0f, 1.36f, -0.10f);
                k.Box(_woodDark, c0, new Vector3(0.88f, 1.06f, 0.06f), 0.018f, tilt);
                k.Picture(_posters[2], c0 + tilt * new Vector3(0f, 0f, -0.038f), 0.72f, 0.96f, tilt);
                for (int s = -1; s <= 1; s += 2)
                    k.Box(_paper, c0 + tilt * new Vector3(s * 0.30f, 0.44f, -0.042f), new Vector3(0.14f, 0.045f, 0.010f), 0f, tilt * Quaternion.Euler(0f, 0f, s * -35f));

                Vector3 c1 = new Vector3(0.08f, 0.66f, -0.10f);
                Quaternion t1 = tilt * Quaternion.Euler(0f, 0f, 4f);
                k.Box(_woodLight, c1, new Vector3(0.94f, 0.24f, 0.055f), 0.015f, t1);
                k.Box(_red, c1 + t1 * new Vector3(-0.30f, 0f, -0.034f), new Vector3(0.18f, 0.15f, 0.012f), 0f, t1);
                k.Box(_paper, c1 + t1 * new Vector3(0.12f, 0f, -0.034f), new Vector3(0.52f, 0.13f, 0.012f), 0f, t1);
            }
        }
    }
}
#endif
