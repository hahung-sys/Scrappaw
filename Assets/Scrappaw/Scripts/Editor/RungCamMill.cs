#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ sawmill

        private static void Log(PropKit k, Vector3 a, Vector3 b, float r0, float r1)
        {
            Vector3 d = (b - a).normalized;
            k.Cyl(_woodDark, a, b, r0, r1, 12, 0.02f);
            k.Cyl(_woodLight, a - d * 0.012f, a + d * 0.004f, r0 * 0.84f, -1f, 12, 0.004f);
            k.Cyl(_woodDark, a - d * 0.019f, a - d * 0.01f, r0 * 0.54f, -1f, 10, 0f);
            k.Cyl(_woodLight, a - d * 0.026f, a - d * 0.017f, r0 * 0.32f, -1f, 8, 0f);
            k.Cyl(_woodLight, b - d * 0.004f, b + d * 0.012f, r1 * 0.84f, -1f, 12, 0.004f);
            k.Cyl(_woodDark, b + d * 0.01f, b + d * 0.019f, r1 * 0.54f, -1f, 10, 0f);
            k.Cyl(_woodLight, b + d * 0.017f, b + d * 0.026f, r1 * 0.32f, -1f, 8, 0f);
        }

        private static void LogStack(PropKit k, float length, float width, float height)
        {
            float halfL = length * 0.5f, r = Mathf.Min(width * 0.105f, height / 5.55f), stepZ = r * 2.08f, stepY = r * 1.72f;
            int idx = 0;
            for (int row = 0; row < 3; row++)
            {
                int count = 4 - row;
                float y = r + row * stepY;
                for (int i = 0; i < count; i++)
                {
                    float z = (i - (count - 1) * 0.5f) * stepZ + V(idx * 5 + 1, -0.012f, 0.012f);
                    float x0 = -halfL + V(idx * 5 + 2, 0.04f, 0.32f);
                    float x1 = halfL - V(idx * 5 + 3, 0.04f, 0.32f);
                    float r0 = r * V(idx * 5 + 4, 0.92f, 1.01f);
                    float r1 = r0 * V(idx * 5 + 5, 0.94f, 1.02f);
                    Log(k, new Vector3(x0, y, z), new Vector3(x1, y, z), r0, r1);
                    idx++;
                }
            }
            float outerZ = 1.5f * stepZ + r;
            float wedgeZ = Mathf.Min(width * 0.5f - 0.07f, outerZ + 0.06f);
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = -1; i <= 1; i++)
                {
                    float x = i * length * 0.32f;
                    k.Box(i == 0 ? _woodLight : _woodDark, new Vector3(x, 0.08f, s * wedgeZ), new Vector3(0.24f, 0.14f, 0.16f), 0.015f, Quaternion.Euler(s * -30f, 0f, 0f));
                }
                for (int e = -1; e <= 1; e += 2)
                    k.Cyl(_woodDark, new Vector3(e * length * 0.34f, 0f, s * (wedgeZ + 0.02f)), new Vector3(e * length * 0.34f, 0.44f, s * (wedgeZ + 0.02f)), 0.035f, 0.028f, 7, 0.008f);
            }
            for (int i = 0; i < 10; i++)
            {
                float mx = V(100 + i * 3, -halfL * 0.72f, halfL * 0.72f);
                float mz = V(101 + i * 3, -stepZ * 0.85f, stepZ * 0.55f);
                float my = (i < 5 ? r * 2f + stepY * 2f : r * 2f + stepY) - 0.03f;
                k.Ball(i % 3 == 0 ? _leafWarm : _leaf, new Vector3(mx, Mathf.Min(height - 0.06f, my), mz), new Vector3(V(102 + i * 3, 0.24f, 0.44f), 0.12f, V(103 + i * 3, 0.18f, 0.32f)), 6);
            }
            k.Picture(_leaves, new Vector3(V(140, -0.8f, 0.8f), Mathf.Min(height - 0.02f, r * 2f + stepY * 2f + 0.01f), 0f), 1.4f, 0.7f, Quaternion.Euler(90f, 18f, 0f));
        }

        private static void SawTable(PropKit k)
        {
            // Steel frame and legs (4.0 x 1.8 m, tabletop at 1.1 m)
            foreach (float x in new[] { -1.82f, 0f, 1.82f })
                for (int s = -1; s <= 1; s += 2)
                {
                    k.Box(_dark, new Vector3(x, 0.51f, s * 0.76f), new Vector3(0.1f, 1.02f, 0.1f), 0.015f);
                    k.Box(_rust, new Vector3(x, 0.025f, s * 0.76f), new Vector3(0.18f, 0.05f, 0.18f), 0.015f);
                }
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_dark, new Vector3(0f, 0.96f, s * 0.76f), new Vector3(3.74f, 0.1f, 0.08f), 0.015f);
                k.Box(_rust, new Vector3(0f, 0.32f, s * 0.76f), new Vector3(3.64f, 0.07f, 0.07f), 0.015f);
            }
            foreach (float x in new[] { -1.82f, 0f, 1.82f })
            {
                k.Box(_dark, new Vector3(x, 0.96f, 0f), new Vector3(0.08f, 0.1f, 1.56f), 0.015f);
                k.Box(_rust, new Vector3(x, 0.32f, 0f), new Vector3(0.07f, 0.07f, 1.52f), 0.015f);
            }
            for (int s = -1; s <= 1; s += 2)
                k.Cyl(_rust, new Vector3(s * 1.82f, 0.34f, -0.76f), new Vector3(s * 1.1f, 0.95f, -0.76f), 0.028f, -1f, 6, 0.005f);

            // Plank tabletop with dark saw slot around x = -0.22..+1.02, z = 0
            float[] zs = { -0.73f, -0.49f, -0.25f, 0.25f, 0.49f, 0.73f };
            for (int i = 0; i < zs.Length; i++)
                k.Box(i % 2 == 0 ? _woodLight : _woodDark, new Vector3(0f, 1.06f, zs[i]), new Vector3(3.96f, 0.08f, 0.22f), 0.015f);
            k.Box(_woodLight, new Vector3(-1.1f, 1.06f, 0f), new Vector3(1.76f, 0.08f, 0.22f), 0.015f);
            k.Box(_woodDark, new Vector3(1.5f, 1.06f, 0f), new Vector3(0.96f, 0.08f, 0.22f), 0.015f);
            k.Box(_void, new Vector3(0.4f, 1.04f, 0f), new Vector3(1.22f, 0.04f, 0.12f), 0f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_steel, new Vector3(0.4f, 1.104f, s * 0.09f), new Vector3(1.26f, 0.014f, 0.05f), 0.005f);
            k.Box(_rust, new Vector3(0.1f, 1.16f, 0.56f), new Vector3(3.2f, 0.1f, 0.07f), 0.015f); // rip fence
            for (int s = -1; s <= 1; s += 2) k.Box(_dark, new Vector3(0.1f + s * 1.35f, 1.14f, 0.62f), new Vector3(0.14f, 0.12f, 0.16f), 0.015f);

            // Big toothed circular blade standing up to ~1.58 m
            var hub = new Vector3(0.4f, 0.98f, 0f);
            k.Cyl(_steel, hub + new Vector3(0f, 0f, -0.014f), hub + new Vector3(0f, 0f, 0.014f), 0.54f, -1f, 20, 0.004f);
            k.Cyl(_rust, hub + new Vector3(0f, 0f, -0.02f), hub + new Vector3(0f, 0f, 0.02f), 0.3f, -1f, 14, 0.003f);
            k.Cyl(_dark, hub + new Vector3(0f, 0f, -0.04f), hub + new Vector3(0f, 0f, 0.04f), 0.1f, -1f, 12, 0.008f);
            for (int i = 0; i < 20; i++)
            {
                float deg = i * 18f, rad = deg * Mathf.Deg2Rad;
                k.Box(i % 3 == 0 ? _rust : _steel, hub + new Vector3(Mathf.Cos(rad) * 0.55f, Mathf.Sin(rad) * 0.55f, 0f),
                    new Vector3(0.085f, 0.055f, 0.024f), 0.008f, Quaternion.Euler(0f, 0f, deg + 28f));
            }
            k.Cyl(_steel, new Vector3(0.4f, 0.96f, -0.6f), new Vector3(0.4f, 0.96f, 0.36f), 0.04f, -1f, 8, 0.005f); // arbor shaft
            k.Box(_amber, new Vector3(0.76f, 1.36f, 0.05f), new Vector3(0.48f, 0.06f, 0.06f), 0.015f, Quaternion.Euler(0f, 0f, -38f)); // partial guard arm

            // Motor, pulleys and belt
            k.Box(_dark, new Vector3(1.15f, 0.35f, -0.32f), new Vector3(0.76f, 0.06f, 0.52f), 0.015f);
            k.Cyl(_teal, new Vector3(1.15f, 0.54f, -0.46f), new Vector3(1.15f, 0.54f, -0.04f), 0.17f, -1f, 12, 0.02f);
            for (int i = 0; i < 4; i++) k.Ring(_dark, new Vector3(1.15f, 0.54f, -0.4f + i * 0.09f), Vector3.forward, 0.172f, 0.015f, 12);
            k.Cyl(_steel, new Vector3(1.15f, 0.54f, -0.6f), new Vector3(1.15f, 0.54f, -0.46f), 0.03f, -1f, 8, 0.005f);
            var pm = new Vector3(1.15f, 0.54f, -0.56f);
            var ps = new Vector3(0.4f, 0.96f, -0.56f);
            k.Cyl(_steel, pm - Vector3.forward * 0.03f, pm + Vector3.forward * 0.03f, 0.11f, -1f, 12, 0.008f);
            k.Cyl(_steel, ps - Vector3.forward * 0.03f, ps + Vector3.forward * 0.03f, 0.13f, -1f, 12, 0.008f);
            Vector3 bd = (ps - pm).normalized, bp = new Vector3(-bd.y, bd.x, 0f);
            k.Cyl(_rubber, pm + bp * 0.105f, ps + bp * 0.125f, 0.022f, -1f, 6, 0.004f);
            k.Cyl(_rubber, pm - bp * 0.105f, ps - bp * 0.125f, 0.022f, -1f, 6, 0.004f);

            // Half-cut log pushed into the blade + sawdust
            Log(k, new Vector3(-1.72f, 1.25f, 0f), new Vector3(-0.14f, 1.25f, 0f), 0.15f, 0.145f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodLight, new Vector3(0.12f, 1.24f, s * 0.075f), new Vector3(0.56f, 0.24f, 0.09f), 0.02f, Quaternion.Euler(0f, s * -5f, 0f));
                k.Box(_woodDark, new Vector3(0.12f, 1.24f, s * 0.125f), new Vector3(0.55f, 0.22f, 0.03f), 0.015f, Quaternion.Euler(0f, s * -5f, 0f));
            }
            k.Ball(_card, new Vector3(0.42f, 0.11f, 0.04f), new Vector3(1.1f, 0.26f, 0.85f), 8);
            k.Ball(_card, new Vector3(-0.15f, 1.12f, -0.22f), new Vector3(0.45f, 0.1f, 0.36f), 6);

            // Control box on south-left apron with glowing red lamp
            k.Box(_dark, new Vector3(-1.32f, 0.86f, -0.82f), new Vector3(0.38f, 0.44f, 0.16f), 0.025f);
            k.Box(_hazard, new Vector3(-1.32f, 0.7f, -0.908f), new Vector3(0.34f, 0.08f, 0.01f), 0f);
            k.Cyl(_green, new Vector3(-1.4f, 0.88f, -0.9f), new Vector3(-1.4f, 0.88f, -0.94f), 0.032f, -1f, 8, 0.005f);
            k.Cyl(_red, new Vector3(-1.24f, 0.88f, -0.9f), new Vector3(-1.24f, 0.88f, -0.94f), 0.032f, -1f, 8, 0.005f);
            k.Cyl(_dark, new Vector3(-1.32f, 1.08f, -0.82f), new Vector3(-1.32f, 1.14f, -0.82f), 0.045f, -1f, 8, 0.005f);
            k.Ball(_tail, new Vector3(-1.32f, 1.19f, -0.82f), new Vector3(0.11f, 0.12f, 0.11f), 8);
            k.Cyl(_black, new Vector3(-1.14f, 0.78f, -0.78f), new Vector3(0.98f, 0.56f, -0.34f), 0.02f, -1f, 6, 0.004f);
        }

        private static void SawdustHeap(PropKit k, float r)
        {
            float h = 0.35f * r;
            k.Ball(_card, new Vector3(0f, h * 0.42f, 0f), new Vector3(r * 1.52f, h * 1.14f, r * 1.46f), 10);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f + V(i * 4 + 1, -0.22f, 0.22f);
                float dist = r * V(i * 4 + 2, 0.34f, 0.46f);
                float sx = r * V(i * 4 + 3, 0.78f, 1.02f);
                float sy = h * V(i * 4 + 4, 0.65f, 0.92f);
                k.Ball(_card, new Vector3(Mathf.Cos(a) * dist, sy * 0.36f, Mathf.Sin(a) * dist), new Vector3(sx, sy, sx * 0.92f), 8);
            }
            // Partially buried planks
            float pLen = Mathf.Min(1.55f, r * 1.05f);
            k.Box(_woodLight, new Vector3(-r * 0.28f, h * 0.58f, -r * 0.16f), new Vector3(pLen, 0.055f, 0.22f), 0.015f, Quaternion.Euler(14f, 22f, -16f));
            k.Box(_woodDark, new Vector3(-r * 0.16f, h * 0.44f, r * 0.26f), new Vector3(pLen * 0.9f, 0.055f, 0.2f), 0.015f, Quaternion.Euler(-12f, -28f, 10f));
            k.Box(_woodLight, new Vector3(r * 0.34f, h * 0.36f, r * 0.18f), new Vector3(pLen * 0.78f, 0.05f, 0.18f), 0.015f, Quaternion.Euler(-16f, 54f, 14f));
            for (int i = 0; i < 4; i++)
                k.Box(i % 2 == 0 ? _woodDark : _woodLight, new Vector3(V(20 + i, -r * 0.5f, r * 0.5f), h * 0.35f, V(30 + i, -r * 0.5f, -r * 0.1f)),
                    new Vector3(0.22f, 0.06f, 0.11f), 0.012f, Quaternion.Euler(V(40 + i, -18f, 18f), V(50 + i, 0f, 180f), 0f));

            // Shovel jammed into the south-east slope
            var blade = new Vector3(r * 0.24f, h * 0.52f, -r * 0.24f);
            var tip = blade + new Vector3(0.32f, 0.78f, -0.18f);
            Vector3 dir = (tip - blade).normalized;
            Quaternion sRot = Quaternion.FromToRotation(Vector3.up, dir);
            k.Box(_steel, blade, new Vector3(0.24f, 0.3f, 0.035f), 0.012f, sRot);
            k.Box(_rust, blade + dir * 0.14f, new Vector3(0.08f, 0.12f, 0.055f), 0.012f, sRot);
            k.Cyl(_woodDark, blade + dir * 0.16f, tip, 0.024f, -1f, 8, 0.005f);
            k.Box(_dark, tip + dir * 0.05f, new Vector3(0.18f, 0.04f, 0.04f), 0.012f, sRot);
            for (int s = -1; s <= 1; s += 2)
                k.Cyl(_dark, tip - dir * 0.04f, tip + dir * 0.05f + sRot * Vector3.right * s * 0.075f, 0.014f, -1f, 6, 0.004f);
        }

        private static void PlankPile(PropKit k)
        {
            // Bottom skids (footprint 3.0 x 1.2 m, height 0.9 m)
            foreach (float x in new[] { -1.16f, 0f, 1.16f })
                k.Box(_woodDark, new Vector3(x, 0.045f, 0f), new Vector3(0.12f, 0.09f, 1.12f), 0.015f);

            int idx = 0;
            for (int layer = 0; layer < 7; layer++)
            {
                float py = 0.09f + layer * 0.106f + 0.032f;
                int n = layer == 6 ? 4 : 5;
                for (int i = 0; i < n; i++)
                {
                    float z = (i - (n - 1) * 0.5f) * 0.22f + V(idx * 3 + 1, -0.01f, 0.01f);
                    float len = V(idx * 3 + 2, 2.74f, 2.94f);
                    float xOff = V(idx * 3 + 3, -(1.48f - len * 0.5f), 1.48f - len * 0.5f);
                    Material m = (layer + i) % 5 == 0 ? _woodDark : (layer + i) % 7 == 2 ? _card : _woodLight;
                    float yaw = layer == 6 && i == 0 ? 4f : V(idx * 3 + 4, -0.7f, 0.7f);
                    k.Box(m, new Vector3(xOff, py, z), new Vector3(len, 0.064f, 0.195f), 0.012f, Quaternion.Euler(0f, yaw, 0f));
                    idx++;
                }
                if (layer < 6)
                {
                    float sy = 0.09f + layer * 0.106f + 0.085f;
                    foreach (float x in new[] { -1.14f, 0f, 1.14f })
                        k.Box(_woodDark, new Vector3(x, sy, 0f), new Vector3(0.065f, 0.042f, 1.1f), 0.01f);
                }
            }
            // Rusty iron strapping + bricks holding down top planks
            foreach (float x in new[] { -0.78f, 0.78f })
            {
                for (int s = -1; s <= 1; s += 2) k.Box(_rust, new Vector3(x, 0.44f, s * 0.56f), new Vector3(0.045f, 0.72f, 0.016f), 0f);
                k.Box(_rust, new Vector3(x, 0.802f, 0f), new Vector3(0.045f, 0.016f, 1.13f), 0f);
            }
            k.Box(_brick, new Vector3(-0.35f, 0.835f, -0.18f), new Vector3(0.26f, 0.09f, 0.14f), 0.015f, Quaternion.Euler(0f, 14f, 0f));
            k.Box(_brick, new Vector3(0.42f, 0.835f, 0.12f), new Vector3(0.26f, 0.09f, 0.14f), 0.015f, Quaternion.Euler(0f, -22f, 0f));
            k.Picture(_leaves, new Vector3(-0.7f, 0.802f, 0.12f), 0.9f, 0.7f, Quaternion.Euler(90f, 35f, 0f));
        }

        private static void MillRoof(PropKit k, float width, float back, float front, float open)
        {
            float span = Mathf.Max(0.5f, back - open);
            float rise = 0.76f;
            float pitchRad = Mathf.Atan2(rise, span), pitchDeg = pitchRad * Mathf.Rad2Deg, cosP = Mathf.Cos(pitchRad);
            Quaternion slope = Quaternion.Euler(-pitchDeg, 0f, 0f);
            Vector3 nrm = slope * Vector3.up;
            float topLen = span / cosP;
            float zMid = (back + open) * 0.5f;

            // 7 open-web roof trusses: underside at y = 3.30, top up to ~4.40 at z = back
            int trusses = 7;
            for (int t = 0; t < trusses; t++)
            {
                float tx = -width * 0.5f + 0.6f + t * (width - 1.2f) / (trusses - 1);
                k.Box(_woodDark, new Vector3(tx, 3.36f, zMid), new Vector3(0.16f, 0.12f, span), 0.02f);
                k.Box(_woodDark, new Vector3(tx, 3.44f + rise * 0.5f, zMid), new Vector3(0.16f, 0.1f, topLen), 0.02f, slope);
                float prevZ = open + span * 0.05f;
                for (int w = 1; w <= 4; w++)
                {
                    float frac = w * 0.235f;
                    float wz = open + span * frac;
                    float wyTop = 3.44f + rise * frac;
                    float ph = wyTop - 3.36f;
                    k.Box(_woodDark, new Vector3(tx, 3.36f + ph * 0.5f, wz), new Vector3(0.11f, ph, 0.11f), 0.015f);
                    k.Cyl(w % 2 == 0 ? _rust : _woodDark, new Vector3(tx, 3.36f, prevZ), new Vector3(tx, wyTop, wz), 0.042f, -1f, 6, 0.005f);
                    prevZ = wz;
                }
            }

            // Longitudinal purlins across both covered and bare zones
            for (int p = 0; p < 6; p++)
            {
                float frac = 0.06f + p * 0.18f;
                float pz = open + span * frac;
                Vector3 pc = new Vector3(0f, 3.44f + rise * frac, pz) + nrm * 0.085f;
                if (p == 1)
                {
                    k.Box(_rust, pc + new Vector3(-width * 0.27f, 0f, 0f), new Vector3(width * 0.44f, 0.08f, 0.1f), 0.015f, slope);
                    k.Box(_dark, pc + new Vector3(width * 0.24f, -0.03f, 0f), new Vector3(width * 0.48f, 0.08f, 0.1f), 0.015f, slope * Quaternion.Euler(0f, 0f, -1.2f));
                }
                else k.Box(p % 3 == 0 ? _rust : _dark, pc, new Vector3(width, 0.08f, 0.1f), 0.015f, slope);
            }
            k.Box(_rust, new Vector3(0f, 3.44f + rise, back) + nrm * 0.155f, new Vector3(width + 0.1f, 0.04f, 0.22f), 0.01f, slope); // ridge cap

            // Patched corrugated tin sheets from z = back to z = front, with a few holes
            float depth = Mathf.Max(0.2f, back - front);
            int sheets = Mathf.Max(6, Mathf.RoundToInt(width / 1.85f));
            float sw = width / sheets;
            for (int i = 0; i < sheets; i++)
            {
                if (i == 5 || i == 16) continue; // holes in the northern roof
                float sx = -width * 0.5f + (i + 0.5f) * sw;
                Material m = i % 7 == 3 ? _rust : i % 5 == 1 ? _rustPaint : _teal;
                float lift = (i % 2) * 0.014f;
                float cut = i == 11 ? depth * 0.48f : (i % 4 == 2 ? -0.45f : V(i * 7 + 1, -0.18f, 0.2f));
                float dZ = Mathf.Clamp(depth - cut, 0.6f, span * 0.92f);
                float zm = back - dZ * 0.5f;
                float sLen = dZ / cosP;
                Vector3 c = new Vector3(sx, 3.44f + rise * ((zm - open) / span), zm) + nrm * (0.135f + lift);
                k.Box(m, c, new Vector3(sw - 0.01f, 0.025f, sLen), 0f, slope);
                for (int r = 0; r < 5; r++)
                {
                    float rx = -sw * 0.5f + (r + 0.5f) * sw / 5f;
                    k.Box(m, c + new Vector3(rx, 0f, 0f) + nrm * 0.03f, new Vector3(0.12f, 0.045f, sLen), 0.015f, slope);
                }
            }

            // A few broken sheets clinging in the open zone (z = front to z = open)
            float openDepth = Mathf.Max(0.4f, front - open);
            float[] brokenX = { -width * 0.36f, -width * 0.14f, width * 0.12f, width * 0.38f };
            for (int i = 0; i < brokenX.Length; i++)
            {
                float dZ = Mathf.Min(openDepth * 0.68f, V(200 + i * 3, 1.4f, 2.7f));
                float zm = front - dZ * 0.5f + 0.25f;
                float sLen = dZ / cosP;
                Material m = i % 2 == 0 ? _rust : _rustPaint;
                Quaternion rot = slope * Quaternion.Euler(V(201 + i * 3, -3f, 4f), V(202 + i * 3, -7f, 7f), V(203 + i * 3, -5f, 5f));
                Vector3 c = new Vector3(brokenX[i], 3.44f + rise * ((zm - open) / span), zm) + nrm * 0.145f;
                k.Box(m, c, new Vector3(1.65f, 0.025f, sLen), 0f, rot);
                for (int r = 0; r < 3; r++)
                    k.Box(m, c + rot * new Vector3(-0.55f + r * 0.55f, 0.028f, 0f), new Vector3(0.12f, 0.045f, sLen), 0.015f, rot);
            }

            // Tyres weighing down the tin, stains and leaf litter
            float midCov = (back + front) * 0.5f;
            float yMid = 3.44f + rise * ((midCov - open) / span);
            foreach (float tx in new[] { -width * 0.32f, width * 0.04f, width * 0.29f })
                k.Ring(_rubber, new Vector3(tx, yMid, midCov) + nrm * 0.26f, nrm, 0.34f, 0.12f, 14);
            k.Picture(_rustStain, new Vector3(-width * 0.18f, yMid, midCov) + nrm * 0.195f, 3.4f, 2.4f, slope * Quaternion.Euler(90f, 12f, 0f));
            k.Picture(_leaves, new Vector3(width * 0.2f, yMid, midCov) + nrm * 0.195f, 2.8f, 2.2f, slope * Quaternion.Euler(90f, -25f, 0f));
            k.Picture(_stencilPaw, new Vector3(-width * 0.06f, yMid, midCov) + nrm * 0.195f, 1.3f, 1.3f, slope * Quaternion.Euler(90f, 0f, 0f));
        }

        private static void MillPost(PropKit k)
        {
            // Stone foot and rusty iron shoe
            k.Box(_wall, new Vector3(0f, 0.14f, 0f), new Vector3(0.48f, 0.28f, 0.48f), 0.04f);
            k.Box(_wall, new Vector3(0f, 0.32f, 0f), new Vector3(0.4f, 0.12f, 0.4f), 0.03f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_rust, new Vector3(s * 0.165f, 0.48f, 0f), new Vector3(0.03f, 0.34f, 0.12f), 0.008f);
                k.Ball(_dark, new Vector3(s * 0.185f, 0.54f, 0f), Vector3.one * 0.045f, 6);
            }
            // Main 0.3 m timber post up to 3.4 m
            k.Box(_woodDark, new Vector3(0f, 1.85f, 0f), new Vector3(0.3f, 3.1f, 0.3f), 0.03f);
            k.Box(_rust, new Vector3(0f, 3.22f, 0f), new Vector3(0.33f, 0.08f, 0.33f), 0.01f);
            k.Box(_woodDark, new Vector3(0f, 3.34f, 0f), new Vector3(0.46f, 0.12f, 0.36f), 0.02f);
            // Knee braces along X and north (+Z) with wooden dowel pegs
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, new Vector3(s * 0.46f, 2.86f, 0f), new Vector3(0.14f, 0.94f, 0.14f), 0.02f, Quaternion.Euler(0f, 0f, s * -45f));
                k.Cyl(_woodLight, new Vector3(s * 0.18f, 2.58f, -0.1f), new Vector3(s * 0.18f, 2.58f, 0.1f), 0.022f, -1f, 6, 0.004f);
            }
            k.Box(_woodDark, new Vector3(0f, 2.92f, 0.38f), new Vector3(0.14f, 0.78f, 0.14f), 0.02f, Quaternion.Euler(45f, 0f, 0f));
            // Rusty hook and base moss
            k.Cyl(_rust, new Vector3(0f, 1.68f, -0.15f), new Vector3(0f, 1.66f, -0.25f), 0.018f, -1f, 6, 0.004f);
            k.Cyl(_rust, new Vector3(0f, 1.66f, -0.25f), new Vector3(0f, 1.75f, -0.27f), 0.016f, -1f, 6, 0.004f);
            k.Ball(_leaf, new Vector3(-0.18f, 0.28f, -0.18f), new Vector3(0.24f, 0.12f, 0.2f), 6);
            k.Ball(_leafWarm, new Vector3(0.16f, 0.24f, -0.2f), new Vector3(0.18f, 0.1f, 0.16f), 6);
        }

        private static void ChainHoist(PropKit k)
        {
            // Two steel A-frames at x = +-2.65 m, 2.8 m tall overall
            for (int e = -1; e <= 1; e += 2)
            {
                float x = e * 2.65f;
                for (int s = -1; s <= 1; s += 2)
                {
                    k.Cyl(_dark, new Vector3(x, 0.04f, s * 0.78f), new Vector3(x, 2.64f, s * 0.1f), 0.06f, 0.052f, 8, 0.01f);
                    k.Box(_rust, new Vector3(x, 0.03f, s * 0.78f), new Vector3(0.28f, 0.06f, 0.28f), 0.015f);
                }
                k.Cyl(_rust, new Vector3(x, 1.05f, -0.52f), new Vector3(x, 1.05f, 0.52f), 0.038f, -1f, 7, 0.006f);
                k.Box(_rust, new Vector3(x, 2.62f, 0f), new Vector3(0.24f, 0.14f, 0.42f), 0.02f);
                k.Cyl(_rust, new Vector3(x, 2.02f, 0f), new Vector3(x - e * 0.68f, 2.58f, 0f), 0.04f, -1f, 7, 0.006f);
            }
            // 6 m overhead I-beam rail
            k.Box(_amber, new Vector3(0f, 2.57f, 0f), new Vector3(6f, 0.045f, 0.24f), 0.01f);
            k.Box(_rust, new Vector3(0f, 2.675f, 0f), new Vector3(5.96f, 0.17f, 0.07f), 0.01f);
            k.Box(_amber, new Vector3(0f, 2.78f, 0f), new Vector3(6f, 0.045f, 0.24f), 0.01f);
            for (int e = -1; e <= 1; e += 2) k.Box(_dark, new Vector3(e * 2.96f, 2.675f, 0f), new Vector3(0.08f, 0.24f, 0.26f), 0.015f);

            // Trolley and chain block at x = -0.35
            float tx = -0.35f;
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_teal, new Vector3(tx, 2.52f, s * 0.16f), new Vector3(0.52f, 0.3f, 0.04f), 0.015f);
                for (int w = -1; w <= 1; w += 2)
                    k.Cyl(_steel, new Vector3(tx + w * 0.16f, 2.62f, s * 0.07f), new Vector3(tx + w * 0.16f, 2.62f, s * 0.15f), 0.055f, -1f, 10, 0.006f);
            }
            k.Cyl(_rustPaint, new Vector3(tx, 2.26f, -0.14f), new Vector3(tx, 2.26f, 0.14f), 0.15f, -1f, 12, 0.02f);
            k.Cyl(_dark, new Vector3(tx - 0.18f, 1.32f, -0.09f), new Vector3(tx - 0.14f, 2.22f, -0.09f), 0.014f, -1f, 5, 0.004f); // hand pull chain
            k.Cyl(_dark, new Vector3(tx - 0.1f, 1.32f, -0.09f), new Vector3(tx - 0.06f, 2.22f, -0.09f), 0.014f, -1f, 5, 0.004f);
            k.Ring(_dark, new Vector3(tx - 0.14f, 1.32f, -0.09f), Vector3.forward, 0.045f, 0.012f, 10);

            // Vertical load chain, hook and hanging log
            for (int i = 0; i < 9; i++)
                k.Ring(i % 3 == 0 ? _rust : _dark, new Vector3(tx, 2.1f - i * 0.072f, 0f), i % 2 == 0 ? Vector3.forward : Vector3.right, 0.042f, 0.014f, 10);
            var hook = new Vector3(tx, 1.38f, 0f);
            k.Box(_steel, hook + Vector3.up * 0.06f, new Vector3(0.09f, 0.12f, 0.07f), 0.015f);
            k.Ring(_steel, hook - Vector3.up * 0.03f, Vector3.forward, 0.065f, 0.022f, 12);
            for (int s = -1; s <= 1; s += 2)
            {
                float sx = tx + s * 0.76f;
                k.Cyl(_dark, hook - Vector3.up * 0.06f, new Vector3(sx, 0.96f, 0f), 0.022f, -1f, 6, 0.004f);
                k.Ring(_rust, new Vector3(sx, 0.88f, 0f), Vector3.right, 0.24f, 0.024f, 14);
            }
            Log(k, new Vector3(tx - 1.35f, 0.85f, 0f), new Vector3(tx + 1.35f, 0.91f, 0f), 0.22f, 0.2f);
        }

        private static void MillShelf(PropKit k)
        {
            // Frame (2.4 x 0.6 x 1.9 m, faces -Z)
            foreach (float x in new[] { -1.16f, 0f, 1.16f })
                for (int s = -1; s <= 1; s += 2)
                    k.Box(_dark, new Vector3(x, 0.94f, s * 0.26f), new Vector3(0.07f, 1.88f, 0.07f), 0.012f);
            k.Box(_woodDark, new Vector3(0f, 0.96f, 0.27f), new Vector3(2.34f, 1.72f, 0.04f), 0.012f);
            float[] ys = { 0.12f, 0.68f, 1.2f, 1.64f };
            foreach (float y in ys) k.Box(_woodLight, new Vector3(0f, y, 0f), new Vector3(2.36f, 0.05f, 0.56f), 0.012f);
            k.Box(_hazard, new Vector3(0f, 1.64f, -0.288f), new Vector3(2.26f, 0.045f, 0.01f), 0f);

            // Spare circular saw blades (2 leaning on bottom shelf, 1 hanging on upper back)
            Vector3[] blades = { new Vector3(-0.76f, 0.39f, 0.1f), new Vector3(-0.34f, 0.39f, 0.16f), new Vector3(0.74f, 1.43f, 0.21f) };
            float[] brs = { 0.23f, 0.21f, 0.17f };
            for (int b = 0; b < blades.Length; b++)
            {
                Vector3 c = blades[b];
                float br = brs[b];
                k.Cyl(b == 1 ? _rust : _steel, c - Vector3.forward * 0.012f, c + Vector3.forward * 0.012f, br, -1f, 16, 0.003f);
                k.Cyl(_void, c - Vector3.forward * 0.018f, c + Vector3.forward * 0.018f, br * 0.2f, -1f, 8, 0f);
                for (int t = 0; t < 10; t++)
                {
                    float a = t * 36f, rad = a * Mathf.Deg2Rad;
                    k.Box(_steel, c + new Vector3(Mathf.Cos(rad) * (br + 0.014f), Mathf.Sin(rad) * (br + 0.014f), 0f),
                        new Vector3(0.04f, 0.03f, 0.018f), 0.004f, Quaternion.Euler(0f, 0f, a + 25f));
                }
            }

            // Oil cans on middle shelf
            Material[] canMats = { _red, _amber, _teal, _cream, _olive };
            for (int i = 0; i < 5; i++)
            {
                float cx = -0.96f + i * 0.26f;
                float ch = V(300 + i, 0.22f, 0.32f);
                float cz = V(310 + i, -0.14f, 0.08f);
                if (i % 2 == 0)
                {
                    k.Box(canMats[i], new Vector3(cx, 0.705f + ch * 0.5f, cz), new Vector3(0.18f, ch, 0.14f), 0.02f, Quaternion.Euler(0f, V(320 + i, -12f, 12f), 0f));
                    k.Cyl(_brass, new Vector3(cx + 0.03f, 0.705f + ch, cz), new Vector3(cx + 0.03f, 0.745f + ch, cz), 0.024f, -1f, 8, 0.004f);
                }
                else
                {
                    k.Cyl(canMats[i], new Vector3(cx, 0.705f, cz), new Vector3(cx, 0.705f + ch, cz), 0.085f, -1f, 10, 0.012f);
                    k.Cyl(_steel, new Vector3(cx, 0.705f + ch, cz), new Vector3(cx, 0.735f + ch, cz), 0.03f, -1f, 8, 0.004f);
                }
            }
            // Brass oiler can and toolbox on shelf 2
            k.Cyl(_brass, new Vector3(0.24f, 1.225f, -0.06f), new Vector3(0.24f, 1.38f, -0.06f), 0.09f, 0.03f, 10, 0.008f);
            k.Cyl(_brass, new Vector3(0.24f, 1.38f, -0.06f), new Vector3(0.32f, 1.52f, -0.1f), 0.018f, 0.008f, 6, 0.003f);
            k.Box(_red, new Vector3(-0.62f, 1.36f, -0.02f), new Vector3(0.68f, 0.26f, 0.36f), 0.025f);
            k.Cyl(_steel, new Vector3(-0.78f, 1.52f, -0.02f), new Vector3(-0.46f, 1.52f, -0.02f), 0.016f, -1f, 6, 0.004f);

            // Hard hats on top shelf (staying below 1.9 m)
            Material[] hatMats = { _amber, _cream, _red };
            for (int i = 0; i < 3; i++)
            {
                var hp = new Vector3(-0.72f + i * 0.72f, 1.665f, -0.02f);
                k.Ball(hatMats[i], hp + Vector3.up * 0.09f, new Vector3(0.3f, 0.24f, 0.34f), 8);
                k.Cyl(hatMats[i], hp, hp + Vector3.up * 0.03f, 0.185f, -1f, 12, 0.006f);
                k.Box(hatMats[i], hp + Vector3.up * 0.2f, new Vector3(0.05f, 0.04f, 0.24f), 0.012f);
            }

            // Coiled chains on bottom right + hanging chain draped from middle shelf
            for (int i = 0; i < 3; i++)
                k.Ring(i == 1 ? _rust : _dark, new Vector3(0.62f + V(330 + i, -0.05f, 0.05f), 0.17f + i * 0.048f, -0.02f), Vector3.up, 0.18f - i * 0.02f, 0.026f, 14);
            for (int i = 0; i < 5; i++)
                k.Ring(i % 2 == 0 ? _dark : _rust, new Vector3(0.84f, 0.67f - i * 0.062f, -0.28f), i % 2 == 0 ? Vector3.forward : Vector3.right, 0.036f, 0.012f, 10);
            k.Picture(_posters[1], new Vector3(-0.14f, 1.44f, 0.242f), 0.34f, 0.44f);
        }

        // ------------------------------------------------------------------ telecom tower

        private static void Dish(PropKit k, Vector3 pos, Quaternion rot, float r)
        {
            Vector3 f = rot * Vector3.forward;
            k.Cyl(_cream, pos, pos + f * (r * 0.36f), r * 0.32f, r, 12, 0.01f);
            k.Ring(_rust, pos + f * (r * 0.36f), f, r, 0.024f, 12);
            k.Cyl(_dark, pos - f * 0.08f, pos + f * 0.04f, r * 0.28f, -1f, 8, 0.008f);
            Vector3 feed = pos + f * (r * 0.85f);
            k.Ball(_red, feed, Vector3.one * (r * 0.24f), 6);
            for (int i = 0; i < 3; i++)
            {
                Vector3 rim = pos + f * (r * 0.34f) + rot * Quaternion.Euler(0f, 0f, i * 120f) * Vector3.up * (r * 0.88f);
                k.Cyl(_steel, rim, feed, 0.014f, -1f, 5, 0.003f);
            }
        }

        private static void TowerMast(PropKit k)
        {
            // Concrete footings at x = +-2, z = +-2 (0.35 m footprint)
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                {
                    k.Box(_wall, new Vector3(a * 2f, 0.14f, b * 2f), new Vector3(0.35f, 0.28f, 0.35f), 0.03f);
                    k.Box(_rust, new Vector3(a * 2f, 0.3f, b * 2f), new Vector3(0.3f, 0.06f, 0.3f), 0.012f);
                }

            // 6 bays from y = 0 (4 m square) to y = 9 (1.1 m square), alternating faded red / cream + rust
            int[] cx = { -1, 1, 1, -1 }, cz = { -1, -1, 1, 1 };
            for (int b = 0; b < 6; b++)
            {
                float y0 = b * 1.5f, y1 = (b + 1) * 1.5f;
                float h0 = Mathf.Lerp(2f, 0.55f, y0 / 9f), h1 = Mathf.Lerp(2f, 0.55f, y1 / 9f);
                float r0 = Mathf.Lerp(0.095f, 0.062f, y0 / 9f), r1 = Mathf.Lerp(0.095f, 0.062f, y1 / 9f);
                Material band = b % 2 == 0 ? _red : _cream;
                for (int s = 0; s < 4; s++)
                {
                    int n = (s + 1) % 4;
                    var p0 = new Vector3(cx[s] * h0, y0, cz[s] * h0);
                    var p1 = new Vector3(cx[s] * h1, y1, cz[s] * h1);
                    var q0 = new Vector3(cx[n] * h0, y0, cz[n] * h0);
                    var q1 = new Vector3(cx[n] * h1, y1, cz[n] * h1);
                    k.Cyl(b == 0 && s == 2 ? _rust : band, p0, p1, r0, r1, 6, 0.008f);
                    k.Cyl((b + s) % 4 == 1 ? _rust : band, p1, q1, 0.042f, -1f, 5, 0.005f);
                    k.Cyl((b + s) % 3 == 0 ? _rust : band, b % 2 == 0 ? p0 : q0, b % 2 == 0 ? q1 : p1, 0.036f, -1f, 5, 0.005f);
                }
            }

            // Platform with railing at y = 6.5 m
            float py = 6.5f, ph = 1.24f;
            k.Box(_tread, new Vector3(0f, py, 0f), new Vector3(ph * 2f, 0.08f, ph * 2f), 0.02f);
            k.Box(_rust, new Vector3(0f, py - 0.06f, 0f), new Vector3(ph * 2f + 0.08f, 0.07f, ph * 2f + 0.08f), 0.015f);
            float legH57 = Mathf.Lerp(2f, 0.55f, 5.7f / 9f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                    k.Cyl(_rust, new Vector3(a * legH57, 5.7f, b * legH57), new Vector3(a * (ph - 0.06f), py - 0.06f, b * (ph - 0.06f)), 0.036f, -1f, 5, 0.004f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                    k.Cyl(_dark, new Vector3(a * ph, py, b * ph), new Vector3(a * ph, py + 0.96f, b * ph), 0.032f, -1f, 6, 0.005f);
            foreach (float ry in new[] { py + 0.48f, py + 0.95f })
            {
                k.Cyl(_rust, new Vector3(-ph, ry, ph), new Vector3(ph, ry, ph), 0.024f, -1f, 5, 0.004f);
                k.Cyl(_dark, new Vector3(-ph, ry, -ph), new Vector3(-ph, ry, ph), 0.024f, -1f, 5, 0.004f);
                k.Cyl(_dark, new Vector3(ph, ry, -ph), new Vector3(ph, ry, ph), 0.024f, -1f, 5, 0.004f);
                k.Cyl(_rust, new Vector3(-ph, ry, -ph), new Vector3(-0.34f, ry, -ph), 0.024f, -1f, 5, 0.004f);
                k.Cyl(_rust, new Vector3(0.34f, ry, -ph), new Vector3(ph, ry, -ph), 0.024f, -1f, 5, 0.004f);
            }
            for (int s = -1; s <= 1; s += 2) k.Cyl(_dark, new Vector3(s * 0.34f, py, -ph), new Vector3(s * 0.34f, py + 0.96f, -ph), 0.028f, -1f, 6, 0.005f);

            // Ladder on the south side (-Z)
            float zBot = -2.06f, zMid = -ph - 0.04f, zTop = -0.62f;
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_rust, new Vector3(s * 0.22f, 0.1f, zBot), new Vector3(s * 0.22f, py + 0.05f, zMid), 0.026f, -1f, 6, 0.004f);
                k.Cyl(_dark, new Vector3(s * 0.22f, py + 0.05f, -0.98f), new Vector3(s * 0.22f, 9f, zTop), 0.024f, -1f, 6, 0.004f);
            }
            for (int i = 0; i < 14; i++)
            {
                float t = (i + 0.5f) / 14f, ry = Mathf.Lerp(0.25f, py - 0.1f, t), rz = Mathf.Lerp(zBot, zMid, t);
                k.Cyl(_steel, new Vector3(-0.22f, ry, rz), new Vector3(0.22f, ry, rz), 0.016f, -1f, 5, 0.003f);
            }
            for (int i = 0; i < 5; i++)
            {
                float t = (i + 0.5f) / 5f, ry = Mathf.Lerp(py + 0.25f, 8.85f, t), rz = Mathf.Lerp(-0.98f, zTop, t);
                k.Cyl(_steel, new Vector3(-0.22f, ry, rz), new Vector3(0.22f, ry, rz), 0.016f, -1f, 5, 0.003f);
            }

            // Crown, spire and glowing red warning lamp at y = 10.6 m
            k.Box(_dark, new Vector3(0f, 9.02f, 0f), new Vector3(1.22f, 0.1f, 1.22f), 0.02f);
            k.Cyl(_red, new Vector3(0f, 9.04f, 0f), new Vector3(0f, 9.8f, 0f), 0.06f, 0.05f, 8, 0.006f);
            k.Cyl(_cream, new Vector3(0f, 9.8f, 0f), new Vector3(0f, 10.52f, 0f), 0.05f, 0.036f, 8, 0.006f);
            k.Cyl(_dark, new Vector3(0f, 10.48f, 0f), new Vector3(0f, 10.56f, 0f), 0.075f, -1f, 8, 0.006f);
            k.Ball(_tail, new Vector3(0f, 10.62f, 0f), new Vector3(0.2f, 0.22f, 0.2f), 8);

            // Three microwave dishes near the top
            var d0 = new Vector3(-0.74f, 8.5f, -0.58f);
            k.Cyl(_dark, new Vector3(-0.56f, 8.5f, -0.45f), d0, 0.035f, -1f, 6, 0.005f);
            Dish(k, d0, Quaternion.Euler(4f, -145f, 0f), 0.48f);

            var d1 = new Vector3(0.76f, 8.05f, -0.54f);
            k.Cyl(_dark, new Vector3(0.58f, 8.05f, -0.42f), d1, 0.035f, -1f, 6, 0.005f);
            Dish(k, d1, Quaternion.Euler(2f, 138f, 0f), 0.42f);

            var d2 = new Vector3(0.68f, 8.82f, 0.48f);
            k.Cyl(_dark, new Vector3(0.52f, 8.82f, 0.36f), d2, 0.032f, -1f, 6, 0.005f);
            Dish(k, d2, Quaternion.Euler(-4f, 62f, 0f), 0.38f);

            // Three vertical panel antennas around the spire
            float[] yaws = { 180f, 65f, -65f };
            foreach (float yaw in yaws)
            {
                Quaternion q = Quaternion.Euler(0f, yaw, 0f);
                k.Box(_cream, q * new Vector3(0f, 9.52f, 0.38f), new Vector3(0.26f, 1.02f, 0.11f), 0.02f, q);
                foreach (float sy in new[] { 9.22f, 9.82f })
                    k.Box(_dark, q * new Vector3(0f, sy, 0.2f), new Vector3(0.06f, 0.05f, 0.36f), 0.01f, q);
            }

            // Coaxial cable bundle running down the south-east leg to the ground
            for (int c = 0; c < 3; c++)
            {
                float off = (c - 1) * 0.065f;
                var top = new Vector3(0.46f + off, 8.95f, -0.46f);
                var mid = new Vector3(0.9f + off, 6.45f, -0.9f);
                var low = new Vector3(1.52f + off, 2.6f, -1.52f);
                var gnd = new Vector3(1.86f + off, 0.02f, -1.78f);
                k.Cyl(_black, top, mid, 0.024f, -1f, 5, 0.004f);
                k.Cyl(_black, mid, low, 0.024f, -1f, 5, 0.004f);
                k.Cyl(_black, low, gnd, 0.024f, -1f, 5, 0.004f);
            }
            for (int i = 0; i < 5; i++)
            {
                float y = 1.4f + i * 1.65f, h = Mathf.Lerp(1.9f, 0.5f, y / 9f);
                k.Box(_rust, new Vector3(h, y, -h), new Vector3(0.24f, 0.05f, 0.08f), 0.01f, Quaternion.Euler(0f, 45f, 0f));
            }
        }

        private static void FallenDish(PropKit k)
        {
            // Broken concrete pedestal and bent stub mount on the north side
            k.Box(_wall, new Vector3(0.18f, 0.24f, 0.56f), new Vector3(0.76f, 0.48f, 0.72f), 0.04f, Quaternion.Euler(6f, 14f, -5f));
            k.Box(_wall, new Vector3(-0.34f, 0.09f, 0.78f), new Vector3(0.32f, 0.18f, 0.26f), 0.03f, Quaternion.Euler(10f, 38f, 0f));
            k.Cyl(_rust, new Vector3(0.16f, 0.36f, 0.52f), new Vector3(0.1f, 0.84f, 0.38f), 0.095f, 0.085f, 10, 0.01f);
            k.Cyl(_dark, new Vector3(0.1f, 0.8f, 0.38f), new Vector3(0.08f, 0.89f, 0.36f), 0.17f, -1f, 12, 0.01f);

            // 2.6 m concave satellite dish tilted towards south camera (max height <= 1.3 m)
            Quaternion tilt = Quaternion.Euler(-24f, 16f, 0f);
            Vector3 up = tilt * Vector3.up;
            var center = new Vector3(0f, 0.38f, -0.02f);
            k.Cyl(_dark, center - up * 0.12f, center + up * 0.02f, 0.28f, 0.24f, 12, 0.015f);
            k.Ring(_rust, center + up * 0.04f, up, 0.78f, 0.03f, 16); // underside stiffener ring
            for (int i = 0; i < 12; i++)
            {
                Quaternion spin = tilt * Quaternion.Euler(0f, i * 30f, 0f);
                float lift = (i % 2) * 0.008f;
                Material mIn = i % 5 == 0 ? _rust : _cream;
                Material mOut = i % 4 == 1 ? _rustPaint : i % 6 == 3 ? _rust : _cream;
                k.Box(mIn, center + spin * new Vector3(0f, 0.04f + lift, 0.45f), new Vector3(0.38f, 0.03f, 0.56f), 0.008f, spin * Quaternion.Euler(-9f, 0f, 0f));
                k.Box(mOut, center + spin * new Vector3(0f, 0.15f + lift, 0.96f), new Vector3(0.65f, 0.03f, 0.58f), 0.008f, spin * Quaternion.Euler(-16f, 0f, 0f));
            }
            k.Ring(_cream, center + up * 0.23f, up, 1.24f, 0.045f, 20);
            k.Picture(_rustStain, center + tilt * new Vector3(0.32f, 0.18f, 0.35f), 0.95f, 0.95f, tilt * Quaternion.Euler(90f, 25f, 0f));

            // Bent tripod feed horn staying under 1.25 m
            Vector3 feed = center + up * 0.78f + new Vector3(0.18f, -0.04f, -0.1f);
            k.Cyl(_dark, feed - up * 0.1f, feed + up * 0.08f, 0.08f, 0.055f, 10, 0.01f);
            k.Ball(_rustPaint, feed + up * 0.09f, Vector3.one * 0.12f, 6);
            for (int i = 0; i < 3; i++)
            {
                Vector3 rim = center + tilt * Quaternion.Euler(0f, i * 120f + 25f, 0f) * new Vector3(0f, 0.22f, 1.12f);
                Vector3 end = i == 2 ? Vector3.Lerp(rim, feed, 0.52f) + Vector3.down * 0.16f : feed; // one strut snapped
                k.Cyl(_steel, rim, end, 0.02f, -1f, 6, 0.004f);
            }

            // Bird nest tucked inside the lower dish bowl
            Vector3 nest = center + tilt * new Vector3(-0.34f, 0.16f, -0.44f);
            k.Ring(_woodDark, nest, Vector3.up, 0.21f, 0.062f, 14);
            k.Cyl(_soil, nest - Vector3.up * 0.045f, nest + Vector3.up * 0.01f, 0.18f, -1f, 10, 0f);
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f * Mathf.Deg2Rad;
                Vector3 p = nest + new Vector3(Mathf.Cos(a) * 0.18f, 0.02f, Mathf.Sin(a) * 0.18f);
                Vector3 t = new Vector3(-Mathf.Sin(a), 0.18f, Mathf.Cos(a)) * 0.18f;
                k.Cyl(i % 2 == 0 ? _woodDark : _woodLight, p - t, p + t, 0.013f, -1f, 4, 0.002f);
            }
            k.Ball(_ice, nest + new Vector3(-0.05f, 0.03f, -0.02f), new Vector3(0.08f, 0.065f, 0.1f), 6);
            k.Ball(_cream, nest + new Vector3(0.06f, 0.03f, -0.03f), new Vector3(0.078f, 0.065f, 0.095f), 6);
            k.Ball(_ice, nest + new Vector3(0.01f, 0.03f, 0.06f), new Vector3(0.08f, 0.062f, 0.095f), 6);

            // Moss inside damp rim and around the broken base
            Vector3[] moss =
            {
                center + tilt * new Vector3(0.28f, 0.17f, -0.82f), center + tilt * new Vector3(-0.15f, 0.15f, -0.92f),
                center + tilt * new Vector3(0.55f, 0.16f, -0.62f), center + tilt * new Vector3(-0.62f, 0.15f, -0.45f),
                new Vector3(0.46f, 0.12f, 0.66f), new Vector3(-0.12f, 0.1f, 0.82f), new Vector3(0.52f, 0.44f, 0.46f)
            };
            for (int i = 0; i < moss.Length; i++)
                k.Ball(i % 3 == 0 ? _leafWarm : _leaf, moss[i], new Vector3(V(400 + i, 0.24f, 0.42f), 0.14f, V(410 + i, 0.2f, 0.34f)), 6);
        }

        private static void Cabinet(PropKit k)
        {
            // Concrete plinth & hollow electrical cabinet body (fits inside 2.0 x 1.2 m, 1.8 m high)
            k.Box(_wall, new Vector3(0f, 0.07f, 0.31f), new Vector3(1.54f, 0.14f, 0.62f), 0.025f);
            k.Box(_teal, new Vector3(0f, 0.91f, 0.54f), new Vector3(1.42f, 1.54f, 0.08f), 0.02f); // back
            for (int s = -1; s <= 1; s += 2) k.Box(_teal, new Vector3(s * 0.67f, 0.91f, 0.32f), new Vector3(0.08f, 1.54f, 0.52f), 0.02f);
            k.Box(_teal, new Vector3(0f, 0.17f, 0.32f), new Vector3(1.42f, 0.06f, 0.52f), 0.015f);
            k.Box(_teal, new Vector3(0f, 1.65f, 0.32f), new Vector3(1.42f, 0.06f, 0.52f), 0.015f);
            k.Box(_dark, new Vector3(0f, 0.91f, 0.32f), new Vector3(0.05f, 1.44f, 0.48f), 0.01f); // center divider
            k.Box(_rust, new Vector3(0f, 1.72f, 0.3f), new Vector3(1.52f, 0.08f, 0.62f), 0.025f, Quaternion.Euler(4f, 0f, 0f)); // rain cap
            k.Picture(_rustStain, new Vector3(0.18f, 1.768f, 0.3f), 0.95f, 0.48f, Quaternion.Euler(94f, 10f, 0f));

            // Right closed door with vents, handle and hazard stripe
            k.Box(_teal, new Vector3(0.35f, 0.91f, 0.05f), new Vector3(0.68f, 1.44f, 0.045f), 0.015f);
            for (int i = 0; i < 5; i++) k.Box(_dark, new Vector3(0.35f, 1.24f + i * 0.065f, 0.022f), new Vector3(0.46f, 0.03f, 0.02f), 0.005f);
            k.Box(_steel, new Vector3(0.08f, 0.92f, 0.01f), new Vector3(0.04f, 0.22f, 0.04f), 0.01f);
            k.Box(_hazard, new Vector3(0.35f, 0.36f, 0.02f), new Vector3(0.62f, 0.22f, 0.012f), 0f);
            k.Box(_hazard, new Vector3(0f, 0.07f, -0.008f), new Vector3(1.48f, 0.1f, 0.012f), 0f);

            // Left door swung wide open (+112 deg, stays inside x >= -1.0 and z >= -0.6)
            var hinge = new Vector3(-0.68f, 0.91f, 0.06f);
            Quaternion doorRot = Quaternion.Euler(0f, 112f, 0f);
            Vector3 doorC = hinge + doorRot * new Vector3(0.33f, 0f, 0f);
            k.Box(_teal, doorC, new Vector3(0.66f, 1.44f, 0.045f), 0.015f, doorRot);
            k.Box(_paper, doorC + doorRot * new Vector3(0f, 0.18f, 0.03f), new Vector3(0.42f, 0.54f, 0.01f), 0f, doorRot);
            k.Box(_steel, doorC + doorRot * new Vector3(0.26f, 0f, -0.035f), new Vector3(0.04f, 0.2f, 0.035f), 0.01f, doorRot);

            // Recessed left bay: fuses, glowing indicator lamps, screen and switches
            k.Box(_dark, new Vector3(-0.34f, 0.91f, 0.48f), new Vector3(0.62f, 1.42f, 0.03f), 0f);
            k.Picture(_screen, new Vector3(-0.46f, 1.44f, 0.456f), 0.28f, 0.18f);
            Material[] lamps = { _bulb, _bulbCool, _tail, _bulbCool, _tail, _bulb };
            for (int i = 0; i < 6; i++)
                k.Ball(lamps[i], new Vector3(-0.24f + (i % 3) * 0.095f, 1.49f - (i / 3) * 0.1f, 0.44f), Vector3.one * 0.065f, 6);
            foreach (float fy in new[] { 1.18f, 0.88f })
            {
                k.Box(_steel, new Vector3(-0.34f, fy, 0.45f), new Vector3(0.56f, 0.04f, 0.04f), 0.006f);
                for (int i = 0; i < 5; i++)
                {
                    if (fy < 1f && i == 3) continue; // missing fuse
                    float fx = -0.54f + i * 0.1f;
                    k.Cyl(i % 2 == 0 ? _cream : _amber, new Vector3(fx, fy - 0.08f, 0.41f), new Vector3(fx, fy + 0.08f, 0.41f), 0.026f, -1f, 7, 0.004f);
                    k.Box(_brass, new Vector3(fx, fy + 0.085f, 0.41f), new Vector3(0.045f, 0.028f, 0.045f), 0.005f);
                    k.Box(_brass, new Vector3(fx, fy - 0.085f, 0.41f), new Vector3(0.045f, 0.028f, 0.045f), 0.005f);
                }
            }
            for (int i = 0; i < 3; i++)
            {
                float bx = -0.5f + i * 0.16f;
                k.Box(_black, new Vector3(bx, 0.56f, 0.43f), new Vector3(0.11f, 0.18f, 0.08f), 0.01f);
                k.Box(i == 0 ? _red : _dark, new Vector3(bx, 0.58f, 0.37f), new Vector3(0.04f, 0.07f, 0.05f), 0.008f, Quaternion.Euler(i == 1 ? 25f : -25f, 0f, 0f));
            }
            k.Box(_brass, new Vector3(-0.34f, 0.34f, 0.44f), new Vector3(0.54f, 0.035f, 0.03f), 0.006f);

            // Cables exiting into the ground
            for (int i = 0; i < 4; i++)
            {
                float cx = -0.5f + i * 0.11f;
                Material cm = i == 1 ? _red : i == 3 ? _dark : _black;
                var p0 = new Vector3(cx, 0.32f, 0.42f);
                var p1 = new Vector3(cx, 0.22f, 0.08f);
                var p2 = new Vector3(cx + 0.06f, 0.12f, -0.22f - i * 0.06f);
                var p3 = new Vector3(cx + 0.08f, 0f, -0.28f - i * 0.06f);
                k.Cyl(cm, p0, p1, 0.024f, -1f, 6, 0.004f);
                k.Cyl(cm, p1, p2, 0.024f, -1f, 6, 0.004f);
                k.Cyl(cm, p2, p3, 0.024f, -1f, 6, 0.004f);
            }
            for (int i = 0; i < 2; i++)
            {
                float z = 0.22f + i * 0.18f;
                k.Cyl(_black, new Vector3(0.71f, 0.52f, z), new Vector3(0.88f, 0.32f, z), 0.032f, -1f, 6, 0.005f);
                k.Cyl(_black, new Vector3(0.88f, 0.32f, z), new Vector3(0.9f, 0f, z), 0.032f, -1f, 6, 0.005f);
                k.Cyl(_rust, new Vector3(0.9f, 0f, z), new Vector3(0.9f, 0.14f, z), 0.055f, -1f, 8, 0.008f);
            }
        }

        private static void CableReel(PropKit k)
        {
            // Horizontal wooden flanges lying on side (1.6 m across, 0.8 m high)
            k.Cyl(_woodDark, Vector3.zero, new Vector3(0f, 0.085f, 0f), 0.8f, -1f, 20, 0.02f);
            k.Cyl(_woodLight, new Vector3(0f, 0.695f, 0f), new Vector3(0f, 0.78f, 0f), 0.8f, -1f, 20, 0.02f);
            k.Ring(_rust, new Vector3(0f, 0.045f, 0f), Vector3.up, 0.792f, 0.015f, 20);
            k.Ring(_rust, new Vector3(0f, 0.738f, 0f), Vector3.up, 0.792f, 0.015f, 20);
            k.Cyl(_woodDark, new Vector3(0f, 0.085f, 0f), new Vector3(0f, 0.695f, 0f), 0.44f, -1f, 14, 0.01f);

            // Top flange plank seams, center axle hole, bolts and stencil
            float[] seamZ = { -0.52f, -0.26f, 0f, 0.26f, 0.52f };
            float[] seamL = { 1.12f, 1.44f, 1.54f, 1.44f, 1.12f };
            for (int i = 0; i < seamZ.Length; i++)
                k.Box(_woodDark, new Vector3(0f, 0.784f, seamZ[i]), new Vector3(seamL[i], 0.008f, 0.02f), 0f);
            k.Ring(_rust, new Vector3(0f, 0.782f, 0f), Vector3.up, 0.16f, 0.018f, 16);
            k.Cyl(_void, new Vector3(0f, 0.774f, 0f), new Vector3(0f, 0.79f, 0f), 0.125f, -1f, 12, 0f);
            for (int i = 0; i < 6; i++)
            {
                float a = i * 60f * Mathf.Deg2Rad;
                k.Cyl(_rust, new Vector3(Mathf.Cos(a) * 0.46f, 0.778f, Mathf.Sin(a) * 0.46f),
                    new Vector3(Mathf.Cos(a) * 0.46f, 0.8f, Mathf.Sin(a) * 0.46f), 0.032f, -1f, 6, 0.005f);
            }
            k.Picture(_stencilCargo, new Vector3(0f, 0.79f, -0.44f), 0.68f, 0.22f, Quaternion.Euler(90f, 0f, 0f));

            // Wound coils of heavy black cable around the core
            for (int i = 0; i < 7; i++)
            {
                float cy = 0.135f + i * 0.082f;
                float cr = 0.59f + V(500 + i, -0.025f, 0.025f);
                k.Ring(_black, new Vector3(0f, cy, 0f), Vector3.up, cr, 0.042f, 16);
            }
            for (int i = 0; i < 3; i++)
                k.Ring(_black, new Vector3(0f, 0.145f + i * 0.086f, 0f), Vector3.up, 0.665f + V(510 + i, -0.015f, 0.015f), 0.042f, 16);

            // Loose cable end peeling off on the south side
            var t0 = new Vector3(-0.36f, 0.15f, -0.58f);
            var t1 = new Vector3(-0.12f, 0.09f, -0.72f);
            var t2 = new Vector3(0.24f, 0.042f, -0.74f);
            var t3 = new Vector3(0.46f, 0.042f, -0.62f);
            k.Cyl(_black, t0, t1, 0.038f, -1f, 8, 0.006f);
            k.Cyl(_black, t1, t2, 0.038f, -1f, 8, 0.006f);
            k.Cyl(_black, t2, t3, 0.038f, -1f, 8, 0.006f);
            k.Cyl(_brass, t3, t3 + new Vector3(0.08f, 0f, 0.04f), 0.022f, -1f, 6, 0.004f);
        }
    }
}
#endif
