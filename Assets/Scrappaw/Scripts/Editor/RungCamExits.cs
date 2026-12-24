#if UNITY_EDITOR
using UnityEngine;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;
namespace Scrappaw.Editor
{
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ 1. Ben Xuong (Boat Landing)

        private static void BoatCollar(PropKit k)
        {
            // Low octagonal wooden coaming around the hole (stays <= 0.08m high so the lid clears +X)
            for (int i = 0; i < 8; i++)
            {
                Quaternion q = Quaternion.Euler(0f, i * 45f, 0f);
                k.Box(i % 2 == 0 ? _woodDark : _woodLight, q * new Vector3(0f, 0.04f, 1.38f), new Vector3(1.16f, 0.08f, 0.16f), 0.02f, q);
            }
            // Small jetty plank aprons on -X and +Z outside the status ring (r > 1.92)
            for (int i = 0; i < 6; i++)
            {
                float z = -1.0f + i * 0.4f;
                k.Box(i % 2 == 0 ? _woodLight : _woodDark, new Vector3(-2.24f + V(i, -0.04f, 0.04f), 0.075f, z), new Vector3(0.64f, 0.05f, 0.35f), 0.015f, Quaternion.Euler(0f, V(i + 10, -2.5f, 2.5f), 0f));
            }
            for (int s = -1; s <= 1; s += 2)
                k.Box(_woodDark, new Vector3(-2.24f + s * 0.22f, 0.03f, 0f), new Vector3(0.09f, 0.05f, 2.25f), 0.015f);
            for (int i = 0; i < 5; i++)
            {
                float x = -1.0f + i * 0.48f;
                k.Box(i % 2 == 0 ? _woodDark : _woodLight, new Vector3(x, 0.075f, 2.22f + V(i + 20, -0.03f, 0.03f)), new Vector3(0.43f, 0.05f, 0.56f), 0.015f, Quaternion.Euler(0f, V(i + 30, -2f, 2f), 0f));
            }
            // Mooring iron ring and flat rope coil on the west jetty edge
            k.Box(_dark, new Vector3(-2.12f, 0.11f, -0.85f), new Vector3(0.2f, 0.025f, 0.2f), 0.008f);
            k.Ring(_rust, new Vector3(-2.06f, 0.125f, -0.85f), new Vector3(0.25f, 1f, 0f), 0.1f, 0.02f, 14);
            k.Ring(_sack, new Vector3(-2.18f, 0.118f, 0.72f), Vector3.up, 0.2f, 0.024f, 16);
            k.Ring(_sack, new Vector3(-2.18f, 0.122f, 0.72f), Vector3.up, 0.13f, 0.022f, 14);
        }

        private static void BoatLid(PropKit k)
        {
            k.Cyl(_woodDark, Vector3.zero, new Vector3(0f, 0.05f, 0f), 1.34f, -1f, 16, 0.015f);
            k.Ring(_dark, new Vector3(0f, 0.06f, 0f), Vector3.up, 1.34f, 0.03f, 18);
            for (int i = 0; i < 9; i++)
            {
                float z = -1.04f + i * 0.26f;
                float len = 2f * Mathf.Sqrt(Mathf.Max(0.2f, 1.32f * 1.32f - z * z));
                k.Box(i % 2 == 0 ? _woodLight : _woodDark, new Vector3(0f, 0.08f, z), new Vector3(len, 0.06f, 0.245f), 0.015f);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, new Vector3(s * 0.68f, 0.145f, 0f), new Vector3(0.18f, 0.075f, 2.24f), 0.02f);
                for (int b = -2; b <= 2; b++)
                    k.Cyl(_rust, new Vector3(s * 0.68f, 0.18f, b * 0.48f), new Vector3(s * 0.68f, 0.205f, b * 0.48f), 0.032f, -1f, 8, 0.006f);
            }
            k.Picture(_stencilPaw, new Vector3(0f, 0.118f, 0.04f), 0.94f, 0.94f, Quaternion.Euler(90f, 0f, 0f));
            // Rope handle on the south side
            for (int s = -1; s <= 1; s += 2)
                k.Box(_dark, new Vector3(s * 0.22f, 0.125f, -0.82f), new Vector3(0.07f, 0.04f, 0.09f), 0.01f);
            k.Tube(_sack, 0.026f, new Vector3(-0.22f, 0.13f, -0.82f), new Vector3(-0.18f, 0.23f, -0.82f), new Vector3(0.18f, 0.23f, -0.82f), new Vector3(0.22f, 0.13f, -0.82f));
        }

        private static void BoatScenery(PropKit k)
        {
            // Back jetty planking (z: 3.95..5.05, clear of beacon zone z 3.0..3.6)
            for (int i = 0; i < 12; i++)
            {
                float x = -2.86f + i * 0.52f;
                k.Box(i % 2 == 0 ? _woodDark : _woodLight, new Vector3(x, 0.09f + V(i, -0.008f, 0.008f), 4.5f), new Vector3(0.48f, 0.07f, 1.1f), 0.015f);
            }
            for (int s = -1; s <= 1; s += 2)
                k.Box(_woodDark, new Vector3(0f, 0.035f, 4.5f + s * 0.42f), new Vector3(6.1f, 0.07f, 0.12f), 0.015f);

            // Mooring posts with iron bands and rope coils
            Vector3[] posts = { new Vector3(-2.55f, 1.25f, 3.25f), new Vector3(-1.75f, 0.96f, 3.52f), new Vector3(2.35f, 1.15f, 3.35f) };
            for (int i = 0; i < posts.Length; i++)
            {
                Vector3 p = posts[i];
                k.Cyl(_woodDark, new Vector3(p.x, 0f, p.z), new Vector3(p.x, p.y, p.z), 0.145f, 0.13f, 10, 0.02f);
                k.Ring(_rust, new Vector3(p.x, p.y - 0.1f, p.z), Vector3.up, 0.135f, 0.022f, 14);
            }
            for (int c = 0; c < 3; c++)
            {
                k.Ring(_sack, new Vector3(-2.55f, 0.12f + c * 0.065f, 3.25f), Vector3.up, 0.22f - c * 0.015f, 0.03f, 16);
                k.Ring(_sack, new Vector3(2.35f, 0.62f + c * 0.06f, 3.35f), Vector3.up, 0.165f, 0.026f, 14);
            }
            // Sagging rope between west posts
            Vector3 rp0 = new Vector3(-2.55f, 0.92f, 3.25f), rp1 = new Vector3(-1.75f, 0.72f, 3.52f);
            for (int s = 0; s < 5; s++)
            {
                float t0 = s / 5f, t1 = (s + 1) / 5f;
                Vector3 a = Vector3.Lerp(rp0, rp1, t0) + Vector3.down * Mathf.Sin(t0 * Mathf.PI) * 0.18f;
                Vector3 b = Vector3.Lerp(rp0, rp1, t1) + Vector3.down * Mathf.Sin(t1 * Mathf.PI) * 0.18f;
                k.Cyl(_sack, a, b, 0.024f, -1f, 6, 0.005f);
            }

            // Leaning oars against a timber rail on west back
            k.Cyl(_woodDark, new Vector3(-2.45f, 0.12f, 4.35f), new Vector3(-2.45f, 1.18f, 4.35f), 0.06f, -1f, 8);
            k.Cyl(_woodDark, new Vector3(-1.15f, 0.12f, 4.35f), new Vector3(-1.15f, 1.18f, 4.35f), 0.06f, -1f, 8);
            k.Box(_woodDark, new Vector3(-1.8f, 1.08f, 4.35f), new Vector3(1.55f, 0.09f, 0.09f), 0.015f);
            for (int o = 0; o < 2; o++)
            {
                float ox = -1.95f + o * 0.42f;
                k.Cyl(_woodLight, new Vector3(ox, 0.12f, 4.02f), new Vector3(ox + (o == 0 ? 0.16f : -0.14f), 2.18f, 4.46f), 0.028f, -1f, 8, 0.006f);
                Quaternion bladeRot = Quaternion.Euler(14f, 0f, o == 0 ? -5f : 5f);
                k.Box(o == 0 ? _red : _teal, new Vector3(ox + (o == 0 ? 0.15f : -0.13f), 1.98f, 4.42f), new Vector3(0.2f, 0.56f, 0.03f), 0.012f, bladeRot);
            }

            // Fish basket at (-0.98, 0, 3.22) (max x = -0.60, clear of beacon pole)
            Vector3 fb = new Vector3(-0.98f, 0f, 3.22f);
            k.Cyl(_card, fb, fb + Vector3.up * 0.48f, 0.27f, 0.36f, 12, 0.015f);
            foreach (float y in new[] { 0.14f, 0.29f, 0.45f })
                k.Ring(_woodDark, fb + Vector3.up * y, Vector3.up, 0.28f + y * 0.18f, 0.022f, 14);
            k.Cyl(_void, fb + Vector3.up * 0.43f, fb + Vector3.up * 0.45f, 0.32f, -1f, 12, 0f);
            for (int f = 0; f < 4; f++)
            {
                float a = f * 1.55f + 0.3f;
                Vector3 fp = fb + new Vector3(Mathf.Cos(a) * 0.14f, 0.48f + (f % 2) * 0.06f, Mathf.Sin(a) * 0.12f);
                Material fm = f % 2 == 0 ? _fabricBlue : _steel;
                k.Ball(fm, fp, new Vector3(0.14f, 0.11f, 0.32f), 7);
                k.Box(fm, fp + new Vector3(0f, 0.05f, -0.16f), new Vector3(0.11f, 0.09f, 0.03f), 0.01f, Quaternion.Euler(25f, 0f, 45f));
            }

            // Lantern pole with warm _bulb
            k.Cyl(_woodDark, new Vector3(-2.65f, 0.12f, 4.65f), new Vector3(-2.65f, 2.95f, 4.65f), 0.085f, 0.065f, 10, 0.015f);
            k.Cyl(_woodDark, new Vector3(-2.65f, 2.74f, 4.65f), new Vector3(-2.02f, 2.86f, 4.22f), 0.045f, -1f, 8);
            k.Cyl(_dark, new Vector3(-2.06f, 2.66f, 4.25f), new Vector3(-2.06f, 2.84f, 4.25f), 0.016f, -1f, 6);
            k.Cyl(_rust, new Vector3(-2.06f, 2.58f, 4.25f), new Vector3(-2.06f, 2.68f, 4.25f), 0.19f, 0.06f, 12, 0.01f);
            k.Ball(_bulb, new Vector3(-2.06f, 2.48f, 4.25f), new Vector3(0.18f, 0.22f, 0.18f), 8);
            k.Ring(_dark, new Vector3(-2.06f, 2.38f, 4.25f), Vector3.up, 0.11f, 0.015f, 14);

            // Sign board with Picture (_posters[0]) and hanging life ring
            for (int s = -1; s <= 1; s += 2)
                k.Cyl(_woodDark, new Vector3(1.38f + s * 0.58f, 0.12f, 4.58f), new Vector3(1.38f + s * 0.58f, 2.52f, 4.58f), 0.065f, -1f, 8);
            k.Box(_rustPaint, new Vector3(1.38f, 2.56f, 4.52f), new Vector3(1.48f, 0.07f, 0.52f), 0.02f, Quaternion.Euler(14f, 0f, 0f));
            Quaternion signTilt = Quaternion.Euler(22f, 0f, 0f);
            Vector3 signC = new Vector3(1.38f, 1.66f, 4.42f);
            k.Box(_woodDark, signC, new Vector3(0.96f, 1.24f, 0.08f), 0.02f, signTilt);
            k.Picture(_posters[0], signC + signTilt * new Vector3(0f, 0f, -0.048f), 0.75f, 1.05f, signTilt);

            // Life ring hanging on a post at (2.42, 1.15, 4.35)
            k.Cyl(_woodDark, new Vector3(2.42f, 0.12f, 4.46f), new Vector3(2.42f, 1.72f, 4.46f), 0.07f, -1f, 8);
            Vector3 lr = new Vector3(2.42f, 1.18f, 4.33f);
            k.Ring(_red, lr, Vector3.back, 0.34f, 0.08f, 16);
            for (int a = 0; a < 4; a++)
            {
                Quaternion q = Quaternion.Euler(0f, 0f, a * 90f);
                k.Box(_cream, lr + q * new Vector3(0f, 0.34f, 0f), new Vector3(0.11f, 0.175f, 0.175f), 0.02f, q);
            }
            // Small crate with folded net on east end
            k.Box(_woodLight, new Vector3(2.85f, 0.34f, 4.45f), new Vector3(0.62f, 0.44f, 0.56f), 0.02f, Quaternion.Euler(0f, -12f, 0f));
            k.Ball(_fabricSage, new Vector3(2.85f, 0.6f, 4.45f), new Vector3(0.54f, 0.24f, 0.46f), 7);
        }

        // ------------------------------------------------------------------ 2. Tram Chan Quoc Lo Cu (Highway Checkpoint)

        private static void RoadCollar(PropKit k)
        {
            // Low steel seating ring around the hole (top <= 0.085m)
            k.Ring(_dark, new Vector3(0f, 0.045f, 0f), Vector3.up, 1.36f, 0.04f, 20);
            // Low steel slide rails on +X (top = 0.05m <= 0.1m)
            for (int s = -1; s <= 1; s += 2)
                k.Box(_steel, new Vector3(2.65f, 0.03f, s * 0.96f), new Vector3(2.5f, 0.04f, 0.14f), 0.01f);
            // Concrete hazard curbs outside the status ring (r = 2.15), skipping +X corridor
            for (int i = 0; i < 8; i++)
            {
                float deg = 65f + i * 33f; // 65..296 deg (west, north, south)
                Quaternion q = Quaternion.Euler(0f, deg, 0f);
                k.Box(i % 2 == 0 ? _hazard : _wall, q * new Vector3(0f, 0.06f, 2.18f), new Vector3(0.82f, 0.11f, 0.34f), 0.025f, q);
            }
            // Road studs on the south curb
            for (int s = -1; s <= 1; s += 2)
                k.Box(_amber, new Vector3(s * 0.55f, 0.125f, -2.18f), new Vector3(0.14f, 0.03f, 0.1f), 0.008f);
        }

        private static void RoadLid(PropKit k)
        {
            k.Cyl(_dark, Vector3.zero, new Vector3(0f, 0.095f, 0f), 1.34f, -1f, 16, 0.02f);
            k.Cyl(_tread, new Vector3(0f, 0.09f, 0f), new Vector3(0f, 0.14f, 0f), 1.2f, -1f, 16, 0.012f);
            // Hazard stripe edge segments around the rim
            for (int i = 0; i < 8; i++)
            {
                Quaternion q = Quaternion.Euler(0f, i * 45f, 0f);
                k.Box(_hazard, q * new Vector3(0f, 0.118f, 1.21f), new Vector3(0.84f, 0.042f, 0.16f), 0.01f, q);
            }
            // Heavy reinforcement ribs and bolts
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_dark, new Vector3(0f, 0.155f, s * 0.56f), new Vector3(1.88f, 0.045f, 0.09f), 0.015f);
                k.Box(_dark, new Vector3(s * 0.84f, 0.155f, 0f), new Vector3(0.16f, 0.045f, 0.18f), 0.015f);
                k.Ring(_steel, new Vector3(s * 0.84f, 0.21f, 0f), Vector3.right, 0.07f, 0.02f, 14);
            }
            k.Picture(_rustStain, new Vector3(0.12f, 0.148f, -0.08f), 1.35f, 1.35f, Quaternion.Euler(90f, 25f, 0f));
        }

        private static void RoadScenery(PropKit k)
        {
            // Patched tin sentry shelter (1.4m wide, open to south, roof over northern half) at x=-2.1, z=4.45
            float sx = -2.1f;
            k.Box(_wall, new Vector3(sx, 0.06f, 4.45f), new Vector3(1.48f, 0.12f, 1.24f), 0.025f);
            for (int i = 0; i < 4; i++)
                k.Box(i == 1 ? _rustPaint : i == 2 ? _steel : _teal, new Vector3(sx - 0.51f + i * 0.34f, 1.26f, 5.02f), new Vector3(0.33f, 2.28f, 0.07f), 0.015f);
            for (int s = -1; s <= 1; s += 2)
            {
                float wx = sx + s * 0.68f;
                k.Box(s < 0 ? _teal : _rustPaint, new Vector3(wx, 0.64f, 4.45f), new Vector3(0.07f, 1.04f, 1.12f), 0.015f);
                k.Box(_dark, new Vector3(wx, 1.28f, 3.92f), new Vector3(0.08f, 2.34f, 0.08f), 0.015f);
                k.Box(_dark, new Vector3(wx, 1.28f, 4.98f), new Vector3(0.08f, 2.34f, 0.08f), 0.015f);
            }
            k.Box(_woodLight, new Vector3(sx, 1.02f, 4.78f), new Vector3(1.24f, 0.06f, 0.36f), 0.015f);
            k.Box(_dark, new Vector3(sx + 0.25f, 1.17f, 4.78f), new Vector3(0.32f, 0.24f, 0.2f), 0.02f);
            // Sloped patched tin roof over northern half only (z: 4.35..5.15)
            Quaternion roofRot = Quaternion.Euler(10f, 0f, 0f);
            for (int i = 0; i < 5; i++)
            {
                Material rm = i == 1 ? _rust : i == 3 ? _rustPaint : i == 2 ? _steel : _teal;
                k.Box(rm, new Vector3(sx - 0.64f + i * 0.32f, 2.52f, 4.74f), new Vector3(0.31f, 0.06f, 0.84f), 0.015f, roofRot);
            }
            k.Box(_dark, new Vector3(sx + 0.56f, 2.62f, 4.42f), new Vector3(0.14f, 0.08f, 0.14f), 0.015f);
            k.Ball(_tail, new Vector3(sx + 0.56f, 2.72f, 4.42f), new Vector3(0.15f, 0.18f, 0.15f), 8);

            // Barrier post and red/cream barrier arm raised at 60 degrees (x=1.22, z=3.45, clear of beacon zone)
            Vector3 bp = new Vector3(1.22f, 0f, 3.45f);
            k.Box(_wall, bp + new Vector3(0f, 0.11f, 0f), new Vector3(0.56f, 0.22f, 0.56f), 0.03f);
            k.Box(_amber, bp + new Vector3(0f, 0.68f, 0f), new Vector3(0.28f, 0.96f, 0.28f), 0.03f);
            k.Box(_hazard, bp + new Vector3(0f, 0.55f, -0.148f), new Vector3(0.24f, 0.26f, 0.015f), 0f);
            k.Cyl(_steel, bp + new Vector3(0f, 1.04f, -0.18f), bp + new Vector3(0f, 1.04f, 0.18f), 0.055f, -1f, 10);
            Quaternion armRot = Quaternion.Euler(0f, 0f, 60f);
            Vector3 pivot = bp + new Vector3(0f, 1.04f, 0f);
            k.Box(_dark, pivot + armRot * new Vector3(-0.42f, 0f, 0f), new Vector3(0.34f, 0.2f, 0.2f), 0.03f, armRot);
            for (int i = 0; i < 8; i++)
                k.Box(i % 2 == 0 ? _red : _cream, pivot + armRot * new Vector3(0.16f + i * 0.28f, 0f, 0f), new Vector3(0.285f, 0.11f, 0.07f), 0.015f, armRot);
            k.Ball(_tail, pivot + armRot * new Vector3(1.12f, 0.09f, 0f), new Vector3(0.13f, 0.15f, 0.13f), 7);

            // Concrete blocks with hazard stripes and red warning lamps
            Vector3[] blocks = { new Vector3(-2.15f, 0f, 3.12f), new Vector3(2.38f, 0f, 4.48f) };
            for (int b = 0; b < blocks.Length; b++)
            {
                Vector3 c = blocks[b];
                k.Box(_wall, c + new Vector3(0f, 0.13f, 0f), new Vector3(1.68f, 0.26f, 0.58f), 0.035f);
                k.Box(_wall, c + new Vector3(0f, 0.48f, 0f), new Vector3(1.64f, 0.58f, 0.34f), 0.04f);
                k.Box(_hazard, c + new Vector3(0f, 0.58f, -0.178f), new Vector3(1.52f, 0.18f, 0.015f), 0f);
                k.Cyl(_dark, c + new Vector3(b == 0 ? 0.62f : -0.62f, 0.76f, 0f), c + new Vector3(b == 0 ? 0.62f : -0.62f, 0.86f, 0f), 0.06f, -1f, 8);
                k.Ball(_tail, c + new Vector3(b == 0 ? 0.62f : -0.62f, 0.93f, 0f), new Vector3(0.15f, 0.17f, 0.15f), 8);
            }

            // Sandbag stacks (east of barrier and beside sentry shelter)
            for (int row = 0; row < 3; row++)
            {
                int n = row == 1 ? 1 : 2;
                for (int i = 0; i < n; i++)
                    k.Box((row + i) % 2 == 0 ? _sack : _fabricCream,
                        new Vector3(2.58f + (i - (n - 1) * 0.5f) * 0.56f, 0.11f + row * 0.21f, 3.32f + V(row * 5 + i, -0.04f, 0.04f)),
                        new Vector3(0.62f, 0.23f, 0.38f), 0.09f, Quaternion.Euler(0f, V(row * 7 + i, -6f, 6f), 0f));
            }
            for (int row = 0; row < 2; row++)
                for (int i = 0; i < 2; i++)
                    k.Box(i == 0 ? _sack : _fabricCream,
                        new Vector3(-0.92f, 0.11f + row * 0.21f, 4.18f + i * 0.38f),
                        new Vector3(0.56f, 0.23f, 0.36f), 0.09f, Quaternion.Euler(0f, V(20 + row * 3 + i, -5f, 5f), 0f));

            // Small checkpoint warning sign
            k.Cyl(_steel, new Vector3(0.75f, 0f, 4.55f), new Vector3(0.75f, 2.05f, 4.55f), 0.035f, -1f, 8);
            Quaternion st = Quaternion.Euler(24f, 0f, 0f);
            k.Box(_amber, new Vector3(0.75f, 1.92f, 4.48f), new Vector3(0.56f, 0.56f, 0.04f), 0.015f, st * Quaternion.Euler(0f, 0f, 45f));
            k.Box(_hazard, new Vector3(0.75f, 1.92f, 4.455f), new Vector3(0.42f, 0.14f, 0.01f), 0f, st);
        }

        // ------------------------------------------------------------------ 3. Cua Cong Thuong Nguon (Sewer Outfall)

        private static void GrateCollar(PropKit k)
        {
            // Inner low stone kerb ring (top = 0.08m, safe on +X and leaves status ring visible)
            for (int i = 0; i < 12; i++)
            {
                Quaternion q = Quaternion.Euler(0f, i * 30f, 0f);
                k.Box(i % 3 == 0 ? _brick : _wall, q * new Vector3(0f, 0.04f, 1.39f), new Vector3(0.68f, 0.08f, 0.22f), 0.025f, q);
            }
            // Outer mossy stone blocks (r = 2.14, skipping the +X slide corridor)
            for (int i = 0; i < 9; i++)
            {
                float deg = 62f + i * 29.5f;
                Quaternion q = Quaternion.Euler(0f, deg, 0f);
                float h = V(i + 40, 0.105f, 0.145f);
                Vector3 pos = q * new Vector3(0f, h * 0.5f, 2.14f + V(i + 50, -0.05f, 0.05f));
                k.Box(_wall, pos, new Vector3(V(i + 60, 0.58f, 0.78f), h, V(i + 70, 0.34f, 0.44f)), 0.035f, q * Quaternion.Euler(0f, V(i + 80, -6f, 6f), 0f));
                if (i % 2 == 0)
                {
                    Vector3 mp = q * new Vector3(0.28f, 0.075f, 2.02f);
                    k.Ball(i % 4 == 0 ? _leaf : _leafWarm, mp, new Vector3(0.28f, 0.12f, 0.26f), 6);
                }
            }
        }

        private static void GrateLid(PropKit k)
        {
            k.Hollow(_steel, Vector3.zero, new Vector3(0f, 0.13f, 0f), 1.34f, 1.15f, 20);
            k.Ring(_dark, new Vector3(0f, 0.135f, 0f), Vector3.up, 1.26f, 0.03f, 20);
            // Thick rusty bars with clear gaps between them
            for (int i = -4; i <= 4; i++)
            {
                float x = i * 0.25f;
                float half = Mathf.Sqrt(Mathf.Max(0.05f, 1.2f * 1.2f - x * x));
                k.Cyl(_rust, new Vector3(x, 0.085f, -half), new Vector3(x, 0.085f, half), 0.04f, -1f, 8, 0.01f);
            }
            for (int j = -1; j <= 1; j++)
            {
                float z = j * 0.58f;
                float len = 2f * Mathf.Sqrt(1.18f * 1.18f - z * z);
                k.Box(_rust, new Vector3(0f, 0.05f, z), new Vector3(len, 0.045f, 0.065f), 0.012f);
            }
            for (int s = -1; s <= 1; s += 2)
                k.Ring(_steel, new Vector3(s * 1.12f, 0.165f, 0f), Vector3.forward, 0.06f, 0.018f, 14);
            k.Ball(_leaf, new Vector3(-0.75f, 0.125f, -0.35f), new Vector3(0.2f, 0.08f, 0.24f), 6);
            k.Ball(_leafWarm, new Vector3(0.5f, 0.125f, 0.55f), new Vector3(0.22f, 0.07f, 0.18f), 6);
        }

        private static void GrateScenery(PropKit k)
        {
            // Stone headwall flanking the pipe mouth (z: 4.25..4.95, clear of beacon zone)
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_wall, new Vector3(s * 1.78f, 1.15f, 4.6f), new Vector3(1.52f, 2.3f, 0.68f), 0.05f);
                k.Box(_wall, new Vector3(s * 2.52f, 0.72f, 4.18f), new Vector3(0.46f, 1.44f, 0.88f), 0.05f);
                k.Box(_wall, new Vector3(s * 1.78f, 2.36f, 4.58f), new Vector3(1.62f, 0.16f, 0.78f), 0.03f);
                // Mossy stream-bed boulders on the outer banks
                k.Ball(_wall, new Vector3(s * 2.75f, 0.22f, 3.35f), new Vector3(0.75f, 0.48f, 0.68f), 7);
                k.Ball(_leaf, new Vector3(s * 2.72f, 0.42f, 3.32f), new Vector3(0.45f, 0.16f, 0.42f), 6);
            }
            // Arched stone voussoirs and crown above the pipe
            for (int i = 0; i < 9; i++)
            {
                float ang = (-80f + i * 20f) * Mathf.Deg2Rad;
                Vector3 vp = new Vector3(Mathf.Sin(ang) * 1.18f, 1.12f + Mathf.Cos(ang) * 1.18f, 4.52f);
                k.Box(i % 2 == 0 ? _wall : _brick, vp, new Vector3(0.44f, 0.36f, 0.76f), 0.03f, Quaternion.Euler(0f, 0f, -ang * Mathf.Rad2Deg));
            }
            k.Box(_wall, new Vector3(0f, 2.66f, 4.6f), new Vector3(2.86f, 0.46f, 0.68f), 0.045f);
            k.Box(_wall, new Vector3(0f, 2.94f, 4.58f), new Vector3(3.02f, 0.16f, 0.78f), 0.03f);

            // Big concrete pipe mouth (Hollow) with _void pitch-black interior
            k.Hollow(_wall, new Vector3(0f, 1.12f, 4.96f), new Vector3(0f, 1.12f, 3.92f), 1.08f, 0.88f, 20);
            k.Cyl(_void, new Vector3(0f, 1.12f, 4.88f), new Vector3(0f, 1.12f, 4.78f), 0.89f, -1f, 16, 0f);
            k.Box(_wall, new Vector3(0f, 0.05f, 4.18f), new Vector3(2.4f, 0.1f, 0.74f), 0.025f);
            k.Box(_pond, new Vector3(0f, 0.108f, 4.02f), new Vector3(1.56f, 0.01f, 0.44f), 0f);

            // Rusty bars across the mouth: outer two intact, middle two broken and bent aside
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_rust, new Vector3(s * 0.62f, 0.38f, 3.98f), new Vector3(s * 0.62f, 1.86f, 3.98f), 0.032f, -1f, 6, 0.008f);
                // Broken lower stub bent outward
                k.Cyl(_rust, new Vector3(s * 0.24f, 0.28f, 3.98f), new Vector3(s * 0.42f, 0.78f, 3.74f), 0.032f, -1f, 6, 0.008f);
                // Broken upper half bent aside
                k.Cyl(_rust, new Vector3(s * 0.24f, 1.96f, 3.98f), new Vector3(s * 0.56f, 1.38f, 3.72f), 0.032f, -1f, 6, 0.008f);
            }

            // Dripping rusty overflow pipe on east headwall
            k.Cyl(_dark, new Vector3(1.68f, 1.52f, 4.3f), new Vector3(1.68f, 1.52f, 4.22f), 0.15f, -1f, 10, 0.01f);
            k.Hollow(_rust, new Vector3(1.68f, 1.52f, 4.26f), new Vector3(1.68f, 1.46f, 3.74f), 0.095f, 0.068f, 12);
            k.Cyl(_ice, new Vector3(1.68f, 1.38f, 3.75f), new Vector3(1.68f, 0.12f, 3.75f), 0.016f, -1f, 6, 0f);
            for (int d = 0; d < 3; d++)
                k.Ball(_ice, new Vector3(1.68f + V(d + 90, -0.02f, 0.02f), 0.35f + d * 0.36f, 3.75f), new Vector3(0.055f, 0.08f, 0.055f), 6);
            k.Cyl(_pond, new Vector3(1.68f, 0.01f, 3.75f), new Vector3(1.68f, 0.025f, 3.75f), 0.34f, -1f, 12, 0f);

            // Moss tufts on arch crown, ledges and pipe rim
            Vector3[] moss =
            {
                new Vector3(-1.15f, 3.04f, 4.45f), new Vector3(-0.35f, 3.05f, 4.38f), new Vector3(0.65f, 3.04f, 4.48f),
                new Vector3(-1.75f, 2.46f, 4.36f), new Vector3(1.88f, 2.46f, 4.4f), new Vector3(-0.78f, 1.96f, 4.02f),
                new Vector3(0.82f, 1.88f, 4.0f), new Vector3(1.68f, 1.62f, 4.18f)
            };
            for (int i = 0; i < moss.Length; i++)
                k.Ball(i % 3 == 0 ? _leafWarm : _leaf, moss[i], new Vector3(V(i + 100, 0.36f, 0.62f), V(i + 110, 0.14f, 0.24f), V(i + 120, 0.3f, 0.5f)), 6);
        }

        // ------------------------------------------------------------------ 4. Tram Toi Cap Cho Go (Log Cable Winch)

        private static void WinchCollar(PropKit k)
        {
            // Heavy square timber collar around the hole (top <= 0.095m so lid clears +X, leaves >65% of status ring open)
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, new Vector3(0f, 0.042f, s * 1.38f), new Vector3(2.94f, 0.084f, 0.2f), 0.02f);
                k.Box(_woodDark, new Vector3(s * 1.38f, 0.042f, 0f), new Vector3(0.2f, 0.084f, 2.58f), 0.02f);
            }
            // Bolted steel corner plates
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                {
                    k.Box(_steel, new Vector3(a * 1.38f, 0.048f, b * 1.38f), new Vector3(0.36f, 0.092f, 0.36f), 0.012f);
                    k.Cyl(_rust, new Vector3(a * 1.44f, 0.092f, b * 1.44f), new Vector3(a * 1.44f, 0.1f, b * 1.44f), 0.032f, -1f, 6, 0f);
                }
            // Outer timber bumper skids on -X and -Z (outside status ring r > 1.95, height <= 0.12m)
            k.Box(_woodLight, new Vector3(-2.22f, 0.06f, 0f), new Vector3(0.28f, 0.12f, 2.2f), 0.025f);
            k.Box(_woodLight, new Vector3(0f, 0.06f, -2.22f), new Vector3(2.2f, 0.12f, 0.28f), 0.025f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_dark, new Vector3(-2.22f, 0.065f, s * 0.96f), new Vector3(0.32f, 0.13f, 0.18f), 0.015f);
                k.Box(_dark, new Vector3(s * 0.96f, 0.065f, -2.22f), new Vector3(0.18f, 0.13f, 0.32f), 0.015f);
            }
        }

        private static void WinchLid(PropKit k)
        {
            // Underside runners + solid deck backing covering r >= 1.27
            k.Box(_woodDark, new Vector3(0f, 0.045f, 0f), new Vector3(2.62f, 0.07f, 2.62f), 0.02f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_woodDark, new Vector3(0f, 0.03f, s * 0.96f), new Vector3(2.64f, 0.06f, 0.22f), 0.015f);
            // 8 heavy deck timbers
            for (int i = 0; i < 8; i++)
                k.Box(i % 2 == 0 ? _woodLight : _woodDark, new Vector3(0f, 0.12f, -1.155f + i * 0.33f), new Vector3(2.68f, 0.085f, 0.31f), 0.02f);
            // Steel straps across the timbers and perimeter edging
            for (int i = -1; i <= 1; i++)
            {
                k.Box(_steel, new Vector3(i * 0.88f, 0.168f, 0f), new Vector3(0.12f, 0.022f, 2.7f), 0.008f);
                for (int b = -1; b <= 1; b += 2)
                    k.Cyl(_rust, new Vector3(i * 0.88f, 0.175f, b * 1.15f), new Vector3(i * 0.88f, 0.195f, b * 1.15f), 0.028f, -1f, 6, 0f);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_dark, new Vector3(s * 1.35f, 0.11f, 0f), new Vector3(0.06f, 0.13f, 2.72f), 0.015f);
                k.Box(_hazard, new Vector3(0f, 0.17f, s * 1.2f), new Vector3(2.48f, 0.016f, 0.16f), 0f);
            }
            k.Box(_hazard, new Vector3(0f, 0.11f, -1.348f), new Vector3(2.52f, 0.11f, 0.014f), 0f);
            k.Picture(_stencilCargo, new Vector3(0f, 0.186f, 0f), 1.32f, 0.42f, Quaternion.Euler(90f, 0f, 0f));
            // Four corner tie-down rings
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                    k.Ring(_steel, new Vector3(a * 1.12f, 0.195f, b * 0.92f), Vector3.up, 0.075f, 0.018f, 14);
        }

        private static void WinchScenery(PropKit k)
        {
            // Timber A-frame gantry (z: 3.82..4.92, clear of beacon pole)
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_woodDark, new Vector3(s * 1.28f, 0f, 3.84f), new Vector3(s * 1.16f, 2.86f, 4.38f), 0.11f, 0.095f, 8, 0.015f);
                k.Cyl(_woodDark, new Vector3(s * 1.28f, 0f, 4.92f), new Vector3(s * 1.16f, 2.86f, 4.38f), 0.11f, 0.095f, 8, 0.015f);
                k.Box(_woodDark, new Vector3(s * 1.23f, 1.12f, 4.38f), new Vector3(0.14f, 0.16f, 0.92f), 0.02f);
                k.Box(_steel, new Vector3(s * 1.16f, 2.82f, 4.38f), new Vector3(0.28f, 0.28f, 0.34f), 0.02f);
            }
            k.Box(_woodDark, new Vector3(0f, 2.94f, 4.38f), new Vector3(3.04f, 0.22f, 0.24f), 0.025f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_steel, new Vector3(s * 1.48f, 2.94f, 4.38f), new Vector3(0.12f, 0.26f, 0.28f), 0.015f);

            // Overhead pulley block and hanging hook
            k.Box(_dark, new Vector3(0f, 2.72f, 4.38f), new Vector3(0.22f, 0.28f, 0.28f), 0.02f);
            k.Cyl(_steel, new Vector3(-0.13f, 2.62f, 4.38f), new Vector3(0.13f, 2.62f, 4.38f), 0.14f, -1f, 12, 0.015f);
            k.Cyl(_black, new Vector3(0f, 1.72f, 4.38f), new Vector3(0f, 2.58f, 4.38f), 0.018f, -1f, 6, 0f);
            k.Box(_amber, new Vector3(0f, 1.66f, 4.38f), new Vector3(0.16f, 0.22f, 0.12f), 0.025f);
            k.Tube(_steel, 0.024f, new Vector3(0f, 1.56f, 4.38f), new Vector3(0f, 1.42f, 4.38f), new Vector3(0.09f, 1.32f, 4.38f), new Vector3(0.14f, 1.42f, 4.38f));

            // Big drum winch wound with cable and toothed gear wheel
            k.Box(_woodDark, new Vector3(0f, 0.08f, 4.46f), new Vector3(1.86f, 0.16f, 0.88f), 0.025f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_dark, new Vector3(s * 0.62f, 0.62f, 4.46f), new Vector3(0.12f, 0.94f, 0.72f), 0.025f);
            k.Cyl(_dark, new Vector3(-0.58f, 0.66f, 4.46f), new Vector3(0.58f, 0.66f, 4.46f), 0.34f, -1f, 14, 0.015f);
            for (int s = -1; s <= 1; s += 2)
                k.Cyl(_rust, new Vector3(s * 0.52f, 0.66f, 4.46f), new Vector3(s * 0.56f, 0.66f, 4.46f), 0.46f, -1f, 16, 0.01f);
            for (int c = 0; c < 8; c++)
                k.Ring(c % 2 == 0 ? _steel : _black, new Vector3(-0.42f + c * 0.12f, 0.66f, 4.46f), Vector3.right, 0.365f, 0.026f, 14);
            // Cable running from drum up to pulley
            k.Cyl(_black, new Vector3(0f, 0.98f, 4.32f), new Vector3(0f, 2.58f, 4.38f), 0.018f, -1f, 6, 0f);
            // Gear wheel on east cheek
            Vector3 gw = new Vector3(0.75f, 0.66f, 4.46f);
            k.Cyl(_rust, gw + Vector3.left * 0.04f, gw + Vector3.right * 0.04f, 0.34f, -1f, 14, 0.012f);
            for (int t = 0; t < 10; t++)
            {
                Quaternion tq = Quaternion.Euler(t * 36f, 0f, 0f);
                k.Box(_steel, gw + tq * new Vector3(0f, 0.36f, 0f), new Vector3(0.08f, 0.09f, 0.08f), 0.01f, tq);
            }
            k.Cyl(_dark, new Vector3(0.68f, 0.38f, 4.14f), new Vector3(0.84f, 0.38f, 4.14f), 0.14f, -1f, 10, 0.015f);

            // Two strapped logs on the west side (x: -3.02..-1.84, z: 2.86..4.94)
            for (int c = 0; c < 2; c++)
                k.Box(_woodLight, new Vector3(-2.44f, 0.04f, 3.35f + c * 1.05f), new Vector3(1.26f, 0.08f, 0.14f), 0.015f);
            Vector3[] logA = { new Vector3(-2.74f, 0.32f, 2.86f), new Vector3(-2.14f, 0.32f, 2.94f) };
            Vector3[] logB = { new Vector3(-2.70f, 0.32f, 4.94f), new Vector3(-2.18f, 0.32f, 4.86f) };
            for (int l = 0; l < 2; l++)
            {
                k.Cyl(_woodDark, logA[l], logB[l], 0.27f, 0.25f, 10, 0.025f);
                k.Cyl(_woodLight, logA[l] + new Vector3(0f, 0f, -0.01f), logA[l] + new Vector3(0f, 0f, 0.02f), 0.23f, -1f, 10, 0f);
            }
            for (int s = 0; s < 2; s++)
            {
                float sz = 3.45f + s * 0.92f;
                k.Box(_dark, new Vector3(-2.44f, 0.32f, sz), new Vector3(1.22f, 0.58f, 0.09f), 0.03f);
                k.Box(_hazard, new Vector3(-2.44f, 0.618f, sz), new Vector3(1.14f, 0.014f, 0.07f), 0f);
            }

            // Electric box with _bulbCool beacon on the east side
            for (int s = -1; s <= 1; s += 2)
                k.Cyl(_dark, new Vector3(2.24f + s * 0.22f, 0f, 4.08f), new Vector3(2.24f + s * 0.22f, 0.96f, 4.08f), 0.035f, -1f, 8);
            k.Box(_teal, new Vector3(2.24f, 1.38f, 4.08f), new Vector3(0.66f, 0.88f, 0.42f), 0.03f);
            k.Box(_dark, new Vector3(2.24f, 1.38f, 3.865f), new Vector3(0.54f, 0.74f, 0.03f), 0.01f);
            k.Box(_hazard, new Vector3(2.24f, 1.54f, 3.844f), new Vector3(0.36f, 0.16f, 0.01f), 0f);
            k.Cyl(_red, new Vector3(2.12f, 1.24f, 3.85f), new Vector3(2.12f, 1.24f, 3.82f), 0.04f, -1f, 8, 0.006f);
            k.Cyl(_green, new Vector3(2.34f, 1.24f, 3.85f), new Vector3(2.34f, 1.24f, 3.82f), 0.04f, -1f, 8, 0.006f);
            k.Cyl(_dark, new Vector3(2.24f, 1.82f, 4.08f), new Vector3(2.24f, 1.88f, 4.08f), 0.08f, -1f, 10, 0.01f);
            k.Ball(_bulbCool, new Vector3(2.24f, 1.96f, 4.08f), new Vector3(0.18f, 0.2f, 0.18f), 8);
            k.Tube(_black, 0.025f, new Vector3(1.92f, 1.08f, 4.08f), new Vector3(1.52f, 0.16f, 4.18f), new Vector3(0.84f, 0.36f, 4.16f));
        }
    }
}
#endif
