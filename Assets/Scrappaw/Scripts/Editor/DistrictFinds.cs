#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;

namespace Scrappaw.Editor
{
    // Looks of the things a cat finds in the new corners: cracked walls, loose ground, letters, the box of grenades.
    public static partial class DistrictBuilder
    {
        private static void DressFinds(System.Func<string, System.Action<PropKit>, GameObject> template)
        {
            foreach (CrackedWall wall in Object.FindObjectsByType<CrackedWall>(FindObjectsSortMode.InstanceID))
            {
                Strip(wall.whole.transform);
                Attach(template("CrackedWall", CrackedBricks), wall.whole.transform, Vector3.down * CrackedWall.Height * 0.5f);
                Attach(template("CrackedWall_Open", OpenedBricks), wall.broken.transform, Vector3.zero);
            }
            foreach (DigSpot spot in Object.FindObjectsByType<DigSpot>(FindObjectsSortMode.InstanceID))
            {
                Attach(template("DigSpot", LooseGround), spot.untouched.transform, Vector3.zero);
                Attach(template("DigSpot_Open", OpenPit), spot.dug.transform, Vector3.zero);
            }
            Material glow = Additive("PickupGlow", "SoftDot.png", Color.white);
            foreach (LoreNote note in Object.FindObjectsByType<LoreNote>(FindObjectsSortMode.InstanceID))
                Attach(template("LoreNote", k => Letter(k, glow)), note.transform, Vector3.zero);
            foreach (GrenadeBox box in Object.FindObjectsByType<GrenadeBox>(FindObjectsSortMode.InstanceID))
            {
                Attach(template("GrenadeBox", GrenadeCase), box.transform, Vector3.zero);
                Attach(template("GrenadeBox_Content", GrenadePair), box.content.transform, Vector3.zero);
            }
        }

        /// <summary>Doorway that somebody filled with bricks and plaster. Origin on the floor, the wall runs along X.</summary>
        private static void CrackedBricks(PropKit k)
        {
            const float w = CrackedWall.Width, h = CrackedWall.Height, d = MotelInner;
            k.Box(_plaster, new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, d), 0f);
            k.Box(_wall, new Vector3(0f, 0.2f, 0f), new Vector3(w, 0.4f, d + 0.1f), 0.03f);
            foreach (float s in new[] { -1f, 1f }) k.Box(_wall, new Vector3(s * 0.68f, h + 0.04f, 0f), new Vector3(1.02f, 0.12f, d + 0.2f), 0.03f, Quaternion.Euler(0f, 0f, s * 2.4f)); // the coping has split
            foreach (float f in new[] { -1f, 1f })
            {
                float z = f * (d * 0.5f + 0.012f);
                foreach (var (x, y, bw, bh) in new[] { (-0.06f, 1.2f, 0.62f, 0.5f), (0.16f, 1.52f, 0.42f, 0.26f), (-0.3f, 0.9f, 0.4f, 0.24f), (0.84f, 2.12f, 0.3f, 0.34f), (-0.9f, 0.66f, 0.34f, 0.22f) })
                    k.Box(_brick, new Vector3(x * -f, y, z), new Vector3(bw, bh, 0.05f), 0.02f);
                Crack(k, f, new Vector2(0.05f, h), new Vector2(-0.12f, 2.2f), new Vector2(0.16f, 1.86f), new Vector2(-0.06f, 1.5f), new Vector2(0.14f, 1.1f), new Vector2(-0.16f, 0.72f), new Vector2(0.02f, 0.42f));
                Crack(k, f, new Vector2(0.14f, 1.86f), new Vector2(0.5f, 1.98f), new Vector2(0.74f, 1.7f), new Vector2(1.12f, 1.78f));
                Crack(k, f, new Vector2(-0.06f, 1.5f), new Vector2(-0.44f, 1.62f), new Vector2(-0.66f, 1.36f), new Vector2(-1.1f, 1.5f));
                Crack(k, f, new Vector2(0.14f, 1.1f), new Vector2(0.52f, 0.92f), new Vector2(0.68f, 0.62f), new Vector2(1.06f, 0.5f));
                Crack(k, f, new Vector2(-0.16f, 0.72f), new Vector2(-0.56f, 0.6f), new Vector2(-0.8f, 0.44f));
            }
            // The split shows on top as well, which is what the camera sees first
            for (int i = 0; i < 4; i++) k.Box(_void, new Vector3(0.05f + (i % 2 - 0.5f) * 0.12f, h + 0.012f, -0.27f + i * 0.18f), new Vector3(0.07f, 0.03f, 0.22f), 0f, Quaternion.Euler(0f, i % 2 == 0 ? 32f : -32f, 0f));
            var dice = new System.Random(5);
            for (int i = 0; i < 16; i++) // crumbs at its foot
            {
                float s = 0.07f + (float)dice.NextDouble() * 0.13f, x = ((float)dice.NextDouble() - 0.5f) * w * 0.9f, z = (i % 3 == 0 ? 1f : -1f) * (d * 0.5f + 0.12f + (float)dice.NextDouble() * 0.5f);
                k.Box(i % 3 == 1 ? _plaster : _brick, new Vector3(x, 0.05f + s * 0.3f, z), new Vector3(s * 1.5f, s * 0.7f, s), 0.02f, Quaternion.Euler(0f, i * 47f, i % 5 * 4f));
            }
            k.Picture(_stain, new Vector3(0f, 0.064f, -0.62f), 2.2f, 1.1f, Quaternion.Euler(90f, 0f, 0f));
        }

        private static void Crack(PropKit k, float side, params Vector2[] points)
        {
            for (int i = 0; i + 1 < points.Length; i++)
            {
                Vector2 a = points[i], b = points[i + 1], d = b - a;
                k.Box(_void, new Vector3((a.x + b.x) * 0.5f * -side, (a.y + b.y) * 0.5f, side * (MotelInner * 0.5f + 0.034f)), new Vector3(d.magnitude + 0.03f, Mathf.Lerp(0.06f, 0.03f, i / (float)points.Length), 0.025f), 0f,
                    Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x * -side) * Mathf.Rad2Deg));
            }
        }

        private static void OpenedBricks(PropKit k)
        {
            BrokenEdges(k, CrackedWall.Width, CrackedWall.Height, MotelInner);
            Rubble(k, 2.1f, 2.6f, 30);
        }

        /// <summary>Heap of fresh earth with a stick in it.</summary>
        private static void LooseGround(PropKit k)
        {
            var dice = new System.Random(8);
            k.Ball(_looseSoil, new Vector3(0f, 0.03f, 0f), new Vector3(1.9f, 0.5f, 1.5f), 16);
            for (int i = 0; i < 18; i++)
            {
                float a = i * 2.4f, d = 0.35f + (float)dice.NextDouble() * 0.75f, s = 0.1f + (float)dice.NextDouble() * 0.16f;
                k.Ball(i % 5 == 4 ? _wall : _looseSoil, new Vector3(Mathf.Cos(a) * d, 0.24f - d * 0.17f, Mathf.Sin(a) * d * 0.8f), new Vector3(s, s * 0.75f, s), 6);
            }
            k.Cyl(_woodDark, new Vector3(0.24f, 0.1f, 0.16f), new Vector3(0.36f, 0.86f, 0.2f), 0.03f, 0.024f, 6);
            k.Box(_fabricRust, new Vector3(0.46f, 0.72f, 0.19f), new Vector3(0.26f, 0.2f, 0.02f), 0.005f, Quaternion.Euler(0f, 8f, -14f)); // rag that marks the spot
            k.Cyl(_dark, new Vector3(-0.62f, 0.09f, -0.5f), new Vector3(0.02f, 0.13f, -0.72f), 0.03f, -1f, 7); // broken shovel
            k.Box(_steel, new Vector3(-0.76f, 0.09f, -0.45f), new Vector3(0.32f, 0.03f, 0.24f), 0.01f, Quaternion.Euler(0f, 18f, 6f));
        }

        private static void OpenPit(PropKit k)
        {
            var dice = new System.Random(9);
            k.Cyl(_looseSoil, new Vector3(0f, 0.02f, 0f), new Vector3(0f, 0.09f, 0f), 0.86f, 0.74f, 20, 0f);
            k.Cyl(_void, new Vector3(0f, 0.06f, 0f), new Vector3(0f, 0.1f, 0f), 0.6f, -1f, 20, 0f);
            for (int i = 0; i < 24; i++)
            {
                float a = i * 0.27f + 0.2f, s = 0.2f + (float)dice.NextDouble() * 0.2f, d = 0.82f + (float)dice.NextDouble() * 0.24f;
                k.Ball(_looseSoil, new Vector3(Mathf.Cos(a) * d, 0.06f, Mathf.Sin(a) * d * 0.85f), new Vector3(s * 1.4f, s, s * 1.2f), 7);
            }
            Quaternion q = Quaternion.Euler(0f, 24f, 9f); // the box that lay in it
            var at = new Vector3(0.06f, 0.14f, 0.05f);
            k.Box(_woodDark, at, new Vector3(0.62f, 0.12f, 0.42f), 0.01f, q);
            k.Box(_void, at + q * new Vector3(0f, 0.062f, 0f), new Vector3(0.5f, 0.01f, 0.3f), 0f, q);
            k.Box(_woodLight, new Vector3(-0.78f, 0.24f, 0.4f), new Vector3(0.62f, 0.05f, 0.42f), 0.01f, Quaternion.Euler(18f, -20f, 24f));
        }

        private static void Letter(PropKit k, Material glow)
        {
            k.Box(_card, new Vector3(0.03f, 0.012f, -0.02f), new Vector3(0.52f, 0.02f, 0.66f), 0.006f, Quaternion.Euler(0f, 5f, 0f));
            k.Box(_paper, new Vector3(0f, 0.028f, 0f), new Vector3(0.44f, 0.012f, 0.58f), 0f);
            for (int i = 0; i < 6; i++) k.Box(_dark, new Vector3(i == 5 ? -0.07f : 0f, 0.036f, 0.2f - i * 0.075f), new Vector3(i == 5 ? 0.18f : 0.33f, 0.002f, 0.016f), 0f);
            k.Box(_brass, new Vector3(0f, 0.04f, 0.27f), new Vector3(0.14f, 0.02f, 0.05f), 0.005f);
            k.Picture(glow, new Vector3(0f, 0.05f, 0f), 1.15f, 1.15f, Quaternion.Euler(90f, 0f, 0f));
        }

        /// <summary>Open army box, 0.95 m wide, with its lid leaning at the back.</summary>
        private static void GrenadeCase(PropKit k)
        {
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_olive, new Vector3(0f, 0.22f, s * 0.29f), new Vector3(0.95f, 0.44f, 0.05f), 0.01f);
                k.Box(_olive, new Vector3(s * 0.45f, 0.22f, 0f), new Vector3(0.05f, 0.44f, 0.56f), 0.01f);
                k.Box(_dark, new Vector3(s * 0.3f, 0.22f, -0.32f), new Vector3(0.08f, 0.46f, 0.03f), 0.01f);
            }
            k.Box(_sack, new Vector3(0f, 0.24f, 0f), new Vector3(0.88f, 0.12f, 0.54f), 0.03f);
            k.Box(_olive, new Vector3(0f, 0.62f, 0.39f), new Vector3(0.95f, 0.06f, 0.6f), 0.015f, Quaternion.Euler(-74f, 0f, 0f));
            k.Box(_amber, new Vector3(0f, 0.24f, -0.318f), new Vector3(0.3f, 0.14f, 0.012f), 0f);
        }

        private static void GrenadePair(PropKit k)
        {
            foreach (float s in new[] { -1f, 1f })
            {
                var p = new Vector3(s * 0.2f, 0.4f, -0.02f);
                k.Ball(_green, p, new Vector3(0.24f, 0.28f, 0.24f), 12);
                k.Ring(_olive, p, Vector3.up, 0.12f, 0.012f, 14);
                k.Cyl(_steel, p + Vector3.up * 0.12f, p + Vector3.up * 0.2f, 0.05f, -1f, 9);
                k.Box(_steel, p + new Vector3(0.07f, 0.12f, 0f), new Vector3(0.04f, 0.2f, 0.05f), 0.01f, Quaternion.Euler(0f, 0f, 16f));
                k.Ring(_brass, p + new Vector3(-0.08f, 0.17f, 0f), Vector3.forward, 0.05f, 0.01f, 12);
            }
        }

        /// <summary>Door of a room in the boarding house, 2 m wide, origin in its middle.</summary>
        private static void RoomDoor(PropKit k)
        {
            k.Box(_woodDark, Vector3.zero, new Vector3(2.1f, 2.8f, 0.16f), 0.03f);
            foreach (float f in new[] { -1f, 1f })
            {
                foreach (float x in new[] { -0.5f, 0.5f })
                    foreach (var (y, h) in new[] { (0.62f, 1.2f), (-0.72f, 1f) }) k.Box(_teal, new Vector3(x, y, f * 0.09f), new Vector3(0.82f, h, 0.04f), 0.03f);
                k.Picture(_roomPlates[3], new Vector3(0f, 0.72f, f * 0.125f), 0.62f, 0.39f, Quaternion.Euler(0f, f < 0f ? 0f : 180f, 0f));
                k.Box(_steel, new Vector3(0f, -0.06f, f * 0.12f), new Vector3(2.12f, 0.1f, 0.04f), 0.01f);
                k.Box(_brass, new Vector3(-0.74f, -0.1f, f * 0.15f), new Vector3(0.26f, 0.3f, 0.09f), 0.03f);
                k.Ring(_steel, new Vector3(-0.74f, 0.08f, f * 0.15f), Vector3.forward, 0.09f, 0.022f, 14);
            }
        }
    }
}
#endif
