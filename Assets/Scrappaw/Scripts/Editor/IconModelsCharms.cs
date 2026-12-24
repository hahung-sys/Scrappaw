#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Editor
{
    /// <summary>The feather of the altar and the eight kinds of charm. The three tiers of a charm share its picture.</summary>
    public static partial class IconModels
    {
        private static Material FeatherPale => Mat("featherPale", Color.Lerp(Palette.HeroCream, Palette.CatnipPurple, 0.22f), 0.35f, 0f, 0.12f);
        private static Material FeatherTip => Mat("featherTip", Palette.CatnipPurple, 0.35f, 0f, 0.45f);
        private static Material GlowPurple => Mat("glowPurple", Palette.CatnipPurple, 0.4f, 0f, 1.6f);
        private static Material Leaf => Mat("catnipLeaf", Palette.RarityUncommon * 0.9f, 0.4f);

        private static void AddCharms()
        {
            _makers["spirit_feather"] = k =>
            {
                P(FeatherPale, 0f, 0.06f, Vane(-0.62f, 1f), 0.02f);
                P(FeatherTip, 0f, 0.08f, Vane(0.42f, 0.82f), 0.02f);
                k.Tube(White, 0.036f, new Vector3(-0.1f, -1.3f, -0.03f), new Vector3(0.02f, -0.6f, -0.05f), new Vector3(0.05f, 0.2f, -0.05f), new Vector3(0f, 1.12f, -0.04f));
                for (int i = 0; i < 5; i++) // barbs
                    foreach (int s in new[] { -1, 1 })
                    {
                        float y = -0.4f + i * 0.28f;
                        C(FeatherTip, 0.04f, y, -0.045f, 0.04f + s * 0.3f, y + 0.22f, -0.04f, 0.014f, 0.008f, 8);
                    }
                S(GlowPurple, -0.62f, 0.62f, -0.1f, 0.15f, 0.15f, 0.15f);
                S(GlowPurple, 0.66f, -0.34f, -0.1f, 0.12f, 0.12f, 0.12f);
                S(GlowPurple, -0.5f, -0.56f, -0.1f, 0.09f, 0.09f, 0.09f);
                return new View { yaw = -16f, pitch = 10f, roll = -32f };
            };
            _makers["charm_wind"] = k =>
            {
                Amulet(k, Teal);
                Gust(-0.62f, 0.2f, 0.62f, 0.2f, 1f);
                Gust(-0.5f, -0.06f, 0.72f, 0.16f, -1f);
                B(White, -0.36f, 0.42f, -0.12f, 0.34f, 0.1f, 0.07f, 0.03f);
                B(White, -0.42f, -0.38f, -0.12f, 0.3f, 0.1f, 0.07f, 0.03f);
                return Front;
            };
            _makers["charm_steel"] = k =>
            {
                Amulet(k, Navy);
                P(Steel, -0.12f, 0.1f, Crest(1f), 0.03f);
                P(Iron, -0.18f, 0.06f, Crest(0.74f), 0.02f);
                B(Steel, 0f, -0.02f, -0.22f, 0.11f, 0.78f, 0.05f, 0.02f);
                B(Steel, 0f, 0.1f, -0.22f, 0.6f, 0.11f, 0.05f, 0.02f);
                foreach (int s in new[] { -1, 1 }) S(Brass, s * 0.42f, 0.36f, -0.18f, 0.1f, 0.1f, 0.06f);
                return Front;
            };
            _makers["charm_steady"] = k =>
            {
                Amulet(k, Red);
                Paw(White, 0f, -0.05f, -0.12f, 0.98f);
                return Front;
            };
            _makers["charm_wolf"] = k =>
            {
                Amulet(k, Purple);
                var moon = Arc(new List<Vector2>(), 0f, 0.02f, 0.68f, 60f, 300f, 22);
                Arc(moon, 0.2f, 0.02f, 0.56f, 286f, 74f, 18);
                P(Gold, -0.1f, 0.06f, moon, 0.02f);
                P(Gunmetal, -0.17f, 0.1f, 0.16f, -0.62f, 0.36f, -0.4f, 0.56f, -0.3f, 0.52f, -0.02f, 0.56f, 0.42f, 0.32f, 0.2f, 0.16f, 0.22f, 0f, 0.2f, -0.24f, 0.42f, -0.2f, -0.02f, -0.24f, -0.3f, -0.04f, -0.4f);
                P(White, -0.23f, 0.04f, 0.16f, -0.58f, 0.28f, -0.4f, 0.16f, -0.12f, 0.04f, -0.4f);
                S(Black, 0.16f, -0.5f, -0.27f, 0.12f, 0.09f, 0.07f);
                S(GlowBlue, 0.0f, -0.08f, -0.24f, 0.13f, 0.09f, 0.05f);
                S(GlowBlue, 0.32f, -0.08f, -0.24f, 0.13f, 0.09f, 0.05f);
                return Front;
            };
            _makers["charm_claw"] = k =>
            {
                Amulet(k, Orange);
                for (int i = -1; i <= 1; i++)
                    P(White, -0.12f, 0.08f, i * 0.33f + 0.2f, 0.56f - Mathf.Abs(i) * 0.1f, i * 0.33f + 0.13f, 0.04f, i * 0.33f - 0.2f, -0.56f + Mathf.Abs(i) * 0.1f, i * 0.33f - 0.05f, 0.04f);
                return Front;
            };
            _makers["charm_catnip"] = k =>
            {
                Amulet(k, Mat("catnipPlate", Palette.PropAwningSage * 0.62f, 0.4f));
                C(Leaf, 0f, -0.66f, -0.13f, 0f, 0.1f, -0.13f, 0.035f);
                P(Leaf, -0.12f, 0.08f, Serrated(0f, -0.1f, 0.78f, 90f), 0.02f);
                P(Leaf, -0.14f, 0.07f, Serrated(0f, -0.38f, 0.58f, 28f), 0.02f);
                P(Leaf, -0.14f, 0.07f, Serrated(0f, -0.38f, 0.58f, 152f), 0.02f);
                foreach (var p in new[] { new Vector2(-0.34f, 0.3f), new Vector2(0.36f, 0.34f), new Vector2(-0.42f, 0.1f), new Vector2(0.44f, 0.12f), new Vector2(-0.28f, 0.48f) })
                    S(GlowPurple, p.x, p.y, -0.14f, 0.15f, 0.15f, 0.1f);
                return Front;
            };
            _makers["charm_turtle"] = k =>
            {
                Amulet(k, Blue);
                foreach (int s in new[] { -1, 1 })
                {
                    S(Gold, s * 0.42f, 0.26f, -0.12f, 0.3f, 0.22f, 0.14f);
                    S(Gold, s * 0.38f, -0.36f, -0.12f, 0.26f, 0.2f, 0.14f);
                    S(Black, s * 0.07f, 0.6f, -0.24f, 0.05f, 0.06f, 0.04f);
                }
                S(Gold, 0f, 0.52f, -0.14f, 0.3f, 0.34f, 0.22f);
                S(Brass, 0f, -0.06f, -0.12f, 0.88f, 0.96f, 0.36f);
                R(Bronze, 0f, -0.06f, -0.14f, Vector3.forward, 0.42f, 0.05f);
                C(Bronze, 0f, -0.06f, -0.25f, 0f, -0.06f, -0.325f, 0.17f, -1f, 6);
                for (int i = 0; i < 6; i++)
                {
                    Vector3 d = Quaternion.Euler(0f, 0f, i * 60f) * Vector3.right;
                    C(Bronze, d.x * 0.17f, d.y * 0.17f - 0.06f, -0.3f, d.x * 0.4f, d.y * 0.4f - 0.06f, -0.2f, 0.026f);
                }
                return Front;
            };
            _makers["charm_hunter"] = k =>
            {
                Amulet(k, Olive);
                var bow = Arc(new List<Vector2>(), -0.28f, 0f, 0.74f, -62f, 62f, 18);
                Arc(bow, -0.34f, 0f, 0.68f, 60f, -60f, 18);
                P(Wood, -0.12f, 0.09f, bow, 0.02f);
                C(White, 0.07f, 0.63f, -0.13f, 0.07f, -0.63f, -0.13f, 0.016f);
                C(TanDark, -0.62f, 0f, -0.18f, 0.6f, 0f, -0.18f, 0.034f);
                P(Steel, -0.18f, 0.08f, 0.52f, 0.14f, 0.52f, -0.14f, 0.82f, 0f);
                foreach (int s in new[] { -1, 1 }) P(Red, -0.18f, 0.05f, -0.68f, s * 0.18f, -0.44f, s * 0.18f, -0.34f, s * 0.02f, -0.58f, s * 0.02f);
                return Front;
            };
        }

        /// <summary>Round enamel plate in a brass rim, on a short red cord with a tassel.</summary>
        private static void Amulet(PropKit k, Material plate)
        {
            C(plate, 0f, 0f, 0.07f, 0f, 0f, -0.08f, 0.84f, -1f, 40);
            R(Brass, 0f, 0f, -0.02f, Vector3.forward, 0.85f, 0.09f);
            R(Brass, 0f, 0f, -0.08f, Vector3.forward, 0.72f, 0.018f);
            R(Red, 0f, 1.04f, 0.02f, Vector3.forward, 0.13f, 0.045f);
            S(Gold, 0f, 0.93f, 0f, 0.24f, 0.16f, 0.24f);
            C(Red, 0f, -0.9f, 0f, 0f, -1.16f, 0f, 0.1f, 0.17f);
            R(Gold, 0f, -0.96f, 0f, Vector3.up, 0.11f, 0.03f);
        }

        /// <summary>A line of wind that curls up at its end.</summary>
        private static void Gust(float x, float y, float length, float radius, float up)
        {
            const float w = 0.1f;
            B(White, x + length * 0.5f, y, -0.12f, length, w, 0.07f, 0.03f);
            float cx = x + length - 0.02f, cy = y + up * radius;
            var pts = Arc(new List<Vector2>(), cx, cy, radius + w * 0.5f, -90f * up, 150f * up, 14);
            Arc(pts, cx, cy, radius - w * 0.5f, 150f * up, -90f * up, 14);
            if (up < 0f) pts.Reverse();
            P(White, -0.12f, 0.07f, pts, 0.02f);
        }

        private static List<Vector2> Crest(float s)
        {
            var half = new[] { new Vector2(0f, -0.68f), new Vector2(0.34f, -0.42f), new Vector2(0.54f, -0.04f), new Vector2(0.56f, 0.48f), new Vector2(0.28f, 0.46f), new Vector2(0f, 0.58f) };
            var pts = new List<Vector2>();
            foreach (Vector2 p in half) pts.Add(p * s);
            for (int i = half.Length - 2; i > 0; i--) pts.Add(new Vector2(-half[i].x, half[i].y) * s);
            return pts;
        }

        /// <summary>Leaf with a toothed edge that grows from a point along an angle.</summary>
        private static List<Vector2> Serrated(float x, float y, float length, float angle)
        {
            const int teeth = 5;
            var right = new List<Vector2>();
            for (int i = 0; i < teeth; i++)
            {
                float t = (i + 0.2f) / teeth, u = (i + 0.9f) / teeth;
                right.Add(new Vector2(t * length, -Mathf.Sin(Mathf.Pow(t, 0.7f) * Mathf.PI) * length * 0.27f - 0.02f));
                right.Add(new Vector2(u * length - length * 0.05f, -Mathf.Sin(Mathf.Pow(u, 0.7f) * Mathf.PI) * length * 0.36f - 0.02f));
            }
            var pts = new List<Vector2> { Vector2.zero };
            pts.AddRange(right);
            pts.Add(new Vector2(length, 0f));
            for (int i = right.Count - 1; i >= 0; i--) pts.Add(new Vector2(right[i].x, -right[i].y));
            Quaternion turn = Quaternion.Euler(0f, 0f, angle);
            for (int i = 0; i < pts.Count; i++) pts[i] = (Vector2)(turn * pts[i]) + new Vector2(x, y);
            return pts;
        }

        /// <summary>Soft outline of a feather between two heights, with a few splits along its edges.</summary>
        private static List<Vector2> Vane(float from, float to)
        {
            const int steps = 16;
            var right = new List<Vector2>();
            var left = new List<Vector2>();
            for (int i = 0; i <= steps; i++)
            {
                float y = Mathf.Lerp(from, to, i / (float)steps), t = Mathf.InverseLerp(-0.72f, 1.18f, y);
                float w = Mathf.Sin(Mathf.Pow(t, 0.75f) * Mathf.PI) * 0.46f, bend = Mathf.Sin(t * Mathf.PI) * 0.06f;
                right.Add(new Vector2(bend + w * (i % 6 == 4 ? 0.74f : 1f), y));
                left.Add(new Vector2(bend - w * 0.86f * (i % 5 == 3 ? 0.76f : 1f), y));
            }
            left.Reverse();
            right.AddRange(left);
            return right;
        }
    }
}
#endif
