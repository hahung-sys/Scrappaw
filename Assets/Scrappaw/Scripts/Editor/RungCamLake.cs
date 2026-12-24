#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;
namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ lake & fisherman's house

        private static void LakeHouse(PropKit k)
        {
            // Plank floor (top at y = 0.036 <= 0.04) and short stilt stubs at the outside corners
            for (int i = 0; i < 14; i++)
            {
                float z = -3.18f + i * 0.478f;
                Material m = i % 4 == 0 ? _woodDark : i % 3 == 1 ? _woodFloor : _woodLight;
                k.Box(m, new Vector3(0f, 0.018f, z), new Vector3(8.56f, 0.034f, 0.44f), 0.008f);
            }
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                    k.Cyl(_woodDark, new Vector3(a * 4.55f, -0.35f, b * 3.55f), new Vector3(a * 4.55f, a > 0 && b < 0 ? 0.18f : 0.34f, b * 3.55f), 0.145f, 0.135f, 8);

            // Corner & bay timber posts (north wall at z=+3.5, west at x=-4.5, east at x=+4.5 for z in [0, +3.5])
            Vector3[] posts =
            {
                new Vector3(-4.5f, 0f, 3.5f), new Vector3(4.5f, 0f, 3.5f),
                new Vector3(-4.5f, 0f, -3.5f), new Vector3(4.5f, 0f, 0f),
                new Vector3(-2.25f, 0f, 3.5f), new Vector3(0f, 0f, 3.5f), new Vector3(2.25f, 0f, 3.5f),
                new Vector3(-4.5f, 0f, -1.15f), new Vector3(-4.5f, 0f, 1.15f), new Vector3(4.5f, 0f, 1.75f)
            };
            for (int i = 0; i < posts.Length; i++)
            {
                float s = i < 4 ? 0.38f : 0.28f;
                k.Box(_woodDark, posts[i] + new Vector3(0f, 1.32f, 0f), new Vector3(s, 2.64f, s), 0.025f);
            }

            // North wall (z = +3.5, thickness 0.4, full width)
            k.Box(_woodDark, new Vector3(0f, 0.42f, 3.5f), new Vector3(8.56f, 0.84f, 0.36f), 0.02f);
            k.Box(_woodDark, new Vector3(0f, 2.48f, 3.5f), new Vector3(8.92f, 0.24f, 0.38f), 0.02f);
            k.Box(_sack, new Vector3(-2.9f, 1.6f, 3.5f), new Vector3(2.8f, 1.56f, 0.24f), 0.015f);
            k.Box(_sack, new Vector3(2.3f, 1.6f, 3.5f), new Vector3(4.0f, 1.56f, 0.24f), 0.015f);
            k.Box(_sack, new Vector3(-0.4f, 2.16f, 3.5f), new Vector3(1.5f, 0.44f, 0.24f), 0.015f);
            for (int i = 0; i < 7; i++)
            {
                float x = -3.8f + i * 1.26f;
                if (Mathf.Abs(x + 0.4f) < 0.72f) continue;
                k.Box(_woodLight, new Vector3(x, 1.6f, 3.34f), new Vector3(0.08f, 1.52f, 0.06f), 0.015f);
            }

            // Window _winCat in the north wall facing -Z
            k.Box(_woodDark, new Vector3(-0.4f, 1.5f, 3.45f), new Vector3(1.24f, 1.04f, 0.3f), 0.02f);
            k.Picture(_winCat, new Vector3(-0.4f, 1.5f, 3.29f), 1.08f, 0.88f);
            k.Box(_woodLight, new Vector3(-0.4f, 0.99f, 3.26f), new Vector3(1.36f, 0.08f, 0.16f), 0.015f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(DistrictBuilder._teal, new Vector3(-0.4f + s * 0.76f, 1.5f, 3.22f), new Vector3(0.42f, 0.9f, 0.05f), 0.015f, Quaternion.Euler(0f, s * 24f, 0f));

            // West wall (x = -4.5, thickness 0.4, full depth)
            k.Box(_woodDark, new Vector3(-4.5f, 0.42f, 0f), new Vector3(0.36f, 0.84f, 6.56f), 0.02f);
            k.Box(_woodDark, new Vector3(-4.5f, 2.48f, 0f), new Vector3(0.38f, 0.24f, 6.96f), 0.02f);
            k.Box(_sack, new Vector3(-4.5f, 1.6f, 0f), new Vector3(0.24f, 1.56f, 6.56f), 0.015f);
            for (int i = 0; i < 5; i++)
                k.Box(_woodLight, new Vector3(-4.34f, 1.6f, -2.5f + i * 1.25f), new Vector3(0.06f, 1.52f, 0.08f), 0.015f);
            k.Picture(_posters[0], new Vector3(-4.29f, 1.52f, -1.9f), 0.68f, 0.96f, Quaternion.Euler(0f, -90f, 3f));

            // East wall (x = +4.5, thickness 0.4, z from 0 to +3.5)
            k.Box(_woodDark, new Vector3(4.5f, 0.42f, 1.75f), new Vector3(0.36f, 0.84f, 3.06f), 0.02f);
            k.Box(_woodDark, new Vector3(4.5f, 2.48f, 1.75f), new Vector3(0.38f, 0.24f, 3.46f), 0.02f);
            k.Box(_sack, new Vector3(4.5f, 1.6f, 1.75f), new Vector3(0.24f, 1.56f, 3.06f), 0.015f);
            for (int i = 0; i < 3; i++)
                k.Box(_woodLight, new Vector3(4.34f, 1.6f, 0.65f + i * 1.1f), new Vector3(0.06f, 1.52f, 0.08f), 0.015f);

            // Bare bamboo rafters from z = 3.8 forward to z = -1.0 and purlins
            for (int i = 0; i < 8; i++)
            {
                float x = -4.2f + i * 1.2f;
                k.Cyl(_woodLight, new Vector3(x, 3.16f, 3.85f), new Vector3(x, 2.58f, -1.0f), 0.042f, 0.036f, 6);
            }
            k.Cyl(_woodDark, new Vector3(-4.55f, 2.74f, 0.35f), new Vector3(4.55f, 2.74f, 0.35f), 0.055f, 0.055f, 6);
            k.Cyl(_woodDark, new Vector3(-4.55f, 2.58f, -0.82f), new Vector3(4.55f, 2.58f, -0.82f), 0.045f, 0.045f, 6);

            // Roof of overlapping thatch (_sack) and patched tin (_rust) over z in [1.0, 4.0]
            Quaternion slope = Quaternion.Euler(-7.5f, 0f, 0f);
            for (int row = 0; row < 4; row++)
            {
                float z = 1.42f + row * 0.72f;
                float y = 2.90f + row * 0.115f;
                for (int col = 0; col < 5; col++)
                {
                    float x = -3.72f + col * 1.86f;
                    bool tin = (row == 1 && (col == 1 || col == 4)) || (row == 2 && col == 3) || (row == 0 && col == 2);
                    Material m = tin ? (col == 4 ? _rustPaint : _rust) : _sack;
                    float h = tin ? 0.05f : 0.10f;
                    float dy = tin ? 0.035f : 0f;
                    k.Box(m, new Vector3(x, y + dy, z), new Vector3(1.88f, h, 0.80f), tin ? 0.015f : 0.04f, slope);
                }
            }
            k.Box(_rust, new Vector3(0f, 3.32f, 3.88f), new Vector3(9.35f, 0.10f, 0.24f), 0.03f);

            // Clay stove with pots, glowing embers (_bulb) and firewood along NW north wall
            Vector3 st = new Vector3(-3.05f, 0.04f, 2.72f);
            k.Box(DistrictBuilder._brick, st + new Vector3(0f, 0.28f, 0f), new Vector3(1.24f, 0.56f, 0.76f), 0.05f);
            k.Box(_earth, st + new Vector3(0f, 0.57f, 0f), new Vector3(1.28f, 0.06f, 0.80f), 0.025f);
            k.Box(_void, st + new Vector3(0f, 0.22f, -0.37f), new Vector3(0.46f, 0.30f, 0.08f), 0.015f);
            k.Ball(_bulb, st + new Vector3(-0.08f, 0.16f, -0.35f), new Vector3(0.18f, 0.12f, 0.12f), 6);
            k.Ball(_bulb, st + new Vector3(0.09f, 0.15f, -0.34f), new Vector3(0.16f, 0.11f, 0.11f), 6);
            k.Cyl(_dark, st + new Vector3(-0.28f, 0.58f, 0f), st + new Vector3(-0.28f, 0.90f, 0f), 0.23f, 0.20f, 10, 0.02f);
            k.Cyl(_woodLight, st + new Vector3(-0.25f, 0.89f, -0.02f), st + new Vector3(-0.25f, 0.94f, -0.02f), 0.22f, 0.16f, 10, 0.01f);
            k.Cyl(_steel, st + new Vector3(0.30f, 0.58f, 0.02f), st + new Vector3(0.30f, 0.84f, 0.02f), 0.20f, 0.21f, 10, 0.015f);
            k.Cyl(_food, st + new Vector3(0.30f, 0.81f, 0.02f), st + new Vector3(0.30f, 0.85f, 0.02f), 0.17f, 0.17f, 10, 0f);
            for (int i = 0; i < 3; i++)
                k.Cyl(_woodDark, st + new Vector3(-0.98f, 0.08f + (i == 2 ? 0.10f : 0f), -0.18f + (i % 2) * 0.16f),
                    st + new Vector3(-0.66f, 0.08f + (i == 2 ? 0.10f : 0f), 0.24f + (i % 2) * 0.12f), 0.055f, 0.05f, 6);

            // Shelf with jars along NE north wall + rice sack below
            for (int l = 0; l < 2; l++)
            {
                float y = 1.24f + l * 0.58f;
                k.Box(_woodLight, new Vector3(1.95f, y, 3.04f), new Vector3(2.25f, 0.05f, 0.42f), 0.015f);
                for (int s = -1; s <= 1; s += 2)
                    k.Box(_woodDark, new Vector3(1.95f + s * 0.85f, y - 0.12f, 3.16f), new Vector3(0.06f, 0.20f, 0.28f), 0.01f);
            }
            Material[] jarMats = { _rustPaint, DistrictBuilder._cream, DistrictBuilder._amber, DistrictBuilder._teal, _earth, _rustPaint };
            for (int j = 0; j < 6; j++)
            {
                float x = 1.08f + (j % 3) * 0.68f + (j / 3) * 0.18f;
                float y = 1.27f + (j / 3) * 0.58f;
                float h = 0.24f + (j % 2) * 0.08f;
                k.Cyl(jarMats[j], new Vector3(x, y, 3.02f), new Vector3(x, y + h, 3.02f), 0.10f, 0.075f, 8, 0.015f);
                k.Cyl(_woodDark, new Vector3(x, y + h, 3.02f), new Vector3(x, y + h + 0.04f, 3.02f), 0.078f, 0.078f, 8, 0.008f);
            }
            k.Box(_sack, new Vector3(1.35f, 0.36f, 2.86f), new Vector3(0.56f, 0.66f, 0.48f), 0.16f, Quaternion.Euler(6f, 12f, 0f));

            // Hammock slung along west wall
            k.Cyl(_sack, new Vector3(-4.30f, 1.48f, -2.35f), new Vector3(-3.68f, 1.12f, -1.78f), 0.02f, 0.02f, 6);
            k.Cyl(_sack, new Vector3(-4.30f, 1.52f, 1.12f), new Vector3(-3.68f, 1.14f, 0.52f), 0.02f, 0.02f, 6);
            float[] hz = { -1.48f, -1.04f, -0.62f, -0.20f, 0.24f };
            float[] hy = { 0.96f, 0.78f, 0.71f, 0.79f, 0.98f };
            float[] hp = { 34f, 14f, 0f, -16f, -34f };
            for (int i = 0; i < 5; i++)
                k.Box(_fabricSage, new Vector3(-3.68f, hy[i], hz[i]), new Vector3(0.84f, 0.06f, 0.54f), 0.025f, Quaternion.Euler(hp[i], 0f, 8f));
            k.Box(_fabricCream, new Vector3(-3.68f, 0.96f, 0.02f), new Vector3(0.52f, 0.14f, 0.30f), 0.05f, Quaternion.Euler(-22f, 6f, 6f));

            // Fishing rods leaning in NE corner
            for (int r = 0; r < 3; r++)
            {
                Vector3 bot = new Vector3(3.55f + r * 0.22f, 0.04f, 2.45f + r * 0.16f);
                Vector3 top = new Vector3(4.12f, 2.32f + r * 0.08f, 3.05f - r * 0.18f);
                k.Cyl(_woodLight, bot, top, 0.022f, 0.008f, 6, 0.004f);
                k.Ball(r == 1 ? DistrictBuilder._red : _brass, Vector3.Lerp(bot, top, 0.22f), Vector3.one * 0.08f, 6);
            }

            // Low floor table with bowls & teapot against east wall
            Vector3 tb = new Vector3(3.38f, 0.04f, 1.15f);
            k.Box(_woodLight, tb + new Vector3(0f, 0.36f, 0f), new Vector3(1.12f, 0.06f, 1.48f), 0.02f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                    k.Box(_woodDark, tb + new Vector3(a * 0.44f, 0.17f, b * 0.62f), new Vector3(0.08f, 0.34f, 0.08f), 0.015f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_woodDark, tb + new Vector3(-0.78f, 0.11f, s * 0.38f), new Vector3(0.32f, 0.22f, 0.32f), 0.02f);
            for (int b = 0; b < 3; b++)
            {
                Vector3 bp = tb + new Vector3(-0.18f + b * 0.22f, 0.39f, -0.34f + (b % 2) * 0.46f);
                k.Cyl(b == 1 ? DistrictBuilder._teal : _ice, bp, bp + Vector3.up * 0.09f, 0.065f, 0.11f, 8, 0.01f);
            }
            k.Ball(_rustPaint, tb + new Vector3(0.24f, 0.47f, 0.34f), new Vector3(0.20f, 0.16f, 0.20f), 8);
            k.Cyl(_brass, tb + new Vector3(0.24f, 0.53f, 0.34f), tb + new Vector3(0.24f, 0.58f, 0.34f), 0.055f, 0.04f, 8, 0.008f);
            DriedFish(k, tb + new Vector3(-0.16f, 0.42f, 0.34f), 0.34f, Quaternion.Euler(90f, 18f, 0f), _steel);

            // Coiled rope near SW entrance
            k.Ring(_sack, new Vector3(-3.72f, 0.09f, -2.92f), Vector3.up, 0.26f, 0.055f, 14);
        }

        private static void Pier(PropKit k, float length)
        {
            float half = length * 0.5f;

            // Longitudinal stringers beneath the planks
            for (int s = -1; s <= 1; s += 2)
                k.Box(_woodDark, new Vector3(s * 0.72f, -0.14f, 0f), new Vector3(0.14f, 0.14f, length - 0.12f), 0.02f);

            // Side pilings (y = -1.6 up to 0.42..0.50) and cross-bearers
            int bays = Mathf.Max(2, Mathf.RoundToInt(length / 2.2f));
            for (int b = 0; b <= bays; b++)
            {
                float z = Mathf.Lerp(-half + 0.35f, half - 0.35f, (float)b / bays);
                k.Box(_woodDark, new Vector3(0f, -0.25f, z), new Vector3(1.88f, 0.12f, 0.12f), 0.015f);
                for (int s = -1; s <= 1; s += 2)
                {
                    int id = b * 7 + (s + 2);
                    float top = V(id, 0.41f, 0.50f);
                    k.Cyl(_woodDark, new Vector3(s * 0.91f, -1.6f, z), new Vector3(s * 0.91f, top, z), 0.092f, 0.084f, 8, 0.015f);
                }
                if (b < bays && b % 2 == 0)
                {
                    float z2 = Mathf.Lerp(-half + 0.35f, half - 0.35f, (float)(b + 1) / bays);
                    k.Cyl(_woodDark, new Vector3(-0.88f, -1.15f, z), new Vector3(0.88f, -0.28f, z2), 0.045f, 0.045f, 6);
                }
            }

            // Uneven deck boards, walking surface right at y = 0, with one board missing
            int planks = Mathf.Max(4, Mathf.RoundToInt(length / 0.32f));
            int missing = planks / 2 + 1;
            float step = length / planks;
            for (int i = 0; i < planks; i++)
            {
                if (i == missing) continue;
                float z = -half + (i + 0.5f) * step;
                float w = V(i * 11 + 3, 1.88f, 2.00f);
                float d = Mathf.Min(step - 0.03f, V(i * 13 + 5, 0.24f, 0.28f));
                float thick = 0.064f;
                float yaw = V(i * 17 + 1, -2.2f, 2.2f);
                float roll = V(i * 19 + 2, -0.9f, 0.9f);
                float xOff = V(i * 23 + 7, -0.03f, 0.03f);
                Material m = i % 5 == 0 ? _woodDark : i % 3 == 1 ? _woodFloor : _woodLight;
                k.Box(m, new Vector3(xOff, -thick * 0.5f, z), new Vector3(w, thick, d), 0.015f, Quaternion.Euler(0f, yaw, roll));
            }

            // Rubber tyre fenders hanging along the sides + mooring rope
            for (int f = 0; f < 4; f++)
            {
                int side = f % 2 == 0 ? -1 : 1;
                float z = Mathf.Lerp(-half + 1.4f, half - 1.4f, f / 3f);
                float y = V(f * 31 + 9, -0.44f, -0.32f);
                k.Ring(_rubber, new Vector3(side * 1.03f, y, z), Vector3.right, 0.22f, 0.07f, 14);
                k.Cyl(_sack, new Vector3(side * 0.96f, y + 0.20f, z), new Vector3(side * 0.91f, 0.22f, z), 0.018f, 0.018f, 6);
            }
            k.Ring(_sack, new Vector3(0.91f, 0.28f, half - 0.35f), Vector3.up, 0.115f, 0.028f, 14);
            k.Box(_rust, new Vector3(-0.82f, 0.025f, half - 1.15f), new Vector3(0.10f, 0.05f, 0.34f), 0.015f);
        }

        private static void RowBoat(PropKit k, Material paint)
        {
            // Hull stations from stern (z = -2.35) to tapered bow (z = +2.42): (z, halfWidthBottom, halfWidthTop, gunwaleY)
            float[] zs = { -2.35f, -0.55f, 0.95f, 2.38f };
            float[] wb = { 0.54f, 0.64f, 0.44f, 0.04f };
            float[] wt = { 0.74f, 0.90f, 0.68f, 0.08f };
            float[] hy = { 0.58f, 0.54f, 0.62f, 0.74f };

            // Keel and tapered bottom floorboards
            k.Box(_woodDark, new Vector3(0f, 0.04f, -0.05f), new Vector3(0.14f, 0.08f, 4.58f), 0.015f);
            for (int i = 0; i < 14; i++)
            {
                float z = -2.20f + i * 0.32f;
                float t = z < -0.55f ? Mathf.InverseLerp(-2.35f, -0.55f, z) : z < 0.95f ? Mathf.InverseLerp(-0.55f, 0.95f, z) : Mathf.InverseLerp(0.95f, 2.38f, z);
                float hw = z < -0.55f ? Mathf.Lerp(wb[0], wb[1], t) : z < 0.95f ? Mathf.Lerp(wb[1], wb[2], t) : Mathf.Lerp(wb[2], wb[3], t);
                if (hw < 0.10f) continue;
                k.Box(i % 2 == 0 ? _woodFloor : _woodDark, new Vector3(0f, 0.09f, z), new Vector3(hw * 2f - 0.04f, 0.045f, 0.29f), 0.01f);
            }

            // Stern transom, fore bulkhead, and tapered bow prow built with Prisms
            k.Prism(paint, new[] { new Vector2(-0.56f, 0.06f), new Vector2(0.56f, 0.06f), new Vector2(0.76f, 0.58f), new Vector2(-0.76f, 0.58f) }, -2.35f, 0.09f, 0.015f);
            k.Prism(_woodDark, new[] { new Vector2(-0.24f, 0.09f), new Vector2(0.24f, 0.09f), new Vector2(0.45f, 0.63f), new Vector2(-0.45f, 0.63f) }, 1.62f, 0.07f, 0.015f);
            k.Prism(paint, new[] { new Vector2(-0.05f, 0.12f), new Vector2(0.05f, 0.12f), new Vector2(0.19f, 0.72f), new Vector2(-0.19f, 0.72f) }, 2.22f, 0.34f, 0.015f);
            k.Box(_woodDark, new Vector3(0f, 0.44f, 2.39f), new Vector3(0.09f, 0.66f, 0.12f), 0.02f, Quaternion.Euler(12f, 0f, 0f));

            // Flared & tapered hull sides (lower strake, upper strake, gunwale rail)
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < 3; i++)
                {
                    float h0 = hy[i], h1 = hy[i + 1];
                    Vector3 loA = new Vector3(s * Mathf.Lerp(wb[i], wt[i], 0.28f), Mathf.Lerp(0.08f, h0, 0.28f), zs[i]);
                    Vector3 loB = new Vector3(s * Mathf.Lerp(wb[i + 1], wt[i + 1], 0.28f), Mathf.Lerp(0.10f, h1, 0.28f), zs[i + 1]);
                    Vector3 hiA = new Vector3(s * Mathf.Lerp(wb[i], wt[i], 0.76f), Mathf.Lerp(0.08f, h0, 0.76f), zs[i]);
                    Vector3 hiB = new Vector3(s * Mathf.Lerp(wb[i + 1], wt[i + 1], 0.76f), Mathf.Lerp(0.10f, h1, 0.76f), zs[i + 1]);
                    Vector3 topA = new Vector3(s * wt[i], h0, zs[i]);
                    Vector3 topB = new Vector3(s * wt[i + 1], h1, zs[i + 1]);
                    float flare = -s * (i == 2 ? 15f : 18f);
                    BoatStrake(k, _woodDark, loA, loB, 0.27f, 0.07f, flare);
                    BoatStrake(k, paint, hiA, hiB, 0.29f, 0.07f, flare);
                    BoatStrake(k, _woodLight, topA, topB, 0.07f, 0.09f, 0f);
                }
                // Traditional painted boat eyes near the bow
                k.Ball(DistrictBuilder._cream, new Vector3(s * 0.42f, 0.56f, 1.72f), new Vector3(0.05f, 0.10f, 0.16f), 6);
                k.Ball(DistrictBuilder._black, new Vector3(s * 0.44f, 0.56f, 1.73f), new Vector3(0.04f, 0.05f, 0.07f), 6);
            }

            // Small bow deck and three wooden seats (thwarts)
            k.Box(_woodLight, new Vector3(0f, 0.65f, 1.88f), new Vector3(0.56f, 0.05f, 0.54f), 0.015f);
            k.Box(_woodLight, new Vector3(0f, 0.40f, -1.92f), new Vector3(1.36f, 0.06f, 0.42f), 0.015f);
            k.Box(_woodLight, new Vector3(0f, 0.37f, -0.35f), new Vector3(1.56f, 0.06f, 0.36f), 0.015f);
            k.Box(_woodLight, new Vector3(0f, 0.42f, 1.05f), new Vector3(1.16f, 0.06f, 0.34f), 0.015f);

            // Fishing net bunched in the forward well with cork floats
            k.Box(_fabricSage, new Vector3(-0.18f, 0.24f, 0.44f), new Vector3(0.68f, 0.26f, 0.66f), 0.11f, Quaternion.Euler(4f, 16f, 0f));
            k.Ball(_sack, new Vector3(0.10f, 0.28f, 0.62f), new Vector3(0.42f, 0.26f, 0.44f), 8);
            for (int c = 0; c < 4; c++)
                k.Ball(DistrictBuilder._amber, new Vector3(-0.40f + c * 0.20f, 0.36f, 0.20f + (c % 2) * 0.16f), Vector3.one * 0.08f, 6);

            // Pair of wooden oars resting across the seats
            for (int o = 0; o < 2; o++)
            {
                float s = o == 0 ? -1f : 1f;
                Vector3 grip = new Vector3(s * 0.42f, 0.44f, 0.92f);
                Vector3 neck = new Vector3(s * 0.54f, 0.45f, -1.42f);
                k.Cyl(_woodLight, grip, neck, 0.025f, 0.025f, 8, 0.005f);
                k.Box(o == 0 ? paint : _woodLight, new Vector3(s * 0.56f, 0.45f, -1.78f), new Vector3(0.16f, 0.028f, 0.72f), 0.01f, Quaternion.Euler(0f, s * 3f, 0f));
            }

            // Bucket on the aft floor with water and a fish
            Vector3 bk = new Vector3(0.24f, 0.11f, -1.16f);
            k.Cyl(DistrictBuilder._teal, bk, bk + Vector3.up * 0.30f, 0.14f, 0.18f, 10, 0.012f);
            k.Cyl(_pond, bk + Vector3.up * 0.24f, bk + Vector3.up * 0.27f, 0.155f, 0.155f, 10, 0f);
            k.Ring(_steel, bk + Vector3.up * 0.30f, Vector3.up, 0.18f, 0.014f, 14);
            DriedFish(k, bk + new Vector3(0.02f, 0.31f, -0.02f), 0.28f, Quaternion.Euler(-40f, 25f, 0f), _steel);

            // Coiled mooring rope at the bow
            k.Ring(_sack, new Vector3(0f, 0.70f, 1.88f), Vector3.up, 0.14f, 0.032f, 14);
        }

        private static void FishRack(PropKit k)
        {
            // Bamboo A-frame trestles at x = -1.12 and +1.12 (total length 2.6 m, height 1.5 m)
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * 1.12f;
                k.Cyl(_woodLight, new Vector3(x, 0f, -0.44f), new Vector3(x, 1.48f, 0.04f), 0.038f, 0.032f, 8, 0.008f);
                k.Cyl(_woodLight, new Vector3(x, 0f, 0.44f), new Vector3(x, 1.48f, -0.04f), 0.038f, 0.032f, 8, 0.008f);
                k.Cyl(_woodDark, new Vector3(x, 0.56f, -0.34f), new Vector3(x, 0.56f, 0.34f), 0.028f, 0.028f, 6, 0.006f);
                k.Cyl(_woodDark, new Vector3(x, 1.38f, -0.06f), new Vector3(x, 1.38f, 0.06f), 0.048f, 0.048f, 6, 0.006f);
            }

            // Top ridge pole and mid hanging pole
            k.Cyl(_woodLight, new Vector3(-1.30f, 1.41f, 0f), new Vector3(1.30f, 1.41f, 0f), 0.036f, 0.034f, 8, 0.008f);
            k.Cyl(_woodLight, new Vector3(-1.26f, 1.00f, -0.17f), new Vector3(1.26f, 1.00f, -0.17f), 0.028f, 0.026f, 8, 0.006f);

            // Slatted bamboo drying tray at y = 0.59 (easy to read from the 52-deg camera)
            for (int s = -1; s <= 1; s += 2)
                k.Cyl(_woodDark, new Vector3(-1.18f, 0.59f, s * 0.28f), new Vector3(1.18f, 0.59f, s * 0.28f), 0.024f, 0.024f, 6, 0.005f);
            for (int i = 0; i < 9; i++)
                k.Box(_sack, new Vector3(-1.00f + i * 0.25f, 0.62f, 0f), new Vector3(0.21f, 0.022f, 0.62f), 0.006f);

            // Top row of 7 hanging drying fish
            for (int i = 0; i < 7; i++)
            {
                float x = -0.96f + i * 0.32f;
                float drop = V(i * 11 + 2, 0.16f, 0.22f);
                float yaw = V(i * 13 + 7, -18f, 18f);
                k.Cyl(_sack, new Vector3(x, 1.41f, 0f), new Vector3(x, 1.41f - drop, 0f), 0.007f, 0.007f, 5, 0.002f);
                Material m = i % 3 == 0 ? _steel : i % 3 == 1 ? _ice : _fabricBlue;
                DriedFish(k, new Vector3(x, 1.24f - drop * 0.5f, 0f), V(i * 17, 0.28f, 0.35f), Quaternion.Euler(90f, yaw, 90f), m);
            }

            // Middle row of 6 hanging fish on the -Z side
            for (int i = 0; i < 6; i++)
            {
                float x = -0.82f + i * 0.33f;
                float drop = V(i * 19 + 4, 0.13f, 0.18f);
                float yaw = V(i * 23 + 1, -22f, 22f);
                k.Cyl(_sack, new Vector3(x, 1.00f, -0.17f), new Vector3(x, 1.00f - drop, -0.17f), 0.007f, 0.007f, 5, 0.002f);
                Material m = i % 2 == 0 ? _paper : _steel;
                DriedFish(k, new Vector3(x, 0.86f - drop * 0.5f, -0.17f), V(i * 29, 0.25f, 0.31f), Quaternion.Euler(90f, yaw, 90f), m);
            }

            // Flat split fish drying on the lower bamboo tray
            for (int i = 0; i < 5; i++)
            {
                float x = -0.80f + i * 0.40f;
                float z = V(i * 31 + 3, -0.06f, 0.08f);
                DriedFish(k, new Vector3(x, 0.655f, z), 0.32f, Quaternion.Euler(0f, V(i * 37, -14f, 14f), 0f), i % 2 == 0 ? _fabricCream : _paper);
            }
        }

        private static void FishBasket(PropKit k, int i)
        {
            // Round woven basket 0.7 m across (radius 0.35 m)
            k.Hollow(_sack, new Vector3(0f, 0.02f, 0f), new Vector3(0f, 0.34f, 0f), 0.31f, 0.26f, 14);
            k.Cyl(_earth, new Vector3(0f, 0.01f, 0f), new Vector3(0f, 0.22f, 0f), 0.27f, 0.27f, 12, 0.008f);
            k.Ring(_woodLight, new Vector3(0f, 0.35f, 0f), Vector3.up, 0.305f, 0.032f, 16);
            k.Ring(_woodDark, new Vector3(0f, 0.19f, 0f), Vector3.up, 0.315f, 0.016f, 14);
            k.Ring(_woodDark, new Vector3(0f, 0.06f, 0f), Vector3.up, 0.312f, 0.016f, 14);
            for (int r = 0; r < 8; r++)
            {
                float a = r * Mathf.PI * 0.25f + V(i * 7, 0f, 0.4f);
                Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.315f;
                k.Cyl(_woodLight, d + Vector3.up * 0.03f, d + Vector3.up * 0.34f, 0.012f, 0.012f, 5, 0.003f);
            }
            for (int s = -1; s <= 1; s += 2)
                k.Ring(_woodDark, new Vector3(s * 0.31f, 0.36f, 0f), Vector3.forward, 0.065f, 0.016f, 10);

            // Wet leaves & heaped fish peeking out of the top
            k.Cyl(_leaf, new Vector3(0f, 0.23f, 0f), new Vector3(0f, 0.25f, 0f), 0.24f, 0.24f, 10, 0f);
            for (int f = 0; f < 5; f++)
            {
                float ang = f * 72f + V(i * 13 + f, -20f, 20f);
                float rad = V(i * 17 + f, 0.03f, 0.11f);
                float rx = Mathf.Cos(ang * Mathf.Deg2Rad) * rad;
                float rz = Mathf.Sin(ang * Mathf.Deg2Rad) * rad;
                float y = 0.29f + (f % 2) * 0.055f;
                Quaternion rot = Quaternion.Euler(V(i * 19 + f, -38f, -12f), ang + 30f, V(i * 23 + f, -20f, 20f));
                Material m = f % 3 == 0 ? _steel : f % 3 == 1 ? _ice : _fabricBlue;
                DriedFish(k, new Vector3(rx, y, rz), V(i * 29 + f, 0.28f, 0.36f), rot, m);
            }
        }

        private static void CatBox(PropKit k)
        {
            // Open cardboard box (within 0.9 m footprint) lined with a soft blanket
            Vector3 c = new Vector3(-0.06f, 0f, 0.08f);
            float w = 0.68f, d = 0.60f, h = 0.36f;
            k.Box(_card, c + new Vector3(0f, 0.02f, 0f), new Vector3(w, 0.035f, d), 0.008f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_card, c + new Vector3(s * (w * 0.5f - 0.015f), h * 0.5f, 0f), new Vector3(0.03f, h, d), 0.008f);
                k.Box(_card, c + new Vector3(0f, h * 0.5f, s * (d * 0.5f - 0.015f)), new Vector3(w - 0.06f, h, 0.03f), 0.008f);
                // Open top flaps angled outward
                k.Box(_card, c + new Vector3(s * (w * 0.5f + 0.09f), h - 0.02f, 0f), new Vector3(0.22f, 0.022f, d - 0.04f), 0.006f, Quaternion.Euler(0f, 0f, s * -34f));
                k.Box(_card, c + new Vector3(0f, h - 0.01f, s * (d * 0.5f + 0.08f)), new Vector3(w - 0.04f, 0.022f, 0.20f), 0.006f, Quaternion.Euler(s * 36f, 0f, 0f));
            }
            k.Picture(_stencilPaw, c + new Vector3(0f, 0.18f, -d * 0.5f - 0.008f), 0.22f, 0.22f);

            // Cosy blanket lining the inside and draped over the front lip
            k.Box(_fabricRust, c + new Vector3(0f, 0.10f, 0.02f), new Vector3(w - 0.09f, 0.14f, d - 0.09f), 0.06f);
            k.Box(_fabricCream, c + new Vector3(-0.08f, 0.19f, 0.10f), new Vector3(0.38f, 0.10f, 0.30f), 0.045f, Quaternion.Euler(6f, 14f, 0f));
            k.Box(_fabricRust, c + new Vector3(0.06f, 0.26f, -d * 0.5f - 0.01f), new Vector3(0.28f, 0.22f, 0.07f), 0.03f, Quaternion.Euler(18f, -6f, 0f));

            // Fish bone lying beside the front-east corner
            Vector3 fb = new Vector3(0.26f, 0.02f, -0.33f);
            Quaternion fRot = Quaternion.Euler(0f, 28f, 0f);
            k.Cyl(_paper, fb + fRot * new Vector3(-0.12f, 0f, 0f), fb + fRot * new Vector3(0.11f, 0f, 0f), 0.012f, 0.01f, 6, 0.003f);
            for (int r = -1; r <= 1; r++)
                k.Cyl(_paper, fb + fRot * new Vector3(r * 0.045f, 0f, -0.055f), fb + fRot * new Vector3(r * 0.045f, 0f, 0.055f), 0.009f, 0.009f, 5, 0.002f);
            k.Ball(_paper, fb + fRot * new Vector3(-0.13f, 0.006f, 0f), new Vector3(0.07f, 0.045f, 0.065f), 6);
            k.Box(_paper, fb + fRot * new Vector3(0.13f, 0f, 0f), new Vector3(0.05f, 0.016f, 0.075f), 0.005f, fRot * Quaternion.Euler(0f, 45f, 0f));

            // Ball of wool with a loose strand beside the front-west corner
            Vector3 wl = new Vector3(-0.24f, 0.10f, -0.34f);
            k.Ball(DistrictBuilder._red, wl, Vector3.one * 0.19f, 8);
            k.Ring(_fabricRust, wl, new Vector3(0.7f, 0.6f, 0.3f).normalized, 0.088f, 0.016f, 14);
            k.Ring(DistrictBuilder._red, wl, new Vector3(-0.5f, 0.5f, 0.7f).normalized, 0.088f, 0.015f, 14);
            k.Tube(DistrictBuilder._red, 0.012f, wl + new Vector3(0.08f, -0.08f, 0.02f), wl + new Vector3(0.18f, -0.085f, -0.05f), wl + new Vector3(0.28f, -0.085f, 0.04f));
        }

        private static void Shrine(PropKit k)
        {
            // Stepped stone footing and post (total height 1.58 <= 1.6 m)
            k.Box(DistrictBuilder._wall, new Vector3(0f, 0.05f, 0f), new Vector3(0.56f, 0.10f, 0.56f), 0.025f);
            k.Box(DistrictBuilder._wall, new Vector3(0f, 0.14f, 0f), new Vector3(0.42f, 0.10f, 0.42f), 0.02f);
            k.Box(DistrictBuilder._wall, new Vector3(0f, 0.52f, 0f), new Vector3(0.19f, 0.68f, 0.19f), 0.02f);
            k.Box(DistrictBuilder._red, new Vector3(0f, 0.82f, 0f), new Vector3(0.26f, 0.08f, 0.26f), 0.015f);

            // Altar shelf extending forward to -Z
            k.Box(_woodDark, new Vector3(0f, 0.90f, -0.02f), new Vector3(0.82f, 0.08f, 0.72f), 0.02f);
            k.Box(DistrictBuilder._red, new Vector3(0f, 0.87f, -0.02f), new Vector3(0.76f, 0.05f, 0.66f), 0.015f);

            // Open-fronted miniature spirit house
            k.Box(DistrictBuilder._red, new Vector3(0f, 1.15f, 0.26f), new Vector3(0.64f, 0.44f, 0.06f), 0.015f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(DistrictBuilder._red, new Vector3(s * 0.30f, 1.15f, 0.08f), new Vector3(0.06f, 0.44f, 0.38f), 0.015f);
                k.Cyl(_brass, new Vector3(s * 0.32f, 0.94f, -0.14f), new Vector3(s * 0.32f, 1.38f, -0.14f), 0.026f, 0.024f, 8, 0.006f);
            }

            // Tiered Vietnamese pitched roof (peaks at y = 1.58)
            k.Box(_woodDark, new Vector3(0f, 1.38f, 0.04f), new Vector3(0.84f, 0.06f, 0.64f), 0.015f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_rustPaint, new Vector3(0f, 1.47f, 0.04f + s * 0.16f), new Vector3(0.92f, 0.06f, 0.42f), 0.015f, Quaternion.Euler(s * 24f, 0f, 0f));
            k.Box(DistrictBuilder._amber, new Vector3(0f, 1.56f, 0.04f), new Vector3(0.96f, 0.06f, 0.08f), 0.02f);

            // Waving lucky cat inside the shrine facing -Z
            Vector3 cat = new Vector3(0f, 0.94f, 0.08f);
            k.Box(_fabricRust, cat + new Vector3(0f, 0.025f, 0f), new Vector3(0.24f, 0.05f, 0.22f), 0.02f);
            k.Ball(_ice, cat + new Vector3(0f, 0.13f, 0f), new Vector3(0.17f, 0.19f, 0.15f), 8);
            k.Ball(_ice, cat + new Vector3(0f, 0.25f, -0.01f), new Vector3(0.15f, 0.13f, 0.14f), 8);
            for (int s = -1; s <= 1; s += 2)
                k.Box(DistrictBuilder._red, cat + new Vector3(s * 0.045f, 0.32f, -0.01f), new Vector3(0.045f, 0.055f, 0.03f), 0.01f, Quaternion.Euler(0f, 0f, s * -16f));
            k.Ring(DistrictBuilder._red, cat + new Vector3(0f, 0.195f, -0.01f), Vector3.up, 0.062f, 0.013f, 12);
            k.Ball(_brass, cat + new Vector3(0f, 0.185f, -0.072f), Vector3.one * 0.038f, 6);
            k.Cyl(_ice, cat + new Vector3(-0.07f, 0.15f, -0.02f), cat + new Vector3(-0.105f, 0.27f, -0.06f), 0.026f, 0.022f, 6, 0.008f);
            k.Cyl(_brass, cat + new Vector3(0.055f, 0.14f, -0.075f), cat + new Vector3(0.055f, 0.14f, -0.095f), 0.036f, 0.036f, 8, 0.005f);

            // Red glowing lantern (_tail) hanging from the front-east eave
            Vector3 lan = new Vector3(0.36f, 1.22f, -0.22f);
            k.Cyl(_dark, lan + Vector3.up * 0.09f, lan + Vector3.up * 0.18f, 0.01f, 0.01f, 6, 0.002f);
            k.Ball(_tail, lan, new Vector3(0.13f, 0.17f, 0.13f), 8);
            k.Cyl(_dark, lan + Vector3.up * 0.075f, lan + Vector3.up * 0.10f, 0.048f, 0.042f, 8, 0.005f);
            k.Cyl(_dark, lan + Vector3.down * 0.10f, lan + Vector3.down * 0.075f, 0.042f, 0.048f, 8, 0.005f);
            k.Cyl(_brass, lan + Vector3.down * 0.17f, lan + Vector3.down * 0.10f, 0.014f, 0.010f, 6, 0.003f);

            // Offerings on the front ledge: rice/food bowl, amber oranges, incense cup
            k.Cyl(_ice, new Vector3(-0.22f, 0.94f, -0.23f), new Vector3(-0.22f, 1.02f, -0.23f), 0.065f, 0.095f, 10, 0.008f);
            k.Ball(_food, new Vector3(-0.22f, 1.03f, -0.23f), new Vector3(0.15f, 0.08f, 0.15f), 7);
            k.Cyl(_ice, new Vector3(0.19f, 0.94f, -0.23f), new Vector3(0.19f, 0.97f, -0.23f), 0.095f, 0.11f, 10, 0.006f);
            k.Ball(DistrictBuilder._amber, new Vector3(0.155f, 1.00f, -0.21f), Vector3.one * 0.075f, 6);
            k.Ball(DistrictBuilder._amber, new Vector3(0.225f, 1.00f, -0.21f), Vector3.one * 0.075f, 6);
            k.Ball(DistrictBuilder._amber, new Vector3(0.19f, 1.00f, -0.265f), Vector3.one * 0.075f, 6);
            k.Ball(DistrictBuilder._amber, new Vector3(0.19f, 1.055f, -0.23f), Vector3.one * 0.072f, 6);
            k.Cyl(_brass, new Vector3(0f, 0.94f, -0.25f), new Vector3(0f, 1.02f, -0.25f), 0.042f, 0.052f, 8, 0.006f);
            for (int j = -1; j <= 1; j++)
                k.Cyl(_woodDark, new Vector3(j * 0.012f, 1.01f, -0.25f), new Vector3(j * 0.025f, 1.14f, -0.26f), 0.005f, 0.005f, 5, 0.001f);
        }

        private static void StormLantern(PropKit k)
        {
            // Post 2.3 m high with stone base collar and iron bands
            k.Cyl(DistrictBuilder._wall, new Vector3(0f, 0f, 0f), new Vector3(0f, 0.24f, 0f), 0.16f, 0.13f, 10, 0.02f);
            k.Cyl(_woodDark, new Vector3(0f, 0.22f, 0f), new Vector3(0f, 2.30f, 0f), 0.082f, 0.068f, 10, 0.015f);
            k.Cyl(_rust, new Vector3(0f, 2.26f, 0f), new Vector3(0f, 2.32f, 0f), 0.082f, 0.05f, 10, 0.01f);
            k.Ring(_dark, new Vector3(0f, 0.90f, 0f), Vector3.up, 0.079f, 0.014f, 12);
            k.Ring(_dark, new Vector3(0f, 1.75f, 0f), Vector3.up, 0.074f, 0.014f, 12);

            // Cantilever arm toward -Z and diagonal brace
            k.Box(_woodDark, new Vector3(0f, 2.22f, -0.24f), new Vector3(0.085f, 0.09f, 0.62f), 0.018f);
            k.Cyl(_woodDark, new Vector3(0f, 1.80f, -0.06f), new Vector3(0f, 2.20f, -0.36f), 0.032f, 0.030f, 8, 0.006f);
            k.Cyl(_dark, new Vector3(0f, 2.13f, -0.45f), new Vector3(0f, 2.24f, -0.45f), 0.012f, 0.012f, 6, 0.003f);

            // Hanging storm lantern centered at exactly (0, 2.0, -0.45)
            Vector3 c = new Vector3(0f, 2.0f, -0.45f);
            k.Ball(_bulb, c, new Vector3(0.115f, 0.145f, 0.115f), 8);
            // Glass chimney collars top & bottom so the glowing bulb remains bright through the cage
            k.Hollow(_glass, c + Vector3.up * 0.052f, c + Vector3.up * 0.088f, 0.078f, 0.062f, 10);
            k.Hollow(_glass, c + Vector3.down * 0.088f, c + Vector3.down * 0.052f, 0.078f, 0.062f, 10);
            // Lantern hood and oil base
            k.Cyl(_rust, c + Vector3.up * 0.085f, c + Vector3.up * 0.145f, 0.135f, 0.045f, 12, 0.01f);
            k.Cyl(_dark, c + Vector3.down * 0.155f, c + Vector3.down * 0.085f, 0.115f, 0.088f, 12, 0.012f);
            // Wire cage around the bulb
            k.Ring(_dark, c + Vector3.up * 0.045f, Vector3.up, 0.096f, 0.010f, 14);
            k.Ring(_dark, c + Vector3.down * 0.045f, Vector3.up, 0.096f, 0.010f, 14);
            for (int i = 0; i < 4; i++)
            {
                float a = (i * 90f + 45f) * Mathf.Deg2Rad;
                Vector3 r = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.096f;
                k.Cyl(_dark, c + r + Vector3.down * 0.09f, c + r + Vector3.up * 0.09f, 0.009f, 0.009f, 5, 0.002f);
            }
        }

        private static void OldWell(PropKit k)
        {
            // Stone well shaft (<= 1.8 m across) with dark water inside
            k.Hollow(DistrictBuilder._wall, new Vector3(0f, 0f, 0f), new Vector3(0f, 0.76f, 0f), 0.78f, 0.56f, 14);
            k.Cyl(_pond, new Vector3(0f, 0.22f, 0f), new Vector3(0f, 0.25f, 0f), 0.56f, 0.56f, 14, 0f);
            for (int i = 0; i < 10; i++)
            {
                float ang = i * 36f;
                Quaternion rot = Quaternion.Euler(0f, ang, 0f);
                Vector3 p = rot * new Vector3(0f, 0.80f + (i % 2) * 0.012f, 0.67f);
                k.Box(i % 3 == 0 ? _earth : DistrictBuilder._wall, p, new Vector3(0.42f, 0.11f, 0.30f), 0.03f, rot);
            }

            // Moss patches around the base and stone coping
            Vector3[] moss =
            {
                new Vector3(-0.76f, 0.08f, -0.22f), new Vector3(0.68f, 0.09f, -0.44f),
                new Vector3(-0.24f, 0.07f, -0.78f), new Vector3(0.54f, 0.86f, -0.44f),
                new Vector3(-0.56f, 0.86f, 0.36f), new Vector3(0.18f, 0.85f, 0.66f)
            };
            for (int m = 0; m < moss.Length; m++)
                k.Ball(m % 2 == 0 ? _leaf : _leafWarm, moss[m], new Vector3(0.28f, 0.12f, 0.24f), 6);

            // Timber A-frame roof posts and windlass roller with crank
            for (int s = -1; s <= 1; s += 2)
                k.Box(_woodDark, new Vector3(s * 0.74f, 1.38f, 0f), new Vector3(0.12f, 1.36f, 0.14f), 0.02f);
            k.Cyl(_woodLight, new Vector3(-0.74f, 1.48f, 0f), new Vector3(0.74f, 1.48f, 0f), 0.068f, 0.068f, 10, 0.01f);
            k.Ring(_sack, new Vector3(-0.14f, 1.48f, 0f), Vector3.right, 0.082f, 0.028f, 14);
            k.Ring(_sack, new Vector3(-0.22f, 1.48f, 0f), Vector3.right, 0.082f, 0.028f, 14);
            k.Tube(_rust, 0.018f, new Vector3(0.74f, 1.48f, 0f), new Vector3(0.88f, 1.48f, 0f), new Vector3(0.88f, 1.28f, 0f), new Vector3(0.98f, 1.28f, 0f));

            // Compact pitched roof over the well
            k.Box(_woodDark, new Vector3(0f, 2.02f, 0f), new Vector3(1.66f, 0.08f, 0.14f), 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_sack, new Vector3(0f, 2.16f, s * 0.30f), new Vector3(1.74f, 0.08f, 0.72f), 0.025f, Quaternion.Euler(s * 28f, 0f, 0f));
                k.Box(_rust, new Vector3(s * 0.38f, 2.21f, s * 0.28f), new Vector3(0.56f, 0.04f, 0.66f), 0.012f, Quaternion.Euler(s * 28f, 0f, 0f));
            }
            k.Box(_woodDark, new Vector3(0f, 2.34f, 0f), new Vector3(1.78f, 0.08f, 0.12f), 0.02f);
            k.Ball(_leaf, new Vector3(-0.46f, 2.26f, -0.24f), new Vector3(0.32f, 0.09f, 0.22f), 6);

            // Wooden bucket resting on the front-west rim with rope to the windlass
            Vector3 bk = new Vector3(-0.34f, 0.85f, -0.58f);
            k.Cyl(_woodLight, bk, bk + Vector3.up * 0.30f, 0.13f, 0.165f, 10, 0.012f);
            k.Cyl(_pond, bk + Vector3.up * 0.25f, bk + Vector3.up * 0.28f, 0.14f, 0.14f, 10, 0f);
            k.Ring(_dark, bk + Vector3.up * 0.10f, Vector3.up, 0.148f, 0.012f, 12);
            k.Ring(_dark, bk + Vector3.up * 0.25f, Vector3.up, 0.164f, 0.012f, 12);
            k.Cyl(_sack, bk + Vector3.up * 0.30f, new Vector3(-0.18f, 1.48f, -0.08f), 0.014f, 0.014f, 6, 0.003f);
        }

        // ------------------------------------------------------------------ forest & shore foliage

        private static void Ferns(PropKit k, int i)
        {
            // 9 bent fronds x 3 thin flat boxes = 648 vertices (<= 700), <= 1.1 m across, <= 0.55 m high
            for (int f = 0; f < 9; f++)
            {
                bool inner = f % 3 == 0;
                float yaw = f * 40f + V(i * 19 + f * 7, -14f, 14f);
                float scale = V(i * 23 + f * 5, 0.88f, 1.05f);
                float[] len = inner ? new[] { 0.18f, 0.20f, 0.15f } : new[] { 0.17f, 0.20f, 0.17f };
                float[] wid = { 0.08f, 0.15f, 0.09f };
                float[] pit = inner ? new[] { -68f, -34f, 8f } : new[] { -48f, -14f, 22f };
                float roll = V(i * 31 + f * 3, -10f, 10f);
                Material mat = (f + i) % 3 == 0 ? _leafWarm : _leaf;

                Vector3 p = Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0.02f, 0.03f);
                for (int s = 0; s < 3; s++)
                {
                    float sl = len[s] * scale;
                    Quaternion rot = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(pit[s], 0f, roll);
                    Vector3 dir = rot * Vector3.forward;
                    k.Box(s == 2 && inner ? _leafWarm : mat, p + dir * (sl * 0.5f), new Vector3(wid[s], 0.014f - s * 0.0015f, sl), 0.004f, rot);
                    p += dir * (sl * 0.90f);
                }
            }
        }

        private static void Mushrooms(PropKit k, int i)
        {
            // 4-6 toadstools, max 6 * (28 + 35) = 378 vertices (<= 400), up to 0.30 m high
            int count = 4 + (Mathf.Abs(i) % 3);
            Material capMat = Mathf.Abs(i) % 2 == 0 ? DistrictBuilder._red : _sack;
            for (int m = 0; m < count; m++)
            {
                float ang = m * (360f / count) + V(i * 13 + m * 5, -24f, 24f);
                float dist = m == 0 ? V(i * 7, 0f, 0.04f) : V(i * 17 + m * 11, 0.10f, 0.23f);
                float h = m == 0 ? V(i * 11, 0.21f, 0.25f) : V(i * 23 + m * 7, 0.09f, 0.21f);
                float cap = m == 0 ? V(i * 29, 0.13f, 0.17f) : V(i * 31 + m * 3, 0.075f, 0.135f);
                float x = Mathf.Cos(ang * Mathf.Deg2Rad) * dist;
                float z = Mathf.Sin(ang * Mathf.Deg2Rad) * dist;
                float leanX = V(i * 37 + m, -0.025f, 0.025f);
                float leanZ = V(i * 41 + m, -0.025f, 0.025f);
                Vector3 top = new Vector3(x + leanX, h, z + leanZ);
                k.Cyl(DistrictBuilder._cream, new Vector3(x, 0f, z), top, cap * 0.19f, cap * 0.12f, 6, 0.006f);
                k.Ball(m == 2 ? _sack : capMat, top + Vector3.up * (cap * 0.14f), new Vector3(cap, cap * 0.56f, cap), 6);
            }
        }

        private static void Reeds(PropKit k, int i)
        {
            // 16 stalks (sides 5 = 384) + 4 cattails (sides 6 = 112) + 3 blades (72) = 568 vertices (<= 600)
            // Starts on water bed y = -1.1, tips reach y = 0.20..0.35, clump <= 0.6 m across
            for (int r = 0; r < 16; r++)
            {
                float a = r * 22.5f + V(i * 13 + r * 7, -10f, 10f);
                float rad0 = V(i * 17 + r * 5, 0.02f, 0.13f);
                float rad1 = rad0 + V(i * 19 + r * 3, 0.04f, 0.15f);
                float tipY = r < 4 ? V(i * 23 + r * 11, 0.27f, 0.35f) : V(i * 29 + r * 7, 0.12f, 0.33f);
                Vector3 dir = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), 0f, Mathf.Sin(a * Mathf.Deg2Rad));
                Vector3 bot = dir * rad0 + Vector3.up * -1.1f;
                Vector3 top = dir * rad1 + Vector3.up * tipY;
                k.Cyl(r % 3 == 0 ? _leafWarm : _leaf, bot, top, 0.018f, 0.006f, 5, 0.003f);
                if (r < 4)
                {
                    Vector3 c0 = Vector3.Lerp(bot, top, 0.80f);
                    Vector3 c1 = Vector3.Lerp(bot, top, 0.92f);
                    k.Cyl(_woodDark, c0, c1, 0.025f, 0.024f, 6, 0.008f);
                }
            }
            for (int b = 0; b < 3; b++)
            {
                float yaw = b * 120f + V(i * 31 + b, -20f, 20f);
                Quaternion rot = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(36f, 0f, 0f);
                Vector3 p = Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0.05f, 0.15f);
                k.Box(b == 1 ? _leafWarm : _leaf, p, new Vector3(0.032f, 0.008f, 0.32f), 0.003f, rot);
            }
        }

        private static void LilyPads(PropKit k, int i)
        {
            // 5-7 floating pads (Cyl discs 0.01 high, sides 9) within 1.8 m at y = 0, plus one flower
            int count = 5 + (Mathf.Abs(i) % 3);
            Vector3 flowerPos = Vector3.zero;
            for (int p = 0; p < count; p++)
            {
                float r = V(i * 11 + p * 7, 0.145f, 0.21f);
                Vector3 pos;
                if (p == 0)
                {
                    pos = new Vector3(V(i * 5, -0.06f, 0.06f), 0f, V(i * 9, -0.06f, 0.06f));
                    flowerPos = pos;
                }
                else
                {
                    float ang = (p - 1) * (360f / (count - 1)) + V(i * 17 + p * 13, -18f, 18f);
                    float dist = V(i * 23 + p * 11, 0.46f, 0.68f);
                    pos = new Vector3(Mathf.Cos(ang * Mathf.Deg2Rad) * dist, 0f, Mathf.Sin(ang * Mathf.Deg2Rad) * dist);
                }
                k.Cyl(p % 3 == 1 ? _leafWarm : _leaf, pos + Vector3.down * 0.005f, pos + Vector3.up * 0.005f, r, r, 9, 0.002f);
            }

            // Lotus flower resting on the central pad
            for (int p = 0; p < 6; p++)
            {
                Quaternion rot = Quaternion.Euler(0f, p * 60f + V(i, 0f, 30f), 0f) * Quaternion.Euler(-28f, 0f, 0f);
                k.Box(_paper, flowerPos + rot * new Vector3(0f, 0.015f, 0.065f), new Vector3(0.055f, 0.014f, 0.105f), 0.006f, rot);
            }
            for (int p = 0; p < 4; p++)
            {
                Quaternion rot = Quaternion.Euler(0f, p * 90f + 45f, 0f) * Quaternion.Euler(-56f, 0f, 0f);
                k.Box(DistrictBuilder._red, flowerPos + rot * new Vector3(0f, 0.025f, 0.048f), new Vector3(0.044f, 0.014f, 0.082f), 0.005f, rot);
            }
            k.Ball(DistrictBuilder._amber, flowerPos + Vector3.up * 0.048f, new Vector3(0.065f, 0.045f, 0.065f), 6);
        }

        private static void DuckPlanks(PropKit k, float length)
        {
            // Mud boardwalk along Z, 1.2 m wide, at most 0.05 m high (top at y = 0.048)
            float half = length * 0.5f;
            int sleepers = Mathf.Max(2, Mathf.RoundToInt(length / 0.95f) + 1);
            for (int s = 0; s < sleepers; s++)
            {
                float z = Mathf.Lerp(-half + 0.18f, half - 0.18f, sleepers == 1 ? 0.5f : (float)s / (sleepers - 1));
                k.Box(_woodDark, new Vector3(0f, 0.006f, z), new Vector3(1.14f, 0.028f, 0.11f), 0.008f);
            }

            int segs = Mathf.Max(1, Mathf.RoundToInt(length / 1.9f));
            float segLen = length / segs;
            for (int col = -1; col <= 1; col++)
            {
                for (int s = 0; s < segs; s++)
                {
                    int id = (col + 2) * 31 + s * 7;
                    float z = -half + (s + 0.5f) * segLen;
                    float len = segLen - 0.04f;
                    float x = col * 0.38f + V(id + 1, -0.02f, 0.02f);
                    float w = V(id + 2, 0.29f, 0.33f);
                    float yaw = V(id + 3, -1.5f, 1.5f);
                    Material m = (s + col + 3) % 3 == 0 ? _woodDark : (s + col + 3) % 3 == 1 ? _woodFloor : _woodLight;
                    k.Box(m, new Vector3(x, 0.032f, z), new Vector3(w, 0.030f, len), 0.008f, Quaternion.Euler(0f, yaw, 0f));
                }
            }
        }

        // ------------------------------------------------------------------ helpers

        private static void DriedFish(PropKit k, Vector3 pos, float len, Quaternion rot, Material body)
        {
            k.Ball(body, pos, new Vector3(len * 0.34f, len * 0.18f, len * 0.82f), 6);
            k.Box(body, pos + rot * new Vector3(0f, 0f, len * 0.44f), new Vector3(len * 0.30f, len * 0.045f, len * 0.22f), 0.008f, rot * Quaternion.Euler(0f, 45f, 0f));
        }

        private static void BoatStrake(PropKit k, Material mat, Vector3 a, Vector3 b, float height, float thick, float flare)
        {
            Vector3 d = b - a;
            float len = d.magnitude;
            if (len < 0.001f) return;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            float pitch = -Mathf.Asin(Mathf.Clamp(d.y / len, -1f, 1f)) * Mathf.Rad2Deg;
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(pitch, 0f, flare);
            k.Box(mat, (a + b) * 0.5f, new Vector3(thick, height, len + 0.06f), 0.015f, rot);
        }
    }
}
#endif
