#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using static Scrappaw.Editor.PropLibrary;

namespace Scrappaw.Editor
{
    // Street furniture, vehicles and stalls. Frames sit where the original box or group was, so sizes match its colliders.
    public static partial class DistrictBuilder
    {
        private static int _stallIndex;

        // ------------------------------------------------------------------ street

        internal static void BusStop(PropKit k)
        {
            k.Box(_dark, new Vector3(-1.1f, 1.35f, 0f), new Vector3(0.1f, 2.7f, 5.2f), 0.02f);
            for (int i = 0; i < 3; i++) k.Box(_carGlass, new Vector3(-1.06f, 1.5f, (i - 1) * 1.7f), new Vector3(0.12f, 1.8f, 1.5f), 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_dark, new Vector3(-1.1f, 0f, s * 2.6f), new Vector3(-1.1f, 2.75f, s * 2.6f), 0.07f);
                k.Cyl(_dark, new Vector3(0.7f, 0f, s * 2.6f), new Vector3(0.7f, 2.75f, s * 2.6f), 0.05f);
            }
            k.Box(_teal, new Vector3(-0.2f, 2.8f, 0f), new Vector3(2.2f, 0.12f, 5.6f), 0.04f);
            for (int i = 0; i < 9; i++) k.Box(_teal, new Vector3(-0.2f, 2.88f, -2.5f + i * 0.625f), new Vector3(2.16f, 0.06f, 0.14f), 0.02f);
            for (int i = 0; i < 3; i++) k.Box(_woodLight, new Vector3(-0.72f + i * 0.2f, 0.62f, 0f), new Vector3(0.17f, 0.07f, 3.6f), 0.02f);
            for (int s = -1; s <= 1; s += 2) k.Box(_dark, new Vector3(-0.52f, 0.3f, s * 1.4f), new Vector3(0.6f, 0.6f, 0.08f), 0.02f);
            k.Box(_dark, new Vector3(-0.2f, 3.25f, -2.75f), new Vector3(2.3f, 0.56f, 0.08f), 0.02f, Quaternion.Euler(28f, 0f, 0f));
            k.Picture(_boardBus, new Vector3(-0.2f, 3.25f, -2.81f), 2.2f, 0.46f, Quaternion.Euler(28f, 0f, 0f));
        }

        internal static void Dumpster(PropKit k, Material mat)
        {
            k.Box(mat, new Vector3(0f, 0.7f, 0f), new Vector3(2.3f, 1.1f, 1.4f), 0.05f);
            for (int i = 0; i < 5; i++) k.Box(mat, new Vector3(-0.95f + i * 0.475f, 0.68f, 0f), new Vector3(0.1f, 1.0f, 1.52f), 0.02f);
            k.Box(_dark, new Vector3(0f, 1.24f, 0f), new Vector3(2.44f, 0.1f, 1.54f), 0.03f);
            k.Box(_black, new Vector3(-0.6f, 1.33f, 0.02f), new Vector3(1.16f, 0.07f, 1.5f), 0.03f);
            k.Box(_black, new Vector3(0.6f, 1.62f, 0.55f), new Vector3(1.16f, 0.07f, 1.2f), 0.03f, Quaternion.Euler(-52f, 0f, 0f)); // open lid
            k.Ball(_rubber, new Vector3(0.5f, 1.3f, -0.15f), new Vector3(0.8f, 0.55f, 0.75f), 10);  // bin bags
            k.Ball(_fabricBlue, new Vector3(0.95f, 1.28f, 0.1f), new Vector3(0.5f, 0.4f, 0.5f), 9);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2) k.Cyl(_rubber, new Vector3(a * 0.95f - 0.05f, 0.1f, b * 0.55f), new Vector3(a * 0.95f + 0.05f, 0.1f, b * 0.55f), 0.1f, -1f, 10);
            k.Ball(_rubber, new Vector3(-1.5f, 0.24f, -0.5f), new Vector3(0.62f, 0.5f, 0.6f), 10);
        }

        internal static void JerseyBarrier(PropKit k)
        {
            k.Box(_wall, new Vector3(0f, 0.14f, 0f), new Vector3(3.4f, 0.28f, 0.74f), 0.04f);
            for (int s = -1; s <= 1; s += 2) k.Box(_wall, new Vector3(0f, 0.36f, s * 0.17f), new Vector3(3.36f, 0.42f, 0.2f), 0.03f, Quaternion.Euler(s * -24f, 0f, 0f));
            k.Box(_wall, new Vector3(0f, 0.62f, 0f), new Vector3(3.36f, 0.84f, 0.32f), 0.05f);
            k.Box(_hazard, new Vector3(0f, 0.84f, -0.165f), new Vector3(3.2f, 0.22f, 0.02f), 0f);
            for (int s = -1; s <= 1; s += 2) k.Ball(_bulb, new Vector3(s * 1.4f, 1.1f, 0f), new Vector3(0.14f, 0.16f, 0.14f), 8);
        }

        private static void Signpost(PropKit k)
        {
            k.Cyl(_dark, Vector3.zero, new Vector3(0f, 2.95f, 0f), 0.07f);
            k.Ball(_brass, new Vector3(0f, 2.98f, 0f), Vector3.one * 0.18f, 10);
            Quaternion tilt = Quaternion.Euler(20f, 0f, 0f);
            k.Box(_woodDark, new Vector3(0.55f, 2.5f, -0.1f), new Vector3(1.75f, 0.42f, 0.07f), 0.02f, tilt);
            k.Picture(_boardMarket, new Vector3(0.55f, 2.5f, -0.15f), 1.7f, 0.36f, tilt);
            k.Box(_woodDark, new Vector3(-0.5f, 2.02f, -0.1f), new Vector3(1.75f, 0.42f, 0.07f), 0.02f, tilt);
            k.Picture(_boardGarage, new Vector3(-0.5f, 2.02f, -0.15f), 1.7f, 0.36f, tilt);
        }

        internal static void Wheel(PropKit k, Vector3 c, float r, float w)
        {
            k.Cyl(_rubber, c + Vector3.left * w * 0.5f, c + Vector3.right * w * 0.5f, r, -1f, 18, 0.05f);
            k.Cyl(_steel, c + Vector3.left * (w * 0.5f + 0.012f), c + Vector3.right * (w * 0.5f + 0.012f), r * 0.55f, -1f, 12, 0.01f);
        }

        internal static void Handcart(PropKit k)
        {
            for (int i = 0; i < 5; i++) k.Box(_woodLight, new Vector3(-0.52f + i * 0.26f, 0.5f, 0f), new Vector3(0.24f, 0.06f, 2.1f), 0.015f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, new Vector3(s * 0.62f, 0.64f, 0.05f), new Vector3(0.06f, 0.22f, 2.0f), 0.015f);
                k.Cyl(_woodDark, new Vector3(s * 0.5f, 0.5f, -1.0f), new Vector3(s * 0.45f, 0.95f, -1.55f), 0.035f, -1f, 8);
                k.Ring(_rubber, new Vector3(s * 0.74f, 0.38f, 0.2f), Vector3.right, 0.33f, 0.05f, 18);
                for (int a = 0; a < 4; a++)
                {
                    Vector3 d = Quaternion.Euler(a * 45f, 0f, 0f) * Vector3.up * 0.32f;
                    k.Cyl(_steel, new Vector3(s * 0.74f, 0.38f, 0.2f) - d, new Vector3(s * 0.74f, 0.38f, 0.2f) + d, 0.012f, -1f, 4);
                }
            }
            k.Cyl(_woodDark, new Vector3(-0.46f, 0.95f, -1.55f), new Vector3(0.46f, 0.95f, -1.55f), 0.03f, -1f, 8);
            k.Box(_fabricRust, new Vector3(-0.2f, 0.72f, 0.45f), new Vector3(0.7f, 0.36f, 0.85f), 0.14f);
            for (int i = 0; i < 7; i++) k.Ball(i % 3 == 0 ? _leafWarm : _amber, new Vector3(-0.35f + i % 4 * 0.24f, 0.64f + (i > 3 ? 0.14f : 0f), -0.55f + i / 4 * 0.22f), Vector3.one * 0.26f, 8);
        }

        internal static void Truck(PropKit k)
        {
            k.Box(_dark, new Vector3(0f, 0.62f, -0.2f), new Vector3(1.6f, 0.3f, 8.2f), 0.03f);
            k.Box(_teal, new Vector3(0f, 1.15f, 3.15f), new Vector3(2.5f, 1.1f, 2.2f), 0.16f);
            k.Box(_carGlass, new Vector3(0f, 1.85f, 3.15f), new Vector3(2.34f, 0.7f, 1.95f), 0.14f);
            k.Box(_teal, new Vector3(0f, 2.26f, 3.05f), new Vector3(2.36f, 0.16f, 1.8f), 0.07f);
            for (int a = -1; a <= 1; a += 2) foreach (float z in new[] { 2.3f, 3.1f, 3.98f }) k.Box(_teal, new Vector3(a * 1.13f, 1.85f, z), new Vector3(0.1f, 0.8f, 0.12f), 0.02f);
            k.Box(_dark, new Vector3(0f, 0.62f, 4.32f), new Vector3(2.5f, 0.3f, 0.2f), 0.06f);
            for (int a = -1; a <= 1; a += 2) k.Ball(_bulb, new Vector3(a * 0.9f, 0.98f, 4.26f), new Vector3(0.3f, 0.3f, 0.12f), 10);
            k.Box(_cream, new Vector3(0f, 1.72f, -1.2f), new Vector3(2.76f, 2.5f, 6.1f), 0.05f);
            for (int i = 0; i < 11; i++) k.Box(_cream, new Vector3(0f, 1.72f, -4.0f + i * 0.56f), new Vector3(2.86f, 2.56f, 0.09f), 0.02f);
            for (int s = -1; s <= 1; s += 2) k.Box(_red, new Vector3(s * 1.42f, 1.3f, -1.2f), new Vector3(0.02f, 0.3f, 6.0f), 0f);
            k.Picture(_rustStain, new Vector3(0.3f, 3.015f, -2.4f), 2.2f, 3.2f, Quaternion.Euler(90f, 20f, 0f));
            k.Box(_dark, new Vector3(0f, 0.55f, -4.35f), new Vector3(2.7f, 0.2f, 0.14f), 0.03f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_steel, new Vector3(s * 0.5f, 0.6f, -4.3f), new Vector3(s * 0.5f, 2.8f, -4.3f), 0.03f, -1f, 6);
                k.Box(_tail, new Vector3(s * 1.15f, 0.72f, -4.4f), new Vector3(0.3f, 0.12f, 0.06f), 0.02f);
                foreach (float z in new[] { 3.1f, -0.4f, -3.0f }) Wheel(k, new Vector3(s * 1.28f, 0.48f, z), 0.48f, 0.36f);
            }
        }

        internal static void Forklift(PropKit k)
        {
            k.Box(_amber, new Vector3(0f, 0.62f, -0.25f), new Vector3(1.3f, 0.7f, 1.9f), 0.12f);
            k.Box(_black, new Vector3(0f, 0.9f, -0.95f), new Vector3(1.3f, 0.5f, 0.55f), 0.12f);
            k.Box(_rubber, new Vector3(0f, 1.06f, -0.3f), new Vector3(0.6f, 0.14f, 0.55f), 0.05f);
            k.Box(_rubber, new Vector3(0f, 1.36f, -0.6f), new Vector3(0.6f, 0.6f, 0.14f), 0.05f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_dark, new Vector3(s * 0.58f, 0.95f, -1.0f), new Vector3(s * 0.55f, 2.15f, -0.75f), 0.045f, -1f, 8);
                k.Cyl(_dark, new Vector3(s * 0.58f, 0.95f, 0.6f), new Vector3(s * 0.55f, 2.15f, 0.35f), 0.045f, -1f, 8);
                k.Box(_dark, new Vector3(s * 0.4f, 1.3f, 0.95f), new Vector3(0.12f, 2.4f, 0.14f), 0.02f);
                k.Box(_steel, new Vector3(s * 0.38f, 0.14f, 1.55f), new Vector3(0.16f, 0.07f, 1.2f), 0.02f);
                Wheel(k, new Vector3(s * 0.62f, 0.32f, 0.55f), 0.32f, 0.26f);
                Wheel(k, new Vector3(s * 0.62f, 0.27f, -0.85f), 0.27f, 0.22f);
            }
            for (int i = 0; i < 4; i++) k.Box(_dark, new Vector3(0f, 2.17f, -0.75f + i * 0.36f), new Vector3(1.2f, 0.05f, 0.1f), 0.01f);
            foreach (float y in new[] { 0.5f, 1.3f, 2.4f }) k.Box(_dark, new Vector3(0f, y, 0.97f), new Vector3(0.94f, 0.1f, 0.1f), 0.02f);
            k.Ring(_rubber, new Vector3(0f, 1.32f, 0.22f), new Vector3(0f, 0.7f, -0.7f), 0.2f, 0.025f, 14);
            k.Ball(_bulb, new Vector3(0f, 2.28f, -0.6f), new Vector3(0.18f, 0.2f, 0.18f), 8);
            k.Box(_hazard, new Vector3(0f, 0.72f, -1.235f), new Vector3(1.2f, 0.3f, 0.02f), 0f);
        }

        // ------------------------------------------------------------------ cars

        internal static void Car(PropKit k, Material paint, bool wreck, float y = 0f)
        {
            Vector3 u = Vector3.up * y;
            k.Box(paint, u + new Vector3(0f, 0.66f, 0f), new Vector3(2.26f, 0.5f, 4.75f), 0.17f);
            k.Box(_dark, u + new Vector3(0f, 0.42f, 0f), new Vector3(2.16f, 0.2f, 4.5f), 0.04f);
            k.Box(paint, u + new Vector3(0f, 0.93f, 1.5f), new Vector3(2.0f, 0.16f, 1.55f), 0.07f);
            k.Box(paint, u + new Vector3(0f, 0.93f, -1.85f), new Vector3(2.0f, 0.16f, 0.95f), 0.07f);
            k.Box(_carGlass, u + new Vector3(0f, 1.2f, -0.35f), new Vector3(1.86f, 0.55f, 2.3f), 0.2f);
            k.Box(paint, u + new Vector3(0f, 1.5f, -0.42f), new Vector3(1.72f, 0.13f, 1.75f), 0.06f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(paint, u + new Vector3(s * 0.86f, 1.2f, 0.62f), new Vector3(0.09f, 0.62f, 0.11f), 0.02f, Quaternion.Euler(-28f, 0f, 0f));
                k.Box(paint, u + new Vector3(s * 0.9f, 1.2f, -0.35f), new Vector3(0.08f, 0.56f, 0.12f), 0.02f);
                k.Box(paint, u + new Vector3(s * 0.86f, 1.2f, -1.36f), new Vector3(0.1f, 0.62f, 0.16f), 0.02f, Quaternion.Euler(24f, 0f, 0f));
                k.Box(_steel, u + new Vector3(s * 1.14f, 0.78f, 0.1f), new Vector3(0.03f, 0.05f, 0.24f), 0.01f);
                k.Box(paint, u + new Vector3(s * 1.12f, 1.06f, 0.75f), new Vector3(0.2f, 0.14f, 0.1f), 0.03f);
                k.Cyl(_bulb, u + new Vector3(s * 0.78f, 0.7f, 2.33f), u + new Vector3(s * 0.78f, 0.7f, 2.4f), 0.15f, -1f, 12);
                k.Box(_tail, u + new Vector3(s * 0.8f, 0.74f, -2.36f), new Vector3(0.4f, 0.13f, 0.05f), 0.02f);
                foreach (float z in new[] { 1.5f, -1.5f }) Wheel(k, u + new Vector3(s * 1.04f, 0.38f, z), 0.38f, 0.28f);
            }
            k.Box(_steel, u + new Vector3(0f, 0.5f, 2.42f), new Vector3(2.1f, 0.14f, 0.14f), 0.05f);
            k.Box(_steel, u + new Vector3(0f, 0.5f, -2.42f), new Vector3(2.1f, 0.14f, 0.14f), 0.05f);
            k.Box(_dark, u + new Vector3(0f, 0.72f, 2.37f), new Vector3(1.0f, 0.2f, 0.04f), 0.01f);
            k.Box(_paper, u + new Vector3(0f, 0.55f, -2.5f), new Vector3(0.5f, 0.14f, 0.02f), 0f);
            if (!wreck) return;
            k.Picture(_rustStain, u + new Vector3(0.35f, 1.015f, 1.5f), 1.2f, 1.2f, Quaternion.Euler(90f, 40f, 0f));
            k.Picture(_rustStain, u + new Vector3(-0.3f, 1.57f, -0.6f), 1.0f, 1.3f, Quaternion.Euler(90f, 10f, 0f));
            k.Picture(_leaves, u + new Vector3(-0.2f, 1.02f, 1.35f), 1.5f, 1.3f, Quaternion.Euler(90f, 70f, 0f));
        }

        internal static void Van(PropKit k, Material paint)
        {
            k.Box(paint, new Vector3(0f, 0.82f, 0f), new Vector3(2.28f, 0.82f, 5.5f), 0.17f);
            k.Box(_dark, new Vector3(0f, 0.42f, 0f), new Vector3(2.16f, 0.2f, 5.3f), 0.04f);
            k.Box(_carGlass, new Vector3(0f, 1.42f, -0.12f), new Vector3(2.06f, 0.56f, 4.5f), 0.16f);
            k.Box(_cream, new Vector3(0f, 1.76f, -0.3f), new Vector3(2.0f, 0.2f, 4.2f), 0.09f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(paint, new Vector3(s * 0.98f, 1.42f, 1.86f), new Vector3(0.1f, 0.62f, 0.12f), 0.02f, Quaternion.Euler(-26f, 0f, 0f));
                k.Box(paint, new Vector3(s * 1.0f, 1.42f, 0.85f), new Vector3(0.1f, 0.6f, 0.14f), 0.02f);
                k.Box(paint, new Vector3(s * 1.0f, 1.42f, -1.3f), new Vector3(0.1f, 0.6f, 2.0f), 0.02f);
                k.Box(_cream, new Vector3(s * 1.145f, 0.95f, 0f), new Vector3(0.02f, 0.1f, 5.1f), 0f);
                k.Cyl(_bulb, new Vector3(s * 0.8f, 0.82f, 2.7f), new Vector3(s * 0.8f, 0.82f, 2.78f), 0.17f, -1f, 12);
                k.Box(_tail, new Vector3(s * 0.95f, 0.95f, -2.75f), new Vector3(0.18f, 0.34f, 0.05f), 0.02f);
                foreach (float z in new[] { 1.8f, -1.8f }) Wheel(k, new Vector3(s * 1.05f, 0.38f, z), 0.38f, 0.28f);
                k.Cyl(_steel, new Vector3(s * 0.8f, 1.98f, -2.0f), new Vector3(s * 0.8f, 1.98f, 1.2f), 0.025f, -1f, 6);
            }
            foreach (float z in new[] { -1.9f, -0.9f, 0.1f, 1.1f }) k.Cyl(_steel, new Vector3(-0.85f, 1.96f, z), new Vector3(0.85f, 1.96f, z), 0.022f, -1f, 6);
            k.Box(_fabricRust, new Vector3(-0.25f, 2.14f, -1.1f), new Vector3(0.95f, 0.3f, 1.3f), 0.12f, Quaternion.Euler(0f, 6f, 0f)); // luggage
            k.Box(_woodDark, new Vector3(0.42f, 2.14f, 0.35f), new Vector3(0.7f, 0.32f, 0.8f), 0.04f, Quaternion.Euler(0f, -9f, 0f));
            for (int e = -1; e <= 1; e += 2) k.Box(_steel, new Vector3(0f, 0.5f, e * 2.8f), new Vector3(2.1f, 0.15f, 0.14f), 0.05f);
            k.Box(_dark, new Vector3(0f, 0.85f, 2.76f), new Vector3(1.0f, 0.22f, 0.04f), 0.01f);
            k.Box(_paper, new Vector3(0f, 0.62f, -2.77f), new Vector3(0.5f, 0.14f, 0.02f), 0f);
            k.Picture(_rustStain, new Vector3(0.3f, 1.865f, 1.0f), 1.3f, 1.2f, Quaternion.Euler(90f, 30f, 0f));
        }

        internal static void Motorbike(Vector3 p, float yaw, Material paint)
        {
            PropKit k = K(p).At(p, Quaternion.Euler(0f, yaw, 0f));
            foreach (float z in new[] { 0.62f, -0.58f })
            {
                k.Ring(_rubber, new Vector3(0f, 0.31f, z), Vector3.right, 0.26f, 0.055f, 16);
                k.Cyl(_steel, new Vector3(-0.05f, 0.31f, z), new Vector3(0.05f, 0.31f, z), 0.12f, -1f, 10);
                k.Box(paint, new Vector3(0f, 0.56f, z), new Vector3(0.13f, 0.09f, 0.46f), 0.03f);
            }
            k.Box(_dark, new Vector3(0f, 0.36f, 0f), new Vector3(0.24f, 0.24f, 0.44f), 0.05f);
            k.Box(paint, new Vector3(0f, 0.62f, -0.4f), new Vector3(0.24f, 0.2f, 0.72f), 0.07f);
            k.Box(_black, new Vector3(0f, 0.77f, -0.32f), new Vector3(0.27f, 0.11f, 0.78f), 0.05f);
            k.Box(_cream, new Vector3(0f, 0.6f, 0.36f), new Vector3(0.42f, 0.52f, 0.06f), 0.03f, Quaternion.Euler(-20f, 0f, 0f));
            k.Cyl(_dark, new Vector3(0f, 0.32f, 0.62f), new Vector3(0f, 0.98f, 0.4f), 0.035f, -1f, 8);
            k.Box(paint, new Vector3(0f, 0.98f, 0.42f), new Vector3(0.24f, 0.16f, 0.18f), 0.06f);
            k.Ball(_bulb, new Vector3(0f, 0.97f, 0.53f), new Vector3(0.14f, 0.12f, 0.08f), 8);
            k.Cyl(_dark, new Vector3(-0.32f, 1.04f, 0.36f), new Vector3(0.32f, 1.04f, 0.36f), 0.022f, -1f, 6);
            k.Box(_tail, new Vector3(0f, 0.64f, -0.8f), new Vector3(0.14f, 0.07f, 0.04f), 0.01f);
            k.Cyl(_steel, new Vector3(0.14f, 0.3f, 0f), new Vector3(0.16f, 0.32f, -0.75f), 0.045f, -1f, 8);
        }

        // ------------------------------------------------------------------ containers

        internal static void Container(PropKit k, Material mat)
        {
            k.Box(mat, new Vector3(0f, 1.55f, 0f), new Vector3(3.02f, 2.92f, 8.7f), 0.02f);
            for (int i = 0; i < 20; i++)
            {
                float z = -4.05f + i * 0.427f;
                for (int s = -1; s <= 1; s += 2) k.Box(mat, new Vector3(s * 1.54f, 1.55f, z), new Vector3(0.09f, 2.7f, 0.21f), 0f);
                k.Box(mat, new Vector3(0f, 3.03f, z), new Vector3(2.9f, 0.06f, 0.21f), 0f);
            }
            for (int a = -1; a <= 1; a += 2)
            {
                for (int b = -1; b <= 1; b += 2)
                {
                    k.Box(_dark, new Vector3(a * 1.53f, 1.55f, b * 4.38f), new Vector3(0.18f, 3.1f, 0.18f), 0.02f);
                    k.Box(_steel, new Vector3(a * 1.53f, 3.06f, b * 4.38f), new Vector3(0.24f, 0.14f, 0.24f), 0.02f);
                }
                k.Box(mat, new Vector3(a * 1.55f, 3.02f, 0f), new Vector3(0.14f, 0.14f, 8.6f), 0.02f);
                k.Box(mat, new Vector3(a * 1.55f, 0.1f, 0f), new Vector3(0.14f, 0.2f, 8.6f), 0.02f);
                k.Box(mat, new Vector3(0f, 3.02f, a * 4.38f), new Vector3(3.0f, 0.14f, 0.16f), 0.02f);
                k.Box(_dark, new Vector3(0f, 1.55f, a * 4.36f), new Vector3(0.05f, 2.8f, 0.06f), 0f);
                for (int i = 0; i < 4; i++) // door bars
                {
                    float x = -1.05f + i * 0.7f;
                    k.Cyl(_steel, new Vector3(x, 0.2f, a * 4.43f), new Vector3(x, 2.95f, a * 4.43f), 0.03f, -1f, 6);
                    k.Box(_steel, new Vector3(x + 0.12f, 1.25f, a * 4.46f), new Vector3(0.3f, 0.06f, 0.05f), 0.01f);
                }
            }
            k.Picture(_rustStain, new Vector3(Rand(-0.6f, 0.6f), 3.075f, Rand(-3f, -1f)), 2.4f, 3.4f, Quaternion.Euler(90f, Rand(0f, 360f), 0f));
            k.Picture(_rustStain, new Vector3(Rand(-0.6f, 0.6f), 3.077f, Rand(1f, 3f)), 2.0f, 2.6f, Quaternion.Euler(90f, Rand(0f, 360f), 0f));
            for (int s = -1; s <= 1; s += 2) k.Picture(_stencilCargo, new Vector3(s * 1.6f, 1.9f, 0.6f), 4.2f, 1.3f, Quaternion.Euler(0f, s * -90f, 0f));
            k.Picture(_stencilCargo, new Vector3(0f, 3.08f, 0.2f), 5.2f, 1.6f, Quaternion.Euler(90f, 90f, 0f));
        }

        internal static void OpenContainer(PropKit k)
        {
            for (int i = 0; i < 11; i++) k.Box(_woodDark, new Vector3(-1.5f + i * 0.3f, 0.1f, 0f), new Vector3(0.28f, 0.13f, 8.7f), 0.01f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_rustPaint, new Vector3(s * 1.62f, 1.45f, 0f), new Vector3(0.1f, 2.8f, 8.7f), 0.01f);
                for (int i = 0; i < 20; i++) k.Box(_rustPaint, new Vector3(s * 1.62f, 1.45f, -4.05f + i * 0.427f), new Vector3(0.22f, 2.7f, 0.21f), 0f);
                k.Box(_rustPaint, new Vector3(s * 1.62f, 2.88f, 0f), new Vector3(0.26f, 0.14f, 8.8f), 0.02f);
                for (int e = -1; e <= 1; e += 2) k.Box(_dark, new Vector3(s * 1.62f, 1.47f, e * 4.34f), new Vector3(0.28f, 2.94f, 0.2f), 0.02f);
            }
            foreach (float z in new[] { -2.8f, 0f, 2.8f }) // remains of the roof frame, with a string of bulbs
            {
                k.Box(_dark, new Vector3(0f, 2.92f, z), new Vector3(3.3f, 0.09f, 0.1f), 0.02f);
                k.Cyl(_black, new Vector3(0.4f, 2.6f, z), new Vector3(0.4f, 2.9f, z), 0.012f, -1f, 5);
                k.Ball(_bulb, new Vector3(0.4f, 2.54f, z), Vector3.one * 0.15f, 8);
            }
        }

        // ------------------------------------------------------------------ checkpoint and yard

        internal static void GuardBooth(PropKit k)
        {
            k.Box(_brick, new Vector3(0f, -0.75f, 0f), new Vector3(4.1f, 1.3f, 4.1f), 0.03f);
            k.Box(_wall, new Vector3(0f, -0.06f, 0f), new Vector3(4.26f, 0.1f, 4.26f), 0.03f);
            k.Box(_winDark, new Vector3(0f, 0.55f, 0f), new Vector3(3.9f, 1.15f, 3.9f), 0f);
            for (int a = -1; a <= 1; a += 2)
            {
                for (int b = -1; b <= 1; b += 2) k.Box(_brick, new Vector3(a * 1.88f, 0.55f, b * 1.88f), new Vector3(0.4f, 1.3f, 0.4f), 0.03f);
                k.Box(_dark, new Vector3(a * 1.98f, 0.55f, 0f), new Vector3(0.07f, 1.2f, 0.09f), 0.01f);
                k.Picture(_winWarm, new Vector3(a * 0.83f, 0.55f, -1.96f), 1.5f, 1.08f);
            }
            k.Box(_dark, new Vector3(0f, 0.55f, -1.98f), new Vector3(0.12f, 1.2f, 0.08f), 0.01f);
            k.Box(_dark, new Vector3(0f, 1.24f, 0f), new Vector3(4.3f, 0.14f, 4.3f), 0.03f);
            k.Box(_dark, new Vector3(0f, 1.42f, 0f), new Vector3(4.9f, 0.1f, 4.9f), 0.02f);
            for (int i = 0; i < 14; i++) k.Box(i == 4 || i == 9 ? _rust : _teal, new Vector3(-2.32f + i * 0.357f, 1.52f, 0f), new Vector3(0.33f, 0.12f, 5.0f), 0.05f);
            k.Box(_cream, new Vector3(0.9f, 1.84f, 0.8f), new Vector3(1.1f, 0.6f, 0.75f), 0.06f);   // air conditioner
            k.Cyl(_dark, new Vector3(0.9f, 1.86f, 0.4f), new Vector3(0.9f, 1.86f, 0.44f), 0.24f, -1f, 16);
            k.Cyl(_steel, new Vector3(-1.4f, 1.5f, 1.2f), new Vector3(-1.4f, 3.1f, 1.2f), 0.025f, -1f, 6);  // aerial
            foreach (float y in new[] { 2.5f, 2.75f, 3.0f }) k.Cyl(_steel, new Vector3(-1.4f - (y - 2f) * 0.5f, y, 1.2f), new Vector3(-1.4f + (y - 2f) * 0.5f, y, 1.2f), 0.014f, -1f, 5);
            k.Picture(_posters[0], new Vector3(-1.1f, -0.75f, -2.06f), 0.62f, 0.86f, Quaternion.Euler(0f, 0f, 3f));
            k.Box(_hazard, new Vector3(0.7f, -1.12f, -2.06f), new Vector3(2.0f, 0.24f, 0.02f), 0f);
        }

        internal static void Sandbags(PropKit k)
        {
            for (int row = 0; row < 4; row++)
            {
                float y = -0.36f + row * 0.235f;
                int n = row % 2 == 0 ? 2 : 1;
                for (int i = 0; i < n; i++)
                    for (int d = -1; d <= 1; d += 2)
                        k.Box((row + i) % 3 == 0 ? _fabricCream : _sack, new Vector3((i - (n - 1) * 0.5f) * 0.66f + (row % 2) * 0.08f, y, d * 0.18f + Rand(-0.02f, 0.02f)),
                              new Vector3(n == 1 ? 1.2f : 0.68f, 0.26f, 0.42f), 0.12f, Quaternion.Euler(0f, Rand(-5f, 5f), 0f));
            }
        }

        internal static void Pallet(PropKit k, float y, float size, int layers)
        {
            for (int l = 0; l < layers; l++)
            {
                float b = y + l * 0.2f;
                for (int i = -1; i <= 1; i++) k.Box(_woodDark, new Vector3(i * size * 0.44f, b + 0.08f, 0f), new Vector3(0.12f, 0.1f, size), 0.01f);
                for (int i = 0; i < 6; i++) k.Box(_woodLight, new Vector3(0f, b + 0.16f, -size * 0.5f + (i + 0.5f) * size / 6f), new Vector3(size, 0.04f, size / 6f - 0.07f), 0.008f);
            }
        }

        internal static void PalletCargo(PropKit k)
        {
            Vector3 at = Vector3.down * 0.45f;
            for (int i = 0; i < 4; i++)
                k.Box(i == 2 ? _fabricCream : _card, at + new Vector3((i % 2 - 0.5f) * 0.72f, 0.24f, (i / 2 - 0.5f) * 0.72f), new Vector3(0.68f, 0.46f, 0.68f), i == 2 ? 0.14f : 0.02f, Quaternion.Euler(0f, Rand(-4f, 4f), 0f));
            k.Box(_card, at + new Vector3(-0.2f, 0.69f, 0.1f), new Vector3(0.8f, 0.42f, 0.66f), 0.02f, Quaternion.Euler(0f, 14f, 0f));
            k.Box(_cream, at + new Vector3(-0.2f, 0.905f, 0.1f), new Vector3(0.1f, 0.01f, 0.66f), 0f, Quaternion.Euler(0f, 14f, 0f));
            foreach (float x in new[] { -0.36f, 0.36f }) k.Box(_dark, at + new Vector3(x, 0.24f, 0f), new Vector3(0.05f, 0.48f, 1.42f), 0f);
        }

        // ------------------------------------------------------------------ market

        private static void Monument(PropKit k)
        {
            Vector3 g = Vector3.down * 0.6f;
            k.Box(_wall, g + new Vector3(0f, 0.18f, 0f), new Vector3(3.8f, 0.36f, 3.8f), 0.05f);
            k.Box(_wall, g + new Vector3(0f, 0.54f, 0f), new Vector3(3.2f, 0.4f, 3.2f), 0.05f);
            k.Box(_brick, g + new Vector3(0f, 0.92f, 0f), new Vector3(2.5f, 0.44f, 2.5f), 0.04f);
            k.Box(_wall, g + new Vector3(0f, 1.18f, 0f), new Vector3(2.7f, 0.12f, 2.7f), 0.04f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                {
                    k.Cyl(_rustPaint, g + new Vector3(a * 1.5f, 0.36f, b * 1.5f), g + new Vector3(a * 1.5f, 0.72f, b * 1.5f), 0.24f, 0.32f, 14);
                    for (int i = 0; i < 4; i++) k.Ball(i == 3 ? _leafWarm : _leaf, g + new Vector3(a * 1.5f + Mathf.Cos(i * 1.9f) * 0.17f, 0.88f + i % 2 * 0.12f, b * 1.5f + Mathf.Sin(i * 1.9f) * 0.17f), Vector3.one * 0.42f, 8);
                }
            k.Box(_brick, g + new Vector3(0f, 2.45f, 0f), new Vector3(1.16f, 2.5f, 1.16f), 0.03f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2) k.Box(_wall, g + new Vector3(a * 0.56f, 2.45f, b * 0.56f), new Vector3(0.22f, 2.5f, 0.22f), 0.03f);
            k.Box(_wall, g + new Vector3(0f, 2.86f, 0f), new Vector3(1.44f, 0.1f, 1.44f), 0.03f);
            k.Box(_woodDark, g + new Vector3(0f, 4.02f, 0f), new Vector3(1.62f, 0.14f, 1.62f), 0.04f);
            k.Box(_black, g + new Vector3(0f, 4.17f, 0f), new Vector3(1.3f, 0.2f, 1.3f), 0.08f);
            foreach (float yaw in new[] { 0f, 90f, 180f, 270f })
            {
                Quaternion r = Quaternion.Euler(0f, yaw, 0f);
                k.Ring(_brass, g + new Vector3(0f, 3.4f, 0f) + r * new Vector3(0f, 0f, -0.68f), r * Vector3.back, 0.49f, 0.05f, 24);
                k.Picture(_clock, g + new Vector3(0f, 3.4f, 0f) + r * new Vector3(0f, 0f, -0.7f), 0.7f, 0.7f, r);
            }
        }

        internal static void CashCounter(PropKit k)
        {
            k.Box(_woodDark, new Vector3(0f, -0.02f, 0f), new Vector3(1.6f, 1.02f, 2.4f), 0.03f);
            for (int i = 0; i < 4; i++) k.Box(i % 2 == 0 ? _woodLight : _red, new Vector3(-0.6f + i * 0.4f, 0f, -1.21f), new Vector3(0.36f, 0.86f, 0.05f), 0.015f);
            k.Box(_woodLight, new Vector3(0f, 0.52f, 0f), new Vector3(1.84f, 0.1f, 2.64f), 0.03f);
            k.Box(_cream, new Vector3(0.1f, 0.72f, -0.5f), new Vector3(0.7f, 0.3f, 0.6f), 0.06f);             // cash register
            k.Box(_dark, new Vector3(0.1f, 0.92f, -0.38f), new Vector3(0.6f, 0.22f, 0.1f), 0.03f, Quaternion.Euler(-20f, 0f, 0f));
            for (int i = 0; i < 9; i++) k.Box(i % 4 == 0 ? _red : _dark, new Vector3(-0.1f + i % 3 * 0.2f, 0.89f, -0.72f + i / 3 * 0.11f), new Vector3(0.13f, 0.05f, 0.07f), 0.015f);
            k.Cyl(_brass, new Vector3(-0.4f, 0.57f, 0.5f), new Vector3(-0.4f, 0.75f, 0.5f), 0.2f, 0.26f, 14);  // lucky cat's coin bowl
            k.Ball(_ice, new Vector3(0.35f, 0.76f, 0.6f), new Vector3(0.36f, 0.4f, 0.34f), 12);
            k.Ball(_ice, new Vector3(0.35f, 1.04f, 0.6f), new Vector3(0.32f, 0.28f, 0.3f), 12);
            for (int s = -1; s <= 1; s += 2) k.Box(_red, new Vector3(0.35f + s * 0.09f, 1.19f, 0.6f), new Vector3(0.09f, 0.1f, 0.05f), 0.02f);
            k.Ball(_brass, new Vector3(0.35f, 0.86f, 0.44f), Vector3.one * 0.09f, 8);
        }

        /// <summary>Market stall: plank counter, striped awning, goods on both trays (the middle stays free for loot).</summary>
        internal static void Stall(PropKit k, int index)
        {
            int kind = index % 5; // noodles, fruit, fish, bread, bric-a-brac
            Material cloth = index % 2 == 0 ? _fabricRust : _fabricSage, accent = index % 2 == 0 ? _red : _green;

            k.Box(_woodDark, new Vector3(0f, 0.54f, 0f), new Vector3(5.4f, 1.04f, 2.0f), 0.03f);
            for (int i = 0; i < 9; i++) k.Box(i % 3 == 1 ? accent : _woodLight, new Vector3(-2.4f + i * 0.6f, 0.58f, -1.02f), new Vector3(0.56f, 0.86f, 0.06f), 0.015f);
            k.Box(_woodLight, new Vector3(0f, 1.1f, 0f), new Vector3(5.6f, 0.1f, 2.2f), 0.03f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_woodDark, new Vector3(s * 2.5f, 1.5f, -0.9f), new Vector3(0.14f, 3.05f, 0.14f), 0.02f);
                k.Box(_woodDark, new Vector3(s * 2.5f, 1.35f, 0.95f), new Vector3(0.14f, 2.7f, 0.14f), 0.02f);
                k.Box(_woodDark, new Vector3(s * 1.4f, 1.18f, 0.15f), new Vector3(1.74f, 0.06f, 1.24f), 0.01f);
            }

            // Awning of cloth strips over the back half, so the goods and loot on the counter stay in view
            Quaternion slope = Quaternion.Euler(8f, 0f, 0f);
            for (int i = 0; i < 10; i++)
            {
                Material m = i % 2 == 0 ? cloth : _fabricCream;
                float x = -2.79f + i * 0.62f;
                k.Box(m, new Vector3(x, 2.94f, 0.75f), new Vector3(0.625f, 0.05f, 2.3f), 0.01f, slope);
                k.Box(m, new Vector3(x, 2.98f, -0.42f), new Vector3(0.6f, 0.3f, 0.04f), 0.015f);
                k.Cyl(m, new Vector3(x, 2.84f, -0.44f), new Vector3(x, 2.84f, -0.4f), 0.3f, -1f, 12, 0f);
            }
            k.Box(_woodDark, new Vector3(0f, 3.02f, -0.9f), new Vector3(5.4f, 0.1f, 0.12f), 0.02f);
            for (int s = -1; s <= 1; s += 2) k.Box(_woodDark, new Vector3(s * 2.5f, 2.96f, 0.1f), new Vector3(0.1f, 0.1f, 2.0f), 0.02f);
            if (Rand(0f, 1f) < 0.7f) k.Picture(_leaves, new Vector3(Rand(-1.5f, 1.5f), 2.985f, 0.75f), 1.9f, 1.9f, slope * Quaternion.Euler(90f, 0f, 0f));

            // Sign board tilted to the camera above the awning edge
            Quaternion tilt = Quaternion.Euler(34f, 0f, 0f);
            k.Box(_woodDark, new Vector3(0f, 3.46f, -0.3f), new Vector3(3.3f, 0.78f, 0.07f), 0.02f, tilt);
            k.Picture(_boards[kind], new Vector3(0f, 3.46f, -0.3f) + tilt * new Vector3(0f, 0f, -0.045f), 3.16f, 0.66f, tilt);

            foreach (float x in new[] { -1.7f, 0f, 1.7f })
            {
                k.Cyl(_black, new Vector3(x, 2.7f, -0.9f), new Vector3(x, 3.0f, -0.9f), 0.012f, -1f, 5);
                k.Ball(_bulb, new Vector3(x, 2.64f, -0.9f), new Vector3(0.15f, 0.18f, 0.15f), 8);
            }

            Goods(k, kind, new Vector3(-1.4f, 1.21f, 0.05f), 0);
            Goods(k, kind, new Vector3(1.4f, 1.21f, 0.05f), 1);
            CrateAt(k, new Vector3(3.3f, 0f, -0.3f), 0.86f);
            for (int i = 0; i < 5; i++) k.Ball(kind == 1 ? _amber : kind == 4 ? _brass : _leaf, new Vector3(3.1f + i % 3 * 0.2f, 0.9f, -0.45f + i / 3 * 0.24f), Vector3.one * 0.24f, 7);
        }

        /// <summary>Slatted crate in the current frame (PropLibrary.Crate moves the frame).</summary>
        internal static void CrateAt(PropKit k, Vector3 p, float s)
        {
            float h = s * 0.5f, t = s * 0.11f;
            k.Box(_woodLight, p + new Vector3(0f, h, 0f), Vector3.one * s * 0.92f, 0.01f);
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                {
                    k.Box(_woodDark, p + new Vector3(a * (h - t * 0.5f), h, b * (h - t * 0.5f)), new Vector3(t, s, t), 0.012f);
                    k.Box(_woodDark, p + new Vector3(0f, h + a * (h - t * 0.5f), b * (h - t * 0.5f)), new Vector3(s, t, t), 0.012f);
                    k.Box(_woodDark, p + new Vector3(b * (h - t * 0.5f), h + a * (h - t * 0.5f), 0f), new Vector3(t, t, s), 0.012f);
                }
        }

        private static void Goods(PropKit k, int kind, Vector3 p, int side)
        {
            switch (kind)
            {
                case 0: // noodles: stock pot with ladle, stacked bowls
                    if (side == 0)
                    {
                        k.Cyl(_steel, p, p + Vector3.up * 0.52f, 0.42f, -1f, 20);
                        k.Cyl(_food, p + Vector3.up * 0.5f, p + Vector3.up * 0.53f, 0.38f, -1f, 20, 0f);
                        for (int i = 0; i < 6; i++) k.Ball(i % 2 == 0 ? _leaf : _amber, p + new Vector3(Mathf.Cos(i) * 0.24f, 0.54f, Mathf.Sin(i) * 0.24f), new Vector3(0.1f, 0.03f, 0.08f), 5);
                        k.Cyl(_steel, p + new Vector3(0.2f, 0.5f, 0f), p + new Vector3(0.5f, 0.95f, 0.1f), 0.02f, -1f, 6);
                        k.Box(_dark, p + new Vector3(0f, 0.02f, 0f), new Vector3(1.0f, 0.05f, 1.0f), 0.01f);
                    }
                    else
                        for (int i = 0; i < 6; i++)
                        {
                            Vector3 b = p + new Vector3(-0.5f + i % 3 * 0.46f, 0f, i / 3 * 0.45f - 0.25f);
                            for (int j = 0; j <= i % 3; j++) k.Cyl(j % 2 == 0 ? _ice : _sea, b + Vector3.up * j * 0.08f, b + Vector3.up * (0.12f + j * 0.08f), 0.1f, 0.19f, 12);
                        }
                    break;
                case 1: // fruit in boxes
                    for (int c = 0; c < 3; c++)
                    {
                        float x = -0.54f + c * 0.54f;
                        k.Box(_woodDark, p + new Vector3(x, 0.09f, 0f), new Vector3(0.5f, 0.18f, 1.05f), 0.015f);
                        Material m = (c + side * 2) % 5 == 0 ? _red : (c + side) % 3 == 1 ? _amber : c == 2 ? _leaf : _leafWarm;
                        for (int i = 0; i < 12; i++) k.Ball(m, p + new Vector3(x - 0.15f + i % 3 * 0.15f, 0.22f + (i % 2) * 0.03f, -0.36f + i / 3 * 0.24f), Vector3.one * 0.2f, 7);
                    }
                    break;
                case 2: // fish on ice
                    k.Box(_steel, p + new Vector3(0f, 0.06f, 0f), new Vector3(1.66f, 0.12f, 1.16f), 0.02f);
                    k.Box(_ice, p + new Vector3(0f, 0.12f, 0f), new Vector3(1.54f, 0.1f, 1.04f), 0.05f);
                    for (int i = 0; i < 5; i++)
                    {
                        Vector3 f = p + new Vector3(-0.58f + i * 0.29f, 0.2f, side * 0.1f);
                        k.Ball(i % 2 == 0 ? _sea : _rose, f, new Vector3(0.2f, 0.12f, 0.6f), 9);
                        k.Box(i % 2 == 0 ? _sea : _rose, f + new Vector3(0f, 0f, 0.34f), new Vector3(0.2f, 0.03f, 0.14f), 0.01f, Quaternion.Euler(0f, 45f, 0f));
                        k.Ball(_black, f + new Vector3(0.05f, 0.05f, -0.22f), Vector3.one * 0.035f, 5);
                    }
                    break;
                case 3: // bread baskets and jars
                    for (int c = 0; c < 2; c++)
                    {
                        Vector3 b = p + new Vector3(-0.4f + c * 0.8f, 0.1f, 0f);
                        k.Ring(_woodLight, b + Vector3.up * 0.05f, Vector3.up, 0.34f, 0.07f, 16);
                        for (int i = 0; i < 5; i++) k.Ball(_card, b + new Vector3(-0.2f + i * 0.1f, 0.12f + (i % 2) * 0.07f, 0f), new Vector3(0.16f, 0.14f, 0.52f), 8);
                    }
                    for (int i = 0; i < 4; i++)
                    {
                        Vector3 j = p + new Vector3(-0.6f + i * 0.4f, 0f, -0.45f);
                        k.Cyl(i % 2 == 0 ? _red : _amber, j, j + Vector3.up * 0.24f, 0.09f, -1f, 10);
                        k.Cyl(_steel, j + Vector3.up * 0.24f, j + Vector3.up * 0.28f, 0.095f, -1f, 10);
                    }
                    break;
                default: // bric-a-brac: radio, lamp, books, clock, teapot
                    k.Box(_woodDark, p + new Vector3(-0.45f, 0.2f, 0.1f), new Vector3(0.62f, 0.38f, 0.28f), 0.05f);
                    k.Cyl(_brass, p + new Vector3(-0.6f, 0.2f, -0.06f), p + new Vector3(-0.6f, 0.2f, -0.03f), 0.11f, -1f, 12);
                    k.Box(_winWarm, p + new Vector3(-0.32f, 0.26f, -0.045f), new Vector3(0.24f, 0.09f, 0.02f), 0f);
                    for (int i = 0; i < 5; i++) k.Box(i % 2 == 0 ? _red : _teal, p + new Vector3(0.3f, 0.04f + i * 0.07f, 0.2f), new Vector3(0.44f, 0.065f, 0.32f), 0.01f, Quaternion.Euler(0f, i * 11f - 20f, 0f));
                    k.Ball(_brass, p + new Vector3(0.1f, 0.14f, -0.3f), new Vector3(0.32f, 0.27f, 0.32f), 10);
                    k.Cyl(_brass, p + new Vector3(0.22f, 0.12f, -0.3f), p + new Vector3(0.4f, 0.27f, -0.3f), 0.035f, 0.02f, 6);
                    k.Cyl(_dark, p + new Vector3(0.6f, 0f, -0.25f), p + new Vector3(0.6f, 0.3f, -0.25f), 0.025f, -1f, 6);
                    k.Cyl(_fabricCream, p + new Vector3(0.6f, 0.28f, -0.25f), p + new Vector3(0.6f, 0.5f, -0.25f), 0.2f, 0.11f, 14);
                    break;
            }
        }

        // ------------------------------------------------------------------ diner

        internal static void KitchenCounter(PropKit k)
        {
            k.Box(_teal, new Vector3(0f, -0.06f, 0f), new Vector3(2.0f, 1.02f, 13.8f), 0.03f);
            k.Box(_steel, new Vector3(0f, 0.55f, 0f), new Vector3(2.2f, 0.1f, 14f), 0.03f);
            for (int i = 0; i < 12; i++) k.Box(_dark, new Vector3(1.02f, -0.05f, -6.3f + i * 1.145f), new Vector3(0.03f, 0.8f, 0.04f), 0f);
            for (int i = 0; i < 2; i++) // stoves with pot and wok
            {
                float z = -4.6f + i * 1.7f;
                k.Box(_black, new Vector3(0f, 0.63f, z), new Vector3(1.3f, 0.08f, 1.2f), 0.02f);
                k.Ring(_flame, new Vector3(0f, 0.69f, z), Vector3.up, 0.2f, 0.025f, 14);
            }
            k.Cyl(_steel, new Vector3(0f, 0.7f, -4.6f), new Vector3(0f, 1.25f, -4.6f), 0.42f, -1f, 20);
            k.Cyl(_food, new Vector3(0f, 1.2f, -4.6f), new Vector3(0f, 1.27f, -4.6f), 0.37f, -1f, 20, 0f);
            k.Cyl(_black, new Vector3(0f, 0.7f, -2.9f), new Vector3(0f, 0.92f, -2.9f), 0.2f, 0.5f, 20);
            for (int i = 0; i < 7; i++) k.Ball(i % 3 == 0 ? _amber : _leaf, new Vector3(Mathf.Cos(i * 0.9f) * 0.26f, 0.9f, -2.9f + Mathf.Sin(i * 0.9f) * 0.26f), Vector3.one * 0.16f, 6);
            k.Cyl(_woodDark, new Vector3(0.45f, 0.9f, -2.9f), new Vector3(1.0f, 1.0f, -2.7f), 0.035f, -1f, 8);
            k.Box(_winDark, new Vector3(0f, 0.56f, -0.5f), new Vector3(1.1f, 0.1f, 1.3f), 0.03f); // sink
            k.Tube(_steel, 0.035f, new Vector3(-0.75f, 0.6f, -0.5f), new Vector3(-0.75f, 1.1f, -0.5f), new Vector3(-0.25f, 1.1f, -0.5f), new Vector3(-0.25f, 0.95f, -0.5f));
            k.Box(_woodLight, new Vector3(0.1f, 0.63f, 1.4f), new Vector3(1.0f, 0.06f, 1.2f), 0.02f);
            for (int i = 0; i < 5; i++) k.Cyl(_leafWarm, new Vector3(-0.2f + i * 0.13f, 0.66f, 1.3f), new Vector3(-0.17f + i * 0.13f, 0.69f, 1.3f), 0.09f, -1f, 9);
            for (int i = 0; i < 9; i++) // plates and bowls
                for (int j = 0; j < 3; j++) k.Cyl(j == 1 ? _sea : _ice, new Vector3(-0.45f + i % 3 * 0.45f, 0.6f + j * 0.07f, 2.8f + i / 3 * 0.5f), new Vector3(-0.45f + i % 3 * 0.45f, 0.69f + j * 0.07f, 2.8f + i / 3 * 0.5f), 0.1f, 0.2f, 12);
            for (int i = 0; i < 6; i++) k.Cyl(i % 3 == 0 ? _red : i % 3 == 1 ? _amber : _green, new Vector3(-0.7f, 0.6f, 4.7f + i * 0.28f), new Vector3(-0.7f, 0.95f, 4.7f + i * 0.28f), 0.09f, 0.06f, 10);
            k.Box(_cream, new Vector3(0.2f, 0.85f, 5.6f), new Vector3(0.9f, 0.5f, 0.8f), 0.08f); // rice cooker
        }

        internal static void CheckoutDesk(PropKit k)
        {
            k.Box(_woodDark, new Vector3(0f, -0.05f, 0f), new Vector3(3.0f, 1.04f, 1.24f), 0.03f);
            for (int i = 0; i < 6; i++) k.Box(i % 2 == 0 ? _mint : _woodLight, new Vector3(-1.25f + i * 0.5f, -0.02f, -0.63f), new Vector3(0.46f, 0.88f, 0.05f), 0.015f);
            k.Box(_woodLight, new Vector3(0f, 0.53f, 0f), new Vector3(3.24f, 0.1f, 1.44f), 0.03f);
            k.Box(_cream, new Vector3(-0.95f, 0.72f, 0f), new Vector3(0.66f, 0.28f, 0.56f), 0.05f);
            k.Box(_screen, new Vector3(-0.95f, 0.98f, 0.12f), new Vector3(0.5f, 0.26f, 0.04f), 0f, Quaternion.Euler(-15f, 0f, 0f));
            for (int i = 0; i < 6; i++) k.Cyl(i % 2 == 0 ? _red : _amber, new Vector3(0.75f + i % 3 * 0.24f, 0.58f, -0.3f + i / 3 * 0.3f), new Vector3(0.75f + i % 3 * 0.24f, 0.82f, -0.3f + i / 3 * 0.3f), 0.09f, -1f, 10);
        }

        internal static void StoreShelf(PropKit k)
        {
            k.Box(_woodDark, new Vector3(0f, 0f, 0.48f), new Vector3(7f, 2f, 0.08f), 0.02f);
            for (int s = -3; s <= 3; s += 2) k.Box(_dark, new Vector3(s * 1.15f, 0f, 0f), new Vector3(0.07f, 2f, 1.05f), 0.01f);
            for (int l = 0; l < 4; l++)
            {
                float y = -0.92f + l * 0.62f;
                k.Box(_woodLight, new Vector3(0f, y, 0f), new Vector3(6.96f, 0.05f, 1.06f - (l == 3 ? 0.1f : 0f)), 0.01f);
                for (int i = 0; i < 17; i++)
                {
                    if (Rand(0f, 1f) < 0.16f) continue;
                    var p = new Vector3(-3.25f + i * 0.4f, y + 0.03f, -0.28f);
                    Material m = Pick(_red, _amber, _green, _sea, _cream, _card);
                    if (i % 3 == 0) k.Box(m, p + new Vector3(0f, 0.17f, 0.05f), new Vector3(0.32f, 0.34f, 0.3f), 0.02f);
                    else k.Cyl(m, p, p + Vector3.up * Rand(0.2f, 0.34f), 0.12f, -1f, 9);
                }
            }
        }

        internal static void VendingMachine(PropKit k, Material mat)
        {
            k.Box(mat, Vector3.zero, new Vector3(1.6f, 2.4f, 1.4f), 0.08f);
            k.Picture(_vending, new Vector3(0f, 0.1f, -0.705f), 1.36f, 2.0f);
            k.Picture(_vending, new Vector3(0.805f, 0.1f, 0f), 1.2f, 2.0f, Quaternion.Euler(0f, -90f, 0f));
            k.Box(_dark, new Vector3(0f, -1.12f, 0f), new Vector3(1.64f, 0.18f, 1.44f), 0.03f);
            k.Box(_bulb, new Vector3(0f, 1.16f, -0.71f), new Vector3(1.4f, 0.08f, 0.03f), 0.01f);
            for (int i = 0; i < 6; i++) k.Box(_dark, new Vector3(0f, 1.21f, -0.4f + i * 0.16f), new Vector3(1.0f, 0.02f, 0.07f), 0f);
        }

        // ------------------------------------------------------------------ garage

        internal static void GarageBench(PropKit k, int variant)
        {
            k.Box(_woodLight, new Vector3(0f, 0.54f, 0f), new Vector3(7f, 0.12f, 1.6f), 0.03f);
            for (int s = -1; s <= 1; s++) foreach (float z in new[] { -0.65f, 0.65f }) k.Box(_dark, new Vector3(s * 3.3f, -0.05f, z), new Vector3(0.12f, 1.1f, 0.12f), 0.02f);
            k.Box(_dark, new Vector3(0f, -0.35f, 0f), new Vector3(6.6f, 0.06f, 1.3f), 0.01f);
            k.Box(_red, new Vector3(-2.3f, 0.1f, 0f), new Vector3(1.7f, 0.76f, 1.3f), 0.04f);
            for (int i = 0; i < 3; i++) k.Box(_steel, new Vector3(-2.3f, 0.34f - i * 0.25f, -0.67f), new Vector3(1.2f, 0.04f, 0.04f), 0.01f);
            for (int i = 0; i < 3; i++) k.Box(i == 1 ? _teal : _card, new Vector3(0.6f + i * 0.85f, -0.1f, 0f), new Vector3(0.7f, 0.42f, 0.8f), 0.03f);
            float x = variant == 0 ? -1.6f : -2.4f;
            k.Box(_teal, new Vector3(x, 0.72f, 0.1f), new Vector3(0.5f, 0.24f, 0.36f), 0.04f);     // vice
            k.Box(_steel, new Vector3(x - 0.06f, 0.92f, 0.1f), new Vector3(0.12f, 0.2f, 0.4f), 0.02f);
            k.Box(_steel, new Vector3(x + 0.12f, 0.92f, 0.1f), new Vector3(0.12f, 0.2f, 0.4f), 0.02f);
            k.Box(_dark, new Vector3(3.0f, 0.78f, 0.1f), new Vector3(0.6f, 0.38f, 0.5f), 0.05f);   // battery charger
            k.Ball(_bulb, new Vector3(2.85f, 0.86f, -0.17f), Vector3.one * 0.07f, 6);
            for (int i = 0; i < 4; i++) k.Cyl(i % 2 == 0 ? _amber : _red, new Vector3(-0.9f + i * 0.2f, 0.6f, 0.45f), new Vector3(-0.9f + i * 0.2f, 0.88f, 0.45f), 0.08f, -1f, 10);
            for (int i = 0; i < 3; i++) k.Box(_steel, new Vector3(-0.8f + i * 0.16f, 0.62f, -0.25f), new Vector3(0.05f, 0.025f, 0.42f + i * 0.08f), 0.01f, Quaternion.Euler(0f, 8f, 0f));
        }

        internal static void LiftPost(PropKit k, float inward)
        {
            k.Box(_amber, Vector3.zero, new Vector3(0.4f, 3f, 0.42f), 0.03f);
            k.Box(_dark, new Vector3(inward * 0.21f, 0f, 0f), new Vector3(0.04f, 2.8f, 0.2f), 0f);
            k.Box(_dark, new Vector3(0f, -1.45f, 0f), new Vector3(0.7f, 0.1f, 0.9f), 0.02f);
            k.Box(_hazard, new Vector3(0f, -0.9f, -0.215f), new Vector3(0.4f, 0.7f, 0.02f), 0f);
            for (int s = -1; s <= 1; s += 2) k.Box(_dark, new Vector3(inward * 0.55f, -1.05f, s * 0.6f), new Vector3(1.0f, 0.12f, 0.14f), 0.02f, Quaternion.Euler(0f, inward * s * -38f, 0f));
            k.Cyl(_steel, new Vector3(0f, 1.5f, 0f), new Vector3(0f, 1.66f, 0f), 0.13f, -1f, 12);
        }

        // ------------------------------------------------------------------ warehouse, tech shop

        internal static void StorageRack(PropKit k)
        {
            for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b += 2) k.Box(_teal, new Vector3(a * 3.18f, 0f, b * 0.68f), new Vector3(0.12f, 2.6f, 0.12f), 0.015f);
            for (int l = 0; l < 3; l++)
            {
                float y = -1.14f + l * 0.92f;
                for (int b = -1; b <= 1; b += 2) k.Box(_amber, new Vector3(0f, y, b * 0.7f), new Vector3(6.4f, 0.13f, 0.08f), 0.015f);
                k.Box(_woodDark, new Vector3(0f, y + 0.05f, 0f), new Vector3(6.3f, 0.05f, 1.36f), 0.01f);
                float x = -3.0f;
                while (x < 2.6f)
                {
                    float w = Rand(0.6f, 1.15f), h = Rand(0.42f, 0.74f);
                    if (Rand(0f, 1f) < 0.86f)
                    {
                        Vector3 p = new Vector3(x + w * 0.5f, y + 0.08f, Rand(-0.08f, 0.08f));
                        int kind = _rng.Next(5);
                        if (kind == 0) CrateAt(k, p, Mathf.Min(0.74f, w));
                        else if (kind == 1) k.Box(_olive, p + Vector3.up * h * 0.5f, new Vector3(w - 0.06f, h, 0.95f), 0.03f);
                        else if (kind == 2) k.Box(_fabricCream, p + Vector3.up * h * 0.4f, new Vector3(w - 0.06f, h * 0.8f, 0.95f), 0.16f);
                        else k.Box(_card, p + Vector3.up * h * 0.5f, new Vector3(w - 0.08f, h, 1.0f), 0.015f, Quaternion.Euler(0f, Rand(-4f, 4f), 0f));
                    }
                    x += w + 0.06f;
                }
            }
        }

        internal static void CommandDesk(PropKit k)
        {
            k.Box(_woodDark, new Vector3(0f, -0.04f, 0f), new Vector3(3.4f, 1.04f, 1.4f), 0.04f);
            k.Box(_woodLight, new Vector3(0f, 0.53f, 0f), new Vector3(3.6f, 0.1f, 1.6f), 0.04f);
            k.Box(_green, new Vector3(0f, 0.585f, 0f), new Vector3(2.0f, 0.02f, 1.1f), 0f);
            for (int s = -1; s <= 1; s += 2) for (int i = 0; i < 2; i++) k.Box(_brass, new Vector3(s * 1.15f, 0.2f - i * 0.4f, -0.72f), new Vector3(0.4f, 0.05f, 0.04f), 0.01f);
            for (int i = 0; i < 4; i++) k.Box(i % 2 == 0 ? _brass : _paper, new Vector3(-1.4f + i % 2 * 0.3f, 0.62f + i / 2 * 0.09f, 0.35f), new Vector3(0.26f, 0.08f, 0.42f), 0.015f); // gold and cash
            k.Picture(_map, new Vector3(0.95f, 0.6f, 0f), 1.1f, 1.1f, Quaternion.Euler(90f, 9f, 0f));
            k.Cyl(_brass, new Vector3(1.45f, 0.58f, 0.5f), new Vector3(1.45f, 0.95f, 0.5f), 0.03f, -1f, 8);
            k.Cyl(_green, new Vector3(1.45f, 0.92f, 0.5f), new Vector3(1.45f, 1.08f, 0.5f), 0.22f, 0.1f, 14);
        }

        private static void TechBench(PropKit k)
        {
            k.Box(_cream, new Vector3(0f, 0.54f, 0f), new Vector3(9f, 0.1f, 1.8f), 0.03f);
            for (int i = -2; i <= 2; i++) k.Box(_dark, new Vector3(i * 2.15f, -0.05f, 0f), new Vector3(0.1f, 1.08f, 1.6f), 0.02f);
            k.Box(_dark, new Vector3(0f, -0.2f, 0.72f), new Vector3(8.7f, 0.7f, 0.06f), 0.01f);
            for (int i = 0; i < 4; i++) // tower computers below
            {
                k.Box(_black, new Vector3(-3.2f + i * 2.15f, -0.28f, 0f), new Vector3(0.5f, 0.62f, 1.1f), 0.03f);
                k.Box(_bulbCool, new Vector3(-3.2f + i * 2.15f, -0.1f, -0.56f), new Vector3(0.24f, 0.03f, 0.02f), 0f);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_black, new Vector3(s * 1.5f, 0.61f, -0.35f), new Vector3(0.95f, 0.04f, 0.32f), 0.01f);
                k.Box(_cream, new Vector3(s * 1.5f, 0.632f, -0.35f), new Vector3(0.87f, 0.02f, 0.24f), 0f);
            }
            k.Box(_green, new Vector3(-3.5f, 0.6f, -0.1f), new Vector3(0.9f, 0.03f, 0.6f), 0f);     // circuit boards
            for (int i = 0; i < 6; i++) k.Box(i % 2 == 0 ? _black : _brass, new Vector3(-3.8f + i % 3 * 0.28f, 0.64f, -0.25f + i / 3 * 0.28f), new Vector3(0.14f, 0.05f, 0.12f), 0f);
            k.Cyl(_dark, new Vector3(-2.7f, 0.6f, 0.3f), new Vector3(-2.7f, 0.68f, 0.3f), 0.14f, -1f, 12);
            k.Tube(_dark, 0.02f, new Vector3(-2.7f, 0.65f, 0.3f), new Vector3(-2.75f, 1.15f, 0.35f), new Vector3(-3.2f, 1.25f, 0.1f));
            k.Cyl(_bulbCool, new Vector3(-3.2f, 1.22f, 0.1f), new Vector3(-3.24f, 1.17f, 0.08f), 0.09f, -1f, 10);
            k.Box(_teal, new Vector3(3.4f, 0.78f, 0.2f), new Vector3(0.8f, 0.4f, 0.6f), 0.04f);     // oscilloscope
            k.Picture(_screen, new Vector3(3.28f, 0.8f, -0.105f), 0.4f, 0.28f);
            for (int i = 0; i < 3; i++) k.Cyl(_brass, new Vector3(3.62f, 0.68f + i * 0.1f, -0.1f), new Vector3(3.62f, 0.68f + i * 0.1f, -0.13f), 0.03f, -1f, 8);
        }

        internal static void ServerRack(PropKit k)
        {
            k.Box(_black, Vector3.zero, new Vector3(1.76f, 2.6f, 1.36f), 0.04f);
            for (int s = -1; s <= 1; s += 2) k.Picture(_server, new Vector3(s * 0.41f, 0.05f, -0.69f), 0.76f, 2.2f);
            for (int s = -1; s <= 1; s++) k.Box(_dark, new Vector3(s * 0.83f, 0f, -0.7f), new Vector3(0.09f, 2.5f, 0.06f), 0.01f);
            k.Box(_dark, new Vector3(0f, 1.32f, 0f), new Vector3(1.8f, 0.06f, 1.4f), 0.02f);
            for (int s = -1; s <= 1; s += 2) k.Ring(_steel, new Vector3(s * 0.42f, 1.36f, 0f), Vector3.up, 0.27f, 0.025f, 16);
            for (int s = -1; s <= 1; s += 2) k.Cyl(_dark, new Vector3(s * 0.42f, 1.35f, 0f), new Vector3(s * 0.42f, 1.37f, 0f), 0.24f, -1f, 14, 0f);
            for (int i = 0; i < 3; i++) k.Cyl(i == 1 ? _amber : _sea, new Vector3(-0.2f + i * 0.2f, 1.3f, 0.5f), new Vector3(-0.2f + i * 0.2f, 2.0f, 0.75f), 0.03f, -1f, 6);
        }

        internal static void Transformer(PropKit k)
        {
            k.Box(_green, new Vector3(0f, 0.05f, 0f), new Vector3(2.7f, 2.5f, 1.9f), 0.08f);
            for (int i = 0; i < 9; i++) for (int s = -1; s <= 1; s += 2) k.Box(_green, new Vector3(-1.15f + i * 0.29f, 0f, s * 1.18f), new Vector3(0.08f, 1.9f, 0.5f), 0.02f);
            k.Box(_dark, new Vector3(0f, -1.3f, 0f), new Vector3(3.5f, 0.2f, 2.7f), 0.03f);
            k.Box(_steel, new Vector3(0f, 1.33f, 0f), new Vector3(2.9f, 0.1f, 2.1f), 0.03f);
            k.Cyl(_green, new Vector3(-1.2f, 1.6f, 0.7f), new Vector3(1.2f, 1.6f, 0.7f), 0.26f, -1f, 16);
            k.Box(_hazard, new Vector3(0f, 0.7f, -1.45f), new Vector3(1.5f, 0.5f, 0.04f), 0f);
            for (int s = -1; s <= 1; s += 2) k.Box(_green, new Vector3(s * 1.55f, -0.2f, 0f), new Vector3(0.4f, 1.6f, 1.2f), 0.05f);
        }

        // ------------------------------------------------------------------ lamps

        private static void LampShade(PropKit k, bool standing)
        {
            k.Ball(_bulb, new Vector3(0f, standing ? 0.04f : -0.06f, 0f), Vector3.one * (standing ? 0.42f : 0.3f), 12);
            if (standing)
            {
                k.Cyl(_dark, new Vector3(0f, -1.3f, 0f), new Vector3(0f, -0.14f, 0f), 0.06f, -1f, 10);
                k.Cyl(_dark, new Vector3(0f, -0.26f, 0f), new Vector3(0f, -0.14f, 0f), 0.1f, 0.18f, 14);
                return;
            }
            k.Cyl(_teal, new Vector3(0f, -0.02f, 0f), new Vector3(0f, 0.2f, 0f), 0.38f, 0.1f, 20, 0.01f);
            k.Cyl(_dark, new Vector3(0f, 0.18f, 0f), new Vector3(0f, 0.32f, 0f), 0.08f, 0.05f, 10);
            k.Cyl(_dark, new Vector3(0f, 0.3f, 0f), new Vector3(0f, 0.55f, 0f), 0.018f, -1f, 6);
        }
    }
}
#endif
