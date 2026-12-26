#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Editor
{
    /// <summary>
    /// One small model per item id, photographed by <see cref="IconStudio"/>. X is right, Y is up and the side
    /// facing -Z is the front. The size does not matter: the camera fits itself around the model.
    /// </summary>
    public static partial class IconModels
    {
        /// <summary>How a model is photographed.</summary>
        public struct View
        {
            public bool wide;   // 2:1 picture, for long guns
            public float yaw, pitch, roll;
        }

        private static readonly View Standard = new View { yaw = -27f, pitch = 24f };
        private static readonly View Front = new View { yaw = -14f, pitch = 12f };
        private static readonly View Tilted = new View { yaw = -14f, pitch = 14f, roll = 38f };
        private static readonly View Above = new View { yaw = -20f, pitch = 44f };

        private delegate View Maker(PropKit k);

        private static Dictionary<string, Maker> _makers;

        public static IEnumerable<string> Ids => Makers.Keys;

        public static View Build(string id, PropKit k)
        {
            _k = k;
            return Makers[id](k);
        }

        private static Dictionary<string, Maker> Makers
        {
            get
            {
                if (_makers != null) return _makers;
                _makers = new Dictionary<string, Maker>();
                AddMaterials();
                AddSupplies();
                AddValuables();
                AddGuns();
                AddMoreGuns();
                AddForestItems();
                AddForestItems2();
                AddMedKey();
                AddCharms();
                AddGunParts();
                AddAttachments();
                AddGear();
                return _makers;
            }
        }

        // ---------------------------------------------------------------- materials, only in memory
        private static readonly Dictionary<string, Material> Mats = new Dictionary<string, Material>();

        private static Material Mat(string key, Color color, float smoothness = 0.45f, float metallic = 0f, float glow = 0f)
        {
            if (Mats.TryGetValue(key, out Material m) && m != null) return m;
            m = Palette.MakeToyMaterial(color, smoothness, metallic, glow > 0f ? color.linear * glow : (Color?)null);
            m.name = key;
            m.hideFlags = HideFlags.HideAndDontSave;
            Mats[key] = m;
            return m;
        }

        public static void ReleaseMaterials()
        {
            foreach (Material m in Mats.Values) Object.DestroyImmediate(m);
            Mats.Clear();
        }

        private static Material Steel => Mat("steel", Palette.SmokeGray, 0.72f, 0.75f);
        private static Material Iron => Mat("iron", Palette.TurtleMetal * 0.8f, 0.6f, 0.65f);
        private static Material Gunmetal => Mat("gunmetal", Palette.PropMetalDark * 1.1f, 0.6f, 0.5f);
        private static Material Black => Mat("black", Palette.BossBlack * 1.15f, 0.42f);
        private static Material Polymer => Mat("polymer", Palette.GearSlate * 1.15f, 0.36f);
        private static Material Rubber => Mat("rubber", Palette.BossBlack * 0.8f, 0.2f);
        private static Material Wood => Mat("wood", Palette.PropCrateWood * 1.15f, 0.35f);
        private static Material WoodDark => Mat("woodDark", Palette.PropCrateWood * 0.72f, 0.35f);
        private static Material Brass => Mat("brass", Palette.BossGold, 0.72f, 0.7f);
        private static Material Gold => Mat("gold", Palette.LanternAmber, 0.8f, 0.8f);
        private static Material Copper => Mat("copper", Palette.HeroGinger, 0.7f, 0.65f);
        private static Material Bronze => Mat("bronze", Palette.PropAwningWarm * 0.85f, 0.62f, 0.6f);
        private static Material Red => Mat("red", Palette.PropGasRed, 0.5f);
        private static Material Orange => Mat("orange", Palette.HeroGinger, 0.5f);
        private static Material Amber => Mat("amber", Palette.LanternAmber, 0.5f);
        private static Material Blue => Mat("blue", Palette.ArmorBlue * 0.85f, 0.5f);
        private static Material Navy => Mat("navy", Palette.LinenBlue * 0.85f, 0.45f);
        private static Material Teal => Mat("teal", Palette.PropContainer * 1.2f, 0.45f);
        private static Material Green => Mat("green", Palette.RarityUncommon * 0.75f, 0.45f);
        private static Material Olive => Mat("olive", Palette.GearOlive * 1.15f, 0.3f);
        private static Material OliveDark => Mat("oliveDark", Palette.GearOlive * 0.72f, 0.3f);
        private static Material Tan => Mat("tan", Palette.HouseOchre * 0.86f, 0.3f);
        private static Material TanDark => Mat("tanDark", Palette.HouseOchre * 0.6f, 0.3f);
        private static Material White => Mat("white", Palette.HeroCream, 0.4f);
        private static Material Cream => Mat("cream", Palette.WallCream, 0.3f);
        private static Material Paper => Mat("paper", Palette.HeroCream * 0.95f, 0.1f);
        private static Material Purple => Mat("purple", Palette.CatnipPurple * 0.9f, 0.45f);
        private static Material Glass => Mat("glass", Palette.TileAged, 0.92f, 0.1f);
        private static Material Lens => Mat("lens", Palette.DuskZenith, 0.95f, 0.3f);
        private static Material Void => Mat("void", Palette.ManholeVoid, 0.2f);
        private static Material GlowRed => Mat("glowRed", Palette.DangerCoral, 0.4f, 0f, 1.6f);
        private static Material GlowBlue => Mat("glowBlue", Palette.ArmorBlue, 0.4f, 0f, 1.5f);
        private static Material GlowGreen => Mat("glowGreen", Palette.ExtractGreen, 0.4f, 0f, 1.2f);
        private static Material GlowWarm => Mat("glowWarm", Palette.LanternAmber, 0.4f, 0f, 1.5f);

        // ---------------------------------------------------------------- short names for the parts
        private static PropKit _k;

        private static void B(Material m, float x, float y, float z, float sx, float sy, float sz, float bevel = 0.02f, float roll = 0f)
            => _k.Box(m, new Vector3(x, y, z), new Vector3(sx, sy, sz), bevel, Quaternion.Euler(0f, 0f, roll));

        private static void C(Material m, float x0, float y0, float z0, float x1, float y1, float z1, float r, float r1 = -1f, int sides = 26)
            => _k.Cyl(m, new Vector3(x0, y0, z0), new Vector3(x1, y1, z1), r, r1, sides, Mathf.Min(0.03f, r * 0.2f));

        private static void H(Material m, float x0, float y0, float z0, float x1, float y1, float z1, float outer, float inner)
            => _k.Hollow(m, new Vector3(x0, y0, z0), new Vector3(x1, y1, z1), outer, inner);

        private static void S(Material m, float x, float y, float z, float sx, float sy, float sz)
            => _k.Ball(m, new Vector3(x, y, z), new Vector3(sx, sy, sz), 22);

        private static void R(Material m, float x, float y, float z, Vector3 axis, float radius, float thick)
            => _k.Ring(m, new Vector3(x, y, z), axis, radius, thick, 32);

        /// <summary>Plate cut along x,y pairs.</summary>
        private static void P(Material m, float z, float depth, params float[] xy) => _k.Prism(m, Points(xy), z, depth);

        private static void P(Material m, float z, float depth, List<Vector2> pts, float bevel = 0.02f) => _k.Prism(m, pts, z, depth, bevel);

        private static List<Vector2> Points(float[] xy)
        {
            var pts = new List<Vector2>();
            for (int i = 0; i < xy.Length; i += 2) pts.Add(new Vector2(xy[i], xy[i + 1]));
            return pts;
        }

        private static List<Vector2> Arc(List<Vector2> pts, float cx, float cy, float r, float from, float to, int steps = 10)
        {
            for (int i = 0; i <= steps; i++)
            {
                float a = Mathf.Lerp(from, to, i / (float)steps) * Mathf.Deg2Rad;
                pts.Add(new Vector2(cx + Mathf.Cos(a) * r, cy + Mathf.Sin(a) * r));
            }
            return pts;
        }

        private static List<Vector2> RoundRect(float cx, float cy, float w, float h, float r)
        {
            var pts = new List<Vector2>();
            float x = w * 0.5f - r, y = h * 0.5f - r;
            Arc(pts, cx + x, cy - y, r, -90f, 0f, 5);
            Arc(pts, cx + x, cy + y, r, 0f, 90f, 5);
            Arc(pts, cx - x, cy + y, r, 90f, 180f, 5);
            Arc(pts, cx - x, cy - y, r, 180f, 270f, 5);
            return pts;
        }

        /// <summary>Curved strip that starts at a point, heads along an angle and bends: magazines, handles, blades.</summary>
        private static List<Vector2> Bend(float x, float y, float width, float length, float heading, float bend, float endWidth = -1f, int steps = 8)
        {
            if (endWidth < 0f) endWidth = width;
            var left = new List<Vector2>();
            var right = new List<Vector2>();
            var p = new Vector2(x, y);
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps, a = (heading + bend * t) * Mathf.Deg2Rad;
                var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var side = new Vector2(-d.y, d.x) * (Mathf.Lerp(width, endWidth, t) * 0.5f);
                left.Add(p + side);
                right.Add(p - side);
                p += d * (length / steps);
            }
            right.Reverse();
            left.AddRange(right);
            return left;
        }

        // ---------------------------------------------------------------- symbols printed on labels
        private static void CrossSign(Material m, float x, float y, float z, float size)
            => P(m, z, 0.03f, x - size * 0.17f, y - size * 0.5f, x + size * 0.17f, y - size * 0.5f, x + size * 0.17f, y - size * 0.17f, x + size * 0.5f, y - size * 0.17f,
                x + size * 0.5f, y + size * 0.17f, x + size * 0.17f, y + size * 0.17f, x + size * 0.17f, y + size * 0.5f, x - size * 0.17f, y + size * 0.5f,
                x - size * 0.17f, y + size * 0.17f, x - size * 0.5f, y + size * 0.17f, x - size * 0.5f, y - size * 0.17f, x - size * 0.17f, y - size * 0.17f);

        private static void Bolt(Material m, float x, float y, float z, float s)
            => P(m, z, 0.03f, x + 0.12f * s, y + 0.5f * s, x - 0.3f * s, y - 0.06f * s, x - 0.02f * s, y - 0.06f * s, x - 0.12f * s, y - 0.5f * s, x + 0.3f * s, y + 0.08f * s, x + 0.02f * s, y + 0.08f * s);

        private static void Fish(Material m, float x, float y, float z, float s, float depth = 0.03f)
        {
            var pts = Arc(new List<Vector2>(), x, y - s * 0.36f, s * 0.56f, 140f, 40f, 10);
            pts.Add(new Vector2(x + s * 0.72f, y + s * 0.24f));
            pts.Add(new Vector2(x + s * 0.62f, y));
            pts.Add(new Vector2(x + s * 0.72f, y - s * 0.24f));
            Arc(pts, x, y + s * 0.36f, s * 0.56f, -40f, -140f, 10);
            pts.Add(new Vector2(x - s * 0.52f, y));
            P(m, z, depth, pts, Mathf.Min(0.02f, depth * 0.3f));
        }

        private static void Paw(Material m, float x, float y, float z, float s)
        {
            S(m, x, y - s * 0.12f, z, s * 0.56f, s * 0.46f, 0.08f);
            S(m, x - s * 0.36f, y + s * 0.14f, z, s * 0.2f, s * 0.28f, 0.08f);
            S(m, x - s * 0.13f, y + s * 0.34f, z, s * 0.2f, s * 0.28f, 0.08f);
            S(m, x + s * 0.13f, y + s * 0.34f, z, s * 0.2f, s * 0.28f, 0.08f);
            S(m, x + s * 0.36f, y + s * 0.14f, z, s * 0.2f, s * 0.28f, 0.08f);
        }

        // ---------------------------------------------------------------- scrap and crafting parts
        private static void AddMaterials()
        {
            _makers["wood"] = k =>
            {
                k.At(0f, 0f, 0.12f);
                B(WoodDark, 0f, 0f, 0f, 1.9f, 0.34f, 0.12f, 0.02f, 28f);
                k.At(0f, 0f, 0f);
                P(Wood, 0f, 0.13f, -0.95f, 0.4f, -0.8f, 0.3f, -0.92f, 0.18f, -0.78f, 0.08f, 0.82f, -0.52f, 0.98f, -0.2f, -0.68f, 0.44f);
                k.At(0f, 0f, -0.14f);
                P(Mat("woodPale", Palette.WallCream * 0.86f, 0.3f), 0f, 0.12f, -0.3f, -0.85f, 0.02f, -0.9f, 0.3f, 0.7f, 0.18f, 0.78f, 0.16f, 0.94f, 0.02f, 0.82f);
                C(Iron, -0.1f, -0.55f, -0.02f, -0.1f, -0.55f, -0.16f, 0.05f);
                C(Iron, 0.13f, 0.5f, -0.02f, 0.13f, 0.5f, -0.16f, 0.05f);
                return Front;
            };
            _makers["screw"] = k =>
            {
                k.At(new Vector3(-0.35f, 0f, 0f), Quaternion.Euler(0f, 0f, 24f));
                C(Steel, 0f, -0.9f, 0f, 0f, 0.55f, 0f, 0.17f);
                for (int i = 0; i < 9; i++) R(Iron, 0f, -0.82f + i * 0.12f, 0f, new Vector3(0.1f, 1f, 0f), 0.17f, 0.035f);
                C(Steel, 0f, 0.5f, 0f, 0f, 0.8f, 0f, 0.4f, -1f, 6);
                k.At(new Vector3(0.62f, -0.42f, -0.35f), Quaternion.Euler(68f, 14f, 0f));
                var hex = Arc(new List<Vector2>(), 0f, 0f, 0.44f, 0f, 300f, 5);
                P(Copper, 0f, 0.3f, hex, 0.05f);
                k.Hollow(Brass, new Vector3(0f, 0f, 0.165f), new Vector3(0f, 0f, -0.165f), 0.28f, 0.2f);
                C(Void, 0f, 0f, 0.1f, 0f, 0f, -0.155f, 0.2f);
                k.At(0f, 0f, 0f);
                return Front;
            };
            _makers["tape"] = k =>
            {
                k.At(new Vector3(0f, 0f, 0f), Quaternion.Euler(-14f, 26f, 0f));
                H(Mat("duct", Palette.SmokeGray * 0.95f, 0.55f), 0f, 0f, -0.36f, 0f, 0f, 0.36f, 0.95f, 0.55f);
                H(Tan, 0f, 0f, -0.38f, 0f, 0f, 0.38f, 0.58f, 0.47f);
                foreach (float r in new[] { 0.68f, 0.8f }) R(Iron, 0f, 0f, -0.36f, Vector3.forward, r, 0.012f);
                B(Mat("duct", Color.gray), 0.72f, -0.93f, 0f, 1.35f, 0.04f, 0.72f, 0.01f);
                return Standard;
            };
            _makers["cloth"] = k =>
            {
                for (int i = 0; i < 4; i++) B(i % 2 == 0 ? Olive : OliveDark, i * 0.02f, i * 0.23f, 0f, 1.7f - i * 0.04f, 0.23f, 1.2f, 0.1f);
                B(Amber, -0.4f, 0.36f, 0f, 0.1f, 0.99f, 1.26f, 0.03f);
                B(Amber, 0.4f, 0.36f, 0f, 0.1f, 0.99f, 1.26f, 0.03f);
                for (int i = -1; i <= 1; i += 2) R(Brass, i * 0.7f, 0.82f, -0.42f, Vector3.up, 0.08f, 0.03f);
                return Standard;
            };
            _makers["metal_pipe"] = k =>
            {
                k.At(new Vector3(0f, 0.18f, 0.2f), Quaternion.Euler(0f, 0f, 34f));
                H(Steel, -1.05f, 0f, 0f, 1.05f, 0f, 0f, 0.2f, 0.13f);
                H(Iron, 0.78f, 0f, 0f, 1.08f, 0f, 0f, 0.27f, 0.14f);
                k.At(new Vector3(0.05f, -0.26f, -0.2f), Quaternion.Euler(0f, 0f, 34f));
                H(Iron, -0.95f, 0f, 0f, 0.95f, 0f, 0f, 0.2f, 0.13f);
                H(Steel, -1f, 0f, 0f, -0.72f, 0f, 0f, 0.27f, 0.14f);
                k.At(0f, 0f, 0f);
                return new View { yaw = -32f, pitch = 18f };
            };
            _makers["wrench"] = k =>
            {
                var head = Arc(new List<Vector2>(), 0f, 1f, 0.46f, 128f, 412f, 16);
                head.Add(new Vector2(0.17f, 0.92f));
                head.Add(new Vector2(-0.17f, 0.92f));
                P(Steel, 0f, 0.2f, head, 0.04f);
                B(Steel, 0f, 0f, 0f, 0.3f, 1.4f, 0.16f, 0.05f);
                B(Red, 0f, -0.05f, 0f, 0.36f, 0.9f, 0.2f, 0.06f);
                k.Hollow(Steel, new Vector3(0f, -0.9f, -0.12f), new Vector3(0f, -0.9f, 0.12f), 0.36f, 0.2f);
                return Tilted;
            };
            _makers["epoxy"] = k =>
            {
                for (int i = 0; i < 2; i++)
                {
                    Material body = i == 0 ? Amber : Navy;
                    k.At(new Vector3(i == 0 ? -0.4f : 0.42f, 0f, i == 0 ? 0f : -0.12f), Quaternion.Euler(0f, 0f, i == 0 ? 8f : -10f));
                    P(body, 0f, 0.34f, -0.34f, 0.85f, -0.3f, -0.4f, -0.12f, -0.6f, 0.12f, -0.6f, 0.3f, -0.4f, 0.34f, 0.85f);
                    B(Steel, 0f, 0.9f, 0f, 0.72f, 0.12f, 0.12f, 0.02f);
                    C(White, 0f, -0.58f, 0f, 0f, -0.92f, 0f, 0.12f, 0.08f);
                    B(White, 0f, 0.22f, -0.17f, 0.44f, 0.5f, 0.03f, 0.01f);
                    B(body, 0f, 0.3f, -0.19f, 0.3f, 0.08f, 0.02f, 0f);
                    B(body, 0f, 0.14f, -0.19f, 0.3f, 0.08f, 0.02f, 0f);
                }
                k.At(0f, 0f, 0f);
                return Front;
            };
            _makers["gunpowder"] = k =>
            {
                C(Red, -0.15f, 0f, 0.1f, -0.15f, 1.25f, 0.1f, 0.52f);
                C(Black, -0.15f, 1.22f, 0.1f, -0.15f, 1.45f, 0.1f, 0.34f);
                C(White, -0.15f, 0.36f, 0.1f, -0.15f, 0.9f, 0.1f, 0.535f);
                k.At(-0.15f, 0f, 0.1f, 0f);
                P(Orange, -0.545f, 0.04f, -0.02f, 0.44f, 0.18f, 0.5f, 0.2f, 0.66f, 0.08f, 0.82f, 0.06f, 0.68f, -0.04f, 0.84f, -0.12f, 0.66f, -0.2f, 0.6f, -0.16f, 0.48f);
                k.At(0f, 0f, 0f);
                S(Black, 0.52f, 0.02f, -0.42f, 0.9f, 0.4f, 0.7f);
                for (int i = 0; i < 9; i++) S(Gunmetal, 0.2f + i * 0.083f, 0.1f + (i % 3) * 0.055f, -0.6f + (i % 2) * 0.12f, 0.1f, 0.1f, 0.1f);
                return Standard;
            };
            _makers["aa_battery"] = k =>
            {
                for (int i = 0; i < 2; i++)
                {
                    k.At(new Vector3(-0.33f + i * 0.66f, i * 0.08f, i * -0.18f), Quaternion.Euler(0f, 0f, i == 0 ? 12f : -9f));
                    C(Black, 0f, -0.95f, 0f, 0f, 0.35f, 0f, 0.3f);
                    C(Copper, 0f, 0.32f, 0f, 0f, 0.85f, 0f, 0.3f);
                    C(Steel, 0f, 0.84f, 0f, 0f, 0.98f, 0f, 0.12f);
                    k.At(new Vector3(-0.33f + i * 0.66f, i * 0.08f, i * -0.18f), Quaternion.Euler(0f, -10f, i == 0 ? 12f : -9f));
                    Bolt(Amber, 0f, -0.3f, -0.3f, 0.7f);
                }
                k.At(0f, 0f, 0f);
                return Front;
            };
            _makers["wire"] = k =>
            {
                k.At(Vector3.zero, Quaternion.Euler(0f, 24f, 0f));
                C(Black, 0f, 0f, -0.5f, 0f, 0f, -0.42f, 0.86f, -1f, 36);
                C(Black, 0f, 0f, 0.42f, 0f, 0f, 0.5f, 0.86f, -1f, 36);
                C(Copper, 0f, 0f, -0.42f, 0f, 0f, 0.42f, 0.62f);
                for (int i = 0; i < 9; i++) R(i % 2 == 0 ? Copper : Bronze, 0f, 0f, -0.36f + i * 0.09f, Vector3.forward, 0.62f, 0.055f);
                k.Hollow(Amber, new Vector3(0f, 0f, -0.52f), new Vector3(0f, 0f, -0.49f), 0.42f, 0.2f);
                C(Void, 0f, 0f, -0.44f, 0f, 0f, -0.505f, 0.2f);
                k.Tube(Copper, 0.05f, new Vector3(0.2f, -0.62f, -0.2f), new Vector3(0.75f, -0.8f, -0.45f), new Vector3(1.15f, -0.62f, -0.5f));
                k.At(0f, 0f, 0f);
                return new View { yaw = -12f, pitch = 16f };
            };
            _makers["fuse"] = k =>
            {
                C(White, -0.55f, 0f, 0f, 0.55f, 0f, 0f, 0.3f);
                C(Brass, -0.95f, 0f, 0f, -0.5f, 0f, 0f, 0.36f);
                C(Brass, 0.5f, 0f, 0f, 0.95f, 0f, 0f, 0.36f);
                B(Steel, -1.12f, 0f, 0f, 0.4f, 0.26f, 0.07f, 0.02f);
                B(Steel, 1.12f, 0f, 0f, 0.4f, 0.26f, 0.07f, 0.02f);
                C(Red, -0.16f, 0f, 0f, 0.16f, 0f, 0f, 0.31f);
                Bolt(Amber, 0f, 0f, -0.32f, 0.5f);
                return new View { yaw = -14f, pitch = 14f, roll = 30f };
            };
            _makers["spark_plug"] = k =>
            {
                C(Steel, 0f, 0.98f, 0f, 0f, 1.25f, 0f, 0.12f);
                C(White, 0f, 0.1f, 0f, 0f, 1f, 0f, 0.27f, 0.17f);
                for (int i = 0; i < 4; i++) R(White, 0f, 0.42f + i * 0.15f, 0f, Vector3.up, 0.21f, 0.045f);
                C(Steel, 0f, -0.18f, 0f, 0f, 0.14f, 0f, 0.42f, -1f, 6);
                C(Iron, 0f, -0.35f, 0f, 0f, -0.16f, 0f, 0.34f);
                C(Steel, 0f, -0.95f, 0f, 0f, -0.33f, 0f, 0.23f);
                for (int i = 0; i < 5; i++) R(Iron, 0f, -0.88f + i * 0.12f, 0f, Vector3.up, 0.23f, 0.03f);
                k.Tube(Iron, 0.05f, new Vector3(0.17f, -0.93f, 0f), new Vector3(0.17f, -1.17f, 0f), new Vector3(-0.05f, -1.17f, 0f));
                C(White, 0f, -1.07f, 0f, 0f, -0.93f, 0f, 0.07f);
                return Tilted;
            };
            _makers["pcb"] = k =>
            {
                B(Green, 0f, 0f, 0f, 1.7f, 0.08f, 1.3f, 0.02f);
                B(Black, 0.1f, 0.1f, 0.05f, 0.56f, 0.12f, 0.56f, 0.02f);
                B(Steel, 0.1f, 0.17f, 0.05f, 0.34f, 0.03f, 0.34f, 0.01f);
                for (int i = 0; i < 5; i++) { B(Brass, -0.24f, 0.07f, -0.15f + i * 0.1f, 0.12f, 0.04f, 0.04f, 0f); B(Brass, 0.44f, 0.07f, -0.15f + i * 0.1f, 0.12f, 0.04f, 0.04f, 0f); }
                for (int i = 0; i < 7; i++) B(Gold, -0.6f + i * 0.13f, 0.05f, -0.6f, 0.08f, 0.02f, 0.18f, 0f);
                C(Navy, -0.62f, 0.04f, 0.4f, -0.62f, 0.4f, 0.4f, 0.13f);
                C(Navy, -0.62f, 0.04f, 0.08f, -0.62f, 0.4f, 0.08f, 0.13f);
                C(Steel, -0.62f, 0.39f, 0.4f, -0.62f, 0.41f, 0.4f, 0.11f);
                C(Steel, -0.62f, 0.39f, 0.08f, -0.62f, 0.41f, 0.08f, 0.11f);
                B(Black, 0.66f, 0.1f, 0.44f, 0.24f, 0.12f, 0.3f, 0.01f);
                B(Amber, 0.66f, 0.1f, -0.26f, 0.12f, 0.12f, 0.24f, 0.02f);
                S(GlowRed, 0.66f, 0.1f, -0.5f, 0.12f, 0.12f, 0.12f);
                B(Mat("trace", Palette.RarityUncommon, 0.5f), 0.1f, 0.045f, -0.42f, 1.1f, 0.01f, 0.04f, 0f);
                B(Mat("trace", Palette.RarityUncommon, 0.5f), -0.15f, 0.045f, 0.52f, 1.0f, 0.01f, 0.04f, 0f);
                return Above;
            };
            _makers["fuel_can"] = k =>
            {
                P(Red, 0f, 0.62f, new List<Vector2>(Points(new[] { -0.75f, -0.85f, 0.75f, -0.85f, 0.8f, -0.8f, 0.8f, 0.6f, 0.5f, 0.88f, -0.72f, 0.88f, -0.8f, 0.8f, -0.8f, -0.8f })), 0.09f);
                k.Tube(Red, 0.07f, new Vector3(-0.55f, 0.85f, 0f), new Vector3(-0.5f, 1.12f, 0f), new Vector3(0.16f, 1.12f, 0f), new Vector3(0.22f, 0.85f, 0f));
                C(Black, 0.6f, 0.72f, 0f, 0.86f, 0.98f, 0f, 0.16f);
                C(Amber, 0.8f, 0.92f, 0f, 1.12f, 1.24f, 0f, 0.1f, 0.06f);
                P(Mat("redDark", Palette.PropGasRed * 0.72f, 0.5f), -0.32f, 0.05f, -0.55f, -0.62f, -0.42f, -0.62f, 0.56f, 0.5f, 0.56f, 0.64f, 0.42f, 0.64f, -0.55f, -0.48f);
                P(Mat("redDark", Palette.PropGasRed * 0.72f, 0.5f), -0.32f, 0.05f, 0.56f, -0.62f, 0.56f, -0.48f, -0.42f, 0.64f, -0.55f, 0.64f, -0.55f, 0.5f, 0.42f, -0.62f);
                return Standard;
            };
            _makers["car_battery"] = k =>
            {
                B(Black, 0f, 0f, 0f, 1.8f, 1.05f, 1f, 0.05f);
                B(Polymer, 0f, 0.6f, 0f, 1.88f, 0.2f, 1.08f, 0.05f);
                C(Iron, -0.6f, 0.68f, -0.2f, -0.6f, 0.92f, -0.2f, 0.13f, 0.11f);
                C(Iron, 0.6f, 0.68f, -0.2f, 0.6f, 0.92f, -0.2f, 0.13f, 0.11f);
                H(Red, -0.6f, 0.68f, -0.2f, -0.6f, 0.78f, -0.2f, 0.24f, 0.13f);
                H(Navy, 0.6f, 0.68f, -0.2f, 0.6f, 0.78f, -0.2f, 0.24f, 0.13f);
                for (int i = 0; i < 4; i++) C(Black, -0.42f + i * 0.28f, 0.68f, 0.25f, -0.42f + i * 0.28f, 0.76f, 0.25f, 0.1f);
                B(Amber, 0f, -0.05f, -0.5f, 1.4f, 0.66f, 0.04f, 0.01f);
                Bolt(Black, 0f, -0.05f, -0.53f, 0.6f);
                B(Red, -0.5f, -0.05f, -0.53f, 0.2f, 0.06f, 0.02f, 0f);
                B(Red, -0.5f, -0.05f, -0.53f, 0.06f, 0.2f, 0.02f, 0f);
                B(Navy, 0.5f, -0.05f, -0.53f, 0.2f, 0.06f, 0.02f, 0f);
                return Standard;
            };
        }

        // ---------------------------------------------------------------- food and medicine
        private static void AddSupplies()
        {
            _makers["fish_can"] = k =>
            {
                C(Navy, 0f, 0f, 0f, 0f, 0.46f, 0f, 0.95f, -1f, 40);
                R(Steel, 0f, 0.02f, 0f, Vector3.up, 0.94f, 0.04f);
                R(Steel, 0f, 0.46f, 0f, Vector3.up, 0.93f, 0.05f);
                C(Steel, 0f, 0.44f, 0f, 0f, 0.47f, 0f, 0.88f, -1f, 40);
                k.At(new Vector3(-0.08f, 0.5f, 0.02f), Quaternion.Euler(90f, 0f, 0f));
                Fish(Amber, 0f, 0f, 0f, 0.86f, 0.06f);
                S(Black, -0.3f, 0.06f, -0.04f, 0.09f, 0.09f, 0.05f);
                k.At(0f, 0f, 0f);
                R(Iron, 0.62f, 0.52f, -0.42f, Vector3.up, 0.14f, 0.035f);
                return Above;
            };
            _makers["warm_milk"] = k =>
            {
                C(White, 0f, 0f, 0f, 0f, 1.3f, 0f, 0.58f, -1f, 36);
                C(Blue, 0f, 0.05f, 0f, 0f, 0.42f, 0f, 0.59f, -1f, 36);
                R(Steel, 0f, 0.02f, 0f, Vector3.up, 0.57f, 0.04f);
                R(Steel, 0f, 1.3f, 0f, Vector3.up, 0.56f, 0.045f);
                C(Steel, 0f, 1.28f, 0f, 0f, 1.31f, 0f, 0.52f, -1f, 36);
                k.At(0f, 0f, 0f, 16f);
                var drop = Arc(new List<Vector2>(), 0f, 0.72f, 0.2f, 160f, 380f, 14);
                drop.Add(new Vector2(0f, 1.12f));
                P(Blue, -0.58f, 0.06f, drop);
                S(Mat("cap", Palette.WallCream), 0f, 1.36f, 0f, 0.22f, 0.1f, 0.16f);
                k.At(0f, 0f, 0f);
                return Standard;
            };
            _makers["energy_drink"] = k =>
            {
                C(Black, 0f, 0f, 0f, 0f, 1.6f, 0f, 0.42f, -1f, 34);
                C(Steel, 0f, 1.58f, 0f, 0f, 1.72f, 0f, 0.42f, 0.34f, 34);
                C(Steel, 0f, -0.08f, 0f, 0f, 0.03f, 0f, 0.35f, 0.42f, 34);
                C(Red, 0f, 0.05f, 0f, 0f, 0.3f, 0f, 0.43f, -1f, 34);
                C(Red, 0f, 1.32f, 0f, 0f, 1.5f, 0f, 0.43f, -1f, 34);
                k.At(0f, 0f, 0f, 16f);
                Bolt(Mat("neon", Palette.LanternAmber, 0.5f, 0f, 0.7f), 0f, 0.82f, -0.43f, 0.92f);
                k.At(0f, 0f, 0f);
                B(Iron, 0.05f, 1.74f, 0f, 0.3f, 0.03f, 0.14f, 0.01f);
                return Standard;
            };
            _makers["mre_pack"] = k =>
            {
                P(Tan, 0f, 0.3f, RoundRect(0f, 0f, 1.25f, 1.6f, 0.16f), 0.07f);
                B(TanDark, 0f, 0.83f, 0f, 1.32f, 0.16f, 0.08f, 0.02f);
                B(TanDark, 0f, -0.83f, 0f, 1.32f, 0.16f, 0.08f, 0.02f);
                for (int i = 0; i < 9; i++) B(Tan, -0.56f + i * 0.14f, 0.83f, -0.045f, 0.05f, 0.14f, 0.02f, 0f);
                B(OliveDark, 0f, 0.06f, -0.17f, 0.88f, 0.74f, 0.04f, 0.01f);
                B(White, 0f, 0.27f, -0.2f, 0.66f, 0.12f, 0.02f, 0f);
                B(Tan, -0.12f, 0.08f, -0.2f, 0.42f, 0.07f, 0.02f, 0f);
                B(Tan, -0.12f, -0.06f, -0.2f, 0.42f, 0.07f, 0.02f, 0f);
                C(Red, 0.26f, -0.02f, -0.17f, 0.26f, -0.02f, -0.21f, 0.13f);
                return Front;
            };
            _makers["bandage"] = k =>
            {
                k.At(Vector3.zero, Quaternion.Euler(0f, 20f, 0f));
                C(White, 0f, 0f, -0.55f, 0f, 0f, 0.55f, 0.66f, -1f, 36);
                foreach (float r in new[] { 0.16f, 0.29f, 0.42f, 0.55f }) R(Cream, 0f, 0f, -0.55f, Vector3.forward, r, 0.02f);
                C(TanDark, 0f, 0f, -0.52f, 0f, 0f, -0.565f, 0.1f);
                B(White, 0.7f, -0.63f, 0f, 1.35f, 0.06f, 1.1f, 0.02f);
                k.At(new Vector3(0.72f, -0.585f, 0f), Quaternion.Euler(90f, 20f, 0f));
                CrossSign(Red, 0.08f, 0f, 0f, 0.6f);
                k.At(0f, 0f, 0f);
                return Standard;
            };
            _makers["painkiller"] = k =>
            {
                k.At(Vector3.zero, Quaternion.Euler(18f, 0f, 12f));
                P(Steel, 0f, 0.06f, RoundRect(0f, 0f, 1.2f, 1.75f, 0.12f), 0.015f);
                for (int y = 0; y < 4; y++)
                    for (int x = 0; x < 2; x++)
                    {
                        float px = -0.28f + x * 0.56f, py = 0.6f - y * 0.4f;
                        S(x == 1 && y == 3 ? Void : (x + y) % 2 == 0 ? Red : White, px, py, -0.05f, 0.42f, 0.27f, x == 1 && y == 3 ? 0.03f : 0.24f);
                    }
                k.At(new Vector3(0.62f, -0.92f, -0.2f), Quaternion.Euler(0f, 0f, 24f));
                C(Red, -0.3f, 0f, 0f, 0f, 0f, 0f, 0.14f);
                C(White, 0f, 0f, 0f, 0.3f, 0f, 0f, 0.14f);
                S(Red, -0.3f, 0f, 0f, 0.28f, 0.28f, 0.28f);
                S(White, 0.3f, 0f, 0f, 0.28f, 0.28f, 0.28f);
                k.At(0f, 0f, 0f);
                return Front;
            };
            _makers["medkit"] = k =>
            {
                B(Red, 0f, 0f, 0f, 1.6f, 1.15f, 0.62f, 0.13f);
                B(Mat("redDark", Palette.PropGasRed * 0.72f, 0.5f), 0f, 0.2f, 0f, 1.64f, 0.06f, 0.66f, 0.02f);
                CrossSign(White, 0f, -0.08f, -0.32f, 0.72f);
                k.Tube(Black, 0.055f, new Vector3(-0.32f, 0.55f, 0f), new Vector3(-0.28f, 0.8f, 0f), new Vector3(0.28f, 0.8f, 0f), new Vector3(0.32f, 0.55f, 0f));
                B(Steel, 0.62f, 0.2f, -0.35f, 0.12f, 0.2f, 0.05f, 0.02f);
                return Standard;
            };
            _makers["surv12"] = k =>
            {
                B(Teal, 0f, 0f, 0f, 1.8f, 0.3f, 1.15f, 0.06f);
                B(Mat("foam", Palette.GearSlate, 0.1f), 0f, 0.15f, 0f, 1.62f, 0.04f, 0.98f, 0.01f);
                k.At(new Vector3(0f, 0.16f, 0.56f), Quaternion.Euler(106f, 0f, 0f));
                B(Teal, 0f, 0f, -0.57f, 1.8f, 0.16f, 1.12f, 0.05f);
                B(White, 0f, -0.08f, -0.57f, 0.66f, 0.06f, 0.22f, 0.01f);
                B(White, 0f, -0.08f, -0.57f, 0.22f, 0.06f, 0.66f, 0.01f);
                k.At(new Vector3(0f, 0.2f, 0f), Quaternion.Euler(90f, 0f, 0f));
                B(Steel, -0.5f, -0.1f, 0f, 0.09f, 0.6f, 0.06f, 0.02f);
                P(Steel, 0f, 0.04f, -0.55f, 0.18f, -0.45f, 0.18f, -0.44f, 0.4f, -0.55f, 0.28f);
                B(Steel, -0.05f, 0.05f, 0f, 0.07f, 0.8f, 0.06f, 0.02f, 12f);
                B(Steel, -0.05f, 0.05f, 0f, 0.07f, 0.8f, 0.06f, 0.02f, -12f);
                R(Red, -0.17f, -0.36f, 0f, Vector3.forward, 0.1f, 0.035f);
                R(Red, 0.07f, -0.36f, 0f, Vector3.forward, 0.1f, 0.035f);
                C(Amber, 0.52f, -0.35f, 0f, 0.52f, 0.12f, 0f, 0.1f);
                C(White, 0.52f, 0.12f, 0f, 0.52f, 0.34f, 0f, 0.07f);
                k.At(0f, 0f, 0f);
                return new View { yaw = -22f, pitch = 34f };
            };
            _makers["adrenaline"] = k =>
            {
                C(Glass, 0f, -0.5f, 0f, 0f, 0.5f, 0f, 0.24f);
                C(Mat("serum", Palette.HeroGinger, 0.6f, 0f, 0.7f), 0f, -0.46f, 0f, 0f, 0.12f, 0f, 0.255f);
                for (int i = 0; i < 4; i++) B(Black, 0.03f, -0.3f + i * 0.2f, -0.25f, 0.2f, 0.03f, 0.03f, 0f);
                C(Red, 0f, 0.48f, 0f, 0f, 0.58f, 0f, 0.36f);
                C(White, 0f, 0.56f, 0f, 0f, 0.95f, 0f, 0.1f);
                C(Red, 0f, 0.94f, 0f, 0f, 1.04f, 0f, 0.26f);
                C(White, 0f, -0.66f, 0f, 0f, -0.48f, 0f, 0.13f, 0.22f);
                C(Steel, 0f, -1.2f, 0f, 0f, -0.64f, 0f, 0.035f, 0.05f);
                return new View { yaw = -14f, pitch = 12f, roll = -40f };
            };
            _makers["catnip"] = k =>
            {
                for (int i = 0; i < 9; i++)
                {
                    float side = i % 2 == 0 ? -1f : 1f, up = 0.92f - i * 0.17f;
                    k.At(new Vector3(side * 0.05f, up - 0.25f, -0.05f - i * 0.015f), Quaternion.Euler(-12f, side * 18f, side * (i == 0 ? 0f : -52f + i * 2f)));
                    float len = i == 0 ? 0.72f : 0.6f + i * 0.02f;
                    var leaf = new List<Vector2>();
                    for (int s = 0; s <= 6; s++) leaf.Add(new Vector2(0.17f * Mathf.Sin(s / 6f * Mathf.PI), len * s / 6f));
                    for (int s = 5; s > 0; s--) leaf.Add(new Vector2(-0.17f * Mathf.Sin(s / 6f * Mathf.PI), len * s / 6f));
                    P(i % 3 == 0 ? Mat("leafLight", Palette.RarityUncommon, 0.35f) : Green, 0f, 0.05f, leaf, 0.015f);
                    B(OliveDark, 0f, len * 0.4f, -0.03f, 0.025f, len * 0.7f, 0.02f, 0f);
                }
                k.At(0f, 0f, 0f);
                C(Olive, 0f, -1.05f, 0f, 0f, 0.6f, 0f, 0.05f);
                S(Purple, -0.1f, 0.98f, -0.1f, 0.2f, 0.26f, 0.2f);
                S(Purple, 0.1f, 1.06f, -0.08f, 0.2f, 0.26f, 0.2f);
                S(Purple, 0f, 1.22f, -0.08f, 0.18f, 0.24f, 0.18f);
                C(Tan, 0f, -0.82f, 0f, 0f, -0.66f, 0f, 0.13f);
                return Front;
            };
        }

        // ---------------------------------------------------------------- valuables, keys and the shop's own symbols
        private static void AddValuables()
        {
            _makers["old_watch"] = k =>
            {
                B(Mat("leather", Palette.PropContainer2, 0.35f), 0f, 0.92f, 0.06f, 0.5f, 0.85f, 0.12f, 0.04f);
                B(Mat("leather", Palette.PropContainer2, 0.35f), 0f, -0.92f, 0.06f, 0.5f, 0.85f, 0.12f, 0.04f);
                C(Gold, 0f, 0f, 0.14f, 0f, 0f, -0.14f, 0.66f, 0.6f, 40);
                R(Gold, 0f, 0f, -0.13f, Vector3.forward, 0.57f, 0.07f);
                C(White, 0f, 0f, -0.1f, 0f, 0f, -0.155f, 0.52f, -1f, 40);
                for (int i = 0; i < 12; i++)
                {
                    float a = i * 30f * Mathf.Deg2Rad;
                    B(Black, Mathf.Sin(a) * 0.42f, Mathf.Cos(a) * 0.42f, -0.165f, 0.035f, i % 3 == 0 ? 0.13f : 0.07f, 0.02f, 0f, -i * 30f);
                }
                B(Black, -0.08f, 0.09f, -0.18f, 0.05f, 0.3f, 0.02f, 0f, 42f);
                B(Black, 0.13f, 0.12f, -0.19f, 0.04f, 0.42f, 0.02f, 0f, -48f);
                C(Red, 0f, 0f, -0.16f, 0f, 0f, -0.21f, 0.05f);
                C(Gold, 0.62f, 0f, 0f, 0.78f, 0f, 0f, 0.09f);
                return new View { yaw = -20f, pitch = 16f, roll = 14f };
            };
            _makers["vintage_cam"] = k =>
            {
                B(Mat("leatherBlack", Palette.BossBlack, 0.25f), 0f, 0f, 0f, 1.8f, 0.78f, 0.5f, 0.08f);
                B(Steel, 0f, 0.44f, 0f, 1.8f, 0.24f, 0.5f, 0.06f);
                B(Steel, 0f, -0.42f, 0f, 1.8f, 0.1f, 0.5f, 0.03f);
                C(Steel, 0.1f, 0f, -0.22f, 0.1f, 0f, -0.42f, 0.44f, -1f, 36);
                C(Black, 0.1f, 0f, -0.4f, 0.1f, 0f, -0.68f, 0.36f, -1f, 36);
                C(Steel, 0.1f, 0f, -0.66f, 0.1f, 0f, -0.72f, 0.33f, -1f, 36);
                C(Lens, 0.1f, 0f, -0.66f, 0.1f, 0f, -0.735f, 0.24f, -1f, 30);
                S(White, 0.02f, 0.09f, -0.73f, 0.1f, 0.07f, 0.03f);
                C(Steel, -0.6f, 0.54f, 0f, -0.6f, 0.7f, 0f, 0.17f);
                C(Steel, 0.62f, 0.54f, 0f, 0.62f, 0.66f, 0f, 0.13f);
                C(Red, -0.28f, 0.54f, 0f, -0.28f, 0.63f, 0f, 0.07f);
                B(Lens, -0.6f, 0.43f, -0.25f, 0.24f, 0.13f, 0.03f, 0.01f);
                C(Red, 0.55f, 0.44f, -0.24f, 0.55f, 0.44f, -0.27f, 0.07f);
                return Standard;
            };
            _makers["ssd_drive"] = k =>
            {
                k.At(Vector3.zero, Quaternion.Euler(0f, 24f, 0f));
                B(Mat("boardBlack", Palette.GearSlate * 0.8f, 0.4f), 0f, 0f, 0f, 2.1f, 0.07f, 0.68f, 0.01f);
                B(Black, 0.42f, 0.08f, 0f, 0.5f, 0.1f, 0.54f, 0.02f);
                B(Black, -0.16f, 0.08f, 0f, 0.5f, 0.1f, 0.54f, 0.02f);
                B(Navy, 0.13f, 0.14f, 0f, 1.1f, 0.02f, 0.56f, 0f);
                B(White, 0.3f, 0.155f, 0.08f, 0.6f, 0.01f, 0.12f, 0f);
                B(Amber, -0.2f, 0.155f, 0.08f, 0.22f, 0.01f, 0.22f, 0f);
                B(White, 0.18f, 0.155f, -0.12f, 0.8f, 0.01f, 0.07f, 0f);
                B(Steel, -0.66f, 0.07f, 0f, 0.3f, 0.08f, 0.34f, 0.01f);
                for (int i = 0; i < 9; i++) if (i != 6) B(Gold, -1.02f, 0.03f, -0.28f + i * 0.07f, 0.16f, 0.03f, 0.045f, 0f);
                C(Gold, 0.98f, -0.04f, 0f, 0.98f, 0.045f, 0f, 0.12f);
                C(Void, 0.98f, 0f, 0f, 0.98f, 0.05f, 0f, 0.07f);
                k.At(0f, 0f, 0f);
                return new View { yaw = 0f, pitch = 48f };
            };
            _makers["mil_radio"] = k =>
            {
                B(Olive, 0f, 0f, 0f, 0.82f, 1.5f, 0.48f, 0.08f);
                B(OliveDark, 0f, -0.5f, 0f, 0.86f, 0.5f, 0.52f, 0.06f);
                C(Black, -0.26f, 0.7f, 0f, -0.26f, 1.75f, 0f, 0.07f, 0.05f);
                C(Black, -0.26f, 0.72f, 0f, -0.26f, 0.95f, 0f, 0.11f);
                C(Black, 0.08f, 0.72f, 0f, 0.08f, 0.88f, 0f, 0.11f);
                C(Amber, 0.3f, 0.72f, 0f, 0.3f, 0.84f, 0f, 0.09f);
                B(Mat("lcd", Palette.TileAged, 0.6f, 0f, 0.35f), 0f, 0.44f, -0.25f, 0.56f, 0.26f, 0.03f, 0.01f);
                for (int i = 0; i < 4; i++) B(Black, 0f, 0.18f - i * 0.1f, -0.25f, 0.5f, 0.045f, 0.03f, 0.01f);
                for (int y = 0; y < 2; y++) for (int x = 0; x < 3; x++) B(Cream, -0.18f + x * 0.18f, -0.4f - y * 0.16f, -0.27f, 0.12f, 0.09f, 0.04f, 0.015f);
                B(Red, -0.44f, 0.24f, 0f, 0.06f, 0.3f, 0.2f, 0.02f);
                return new View { yaw = -24f, pitch = 14f, roll = -10f };
            };
            _makers["gold_ring"] = k =>
            {
                k.At(Vector3.zero, Quaternion.Euler(16f, 34f, 0f));
                k.Ring(Gold, Vector3.zero, Vector3.forward, 0.7f, 0.15f, 48);
                C(Gold, 0f, 0.78f, 0f, 0f, 0.98f, 0f, 0.14f, 0.3f);
                C(Mat("gem", Palette.ShaftDaylight, 0.95f, 0.1f, 0.3f), 0f, 0.92f, 0f, 0f, 1.18f, 0f, 0.05f, 0.34f, 8);
                C(Mat("gem", Palette.ShaftDaylight), 0f, 1.17f, 0f, 0f, 1.3f, 0f, 0.34f, 0.2f, 8);
                k.At(0f, 0f, 0f);
                return Front;
            };
            _makers["gold_salmon"] = k =>
            {
                C(Gold, 0f, 0f, 0f, 0f, 0.42f, 0f, 0.85f, -1f, 40);
                R(Gold, 0f, 0.42f, 0f, Vector3.up, 0.83f, 0.05f);
                C(Navy, 0f, 0.08f, 0f, 0f, 0.32f, 0f, 0.86f, -1f, 40);
                for (int ring = 0; ring < 4; ring++)
                    for (int i = 0; i < Mathf.Max(1, ring * 6); i++)
                    {
                        float a = i * 60f / Mathf.Max(1, ring) * Mathf.Deg2Rad + ring;
                        S((i + ring) % 4 == 0 ? Orange : Mat("roe", Palette.DangerCoral, 0.85f), Mathf.Cos(a) * ring * 0.22f, 0.56f - ring * 0.04f, Mathf.Sin(a) * ring * 0.22f, 0.25f, 0.25f, 0.25f);
                    }
                k.At(new Vector3(0.62f, 0.36f, 0.72f), Quaternion.Euler(-62f, 10f, 0f));
                C(Gold, 0f, 0f, 0f, 0f, 0.1f, 0f, 0.85f, -1f, 40);
                k.At(0f, 0f, 0f);
                return new View { yaw = -20f, pitch = 36f };
            };
            _makers["toy_figure"] = k =>
            {
                C(Black, 0f, 0f, 0f, 0f, 0.24f, 0f, 0.62f, -1f, 36);
                C(Gold, 0f, 0.22f, 0f, 0f, 0.28f, 0f, 0.56f, -1f, 36);
                S(Bronze, 0f, 0.68f, 0f, 0.78f, 0.92f, 0.66f);
                S(Bronze, 0f, 1.28f, -0.06f, 0.66f, 0.56f, 0.56f);
                P(Bronze, -0.06f, 0.14f, -0.32f, 1.38f, -0.1f, 1.52f, -0.27f, 1.78f);
                P(Bronze, -0.06f, 0.14f, 0.32f, 1.38f, 0.1f, 1.52f, 0.27f, 1.78f);
                C(Bronze, -0.2f, 0.3f, -0.26f, -0.18f, 0.72f, -0.2f, 0.1f);
                C(Bronze, 0.2f, 0.3f, -0.26f, 0.2f, 0.72f, -0.2f, 0.1f);
                S(Void, -0.12f, 1.32f, -0.32f, 0.09f, 0.12f, 0.06f);
                S(Void, 0.12f, 1.32f, -0.32f, 0.09f, 0.12f, 0.06f);
                S(Gold, 0f, 1.2f, -0.34f, 0.08f, 0.06f, 0.06f);
                k.Tube(Bronze, 0.08f, new Vector3(0.3f, 0.38f, 0.1f), new Vector3(0.6f, 0.45f, 0f), new Vector3(0.66f, 0.8f, 0f), new Vector3(0.52f, 1f, 0f));
                return new View { yaw = -20f, pitch = 14f };
            };
            _makers["robo_core"] = k =>
            {
                B(Mat("violetDark", Palette.CatnipPurple * 0.45f, 0.5f), 0f, 0f, 0f, 1.35f, 0.16f, 1.35f, 0.04f);
                B(Gunmetal, 0f, 0.14f, 0f, 1f, 0.2f, 1f, 0.05f);
                C(Black, 0f, 0.22f, 0f, 0f, 0.42f, 0f, 0.4f, -1f, 36);
                R(GlowBlue, 0f, 0.42f, 0f, Vector3.up, 0.32f, 0.04f);
                S(Mat("eye", Palette.CatnipPurple, 0.9f, 0f, 1.3f), 0f, 0.42f, 0f, 0.46f, 0.3f, 0.46f);
                for (int i = 0; i < 6; i++)
                {
                    float o = -0.5f + i * 0.2f;
                    B(Gold, o, 0f, -0.74f, 0.09f, 0.07f, 0.2f, 0.01f);
                    B(Gold, o, 0f, 0.74f, 0.09f, 0.07f, 0.2f, 0.01f);
                    B(Gold, -0.74f, 0f, o, 0.2f, 0.07f, 0.09f, 0.01f);
                    B(Gold, 0.74f, 0f, o, 0.2f, 0.07f, 0.09f, 0.01f);
                }
                return Above;
            };
            _makers["gpu_card"] = k =>
            {
                B(Mat("boardGreen", Palette.TurtleShell, 0.4f), 0f, -0.05f, 0.14f, 2.3f, 1.06f, 0.06f, 0.01f);
                B(Gunmetal, 0f, 0f, 0f, 2.3f, 1f, 0.26f, 0.06f);
                P(Black, -0.13f, 0.06f, -1.1f, -0.44f, -0.2f, -0.44f, 0f, -0.2f, 0.2f, -0.44f, 1.1f, -0.44f, 1.1f, 0.44f, 0.2f, 0.44f, 0f, 0.2f, -0.2f, 0.44f, -1.1f, 0.44f);
                foreach (float x in new[] { -0.6f, 0.6f })
                {
                    C(Void, x, 0f, -0.14f, x, 0f, -0.18f, 0.42f, -1f, 36);
                    R(GlowGreen, x, 0f, -0.18f, Vector3.forward, 0.42f, 0.028f);
                    for (int i = 0; i < 9; i++) B(Iron, x + Mathf.Cos(i * 40f * Mathf.Deg2Rad) * 0.24f, Mathf.Sin(i * 40f * Mathf.Deg2Rad) * 0.24f, -0.19f, 0.3f, 0.09f, 0.03f, 0.01f, i * 40f + 24f);
                    C(Steel, x, 0f, -0.16f, x, 0f, -0.22f, 0.11f);
                }
                B(Steel, -1.2f, -0.05f, 0.02f, 0.06f, 1.25f, 0.4f, 0.01f);
                for (int i = 0; i < 10; i++) B(Gold, -0.55f + i * 0.09f, -0.62f, 0.14f, 0.06f, 0.14f, 0.05f, 0f);
                return new View { yaw = -20f, pitch = 14f, roll = 8f };
            };
            _makers["bitcoin_coin"] = k =>
            {
                k.At(Vector3.zero, Quaternion.Euler(0f, 8f, 0f));
                C(Gold, 0f, 0f, 0.1f, 0f, 0f, -0.1f, 0.95f, -1f, 48);
                R(Gold, 0f, 0f, -0.1f, Vector3.forward, 0.86f, 0.06f);
                Material ink = Mat("goldDark", Palette.PropCrateWood, 0.6f, 0.5f);
                foreach (float y in new[] { 0.42f, 0f, -0.42f }) B(ink, -0.06f, y, -0.12f, 0.6f, 0.14f, 0.08f, 0.02f);
                B(ink, -0.24f, 0f, -0.12f, 0.16f, 0.98f, 0.08f, 0.02f);
                B(ink, 0.27f, 0.21f, -0.12f, 0.15f, 0.36f, 0.08f, 0.03f);
                B(ink, 0.31f, -0.21f, -0.12f, 0.15f, 0.36f, 0.08f, 0.03f);
                foreach (float x in new[] { -0.12f, 0.12f }) { B(ink, x, 0.57f, -0.12f, 0.1f, 0.2f, 0.08f, 0.01f); B(ink, x, -0.57f, -0.12f, 0.1f, 0.2f, 0.08f, 0.01f); }
                k.At(0f, 0f, 0f);
                return Front;
            };

            _makers["boss_badge"] = k =>
            {
                P(Red, 0.05f, 0.06f, -0.42f, 1.25f, -0.06f, 1.25f, 0.3f, 0.3f, -0.02f, 0.2f);
                P(Mat("redDark", Palette.PropGasRed * 0.72f, 0.5f), 0f, 0.06f, 0.42f, 1.25f, 0.06f, 1.25f, -0.3f, 0.3f, 0.02f, 0.2f);
                var star = new List<Vector2>();
                for (int i = 0; i < 16; i++) star.Add(Quaternion.Euler(0f, 0f, i * 22.5f) * Vector3.up * (i % 2 == 0 ? 0.88f : 0.62f) + Vector3.down * 0.35f);
                P(Gold, -0.08f, 0.16f, star, 0.05f);
                C(Black, 0f, -0.35f, -0.12f, 0f, -0.35f, -0.2f, 0.47f, -1f, 36);
                R(Gold, 0f, -0.35f, -0.19f, Vector3.forward, 0.46f, 0.04f);
                Paw(Gold, 0f, -0.38f, -0.2f, 0.62f);
                return Front;
            };
            _makers["key_backroom"] = k =>
            {
                k.Ring(Gold, new Vector3(0f, 0.85f, 0f), Vector3.forward, 0.34f, 0.1f, 36);
                S(Red, 0f, 0.85f, 0f, 0.26f, 0.26f, 0.16f);
                C(Gold, 0f, -1.05f, 0f, 0f, 0.5f, 0f, 0.1f);
                C(Gold, 0f, 0.34f, 0f, 0f, 0.46f, 0f, 0.17f);
                P(Gold, 0f, 0.13f, 0.05f, -1f, 0.5f, -1f, 0.5f, -0.78f, 0.34f, -0.78f, 0.34f, -0.68f, 0.5f, -0.68f, 0.5f, -0.46f, 0.05f, -0.46f);
                return new View { yaw = -16f, pitch = 14f, roll = -36f };
            };
            _makers["key_station"] = k =>
            {
                // Old steel key on a ring, with a red tag shaped like a drop of petrol
                k.Ring(Steel, new Vector3(0f, 0.72f, 0f), Vector3.forward, 0.27f, 0.09f, 36);
                C(Steel, 0f, -1.05f, 0f, 0f, 0.44f, 0f, 0.1f);
                C(Gunmetal, 0f, 0.24f, 0f, 0f, 0.38f, 0f, 0.16f);
                P(Steel, 0f, 0.12f, 0.05f, -1f, 0.42f, -1f, 0.42f, -0.88f, 0.26f, -0.88f, 0.26f, -0.78f, 0.36f, -0.78f, 0.36f, -0.64f, 0.05f, -0.64f);
                k.Ring(Brass, new Vector3(0.2f, 0.98f, 0f), Vector3.forward, 0.2f, 0.035f, 28);
                P(Red, 0f, 0.12f, 0.42f, 1.02f, 0.2f, 0.62f, 0.2f, 0.38f, 0.38f, 0.18f, 0.62f, 0.16f, 0.82f, 0.32f, 0.86f, 0.56f, 0.72f, 0.8f);
                P(Cream, -0.075f, 0.02f, 0.46f, 0.66f, 0.4f, 0.46f, 0.52f, 0.34f, 0.66f, 0.4f, 0.68f, 0.54f);
                return new View { yaw = -16f, pitch = 14f, roll = -36f };
            };
            _makers["key_motel"] = k =>
            {
                // Small brass key on the big teal tag of a boarding house, with the room number
                P(Teal, 0f, 0.16f, RoundRect(-0.28f, -0.18f, 1.02f, 1.5f, 0.2f), 0.02f);
                P(Cream, -0.09f, 0.02f, RoundRect(-0.28f, -0.3f, 0.82f, 0.62f, 0.08f), 0f);
                void Digit(float x, string on) // seven bars: top, upper left, upper right, middle, lower left, lower right, bottom
                {
                    const float w = 0.17f, h = 0.2f, t = 0.05f;
                    if (on[0] == '1') B(Black, x, -0.3f + h, -0.11f, w + t, t, 0.02f, 0f);
                    if (on[1] == '1') B(Black, x - w * 0.5f, -0.3f + h * 0.5f, -0.11f, t, h, 0.02f, 0f);
                    if (on[2] == '1') B(Black, x + w * 0.5f, -0.3f + h * 0.5f, -0.11f, t, h, 0.02f, 0f);
                    if (on[3] == '1') B(Black, x, -0.3f, -0.11f, w + t, t, 0.02f, 0f);
                    if (on[4] == '1') B(Black, x - w * 0.5f, -0.3f - h * 0.5f, -0.11f, t, h, 0.02f, 0f);
                    if (on[5] == '1') B(Black, x + w * 0.5f, -0.3f - h * 0.5f, -0.11f, t, h, 0.02f, 0f);
                    if (on[6] == '1') B(Black, x, -0.3f - h, -0.11f, w + t, t, 0.02f, 0f);
                }
                Digit(-0.53f, "1011101");
                Digit(-0.28f, "1110111");
                Digit(-0.03f, "0111010");
                k.Ring(Steel, new Vector3(0.06f, 0.6f, -0.04f), Vector3.forward, 0.3f, 0.045f, 32);
                k.At(new Vector3(0.62f, 0.16f, -0.06f), Quaternion.Euler(0f, 0f, 16f));
                k.Ring(Brass, new Vector3(0f, 0.5f, 0f), Vector3.forward, 0.2f, 0.075f, 30);
                C(Brass, 0f, -0.75f, 0f, 0f, 0.3f, 0f, 0.075f);
                P(Brass, 0f, 0.1f, 0.03f, -0.72f, 0.32f, -0.72f, 0.32f, -0.6f, 0.2f, -0.6f, 0.2f, -0.5f, 0.28f, -0.5f, 0.28f, -0.36f, 0.03f, -0.36f);
                k.At(0f, 0f, 0f);
                return new View { yaw = -16f, pitch = 14f, roll = -14f };
            };
            _makers["key_redx"] = k =>
            {
                // Dark old key with a square bow, on a string with a paper tag. The red cross on it was painted in a hurry
                P(Iron, 0f, 0.13f, RoundRect(0f, 0.74f, 0.7f, 0.16f, 0.06f), 0.025f);
                P(Iron, 0f, 0.13f, RoundRect(0f, 1.2f, 0.7f, 0.16f, 0.06f), 0.025f);
                foreach (float x in new[] { -0.27f, 0.27f }) P(Iron, 0f, 0.13f, RoundRect(x, 0.97f, 0.16f, 0.6f, 0.06f), 0.025f);
                C(Iron, 0f, -1.05f, 0f, 0f, 0.7f, 0f, 0.1f);
                C(Gunmetal, 0f, 0.46f, 0f, 0f, 0.6f, 0f, 0.17f);
                C(Gunmetal, 0f, 0.3f, 0f, 0f, 0.36f, 0f, 0.14f);
                P(Iron, 0f, 0.12f, 0.05f, -1f, 0.46f, -1f, 0.46f, -0.86f, 0.3f, -0.86f, 0.3f, -0.76f, 0.46f, -0.76f, 0.46f, -0.5f, 0.32f, -0.5f, 0.32f, -0.62f, 0.05f, -0.62f);
                k.Ring(TanDark, new Vector3(0.36f, 0.94f, 0f), Vector3.forward, 0.2f, 0.035f, 28);
                P(Cream, -0.02f, 0.06f, 0.42f, 0.86f, 0.24f, 0.62f, 0.24f, -0.28f, 1.02f, -0.28f, 1.02f, 0.62f, 0.84f, 0.86f);
                k.Ring(Iron, new Vector3(0.6f, 0.68f, -0.05f), Vector3.forward, 0.08f, 0.03f, 20);
                B(Red, 0.63f, 0.14f, -0.065f, 0.82f, 0.15f, 0.03f, 0.01f, 47f);
                B(Red, 0.63f, 0.14f, -0.075f, 0.78f, 0.14f, 0.03f, 0.01f, -44f);
                B(Red, 0.4f, -0.17f, -0.07f, 0.08f, 0.2f, 0.03f, 0.01f); // the paint has run
                B(Red, 0.87f, -0.15f, -0.07f, 0.07f, 0.15f, 0.03f, 0.01f);
                return new View { yaw = -16f, pitch = 14f, roll = -36f };
            };
            _makers["key_vestibule"] = k =>
            {
                // Heavy key of a strong room, bits on both sides, its bow cast into blue rubber. The steel tag carries the number of the institute
                P(Iron, 0f, 0.14f, RoundRect(0f, 0.98f, 0.86f, 0.74f, 0.2f), 0.03f);
                P(Blue, -0.02f, 0.22f, RoundRect(0f, 1.02f, 0.98f, 0.72f, 0.24f), 0.05f);
                P(Navy, -0.14f, 0.03f, RoundRect(0f, 1.02f, 0.66f, 0.42f, 0.14f), 0.01f);
                foreach (float x in new[] { -0.2f, 0f, 0.2f }) B(Blue, x, 1.02f, -0.165f, 0.09f, 0.34f, 0.03f, 0.01f);
                C(Steel, 0f, -1.05f, 0f, 0f, 0.64f, 0f, 0.115f);
                C(Gunmetal, 0f, 0.44f, 0f, 0f, 0.62f, 0f, 0.2f);
                C(Gunmetal, 0f, 0.28f, 0f, 0f, 0.34f, 0f, 0.16f);
                foreach (float s in new[] { -1f, 1f }) P(Steel, 0f, 0.12f, s * 0.05f, -0.98f, s * 0.4f, -0.98f, s * 0.4f, -0.84f, s * 0.26f, -0.84f, s * 0.26f, -0.74f, s * 0.4f, -0.74f, s * 0.4f, -0.46f, s * 0.3f, -0.46f, s * 0.3f, -0.56f, s * 0.05f, -0.56f);
                k.Ring(Steel, new Vector3(0.52f, 0.86f, -0.02f), Vector3.forward, 0.2f, 0.035f, 28);
                k.At(new Vector3(0.86f, 0.12f, -0.04f), Quaternion.Euler(0f, 0f, 24f));
                P(Steel, 0f, 0.07f, RoundRect(0f, 0f, 0.92f, 1.06f, 0.12f), 0.02f);
                P(Cream, -0.04f, 0.02f, RoundRect(0f, -0.1f, 0.78f, 0.56f, 0.06f), 0f);
                k.Ring(Iron, new Vector3(0f, 0.36f, -0.04f), Vector3.forward, 0.08f, 0.028f, 20);
                foreach (float x in new[] { -0.33f, -0.11f, 0.11f, 0.33f }) B(x * x > 0.1f ? Black : Amber, x, -0.45f, -0.05f, 0.18f, 0.07f, 0.02f, 0f, 24f);
                void Bar(float x, float y, float w, float h, float turn = 0f) => B(Black, x, y - 0.1f, -0.06f, w, h, 0.02f, 0f, turn);
                Bar(-0.31f, 0f, 0.055f, 0.32f); // K
                Bar(-0.23f, 0.08f, 0.2f, 0.055f, 45f);
                Bar(-0.23f, -0.08f, 0.2f, 0.055f, -45f);
                Bar(-0.08f, 0f, 0.09f, 0.055f);
                foreach (float x in new[] { 0.09f, 0.29f }) // 0 and 9
                {
                    foreach (float y in new[] { -0.135f, 0.135f }) Bar(x, y, 0.15f, 0.05f);
                    Bar(x + 0.055f, 0f, 0.05f, 0.3f);
                    Bar(x - 0.055f, x > 0.2f ? 0.07f : 0f, 0.05f, x > 0.2f ? 0.16f : 0.3f);
                }
                Bar(0.29f, 0f, 0.15f, 0.05f);
                k.At(0f, 0f, 0f);
                return new View { yaw = -16f, pitch = 14f, roll = -30f };
            };
            _makers["key_tech"] = k =>
            {
                P(Navy, 0f, 0.07f, RoundRect(0f, 0f, 1.8f, 1.16f, 0.12f), 0.015f);
                B(White, 0f, 0.36f, -0.04f, 1.8f, 0.2f, 0.02f, 0f);
                B(Gold, -0.52f, -0.06f, -0.05f, 0.34f, 0.28f, 0.03f, 0.02f);
                B(Copper, -0.52f, -0.06f, -0.07f, 0.03f, 0.28f, 0.01f, 0f);
                B(Copper, -0.52f, -0.06f, -0.07f, 0.34f, 0.03f, 0.01f, 0f);
                for (int i = 0; i < 3; i++) B(Cream, 0.3f - i * 0.06f, 0.1f - i * 0.16f, -0.045f, 0.8f - i * 0.12f, 0.07f, 0.02f, 0f);
                S(GlowGreen, 0.72f, -0.36f, -0.04f, 0.16f, 0.16f, 0.06f);
                return new View { yaw = -20f, pitch = 16f, roll = 14f };
            };

            _makers["ui_cash"] = k =>
            {
                k.At(new Vector3(0.28f, -0.1f, 0.3f), Quaternion.Euler(0f, 8f, 0f));
                C(Bronze, 0f, 0f, 0.09f, 0f, 0f, -0.09f, 0.8f, -1f, 44);
                k.At(Vector3.zero, Quaternion.Euler(0f, 8f, 0f));
                C(Gold, 0f, 0f, 0.09f, 0f, 0f, -0.09f, 0.85f, -1f, 44);
                R(Gold, 0f, 0f, -0.09f, Vector3.forward, 0.76f, 0.06f);
                Paw(Mat("goldDark", Palette.PropCrateWood, 0.6f, 0.5f), 0f, -0.04f, -0.11f, 1f);
                k.At(0f, 0f, 0f);
                return Front;
            };
            _makers["ui_backpack"] = k =>
            {
                B(Olive, 0f, 0f, 0f, 1.2f, 1.5f, 0.6f, 0.2f);
                B(OliveDark, 0f, 0.52f, -0.04f, 1.26f, 0.56f, 0.66f, 0.16f);
                B(Olive, 0f, -0.36f, -0.36f, 0.86f, 0.6f, 0.28f, 0.1f);
                B(OliveDark, 0f, -0.14f, -0.38f, 0.9f, 0.2f, 0.3f, 0.06f);
                B(Tan, -0.32f, 0.16f, -0.36f, 0.1f, 0.6f, 0.06f, 0.02f);
                B(Tan, 0.32f, 0.16f, -0.36f, 0.1f, 0.6f, 0.06f, 0.02f);
                B(Brass, -0.32f, 0.02f, -0.4f, 0.15f, 0.1f, 0.05f, 0.02f);
                B(Brass, 0.32f, 0.02f, -0.4f, 0.15f, 0.1f, 0.05f, 0.02f);
                k.At(new Vector3(0f, 0.88f, 0f), Quaternion.Euler(0f, 0f, 90f));
                C(Cream, 0f, -0.66f, 0f, 0f, 0.66f, 0f, 0.18f);
                k.At(0f, 0f, 0f);
                Paw(Amber, 0f, -0.42f, -0.5f, 0.3f);
                return Standard;
            };
            _makers["ui_turtle"] = k =>
            {
                Material skin = Mat("turtleSkin", Palette.PropAwningSage * 1.25f, 0.4f), shell = Mat("turtleShell", Palette.TurtleShell, 0.5f);
                S(shell, 0f, 0.34f, 0f, 1.5f, 1.05f, 1.35f);
                C(Tan, 0f, 0.12f, 0f, 0f, 0.28f, 0f, 0.76f, -1f, 36);
                C(Steel, 0f, 0.8f, 0f, 0f, 0.94f, 0f, 0.3f, -1f, 28);
                C(Amber, 0f, 0.92f, 0f, 0f, 0.98f, 0f, 0.14f);
                foreach (float a in new[] { 20f, 92f, 164f, 236f, 308f }) S(Amber, Mathf.Cos(a * Mathf.Deg2Rad) * 0.6f, 0.52f, Mathf.Sin(a * Mathf.Deg2Rad) * 0.54f, 0.26f, 0.2f, 0.26f);
                S(skin, -0.98f, 0.36f, -0.1f, 0.56f, 0.52f, 0.5f);
                S(Void, -1.12f, 0.46f, -0.3f, 0.09f, 0.13f, 0.08f);
                foreach (float x in new[] { -0.5f, 0.5f }) { S(skin, x, 0.04f, -0.5f, 0.36f, 0.34f, 0.36f); S(skin, x, 0.04f, 0.5f, 0.36f, 0.34f, 0.36f); }
                S(skin, 0.84f, 0.16f, 0f, 0.3f, 0.16f, 0.16f);
                return new View { yaw = -16f, pitch = 22f };
            };
        }
    }
}
#endif
