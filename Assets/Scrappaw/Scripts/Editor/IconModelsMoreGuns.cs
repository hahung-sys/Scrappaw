#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Editor
{
    /// <summary>Models of the second batch of guns, their rounds and the parts of the legendary ones.</summary>
    public static partial class IconModels
    {
        private static readonly View PartView = new View { yaw = -20f, pitch = 14f, roll = 34f };

        private static Material WoodRed => Mat("woodRed", Color.Lerp(Palette.PropCrateWood, Palette.WallBrick, 0.55f) * 1.05f, 0.45f);

        private static void Bipod(float x, float y, float lean = 0.18f, float len = 0.62f)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                _k.Tube(Gunmetal, 0.032f, new Vector3(x, y, side * 0.05f), new Vector3(x + lean, y - len, side * 0.27f));
                S(Rubber, x + lean, y - len, side * 0.27f, 0.1f, 0.07f, 0.1f);
            }
        }

        /// <summary>Square muzzle brake of the Barrett, shared by the gun and its barrel part.</summary>
        private static void BarrettBrake(float x, float y, float s)
        {
            B(Black, x, y, 0f, 0.34f * s, 0.28f * s, 0.26f * s, 0.03f * s);
            for (int i = 0; i < 2; i++) B(Void, x + (i * 0.13f - 0.07f) * s, y, -0.128f * s, 0.055f * s, 0.17f * s, 0.02f * s, 0f);
        }

        /// <summary>Row of large holes in the handguard, on the side that faces the viewer.</summary>
        private static void BarrettHoles(int count, float x, float step, float y, float z, float r)
        {
            for (int i = 0; i < count; i++) C(Void, x + i * step, y, z + 0.01f, x + i * step, y, z - 0.01f, r);
        }

        private static void AddMoreGuns()
        {
            _makers["gun_m1911"] = k =>
            {
                Barrel(0.84f, 0.98f, 0.29f, 0.075f);
                C(Void, 0.94f, 0.29f, 0f, 0.985f, 0.29f, 0f, 0.045f);
                P(Steel, 0f, 0.26f, -0.9f, 0.14f, 0.92f, 0.14f, 0.92f, 0.37f, 0.86f, 0.44f, -0.86f, 0.44f, -0.9f, 0.4f);
                C(Gunmetal, 0.5f, 0.12f, 0f, 0.95f, 0.12f, 0f, 0.075f);
                for (int i = 0; i < 6; i++) B(Iron, -0.8f + i * 0.055f, 0.29f, -0.132f, 0.025f, 0.24f, 0.02f, 0f, -8f);
                B(Black, 0.12f, 0.38f, -0.11f, 0.38f, 0.11f, 0.06f, 0.01f);
                P(Steel, 0f, 0.21f, -0.88f, 0.14f, -0.98f, 0.06f, -0.84f, -0.06f, -0.98f, -0.88f, -0.56f, -0.94f, -0.38f, -0.18f, 0f, -0.06f, 0.92f, 0f, 0.92f, 0.14f);
                foreach (float side in new[] { -1f, 1f }) P(WoodRed, side * 0.115f, 0.05f, -0.8f, -0.12f, -0.92f, -0.8f, -0.62f, -0.86f, -0.46f, -0.2f);
                S(Brass, -0.7f, -0.26f, -0.145f, 0.07f, 0.07f, 0.03f);
                S(Brass, -0.78f, -0.7f, -0.145f, 0.07f, 0.07f, 0.03f);
                P(Iron, 0f, 0.07f, -0.92f, 0.26f, -1.1f, 0.42f, -1.03f, 0.48f, -0.86f, 0.36f);
                Trigger(-0.18f, -0.08f, 0.44f, 0.3f);
                B(Black, -0.8f, 0.47f, 0f, 0.1f, 0.06f, 0.14f, 0.01f);
                B(Black, 0.82f, 0.46f, 0f, 0.07f, 0.06f, 0.04f, 0.01f);
                return ShortGun;
            };
            _makers["gun_python"] = k =>
            {
                C(Gunmetal, 0.1f, 0.32f, 0f, 1.3f, 0.32f, 0f, 0.1f);
                C(Void, 1.26f, 0.32f, 0f, 1.31f, 0.32f, 0f, 0.055f);
                P(Gunmetal, 0f, 0.15f, 0.12f, 0.24f, 1.24f, 0.2f, 1.28f, 0.1f, 0.12f, 0.06f);
                B(Gunmetal, 0.7f, 0.47f, 0f, 1.14f, 0.06f, 0.1f, 0.01f);
                for (int i = 0; i < 4; i++) B(Void, 0.32f + i * 0.24f, 0.43f, -0.045f, 0.13f, 0.045f, 0.02f, 0.01f);
                P(Red, 0f, 0.05f, 1.12f, 0.49f, 1.27f, 0.49f, 1.25f, 0.6f, 1.2f, 0.6f);
                P(Gunmetal, 0f, 0.18f, -0.52f, 0.5f, 0.16f, 0.5f, 0.16f, 0.04f, -0.1f, -0.06f, -0.5f, -0.06f, -0.72f, 0.2f);
                C(Steel, -0.36f, 0.25f, 0f, 0.09f, 0.25f, 0f, 0.225f);
                for (int i = 0; i < 6; i++)
                {
                    float a = (i * 60f + 30f) * Mathf.Deg2Rad;
                    C(Void, -0.12f, 0.25f + Mathf.Sin(a) * 0.225f, Mathf.Cos(a) * 0.225f, 0.1f, 0.25f + Mathf.Sin(a) * 0.225f, Mathf.Cos(a) * 0.225f, 0.04f);
                }
                P(Iron, 0f, 0.07f, -0.56f, 0.36f, -0.78f, 0.56f, -0.7f, 0.62f, -0.46f, 0.48f);
                P(WoodRed, 0f, 0.27f, -0.5f, 0.02f, -0.72f, 0.18f, -0.84f, -0.02f, -0.8f, -0.3f, -1.1f, -0.86f, -0.98f, -0.98f, -0.7f, -0.94f, -0.5f, -0.44f, -0.36f, -0.12f);
                C(Gold, -0.68f, -0.3f, -0.13f, -0.68f, -0.3f, -0.155f, 0.06f);
                Trigger(-0.2f, -0.05f, 0.42f, 0.3f);
                return ShortGun;
            };
            _makers["gun_glock18"] = k =>
            {
                Barrel(0.8f, 1.16f, 0.27f, 0.075f);
                for (int i = 0; i < 3; i++) B(Void, 0.95f + i * 0.08f, 0.34f, 0f, 0.035f, 0.03f, 0.09f, 0f);
                P(Tan, 0f, 0.27f, -0.92f, 0.12f, 0.88f, 0.12f, 0.88f, 0.36f, 0.82f, 0.43f, -0.88f, 0.43f, -0.92f, 0.38f);
                for (int i = 0; i < 6; i++) B(TanDark, -0.8f + i * 0.07f, 0.28f, -0.135f, 0.03f, 0.24f, 0.02f, 0f);
                for (int i = 0; i < 3; i++) B(Void, 0.42f + i * 0.13f, 0.4f, -0.1f, 0.08f, 0.1f, 0.08f, 0.01f);
                B(Black, 0.08f, 0.37f, -0.11f, 0.32f, 0.12f, 0.06f, 0.01f);
                P(Polymer, 0f, 0.23f, -0.88f, 0.13f, -0.8f, -0.02f, -1.0f, -0.78f, -0.56f, -0.86f, -0.4f, -0.22f, -0.02f, -0.1f, 0.84f, -0.04f, 0.84f, 0.13f);
                P(Black, 0f, 0.17f, -0.96f, -0.76f, -1.13f, -1.42f, -0.76f, -1.5f, -0.6f, -0.84f);
                B(Black, -0.94f, -1.47f, 0f, 0.44f, 0.08f, 0.21f, 0.02f, -12f);
                S(Red, -0.66f, 0.3f, -0.14f, 0.08f, 0.08f, 0.04f);
                P(Black, 0f, 0.12f, 0.3f, -0.05f, 0.72f, -0.05f, 0.68f, -0.16f, 0.34f, -0.16f);
                Trigger(-0.17f, -0.1f, 0.46f, 0.32f);
                B(Black, -0.82f, 0.46f, 0f, 0.1f, 0.07f, 0.18f, 0.01f);
                return ShortGun;
            };
            _makers["gun_uzi"] = k =>
            {
                P(Gunmetal, 0f, 0.28f, -0.82f, 0.36f, -0.82f, 0.02f, 0.92f, 0.02f, 0.92f, 0.36f);
                B(Iron, 0.05f, 0.31f, -0.15f, 1.5f, 0.04f, 0.02f, 0.01f);
                C(Black, 0.1f, 0.38f, 0f, 0.1f, 0.48f, 0f, 0.07f);
                B(Gunmetal, -0.7f, 0.42f, 0f, 0.13f, 0.14f, 0.2f, 0.02f);
                B(Gunmetal, 0.74f, 0.42f, 0f, 0.13f, 0.14f, 0.2f, 0.02f);
                C(Gunmetal, 0.9f, 0.2f, 0f, 1.02f, 0.2f, 0f, 0.12f);
                Barrel(1f, 1.36f, 0.2f, 0.065f);
                C(Void, 1.32f, 0.2f, 0f, 1.365f, 0.2f, 0f, 0.035f);
                P(Polymer, 0f, 0.26f, 0.42f, 0.04f, 0.9f, 0.04f, 0.88f, -0.13f, 0.44f, -0.13f);
                P(Polymer, 0f, 0.25f, -0.2f, 0.04f, 0.16f, 0.04f, 0.13f, -0.66f, -0.21f, -0.66f);
                for (int i = 0; i < 5; i++) B(Black, -0.03f, -0.14f - i * 0.1f, -0.13f, 0.26f, 0.04f, 0.02f, 0f);
                B(Gunmetal, -0.035f, -0.86f, 0f, 0.24f, 0.44f, 0.15f, 0.02f);
                B(Black, -0.035f, -1.09f, 0f, 0.28f, 0.06f, 0.19f, 0.02f);
                Trigger(0.3f, 0.02f, 0.3f, 0.22f);
                k.Tube(Gunmetal, 0.04f, new Vector3(-0.8f, 0.24f, 0f), new Vector3(-1.34f, 0.2f, 0f), new Vector3(-1.4f, -0.3f, 0f));
                k.Tube(Gunmetal, 0.04f, new Vector3(-0.8f, 0.06f, 0f), new Vector3(-1.38f, -0.04f, 0f));
                B(Gunmetal, -1.41f, -0.12f, 0f, 0.07f, 0.54f, 0.2f, 0.02f);
                return LongGun;
            };
            _makers["gun_bizon"] = k =>
            {
                P(Gunmetal, 0f, 0.18f, -0.62f, 0.18f, -0.62f, -0.08f, 0.44f, -0.06f, 0.44f, 0.18f);
                P(Gunmetal, 0f, 0.16f, -0.62f, 0.17f, 0.36f, 0.17f, 0.3f, 0.29f, -0.54f, 0.31f);
                P(Polymer, 0f, 0.2f, 0.42f, 0.24f, 0.42f, 0.02f, 1.04f, 0.04f, 1.04f, 0.24f);
                for (int i = 0; i < 4; i++) B(Void, 0.54f + i * 0.13f, 0.16f, -0.105f, 0.07f, 0.05f, 0.02f, 0.01f);
                Barrel(1.02f, 1.5f, 0.1f, 0.045f);
                C(Gunmetal, 1.4f, 0.1f, 0f, 1.62f, 0.1f, 0f, 0.075f);
                P(Gunmetal, 0f, 0.07f, 1.22f, 0.1f, 1.32f, 0.1f, 1.32f, 0.33f, 1.24f, 0.33f);
                C(Black, 0.14f, -0.16f, 0f, 1.24f, -0.12f, 0f, 0.155f);
                for (int i = 0; i < 6; i++) R(Gunmetal, 0.24f + i * 0.17f, -0.157f + i * 0.006f, 0f, Vector3.right, 0.15f, 0.018f);
                C(Gunmetal, 1.2f, -0.12f, 0f, 1.3f, -0.12f, 0f, 0.13f);
                B(Gunmetal, 0.14f, -0.12f, 0f, 0.12f, 0.24f, 0.16f, 0.02f);
                Grip(Polymer, -0.42f, -0.06f, 0.5f);
                Trigger(-0.14f, -0.08f);
                k.Tube(Gunmetal, 0.045f, new Vector3(-0.6f, 0.14f, 0f), new Vector3(-1.42f, 0.12f, 0f), new Vector3(-1.5f, -0.32f, 0f), new Vector3(-1.36f, -0.3f, 0f), new Vector3(-1.1f, -0.02f, 0f), new Vector3(-0.6f, -0.02f, 0f));
                P(Polymer, 0f, 0.13f, -0.92f, 0.2f, -1.36f, 0.19f, -1.36f, 0.08f, -0.92f, 0.08f);
                B(Gunmetal, 0.4f, 0.32f, 0f, 0.14f, 0.09f, 0.08f, 0.02f);
                return LongGun;
            };
            _makers["gun_mp7"] = k =>
            {
                P(Black, 0f, 0.27f, -0.7f, 0.32f, -0.7f, 0.02f, -0.2f, -0.04f, 0.5f, -0.04f, 0.94f, 0.04f, 0.94f, 0.32f);
                B(Polymer, 0.15f, 0.14f, -0.14f, 1.3f, 0.06f, 0.02f, 0.01f);
                Rail(-0.62f, 0.92f, 0.35f);
                Barrel(0.92f, 1.14f, 0.18f, 0.055f);
                C(Gunmetal, 1.08f, 0.18f, 0f, 1.32f, 0.18f, 0f, 0.085f);
                P(Black, 0f, 0.22f, -0.2f, 0f, 0.14f, 0f, 0.1f, -0.56f, -0.22f, -0.56f);
                for (int i = 0; i < 4; i++) B(Polymer, -0.045f, -0.14f - i * 0.1f, -0.115f, 0.24f, 0.04f, 0.02f, 0f);
                B(Gunmetal, -0.055f, -0.78f, 0f, 0.2f, 0.5f, 0.13f, 0.02f);
                B(Black, -0.055f, -1.03f, 0f, 0.24f, 0.05f, 0.16f, 0.01f);
                Trigger(0.28f, -0.03f, 0.28f, 0.2f);
                Grip(Black, 0.72f, 0f, 0.42f, 0.16f, -92f);
                B(Gunmetal, -0.92f, 0.22f, 0.06f, 0.46f, 0.05f, 0.04f, 0.01f);
                B(Gunmetal, -0.92f, 0.22f, -0.06f, 0.46f, 0.05f, 0.04f, 0.01f);
                P(Black, 0f, 0.2f, -1.12f, 0.3f, -1.24f, 0.3f, -1.26f, -0.2f, -1.14f, -0.2f);
                B(Black, 0.02f, 0.47f, 0f, 0.3f, 0.16f, 0.15f, 0.03f);
                C(GlowRed, 0.16f, 0.48f, 0f, 0.18f, 0.48f, 0f, 0.05f);
                return LongGun;
            };
            _makers["gun_sawnoff"] = k =>
            {
                foreach (float z in new[] { -0.1f, 0.1f })
                {
                    C(Gunmetal, -0.02f, 0.16f, z, 1.12f, 0.16f, z, 0.1f);
                    C(Void, 1.09f, 0.16f, z, 1.13f, 0.16f, z, 0.07f);
                }
                B(Gunmetal, 0.55f, 0.24f, 0f, 1.1f, 0.05f, 0.08f, 0.01f);
                S(Brass, 1.04f, 0.29f, 0f, 0.05f, 0.05f, 0.05f);
                P(Steel, 0f, 0.3f, -0.5f, 0.22f, -0.42f, -0.06f, 0f, -0.1f, 0.06f, 0.24f, -0.2f, 0.28f);
                C(Iron, -0.12f, 0.02f, -0.15f, -0.12f, 0.02f, -0.17f, 0.06f);
                P(WoodRed, 0f, 0.3f, 0.08f, 0.1f, 0.08f, -0.1f, 0.66f, -0.04f, 0.72f, 0.08f);
                for (int i = 0; i < 5; i++) B(WoodDark, 0.2f + i * 0.1f, 0f, -0.15f, 0.04f, 0.1f, 0.02f, 0f, 20f);
                P(WoodRed, 0f, 0.22f, -0.42f, 0.2f, -0.7f, 0.12f, -1.02f, -0.24f, -1.16f, -0.62f, -0.94f, -0.72f, -0.72f, -0.36f, -0.4f, -0.06f);
                for (int i = 0; i < 3; i++) R(Tan, -0.86f - i * 0.05f, -0.22f - i * 0.075f, 0f, new Vector3(-0.55f, -0.83f, 0f), 0.15f, 0.025f);
                foreach (float z in new[] { -0.08f, 0.08f }) P(Iron, z, 0.05f, -0.4f, 0.22f, -0.56f, 0.36f, -0.5f, 0.4f, -0.3f, 0.26f);
                Trigger(-0.3f, -0.05f, 0.34f, 0.2f);
                return new View { wide = true, yaw = -24f, pitch = 14f, roll = 12f };
            };
            _makers["gun_m4super"] = k =>
            {
                Barrel(0.3f, 1.86f, 0.15f, 0.07f);
                C(Gunmetal, 0.3f, 0f, 0f, 1.5f, 0f, 0f, 0.075f);
                C(Black, 1.46f, 0f, 0f, 1.56f, 0f, 0f, 0.09f);
                B(Gunmetal, 1.38f, 0.08f, 0f, 0.1f, 0.24f, 0.1f, 0.02f);
                B(Gunmetal, 1.76f, 0.26f, 0f, 0.05f, 0.14f, 0.05f, 0.01f);
                P(Black, 0f, 0.21f, -0.64f, 0.26f, -0.58f, -0.1f, 0.32f, -0.1f, 0.36f, 0.26f);
                B(Steel, -0.06f, 0.13f, -0.107f, 0.36f, 0.12f, 0.02f, 0.01f);
                C(Steel, 0.08f, 0.13f, -0.1f, 0.08f, 0.13f, -0.22f, 0.03f);
                P(Polymer, 0f, 0.27f, 0.34f, 0.18f, 0.34f, -0.12f, 1.04f, -0.1f, 1.14f, 0.02f, 1.06f, 0.16f);
                for (int i = 0; i < 5; i++) B(Black, 0.48f + i * 0.12f, 0f, -0.14f, 0.05f, 0.18f, 0.02f, 0f);
                Rail(-0.52f, 0.2f, 0.28f);
                B(Gunmetal, -0.42f, 0.38f, 0f, 0.1f, 0.15f, 0.14f, 0.02f);
                Grip(Polymer, -0.46f, -0.06f, 0.52f);
                Trigger(-0.2f, -0.1f);
                C(Gunmetal, -1.2f, 0.12f, 0f, -0.62f, 0.12f, 0f, 0.07f);
                P(Polymer, 0f, 0.19f, -0.96f, 0.22f, -1.5f, 0.2f, -1.54f, -0.36f, -1.4f, -0.36f, -1.2f, -0.02f, -0.96f, 0.02f);
                B(Rubber, -1.54f, -0.08f, 0f, 0.07f, 0.58f, 0.2f, 0.02f);
                return LongGun;
            };
            _makers["gun_aa12"] = k =>
            {
                P(Black, 0f, 0.3f, -1.5f, 0.24f, -1.5f, -0.28f, -1.3f, -0.3f, -1.04f, -0.08f, 0.96f, -0.08f, 1.04f, 0.04f, 1.04f, 0.24f);
                P(Polymer, 0f, 0.32f, 0.36f, 0.12f, 0.36f, -0.12f, 0.96f, -0.12f, 1f, 0.1f);
                for (int i = 0; i < 4; i++) B(Black, 0.48f + i * 0.13f, 0f, -0.165f, 0.06f, 0.14f, 0.02f, 0f);
                Barrel(1f, 1.5f, 0.13f, 0.09f);
                C(Void, 1.46f, 0.13f, 0f, 1.505f, 0.13f, 0f, 0.06f);
                C(Gunmetal, 1.02f, 0.13f, 0f, 1.14f, 0.13f, 0f, 0.12f);
                P(Black, 0f, 0.12f, -0.62f, 0.24f, -0.54f, 0.42f, 0.5f, 0.42f, 0.6f, 0.24f, 0.46f, 0.24f, 0.4f, 0.34f, -0.44f, 0.34f, -0.5f, 0.24f);
                C(Gunmetal, 0.12f, -0.42f, -0.16f, 0.12f, -0.42f, 0.16f, 0.4f);
                C(Black, 0.12f, -0.42f, -0.17f, 0.12f, -0.42f, -0.19f, 0.31f);
                for (int i = 0; i < 6; i++)
                {
                    float a = i * 60f * Mathf.Deg2Rad;
                    C(Red, 0.12f + Mathf.Cos(a) * 0.21f, -0.42f + Mathf.Sin(a) * 0.21f, -0.18f, 0.12f + Mathf.Cos(a) * 0.21f, -0.42f + Mathf.Sin(a) * 0.21f, -0.2f, 0.065f);
                }
                Grip(Polymer, -0.5f, -0.06f, 0.52f, 0.25f);
                Trigger(-0.29f, -0.07f, 0.26f, 0.19f);
                B(Rubber, -1.52f, -0.02f, 0f, 0.07f, 0.56f, 0.28f, 0.02f);
                C(Steel, -0.2f, 0.16f, -0.14f, -0.2f, 0.16f, -0.26f, 0.035f);
                return LongGun;
            };
            _makers["gun_akm"] = k =>
            {
                P(Gunmetal, 0f, 0.18f, -0.62f, 0.16f, -0.62f, -0.08f, 0.46f, -0.08f, 0.46f, 0.16f);
                P(Iron, 0f, 0.16f, -0.62f, 0.15f, 0.36f, 0.15f, 0.3f, 0.27f, -0.54f, 0.29f);
                for (int i = 0; i < 4; i++) B(Gunmetal, -0.4f + i * 0.19f, 0.22f, -0.082f, 0.03f, 0.12f, 0.02f, 0f);
                P(WoodRed, 0f, 0.26f, 0.42f, 0.12f, 0.42f, -0.13f, 0.6f, -0.17f, 0.98f, -0.09f, 0.98f, 0.12f);
                P(WoodRed, 0f, 0.18f, 0.46f, 0.15f, 0.94f, 0.15f, 0.94f, 0.28f, 0.5f, 0.28f);
                Barrel(0.96f, 1.74f, 0.04f, 0.05f);
                C(Gunmetal, 0.94f, 0.19f, 0f, 1.2f, 0.19f, 0f, 0.055f);
                P(Gunmetal, 0f, 0.1f, 1.12f, 0f, 1.24f, 0f, 1.2f, 0.24f, 1.12f, 0.24f);
                P(Gunmetal, 0f, 0.09f, 1.44f, 0f, 1.54f, 0f, 1.56f, 0.3f, 1.48f, 0.3f);
                P(Gunmetal, 0f, 0.12f, 1.7f, -0.03f, 1.76f, -0.03f, 1.88f, 0.1f, 1.7f, 0.1f);
                B(Gunmetal, 0.4f, 0.3f, 0f, 0.14f, 0.09f, 0.08f, 0.02f);
                Mag(Steel, 0.2f, -0.04f, 0.25f, 0.9f, -98f, 58f);
                for (int i = 0; i < 2; i++) P(Iron, -0.068f, 0.02f, Bend(0.15f + i * 0.09f, -0.12f, 0.035f, 0.72f, -97f, 50f), 0.004f);
                Grip(WoodRed, -0.42f, -0.06f, 0.48f);
                Trigger(-0.14f, -0.08f);
                P(WoodRed, 0f, 0.17f, -0.6f, 0.15f, -1.5f, 0.02f, -1.58f, -0.48f, -1.42f, -0.46f, -0.96f, -0.18f, -0.6f, -0.08f);
                B(Gunmetal, -1.55f, -0.23f, 0f, 0.05f, 0.5f, 0.18f, 0.01f, 8f);
                B(Steel, -0.1f, 0.05f, -0.1f, 0.34f, 0.05f, 0.02f, 0.01f, -6f);
                return LongGun;
            };
            _makers["gun_famas"] = k =>
            {
                P(Black, 0f, 0.24f, -1.36f, 0.2f, -1.4f, -0.3f, -1.24f, -0.34f, -1.06f, -0.14f, -0.6f, -0.08f, 0.8f, -0.1f, 0.86f, 0.1f, 0.76f, 0.2f);
                P(Polymer, 0f, 0.26f, 0.2f, 0.16f, 0.24f, -0.12f, 0.8f, -0.12f, 0.88f, 0.12f);
                P(Black, 0f, 0.1f, -0.74f, 0.18f, -0.62f, 0.5f, 0.62f, 0.5f, 0.74f, 0.18f, 0.62f, 0.18f, 0.54f, 0.4f, -0.52f, 0.4f, -0.6f, 0.18f);
                B(Gunmetal, -0.44f, 0.53f, 0f, 0.09f, 0.08f, 0.07f, 0.01f);
                B(Gunmetal, 0.48f, 0.53f, 0f, 0.09f, 0.08f, 0.07f, 0.01f);
                Barrel(0.84f, 1.44f, 0.08f, 0.05f);
                C(Gunmetal, 1.28f, 0.08f, 0f, 1.52f, 0.08f, 0f, 0.075f);
                Mag(Gunmetal, -0.54f, -0.06f, 0.24f, 0.56f, -92f, 4f);
                Grip(Black, 0.04f, -0.06f, 0.5f, 0.23f, -104f);
                Trigger(0.28f, -0.09f, 0.3f, 0.2f);
                k.Tube(Gunmetal, 0.03f, new Vector3(0.78f, 0.1f, -0.15f), new Vector3(0.02f, 0.12f, -0.16f));
                k.Tube(Gunmetal, 0.03f, new Vector3(0.78f, 0.1f, 0.15f), new Vector3(0.02f, 0.12f, 0.16f));
                B(Rubber, -1.4f, -0.05f, 0f, 0.07f, 0.52f, 0.22f, 0.02f);
                B(Void, -0.86f, 0.06f, -0.122f, 0.24f, 0.1f, 0.02f, 0.01f);
                return LongGun;
            };
            _makers["gun_asval"] = k =>
            {
                P(Gunmetal, 0f, 0.18f, -0.6f, 0.18f, -0.6f, -0.08f, 0.44f, -0.08f, 0.44f, 0.18f);
                P(Gunmetal, 0f, 0.16f, -0.6f, 0.17f, 0.36f, 0.17f, 0.3f, 0.28f, -0.52f, 0.3f);
                P(Polymer, 0f, 0.23f, 0.42f, 0.22f, 0.42f, -0.1f, 0.88f, -0.06f, 0.88f, 0.22f);
                for (int i = 0; i < 3; i++) B(Black, 0.52f + i * 0.13f, 0.08f, -0.12f, 0.05f, 0.18f, 0.02f, 0f);
                C(Black, 0.84f, 0.09f, 0f, 1.92f, 0.09f, 0f, 0.135f);
                C(Gunmetal, 0.86f, 0.09f, 0f, 0.96f, 0.09f, 0f, 0.15f);
                R(Gunmetal, 1.86f, 0.09f, 0f, Vector3.right, 0.13f, 0.02f);
                C(Void, 1.89f, 0.09f, 0f, 1.93f, 0.09f, 0f, 0.05f);
                P(Gunmetal, 0f, 0.05f, 1.72f, 0.2f, 1.8f, 0.2f, 1.79f, 0.34f, 1.74f, 0.34f);
                B(Gunmetal, 0.94f, 0.27f, 0f, 0.12f, 0.1f, 0.08f, 0.02f);
                Mag(Polymer, 0.22f, -0.04f, 0.27f, 0.52f, -92f, 14f);
                Grip(Polymer, -0.4f, -0.06f, 0.48f);
                Trigger(-0.13f, -0.08f);
                k.Tube(Gunmetal, 0.045f, new Vector3(-0.58f, 0.12f, 0f), new Vector3(-1.4f, 0.1f, 0f), new Vector3(-1.46f, -0.34f, 0f), new Vector3(-1.32f, -0.32f, 0f), new Vector3(-0.6f, -0.02f, 0f));
                B(Rubber, -1.45f, -0.12f, 0f, 0.07f, 0.48f, 0.16f, 0.02f);
                B(Steel, -0.1f, 0.05f, -0.1f, 0.34f, 0.05f, 0.02f, 0.01f, -6f);
                return LongGun;
            };
            _makers["gun_mosin"] = k =>
            {
                P(WoodRed, 0f, 0.18f, -0.5f, 0.1f, -0.74f, 0f, -1.62f, -0.06f, -1.7f, -0.54f, -1.54f, -0.55f, -0.92f, -0.26f, -0.66f, -0.26f, -0.4f, -0.12f, 0.6f, -0.1f, 1.9f, -0.02f, 1.94f, 0.08f, 0.4f, 0.1f);
                P(WoodRed, 0f, 0.13f, 0.62f, 0.08f, 1.88f, 0.08f, 1.88f, 0.17f, 0.62f, 0.19f);
                C(Gunmetal, -0.44f, 0.14f, 0f, 0.6f, 0.14f, 0f, 0.085f);
                Barrel(0.58f, 2.3f, 0.12f, 0.048f);
                foreach (float x in new[] { 1.02f, 1.66f }) B(Gunmetal, x, 0.05f, 0f, 0.07f, 0.26f, 0.21f, 0.02f);
                C(Steel, 1.88f, 0.03f, 0f, 2.2f, 0.03f, 0f, 0.02f);
                B(Gunmetal, 2.18f, 0.2f, 0f, 0.05f, 0.11f, 0.04f, 0.01f);
                P(Gunmetal, 0f, 0.13f, 0.12f, -0.08f, 0.44f, -0.08f, 0.3f, -0.34f, 0.18f, -0.34f);
                C(Steel, -0.78f, 0.16f, 0f, -0.3f, 0.16f, 0f, 0.055f);
                C(Steel, -0.86f, 0.16f, 0f, -0.76f, 0.16f, 0f, 0.075f);
                k.Tube(Steel, 0.032f, new Vector3(-0.3f, 0.16f, -0.04f), new Vector3(-0.3f, 0.13f, -0.27f));
                S(Steel, -0.3f, 0.12f, -0.3f, 0.11f, 0.11f, 0.11f);
                B(Gunmetal, 0.72f, 0.23f, 0f, 0.26f, 0.07f, 0.09f, 0.01f, 6f);
                Trigger(-0.36f, -0.1f, 0.3f, 0.17f);
                B(Gunmetal, -1.67f, -0.3f, 0f, 0.05f, 0.5f, 0.19f, 0.01f, 9f);
                k.Tube(TanDark, 0.022f, new Vector3(1.4f, -0.05f, -0.03f), new Vector3(0.4f, -0.4f, -0.06f), new Vector3(-0.6f, -0.52f, -0.06f), new Vector3(-1.4f, -0.4f, -0.03f));
                return LongGun;
            };
            _makers["gun_m82"] = k =>
            {
                C(Black, 1.02f, 0.1f, 0f, 1.74f, 0.1f, 0f, 0.062f);
                C(Gunmetal, 1.04f, 0.1f, 0f, 1.16f, 0.1f, 0f, 0.09f);
                BarrettBrake(1.86f, 0.1f, 1f);
                // One long angular body that runs back to the shoulder pad
                P(Tan, 0f, 0.25f, -1.66f, 0.21f, -1.66f, -0.03f, -0.8f, -0.06f, 0.46f, -0.06f, 0.46f, 0.25f, -0.86f, 0.25f);
                P(Tan, 0f, 0.21f, -0.76f, -0.04f, -0.66f, -0.17f, 0.36f, -0.17f, 0.44f, -0.04f);
                B(TanDark, -0.18f, -0.055f, -0.122f, 1.2f, 0.025f, 0.02f, 0f);
                P(Tan, 0f, 0.28f, 0.42f, -0.08f, 1f, -0.08f, 1.08f, -0.01f, 1.08f, 0.25f, 0.42f, 0.25f);
                BarrettHoles(4, 0.52f, 0.15f, 0.1f, -0.14f, 0.055f);
                C(Steel, 0.02f, 0.13f, -0.12f, 0.02f, 0.13f, -0.22f, 0.035f);
                // Rail with small iron sights
                Rail(-0.8f, 1.06f, 0.27f);
                B(Black, 0.94f, 0.36f, 0f, 0.18f, 0.1f, 0.14f, 0.02f);
                P(Black, 0f, 0.07f, 0.9f, 0.38f, 1f, 0.38f, 0.98f, 0.56f, 0.94f, 0.56f);
                B(Black, -0.56f, 0.36f, 0f, 0.22f, 0.1f, 0.14f, 0.02f);
                R(Black, -0.58f, 0.47f, 0f, Vector3.forward, 0.065f, 0.032f);
                // Magazine, grip and the bipod folded forward
                P(Tan, 0f, 0.17f, -0.06f, -0.14f, 0.34f, -0.14f, 0.42f, -0.58f, 0.03f, -0.62f);
                for (int i = 0; i < 3; i++) B(Black, 0.07f + i * 0.105f, -0.38f, -0.086f, 0.04f, 0.32f, 0.02f, 0f, 9f);
                Grip(Black, -0.5f, -0.13f, 0.5f, 0.24f);
                Trigger(-0.22f, -0.16f, 0.28f, 0.18f);
                foreach (float z in new[] { -0.09f, 0.09f })
                {
                    C(Gunmetal, 0.56f, -0.17f, z, 1.16f, -0.17f, z, 0.034f);
                    C(Rubber, 1.12f, -0.17f, z, 1.24f, -0.17f, z, 0.05f);
                }
                B(Black, 0.58f, -0.13f, 0f, 0.12f, 0.14f, 0.24f, 0.02f);
                // Open stock: strut and pad leave a gap below the body
                P(Black, 0f, 0.14f, -0.98f, -0.03f, -0.8f, -0.03f, -0.96f, -0.5f, -1.12f, -0.5f);
                P(Black, 0f, 0.13f, -1f, -0.4f, -1.66f, -0.42f, -1.66f, -0.55f, -1.09f, -0.52f);
                P(Rubber, 0f, 0.27f, -1.62f, 0.24f, -1.74f, 0.24f, -1.8f, 0.16f, -1.8f, -0.54f, -1.74f, -0.6f, -1.62f, -0.58f);
                return LongGun;
            };
            _makers["gun_pkm"] = k =>
            {
                P(Gunmetal, 0f, 0.22f, -0.72f, 0.14f, -0.72f, -0.1f, 0.62f, -0.1f, 0.66f, 0.14f);
                P(Iron, 0f, 0.2f, -0.7f, 0.13f, 0.5f, 0.13f, 0.46f, 0.27f, -0.56f, 0.29f);
                for (int i = 0; i < 4; i++) B(Gunmetal, -0.4f + i * 0.2f, 0.22f, -0.102f, 0.09f, 0.05f, 0.02f, 0.01f);
                Barrel(0.62f, 2.14f, 0.14f, 0.065f);
                for (int i = 0; i < 5; i++) R(Gunmetal, 0.76f + i * 0.09f, 0.14f, 0f, Vector3.right, 0.068f, 0.014f);
                C(Gunmetal, 2.06f, 0.14f, 0f, 2.36f, 0.14f, 0f, 0.09f, 0.06f);
                C(Gunmetal, 0.62f, -0.02f, 0f, 1.6f, -0.02f, 0f, 0.06f);
                B(Gunmetal, 1.56f, 0.06f, 0f, 0.13f, 0.28f, 0.13f, 0.02f);
                P(Gunmetal, 0f, 0.06f, 1.96f, 0.18f, 2.05f, 0.18f, 2.04f, 0.42f, 1.98f, 0.42f);
                k.Tube(WoodDark, 0.05f, new Vector3(0.62f, 0.26f, 0f), new Vector3(0.72f, 0.46f, 0f), new Vector3(1.04f, 0.46f, 0f));
                P(OliveDark, 0f, 0.42f, -0.16f, -0.14f, 0.5f, -0.14f, 0.52f, -0.68f, -0.14f, -0.68f);
                B(Olive, 0.18f, -0.17f, 0f, 0.72f, 0.07f, 0.46f, 0.02f);
                B(Olive, 0.18f, -0.42f, -0.22f, 0.44f, 0.05f, 0.02f, 0.01f);
                for (int i = 0; i < 7; i++)
                {
                    float x = 0.02f + i * 0.055f;
                    C(Brass, x, 0.02f - i * 0.015f, -0.13f, x, 0.02f - i * 0.015f, -0.3f, 0.024f);
                    C(Copper, x, 0.02f - i * 0.015f, -0.3f, x, 0.02f - i * 0.015f, -0.36f, 0.022f, 0.006f);
                }
                Grip(Polymer, -0.5f, -0.08f, 0.5f);
                Trigger(-0.27f, -0.1f, 0.28f, 0.18f);
                P(WoodRed, 0f, 0.17f, -0.7f, 0.13f, -1.66f, 0.12f, -1.74f, -0.44f, -1.58f, -0.44f, -1.04f, -0.24f, -0.7f, -0.08f);
                P(Void, -0.035f, 0.13f, -1f, 0f, -1.44f, 0f, -1.48f, -0.2f, -1.08f, -0.12f);
                B(Gunmetal, -1.7f, -0.17f, 0f, 0.05f, 0.58f, 0.19f, 0.01f, 6f);
                Bipod(1.46f, 0.02f, 0.12f, 0.72f);
                return LongGun;
            };
            _makers["gun_m32"] = k =>
            {
                C(Gunmetal, 0.56f, 0.12f, 0f, 1.5f, 0.12f, 0f, 0.155f);
                C(Void, 1.46f, 0.12f, 0f, 1.51f, 0.12f, 0f, 0.115f);
                R(Gunmetal, 1.46f, 0.12f, 0f, Vector3.right, 0.15f, 0.025f);
                C(Olive, -0.36f, 0f, 0f, 0.52f, 0f, 0f, 0.42f);
                for (int i = 0; i < 6; i++)
                {
                    float a = (i * 60f + 30f) * Mathf.Deg2Rad, y = Mathf.Sin(a) * 0.4f, z = Mathf.Cos(a) * 0.4f;
                    C(OliveDark, -0.3f, y, z, 0.46f, y, z, 0.085f);
                }
                C(Gunmetal, -0.42f, 0f, 0f, -0.34f, 0f, 0f, 0.44f);
                C(Gunmetal, 0.5f, 0f, 0f, 0.6f, 0f, 0f, 0.44f, 0.36f);
                B(Gunmetal, 0.1f, 0.46f, 0f, 1.1f, 0.08f, 0.16f, 0.02f);
                Rail(-0.44f, 0.64f, 0.5f);
                B(Black, 0.02f, 0.66f, 0f, 0.42f, 0.22f, 0.18f, 0.03f);
                C(GlowRed, 0.22f, 0.68f, 0f, 0.24f, 0.68f, 0f, 0.065f);
                P(Gunmetal, 0f, 0.2f, -0.4f, 0.2f, -0.78f, 0.16f, -0.78f, -0.18f, -0.4f, -0.3f);
                Grip(Black, -0.6f, -0.14f, 0.54f, 0.25f);
                Trigger(-0.34f, -0.42f, 0.26f, 0.12f);
                Grip(Black, 0.98f, 0f, 0.56f, 0.2f, -90f);
                C(Gunmetal, -1.3f, 0.06f, 0f, -0.76f, 0.06f, 0f, 0.07f);
                P(Black, 0f, 0.2f, -1.1f, 0.18f, -1.6f, 0.18f, -1.62f, -0.4f, -1.48f, -0.4f, -1.32f, -0.08f, -1.1f, -0.06f);
                B(Rubber, -1.64f, -0.1f, 0f, 0.08f, 0.6f, 0.21f, 0.02f);
                return LongGun;
            };
        }

        /// <summary>Fat 40 mm grenade standing on its case.</summary>
        private static void Grenade40(float x, float z)
        {
            C(Steel, x, 0f, z, x, 0.08f, z, 0.35f);
            C(Olive, x, 0.07f, z, x, 0.62f, z, 0.32f);
            C(Brass, x, 0.6f, z, x, 0.7f, z, 0.345f);
            C(Gold, x, 0.68f, z, x, 0.84f, z, 0.31f);
            S(Gold, x, 0.84f, z, 0.62f, 0.72f, 0.62f);
            C(Black, x, 0.3f, z, x, 0.36f, z, 0.325f);
        }

        private static void AddGunParts()
        {
            _makers["rounds_50"] = k => { Bullet(-0.36f, 0.12f, 1.9f, 0.31f, GlowRed); Bullet(0.38f, -0.14f, 1.9f, 0.31f, GlowRed); return Front; };
            _makers["rounds_40"] = k => { Grenade40(-0.42f, 0.14f); Grenade40(0.42f, -0.12f); return Front; };

            _makers["part_m82_barrel"] = k =>
            {
                C(Gunmetal, -1.24f, 0f, 0f, -0.92f, 0f, 0f, 0.17f);
                C(Black, -0.96f, 0f, 0f, 0.84f, 0f, 0f, 0.11f);
                C(Gunmetal, -0.62f, 0f, 0f, -0.5f, 0f, 0f, 0.15f);
                BarrettBrake(1.02f, 0f, 1.65f);
                return PartView;
            };
            _makers["part_m82_receiver"] = k =>
            {
                P(Tan, 0f, 0.36f, -1f, 0.3f, -1f, -0.1f, 0.4f, -0.1f, 0.4f, 0.3f);
                P(Tan, 0f, 0.31f, -0.9f, -0.08f, -0.8f, -0.25f, 0.3f, -0.25f, 0.38f, -0.08f);
                B(TanDark, -0.3f, -0.095f, -0.176f, 1.36f, 0.035f, 0.02f, 0f);
                P(Tan, 0f, 0.41f, 0.34f, -0.13f, 0.92f, -0.13f, 1.04f, -0.02f, 1.04f, 0.3f, 0.34f, 0.3f);
                BarrettHoles(3, 0.48f, 0.2f, 0.09f, -0.205f, 0.075f);
                Rail(-0.86f, 0.98f, 0.33f);
                C(Steel, -0.1f, 0.13f, -0.17f, -0.1f, 0.13f, -0.32f, 0.05f);
                P(Tan, 0f, 0.25f, -0.06f, -0.2f, 0.36f, -0.2f, 0.42f, -0.46f, 0f, -0.48f);
                Grip(Black, -0.62f, -0.2f, 0.62f, 0.3f);
                Trigger(-0.27f, -0.23f, 0.34f, 0.22f);
                return PartView;
            };
            _makers["part_m82_scope"] = k =>
            {
                // Black ends, a sand-coloured tube and a foot cut like the rail of the gun
                C(Tan, -0.66f, 0f, 0f, 0.54f, 0f, 0f, 0.21f);
                C(Black, 0.48f, 0f, 0f, 1.08f, 0f, 0f, 0.24f, 0.34f);
                C(Black, -1.1f, 0f, 0f, -0.6f, 0f, 0f, 0.29f);
                C(Lens, 1f, 0f, 0f, 1.095f, 0f, 0f, 0.29f);
                B(Black, -0.02f, 0f, 0f, 0.36f, 0.48f, 0.48f, 0.04f);
                C(Tan, -0.02f, 0.2f, 0f, -0.02f, 0.42f, 0f, 0.14f);
                C(Tan, -0.02f, 0f, -0.2f, -0.02f, 0f, -0.36f, 0.12f);
                foreach (float x in new[] { -0.42f, 0.36f }) B(Black, x, -0.22f, 0f, 0.14f, 0.3f, 0.3f, 0.02f);
                B(Gunmetal, -0.03f, -0.41f, 0f, 1.2f, 0.1f, 0.34f, 0.02f);
                return PartView;
            };
            _makers["part_pkm_barrel"] = k =>
            {
                C(Gunmetal, -1.2f, 0.06f, 0f, 1f, 0.06f, 0f, 0.11f);
                for (int i = 0; i < 6; i++) R(Gunmetal, -0.96f + i * 0.13f, 0.06f, 0f, Vector3.right, 0.115f, 0.024f);
                C(Iron, 0.92f, 0.06f, 0f, 1.3f, 0.06f, 0f, 0.15f, 0.1f);
                B(Gunmetal, 0.3f, -0.05f, 0f, 0.18f, 0.36f, 0.18f, 0.02f);
                P(Gunmetal, 0f, 0.08f, 0.72f, 0.14f, 0.84f, 0.14f, 0.82f, 0.46f, 0.74f, 0.46f);
                k.Tube(WoodDark, 0.075f, new Vector3(-1f, 0.18f, 0f), new Vector3(-0.92f, 0.5f, 0f), new Vector3(-0.36f, 0.5f, 0f));
                return PartView;
            };
            _makers["part_pkm_receiver"] = k =>
            {
                P(Gunmetal, 0f, 0.36f, -0.95f, 0.16f, -0.95f, -0.18f, 0.95f, -0.18f, 1f, 0.16f);
                P(Iron, 0f, 0.33f, -0.92f, 0.15f, 0.82f, 0.15f, 0.76f, 0.38f, -0.72f, 0.4f);
                for (int i = 0; i < 4; i++) B(Gunmetal, -0.52f + i * 0.3f, 0.29f, -0.17f, 0.14f, 0.07f, 0.02f, 0.01f);
                B(Void, 0.36f, 0.03f, -0.185f, 0.52f, 0.14f, 0.02f, 0.01f);
                Grip(Polymer, -0.6f, -0.14f, 0.62f, 0.3f);
                Trigger(-0.28f, -0.17f, 0.36f, 0.24f);
                C(Steel, -0.1f, 0f, -0.18f, -0.1f, 0f, -0.34f, 0.05f);
                return PartView;
            };
            _makers["part_pkm_box"] = k =>
            {
                B(OliveDark, 0f, 0f, 0f, 1.5f, 1.1f, 0.8f, 0.05f);
                B(Olive, 0f, 0.58f, 0f, 1.58f, 0.13f, 0.88f, 0.03f);
                B(Olive, 0f, 0f, -0.41f, 1.1f, 0.1f, 0.03f, 0.01f);
                B(Olive, 0f, -0.25f, -0.41f, 1.1f, 0.1f, 0.03f, 0.01f);
                k.Tube(Gunmetal, 0.045f, new Vector3(-0.3f, 0.64f, 0f), new Vector3(-0.26f, 0.84f, 0f), new Vector3(0.26f, 0.84f, 0f), new Vector3(0.3f, 0.64f, 0f));
                for (int i = 0; i < 8; i++)
                {
                    float x = 0.62f - i * 0.02f, y = 0.44f - i * 0.13f;
                    C(Brass, x, y, -0.42f, x + 0.44f, y, -0.5f, 0.055f);
                    C(Copper, x + 0.44f, y, -0.5f, x + 0.62f, y, -0.53f, 0.05f, 0.012f);
                }
                return Standard;
            };
            _makers["blueprint_m32"] = k =>
            {
                Material blue = Mat("blueprint", Palette.LinenBlue * 0.8f, 0.15f);
                B(blue, 0f, 0f, 0f, 2f, 0.03f, 1.4f, 0.005f);
                C(blue, -1.02f, 0.09f, -0.72f, -1.02f, 0.09f, 0.72f, 0.12f);
                C(White, -1.02f, 0.09f, -0.725f, -1.02f, 0.09f, -0.74f, 0.09f);
                // The launcher in white lines: drum, barrel, stock, grip
                R(White, -0.05f, 0.025f, 0f, Vector3.up, 0.3f, 0.022f);
                for (int i = 0; i < 6; i++) R(White, -0.05f + Mathf.Cos(i * 60f * Mathf.Deg2Rad) * 0.18f, 0.025f, Mathf.Sin(i * 60f * Mathf.Deg2Rad) * 0.18f, Vector3.up, 0.065f, 0.014f);
                B(White, 0.52f, 0.025f, 0.09f, 0.6f, 0.02f, 0.035f, 0f);
                B(White, 0.52f, 0.025f, -0.09f, 0.6f, 0.02f, 0.035f, 0f);
                B(White, 0.82f, 0.025f, 0f, 0.035f, 0.02f, 0.2f, 0f);
                B(White, -0.55f, 0.025f, 0.04f, 0.42f, 0.02f, 0.035f, 0f);
                B(White, -0.76f, 0.025f, -0.08f, 0.035f, 0.02f, 0.28f, 0f);
                B(White, -0.42f, 0.025f, -0.28f, 0.035f, 0.02f, 0.3f, 0f);
                B(White, 0.1f, 0.025f, 0.52f, 1.3f, 0.02f, 0.03f, 0f);
                B(White, 0.6f, 0.025f, -0.5f, 0.5f, 0.02f, 0.16f, 0f);
                return new View { yaw = -14f, pitch = 58f };
            };
        }
    }
}
#endif
