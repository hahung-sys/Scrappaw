#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;

namespace Scrappaw.Editor
{
    // Everything that was not on the map before: ground details, signs, the park, the scrapyard, houses, cables and air.
    public static partial class DistrictBuilder
    {
        // ------------------------------------------------------------------ new obstacles

        /// <summary>Collider for a new prop. Warns when it crowds a patrol route, an extract, a drop zone or loot.</summary>
        internal static void Block(float x, float z, float w, float h, float d, float yaw = 0f)
        {
            BoxCollider box = Solid(new Vector3(x, _base + h * 0.5f, z), new Vector3(w, h, d), "Street_Solid");
            box.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            foreach (var (point, keep, what) in KeepClear())
            {
                Vector3 local = box.transform.InverseTransformPoint(new Vector3(point.x, _base + h * 0.5f, point.z));
                float dx = Mathf.Max(0f, Mathf.Abs(local.x) - w * 0.5f), dz = Mathf.Max(0f, Mathf.Abs(local.z) - d * 0.5f);
                float gap = Mathf.Sqrt(dx * dx + dz * dz);
                if (gap < keep) Debug.LogWarning($"[SCRAPPAW] New prop at ({x}, {z}) is {gap:0.0}m from {what} (needs {keep}m).");
            }
        }

        /// <summary>The map that is being dressed, and the height of what is painted on its ground.</summary>
        internal static RaidMapDef _site = HemChoCuLayout.Map;
        internal static System.Func<float, float, float> _groundY = MarketGroundY;
        internal static List<(Vector3, float, string)> _keepClear;

        private static List<(Vector3, float, string)> KeepClear()
        {
            if (_keepClear != null) return _keepClear;
            _keepClear = new List<(Vector3, float, string)>();
            foreach (var e in _site.enemySpawns)
                foreach (Vector3 p in e.route) _keepClear.Add((p, 1.1f, "a patrol point"));
            foreach (Vector3 p in _site.airdropSpots) _keepClear.Add((p, 2.6f, "a supply drop"));
            foreach (var e in Object.FindObjectsByType<ExtractZone>(FindObjectsSortMode.None)) _keepClear.Add((e.transform.position, 3.4f, e.name));
            foreach (var c in Object.FindObjectsByType<LootCrate>(FindObjectsSortMode.None)) _keepClear.Add((c.transform.position, 1.7f, c.name));
            foreach (var g in Object.FindObjectsByType<GroundPickup>(FindObjectsSortMode.None)) _keepClear.Add((g.transform.position, 0.9f, g.name));
            return _keepClear;
        }

        /// <summary>Height of the floor that <see cref="Put"/> and <see cref="Block"/> work on. Set it back to 0 after building on raised or sunken ground.</summary>
        internal static float _base;

        internal static PropKit Put(float x, float z, float yaw = 0f, float y = 0f)
        {
            var p = new Vector3(x, _base + y, z);
            return K(p).At(p, Quaternion.Euler(0f, yaw, 0f));
        }

        // ------------------------------------------------------------------ signal relays

        /// <summary>Each with a barrier and crates to hide behind on arrival.</summary>
        private static void BuildRelays()
        {
            var look = new SignalRelays.Look { floor = _wall, legs = _steel, braces = _dark, paint = _teal, trim = _tread, strap = _amber };
            foreach (RelayDef relay in HemChoCuLayout.Map.relays)
            {
                SignalRelays.Build(relay, look, _room);
                Block(relay.pos.x, relay.pos.z, SignalRelays.Size.x, SignalRelays.Size.y, SignalRelays.Size.z, relay.yaw);
            }
            void Barrier(float x, float z, float yaw)
            {
                JerseyBarrier(Put(x, z, yaw));
                Block(x, z, 3.4f, 1.05f, 0.74f, yaw);
            }
            void Boxes(float x, float z, float yaw)
            {
                var p = new Vector3(x, 0f, z);
                Crate(K(p), p, 0.95f, yaw);
                Crate(K(p), p + new Vector3(0.12f, 0.95f, 0.05f), 0.62f, yaw + 14f);
                Block(x, z, 1f, 1.5f, 1f, yaw);
            }
            Barrier(-81.4f, 57.6f, 4f);
            Boxes(-78.9f, 63.6f, 12f);
            Barrier(50.4f, 66.6f, 84f);
            Boxes(59.2f, 68.6f, -10f);
        }

        // ------------------------------------------------------------------ ground

        internal static float GroundY(float x, float z) => _groundY(x, z);

        internal static float MarketGroundY(float x, float z)
        {
            (float x, float z, float w, float d)[] pads =
            {
                (0f, -46f, 36f, 24f), (0f, -6f, 56f, 44f), (-56f, -10f, 38f, 38f), (-55f, 42f, 44f, 46f),
                (0f, 46f, 48f, 42f), (54f, 42f, 42f, 44f), (56f, -14f, 42f, 48f), (-107f, -5.75f, 29f, 39.5f), (-105.5f, -39.9f, 32f, 7.8f), (-62.5f, 105.5f, 49f, 32.8f), (62.5f, 105.5f, 49f, 32.8f)
            };
            if (HemChoCuLayout.Mound.Contains(new Vector2(x, z))) return HemChoCuLayout.MoundHeight + 0.006f;
            foreach (var p in pads)
                if (Mathf.Abs(x - p.x) < p.w * 0.5f && Mathf.Abs(z - p.z) < p.d * 0.5f) return 0.056f;
            return 0.006f;
        }

        internal static void Mark(Material mat, float x, float z, float w, float d, float yaw, float lift = 0f) => GroundDecal(mat, x, z, w, d, yaw, GroundY(x, z) + lift);

        private static void BuildGroundDetails()
        {
            // Dark land under the houses beyond the wall
            BuildEastBackdrop();

            // Rain puddles: thick on the streets, thin on the paving
            for (int i = 0; i < 74; i++)
            {
                float x = Rand(-84f, 84f), z = Rand(-58f, 84f), s = Rand(1.6f, 4.2f);
                if (i < 40)
                {
                    bool west = i % 2 == 0;
                    if (i % 4 < 2) x = (west ? -31f : 31f) + Rand(-4f, 4f);
                    else z = (west ? -31f : 19f) + Rand(-4f, 4f);
                }
                Mark(_wetPatch, x, z, s, s * Rand(0.5f, 0.9f), Rand(0f, 360f), 0.002f);
            }
            for (int i = 0; i < 26; i++) Mark(_stain, Rand(-84f, 84f), Rand(-58f, 84f), Rand(1.2f, 2.6f), Rand(1.2f, 2.6f), Rand(0f, 360f), 0.004f);

            // Repaired strips in the asphalt, kerb lines along both avenues
            foreach (var (x, z, w, d) in new[]
            {
                (-31.5f, -44f, 3.4f, 6.5f), (-30f, 2f, 2.6f, 9f), (-33f, 34f, 1.2f, 16f), (31.5f, -50f, 3f, 7f), (30.4f, 2f, 1.3f, 14f), (29.6f, 52f, 2.8f, 10f),
                (-12f, 73f, 14f, 1.4f), (16f, 76f, 5f, 4f), (-40f, 77f, 1.4f, 12f), (52f, 74f, 12f, 1.4f), (-81f, 4f, 3.4f, 7f), (-80f, -34f, 1.3f, 13f), (-79.5f, 32f, 4f, 3f),
                (81.5f, 6f, 1.4f, 15f), (80f, 46f, 4f, 6f), (-52f, 16f, 9f, 1.3f), (10f, 20.6f, 11f, 1.3f), (-4f, -31.6f, 10f, 1.4f), (60f, 14f, 7f, 2.4f)
            }) Put(x, z).Box(_patch, new Vector3(0f, -0.045f, 0f), new Vector3(w, 0.1f, d), 0f);
            foreach (float x in new[] { -36.4f, -28.7f, 28.7f, 34.2f })
                for (float z = -58f; z < 84f; z += 8f)
                    if (GroundY(x, z) < 0.01f && Mathf.Abs(z + 31f) > 6f && Mathf.Abs(z - 19f) > 6f) Mark(_zebra, x, z, 7.4f, 0.14f, 90f, 0.007f);
            for (int i = 0; i < 70; i++) Mark(_leaves, Rand(-85f, 85f), Rand(-84f, 85f), Rand(1.6f, 2.6f), Rand(1.6f, 2.6f), Rand(0f, 360f), 0.006f);

            // Painted words for drivers, parking bays, paw prints on the way to the bunker
            foreach (float side in new[] { -1f, 1f })
            {
                Mark(_stencilSlow, side * 31f, -21.4f, 4.4f, 1.8f, 0f, 0.008f);
                Mark(_stencilSlow, side * 31f, 10.4f, 4.4f, 1.8f, 0f, 0.008f);
            }
            for (int i = 0; i < 6; i++) Mark(_zebra, -70.5f + i * 6.4f, 27.6f, 5.2f, 0.16f, 90f, 0.008f);
            for (int i = 0; i < 3; i++) Mark(_stencilP, -61.0f + i * 6.4f, 24.6f, 1.3f, 1.7f, 0f, 0.009f);
            for (int i = 0; i < 9; i++) Mark(_stencilPaw, (i % 2 == 0 ? -0.35f : 0.35f) + Mathf.Sin(i * 0.8f) * 0.5f, -60.6f + i * 1.5f, 0.6f, 0.6f, Rand(-14f, 14f), 0.008f);

            // Drain grates along the kerbs
            foreach (float x in new[] { -28.6f, 28.6f, -35.6f, 34.4f })
                for (float z = -52f; z < 80f; z += 22f)
                {
                    PropKit k = Put(x, z, 0f, GroundY(x, z));
                    k.Box(_void, new Vector3(0f, 0.003f, 0f), new Vector3(0.5f, 0.012f, 0.9f), 0f);
                    for (int i = 0; i < 6; i++) k.Box(_dark, new Vector3(0f, 0.012f, -0.38f + i * 0.152f), new Vector3(0.5f, 0.018f, 0.06f), 0f);
                    k.Box(_dark, new Vector3(-0.27f, 0.012f, 0f), new Vector3(0.05f, 0.02f, 0.96f), 0f);
                    k.Box(_dark, new Vector3(0.27f, 0.012f, 0f), new Vector3(0.05f, 0.02f, 0.96f), 0f);
                }
        }

        // ------------------------------------------------------------------ market

        private static void BuildMarketDressing()
        {
            // Welcome gate at the south edge
            foreach (float x in new[] { -7.5f, 7.5f })
            {
                PropKit k = Put(x, -27.6f);
                k.Box(_wall, new Vector3(0f, 0.3f, 0f), new Vector3(0.95f, 0.6f, 0.95f), 0.05f);
                k.Box(_red, new Vector3(0f, 2.5f, 0f), new Vector3(0.5f, 4.2f, 0.5f), 0.05f);
                k.Box(_brass, new Vector3(0f, 0.75f, 0f), new Vector3(0.6f, 0.16f, 0.6f), 0.03f);
                k.Box(_brass, new Vector3(0f, 4.0f, 0f), new Vector3(0.6f, 0.16f, 0.6f), 0.03f);
                PaperLantern(k, new Vector3(0f, 3.1f, -0.62f), 0.34f);
                Block(x, -27.6f, 0.9f, 4f, 0.9f);
            }
            PropKit g = Put(0f, -27.6f);
            g.Box(_red, new Vector3(0f, 4.45f, 0f), new Vector3(16.4f, 0.3f, 0.36f), 0.05f);
            g.Box(_woodDark, new Vector3(0f, 4.12f, 0f), new Vector3(15f, 0.16f, 0.24f), 0.03f);
            for (int i = 0; i < 27; i++) g.Cyl(_rustPaint, new Vector3(-8.1f + i * 0.62f, 4.72f, -0.62f), new Vector3(-8.1f + i * 0.62f, 5.0f, 0.35f), 0.17f, -1f, 8);
            for (int i = 0; i < 4; i++) PaperLantern(g, new Vector3(-4.5f + i * 3f, 3.5f, -0.35f), 0.28f);
            Neon("Market", new Vector3(0f, 5.65f, -27.7f), 7.6f, 1.52f, 1.5f, 4.6f, Palette.LanternAmber, 3.5f, 12f);

            // Bulb strings across the lanes
            foreach (float z in new[] { -21f, -11f, 0f, 10f })
            {
                BulbString(new Vector3(-13.4f, 3.3f, z), new Vector3(0f, 4.4f, z + 1.4f), 11);
                BulbString(new Vector3(0f, 4.4f, z + 1.4f), new Vector3(13.4f, 3.3f, z), 11);
            }

            // Baskets next to every stall on the side away from its crate
            int n = 0;
            foreach (Vector3 p in new[]
            {
                new Vector3(-16f, 0f, -20f), new Vector3(16f, 0f, -20f), new Vector3(-16f, 0f, -10f), new Vector3(16f, 0f, -10f), new Vector3(-16f, 0f, 1f),
                new Vector3(16f, 0f, 1f), new Vector3(-16f, 0f, 11f), new Vector3(16f, 0f, 11f), new Vector3(7f, 0f, 7f)
            })
            {
                if (p.x > 15f && (p.z == -10f || p.z == 11f)) continue; // a loot crate stands there
                Baskets(p.x - 3.45f, p.z - 0.35f, n++);
                Block(p.x - 3.45f, p.z - 0.35f, 1f, 0.8f, 1f);
            }

            Motorbike(new Vector3(-21.6f, 0.04f, -25.4f), 24f, _red);
            Block(-21.6f, -25.4f, 0.7f, 1.1f, 1.9f, 24f);
            Motorbike(new Vector3(-23.2f, 0.04f, -25.2f), 18f, _sea);
            Block(-23.2f, -25.2f, 0.7f, 1.1f, 1.9f, 18f);
            Motorbike(new Vector3(22.4f, 0.04f, -25.3f), -30f, _cream);
            Block(22.4f, -25.3f, 0.7f, 1.1f, 1.9f, -30f);
            Motorbike(new Vector3(-41.2f, 0.04f, -26.4f), 80f, _green);
            Block(-41.2f, -26.4f, 0.7f, 1.1f, 1.9f, 80f);

            foreach (var (x, z) in new[] { (-26f, -27f), (26f, -27f), (-26f, 14.6f), (26f, 14.6f), (-16.4f, -56.4f), (16.4f, -56.4f), (-38.6f, -27.4f) }) Planter(x, z);
        }

        internal static void PaperLantern(PropKit k, Vector3 p, float r)
        {
            k.Ball(_lanternRed, p, new Vector3(r * 2f, r * 1.7f, r * 2f), 14);
            k.Cyl(_brass, p + Vector3.up * r * 0.72f, p + Vector3.up * r * 0.95f, r * 0.45f, -1f, 10);
            k.Cyl(_brass, p + Vector3.down * r * 0.95f, p + Vector3.down * r * 0.72f, r * 0.45f, -1f, 10);
            k.Cyl(_red, p + Vector3.down * r * 1.7f, p + Vector3.down * r * 0.9f, r * 0.12f, -1f, 6);
            k.Cyl(_black, p + Vector3.up * r * 0.9f, p + Vector3.up * (r * 0.9f + 0.3f), 0.015f, -1f, 5);
        }

        internal static void BulbString(Vector3 a, Vector3 b, int bulbs)
        {
            PropKit k = K((a + b) * 0.5f);
            Vector3 prev = a;
            for (int i = 1; i <= bulbs + 1; i++)
            {
                float t = i / (bulbs + 1f);
                Vector3 p = Vector3.Lerp(a, b, t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * 0.55f;
                k.Cyl(_black, prev, p, 0.015f, -1f, 4, 0f);
                if (i <= bulbs) k.Ball(i % 4 == 1 ? _bulbPink : i % 4 == 3 ? _bulbCool : _bulb, p + Vector3.down * 0.09f, new Vector3(0.12f, 0.15f, 0.12f), 6);
                prev = p;
            }
        }

        private static void Baskets(float x, float z, int variant)
        {
            PropKit k = Put(x, z, variant * 23f, 0.04f);
            for (int i = 0; i < 3; i++)
            {
                float y = i * 0.22f, r = 0.46f - i * 0.03f;
                k.Cyl(i % 2 == 0 ? _woodLight : _card, new Vector3(0f, y, 0f), new Vector3(0f, y + 0.22f, 0f), r * 0.8f, r, 16);
                k.Ring(_woodDark, new Vector3(0f, y + 0.21f, 0f), Vector3.up, r, 0.03f, 16);
            }
            Material m = variant % 3 == 0 ? _leaf : variant % 3 == 1 ? _amber : _red;
            for (int i = 0; i < 9; i++)
            {
                float a = i * 2.4f, d = 0.1f * Mathf.Sqrt(i);
                k.Ball(m, new Vector3(Mathf.Cos(a) * d, 0.72f - d * 0.2f, Mathf.Sin(a) * d), Vector3.one * 0.2f, 7);
            }
        }

        internal static void Planter(float x, float z)
        {
            PropKit k = Put(x, z, 0f, GroundY(x, z) - 0.01f);
            k.Box(_wall, new Vector3(0f, 0.28f, 0f), new Vector3(1.5f, 0.56f, 1.5f), 0.05f);
            k.Box(_soil, new Vector3(0f, 0.55f, 0f), new Vector3(1.26f, 0.06f, 1.26f), 0f);
            for (int i = 0; i < 7; i++)
            {
                float a = i * 0.9f + x;
                k.Ball(i % 3 == 0 ? _leafWarm : _leaf, new Vector3(Mathf.Cos(a) * 0.36f, 0.78f + i % 2 * 0.2f, Mathf.Sin(a) * 0.36f), new Vector3(0.62f, 0.55f, 0.62f), 8);
            }
            for (int i = 0; i < 5; i++) k.Ball(i % 2 == 0 ? _red : _amber, new Vector3(Mathf.Cos(i * 1.3f) * 0.42f, 1.08f, Mathf.Sin(i * 1.3f) * 0.42f), Vector3.one * 0.13f, 6);
            Block(x, z, 1.5f, 1f, 1.5f);
        }

        // ------------------------------------------------------------------ rooms

        private static void BuildInteriors()
        {
            // Diner: chequered tiles, warm windows and posters on the back wall
            Put(-56f, -10f).Box(_checker, new Vector3(0f, 0.03f, 0f), new Vector3(24.8f, 0.044f, 22.8f), 0f);
            PropKit k = Put(-56f, 1.36f);
            for (int i = 0; i < 5; i++) if (i != 2) Window(k, new Vector3(-9.6f + i * 4.8f, 2.2f, 0f), 1.5f, 1.5f, i % 2 == 0 ? _winCat : _winWarm);
            k.Picture(_posters[1], new Vector3(-7.2f, 2.0f, -0.03f), 0.8f, 1.12f);
            k.Picture(_posters[2], new Vector3(7.2f, 2.0f, -0.03f), 0.8f, 1.12f);
            k.Box(_woodDark, new Vector3(0f, 2.75f, -0.18f), new Vector3(7.4f, 0.08f, 0.36f), 0.02f);
            for (int i = 0; i < 16; i++) k.Cyl(i % 3 == 0 ? _amber : i % 3 == 1 ? _green : _red, new Vector3(-3.4f + i * 0.45f, 2.79f, -0.18f), new Vector3(-3.4f + i * 0.45f, 3.08f, -0.18f), 0.08f, 0.05f, 8);

            FrontWall(-63.15f, -22.62f, 10.9f, 0);
            FrontWall(-48.85f, -22.62f, 10.9f, 1);

            // Garage: oil stains and tools on the pillar line
            for (int i = 0; i < 9; i++) Mark(_stain, Rand(-70f, -42f), Rand(44f, 56f), Rand(1.5f, 3f), Rand(1.5f, 3f), Rand(0f, 360f), 0.005f);

            // Warehouse: shipping marks on the floor, shelves of light on the back wall
            foreach (float x in new[] { -9f, 9f })
                for (int i = 0; i < 4; i++) Mark(_lane, x, 30.5f + i * 5.4f, 5.2f, 0.2f, 90f, 0.006f);
            Mark(_stencilCargo, 0f, 38.2f, 5.6f, 1.75f, 0f, 0.007f);
            k = Put(0f, 64.2f);
            for (int i = 0; i < 6; i++) Window(k, new Vector3(-17.5f + i * 7f, 2.9f, 0f), 2.2f, 0.9f, i == 2 || i == 5 ? _winWarm : _winDark);
            k.Picture(_map, new Vector3(7.0f, 1.7f, -0.05f), 1.9f, 1.4f);
            Mark(_rug, 0f, 60.2f, 5.4f, 3.6f, 0f, 0.012f);
            k = Put(-14.5f, 26.2f);
            foreach (float x in new[] { -5.2f, 5.2f }) Window(k, new Vector3(x, 2.4f, 0f), 1.9f, 1.3f, _winDark);
            k.Picture(_stencilCargo, new Vector3(0f, 2.3f, -0.02f), 4.8f, 1.5f);
            k = Put(14.5f, 26.2f);
            foreach (float x in new[] { -5.2f, 5.2f }) Window(k, new Vector3(x, 2.4f, 0f), 1.9f, 1.3f, _winDark);
            k.Picture(_posters[0], new Vector3(-1.4f, 1.9f, -0.03f), 1.0f, 1.4f, Quaternion.Euler(0f, 0f, -3f));
            k.Picture(_posters[1], new Vector3(0.1f, 1.95f, -0.03f), 1.0f, 1.4f, Quaternion.Euler(0f, 0f, 2f));
            k.Picture(_posters[2], new Vector3(1.6f, 1.88f, -0.03f), 1.0f, 1.4f, Quaternion.Euler(0f, 0f, -1f));

            // Tech shop: tiles, wall of screens
            Put(55f, 44f).Box(_tile, new Vector3(0f, 0.03f, 0f), new Vector3(26.8f, 0.044f, 24.8f), 0f);
            k = Put(55f, 56.36f);
            for (int i = 0; i < 9; i++)
            {
                float x = -10.4f + i * 2.6f;
                k.Box(_black, new Vector3(x, 2.35f, -0.05f), new Vector3(2.1f, 1.36f, 0.14f), 0.03f);
                k.Picture(i % 3 == 1 ? _server : _screen, new Vector3(x, 2.35f, -0.13f), 1.96f, 1.22f);
            }
            k.Tube(_dark, 0.05f, new Vector3(-12.4f, 3.2f, -0.1f), new Vector3(12.4f, 3.2f, -0.1f));
            FrontWall(47.3f, 30.38f, 11.7f, 2);
            FrontWall(62.7f, 30.38f, 11.7f, 3);

            // North wall of the district: house backs, murals and air conditioners
            k = Put(0f, 86.92f);
            for (int i = 0; i < 22; i++)
            {
                float x = -82f + i * 7.8f;
                if (OnStreet(x, HemChoCuLayout.AvenueWest) || OnStreet(x, HemChoCuLayout.AvenueEast)) continue; // the wall is open here
                k = Put(x, 86.92f);
                if (i % 3 == 0) k.Picture(_posters[i / 3 % 3], new Vector3(0f, 2.0f, -0.12f), 1.1f, 1.55f, Quaternion.Euler(0f, 0f, i % 2 == 0 ? 2f : -3f));
                else if (i % 3 == 1) Window(k, new Vector3(0f, 2.5f, 0f), 1.5f, 1.5f, i % 2 == 0 ? _winWarm : _winCat);
                else AirConditioner(k, new Vector3(0f, 2.9f, -0.35f));
            }
        }

        /// <summary>Street side of a shop wall: shutter, lit window, drainpipe, air conditioner.</summary>
        internal static void FrontWall(float x, float z, float width, int variant)
        {
            PropKit k = Put(x, z);
            float w = width * 0.5f;
            for (int i = 0; i < 9; i++) k.Box(variant % 2 == 0 ? _teal : _rustPaint, new Vector3(-w * 0.45f, 0.35f + i * 0.24f, -0.03f), new Vector3(3.2f, 0.21f, 0.07f), 0.025f); // roller shutter
            k.Box(_dark, new Vector3(-w * 0.45f, 2.55f, -0.1f), new Vector3(3.5f, 0.34f, 0.3f), 0.05f);
            Window(k, new Vector3(w * 0.42f, 1.75f, 0f), 2.3f, 1.4f, variant % 2 == 0 ? _winWarm : _winCat);
            for (int i = 0; i < 6; i++) k.Box(i % 2 == 0 ? _fabricRust : _fabricCream, new Vector3(w * 0.42f - 1.25f + i * 0.5f, 2.72f, -0.38f), new Vector3(0.5f, 0.04f, 0.85f), 0.01f, Quaternion.Euler(-24f, 0f, 0f));
            k.Tube(_dark, 0.06f, new Vector3(w * 0.92f, 3.3f, -0.12f), new Vector3(w * 0.92f, 0.1f, -0.12f));
            k.Picture(_posters[variant % 3], new Vector3(w * 0.04f, 1.55f, -0.03f), 0.75f, 1.05f, Quaternion.Euler(0f, 0f, variant * 2f - 3f));
        }

        internal static void AirConditioner(PropKit k, Vector3 p)
        {
            k.Box(_cream, p, new Vector3(1.1f, 0.72f, 0.5f), 0.05f);
            k.Cyl(_dark, p + new Vector3(-0.15f, 0f, -0.24f), p + new Vector3(-0.15f, 0f, -0.28f), 0.27f, -1f, 16);
            for (int i = 0; i < 3; i++) k.Box(_steel, p + new Vector3(-0.15f, 0f, -0.285f), new Vector3(0.5f, 0.03f, 0.02f), 0f, Quaternion.Euler(0f, 0f, i * 60f));
            k.Tube(_dark, 0.03f, p + new Vector3(0.45f, -0.3f, -0.1f), p + new Vector3(0.45f, -2.6f, 0.2f));
        }

        // ------------------------------------------------------------------ signs

        internal static void Neon(string name, Vector3 c, float w, float h, float glow, float legBase, Color light, float intensity, float range, bool flicker = false)
        {
            Material face = SignMaterial(name, glow);
            Quaternion tilt = Quaternion.Euler(32f, 0f, 0f);
            PropKit k = K(c).At(c, tilt);
            k.Box(_dark, new Vector3(0f, 0f, 0.07f), new Vector3(w + 0.16f, h + 0.16f, 0.12f), 0.03f);
            k.Picture(face, new Vector3(0f, 0f, -0.001f), w, h);
            k.At(0f, 0f, 0f);
            for (int s = -1; s <= 1; s += 2) k.Cyl(_dark, new Vector3(c.x + s * w * 0.36f, legBase, c.z + 0.12f), new Vector3(c.x + s * w * 0.36f, c.y, c.z + 0.12f), 0.05f, -1f, 8);
            Light l = PointLight("Neon_" + name, c + new Vector3(0f, -0.9f, -2.6f), light, intensity, range);
            if (flicker) l.gameObject.AddComponent<LightFlicker>().calmSeconds = new Vector2(3f, 9f);
        }

        private static void BuildSignsAndNeon()
        {
            Neon("Diner", new Vector3(-48.8f, 4.15f, -22.1f), 5.2f, 1.3f, 1.6f, 3.3f, Palette.PropAwningWarm, 8f, 11f);
            Neon("Grocery", new Vector3(-63.2f, 4.15f, -22.1f), 3.9f, 1.3f, 1.5f, 3.3f, Palette.RarityUncommon, 5f, 9f, true);
            Neon("Garage", new Vector3(-56f, 4.8f, 59.6f), 5.6f, 1.4f, 1.5f, 3.9f, Palette.LanternAmber, 7f, 12f);
            Neon("Warehouse", new Vector3(-13.6f, 5.0f, 26.8f), 6f, 1.5f, 1.5f, 4.1f, Palette.DangerCoral, 7f, 12f, true);
            Neon("Tech", new Vector3(47.3f, 4.25f, 30.8f), 5.6f, 1.4f, 1.6f, 3.4f, Palette.ArmorBlue, 9f, 12f);
            Neon("Port", new Vector3(45f, 3.95f, -9.2f), 5.6f, 1.4f, 1.4f, 3.0f, Palette.LanternAmber, 6f, 11f);

            // Glow of the machines that already shine by themselves
            PointLight("Glow_Vending", new Vector3(-42f, 1.4f, 0f), Palette.CatnipPurple, 5f, 7f);
            PointLight("Glow_Servers", new Vector3(55.2f, 1.7f, 50.2f), Palette.ArmorBlue, 8f, 11f);
            PointLight("Glow_TechBench", new Vector3(60f, 1.9f, 35f), Palette.ArmorBlue, 4f, 7f);
        }

        // ------------------------------------------------------------------ cat park (south-west)

        private static void BuildPark()
        {
            PropKit k = Put(-61f, -65f);
            k.Box(_grass, new Vector3(0f, -0.03f, 0f), new Vector3(46f, 0.12f, 38f), 0f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_wall, new Vector3(0f, 0.03f, s * 19.1f), new Vector3(46.4f, 0.12f, 0.35f), 0.02f);
                k.Box(_wall, new Vector3(s * 23.1f, 0.03f, 0f), new Vector3(0.35f, 0.12f, 38.2f), 0.02f);
            }
            k.Box(_paving, new Vector3(6f, 0.0f, 0f), new Vector3(34f, 0.1f, 3.2f), 0f);
            k.Box(_paving, new Vector3(0f, 0.002f, 9.5f), new Vector3(3.2f, 0.1f, 19f), 0f);
            k.Cyl(_paving, new Vector3(0f, -0.04f, 0f), new Vector3(0f, 0.06f, 0f), 6.6f, -1f, 40, 0f);

            // Fountain with a waving cat of stone
            k.Cyl(_wall, new Vector3(0f, 0f, 0f), new Vector3(0f, 0.5f, 0f), 3.0f, -1f, 32, 0.05f);
            k.Cyl(_pond, new Vector3(0f, 0.4f, 0f), new Vector3(0f, 0.52f, 0f), 2.62f, -1f, 32, 0f);
            k.Cyl(_wall, new Vector3(0f, 0.3f, 0f), new Vector3(0f, 1.0f, 0f), 0.95f, 0.8f, 20, 0.05f);
            StoneCat(k, new Vector3(0f, 1.0f, 0f));
            for (int i = 0; i < 6; i++) k.Cyl(_leaf, new Vector3(Mathf.Cos(i * 1.1f) * 1.8f, 0.52f, Mathf.Sin(i * 1.1f) * 1.8f), new Vector3(Mathf.Cos(i * 1.1f) * 1.8f, 0.535f, Mathf.Sin(i * 1.1f) * 1.8f), 0.28f, -1f, 10, 0f);
            Block(-61f, -65f, 5.4f, 2.4f, 5.4f);

            foreach (float yaw in new[] { 35f, 145f, 215f, 325f })
            {
                Vector3 o = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 5.4f;
                Bench(-61f + o.x, -65f + o.z, yaw + 180f);
            }

            foreach (var (x, z, s) in new[]
            {
                (-80.5f, -50f, 1.1f), (-72.5f, -52.5f, 0.95f), (-80f, -62f, 1f), (-79f, -76f, 1.15f), (-69f, -80f, 1f),
                (-54f, -79.5f, 1.1f), (-43f, -77f, 1f), (-42f, -51.5f, 0.95f), (-50f, -52f, 1.05f)
            }) Tree(x, z, s);

            // Playground: scratching posts, a tunnel and a giant ball of wool
            k = Put(-73.5f, -69f);
            foreach (var (x, z, h) in new[] { (0f, 0f, 1.5f), (1.5f, 0.6f, 2.2f), (0.6f, 1.6f, 1.0f) })
            {
                for (int i = 0; i < 7; i++) k.Cyl(i % 2 == 0 ? _fabricCream : _woodLight, new Vector3(x, h / 7f * i, z), new Vector3(x, h / 7f * (i + 1), z), 0.16f, -1f, 12);
                k.Cyl(_fabricRust, new Vector3(x, h, z), new Vector3(x, h + 0.12f, z), 0.55f, -1f, 18, 0.04f);
            }
            Block(-72.8f, -68.3f, 2.4f, 1.5f, 2.4f);
            k = Put(-49f, -73f);
            k.Ball(_fabricRust, new Vector3(0f, 0.95f, 0f), Vector3.one * 1.9f, 20);
            for (int i = 0; i < 6; i++) k.Ring(_fabricRust, new Vector3(0f, 0.95f, 0f), Quaternion.Euler(i * 29f, i * 57f, 0f) * Vector3.up, 0.94f, 0.045f, 26);
            k.Tube(_fabricRust, 0.045f, new Vector3(0.7f, 0.12f, -0.5f), new Vector3(1.7f, 0.1f, -0.9f), new Vector3(2.3f, 0.1f, -0.3f), new Vector3(3.1f, 0.1f, -0.8f));
            Block(-49f, -73f, 1.7f, 1.8f, 1.7f);

            foreach (var (x, z) in new[] { (-66f, -58f), (-56f, -58f), (-66.5f, -73f), (-55.5f, -72f) }) FlowerBed(x, z);
            for (int i = 0; i < 90; i++) GrassTuft(Rand(-83f, -39f), Rand(-83f, -47f));

            Neon("Park", new Vector3(-61f, 3.3f, -46.2f), 5.2f, 1.3f, 1.3f, 0f, Palette.RarityUncommon, 6f, 11f);
            Block(-62.9f, -46.1f, 0.4f, 2.6f, 0.4f);
            Block(-59.1f, -46.1f, 0.4f, 2.6f, 0.4f);
            ParkLamp(-66.8f, -62.2f);
            ParkLamp(-46f, -62.6f);
            ParkLamp(-76f, -57f);
            ParkLamp(-60f, -78f);
        }

        internal static void StoneCat(PropKit k, Vector3 p)
        {
            k.Ball(_wall, p + new Vector3(0f, 0.55f, 0.1f), new Vector3(1.1f, 1.25f, 1.15f), 18);
            k.Ball(_wall, p + new Vector3(0f, 1.42f, -0.08f), new Vector3(0.95f, 0.82f, 0.85f), 18);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_wall, p + new Vector3(s * 0.28f, 1.7f, -0.05f), p + new Vector3(s * 0.34f, 2.02f, -0.05f), 0.17f, 0.02f, 10);
                k.Ball(_wall, p + new Vector3(s * 0.3f, 0.12f, -0.45f), new Vector3(0.34f, 0.26f, 0.5f), 10);
                k.Ball(_bulb, p + new Vector3(s * 0.19f, 1.5f, -0.46f), new Vector3(0.13f, 0.15f, 0.08f), 8);
            }
            k.Cyl(_wall, p + new Vector3(0.45f, 0.8f, -0.1f), p + new Vector3(0.72f, 1.55f, -0.22f), 0.15f, -1f, 10);
            k.Ball(_wall, p + new Vector3(0.73f, 1.62f, -0.23f), Vector3.one * 0.36f, 10);
            k.Tube(_wall, 0.12f, p + new Vector3(-0.3f, 0.2f, 0.55f), p + new Vector3(-0.8f, 0.2f, 0.4f), p + new Vector3(-0.95f, 0.45f, 0.1f));
            k.Ball(_leaf, p + new Vector3(-0.3f, 0.95f, -0.3f), new Vector3(0.5f, 0.12f, 0.4f), 8); // moss
        }

        internal static void Bench(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, 0.05f);
            for (int i = 0; i < 3; i++) k.Box(_woodLight, new Vector3(0f, 0.46f, -0.2f + i * 0.2f), new Vector3(2.1f, 0.06f, 0.17f), 0.02f);
            for (int i = 0; i < 2; i++) k.Box(_woodLight, new Vector3(0f, 0.68f + i * 0.2f, -0.36f - i * 0.05f), new Vector3(2.1f, 0.16f, 0.05f), 0.02f, Quaternion.Euler(-14f, 0f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_dark, new Vector3(s * 0.85f, 0.22f, 0f), new Vector3(0.08f, 0.44f, 0.56f), 0.02f);
                k.Box(_dark, new Vector3(s * 0.85f, 0.68f, -0.4f), new Vector3(0.07f, 0.5f, 0.06f), 0.02f, Quaternion.Euler(-14f, 0f, 0f));
            }
            Block(x, z, 2.1f, 0.8f, 0.8f, yaw);
        }

        internal static void Tree(float x, float z, float s, float y = 0f)
        {
            PropKit k = Put(x, z, x * 31f + z * 7f, y);
            k.Cyl(_woodDark, Vector3.zero, new Vector3(0.1f, 1.5f, 0f) * s, 0.24f * s, 0.16f * s, 10);
            k.Cyl(_woodDark, new Vector3(0.1f, 1.4f, 0f) * s, new Vector3(-0.35f, 2.3f, 0.2f) * s, 0.13f * s, 0.07f * s, 8);
            k.Cyl(_woodDark, new Vector3(0.1f, 1.4f, 0f) * s, new Vector3(0.6f, 2.2f, -0.2f) * s, 0.12f * s, 0.06f * s, 8);
            for (int i = 0; i < 11; i++)
            {
                float a = i * 2.4f, r = 0.28f * Mathf.Sqrt(i) * s, size = Rand(0.95f, 1.35f) * s;
                k.Ball(i % 4 == 1 ? _leafWarm : _leaf, new Vector3(Mathf.Cos(a) * r * 1.35f, 2.95f * s - r * 0.55f + Rand(-0.1f, 0.15f), Mathf.Sin(a) * r * 1.35f), new Vector3(size, size * 0.78f, size), 9);
            }
            Mark(_leaves, x + 0.5f, z - 1.4f, 2.8f, 2.8f, x * 17f, y > 0f ? 0.01f : 0.05f);
            if (y > 0f) return; // stands in a planter that is solid already
            K(new Vector3(x, 0f, z)).Ring(_brick, new Vector3(x, 0.08f, z), Vector3.up, 0.75f * s, 0.1f, 18);
            Block(x, z, 0.7f, 2f, 0.7f);
        }

        internal static void FlowerBed(float x, float z)
        {
            PropKit k = Put(x, z, 0f, 0.02f);
            k.Ring(_brick, new Vector3(0f, 0.08f, 0f), Vector3.up, 0.95f, 0.1f, 20);
            k.Cyl(_soil, Vector3.zero, new Vector3(0f, 0.12f, 0f), 0.92f, -1f, 20, 0f);
            for (int i = 0; i < 22; i++)
            {
                float a = i * 2.4f, r = 0.18f * Mathf.Sqrt(i);
                var p = new Vector3(Mathf.Cos(a) * r, 0.1f, Mathf.Sin(a) * r);
                k.Cyl(_leaf, p, p + Vector3.up * 0.24f, 0.05f, 0.01f, 5, 0f);
                k.Ball(i % 3 == 0 ? _red : i % 3 == 1 ? _amber : _fabricCream, p + Vector3.up * 0.28f, new Vector3(0.17f, 0.1f, 0.17f), 6);
            }
        }

        internal static void GrassTuft(float x, float z)
        {
            PropKit k = Put(x, z, x * 77f, 0.02f);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.3f;
                var foot = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.07f;
                k.Cyl(i % 3 == 0 ? _leafWarm : _leaf, foot, foot * 3f + Vector3.up * Rand(0.2f, 0.36f), 0.035f, 0.002f, 4, 0f);
            }
        }

        internal static void ParkLamp(float x, float z)
        {
            PropKit k = Put(x, z);
            k.Cyl(_dark, Vector3.zero, new Vector3(0f, 0.35f, 0f), 0.2f, 0.1f, 12);
            k.Cyl(_dark, new Vector3(0f, 0.3f, 0f), new Vector3(0f, 2.7f, 0f), 0.06f, -1f, 10);
            k.Ball(_bulb, new Vector3(0f, 2.95f, 0f), Vector3.one * 0.44f, 14);
            k.Cyl(_teal, new Vector3(0f, 3.12f, 0f), new Vector3(0f, 3.28f, 0f), 0.34f, 0.06f, 16);
            Block(x, z, 0.35f, 2.6f, 0.35f);
            PointLight("ParkLamp", new Vector3(x, 3.3f, z), Palette.LanternAmber, 11f, 15f);
        }

        // ------------------------------------------------------------------ scrapyard (south-east)

        private static void BuildScrapyard()
        {
            Put(61f, -66f).Box(_yard, new Vector3(0f, -0.03f, 0f), new Vector3(48f, 0.1f, 40f), 0f);
            for (int i = 0; i < 26; i++) Mark(i % 3 == 0 ? _rustStain : _stain, Rand(39f, 83f), Rand(-84f, -48f), Rand(2f, 5f), Rand(2f, 5f), Rand(0f, 360f), 0.022f);
            for (int i = 0; i < 8; i++) Mark(_wetPatch, Rand(41f, 81f), Rand(-82f, -50f), Rand(2f, 4f), Rand(1.4f, 3f), Rand(0f, 360f), 0.024f);

            // Tin fence along the street with a wide gate
            foreach (var (from, to) in new[] { (40f, 55f), (64f, 84f) }) TinFence(from, to, -46f, true);
            Neon("Scrap", new Vector3(59.5f, 4.1f, -46.1f), 6.4f, 1.6f, 1.5f, 3.2f, Palette.PropAwningWarm, 8f, 13f, true);
            foreach (float x in new[] { 55.2f, 63.8f })
            {
                Put(x, -46f).Box(_rust, new Vector3(0f, 1.7f, 0f), new Vector3(0.34f, 3.4f, 0.34f), 0.03f);
                Block(x, -46f, 0.4f, 3f, 0.4f);
            }
            Put(59.5f, -46f).Box(_rust, new Vector3(0f, 3.3f, 0f), new Vector3(9f, 0.24f, 0.24f), 0.03f);

            // Stacks of wrecks
            WreckStack(46f, -56f, 82f, 2, _rustPaint, _sea);
            WreckStack(46.4f, -63f, 95f, 3, _olive, _cream, _red);
            WreckStack(73f, -56f, 6f, 2, _teal, _amber);
            WreckStack(78.5f, -57f, -4f, 3, _cream, _rustPaint, _sea);
            WreckStack(66f, -78.5f, 90f, 2, _red, _olive);

            // Containers, tyres, drums
            PropKit c = Put(47f, -77f, 90f);
            Container(c, _teal);
            Block(47f, -77f, 8.8f, 3f, 3.2f);
            foreach (var (x, z, h) in new[] { (57f, -80f, 5), (58.4f, -80.4f, 3), (57.8f, -79f, 4), (79.5f, -65f, 5), (80.4f, -66.2f, 3), (53.5f, -52f, 3), (54.5f, -53f, 2) })
            {
                PropKit k = Put(x, z);
                for (int i = 0; i < h; i++) k.Ring(_rubber, new Vector3(Rand(-0.06f, 0.06f), 0.18f + i * 0.34f, Rand(-0.06f, 0.06f)), Vector3.up, 0.4f, 0.18f, 18);
            }
            Block(57.7f, -79.8f, 2.6f, 1.6f, 2.4f);
            Block(79.95f, -65.6f, 2f, 1.6f, 2.2f);
            Block(54f, -52.5f, 2.1f, 1f, 2.1f);
            PropKit d = Put(0f, 0f);
            int drum = 0;
            foreach (var (x, z) in new[] { (75.5f, -80f), (76.6f, -79.4f), (76.4f, -80.8f), (77.6f, -80.3f) })
            {
                d = K(new Vector3(x, 0f, z));
                Drum(d, new Vector3(x, 0.02f, z), drum++ % 2 == 0 ? _rust : _teal);
                d.At(0f, 0f, 0f);
            }
            Block(76.5f, -80.1f, 3f, 1f, 2.2f);

            ScrapHeap(60f, -68f, 3.4f);
            ScrapHeap(71f, -69.5f, 2.6f);
            Block(60f, -68f, 5.2f, 1.6f, 4.8f);
            Block(71f, -69.5f, 4f, 1.4f, 3.6f);

            // Magnet crane over the heap
            PropKit cr = Put(52.5f, -69f);
            cr.Box(_dark, new Vector3(0f, 0.35f, 0f), new Vector3(2.8f, 0.7f, 2.8f), 0.05f);
            cr.Box(_amber, new Vector3(0f, 1.6f, 0f), new Vector3(2.1f, 1.8f, 2.1f), 0.08f);
            cr.Box(_carGlass, new Vector3(0.3f, 1.8f, -0.3f), new Vector3(1.7f, 0.9f, 1.75f), 0.05f);
            cr.Box(_hazard, new Vector3(0f, 0.85f, -1.07f), new Vector3(2.0f, 0.3f, 0.02f), 0f);
            Vector3 root = new Vector3(0.8f, 2.4f, 0.6f), tip = new Vector3(7.4f, 6.6f, 0.9f);
            for (int s = -1; s <= 1; s += 2) cr.Cyl(_amber, root + Vector3.forward * s * 0.42f, tip + Vector3.forward * s * 0.12f, 0.1f, 0.07f, 8);
            for (int i = 0; i < 9; i++)
            {
                Vector3 a = Vector3.Lerp(root, tip, i / 9f), b = Vector3.Lerp(root, tip, (i + 1) / 9f);
                float sa = (i % 2 == 0 ? 1f : -1f) * Mathf.Lerp(0.42f, 0.12f, i / 9f), sb = -(i % 2 == 0 ? 1f : -1f) * Mathf.Lerp(0.42f, 0.12f, (i + 1) / 9f);
                cr.Cyl(_amber, a + Vector3.forward * sa, b + Vector3.forward * sb, 0.045f, -1f, 6);
            }
            cr.Cyl(_black, tip, tip + Vector3.down * 3.0f, 0.03f, -1f, 6);
            cr.Cyl(_dark, tip + Vector3.down * 3.4f, tip + Vector3.down * 3.0f, 0.75f, 0.5f, 20);
            Block(52.5f, -69f, 2.8f, 2.6f, 2.8f);
            PointLight("ScrapLamp", new Vector3(59.5f, 4.6f, -66f), Palette.LanternAmber, 14f, 18f);
            PointLight("ScrapLamp_E", new Vector3(75f, 4.2f, -62f), Palette.LanternAmber, 10f, 15f);
        }

        /// <summary>Fence of odd tin sheets along X or Z.</summary>
        internal static void TinFence(float from, float to, float line, bool alongX)
        {
            float w = to - from, yaw = alongX ? 0f : 90f;
            int n = Mathf.RoundToInt(w / 0.9f);
            for (int i = 0; i < n; i++)
            {
                float at = from + (i + 0.5f) * w / n, h = 1.75f + Rand(-0.12f, 0.2f);
                PropKit k = alongX ? Put(at, line) : Put(line, at, yaw);
                Material m = Pick(_rust, _teal, _rustPaint, _steel, _rust);
                k.Box(m, new Vector3(0f, h * 0.5f, 0f), new Vector3(w / n - 0.02f, h, 0.05f), 0f, Quaternion.Euler(0f, 0f, Rand(-1.5f, 1.5f)));
                for (int r = 0; r < 4; r++) k.Box(m, new Vector3(-0.32f + r * 0.21f, h * 0.5f, 0f), new Vector3(0.08f, h, 0.1f), 0.02f);
                if (i % 4 == 0) k.Box(_dark, new Vector3(-0.4f, 1f, 0.1f), new Vector3(0.12f, 2f, 0.12f), 0.02f);
            }
            float mid = (from + to) * 0.5f;
            Block(alongX ? mid : line, alongX ? line : mid, w, 1.9f, 0.3f, yaw);
        }

        internal static void WreckStack(float x, float z, float yaw, int layers, params Material[] paints)
        {
            for (int i = 0; i < layers; i++)
            {
                PropKit k = Put(x + Rand(-0.15f, 0.15f), z + Rand(-0.15f, 0.15f), yaw + Rand(-6f, 6f));
                Car(k, paints[i % paints.Length], i == layers - 1, i * 1.36f);
            }
            Block(x, z, 2.5f, 1.5f * layers, 4.9f, yaw);
        }

        internal static void ScrapHeap(float x, float z, float r)
        {
            PropKit k = Put(x, z);
            k.Ball(_soil, new Vector3(0f, 0.05f, 0f), new Vector3(r * 1.7f, r * 0.75f, r * 1.6f), 16);
            for (int i = 0; i < 62; i++)
            {
                float a = i * 2.4f, t = Mathf.Sqrt(i / 62f), d = t * r * 0.82f;
                var p = new Vector3(Mathf.Cos(a) * d, r * 0.4f * Mathf.Sqrt(Mathf.Max(0f, 1f - t * t)) + 0.1f, Mathf.Sin(a) * d * 0.94f);
                Quaternion q = Quaternion.Euler(Rand(-40f, 40f), Rand(0f, 360f), Rand(-40f, 40f));
                Material m = Pick(_rust, _rust, _steel, _teal, _rustPaint, _dark, _cream, _amber);
                switch (i % 5)
                {
                    case 0: k.Box(m, p, new Vector3(Rand(0.5f, 1.1f), 0.06f, Rand(0.4f, 0.8f)), 0.01f, q); break;
                    case 1: k.Cyl(m, p - q * Vector3.up * 0.5f, p + q * Vector3.right * 0.7f, 0.06f, -1f, 7); break;
                    case 2: k.Box(m, p, new Vector3(0.5f, 0.42f, 0.46f), 0.05f, q); break;
                    case 3: k.Ring(i % 2 == 0 ? _rubber : _steel, p, q * Vector3.up, 0.3f, 0.09f, 14); break;
                    default: k.Cyl(m, p, p + q * Vector3.up * 0.5f, 0.2f, -1f, 10); break;
                }
            }
        }

        // ------------------------------------------------------------------ strip along the north wall

        private static void BuildNorthStrip()
        {
            Van(Put(-22f, 82.6f, 84f), _mint);
            Block(-22f, 82.6f, 2.4f, 1.9f, 5.6f, 84f);
            Car(Put(20f, 82f, 97f), _amber, true);
            Block(20f, 82f, 2.4f, 1.5f, 4.8f, 97f);
            foreach (var (x, z) in new[] { (-10f, 84.6f), (10f, 84.6f), (-45f, 84.4f), (48f, 84.4f) }) Planter(x, z);
            Motorbike(new Vector3(40.5f, 0f, 84.8f), 172f, _red);
            Block(40.5f, 84.8f, 0.7f, 1.1f, 1.9f, 172f);
            Motorbike(new Vector3(42f, 0f, 84.7f), 180f, _black);
            Block(42f, 84.7f, 0.7f, 1.1f, 1.9f, 180f);
            for (int i = 0; i < 3; i++)
            {
                float x = 60f + i * 2.6f;
                Dumpster(Put(x, 84.8f), i == 1 ? _rustPaint : _olive);
                Block(x, 84.8f, 2.4f, 1.3f, 1.5f);
            }
        }

        /// <summary>Things people left along the east and west walls, so those lanes are not bare.</summary>
        private static void BuildSideLanes()
        {
            foreach (var (x, z) in new[] { (-84.6f, -38f), (-84.6f, -6f), (-84.6f, 26.4f), (-84.6f, 50f), (84.6f, 14f), (84.6f, 40f), (84.6f, 58f), (84.6f, -6f), (-22f, 73f), (22f, 71f) })
            {
                Planter(x, z);
                Tree(x, z, 0.86f, 0.5f);
            }
            Car(Put(-83.6f, 8f, 3f), _sea, true);
            Block(-83.6f, 8f, 2.4f, 1.5f, 4.8f, 3f);
            Van(Put(-83.4f, -22f, 178f), _rose);
            Block(-83.4f, -22f, 2.4f, 1.9f, 5.6f, 178f);
            Car(Put(83.4f, 4.4f, 182f), _green, true);
            Block(83.4f, 4.4f, 2.4f, 1.5f, 4.8f, 182f);
            Dumpster(Put(-84.4f, 36f, 90f), _olive);
            Block(-84.4f, 36f, 2.4f, 1.3f, 1.5f, 90f);
            Dumpster(Put(84.4f, 49f, -90f), _teal);
            Block(84.4f, 49f, 2.4f, 1.3f, 1.5f, 90f);
            foreach (var (x, z) in new[] { (-83.6f, -42.5f), (-83.8f, 43.5f), (83.6f, 32f) })
            {
                Pallet(Put(x, z, 8f), 0f, 2f, 1);
                PropKit k = Put(x, z, 8f, 0.2f);
                CrateAt(k, new Vector3(-0.45f, 0f, 0.3f), 0.95f);
                CrateAt(k, new Vector3(0.5f, 0f, -0.2f), 0.8f);
                CrateAt(k, new Vector3(-0.35f, 0.95f, 0.25f), 0.7f);
                Block(x, z, 2.1f, 1.6f, 2.1f);
            }
            // Posters and lamps' worth of life on the long walls
            foreach (float side in new[] { -1f, 1f })
                for (int i = 0; i < 17; i++)
                {
                    float z = -78f + i * 9.6f;
                    if ((OnStreet(z, HemChoCuLayout.StreetSouth) || OnStreet(z, HemChoCuLayout.StreetNorth))) continue; // the walls are open here
                    PropKit k = Put(side * 86.92f, z, side * 90f);
                    if (i % 3 == 0) k.Picture(_posters[i / 3 % 3], new Vector3(0f, 2.0f, -0.12f), 1.1f, 1.55f, Quaternion.Euler(0f, 0f, 2f));
                    else if (i % 3 == 1) AirConditioner(k, new Vector3(0f, 2.9f, -0.35f));
                    else Window(k, new Vector3(0f, 2.5f, 0f), 1.5f, 1.5f, i % 2 == 0 ? _winWarm : _winCat);
                }
        }

        private static bool OnStreet(float at, float middle) => Mathf.Abs(at - middle) < 7f;

        // ------------------------------------------------------------------ houses behind the wall

        private static void BuildHouses()
        {
            _middleFrom = 110f;
            for (float x = -110f; x < 110f;)
            {
                float w = Rand(5f, 7.6f);
                bool middle = x > HemChoCuLayout.MotelEastWall + 1f && x + w < HemChoCuLayout.HillWestWall - 1f;
                float back = middle ? 0f : 35f; // boarding house and scrapyard push the others back
                if (middle)
                {
                    _middleFrom = Mathf.Min(_middleFrom, x);
                    _middleTo = x + w;
                }
                House(x + w * 0.5f, 95f + back, w - 0.25f, 11f, Rand(6.5f, 11.5f));
                if (Rand(0f, 1f) < 0.75f) House(x + w * 0.5f, 107.5f + back, w - 0.1f, 10f, Rand(9f, 14f));
                x += w;
            }
            foreach (float side in new[] { -1f, 1f })
                for (float z = -92f; z < 88f;)
                {
                    float d = Rand(5.5f, 8.5f);
                    float back = side < 0f && z + d > StationHousesFrom && z < StationHousesTo ? 35f : 0f; // the station pushes them back
                    if (side < 0f || z + d < CanalHousesFrom || z > CanalHousesTo) // BuildEastNeighbours has its own around the canal
                    {
                        House(side * (95f + back), z + d * 0.5f, 11f, d - 0.9f, Rand(5.5f, 9.5f), true);
                        House(side * (107.5f + back), z + d * 0.5f, 11.5f, d - 0.6f, Rand(6f, 11f));
                    }
                    z += d;
                    _sideTo[side < 0f ? 0 : 1] = z;
                }
        }

        private const float StationHousesFrom = -58f, StationHousesTo = 39f, CanalHousesFrom = -77.3f, CanalHousesTo = 40.4f;

        /// <summary>Narrow Vietnamese tube house seen from above: painted walls, lit windows, balcony, things on the roof.</summary>
        internal static void House(float x, float z, float w, float d, float h, bool firstRow = false, bool balcony = true)
        {
            PropKit k = Put(x, z);
            Material wall = Pick(_ochre, _mint, _rose, _sea, _plaster, _brick);
            float front = -d * 0.5f;
            k.Box(wall, new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, d), 0f);
            k.Box(_yard, new Vector3(0f, h + 0.01f, 0f), new Vector3(w - 0.4f, 0.04f, d - 0.4f), 0f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_wall, new Vector3(s * (w * 0.5f - 0.1f), h + 0.22f, 0f), new Vector3(0.24f, 0.5f, d + 0.1f), 0f);
                k.Box(_wall, new Vector3(0f, h + 0.22f, s * (d * 0.5f - 0.1f)), new Vector3(w, 0.5f, 0.24f), 0f);
            }
            int floors = Mathf.FloorToInt(h / 3f), cols = Mathf.Max(1, Mathf.RoundToInt(w / 2.6f));
            for (int f = 0; f < floors; f++)
            {
                float y = h - 1.7f - f * 3f;
                for (int c = 0; c < cols; c++)
                {
                    float wx = (c - (cols - 1) * 0.5f) * w / cols;
                    float roll = Rand(0f, 1f);
                    Window(k, new Vector3(wx, y, front), 1.25f, 1.6f, roll < 0.34f ? _winWarm : roll < 0.5f ? _winCat : _winDark);
                }
                k.Box(_wall, new Vector3(0f, y - 1.25f, front - 0.06f), new Vector3(w + 0.1f, 0.14f, 0.3f), 0.02f);
                if (f == 0 && Rand(0f, 1f) < 0.5f && balcony)
                {
                    k.Box(_wall, new Vector3(0f, y - 1.05f, front - 0.5f), new Vector3(w - 0.5f, 0.12f, 1.0f), 0.02f);
                    for (int i = 0; i < 8; i++) k.Cyl(_dark, new Vector3((i - 3.5f) * (w - 0.7f) / 7f, y - 1f, front - 0.95f), new Vector3((i - 3.5f) * (w - 0.7f) / 7f, y - 0.2f, front - 0.95f), 0.025f, -1f, 5);
                    k.Box(_dark, new Vector3(0f, y - 0.18f, front - 0.95f), new Vector3(w - 0.6f, 0.06f, 0.06f), 0.01f);
                }
            }
            if (firstRow || (Mathf.Abs(x) > 90f && Mathf.Abs(x) < 100f)) // wall towards the street
            {
                PropKit side = Put(x - Mathf.Sign(x) * w * 0.5f, z, Mathf.Sign(x) * 90f);
                for (int f = 0; f < floors; f++)
                    for (int c = 0; c < 2; c++)
                        Window(side, new Vector3((c - 0.5f) * d * 0.46f, h - 1.7f - f * 3f, 0f), 1.25f, 1.6f, Rand(0f, 1f) < 0.45f ? _winWarm : _winDark);
                k = Put(x, z);
            }
            float item = Rand(0f, 1f);
            if (item < 0.4f) // water tank
            {
                k.Cyl(_steel, new Vector3(w * 0.15f, h + 0.7f, 0.6f), new Vector3(w * 0.15f, h + 2.1f, 0.6f), 0.7f, -1f, 18, 0.1f);
                k.Box(_dark, new Vector3(w * 0.15f, h + 0.38f, 0.6f), new Vector3(1.3f, 0.66f, 1.3f), 0.02f);
            }
            else if (item < 0.7f) // roof garden and washing line
            {
                for (int i = 0; i < 4; i++) k.Ball(i % 2 == 0 ? _leaf : _leafWarm, new Vector3(-w * 0.3f + i * 0.8f, h + 0.45f, -1.6f), new Vector3(0.8f, 0.8f, 0.8f), 8);
                k.Cyl(_dark, new Vector3(-w * 0.35f, h + 1.6f, 1f), new Vector3(w * 0.35f, h + 1.6f, 1f), 0.02f, -1f, 5);
                for (int s = -1; s <= 1; s += 2) k.Cyl(_dark, new Vector3(s * w * 0.35f, h, 1f), new Vector3(s * w * 0.35f, h + 1.65f, 1f), 0.04f, -1f, 6);
                for (int i = 0; i < 4; i++) k.Box(Pick(_fabricRust, _fabricBlue, _fabricCream, _fabricSage), new Vector3(-w * 0.26f + i * w * 0.17f, h + 1.15f, 1f), new Vector3(w * 0.13f, 0.85f, 0.03f), 0.01f);
            }
            else // tin shed
            {
                for (int i = 0; i < 6; i++) k.Box(i == 2 ? _rust : _teal, new Vector3(-w * 0.32f + i * w * 0.128f, h + 1.5f, 1.2f), new Vector3(w * 0.12f, 0.08f, d * 0.45f), 0.03f, Quaternion.Euler(-7f, 0f, 0f));
                k.Box(wall, new Vector3(0f, h + 0.7f, 1.4f), new Vector3(w * 0.7f, 1.4f, d * 0.38f), 0.02f);
            }
        }

        // ------------------------------------------------------------------ power lines

        private static void BuildPowerLines()
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3? prev = null;
                foreach (var (x, z) in new[] { (26.6f, -39.5f), (28.4f, -12.5f), (28.2f, 14f), (26.4f, 40f), (26.4f, 60f), (26.4f, 82f) })
                {
                    float px = side * x;
                    PowerPole(px, z, side);
                    var at = new Vector3(px, 0f, z);
                    if (prev.HasValue) PowerWires(prev.Value, 0f, at, 0f);
                    prev = at;
                }
            }
            Wire(new Vector3(-28.4f, 6.6f, -12.5f), new Vector3(-43f, 3.6f, -4f), 0.6f);
            Wire(new Vector3(28.2f, 6.6f, 14f), new Vector3(38.2f, 3.4f, 23f), 0.7f);
            Wire(new Vector3(26.4f, 6.6f, 40f), new Vector3(41f, 3.6f, 38f), 0.6f);
        }

        /// <summary>Concrete pole; with yaw 0 its arms are for a line that runs north and south.</summary>
        internal static void PowerPole(float x, float z, float side, float yaw = 0f)
        {
            PropKit k = Put(x, z, yaw);
            k.Cyl(_wall, Vector3.zero, new Vector3(0f, 7.6f, 0f), 0.2f, 0.13f, 12);
            foreach (float y in new[] { 6.6f, 7.3f })
            {
                k.Box(_woodDark, new Vector3(0f, y, 0f), new Vector3(1.7f, 0.12f, 0.14f), 0.02f);
                for (int i = -1; i <= 1; i += 2) k.Cyl(_ice, new Vector3(i * 0.72f, y + 0.05f, 0f), new Vector3(i * 0.72f, y + 0.24f, 0f), 0.06f, 0.04f, 8);
            }
            k = Put(x, z);
            k.Box(_steel, new Vector3(0.3f * -side, 5.4f, 0f), new Vector3(0.4f, 0.7f, 0.5f), 0.04f);
            k.Ring(_black, new Vector3(0f, 5.9f, -0.22f), Vector3.forward, 0.32f, 0.05f, 16); // the famous tangle of cables
            k.Ring(_black, new Vector3(0.08f, 5.75f, -0.26f), Vector3.forward, 0.4f, 0.035f, 16);
            k.Picture(_posters[Mathf.Abs((int)z) % 3], new Vector3(0f, 1.6f, -0.21f), 0.36f, 0.5f);
            Block(x, z, 0.4f, 4f, 0.4f);
        }

        internal static void PowerWires(Vector3 a, float yawA, Vector3 b, float yawB)
        {
            Quaternion qa = Quaternion.Euler(0f, yawA, 0f), qb = Quaternion.Euler(0f, yawB, 0f);
            foreach (var (ox, y, sag) in new[] { (-0.72f, 6.85f, 0.7f), (0.72f, 6.85f, 0.8f), (-0.72f, 7.55f, 0.6f), (0.72f, 7.55f, 0.65f), (0f, 5.9f, 1.1f) })
                Wire(a + qa * new Vector3(ox, y, 0f), b + qb * new Vector3(ox, y, 0f), sag);
        }

        internal static void Wire(Vector3 a, Vector3 b, float sag)
        {
            Vector3 prev = a;
            for (int i = 1; i <= 9; i++)
            {
                float t = i / 9f;
                Vector3 p = Vector3.Lerp(a, b, t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * sag;
                K((prev + p) * 0.5f).Cyl(_black, prev, p, 0.025f, -1f, 4, 0f);
                prev = p;
            }
        }

        // ------------------------------------------------------------------ air

        private static void BuildStreetAir()
        {
            Color steam = Fade(Palette.HeroCream, 0.15f);
            foreach (Vector3 p in new[] { new Vector3(-17.4f, 1.85f, -19.95f), new Vector3(14.6f, 1.85f, -9.95f), new Vector3(-63.5f, 1.95f, -14.6f), new Vector3(-63.5f, 1.6f, -12.9f) })
                Particles("Steam", p, new Vector3(0.35f, 0.01f, 0.35f), 6f, 2.6f, 0.6f, new Vector2(0.35f, 0.7f), steam, 3f);
            foreach (float x in new[] { -31f, 31f }) // warm air from the drains
                Particles("DrainSteam", new Vector3(x + 2.4f, 0.1f, -8f), new Vector3(0.4f, 0.01f, 0.8f), 5f, 3.4f, 0.7f, new Vector2(0.6f, 1.1f), Fade(Palette.SmokeGray, 0.1f), 3.2f);

            // Moths around the street lamps
            foreach (Transform t in _solid.parent)
                if (t.name == "Lantern" && t.position.y < 4.55f)
                {
                    ParticleSystem moths = Particles("Moths", t.position + Vector3.down * 0.1f, Vector3.one * 0.9f, 2.4f, 3.2f, 0.12f, new Vector2(0.05f, 0.09f), Palette.HeroCream, 1f, 1.1f);
                    var main = moths.main;
                    main.maxParticles = 12;
                }
            BuildDriftingAir();
        }

        /// <summary>Leaves and dust that travel with the player.</summary>
        internal static void BuildDriftingAir()
        {
            var air = new GameObject("StreetAir").transform;
            air.SetParent(_room, false);
            ParticleSystem dust = Particles("Dust", new Vector3(0f, 1.8f, 0f), new Vector3(36f, 3.4f, 30f), 16f, 6f, 0.12f, new Vector2(0.03f, 0.07f), Fade(Palette.SunWarm, 0.45f), 1f, 0.35f);
            dust.transform.SetParent(air, false);
            ParticleSystem leaf = Particles("Leaves", new Vector3(0f, 5.5f, 2f), new Vector3(38f, 1f, 30f), 2.2f, 7f, 0f, new Vector2(0.16f, 0.28f), Color.white, 1f, 0.7f);
            leaf.transform.SetParent(air, false);
            var m = leaf.main;
            m.gravityModifier = 0.03f;
            m.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            m.startColor = new ParticleSystem.MinMaxGradient(Palette.PropAwningWarm, Palette.LanternAmber);
            var spin = leaf.rotationOverLifetime;
            spin.enabled = true;
            spin.z = new ParticleSystem.MinMaxCurve(-1.6f, 1.6f);
            var wind = leaf.velocityOverLifetime;
            wind.enabled = true;
            wind.space = ParticleSystemSimulationSpace.World;
            wind.x = new ParticleSystem.MinMaxCurve(0.5f, 1.3f);
            wind.y = new ParticleSystem.MinMaxCurve(-0.6f, -0.3f);
            wind.z = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f);
            leaf.GetComponent<ParticleSystemRenderer>().sharedMaterial = _leafSprite;
            air.gameObject.AddComponent<FollowPlayer>();
        }
    }
}
#endif
