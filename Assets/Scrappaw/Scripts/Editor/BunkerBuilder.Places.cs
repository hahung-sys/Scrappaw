#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;

namespace Scrappaw.Editor
{
    // Altar, portal, armoured targets, trophy case and the rack of legendary guns.
    public static partial class BunkerBuilder
    {
        private static BoxCollider OwnWindow(StationId id, string label, Vector3 center, Vector3 size)
        {
            BoxCollider box = Solid(center, size, id + "_Solid");
            var station = box.gameObject.AddComponent<BunkerStation>();
            station.station = id;
            station.stationLabel = label;
            return box;
        }

        // ------------------------------------------------------------------ altar
        /// <summary>In the sealed corner of the sewer. One reaches it from the walkway, at the bowl in front of the grille.</summary>
        private static void BuildAltar(Vector3 p)
        {
            Transform wing = _room;
            _room = StationRoot("Altar", wing).transform;
            var k = new PropKit();
            // Two steps of old brick with a tiled edge
            k.Box(_brick, p + new Vector3(0f, 0.12f, -0.1f), new Vector3(3.5f, 0.44f, 2.1f), 0.03f);
            k.Box(_tile, p + new Vector3(0f, 0.35f, -0.1f), new Vector3(3.6f, 0.06f, 2.2f), 0.02f);
            k.Box(_brick, p + new Vector3(0f, 0.52f, 0.25f), new Vector3(2.7f, 0.32f, 1.35f), 0.03f);
            k.Box(_tile, p + new Vector3(0f, 0.69f, 0.25f), new Vector3(2.8f, 0.06f, 1.45f), 0.02f);

            // Long wooden altar table with turned-up ends and a cloth
            Vector3 table = p + new Vector3(0f, 0.72f, 0.28f);
            foreach (int s in new[] { -1, 1 })
            {
                foreach (float z in new[] { -0.36f, 0.36f })
                    k.Box(_woodDark, table + new Vector3(s * 0.96f, 0.3f, z), new Vector3(0.15f, 0.6f, 0.15f), 0.03f);
                k.Box(_woodDark, table + new Vector3(s * 1.22f, 0.71f, 0f), new Vector3(0.3f, 0.09f, 0.98f), 0.03f, Quaternion.Euler(0f, 0f, s * 24f));
                k.Box(_brass, table + new Vector3(s * 0.7f, 0.5f, -0.44f), new Vector3(0.34f, 0.05f, 0.03f), 0.01f);
            }
            k.Box(_woodDark, table + new Vector3(0f, 0.65f, 0f), new Vector3(2.3f, 0.1f, 0.98f), 0.03f);
            k.Box(_woodDark, table + new Vector3(0f, 0.5f, -0.41f), new Vector3(1.9f, 0.16f, 0.06f), 0.02f);
            k.Box(_fabricRust, table + new Vector3(0f, 0.71f, 0f), new Vector3(0.92f, 0.025f, 1.0f), 0.01f);
            k.Box(_fabricRust, table + new Vector3(0f, 0.5f, -0.5f), new Vector3(0.92f, 0.42f, 0.025f), 0.01f);
            k.Box(_brass, table + new Vector3(0f, 0.3f, -0.505f), new Vector3(0.92f, 0.035f, 0.03f), 0.008f);
            Paw(k, _brass, table + new Vector3(0f, 0.5f, -0.52f), 0.24f);

            // The cat of the altar: a gilded figure in front of a sun disc
            Vector3 cat = table + new Vector3(0f, 0.72f, 0.2f);
            k.Box(_woodDark, cat + new Vector3(0f, 0.07f, 0f), new Vector3(0.78f, 0.14f, 0.42f), 0.03f);
            k.Cyl(_dark, cat + new Vector3(0f, 0.82f, 0.18f), cat + new Vector3(0f, 0.82f, 0.13f), 0.56f, -1f, 28);
            k.Ring(_brass, cat + new Vector3(0f, 0.82f, 0.12f), Vector3.forward, 0.55f, 0.035f, 32);
            for (int i = 0; i < 12; i++)
            {
                Vector3 d = Quaternion.Euler(0f, 0f, i * 30f) * Vector3.up;
                k.Box(_brass, cat + new Vector3(0f, 0.82f, 0.13f) + d * 0.66f, new Vector3(0.045f, 0.13f, 0.035f), 0.01f, Quaternion.Euler(0f, 0f, i * 30f));
            }
            k.At(cat + new Vector3(0f, 0.12f, 0f), Quaternion.identity);
            k.Prism(_brass, CatOutline(0.82f), 0f, 0.2f, 0.06f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Ball(_bulbPink, new Vector3(s * 0.1f, 1.06f, -0.11f), new Vector3(0.085f, 0.1f, 0.05f), 10);
                k.Ball(_brass, new Vector3(s * 0.18f, 0.24f, -0.13f), new Vector3(0.17f, 0.14f, 0.2f), 12);
            }
            k.Ball(_red, new Vector3(0f, 0.99f, -0.115f), new Vector3(0.05f, 0.04f, 0.03f), 8);
            k.Ring(_red, new Vector3(0f, 0.83f, 0f), Vector3.up, 0.2f, 0.035f, 18);
            k.Ball(_amber, new Vector3(0f, 0.77f, -0.2f), Vector3.one * 0.1f, 10);
            k.At(0f, 0f, 0f);

            // Incense bowl, candles, catnip in tins, plates of fish
            Vector3 bowl = table + new Vector3(0f, 0.72f, -0.26f);
            k.Cyl(_brass, bowl, bowl + Vector3.up * 0.16f, 0.09f, 0.17f, 18);
            k.Cyl(_soil, bowl + Vector3.up * 0.14f, bowl + Vector3.up * 0.165f, 0.145f, -1f, 18);
            for (int i = -1; i <= 1; i++)
            {
                Vector3 tip = bowl + new Vector3(i * 0.075f, 0.46f, 0.01f);
                k.Cyl(_red, bowl + new Vector3(i * 0.04f, 0.14f, 0f), tip, 0.009f, -1f, 5);
                k.Ball(_bulbPink, tip, Vector3.one * 0.032f, 7);
            }
            foreach (int s in new[] { -1, 1 })
            {
                Candle(k, table + new Vector3(s * 0.52f, 0.7f, -0.2f), 0.3f);
                Candle(k, table + new Vector3(s * 0.68f, 0.7f, 0.02f), 0.2f);
                Candle(k, p + new Vector3(s * 1.5f, 0.38f, -0.85f), 0.26f);
                Candle(k, p + new Vector3(s * 1.28f, 0.38f, -0.98f), 0.16f);
                Vector3 tin = table + new Vector3(s * 0.98f, 0.76f, 0.16f);
                k.Cyl(_rust, tin, tin + Vector3.up * 0.2f, 0.12f, 0.14f, 14);
                for (int i = 0; i < 9; i++)
                {
                    Vector3 d = Quaternion.Euler(0f, i * 40f, 0f) * Vector3.forward;
                    k.Leaf(_leaf, tin + Vector3.up * 0.2f, d * 0.2f + Vector3.up * (0.16f + i % 3 * 0.07f), (Vector3.up - d * 0.4f).normalized, 0.12f);
                }
                for (int i = 0; i < 3; i++) k.Ball(_bulbPink, tin + new Vector3((i - 1) * 0.08f, 0.42f - Mathf.Abs(i - 1) * 0.05f, 0.03f), Vector3.one * 0.055f, 7);
            }
            Vector3 dish = p + new Vector3(0.55f, 0.38f, -0.8f);
            k.Cyl(_cream, dish, dish + Vector3.up * 0.04f, 0.13f, 0.21f, 18);
            k.Ball(_steel, dish + new Vector3(-0.02f, 0.08f, 0f), new Vector3(0.27f, 0.08f, 0.11f), 10);
            k.Ball(_steel, dish + new Vector3(0.14f, 0.08f, 0f), new Vector3(0.08f, 0.05f, 0.15f), 8);

            // Shelf with the offering bowl, on the walkway side of the grille
            var shelf = new Vector3(p.x, 0.93f, SewerDivide - 0.3f);
            k.Box(_woodDark, shelf, new Vector3(1.5f, 0.09f, 0.42f), 0.025f);
            foreach (int s in new[] { -1, 1 })
            {
                k.Box(_dark, shelf + new Vector3(s * 0.55f, -0.14f, 0.05f), new Vector3(0.06f, 0.26f, 0.3f), 0.015f, Quaternion.Euler(28f, 0f, 0f));
                Candle(k, shelf + new Vector3(s * 0.58f, 0.04f, 0f), 0.18f);
            }
            k.Box(_fabricRust, shelf + new Vector3(0f, 0.05f, -0.005f), new Vector3(0.6f, 0.02f, 0.44f), 0.008f);
            k.Cyl(_brass, shelf + Vector3.up * 0.05f, shelf + Vector3.up * 0.17f, 0.1f, 0.2f, 20);
            k.Cyl(_dark, shelf + Vector3.up * 0.155f, shelf + Vector3.up * 0.172f, 0.17f, -1f, 20);
            for (int i = 0; i < 4; i++)
            {
                Vector3 d = Quaternion.Euler(0f, i * 77f + 20f, 0f) * new Vector3(0f, 0f, 0.15f);
                k.Leaf(i % 2 == 0 ? _paper : _bulbPink, shelf + Vector3.up * 0.17f - d * 0.5f, d + Vector3.up * 0.13f, Vector3.up, 0.09f);
            }
            k.Build("AltarModel", _room, _meshes);

            // Feathers that circle over the altar
            var ring = new PropKit();
            for (int i = 0; i < 6; i++)
            {
                Vector3 d = Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward, along = Quaternion.Euler(0f, 90f, 0f) * d;
                Vector3 at = d * 1.02f + Vector3.up * (i % 2 * 0.18f);
                ring.Leaf(i % 2 == 0 ? _paper : _bulbPink, at, along * 0.4f + Vector3.up * 0.12f, (Vector3.up * 0.8f + d * 0.5f).normalized, 0.15f);
                ring.Cyl(_paper, at - along * 0.1f, at + along * 0.34f + Vector3.up * 0.1f, 0.01f, 0.005f, 5);
            }
            MovingStationPart(ring, "FeatherRing", cat + new Vector3(0f, 0.92f, -0.05f), Quaternion.identity, 22f).axis = Vector3.up;

            Sign("Altar", p + new Vector3(0f, 3.3f, 0.95f), 2.1f, 0.7f, 1.9f, posts: 1f);
            PointLight("AltarGlow", p + new Vector3(0f, 2.3f, -0.9f), Palette.CatnipPurple, 4.2f, 5f);
            PointLight("AltarCandles", p + new Vector3(0f, 1.3f, -1.1f), Palette.BulbWarm, 1.1f, 3f).gameObject.AddComponent<LightFlicker>();
            PointLight("OfferingGlow", shelf + new Vector3(0f, 0.6f, -0.35f), Palette.CatnipPurple, 1.8f, 2.2f);
            Particles("AltarMotes", p + new Vector3(0f, 1.2f, 0f), new Vector3(2.8f, 0.4f, 1.6f), 9f, 3.4f, 0.32f, new Vector2(0.03f, 0.075f), Palette.CatnipPurple, 1f, 0.12f);
            Particles("Incense", bowl + Vector3.up * 0.5f, new Vector3(0.12f, 0.02f, 0.05f), 3f, 2.6f, 0.26f, new Vector2(0.07f, 0.12f), Fade(Palette.SmokeGray, 0.2f), 2.6f, 0.1f);
            _room = wing;
            OwnWindow(StationId.Altar, "Bàn Thờ", new Vector3(p.x, 0.92f, SewerDivide - 0.33f), new Vector3(1.6f, 1.84f, 0.5f));
        }

        private static void Candle(PropKit k, Vector3 foot, float tall)
        {
            k.Cyl(_brass, foot, foot + Vector3.up * 0.03f, 0.075f, -1f, 12);
            k.Cyl(_paper, foot + Vector3.up * 0.02f, foot + Vector3.up * tall, 0.042f, -1f, 10);
            k.Ball(_bulb, foot + Vector3.up * (tall + 0.055f), new Vector3(0.045f, 0.1f, 0.045f), 8);
        }

        private static void Paw(PropKit k, Material mat, Vector3 at, float s)
        {
            k.Ball(mat, at + new Vector3(0f, -s * 0.14f, 0f), new Vector3(s * 0.56f, s * 0.44f, 0.03f), 14);
            for (int i = 0; i < 4; i++)
                k.Ball(mat, at + new Vector3((i - 1.5f) * s * 0.25f, s * (i == 0 || i == 3 ? 0.14f : 0.32f), 0f), new Vector3(s * 0.2f, s * 0.27f, 0.03f), 10);
        }

        // ------------------------------------------------------------------ portal
        private static void BuildGate(Vector3 p)
        {
            Material deep = Glow("PortalDeep", Color.Lerp(Palette.BossBlack, Palette.ArmorBlue, 0.22f), 0.22f);
            Material frost = Glow("PortalFrost", Color.Lerp(Palette.ArmorBlue, Palette.HeroCream, 0.3f), 0.75f);
            Material swirlBlue = Glow("PortalSwirl", Color.Lerp(Palette.BossBlack, Palette.ArmorBlue, 0.75f), 0.6f);
            var k = new PropKit();
            k.Box(_dark, p + new Vector3(-0.25f, 0.13f, 0f), new Vector3(2.75f, 0.18f, 1.24f), 0.04f);
            k.Box(_tread, p + new Vector3(-0.25f, 0.235f, 0f), new Vector3(2.6f, 0.04f, 1.1f), 0.015f);
            k.Picture(_hazard, p + new Vector3(-0.25f, 0.14f, -0.625f), 2.6f, 0.13f);

            Vector3 centre = p + new Vector3(-0.25f, 1.5f, 0.1f);
            Quaternion lean = Quaternion.Euler(9f, 0f, 0f); // leans back, so one looks into it from above
            const float r = 1.12f;
            k.At(centre, lean);
            k.Hollow(_dark, new Vector3(0f, 0f, 0.2f), new Vector3(0f, 0f, -0.12f), r + 0.24f, r - 0.02f, 40);
            k.Hollow(_teal, new Vector3(0f, 0f, 0.12f), new Vector3(0f, 0f, -0.18f), r + 0.16f, r + 0.04f, 40);
            k.Ring(swirlBlue, new Vector3(0f, 0f, -0.15f), Vector3.forward, r - 0.01f, 0.026f, 44);
            k.Cyl(deep, new Vector3(0f, 0f, 0.1f), new Vector3(0f, 0f, 0.06f), r, -1f, 40);
            for (int i = 0; i < 8; i++)
            {
                Quaternion q = Quaternion.Euler(0f, 0f, 22.5f + i * 45f);
                k.Box(i % 2 == 0 ? _amber : _steel, q * new Vector3(0f, r + 0.13f, -0.02f), new Vector3(0.3f, 0.32f, 0.42f), 0.05f, q);
                k.Ball(_bulbCool, q * new Vector3(0f, r + 0.13f, -0.24f), new Vector3(0.13f, 0.13f, 0.07f), 10);
            }
            // Worn steel shutter, standing open around the swirl
            for (int i = 0; i < 9; i++)
            {
                Vector2 Rim(float degrees, float at) => new Vector2(Mathf.Cos((i * 40f + degrees) * Mathf.Deg2Rad), Mathf.Sin((i * 40f + degrees) * Mathf.Deg2Rad)) * at;
                k.Prism(i % 3 == 0 ? _teal : _steel, new[] { Rim(0f, r), Rim(14f, r), Rim(28f, r), Rim(42f, r), Rim(56f, 0.74f), Rim(10f, 0.8f) }, -0.04f - i % 3 * 0.014f, 0.03f, 0.008f);
                Vector2 bolt = Rim(24f, 1f);
                k.Ball(_brass, new Vector3(bolt.x, bolt.y, -0.09f), new Vector3(0.06f, 0.06f, 0.04f), 8);
            }
            // Ears: it is a cat's machine
            foreach (int s in new[] { -1, 1 })
            {
                k.Prism(_teal, new[] { new Vector2(s * 0.42f, r + 0.16f), new Vector2(s * 0.98f, r - 0.16f), new Vector2(s * 0.94f, r + 0.5f) }, 0.02f, 0.2f, 0.03f);
                k.Prism(swirlBlue, new[] { new Vector2(s * 0.58f, r + 0.17f), new Vector2(s * 0.88f, r - 0.01f), new Vector2(s * 0.87f, r + 0.33f) }, -0.09f, 0.03f, 0.01f);
            }
            k.At(0f, 0f, 0f);
            foreach (int s in new[] { -1, 1 })
            {
                k.Box(_dark, p + new Vector3(-0.25f + s * 0.98f, 0.5f, 0.28f), new Vector3(0.22f, 0.7f, 0.4f), 0.04f, Quaternion.Euler(-14f, 0f, 0f));
                k.Tube(_rubber, 0.05f, p + new Vector3(-0.25f + s * 1.2f, 1.7f, 0.2f), p + new Vector3(-0.25f + s * 1.42f, 1.0f, 0.42f), p + new Vector3(-0.25f + s * 1.38f, 0.1f, 0.4f));
            }

            // Console with the map of the relays, and the car battery it runs on
            Vector3 desk = p + new Vector3(1.38f, 0f, -0.24f);
            k.Box(_teal, desk + new Vector3(0f, 0.48f, 0.05f), new Vector3(0.5f, 0.86f, 0.52f), 0.05f);
            k.At(desk + new Vector3(0f, 1.0f, 0f), Quaternion.Euler(38f, 0f, 0f));
            k.Box(_dark, Vector3.zero, new Vector3(0.56f, 0.56f, 0.09f), 0.03f);
            k.Box(deep, new Vector3(0f, 0.07f, -0.05f), new Vector3(0.46f, 0.32f, 0.02f), 0.01f);
            foreach (var dot in new[] { new Vector2(-0.14f, 0.13f), new Vector2(0.1f, 0.16f), new Vector2(0.15f, 0f), new Vector2(-0.07f, -0.01f) })
                k.Ball(frost, new Vector3(dot.x, dot.y, -0.063f), new Vector3(0.045f, 0.045f, 0.02f), 8);
            for (int i = 0; i < 4; i++) k.Cyl(i == 3 ? _red : _brass, new Vector3(-0.17f + i * 0.11f, -0.18f, -0.04f), new Vector3(-0.17f + i * 0.11f, -0.18f, -0.085f), 0.034f, -1f, 10);
            k.At(0f, 0f, 0f);
            Vector3 battery = p + new Vector3(1.38f, 0.055f, 0.36f);
            k.Box(_black, battery + Vector3.up * 0.16f, new Vector3(0.46f, 0.3f, 0.3f), 0.03f);
            foreach (int s in new[] { -1, 1 }) k.Cyl(s > 0 ? _red : _brass, battery + new Vector3(s * 0.14f, 0.3f, 0f), battery + new Vector3(s * 0.14f, 0.37f, 0f), 0.035f, -1f, 10);
            k.Tube(_red, 0.022f, battery + new Vector3(0.14f, 0.36f, 0f), battery + new Vector3(0.1f, 0.6f, -0.05f), battery + new Vector3(-0.1f, 0.8f, -0.2f));
            k.Build("Portal", _room, _meshes);

            for (int layer = 0; layer < 2; layer++)
            {
                var swirl = new PropKit();
                int arms = layer == 0 ? 5 : 3;
                for (int a = 0; a < arms; a++) swirl.Prism(layer == 0 ? swirlBlue : frost, SwirlArm(a * 360f / arms, layer == 0 ? 1.02f : 0.66f, layer == 0 ? 0.13f : 0.09f), 0f, 0.012f, 0f);
                MovingStationPart(swirl, "PortalSwirl", centre + lean * new Vector3(0f, 0f, 0.045f - layer * 0.03f), lean, layer == 0 ? 34f : 75f);
            }
            PointLight("PortalGlow", centre + new Vector3(0f, 0.1f, -0.9f), Palette.ArmorBlue, 3.4f, 4.5f);
            Particles("PortalMotes", centre + new Vector3(0f, -0.3f, -0.35f), new Vector3(1.9f, 1.3f, 0.35f), 10f, 2.2f, 0.35f, new Vector2(0.03f, 0.07f), Palette.ArmorBlue, 1f, 0.1f);
        }

        /// <summary>Curved blade from the middle of the portal to its rim.</summary>
        private static List<Vector2> SwirlArm(float from, float reach, float width)
        {
            const int steps = 12;
            var a = new List<Vector2>();
            var b = new List<Vector2>();
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps, r = Mathf.Lerp(0.06f, reach, t), angle = (from + t * 130f) * Mathf.Deg2Rad;
                var d = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                var side = new Vector2(-d.y, d.x) * (width * Mathf.Sin(Mathf.Clamp01(t + 0.08f) * Mathf.PI) * 0.8f + 0.008f);
                a.Add(d * r - side);
                b.Add(d * r + side);
            }
            b.Reverse();
            a.AddRange(b);
            return a;
        }

        // ------------------------------------------------------------------ shooting range
        /// <summary>Stand with the three plates the targets wear. The targets themselves change with it.</summary>
        private static void BuildArmorStand(Vector3 p)
        {
            var k = new PropKit();
            k.Box(_dark, p + new Vector3(0f, 0.12f, 0f), new Vector3(1.8f, 0.1f, 0.8f), 0.03f);
            k.Box(_woodDark, p + new Vector3(0f, 0.5f, 0.1f), new Vector3(1.66f, 0.68f, 0.5f), 0.03f);
            k.Box(_steel, p + new Vector3(0f, 0.87f, 0.06f), new Vector3(1.8f, 0.07f, 0.68f), 0.02f);
            k.Picture(_hazard, p + new Vector3(0f, 0.74f, -0.155f), 1.6f, 0.13f);
            Material[] cloth = { _fabricSage, _fabricBlue, _black };
            for (int i = 0; i < 3; i++)
            {
                k.At(p + new Vector3((i - 1) * 0.58f, 0.92f, 0.12f), Quaternion.Euler(24f, 0f, 0f));
                var plate = new[] { new Vector2(-0.22f, 0f), new Vector2(0.22f, 0f), new Vector2(0.24f, 0.34f), new Vector2(0.13f, 0.52f), new Vector2(-0.13f, 0.52f), new Vector2(-0.24f, 0.34f) };
                k.Prism(cloth[i], plate, 0.02f, 0.1f + i * 0.03f, 0.03f);
                k.Box(_steel, new Vector3(0f, 0.24f, -0.05f - i * 0.015f), new Vector3(0.3f, 0.3f, 0.03f), 0.02f);
                for (int bar = 0; bar <= i; bar++) k.Box(_bulbCool, new Vector3((bar - i * 0.5f) * 0.09f, 0.24f, -0.07f - i * 0.015f), new Vector3(0.05f, 0.16f, 0.012f), 0.004f);
            }
            k.At(0f, 0f, 0f);
            AmmoBox(k, p + new Vector3(-0.52f, 0.17f, -0.27f), _olive);
            k.Build("ArmorStand", _room, _meshes);

            var feet = new PropKit();
            float[] toughness = { 65f, 80f, 105f, 135f }; // a thug, a brawler, a guard and the robot
            for (int tier = 0; tier < 4; tier++)
            {
                var at = new Vector3(2.75f + tier * 1.38f, 0f, -82.95f + tier * 0.76f);
                Target(feet, 4 + tier, at, toughness[tier], tier);
                feet.At(at + new Vector3(0.02f, 0.24f, -0.72f), Quaternion.Euler(48f, 0f, 0f));
                feet.Box(_dark, new Vector3(0f, 0f, 0.03f), new Vector3(0.82f, 0.38f, 0.04f), 0.015f);
                feet.Picture(Printed("ArmorTag_" + tier, "ArmorTag_" + tier + ".png", 0.35f), new Vector3(0f, 0f, 0.007f), 0.76f, 0.32f);
                feet.At(0f, 0f, 0f);
            }
            feet.Build("ArmorTargets", _room, _meshes);
        }

        private static void BuildPlainTargets()
        {
            // Health and armour of the enemies they stand for: a thug at 5 and 7 m, a guard at 9 m
            var feet = new PropKit();
            Target(feet, 1, new Vector3(3.3f, 0f, -82.75f), 65f, 0);
            Target(feet, 2, new Vector3(5.1f, 0f, -81.75f), 65f, 0);
            Target(feet, 3, new Vector3(6.75f, 0f, -80.75f), 105f, 2);
            feet.Build("PlainTargets", _room, _meshes);
        }

        // ------------------------------------------------------------------ trophy case
        private static void BuildTrophyCase(Vector3 p)
        {
            const float width = 3.5f;
            var root = StationRoot("TrophyCase", _room);
            var k = new PropKit();
            k.Box(_dark, p + new Vector3(0f, 0.1f, 0.02f), new Vector3(width - 0.1f, 0.12f, 0.62f), 0.02f);
            k.Box(_woodDark, p + new Vector3(0f, 0.4f, 0f), new Vector3(width, 0.5f, 0.72f), 0.03f);
            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * (width - 0.1f) / 4f;
                k.Box(_woodLight, p + new Vector3(x, 0.4f, -0.37f), new Vector3(0.78f, 0.38f, 0.04f), 0.015f);
                k.Ball(_brass, p + new Vector3(x + (i % 2 == 0 ? 0.3f : -0.3f), 0.42f, -0.41f), Vector3.one * 0.06f, 9);
            }
            // Sloping velvet tray between wooden cheeks
            Quaternion slope = Quaternion.Euler(-17f, 0f, 0f);
            k.Box(_woodDark, p + new Vector3(0f, 0.7f, 0f), new Vector3(width + 0.08f, 0.09f, 0.8f), 0.025f);
            k.Box(_fabricRust, p + new Vector3(0f, 0.79f, 0.02f), new Vector3(width - 0.16f, 0.06f, 0.66f), 0.015f, slope);
            k.Box(_woodDark, p + new Vector3(0f, 0.93f, 0.35f), new Vector3(width + 0.02f, 0.42f, 0.06f), 0.02f);
            k.Box(_brass, p + new Vector3(0f, 1.145f, 0.35f), new Vector3(width + 0.04f, 0.035f, 0.08f), 0.01f);
            foreach (int s in new[] { -1, 1 }) k.Box(_woodDark, p + new Vector3(s * (width * 0.5f - 0.03f), 0.87f, 0.02f), new Vector3(0.06f, 0.28f, 0.7f), 0.02f);

            int n = TrophyCatalog.All.Length;
            var show = root.AddComponent<Showcase>();
            show.ids = new string[n];
            show.things = new GameObject[n];
            show.standIns = new GameObject[n];
            for (int i = 0; i < n; i++)
            {
                string id = TrophyCatalog.All[i].id;
                Vector3 at = p + new Vector3((i - (n - 1) * 0.5f) * 0.67f, 0.82f, 0.05f);
                k.Cyl(_woodDark, at + Vector3.down * 0.04f, at + Vector3.up * 0.025f, 0.19f, 0.17f, 20);
                k.Ring(_brass, at + Vector3.up * 0.02f, Vector3.up, 0.17f, 0.014f, 24);
                k.Box(_brass, at + new Vector3(0f, -0.045f, -0.245f), new Vector3(0.3f, 0.02f, 0.09f), 0.006f, slope);
                GameObject thing = StationProp(id, root.transform);
                thing.transform.SetPositionAndRotation(at + Vector3.up * (0.03f + TrophyHeight(id) * 0.5f), Quaternion.Euler(16f, i * 9f - 18f, 0f));
                var empty = new PropKit();
                empty.Box(_paper, Vector3.zero, new Vector3(0.17f, 0.21f, 0.014f), 0.005f);
                empty.Box(_woodDark, new Vector3(0f, 0f, 0.012f), new Vector3(0.21f, 0.25f, 0.016f), 0.006f);
                Paw(empty, _dark, new Vector3(0f, 0f, -0.008f), 0.12f);
                GameObject stand = empty.Build("Empty_" + id, root.transform, _meshes);
                stand.transform.SetPositionAndRotation(at + new Vector3(0f, 0.12f, 0.03f), Quaternion.Euler(30f, 0f, 0f));
                show.ids[i] = id;
                show.things[i] = thing;
                show.standIns[i] = stand;
                show.Show(i, false);
            }
            k.Build("Cabinet", root.transform, _meshes);
            Transform hall = _room;
            _room = root.transform;
            PointLight("TrophyLight", p + new Vector3(0f, 1.9f, -0.7f), Palette.BulbWarm, 2f, 2.6f);
            _room = hall;
            OwnWindow(StationId.Trophies, "Tủ Cúp", p + new Vector3(0f, 0.57f, 0f), new Vector3(width + 0.08f, 1.14f, 0.8f));
        }

        internal static float TrophyHeight(string id) => id switch { "vintage_cam" => 0.23f, "gold_ring" => 0.27f, "toy_figure" => 0.31f, _ => 0.28f };

        private static GameObject StationProp(string id, Transform parent)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HeldModelBaker.StationPropsDir + id + ".prefab");
            if (prefab == null) throw new System.InvalidOperationException("Run SCRAPPAW/Bake Bunker Station Models before building Map 1.");
            return (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        }

        // ------------------------------------------------------------------ rack of legendary guns
        private static void BuildLegendRack(float x)
        {
            const float width = 5.6f;
            Material shade = Plain("RackShade", Color.Lerp(Palette.BossBlack, Palette.PropAwningWarm, 0.12f), 0.2f, 0f);
            Transform wing = _room;
            var root = StationRoot("LegendRack", wing);
            _room = root.transform;
            float wall = North - 0.16f;
            var k = new PropKit();
            k.Box(_woodDark, new Vector3(x, 2.12f, wall), new Vector3(width, 2.35f, 0.1f), 0.03f);
            k.Box(_dark, new Vector3(x, 3.32f, wall - 0.03f), new Vector3(width + 0.2f, 0.1f, 0.18f), 0.02f);
            k.Box(_dark, new Vector3(x, 0.93f, wall - 0.07f), new Vector3(width + 0.2f, 0.09f, 0.28f), 0.02f);
            foreach (int s in new[] { -1, 1 }) k.Box(_dark, new Vector3(x + s * (width * 0.5f + 0.05f), 2.12f, wall - 0.03f), new Vector3(0.1f, 2.4f, 0.16f), 0.02f);

            (string id, float x, float y, float length, float w, float h)[] places =
            {
                ("gun_m82", 0f, 2.72f, 3.5f, 5.1f, 1.0f), ("gun_pkm", -1.32f, 1.55f, 2.25f, 2.55f, 1.08f), ("gun_m32", 1.36f, 1.55f, 1.6f, 2.4f, 1.08f)
            };
            var show = root.AddComponent<Showcase>();
            show.ids = new string[places.Length];
            show.things = new GameObject[places.Length];
            show.standIns = new GameObject[places.Length];
            for (int i = 0; i < places.Length; i++)
            {
                var place = places[i];
                var at = new Vector3(x + place.x, place.y, wall - 0.06f);
                k.Box(_fabricRust, at, new Vector3(place.w, place.h, 0.04f), 0.012f);
                foreach (int s in new[] { -1, 1 })
                {
                    k.Box(_brass, at + new Vector3(0f, s * place.h * 0.5f, -0.01f), new Vector3(place.w + 0.05f, 0.045f, 0.06f), 0.01f);
                    k.Box(_brass, at + new Vector3(s * place.w * 0.5f, 0f, -0.01f), new Vector3(0.045f, place.h, 0.06f), 0.01f);
                    k.Box(_dark, at + new Vector3(s * place.length * 0.24f, -0.16f, -0.12f), new Vector3(0.06f, 0.05f, 0.22f), 0.012f);
                    k.Box(_dark, at + new Vector3(s * place.length * 0.24f, -0.11f, -0.22f), new Vector3(0.06f, 0.1f, 0.03f), 0.01f);
                }
                k.Box(_brass, at + new Vector3(0f, -place.h * 0.5f + 0.09f, -0.03f), new Vector3(0.62f, 0.1f, 0.02f), 0.01f);
                show.ids[i] = place.id;
                show.things[i] = HangGun(place.id, at + Vector3.back * 0.17f, place.length, 1f, null);
                show.standIns[i] = HangGun(place.id, at + Vector3.back * 0.05f, place.length, 0.12f, shade);
                show.Show(i, false);
            }

            // Low chest with ammunition under the board
            k.Box(_woodDark, new Vector3(x, 0.42f, wall - 0.36f), new Vector3(width - 0.3f, 0.7f, 0.62f), 0.03f);
            k.Box(_steel, new Vector3(x, 0.79f, wall - 0.36f), new Vector3(width - 0.2f, 0.06f, 0.7f), 0.02f);
            for (int i = 0; i < 5; i++)
            {
                float dx = (i - 2f) * 1.04f;
                k.Box(i % 2 == 0 ? _red : _olive, new Vector3(x + dx, 0.42f, wall - 0.68f), new Vector3(0.94f, 0.54f, 0.04f), 0.015f);
                k.Box(_brass, new Vector3(x + dx, 0.55f, wall - 0.72f), new Vector3(0.26f, 0.04f, 0.04f), 0.01f);
            }
            AmmoBox(k, new Vector3(x - 2.2f, 0.82f, wall - 0.38f), _olive);
            AmmoBox(k, new Vector3(x - 1.82f, 0.82f, wall - 0.36f), _amber);
            AmmoBox(k, new Vector3(x + 2.25f, 0.82f, wall - 0.36f), _red);
            for (int i = 0; i < 7; i++) k.Cyl(_brass, new Vector3(x - 0.35f + i * 0.12f, 0.82f, wall - 0.42f), new Vector3(x - 0.35f + i * 0.12f, 1.02f, wall - 0.42f), 0.034f, 0.014f, 9);

            foreach (int s in new[] { -1, 1 })
            {
                var lamp = new Vector3(x + s * 2.35f, 3.42f, wall - 0.52f);
                k.Tube(_brass, 0.02f, new Vector3(lamp.x, 3.36f, wall), new Vector3(lamp.x, 3.6f, wall - 0.3f), lamp);
                k.Cyl(_brass, lamp + new Vector3(0f, 0.05f, 0f), lamp + new Vector3(0f, -0.07f, 0.05f), 0.05f, 0.13f, 14);
                k.Ball(_bulb, lamp + new Vector3(0f, -0.07f, 0.05f), Vector3.one * 0.12f, 9);
                PointLight("RackLamp", lamp + new Vector3(0f, -0.35f, -0.25f), Palette.BulbWarm, 2.1f, 3.6f);
            }
            k.Build("Rack", _room, _meshes);
            _room = wing;
            OwnWindow(StationId.Rack, "Giá Súng Huyền Thoại", new Vector3(x, 0.92f, North - 0.52f), new Vector3(width - 0.3f, 1.84f, 0.72f));
        }

        /// <summary>The model from the cat's hands, side on, with its muzzle to the right. With a material it is only the outline left on the felt.</summary>
        private static GameObject HangGun(string id, Vector3 at, float length, float thickness, Material shade)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Scrappaw/Resources/HeldModels/" + id + ".prefab");
            if (prefab == null) throw new System.InvalidOperationException("Run SCRAPPAW/Bake Held Gun Models before building Map 1.");
            var gun = (GameObject)PrefabUtility.InstantiatePrefab(prefab, _room);
            gun.name = shade == null ? id : "Shade_" + id;
            gun.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            Bounds b = Measure(gun);
            float k = length / b.size.x;
            gun.transform.localScale = new Vector3(k * thickness, k, k); // across, up, along the barrel
            b = Measure(gun);
            gun.transform.position += at - b.center;
            foreach (var r in gun.GetComponentsInChildren<MeshRenderer>())
            {
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                if (shade != null) r.sharedMaterial = shade;
            }
            return gun;
        }

        private static Bounds Measure(GameObject go)
        {
            var parts = go.GetComponentsInChildren<MeshRenderer>();
            Bounds b = parts[0].bounds;
            foreach (var r in parts) b.Encapsulate(r.bounds);
            return b;
        }
    }
}
#endif
