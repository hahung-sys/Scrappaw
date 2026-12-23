#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Editor
{
    /// <summary>Icon models of guns, attachments, ammo, melee weapons, throwables, armour and meals.</summary>
    public static partial class IconModels
    {
        private static readonly View LongGun = new View { wide = true, yaw = -20f, pitch = 10f, roll = 9f };
        private static readonly View ShortGun = new View { yaw = -20f, pitch = 10f, roll = 10f };

        private static void Barrel(float x0, float x1, float y, float r) => C(Gunmetal, x0, y, 0f, x1, y, 0f, r);

        private static void Rail(float x0, float x1, float y)
        {
            B(Gunmetal, (x0 + x1) * 0.5f, y, 0f, x1 - x0, 0.05f, 0.14f, 0.01f);
            for (float x = x0 + 0.05f; x < x1 - 0.02f; x += 0.1f) B(Gunmetal, x, y + 0.035f, 0f, 0.05f, 0.04f, 0.14f, 0.005f);
        }

        /// <summary>Trigger with its guard, hanging from the given spot.</summary>
        private static void Trigger(float x, float y, float w = 0.3f, float h = 0.2f)
        {
            _k.Tube(Gunmetal, 0.022f, new Vector3(x - w * 0.5f, y, 0f), new Vector3(x - w * 0.4f, y - h, 0f), new Vector3(x + w * 0.4f, y - h, 0f), new Vector3(x + w * 0.5f, y, 0f));
            P(Steel, 0f, 0.05f, x - 0.02f, y, x + 0.05f, y, x + 0.03f, y - h * 0.7f, x - 0.01f, y - h * 0.7f);
        }

        private static void Grip(Material m, float x, float y, float len = 0.5f, float w = 0.24f, float lean = -108f)
            => P(m, 0f, 0.17f, Bend(x, y, w, len, lean, 6f, w * 1.05f), 0.05f);

        private static void Mag(Material m, float x, float y, float w, float len, float heading, float bend)
            => P(m, 0f, 0.13f, Bend(x, y, w, len, heading, bend), 0.025f);

        private static void Scope(float x, float y, float len, float r)
        {
            C(Black, x - len * 0.5f, y, 0f, x + len * 0.5f, y, 0f, r * 0.62f);
            C(Black, x + len * 0.24f, y, 0f, x + len * 0.55f, y, 0f, r * 0.7f, r);
            C(Black, x - len * 0.55f, y, 0f, x - len * 0.3f, y, 0f, r * 0.85f);
            C(Lens, x + len * 0.5f, y, 0f, x + len * 0.555f, y, 0f, r * 0.84f);
            C(Black, x, y, 0f, x, y + r * 1.2f, 0f, r * 0.42f);
            B(Gunmetal, x - len * 0.18f, y - r * 0.8f, 0f, 0.08f, r * 1.1f, 0.12f);
            B(Gunmetal, x + len * 0.16f, y - r * 0.8f, 0f, 0.08f, r * 1.1f, 0.12f);
        }

        private static void AddGuns()
        {
            _makers["gun_glock19"] = k =>
            {
                Barrel(0.7f, 0.93f, 0.27f, 0.06f);
                P(Gunmetal, 0f, 0.27f, -0.92f, 0.12f, 0.88f, 0.12f, 0.88f, 0.36f, 0.82f, 0.43f, -0.88f, 0.43f, -0.92f, 0.38f);
                for (int i = 0; i < 6; i++) B(Black, -0.8f + i * 0.07f, 0.28f, -0.135f, 0.03f, 0.24f, 0.02f, 0f);
                B(Black, 0.1f, 0.37f, -0.11f, 0.36f, 0.12f, 0.06f, 0.01f);
                P(Polymer, 0f, 0.23f, -0.88f, 0.13f, -0.8f, -0.02f, -1.02f, -0.92f, -0.58f, -1f, -0.4f, -0.22f, -0.02f, -0.1f, 0.84f, -0.04f, 0.84f, 0.13f);
                for (int i = 0; i < 5; i++) B(Black, -0.77f + i * 0.015f, -0.72f + i * 0.11f, -0.12f, 0.3f, 0.045f, 0.02f, 0f, 10f);
                Trigger(-0.17f, -0.1f, 0.46f, 0.32f);
                B(Black, -0.82f, 0.46f, 0f, 0.1f, 0.07f, 0.18f, 0.01f);
                B(White, 0.76f, 0.46f, 0f, 0.05f, 0.06f, 0.05f, 0.01f);
                return ShortGun;
            };
            _makers["gun_deagle"] = k =>
            {
                Barrel(1f, 1.2f, 0.32f, 0.1f);
                C(Void, 1.1f, 0.32f, 0f, 1.205f, 0.32f, 0f, 0.06f);
                P(Steel, 0f, 0.32f, -0.95f, 0.1f, 1.14f, 0.1f, 1.14f, 0.44f, 1.02f, 0.54f, -0.5f, 0.54f, -0.92f, 0.5f);
                B(Iron, 0.45f, 0.54f, 0f, 1.1f, 0.09f, 0.14f, 0.02f);
                B(Iron, 0.55f, 0.22f, -0.16f, 0.95f, 0.05f, 0.02f, 0f);
                for (int i = 0; i < 6; i++) B(Iron, -0.84f + i * 0.07f, 0.33f, -0.16f, 0.035f, 0.3f, 0.02f, 0f, -8f);
                P(Steel, 0f, 0.25f, -0.92f, 0.12f, -0.84f, 0f, -0.42f, -0.14f, 0f, -0.08f, 0.9f, 0f, 1f, 0.12f);
                P(Black, 0f, 0.3f, -0.86f, 0.02f, -1.1f, -0.95f, -0.6f, -1.02f, -0.36f, -0.16f, -0.44f, 0f);
                for (int i = 0; i < 5; i++) B(Polymer, -0.83f + i * 0.02f, -0.8f + i * 0.13f, -0.155f, 0.32f, 0.04f, 0.02f, 0f, 12f);
                C(Gold, -0.72f, -0.48f, -0.14f, -0.72f, -0.48f, -0.17f, 0.07f);
                Trigger(-0.12f, -0.08f, 0.5f, 0.34f);
                return ShortGun;
            };
            _makers["gun_mp5"] = k =>
            {
                C(Gunmetal, -0.75f, 0.2f, 0f, 0.75f, 0.2f, 0f, 0.13f);
                Barrel(0.7f, 1.36f, 0.06f, 0.045f);
                C(Gunmetal, 0.4f, 0.24f, 0f, 1.02f, 0.24f, 0f, 0.075f);
                R(Gunmetal, 1f, 0.32f, 0f, Vector3.right, 0.11f, 0.025f);
                P(Gunmetal, 0f, 0.2f, -0.78f, 0.18f, -0.78f, -0.06f, 0.4f, -0.06f, 0.4f, 0.18f);
                P(Polymer, 0f, 0.27f, 0.36f, 0.18f, 0.36f, -0.08f, 0.95f, -0.06f, 1f, 0.14f);
                for (int i = 0; i < 4; i++) B(Black, 0.52f + i * 0.12f, 0.04f, -0.14f, 0.05f, 0.14f, 0.02f, 0f);
                Mag(Gunmetal, 0.2f, -0.03f, 0.19f, 0.86f, -92f, 24f);
                Grip(Polymer, -0.42f, -0.04f, 0.5f);
                Trigger(-0.14f, -0.06f);
                C(Black, -0.52f, 0.36f, 0f, -0.52f, 0.36f, 0.01f, 0.05f);
                R(Gunmetal, -0.6f, 0.35f, 0f, Vector3.right, 0.07f, 0.03f);
                P(Polymer, 0f, 0.16f, -0.78f, 0.3f, -1.5f, 0.26f, -1.56f, -0.26f, -1.42f, -0.24f, -1.22f, 0.04f, -0.78f, 0.06f);
                C(Steel, 0.62f, 0.24f, -0.06f, 0.68f, 0.3f, -0.2f, 0.03f);
                return LongGun;
            };
            _makers["gun_p90"] = k =>
            {
                // One body around two finger holes: the back half, the bridge above the grips and the front hook
                P(Polymer, 0f, 0.3f, -1.1f, 0.2f, -1.12f, -0.46f, -1f, -0.54f, -0.5f, -0.54f, -0.34f, -0.4f, -0.3f, 0f, 0.86f, 0f, 0.92f, 0.12f, 0.76f, 0.2f);
                k.Tube(Polymer, 0.085f, new Vector3(-0.3f, -0.1f, 0f), new Vector3(-0.06f, -0.12f, 0f), new Vector3(0.06f, -0.5f, 0f), new Vector3(-0.38f, -0.46f, 0f));
                k.Tube(Polymer, 0.085f, new Vector3(0.3f, 0f, 0f), new Vector3(0.24f, -0.48f, 0f), new Vector3(0.56f, -0.5f, 0f), new Vector3(0.74f, -0.32f, 0f), new Vector3(0.8f, 0f, 0f));
                k.Tube(Polymer, 0.07f, new Vector3(0.06f, -0.5f, 0f), new Vector3(0.24f, -0.48f, 0f));
                P(Steel, 0f, 0.05f, 0.16f, 0f, 0.22f, 0f, 0.2f, -0.2f, 0.15f, -0.2f);
                B(Gunmetal, -0.72f, -0.2f, -0.15f, 0.44f, 0.3f, 0.02f, 0.01f);
                B(Gunmetal, -0.05f, 0.24f, 0f, 1.7f, 0.12f, 0.2f, 0.03f);
                B(Mat("clearMag", Palette.LanternAmber * 0.75f, 0.85f), -0.24f, 0.35f, 0f, 1.45f, 0.13f, 0.2f, 0.03f);
                for (int i = 0; i < 9; i++) B(Brass, -0.84f + i * 0.13f, 0.35f, -0.1f, 0.06f, 0.09f, 0.02f, 0.01f);
                Barrel(0.85f, 1.16f, 0.02f, 0.05f);
                C(Gunmetal, 1.1f, 0.02f, 0f, 1.24f, 0.02f, 0f, 0.075f);
                B(Black, 0.32f, 0.46f, 0f, 0.5f, 0.2f, 0.18f, 0.03f);
                C(GlowRed, 0.56f, 0.5f, 0f, 0.58f, 0.5f, 0f, 0.05f);
                B(Black, -1.09f, -0.12f, 0f, 0.07f, 0.66f, 0.3f, 0.02f);
                return LongGun;
            };
            _makers["gun_vector"] = k =>
            {
                P(Black, 0f, 0.24f, -0.55f, 0.3f, -0.55f, 0.02f, -0.1f, -0.02f, 0.02f, -0.22f, 0.42f, -0.3f, 0.6f, -0.08f, 0.78f, 0f, 0.78f, 0.3f);
                P(Polymer, 0f, 0.28f, 0.06f, -0.06f, 0.08f, -0.24f, 0.4f, -0.3f, 0.56f, -0.06f);
                B(Tan, 0.16f, 0.16f, -0.12f, 0.7f, 0.05f, 0.03f, 0.01f);
                Rail(-0.5f, 0.76f, 0.33f);
                Mag(Gunmetal, 0.24f, -0.22f, 0.2f, 0.62f, -84f, 0f);
                Grip(Polymer, -0.34f, 0.02f, 0.58f, 0.26f, -106f);
                Trigger(-0.04f, -0.1f, 0.26f, 0.2f);
                Barrel(0.76f, 1.05f, 0.02f, 0.06f);
                C(Black, 0.98f, 0.02f, 0f, 1.22f, 0.02f, 0f, 0.09f);
                B(Gunmetal, -0.78f, 0.18f, 0f, 0.5f, 0.09f, 0.1f, 0.02f);
                P(Polymer, 0f, 0.18f, -0.9f, 0.26f, -1.28f, 0.24f, -1.3f, -0.34f, -1.16f, -0.34f, -1.06f, 0.04f, -0.9f, 0.08f);
                B(Black, 0f, 0.45f, 0f, 0.34f, 0.16f, 0.16f, 0.03f);
                C(GlowRed, 0.16f, 0.46f, 0f, 0.18f, 0.46f, 0f, 0.05f);
                return LongGun;
            };
            _makers["gun_m870"] = k =>
            {
                Barrel(0f, 1.75f, 0.13f, 0.07f);
                C(Gunmetal, 0f, -0.02f, 0f, 1.5f, -0.02f, 0f, 0.07f);
                C(Gunmetal, 1.44f, -0.02f, 0f, 1.54f, -0.02f, 0f, 0.085f);
                S(Brass, 1.7f, 0.22f, 0f, 0.05f, 0.05f, 0.05f);
                P(Gunmetal, 0f, 0.2f, -0.6f, 0.22f, -0.52f, -0.1f, 0.12f, -0.1f, 0.2f, 0.22f);
                B(Steel, -0.16f, 0.1f, -0.1f, 0.3f, 0.12f, 0.02f, 0.01f);
                C(Wood, 0.5f, -0.03f, 0f, 1.12f, -0.03f, 0f, 0.125f);
                for (int i = 0; i < 6; i++) R(WoodDark, 0.56f + i * 0.1f, -0.03f, 0f, Vector3.right, 0.118f, 0.016f);
                P(Wood, 0f, 0.18f, -0.54f, 0.18f, -0.86f, 0.02f, -1.62f, 0f, -1.66f, -0.46f, -1.56f, -0.48f, -0.96f, -0.24f, -0.74f, -0.26f, -0.52f, -0.08f);
                B(Rubber, -1.67f, -0.23f, 0f, 0.07f, 0.48f, 0.19f, 0.02f);
                Trigger(-0.34f, -0.1f);
                return LongGun;
            };
            _makers["gun_saiga12"] = k =>
            {
                P(Gunmetal, 0f, 0.2f, -0.62f, 0.2f, -0.62f, -0.08f, 0.5f, -0.08f, 0.5f, 0.18f, 0.36f, 0.26f, -0.5f, 0.28f);
                P(Polymer, 0f, 0.26f, 0.46f, 0.24f, 0.46f, -0.1f, 1.02f, -0.06f, 1.02f, 0.26f);
                for (int i = 0; i < 4; i++) B(Black, 0.6f + i * 0.11f, 0.16f, -0.135f, 0.05f, 0.1f, 0.02f, 0f);
                Barrel(1f, 1.62f, 0.05f, 0.085f);
                C(Gunmetal, 0.9f, 0.2f, 0f, 1.2f, 0.2f, 0f, 0.05f);
                B(Gunmetal, 1.42f, 0.18f, 0f, 0.09f, 0.22f, 0.07f, 0.02f);
                P(Black, 0f, 0.2f, Bend(0.24f, -0.04f, 0.4f, 0.72f, -92f, 22f), 0.03f);
                for (int i = 0; i < 3; i++) B(Red, 0.27f + i * 0.03f, -0.22f - i * 0.17f, -0.105f, 0.22f, 0.1f, 0.02f, 0.01f, 4f + i * 7f);
                Grip(Polymer, -0.42f, -0.06f, 0.5f);
                Trigger(-0.14f, -0.08f);
                P(Polymer, 0f, 0.16f, -0.62f, 0.2f, -1.46f, 0.12f, -1.5f, -0.36f, -1.36f, -0.36f, -1.06f, -0.12f, -0.62f, -0.06f);
                C(Steel, 0.2f, 0.18f, -0.06f, 0.2f, 0.18f, -0.22f, 0.035f);
                return LongGun;
            };
            _makers["gun_ak74m"] = k =>
            {
                P(Gunmetal, 0f, 0.18f, -0.62f, 0.16f, -0.62f, -0.08f, 0.46f, -0.08f, 0.46f, 0.16f);
                P(Gunmetal, 0f, 0.16f, -0.62f, 0.15f, 0.36f, 0.15f, 0.3f, 0.27f, -0.54f, 0.29f);
                P(Wood, 0f, 0.24f, 0.42f, 0.12f, 0.42f, -0.12f, 0.98f, -0.08f, 0.98f, 0.12f);
                P(Wood, 0f, 0.18f, 0.46f, 0.15f, 0.94f, 0.15f, 0.94f, 0.28f, 0.5f, 0.28f);
                Barrel(0.96f, 1.76f, 0.04f, 0.045f);
                C(Gunmetal, 0.94f, 0.19f, 0f, 1.2f, 0.19f, 0f, 0.05f);
                P(Gunmetal, 0f, 0.09f, 1.38f, 0f, 1.48f, 0f, 1.5f, 0.28f, 1.42f, 0.28f);
                C(Gunmetal, 1.68f, 0.04f, 0f, 1.92f, 0.04f, 0f, 0.075f);
                B(Gunmetal, 0.4f, 0.3f, 0f, 0.14f, 0.09f, 0.08f, 0.02f);
                Mag(Mat("bakelite", Palette.HeroGinger * 0.72f, 0.6f), 0.2f, -0.04f, 0.24f, 0.86f, -94f, 42f);
                Grip(WoodDark, -0.42f, -0.06f, 0.48f);
                Trigger(-0.14f, -0.08f);
                P(Wood, 0f, 0.16f, -0.6f, 0.15f, -1.52f, 0.08f, -1.56f, -0.38f, -1.42f, -0.36f, -0.96f, -0.14f, -0.6f, -0.08f);
                B(Gunmetal, -1.55f, -0.15f, 0f, 0.05f, 0.47f, 0.17f, 0.01f);
                B(Steel, -0.1f, 0.05f, -0.1f, 0.34f, 0.05f, 0.02f, 0.01f, -6f);
                return LongGun;
            };
            _makers["gun_m4a1"] = k =>
            {
                P(Gunmetal, 0f, 0.18f, -0.6f, 0.2f, -0.6f, 0f, -0.36f, -0.12f, 0.06f, -0.12f, 0.1f, -0.2f, 0.4f, -0.2f, 0.42f, 0.2f);
                C(Black, 0.42f, 0.08f, 0f, 1.12f, 0.08f, 0f, 0.16f, 0.13f);
                for (int i = 0; i < 6; i++) R(Polymer, 0.48f + i * 0.11f, 0.08f, 0f, Vector3.right, 0.145f, 0.014f);
                P(Gunmetal, 0f, 0.09f, 1.06f, 0.1f, 1.3f, 0.1f, 1.16f, 0.46f, 1.08f, 0.46f);
                Barrel(1.1f, 1.7f, 0.08f, 0.045f);
                C(Gunmetal, 1.62f, 0.08f, 0f, 1.84f, 0.08f, 0f, 0.07f);
                k.Tube(Gunmetal, 0.045f, new Vector3(-0.5f, 0.2f, 0f), new Vector3(-0.46f, 0.42f, 0f), new Vector3(0.2f, 0.42f, 0f), new Vector3(0.32f, 0.2f, 0f));
                B(Gunmetal, -0.44f, 0.46f, 0f, 0.18f, 0.12f, 0.12f, 0.03f);
                Mag(Mat("alu", Palette.TurtleMetal * 0.75f, 0.5f, 0.3f), 0.24f, -0.18f, 0.24f, 0.62f, -92f, 18f);
                Grip(Black, -0.4f, -0.06f, 0.5f);
                Trigger(-0.13f, -0.12f, 0.28f, 0.18f);
                C(Gunmetal, -1.1f, 0.1f, 0f, -0.6f, 0.1f, 0f, 0.075f);
                P(Black, 0f, 0.2f, -0.86f, 0.2f, -1.46f, 0.2f, -1.48f, -0.32f, -1.36f, -0.32f, -1.2f, -0.02f, -0.86f, 0f);
                B(Olive, 0.02f, -0.03f, -0.1f, 0.3f, 0.06f, 0.02f, 0.01f);
                return LongGun;
            };
            _makers["gun_scarh"] = k =>
            {
                P(Tan, 0f, 0.22f, -0.62f, 0.34f, -0.62f, 0.06f, 1.06f, 0.06f, 1.06f, 0.34f);
                P(Tan, 0f, 0.2f, -0.56f, 0.08f, -0.52f, -0.12f, 0.46f, -0.16f, 0.52f, 0.08f);
                Rail(-0.6f, 1.06f, 0.37f);
                for (int i = 0; i < 5; i++) C(TanDark, 0.62f + i * 0.1f, 0.24f, -0.1f, 0.62f + i * 0.1f, 0.24f, -0.12f, 0.03f);
                B(Gunmetal, 0.8f, 0.06f, 0f, 0.5f, 0.06f, 0.16f, 0.01f);
                Barrel(1.04f, 1.6f, 0.16f, 0.055f);
                C(Gunmetal, 1.52f, 0.16f, 0f, 1.78f, 0.16f, 0f, 0.085f);
                P(Tan, 0f, 0.15f, Bend(0.26f, -0.12f, 0.32f, 0.54f, -90f, 8f), 0.025f);
                Grip(Black, -0.38f, -0.08f, 0.52f);
                Trigger(-0.1f, -0.13f, 0.28f, 0.18f);
                P(Tan, 0f, 0.2f, -0.6f, 0.3f, -1.42f, 0.36f, -1.5f, 0.28f, -1.52f, -0.34f, -1.38f, -0.34f, -1.24f, -0.08f, -0.96f, 0.02f, -0.6f, 0.04f);
                B(TanDark, -1.08f, 0.36f, 0f, 0.5f, 0.08f, 0.16f, 0.02f);
                B(Rubber, -1.52f, -0.02f, 0f, 0.06f, 0.62f, 0.2f, 0.02f);
                B(Gunmetal, 0.96f, 0.47f, 0f, 0.05f, 0.16f, 0.06f, 0.01f);
                B(Gunmetal, -0.5f, 0.46f, 0f, 0.08f, 0.14f, 0.1f, 0.01f);
                return LongGun;
            };
            _makers["gun_svd"] = k =>
            {
                P(Gunmetal, 0f, 0.17f, -0.52f, 0.16f, -0.52f, -0.08f, 0.44f, -0.08f, 0.5f, 0.16f, 0.3f, 0.24f, -0.44f, 0.24f);
                P(Wood, 0f, 0.2f, 0.46f, 0.2f, 0.46f, -0.08f, 1.24f, -0.02f, 1.24f, 0.18f);
                for (int i = 0; i < 4; i++) B(Void, 0.68f + i * 0.14f, 0.12f, -0.1f, 0.08f, 0.05f, 0.02f, 0.01f);
                Barrel(1.2f, 2.2f, 0.05f, 0.042f);
                C(Gunmetal, 1.2f, 0.14f, 0f, 1.44f, 0.14f, 0f, 0.04f);
                C(Gunmetal, 2.12f, 0.05f, 0f, 2.42f, 0.05f, 0f, 0.06f, 0.045f);
                P(Gunmetal, 0f, 0.07f, 2f, 0.04f, 2.08f, 0.04f, 2.1f, 0.25f, 2.02f, 0.25f);
                Mag(Gunmetal, 0.22f, -0.04f, 0.3f, 0.4f, -90f, 16f);
                P(Wood, 0f, 0.15f, -0.46f, 0.16f, -1.6f, 0.06f, -1.66f, 0f, -1.7f, -0.42f, -1.58f, -0.44f, -1f, -0.32f, -0.74f, -0.52f, -0.56f, -0.52f, -0.4f, -0.08f);
                P(Void, -0.03f, 0.13f, -0.78f, -0.02f, -1.34f, -0.08f, -1.34f, -0.2f, -0.96f, -0.18f, -0.84f, -0.26f);
                Trigger(-0.18f, -0.08f, 0.28f, 0.17f);
                Scope(-0.04f, 0.44f, 0.95f, 0.13f);
                return LongGun;
            };
            _makers["gun_awm"] = k =>
            {
                P(Olive, 0f, 0.2f, -0.5f, 0.06f, -1.02f, 0.06f, -1.2f, 0.14f, -1.72f, 0.12f, -1.76f, -0.42f, -1.62f, -0.44f, -1.16f, -0.26f, -0.86f, -0.48f, -0.68f, -0.5f, -0.52f, -0.16f, 0.4f, -0.14f, 1.02f, -0.08f, 1.06f, 0.06f);
                S(Void, -0.95f, -0.12f, -0.07f, 0.26f, 0.2f, 0.12f);
                C(Gunmetal, -0.56f, 0.12f, 0f, 0.62f, 0.12f, 0f, 0.09f);
                Barrel(0.6f, 2.05f, 0.12f, 0.062f);
                C(Gunmetal, 2f, 0.12f, 0f, 2.3f, 0.12f, 0f, 0.095f);
                B(Void, 2.1f, 0.12f, -0.085f, 0.05f, 0.09f, 0.04f, 0.01f);
                B(Void, 2.2f, 0.12f, -0.085f, 0.05f, 0.09f, 0.04f, 0.01f);
                B(Black, 0.1f, -0.22f, 0f, 0.36f, 0.24f, 0.13f, 0.02f);
                Trigger(-0.36f, -0.13f, 0.28f, 0.17f);
                k.Tube(Steel, 0.03f, new Vector3(-0.46f, 0.13f, -0.06f), new Vector3(-0.5f, 0.04f, -0.24f));
                S(Black, -0.51f, 0.02f, -0.28f, 0.11f, 0.11f, 0.11f);
                Scope(0.06f, 0.42f, 1.15f, 0.17f);
                B(OliveDark, -1.36f, 0.16f, 0f, 0.5f, 0.08f, 0.17f, 0.03f);
                B(Rubber, -1.77f, -0.15f, 0f, 0.07f, 0.56f, 0.21f, 0.02f);
                k.Tube(Gunmetal, 0.028f, new Vector3(0.9f, -0.06f, -0.05f), new Vector3(1.05f, -0.56f, -0.24f));
                k.Tube(Gunmetal, 0.028f, new Vector3(0.9f, -0.06f, 0.05f), new Vector3(1.05f, -0.56f, 0.24f));
                return LongGun;
            };
            _makers["gun_emp"] = k =>
            {
                P(Amber, 0f, 0.3f, -0.72f, 0.42f, -0.8f, 0.1f, 0.62f, 0.04f, 0.74f, 0.14f, 0.7f, 0.4f, 0.5f, 0.48f, -0.6f, 0.5f);
                P(Black, 0f, 0.32f, 0.44f, 0.05f, 0.72f, 0.07f, 0.9f, 0.14f, 0.88f, 0.42f, 0.62f, 0.46f, 0.44f, 0.46f);
                P(Black, 0f, 0.25f, -0.76f, 0.12f, -1f, -0.78f, -0.56f, -0.86f, -0.34f, -0.12f, 0f, -0.02f, 0.2f, 0.08f);
                for (int i = 0; i < 4; i++) B(Amber, -0.76f + i * 0.03f, -0.62f + i * 0.14f, -0.13f, 0.26f, 0.05f, 0.02f, 0f, 12f);
                Trigger(-0.12f, -0.02f, 0.42f, 0.32f);
                foreach (float y in new[] { 0.19f, 0.35f }) { C(Copper, 0.86f, y, 0f, 1.02f, y, 0f, 0.05f); S(GlowBlue, 1.03f, y, 0f, 0.1f, 0.1f, 0.1f); }
                k.Tube(GlowBlue, 0.022f, new Vector3(1.04f, 0.19f, 0f), new Vector3(1.18f, 0.24f, 0f), new Vector3(1.1f, 0.28f, 0f), new Vector3(1.24f, 0.33f, 0f), new Vector3(1.04f, 0.35f, 0f));
                Bolt(Black, -0.12f, 0.27f, -0.16f, 0.36f);
                B(GlowGreen, -0.52f, 0.36f, -0.155f, 0.2f, 0.09f, 0.02f, 0.01f);
                return ShortGun;
            };
        }

        /// <summary>Upright cartridge: case, rim and bullet.</summary>
        private static void Round(float x, float z, Material bullet, bool hollow, Material tip)
        {
            C(Brass, x, 0f, z, x, 0.06f, z, 0.24f);
            C(Brass, x, 0.05f, z, x, 0.1f, z, 0.2f);
            C(Brass, x, 0.09f, z, x, 0.98f, z, 0.24f);
            C(Brass, x, 0.96f, z, x, 1.12f, z, 0.24f, 0.18f);
            if (hollow)
            {
                C(bullet, x, 1.1f, z, x, 1.42f, z, 0.18f, 0.14f);
                H(bullet, x, 1.4f, z, x, 1.5f, z, 0.14f, 0.08f);
                C(Void, x, 1.35f, z, x, 1.46f, z, 0.08f);
                return;
            }
            C(bullet, x, 1.1f, z, x, 1.4f, z, 0.18f, 0.155f);
            C(tip ?? bullet, x, 1.38f, z, x, 1.62f, z, 0.155f, 0.085f);
            S(tip ?? bullet, x, 1.62f, z, 0.17f, 0.2f, 0.17f);
        }

        private static void Rounds(Material bullet, bool hollow, Material tip)
        {
            Round(-0.52f, 0.1f, bullet, hollow, tip);
            Round(0.52f, 0.1f, bullet, hollow, tip);
            Round(0f, -0.25f, bullet, hollow, tip);
        }

        /// <summary>A round standing on its base: case with a neck, then the bullet.</summary>
        private static void Bullet(float x, float z, float length, float radius, Material tip)
        {
            C(Brass, x, 0f, z, x, 0.07f, z, radius);
            C(Brass, x, 0.06f, z, x, 0.11f, z, radius * 0.84f);
            C(Brass, x, 0.1f, z, x, length, z, radius);
            C(Brass, x, length - 0.02f, z, x, length + 0.1f, z, radius, radius * 0.76f);
            S(tip, x, length + 0.08f, z, radius * 1.5f, radius * 1.4f + length * 0.45f, radius * 1.5f);
        }

        private static void Shell(float x, float z)
        {
            C(Brass, x, 0f, z, x, 0.07f, z, 0.33f);
            C(Brass, x, 0.06f, z, x, 0.4f, z, 0.29f);
            C(Red, x, 0.38f, z, x, 1.2f, z, 0.285f);
            C(Red, x, 1.18f, z, x, 1.26f, z, 0.285f, 0.2f);
        }

        private static void MagazineBody(PropKit k, Material m, float z)
        {
            P(m, z, 0.32f, Bend(0f, 0.75f, 0.6f, 1.6f, -94f, 20f), 0.04f);
            for (int i = 0; i < 3; i++) P(Black, z - 0.17f, 0.03f, Bend(-0.14f + i * 0.14f, 0.5f, 0.05f, 1.2f, -94f, 15f), 0.005f);
            C(Brass, -0.22f, 0.8f, z, 0.16f, 0.8f, z, 0.1f);
            C(Copper, 0.14f, 0.8f, z, 0.34f, 0.8f, z, 0.09f, 0.03f);
        }

        private static void AddAttachments()
        {
            _makers["muz_none"] = k =>
            {
                k.At(Vector3.zero, Quaternion.Euler(0f, 0f, 26f));
                H(Gunmetal, -1f, 0f, 0f, 0.9f, 0f, 0f, 0.2f, 0.11f);
                C(Void, 0.5f, 0f, 0f, 0.86f, 0f, 0f, 0.115f);
                for (int i = 0; i < 5; i++) R(Steel, 0.45f + i * 0.09f, 0f, 0f, Vector3.right, 0.2f, 0.025f);
                C(Gunmetal, -1.05f, 0f, 0f, -0.6f, 0f, 0f, 0.27f);
                k.At(0f, 0f, 0f);
                return new View { yaw = -38f, pitch = 16f };
            };
            _makers["muz_supp"] = k =>
            {
                k.At(Vector3.zero, Quaternion.Euler(0f, 0f, 26f));
                C(Black, -0.95f, 0f, 0f, 0.95f, 0f, 0f, 0.33f);
                H(Gunmetal, 0.9f, 0f, 0f, 0.98f, 0f, 0f, 0.3f, 0.12f);
                C(Void, 0.9f, 0f, 0f, 0.96f, 0f, 0f, 0.125f);
                R(Gunmetal, -0.55f, 0f, 0f, Vector3.right, 0.33f, 0.02f);
                R(Gunmetal, 0.55f, 0f, 0f, Vector3.right, 0.33f, 0.02f);
                C(Steel, -1.12f, 0f, 0f, -0.93f, 0f, 0f, 0.18f);
                B(White, 0f, 0.05f, -0.33f, 0.5f, 0.06f, 0.02f, 0f);
                k.At(0f, 0f, 0f);
                return new View { yaw = -38f, pitch = 16f };
            };
            _makers["muz_comp"] = k =>
            {
                k.At(Vector3.zero, Quaternion.Euler(0f, 0f, 26f));
                C(Steel, -0.8f, 0f, 0f, 0.8f, 0f, 0f, 0.34f);
                foreach (float x in new[] { -0.12f, 0.18f, 0.48f })
                {
                    B(Void, x, 0.02f, -0.24f, 0.13f, 0.36f, 0.24f, 0.03f);
                    B(Void, x, 0.29f, 0f, 0.13f, 0.12f, 0.24f, 0.03f);
                }
                C(Gunmetal, -0.86f, 0f, 0f, -0.42f, 0f, 0f, 0.38f, -1f, 6);
                C(Void, 0.7f, 0f, 0f, 0.815f, 0f, 0f, 0.13f);
                k.At(0f, 0f, 0f);
                return new View { yaw = -38f, pitch = 16f };
            };
            _makers["opt_iron"] = k =>
            {
                Rail(-0.9f, 0.9f, 0f);
                P(Gunmetal, 0f, 0.16f, 0.5f, 0.02f, 0.84f, 0.02f, 0.74f, 0.62f, 0.62f, 0.62f);
                R(Gunmetal, 0.68f, 0.76f, 0f, Vector3.right, 0.2f, 0.045f);
                C(White, 0.68f, 0.58f, 0f, 0.68f, 0.78f, 0f, 0.03f);
                B(Gunmetal, -0.62f, 0.2f, 0f, 0.36f, 0.4f, 0.34f, 0.04f);
                B(Gunmetal, -0.62f, 0.56f, -0.13f, 0.14f, 0.42f, 0.08f, 0.02f);
                B(Gunmetal, -0.62f, 0.56f, 0.13f, 0.14f, 0.42f, 0.08f, 0.02f);
                B(Gunmetal, -0.62f, 0.44f, 0f, 0.12f, 0.16f, 0.22f, 0.01f);
                return new View { yaw = -34f, pitch = 22f };
            };
            _makers["opt_reddot"] = k =>
            {
                k.At(Vector3.zero, Quaternion.Euler(0f, 26f, 0f));
                B(Black, 0f, 0f, 0f, 0.9f, 0.32f, 1.3f, 0.05f);
                B(Gunmetal, 0f, -0.2f, 0f, 0.6f, 0.14f, 1.2f, 0.02f);
                B(Black, -0.4f, 0.5f, -0.35f, 0.1f, 0.8f, 0.4f, 0.03f);
                B(Black, 0.4f, 0.5f, -0.35f, 0.1f, 0.8f, 0.4f, 0.03f);
                B(Black, 0f, 0.9f, -0.35f, 0.9f, 0.1f, 0.4f, 0.03f);
                B(Mat("holo", Palette.LinenBlue * 0.8f, 0.9f), 0f, 0.5f, -0.28f, 0.72f, 0.74f, 0.04f, 0.01f);
                k.Ring(GlowRed, new Vector3(0f, 0.5f, -0.32f), Vector3.forward, 0.17f, 0.018f, 30);
                S(GlowRed, 0f, 0.5f, -0.32f, 0.07f, 0.07f, 0.04f);
                B(Amber, 0f, 0.02f, -0.66f, 0.3f, 0.12f, 0.03f, 0.01f);
                k.At(0f, 0f, 0f);
                return new View { yaw = -4f, pitch = 20f };
            };
            _makers["opt_scope"] = k =>
            {
                C(Black, -0.7f, 0.2f, 0f, 0.4f, 0.2f, 0f, 0.26f);
                C(Black, 0.2f, 0.2f, 0f, 0.95f, 0.2f, 0f, 0.3f, 0.42f);
                C(Black, -1.05f, 0.2f, 0f, -0.55f, 0.2f, 0f, 0.33f);
                C(Lens, 0.85f, 0.2f, 0f, 0.97f, 0.2f, 0f, 0.35f);
                R(Gunmetal, 0.93f, 0.2f, 0f, Vector3.right, 0.38f, 0.035f);
                C(Gunmetal, -0.1f, 0.4f, 0f, -0.1f, 0.62f, 0f, 0.15f);
                C(Gunmetal, -0.1f, 0.2f, -0.2f, -0.1f, 0.2f, -0.42f, 0.14f);
                B(GlowRed, 0.12f, 0.47f, 0f, 0.5f, 0.05f, 0.06f, 0.01f);
                P(Gunmetal, 0f, 0.3f, -0.5f, 0.02f, -0.6f, -0.36f, 0.4f, -0.36f, 0.3f, 0.02f);
                return new View { yaw = -36f, pitch = 18f, roll = 6f };
            };
            _makers["tac_light"] = k =>
            {
                B(Black, -0.35f, 0f, 0f, 0.95f, 0.5f, 0.5f, 0.08f);
                Rail(-0.75f, 0.05f, 0.28f);
                C(Black, 0.08f, 0f, 0f, 0.62f, 0f, 0f, 0.28f, 0.4f);
                C(GlowWarm, 0.55f, 0f, 0f, 0.64f, 0f, 0f, 0.33f);
                R(Gunmetal, 0.61f, 0f, 0f, Vector3.right, 0.37f, 0.035f);
                B(Red, -0.84f, 0f, 0f, 0.06f, 0.22f, 0.36f, 0.02f);
                return new View { yaw = -42f, pitch = 18f, roll = 8f };
            };
            _makers["tac_laser"] = k =>
            {
                B(Tan, -0.1f, 0f, 0f, 1.5f, 0.5f, 0.8f, 0.09f);
                Rail(-0.6f, 0.4f, -0.29f);
                C(Black, 0.62f, 0.04f, -0.2f, 0.78f, 0.04f, -0.2f, 0.15f);
                C(Black, 0.62f, 0.04f, 0.18f, 0.78f, 0.04f, 0.18f, 0.15f);
                C(GlowRed, 0.75f, 0.04f, -0.2f, 1.7f, 0.04f, -0.2f, 0.035f);
                S(GlowRed, 0.79f, 0.04f, -0.2f, 0.1f, 0.16f, 0.16f);
                C(Black, -0.3f, 0.23f, 0f, -0.3f, 0.32f, 0f, 0.15f);
                B(Amber, 0.2f, 0f, -0.41f, 0.36f, 0.2f, 0.02f, 0.01f);
                return new View { yaw = -32f, pitch = 22f, roll = 6f };
            };
            _makers["mag_std"] = k => { MagazineBody(k, Mat("alu", Palette.TurtleMetal * 0.75f, 0.5f, 0.3f), 0f); return Front; };
            _makers["mag_quick"] = k =>
            {
                k.At(new Vector3(0.3f, 0.12f, 0.36f), Quaternion.identity);
                MagazineBody(k, Tan, 0f);
                k.At(new Vector3(-0.3f, -0.06f, 0f), Quaternion.identity);
                MagazineBody(k, Tan, 0f);
                k.At(0f, 0f, 0f);
                B(Red, 0.1f, 0.05f, 0.14f, 1.42f, 0.26f, 0.84f, 0.04f, -2f);
                return Front;
            };
            _makers["mag_drum"] = k =>
            {
                C(Gunmetal, -0.46f, 0f, 0.3f, -0.46f, 0f, -0.3f, 0.62f, -1f, 40);
                C(Gunmetal, 0.46f, 0f, 0.3f, 0.46f, 0f, -0.3f, 0.62f, -1f, 40);
                foreach (float x in new[] { -0.46f, 0.46f })
                {
                    R(Iron, x, 0f, -0.3f, Vector3.forward, 0.46f, 0.03f);
                    C(Iron, x, 0f, -0.28f, x, 0f, -0.36f, 0.14f);
                    for (int i = 0; i < 6; i++) B(Black, x + Mathf.Cos(i * 60f * Mathf.Deg2Rad) * 0.3f, Mathf.Sin(i * 60f * Mathf.Deg2Rad) * 0.3f, -0.31f, 0.2f, 0.05f, 0.03f, 0.01f, i * 60f);
                }
                B(Gunmetal, 0f, 0.62f, 0f, 0.42f, 0.7f, 0.36f, 0.04f);
                C(Brass, -0.18f, 1f, 0f, 0.12f, 1f, 0f, 0.1f);
                C(Copper, 0.1f, 1f, 0f, 0.3f, 1f, 0f, 0.09f, 0.03f);
                return Front;
            };
            _makers["ammo_fmj"] = k => { Rounds(Copper, false, null); return Front; };
            _makers["rounds_pistol"] = k => { Bullet(-0.5f, 0.12f, 0.62f, 0.27f, Copper); Bullet(0.5f, 0.12f, 0.62f, 0.27f, Copper); Bullet(0f, -0.3f, 0.62f, 0.27f, Copper); return Front; };
            _makers["rounds_rifle"] = k =>
            {
                for (int i = 0; i < 4; i++) Bullet(-0.6f + i * 0.4f, 0f, 1.25f, 0.17f, Copper);
                B(Olive, 0f, 0.14f, 0f, 1.72f, 0.24f, 0.46f, 0.04f); // stripper clip
                return Front;
            };
            _makers["rounds_shell"] = k => { Shell(-0.46f, 0.1f); Shell(0.46f, 0.1f); Shell(0f, -0.38f); return Front; };
            _makers["rounds_sniper"] = k => { Bullet(-0.3f, 0.08f, 1.7f, 0.25f, Steel); Bullet(0.34f, -0.12f, 1.7f, 0.25f, Steel); return Front; };
            _makers["rounds_cell"] = k =>
            {
                B(Navy, 0f, 0.55f, 0f, 0.95f, 1.1f, 0.5f, 0.08f);
                B(GlowBlue, 0f, 0.55f, -0.26f, 0.5f, 0.7f, 0.04f, 0.02f);
                B(Black, 0f, 0.05f, 0f, 1.02f, 0.16f, 0.56f, 0.03f);
                C(Brass, -0.24f, 1.08f, 0f, -0.24f, 1.34f, 0f, 0.09f);
                C(Brass, 0.24f, 1.08f, 0f, 0.24f, 1.34f, 0f, 0.09f);
                return Front;
            };
            _makers["ammo_ap"] = k => { Rounds(Steel, false, Black); return Front; };
            _makers["ammo_hp"] = k => { Rounds(Mat("hpRed", Palette.DangerCoral, 0.6f, 0.4f), true, null); return Front; };
        }

        private static void Fist(float y0, float y1, Material m)
        {
            C(m, 0f, y0, 0f, 0f, y1, 0f, 0.11f);
            for (float y = y0 + 0.07f; y < y1; y += 0.11f) R(Black, 0f, y, 0f, new Vector3(0.25f, 1f, 0f), 0.105f, 0.018f);
        }

        private static void Pin(float y)
        {
            B(Gunmetal, 0f, y, 0f, 0.26f, 0.2f, 0.24f, 0.03f);
            P(Steel, 0f, 0.14f, Bend(0.02f, y + 0.12f, 0.1f, 0.95f, -12f, -86f), 0.02f);
            R(Steel, -0.32f, y + 0.02f, -0.06f, new Vector3(0.3f, 0f, 1f), 0.19f, 0.03f);
        }

        private static void Canister(PropKit k, Material body, Material band)
        {
            C(body, 0f, -0.75f, 0f, 0f, 0.5f, 0f, 0.42f, -1f, 32);
            C(Gunmetal, 0f, 0.48f, 0f, 0f, 0.6f, 0f, 0.34f, 0.2f);
            C(band, 0f, 0.14f, 0f, 0f, 0.34f, 0f, 0.43f, -1f, 32);
            C(band, 0f, -0.62f, 0f, 0f, -0.52f, 0f, 0.43f, -1f, 32);
            Pin(0.66f);
        }

        private static void Vest(PropKit k, Material cloth, Material trim, int level)
        {
            float w = 1.2f + level * 0.08f;
            P(cloth, 0f, 0.42f, -w * 0.5f, -0.8f, w * 0.5f, -0.8f, w * 0.52f, 0.12f, w * 0.36f, 0.42f, w * 0.38f, 0.86f, w * 0.18f, 0.9f, w * 0.14f, 0.52f, -w * 0.14f, 0.52f, -w * 0.18f, 0.9f, -w * 0.38f, 0.86f, -w * 0.36f, 0.42f, -w * 0.52f, 0.12f);
            P(trim, -0.22f, 0.1f, -w * 0.34f, -0.6f, w * 0.34f, -0.6f, w * 0.36f, 0.2f, w * 0.24f, 0.4f, -w * 0.24f, 0.4f, -w * 0.36f, 0.2f);
            B(Black, -w * 0.28f, 0.74f, -0.22f, 0.16f, 0.2f, 0.06f, 0.02f);
            B(Black, w * 0.28f, 0.74f, -0.22f, 0.16f, 0.2f, 0.06f, 0.02f);
        }

        private static void AddGear()
        {
            _makers["melee_crowbar"] = k =>
            {
                k.Tube(Red, 0.09f, new Vector3(0f, -1.1f, 0f), new Vector3(0f, 0.9f, 0f), new Vector3(0.09f, 1.12f, 0f), new Vector3(0.28f, 1.2f, 0f), new Vector3(0.46f, 1.1f, 0f));
                P(Steel, 0f, 0.2f, 0.4f, 1.18f, 0.72f, 0.82f, 0.62f, 0.8f, 0.36f, 1.04f);
                P(Steel, 0f, 0.2f, -0.09f, -1.05f, 0.09f, -1.05f, 0.16f, -1.36f, 0.1f, -1.38f);
                Fist(-0.85f, -0.3f, Black);
                return Tilted;
            };
            _makers["melee_knife"] = k =>
            {
                P(Steel, 0f, 0.08f, -0.13f, -0.1f, 0.13f, -0.1f, 0.14f, 0.7f, 0.1f, 0.98f, -0.06f, 1.24f, -0.12f, 0.86f, -0.13f, 0.84f);
                B(Iron, 0.03f, 0.32f, -0.04f, 0.05f, 0.7f, 0.02f, 0.01f);
                for (int i = 0; i < 6; i++) B(Iron, -0.12f, 0.1f + i * 0.09f, 0f, 0.06f, 0.04f, 0.09f, 0f, 30f);
                B(Gunmetal, 0f, -0.14f, 0f, 0.5f, 0.09f, 0.18f, 0.03f);
                Fist(-0.86f, -0.18f, Olive);
                C(Gunmetal, 0f, -0.96f, 0f, 0f, -0.85f, 0f, 0.13f);
                return Tilted;
            };
            _makers["melee_bat"] = k =>
            {
                C(Wood, 0f, -0.35f, 0f, 0f, 0.4f, 0f, 0.085f, 0.18f);
                C(Wood, 0f, 0.38f, 0f, 0f, 1.25f, 0f, 0.18f, 0.2f);
                S(Wood, 0f, 1.24f, 0f, 0.4f, 0.22f, 0.4f);
                Fist(-1.05f, -0.35f, Mat("tapeRed", Palette.PropGasRed * 0.7f, 0.3f));
                C(Wood, 0f, -1.14f, 0f, 0f, -1.04f, 0f, 0.14f);
                C(WoodDark, 0f, 0.62f, 0f, 0f, 0.7f, 0f, 0.194f);
                C(WoodDark, 0f, 0.94f, 0f, 0f, 1.02f, 0f, 0.2f);
                return Tilted;
            };
            _makers["melee_pan"] = k =>
            {
                C(Black, 0f, 0.5f, 0.1f, 0f, 0.5f, -0.02f, 0.6f, 0.66f, 40);
                R(Gunmetal, 0f, 0.5f, -0.04f, Vector3.forward, 0.64f, 0.055f);
                C(Gunmetal, 0f, 0.5f, 0f, 0f, 0.5f, -0.035f, 0.56f, -1f, 40);
                B(Black, 0f, -0.55f, 0f, 0.2f, 0.95f, 0.12f, 0.05f);
                k.Ring(Black, new Vector3(0f, -1.08f, 0f), Vector3.forward, 0.12f, 0.05f, 24);
                P(Black, 0f, 0.12f, -0.2f, -0.02f, 0.2f, -0.02f, 0.1f, -0.3f, -0.1f, -0.3f);
                return new View { yaw = -20f, pitch = 20f, roll = 34f };
            };
            _makers["melee_axe"] = k =>
            {
                P(Wood, 0f, 0.13f, -0.09f, 1.1f, 0.08f, 1.1f, 0.1f, -0.7f, 0.2f, -1.15f, 0f, -1.2f, -0.1f, -0.7f);
                P(Red, 0f, 0.24f, -0.12f, 1.06f, 0.16f, 1.06f, 0.4f, 1.12f, 0.4f, 0.5f, 0.16f, 0.66f, -0.12f, 0.66f, -0.48f, 0.84f);
                P(Steel, 0f, 0.14f, 0.38f, 1.12f, 0.62f, 1.22f, 0.7f, 0.82f, 0.62f, 0.38f, 0.38f, 0.5f);
                B(Black, 0.03f, -0.7f, 0f, 0.26f, 0.5f, 0.17f, 0.04f, 2f);
                return new View { yaw = -14f, pitch = 14f, roll = 34f };
            };
            _makers["melee_baton"] = k =>
            {
                C(Black, 0f, -0.2f, 0f, 0f, 0.95f, 0f, 0.13f);
                foreach (float y in new[] { 0.2f, 0.42f, 0.64f }) R(GlowBlue, 0f, y, 0f, Vector3.up, 0.13f, 0.03f);
                C(Steel, -0.09f, 0.93f, 0f, -0.09f, 1.14f, 0f, 0.04f);
                C(Steel, 0.09f, 0.93f, 0f, 0.09f, 1.14f, 0f, 0.04f);
                k.Tube(GlowBlue, 0.024f, new Vector3(-0.09f, 1.15f, 0f), new Vector3(-0.02f, 1.28f, 0f), new Vector3(0.02f, 1.16f, 0f), new Vector3(0.09f, 1.15f, 0f));
                C(Gunmetal, 0f, -0.28f, 0f, 0f, -0.18f, 0f, 0.22f);
                Fist(-1f, -0.26f, Polymer);
                B(Amber, 0f, -0.05f, -0.13f, 0.1f, 0.14f, 0.05f, 0.02f);
                return Tilted;
            };
            _makers["melee_katana"] = k =>
            {
                P(Steel, 0f, 0.06f, Bend(0f, -0.35f, 0.15f, 1.9f, 97f, -16f, 0.1f, 12), 0.02f);
                P(White, -0.03f, 0.02f, Bend(0.045f, -0.3f, 0.04f, 1.8f, 97f, -16f, 0.03f, 12), 0.004f);
                C(Gold, 0f, -0.42f, 0f, 0f, -0.34f, 0f, 0.22f);
                C(Black, 0f, -1.15f, 0f, 0f, -0.42f, 0f, 0.09f);
                for (int i = 0; i < 5; i++) B(Red, 0f, -1.04f + i * 0.13f, -0.08f, 0.1f, 0.1f, 0.05f, 0.01f, 45f);
                C(Gold, 0f, -1.2f, 0f, 0f, -1.13f, 0f, 0.1f);
                return new View { yaw = -14f, pitch = 14f, roll = 42f };
            };

            _makers["thr_frag"] = k =>
            {
                S(Olive, 0f, -0.1f, 0f, 1.05f, 1.1f, 1.05f);
                R(OliveDark, 0f, -0.1f, 0f, Vector3.up, 0.51f, 0.025f);
                C(Amber, 0f, 0.28f, 0f, 0f, 0.36f, 0f, 0.38f, 0.34f);
                C(Gunmetal, 0f, 0.36f, 0f, 0f, 0.56f, 0f, 0.2f);
                Pin(0.6f);
                return Front;
            };
            _makers["thr_smoke"] = k => { Canister(k, Mat("smokeGrey", Palette.SmokeGray * 0.85f, 0.35f), White); return Front; };
            _makers["thr_flash"] = k =>
            {
                C(Gunmetal, 0f, -0.75f, 0f, 0f, 0.5f, 0f, 0.36f, -1f, 6);
                C(Black, 0f, -0.82f, 0f, 0f, -0.62f, 0f, 0.45f, -1f, 6);
                C(Black, 0f, 0.36f, 0f, 0f, 0.54f, 0f, 0.45f, -1f, 6);
                foreach (float y in new[] { -0.36f, -0.08f, 0.2f })
                    foreach (float a in new[] { 60f, 120f })
                        S(GlowWarm, Mathf.Cos(a * Mathf.Deg2Rad) * 0.34f, y, -Mathf.Sin(a * Mathf.Deg2Rad) * 0.34f, 0.19f, 0.19f, 0.19f);
                Pin(0.64f);
                return Front;
            };
            _makers["thr_molotov"] = k =>
            {
                Material liquid = Mat("fuel", Palette.HeroGinger * 0.8f, 0.9f, 0f, 0.25f), bottle = Mat("bottle", Palette.TurtleShell * 1.2f, 0.92f);
                C(liquid, 0f, -0.9f, 0f, 0f, 0f, 0f, 0.4f, -1f, 32);
                C(bottle, 0f, -0.02f, 0f, 0f, 0.3f, 0f, 0.4f, 0.15f, 32);
                C(bottle, 0f, 0.28f, 0f, 0f, 0.72f, 0f, 0.14f);
                R(bottle, 0f, 0.7f, 0f, Vector3.up, 0.14f, 0.035f);
                B(Cream, 0f, -0.42f, -0.4f, 0.4f, 0.4f, 0.04f, 0.01f);
                P(Cream, 0f, 0.12f, Bend(0f, 0.66f, 0.17f, 0.5f, 86f, 60f, 0.26f), 0.03f);
                P(Mat("fireOut", Palette.HeroGinger, 0.3f, 0f, 1f), -0.06f, 0.14f, -0.42f, 0.86f, -0.52f, 1.12f, -0.36f, 1.36f, -0.34f, 1.6f, -0.14f, 1.34f, -0.04f, 1.42f, 0.02f, 1.08f, -0.1f, 0.86f);
                P(GlowWarm, -0.15f, 0.08f, -0.34f, 0.92f, -0.38f, 1.1f, -0.28f, 1.34f, -0.14f, 1.1f, -0.16f, 0.92f);
                return new View { yaw = -14f, pitch = 14f, roll = -12f };
            };
            _makers["thr_decoy"] = k =>
            {
                for (int i = 0; i < 3; i++)
                {
                    float x = -0.36f + i * 0.36f, z = i == 1 ? -0.16f : 0.05f;
                    C(Red, x, -0.7f, z, x, 0.5f, z, 0.2f);
                    C(Amber, x, 0.48f, z, x, 0.56f, z, 0.2f);
                    C(Amber, x, -0.76f, z, x, -0.68f, z, 0.2f);
                    k.Tube(Cream, 0.022f, new Vector3(x, 0.55f, z), new Vector3(x * 0.6f, 0.78f, z), new Vector3(0.1f, 0.98f, 0f));
                }
                B(Black, 0f, 0.1f, -0.06f, 1.16f, 0.14f, 0.66f, 0.05f);
                B(Black, 0f, -0.34f, -0.06f, 1.16f, 0.14f, 0.66f, 0.05f);
                S(GlowWarm, 0.12f, 1.02f, 0f, 0.2f, 0.2f, 0.2f);
                for (int i = 0; i < 5; i++) B(GlowWarm, 0.12f + Mathf.Cos(i * 72f * Mathf.Deg2Rad) * 0.2f, 1.02f + Mathf.Sin(i * 72f * Mathf.Deg2Rad) * 0.2f, 0f, 0.16f, 0.045f, 0.04f, 0.01f, i * 72f);
                return Front;
            };
            _makers["thr_emp"] = k =>
            {
                S(Gunmetal, 0f, -0.1f, 0f, 1.05f, 1.05f, 1.05f);
                R(GlowBlue, 0f, -0.1f, 0f, Vector3.up, 0.5f, 0.055f);
                R(Copper, 0f, 0.08f, 0f, Vector3.up, 0.48f, 0.035f);
                R(Copper, 0f, -0.28f, 0f, Vector3.up, 0.48f, 0.035f);
                C(Gunmetal, 0f, 0.36f, 0f, 0f, 0.56f, 0f, 0.2f);
                k.At(0f, 0f, 0f, 14f);
                Bolt(GlowBlue, 0f, -0.08f, -0.55f, 0.5f);
                k.At(0f, 0f, 0f);
                Pin(0.6f);
                return Front;
            };
            _makers["thr_catnip"] = k =>
            {
                Canister(k, Purple, Green);
                k.At(0f, 0f, 0f, 14f);
                Paw(White, 0f, -0.16f, -0.42f, 0.42f);
                k.At(0f, 0f, 0f);
                return Front;
            };

            _makers["arm_0"] = k =>
            {
                P(Olive, 0f, 0.36f, -0.56f, -0.8f, 0.56f, -0.8f, 0.58f, 0.3f, 0.86f, -0.34f, 1.12f, -0.22f, 0.8f, 0.62f, 0.3f, 0.84f, 0f, 0.7f, -0.3f, 0.84f, -0.8f, 0.62f, -1.12f, -0.22f, -0.86f, -0.34f, -0.58f, 0.3f);
                P(OliveDark, -0.19f, 0.06f, -0.3f, 0.84f, 0f, 0.36f, 0.3f, 0.84f, 0.14f, 0.88f, 0f, 0.66f, -0.14f, 0.88f);
                B(OliveDark, 0f, -0.2f, -0.18f, 0.05f, 1.1f, 0.04f, 0.01f);
                for (int i = 0; i < 4; i++) C(Brass, 0.07f, 0.2f - i * 0.28f, -0.17f, 0.07f, 0.2f - i * 0.28f, -0.21f, 0.045f);
                foreach (float x in new[] { -0.32f, 0.32f }) { B(OliveDark, x, -0.42f, -0.19f, 0.36f, 0.36f, 0.06f, 0.02f); B(Olive, x, -0.27f, -0.22f, 0.38f, 0.1f, 0.05f, 0.02f); }
                return Front;
            };
            _makers["arm_1"] = k =>
            {
                Vest(k, Navy, Mat("navyDark", Palette.LinenBlue * 0.6f, 0.3f), 1);
                for (int i = 0; i < 3; i++) B(Navy, 0f, -0.42f + i * 0.24f, -0.28f, 0.78f, 0.06f, 0.03f, 0.01f);
                B(White, 0f, 0.26f, -0.28f, 0.42f, 0.12f, 0.03f, 0.01f);
                return Front;
            };
            _makers["arm_2"] = k =>
            {
                Vest(k, Olive, OliveDark, 2);
                for (int i = 0; i < 3; i++) { B(Olive, -0.32f + i * 0.32f, -0.4f, -0.36f, 0.28f, 0.44f, 0.2f, 0.05f); B(OliveDark, -0.32f + i * 0.32f, -0.22f, -0.42f, 0.29f, 0.14f, 0.12f, 0.03f); }
                B(OliveDark, 0f, 0.14f, -0.28f, 0.8f, 0.2f, 0.06f, 0.02f);
                C(Red, 0.26f, 0.32f, -0.26f, 0.26f, 0.32f, -0.31f, 0.07f);
                return Front;
            };
            _makers["arm_3"] = k =>
            {
                Material plate = Mat("plate", Palette.GearSlate * 1.35f, 0.5f, 0.35f);
                Vest(k, Black, Polymer, 3);
                P(plate, -0.32f, 0.16f, -0.5f, -0.3f, 0.5f, -0.3f, 0.52f, 0.3f, 0.34f, 0.5f, -0.34f, 0.5f, -0.52f, 0.3f);
                B(plate, 0f, -0.56f, -0.3f, 1.04f, 0.36f, 0.16f, 0.05f);
                S(plate, -0.76f, 0.56f, 0f, 0.56f, 0.6f, 0.62f);
                S(plate, 0.76f, 0.56f, 0f, 0.56f, 0.6f, 0.62f);
                P(plate, -0.06f, 0.5f, -0.34f, 0.62f, 0.34f, 0.62f, 0.4f, 0.96f, 0.2f, 0.84f, -0.2f, 0.84f, -0.4f, 0.96f);
                B(Red, 0f, 0.12f, -0.42f, 0.5f, 0.07f, 0.03f, 0.01f);
                foreach (float x in new[] { -0.4f, 0.4f }) C(Steel, x, -0.2f, -0.38f, x, -0.2f, -0.43f, 0.05f);
                return Front;
            };

            _makers["meal_fish"] = k =>
            {
                C(White, 0f, 0f, 0f, 0f, 0.1f, 0f, 0.7f, 1.1f, 44);
                R(Blue, 0f, 0.1f, 0f, Vector3.up, 1.09f, 0.045f);
                k.At(new Vector3(-0.06f, 0.24f, 0f), Quaternion.Euler(90f, -14f, 0f));
                Fish(Mat("grilled", Palette.HeroGinger * 0.85f, 0.55f), 0f, 0f, 0f, 1.15f, 0.2f);
                for (int i = 0; i < 4; i++) B(WoodDark, -0.22f + i * 0.2f, 0f, -0.1f, 0.05f, 0.36f, 0.04f, 0.01f, 18f);
                S(White, -0.42f, 0.08f, -0.09f, 0.13f, 0.13f, 0.06f);
                k.At(0f, 0f, 0f);
                C(Amber, 0.5f, 0.12f, -0.56f, 0.5f, 0.18f, -0.56f, 0.2f);
                S(Green, -0.55f, 0.18f, -0.6f, 0.26f, 0.12f, 0.2f);
                S(Green, -0.36f, 0.18f, -0.7f, 0.22f, 0.12f, 0.18f);
                return Above;
            };
            _makers["meal_milk"] = k =>
            {
                C(Blue, 0f, 0f, 0f, 0f, 0.95f, 0f, 0.5f, 0.58f, 36);
                R(Blue, 0f, 0.95f, 0f, Vector3.up, 0.55f, 0.045f);
                C(White, 0f, 0.86f, 0f, 0f, 0.94f, 0f, 0.53f, -1f, 36);
                k.Ring(Blue, new Vector3(0.66f, 0.5f, 0f), Vector3.forward, 0.25f, 0.075f, 28);
                k.At(0f, 0f, 0f, 12f);
                Paw(White, 0f, 0.44f, -0.52f, 0.5f);
                k.At(0f, 0f, 0f);
                C(Wood, 0.1f, 0.8f, 0.1f, 0.36f, 1.42f, 0.2f, 0.035f);
                for (int i = 0; i < 4; i++) R(Amber, 0.34f + i * 0.025f, 1.38f + i * 0.06f, 0.19f + i * 0.01f, new Vector3(0.38f, 0.9f, 0.14f), i == 0 || i == 3 ? 0.07f : 0.1f, 0.035f);
                foreach (float x in new[] { -0.26f, 0.02f }) P(Mat("steam", Palette.HeroCream, 0.1f), 0f, 0.05f, Bend(x, 1.06f, 0.06f, 0.46f, 60f, 60f, 0.03f), 0.01f);
                return new View { yaw = -16f, pitch = 28f };
            };
            _makers["meal_mre"] = k =>
            {
                C(Iron, 0f, 0f, 0f, 0f, 0.5f, 0f, 0.8f, 0.9f, 40);
                R(Steel, 0f, 0.5f, 0f, Vector3.up, 0.88f, 0.04f);
                C(Mat("stew", Palette.PropAwningWarm, 0.7f), 0f, 0.4f, 0f, 0f, 0.48f, 0f, 0.84f, -1f, 40);
                foreach (var p in new[] { new Vector2(-0.4f, 0.2f), new Vector2(0.1f, -0.42f), new Vector2(0.42f, 0.22f), new Vector2(-0.1f, 0.5f) }) S(Bronze, p.x, 0.5f, p.y, 0.32f, 0.22f, 0.3f);
                foreach (var p in new[] { new Vector2(-0.3f, -0.3f), new Vector2(0.42f, -0.16f), new Vector2(0.06f, 0.12f) }) C(Orange, p.x, 0.46f, p.y, p.x, 0.54f, p.y, 0.12f);
                foreach (var p in new[] { new Vector2(-0.08f, -0.12f), new Vector2(0.22f, 0.46f), new Vector2(-0.56f, -0.04f), new Vector2(0.3f, -0.5f) }) S(Green, p.x, 0.5f, p.y, 0.13f, 0.12f, 0.13f);
                B(Steel, 1.06f, 0.42f, -0.1f, 0.5f, 0.05f, 0.18f, 0.02f, 8f);
                return Above;
            };
            _makers["meal_soup"] = k =>
            {
                C(Blue, 0f, 0f, 0f, 0f, 0.5f, 0f, 0.55f, 0.92f, 40);
                R(White, 0f, 0.5f, 0f, Vector3.up, 0.9f, 0.045f);
                C(Mat("cream", Palette.HeroCream, 0.6f), 0f, 0.4f, 0f, 0f, 0.515f, 0f, 0.86f, -1f, 40);
                k.At(new Vector3(-0.08f, 0.54f, 0.04f), Quaternion.Euler(90f, 24f, 0f));
                Fish(Mat("grilled", Palette.HeroGinger * 0.85f, 0.55f), 0f, 0f, 0f, 0.82f, 0.15f);
                k.At(0f, 0f, 0f);
                foreach (var p in new[] { new Vector2(0.45f, 0.3f), new Vector2(0.36f, -0.42f), new Vector2(-0.5f, 0.36f) }) C(Orange, p.x, 0.45f, p.y, p.x, 0.56f, p.y, 0.11f);
                foreach (var p in new[] { new Vector2(-0.45f, -0.35f), new Vector2(0.05f, 0.55f), new Vector2(0.6f, -0.08f), new Vector2(-0.02f, -0.6f) }) S(Green, p.x, 0.52f, p.y, 0.15f, 0.1f, 0.15f);
                return Above;
            };
            _makers["meal_hotpot"] = k =>
            {
                C(Red, 0f, 0f, 0f, 0f, 0.55f, 0f, 0.8f, 0.95f, 40);
                R(Brass, 0f, 0.55f, 0f, Vector3.up, 0.93f, 0.05f);
                foreach (float x in new[] { -1f, 1f }) k.Ring(Brass, new Vector3(x * 1.02f, 0.44f, 0f), Vector3.forward, 0.15f, 0.045f, 20);
                C(Mat("stew", Palette.PropAwningWarm, 0.7f), 0f, 0.42f, 0f, 0f, 0.565f, 0f, 0.89f, -1f, 40);
                C(Brass, 0f, 0.4f, 0f, 0f, 1.0f, 0f, 0.26f, 0.2f, 28);
                R(Brass, 0f, 1.0f, 0f, Vector3.up, 0.2f, 0.035f);
                foreach (var p in new[] { new Vector2(-0.5f, 0.3f), new Vector2(0.52f, 0.28f), new Vector2(0.06f, -0.58f) }) S(Bronze, p.x, 0.57f, p.y, 0.32f, 0.22f, 0.28f);
                foreach (var p in new[] { new Vector2(-0.5f, -0.28f), new Vector2(0.05f, 0.58f) }) C(White, p.x, 0.48f, p.y, p.x, 0.61f, p.y, 0.16f);
                foreach (var p in new[] { new Vector2(-0.5f, -0.28f), new Vector2(0.05f, 0.58f) }) S(Amber, p.x, 0.61f, p.y, 0.15f, 0.08f, 0.15f);
                foreach (var p in new[] { new Vector2(0.46f, -0.32f), new Vector2(-0.24f, -0.5f), new Vector2(-0.24f, 0.56f), new Vector2(0.68f, 0f) }) S(Green, p.x, 0.57f, p.y, 0.2f, 0.12f, 0.18f);
                return Above;
            };
        }
    }
}
#endif
