#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace Scrappaw.Editor
{
    /// <summary>Additional models for forest-specific items.</summary>
    public static partial class IconModels
    {
        private static void AddForestItems2()
        {
            _makers["bear_trap"] = k =>
            {
                // Forged iron cross-frame, hinge posts and leaf spring.
                B(Iron, 0.10f, 0.06f, 0f, 2.02f, 0.09f, 0.16f, 0.02f);
                B(Iron, 0f, 0.05f, 0f, 0.18f, 0.08f, 1.48f, 0.02f);
                for (int s = -1; s <= 1; s += 2)
                {
                    B(Gunmetal, s * 0.82f, 0.15f, 0f, 0.16f, 0.22f, 0.22f, 0.025f);
                    C(Steel, s * 0.70f, 0.18f, 0f, s * 0.94f, 0.18f, 0f, 0.055f, -1f, 16);
                    R(Bronze, s * 0.82f, 0.18f, 0f, Vector3.right, 0.075f, 0.022f);
                }
                B(Iron, 1.16f, 0.08f, 0f, 0.66f, 0.05f, 0.14f, 0.012f, 4f);
                B(Steel, 1.15f, 0.22f, 0f, 0.64f, 0.05f, 0.14f, 0.012f, -10f);
                R(Iron, 1.48f, 0.15f, 0f, Vector3.forward, 0.10f, 0.036f);
                R(Steel, 0.86f, 0.20f, 0f, Vector3.up, 0.12f, 0.03f);
                B(Gunmetal, 0f, 0.13f, 0.68f, 0.16f, 0.18f, 0.10f, 0.015f);
                B(Steel, 0f, 0.17f, 0.44f, 0.08f, 0.05f, 0.46f, 0.01f);

                // Central pressure pan with raised rim, wear ring and brass rivet.
                C(Gunmetal, 0f, 0.08f, 0f, 0f, 0.20f, 0f, 0.07f, -1f, 14);
                C(Iron, 0f, 0.19f, 0f, 0f, 0.25f, 0f, 0.42f, 0.40f, 32);
                R(Steel, 0f, 0.245f, 0f, Vector3.up, 0.39f, 0.024f);
                R(Bronze, 0f, 0.252f, 0f, Vector3.up, 0.26f, 0.016f);
                C(Brass, 0f, 0.24f, 0f, 0f, 0.28f, 0f, 0.065f, -1f, 16);
                B(Gunmetal, 0f, 0.25f, 0f, 0.66f, 0.022f, 0.045f, 0.006f);
                B(Gunmetal, 0f, 0.25f, 0f, 0.045f, 0.022f, 0.66f, 0.006f);

                // Half-open semicircular steel jaws with prominent interlocking saw teeth.
                var jawArc = Arc(new List<Vector2>(), 0f, 0f, 0.80f, 0f, 180f, 16);
                Arc(jawArc, 0f, 0f, 0.65f, 180f, 0f, 16);
                for (int side = -1; side <= 1; side += 2)
                {
                    k.At(new Vector3(0f, 0.18f, 0f), Quaternion.Euler(side * 44f, 0f, 0f));
                    P(Steel, 0f, 0.11f, jawArc, 0.018f);
                    for (int h = -1; h <= 1; h += 2)
                        B(Iron, h * 0.73f, 0.04f, 0f, 0.16f, 0.12f, 0.14f, 0.02f);
                    B(Bronze, side * 0.34f, 0.65f, side * 0.056f, 0.22f, 0.09f, 0.02f, 0.006f, side * -28f);
                    for (int t = 0; t < 8; t++)
                    {
                        float ang = (18f + t * 20.5f + side * 3f) * Mathf.Deg2Rad;
                        float cx = Mathf.Cos(ang), cy = Mathf.Sin(ang);
                        Vector3 root = new Vector3(cx * 0.72f, cy * 0.72f, -side * 0.02f);
                        Vector3 tip = new Vector3(cx * 0.68f, cy * 0.68f, -side * 0.25f);
                        k.Cyl(Steel, root, tip, 0.072f, 0.012f, 4, 0.006f);
                    }
                }
                k.At(0f, 0f, 0f);

                // Swivel ring and linked iron chain running to the ground stake.
                R(Iron, -0.96f, 0.16f, 0f, Vector3.forward, 0.10f, 0.032f);
                Vector3[] chain =
                {
                    new Vector3(-1.07f, 0.12f, -0.09f), new Vector3(-1.17f, 0.08f, -0.22f),
                    new Vector3(-1.24f, 0.08f, -0.36f), new Vector3(-1.30f, 0.09f, -0.50f),
                    new Vector3(-1.35f, 0.14f, -0.64f), new Vector3(-1.40f, 0.22f, -0.75f)
                };
                for (int i = 0; i < chain.Length; i++)
                {
                    Vector3 dir = i + 1 < chain.Length ? (chain[i + 1] - chain[i]).normalized : (chain[i] - chain[i - 1]).normalized;
                    Vector3 axis = i % 2 == 0 ? Vector3.up : Vector3.Cross(Vector3.up, dir).normalized;
                    R(i % 2 == 0 ? Iron : Gunmetal, chain[i].x, chain[i].y, chain[i].z, axis, 0.092f, 0.030f);
                }

                // Heavy angled anchor stake with hammered head and chain loop.
                k.At(new Vector3(-1.48f, 0.02f, -0.84f), Quaternion.Euler(10f, 0f, 14f));
                C(Iron, 0f, -0.24f, 0f, 0f, 0.04f, 0f, 0.018f, 0.095f, 10);
                C(Gunmetal, 0f, 0.02f, 0f, 0f, 0.76f, 0f, 0.095f, 0.085f, 6);
                C(Bronze, 0f, 0.36f, 0f, 0f, 0.48f, 0f, 0.098f, -1f, 6);
                C(Steel, 0f, 0.74f, 0f, 0f, 0.83f, 0f, 0.125f, 0.105f, 12);
                R(Steel, 0.09f, 0.24f, 0.05f, new Vector3(0.4f, 0.2f, 1f).normalized, 0.105f, 0.030f);
                k.At(0f, 0f, 0f);

                return new View { yaw = -24f, pitch = 32f };
            };

            _makers["gas_mask"] = k =>
            {
                // Molded black rubber facepiece shell and seal flange.
                S(Rubber, 0f, 0.30f, 0.06f, 1.12f, 1.02f, 0.92f);
                S(Rubber, 0f, -0.18f, -0.02f, 0.94f, 0.92f, 0.88f);
                for (int s = -1; s <= 1; s += 2)
                    S(Black, s * 0.38f, -0.04f, 0.06f, 0.42f, 0.56f, 0.54f);
                B(Black, 0f, 0.26f, -0.34f, 0.18f, 0.34f, 0.20f, 0.07f);
                B(Polymer, 0f, 0.62f, -0.22f, 0.34f, 0.12f, 0.16f, 0.04f);
                R(Black, 0f, 0.06f, 0.36f, Vector3.forward, 0.50f, 0.095f);

                // Front snout, voice emitter grille and chin exhale valve.
                k.At(new Vector3(0f, -0.26f, -0.34f), Quaternion.Euler(14f, 0f, 0f));
                C(Rubber, 0f, 0f, 0.06f, 0f, 0f, -0.24f, 0.28f, 0.22f, 24);
                C(Gunmetal, 0f, 0f, -0.21f, 0f, 0f, -0.33f, 0.23f, 0.21f, 26);
                R(Steel, 0f, 0f, -0.325f, Vector3.forward, 0.20f, 0.022f);
                C(Void, 0f, 0f, -0.31f, 0f, 0f, -0.34f, 0.175f, -1f, 24);
                for (int i = -1; i <= 1; i++)
                    B(Steel, 0f, i * 0.075f, -0.345f, 0.28f - Mathf.Abs(i) * 0.06f, 0.026f, 0.022f, 0.006f);
                C(Polymer, 0f, -0.22f, -0.14f, 0f, -0.32f, -0.16f, 0.12f, 0.10f, 18);
                R(Brass, 0f, -0.29f, -0.155f, Vector3.up, 0.10f, 0.018f);
                k.At(0f, 0f, 0f);

                // Two large round blue-green eyepieces in steel clamp rims.
                for (int s = -1; s <= 1; s += 2)
                {
                    k.At(new Vector3(s * 0.30f, 0.24f, -0.32f), Quaternion.Euler(-4f, -s * 18f, 0f));
                    C(Black, 0f, 0f, 0.14f, 0f, 0f, -0.09f, 0.29f, 0.275f, 28);
                    H(Gunmetal, 0f, 0f, 0.02f, 0f, 0f, -0.14f, 0.285f, 0.22f);
                    R(Steel, 0f, 0f, -0.135f, Vector3.forward, 0.255f, 0.024f);
                    B(Steel, s * 0.18f, 0.21f, -0.08f, 0.09f, 0.07f, 0.08f, 0.015f, -s * 38f);
                    S(Teal, 0f, 0f, -0.095f, 0.44f, 0.44f, 0.13f);
                    R(Green, 0f, 0f, -0.12f, Vector3.forward, 0.205f, 0.015f);
                    S(White, -0.075f, 0.085f, -0.158f, 0.095f, 0.055f, 0.022f);
                    S(White, -0.115f, 0.025f, -0.150f, 0.042f, 0.042f, 0.020f);
                }

                // Twin olive filter canisters mounted on the lower cheeks.
                for (int s = -1; s <= 1; s += 2)
                {
                    k.At(new Vector3(s * 0.41f, -0.28f, -0.20f), Quaternion.Euler(12f, -s * 46f, 0f));
                    C(Gunmetal, 0f, 0f, 0.06f, 0f, 0f, -0.18f, 0.165f, 0.155f, 22);
                    R(Black, 0f, 0f, -0.05f, Vector3.forward, 0.175f, 0.026f);
                    C(Olive, 0f, 0f, -0.16f, 0f, 0f, -0.56f, 0.295f, 0.285f, 28);
                    R(OliveDark, 0f, 0f, -0.24f, Vector3.forward, 0.295f, 0.022f);
                    R(OliveDark, 0f, 0f, -0.46f, Vector3.forward, 0.290f, 0.022f);
                    C(Amber, 0f, 0f, -0.32f, 0f, 0f, -0.38f, 0.302f, -1f, 28);
                    H(OliveDark, 0f, 0f, -0.53f, 0f, 0f, -0.585f, 0.285f, 0.20f);
                    C(Void, 0f, 0f, -0.54f, 0f, 0f, -0.575f, 0.21f, -1f, 24);
                    C(OliveDark, 0f, 0f, -0.55f, 0f, 0f, -0.59f, 0.075f, -1f, 18);
                    for (int i = 0; i < 3; i++)
                        B(Olive, 0f, 0f, -0.575f, 0.42f, 0.036f, 0.024f, 0.006f, i * 60f);
                }
                k.At(0f, 0f, 0f);

                // Five-point head harness straps, rear cradle pad and buckles.
                P(Polymer, 0.88f, 0.07f, RoundRect(0f, 0.16f, 0.48f, 0.42f, 0.12f), 0.025f);
                k.Tube(Polymer, 0.044f, new Vector3(0f, 0.68f, -0.02f), new Vector3(0f, 0.86f, 0.40f),
                    new Vector3(0f, 0.62f, 0.78f), new Vector3(0f, 0.34f, 0.88f));
                B(Steel, 0f, 0.72f, 0.02f, 0.14f, 0.07f, 0.10f, 0.015f);
                for (int s = -1; s <= 1; s += 2)
                {
                    k.Tube(Polymer, 0.042f, new Vector3(s * 0.50f, 0.36f, 0.10f), new Vector3(s * 0.62f, 0.34f, 0.54f),
                        new Vector3(s * 0.46f, 0.28f, 0.82f), new Vector3(s * 0.20f, 0.24f, 0.88f));
                    k.Tube(Polymer, 0.042f, new Vector3(s * 0.44f, -0.18f, 0.18f), new Vector3(s * 0.56f, -0.12f, 0.58f),
                        new Vector3(s * 0.42f, 0f, 0.82f), new Vector3(s * 0.20f, 0.04f, 0.88f));
                    B(Steel, s * 0.52f, 0.36f, 0.12f, 0.07f, 0.13f, 0.10f, 0.015f);
                    B(Brass, s * 0.46f, -0.18f, 0.20f, 0.07f, 0.12f, 0.10f, 0.015f);
                }

                return new View { yaw = -24f, pitch = 16f };
            };

            _makers["coin_pouch"] = k =>
            {
                void Coin(Vector3 pos, Quaternion rot, float r)
                {
                    k.At(pos, rot);
                    C(Gold, 0f, 0f, r * 0.16f, 0f, 0f, -r * 0.16f, r, -1f, 32);
                    R(Gold, 0f, 0f, -r * 0.145f, Vector3.forward, r * 0.89f, r * 0.075f);
                    R(Brass, 0f, 0f, -r * 0.16f, Vector3.forward, r * 0.74f, r * 0.025f);
                    Paw(Bronze, 0f, -r * 0.04f, -r * 0.13f, r * 1.05f);
                    k.At(0f, 0f, 0f);
                }

                // Plump bulging burlap pouch belly with stitched patch and seam.
                k.Lump(Tan, new Vector3(0f, 0.54f, 0.20f), new Vector3(1.36f, 1.06f, 1.24f), 4.2f, 0.065f, 18);
                S(TanDark, 0f, 0.18f, 0.20f, 1.22f, 0.36f, 1.12f);
                for (int i = 0; i < 4; i++)
                {
                    float a = (45f + i * 90f) * Mathf.Deg2Rad;
                    S(Tan, Mathf.Cos(a) * 0.34f, 0.34f, 0.20f + Mathf.Sin(a) * 0.30f, 0.68f, 0.52f, 0.64f);
                }
                k.At(new Vector3(-0.34f, 0.48f, -0.34f), Quaternion.Euler(14f, 28f, -8f));
                B(TanDark, 0f, 0f, 0f, 0.34f, 0.28f, 0.05f, 0.018f);
                for (int s = -1; s <= 1; s += 2)
                {
                    B(Cream, s * 0.14f, 0f, -0.028f, 0.055f, 0.026f, 0.018f, 0.004f);
                    B(Cream, 0f, s * 0.11f, -0.028f, 0.026f, 0.055f, 0.018f, 0.004f);
                }
                k.At(0f, 0f, 0f);
                k.Tube(TanDark, 0.032f, new Vector3(0.62f, 0.26f, 0.22f), new Vector3(0.67f, 0.56f, 0.20f),
                    new Vector3(0.46f, 0.88f, 0.20f));

                // Cinched neck, double red drawstring cord, bow and dangling cord ends.
                C(TanDark, 0f, 0.90f, 0.20f, 0f, 1.10f, 0.20f, 0.45f, 0.38f, 26);
                R(Red, 0f, 0.99f, 0.20f, Vector3.up, 0.42f, 0.055f);
                R(Red, 0f, 1.07f, 0.20f, Vector3.up, 0.40f, 0.052f);
                S(Red, 0f, 1.03f, -0.21f, 0.18f, 0.15f, 0.14f);
                R(Red, -0.14f, 1.04f, -0.23f, new Vector3(0.25f, 0.2f, 1f).normalized, 0.11f, 0.038f);
                R(Red, 0.14f, 1.04f, -0.23f, new Vector3(-0.25f, 0.2f, 1f).normalized, 0.11f, 0.038f);
                k.Tube(Red, 0.036f, new Vector3(-0.04f, 1.00f, -0.24f), new Vector3(-0.18f, 0.78f, -0.38f),
                    new Vector3(-0.24f, 0.56f, -0.44f));
                k.Tube(Red, 0.036f, new Vector3(0.04f, 1.00f, -0.24f), new Vector3(0.16f, 0.76f, -0.40f),
                    new Vector3(0.22f, 0.58f, -0.45f));
                S(Brass, -0.24f, 0.53f, -0.44f, 0.09f, 0.10f, 0.09f);
                S(Brass, 0.22f, 0.55f, -0.45f, 0.09f, 0.10f, 0.09f);

                // Flared pleated cloth mouth parted at the front to reveal paw coins inside.
                C(Void, 0f, 1.02f, 0.20f, 0f, 1.16f, 0.20f, 0.35f, -1f, 22);
                for (int i = 0; i < 8; i++)
                {
                    float deg = i * 45f;
                    float a = deg * Mathf.Deg2Rad;
                    bool frontGap = i == 6;
                    float h = frontGap ? 0.16f : 0.36f + (i % 2) * 0.05f;
                    float tilt = frontGap ? 52f : 26f + (i % 2) * 6f;
                    Vector3 pos = new Vector3(Mathf.Cos(a) * 0.38f, 1.12f + h * 0.38f, 0.20f + Mathf.Sin(a) * 0.38f);
                    Quaternion rot = Quaternion.Euler(0f, 90f - deg, 0f) * Quaternion.Euler(tilt, 0f, 0f);
                    k.Box(i % 2 == 0 ? Tan : TanDark, pos, new Vector3(0.32f, h, 0.085f), 0.035f, rot);
                }

                // Gold paw coins peeking out of the open pouch mouth.
                Coin(new Vector3(-0.14f, 1.24f, 0.06f), Quaternion.Euler(14f, 16f, -12f), 0.23f);
                Coin(new Vector3(0.14f, 1.29f, 0.14f), Quaternion.Euler(18f, -18f, 14f), 0.23f);
                Coin(new Vector3(-0.02f, 1.38f, 0.26f), Quaternion.Euler(26f, 4f, -6f), 0.22f);
                Coin(new Vector3(0.22f, 1.18f, 0f), Quaternion.Euler(42f, -28f, 18f), 0.21f);

                // Three gold paw coins lying in front of the pouch.
                Coin(new Vector3(-0.42f, 0.045f, -0.58f), Quaternion.Euler(90f, 22f, 0f), 0.27f);
                Coin(new Vector3(0.06f, 0.085f, -0.70f), Quaternion.Euler(78f, -14f, 10f), 0.27f);
                Coin(new Vector3(0.45f, 0.24f, -0.44f), Quaternion.Euler(34f, -24f, 0f), 0.27f);

                return new View { yaw = -18f, pitch = 24f };
            };
        }
    }
}
#endif
