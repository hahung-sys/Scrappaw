#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    /// <summary>
    /// The ford: a wide way down on both sides, gravel and flat stones between them, and banks of earth along the edge.
    /// Wading is slow (the stones are only for the eye), but the banks hide whoever keeps low between them. The bridge
    /// next to it wants mending first; then it is quick, and in full view.
    /// </summary>
    public static partial class RungCamBuilder
    {
        private static void BuildFord()
        {
            for (int i = 0; i < RungCamLayout.Levees.Length; i++)
            {
                Vector2 bank = RungCamLayout.Bank(RungCamLayout.Levees[i].x, RungCamLayout.Levees[i].y > 0f, out Vector2 up), at = bank + up * 0.85f;
                int seed = i;
                Prop(at.x, at.y, Mathf.Atan2(up.x, up.y) * Mathf.Rad2Deg, k => Levee(k, seed), new Vector3(4.6f, 0.8f, 1f), "Levee");
            }

            Vector2 south = RungCamLayout.Bank(RungCamLayout.Ford, false, out Vector2 upS), north = RungCamLayout.Bank(RungCamLayout.Ford, true, out Vector2 upN);
            foreach (var (bank, up) in new[] { (south, upS), (north, upN) })
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector2 p = bank + up * 0.3f + new Vector2(up.y, -up.x) * (s * (RungCamLayout.FordWidth * 0.5f + 0.45f));
                    int side = s;
                    Prop(p.x, p.y, Mathf.Atan2(up.x, up.y) * Mathf.Rad2Deg, k => FordPost(k, side), new Vector3(0.24f, 1.6f, 0.24f), "FordPost");
                }

            Vector2 a = south - upS * 3.6f, b = north - upN * 3.6f, across = (b - a).normalized;
            int n = Mathf.RoundToInt(Vector2.Distance(a, b) / 0.95f);
            for (int i = 0; i <= n; i++)
            {
                Vector2 p = Vector2.Lerp(a, b, i / (float)n) + new Vector2(across.y, -across.x) * V(i * 3 + 700, -0.7f, 0.7f);
                PropKit k = Put(p.x, p.y, i * 67f, Map.streamBed);
                k.Lump(_rock, new Vector3(0f, 0.02f, 0f), new Vector3(V(i + 710, 0.8f, 1.15f), 0.26f, V(i + 720, 0.65f, 0.95f)), i + 3, 0.1f, 9);
                for (int j = 0; j < 3; j++)
                    k.Lump(_rock, new Vector3(V(i * 5 + j, -1.5f, 1.5f), 0.02f, V(i * 7 + j, -1.5f, 1.5f)), new Vector3(0.34f, 0.18f, 0.28f) * V(i + j * 9, 0.6f, 1.2f), i + j, 0.18f, 6);
            }
        }

        /// <summary>How much of the bed is gravel: all of it on the way between the two slopes.</summary>
        private static float FordBed(float x, float z, float rough)
        {
            Vector2 a = RungCamLayout.Bank(RungCamLayout.Ford, false, out _), ab = RungCamLayout.Bank(RungCamLayout.Ford, true, out _) - a, p = new Vector2(x, z) - a;
            float t = Mathf.Clamp01(Vector2.Dot(p, ab) / ab.sqrMagnitude);
            return Step(4.2f, 2f, (p - ab * t).magnitude + rough * 2f);
        }

        /// <summary>Earth, roots and an old log on the edge of the bank. +Z is the side of the land.</summary>
        private static void Levee(PropKit k, int seed)
        {
            // One long heap, lower at the ends, with a coat of moss that hangs over it unevenly
            k.Lump(_dirt, new Vector3(-0.75f, 0.2f, 0f), new Vector3(3.3f, 1.16f, 1.45f), seed * 11, 0.1f, 14);
            k.Lump(_dirt, new Vector3(0.85f, 0.2f, 0.06f), new Vector3(3.1f, 1.1f, 1.35f), seed * 11 + 1, 0.1f, 14);
            k.Lump(_dirt, new Vector3(0f, 0.06f, 0.35f), new Vector3(4.9f, 0.62f, 1.7f), seed * 11 + 2, 0.12f, 14);
            k.Lump(_leafDeep, new Vector3(V(seed * 3, -0.9f, -0.5f), 0.6f, 0.12f), new Vector3(2.3f, 0.42f, 1.05f), seed * 13, 0.16f, 11);
            k.Lump(_leafDeep, new Vector3(V(seed * 3 + 1, 0.8f, 1.2f), 0.52f, 0.22f), new Vector3(1.7f, 0.42f, 0.95f), seed * 13 + 1, 0.18f, 10);
            for (int i = 0; i < 9; i++)
                Tuft(k, new Vector3(-2f + i * 0.5f, i % 3 == 0 ? 0.2f : 0.6f, i % 3 == 0 ? 0.85f : V(seed + i * 19, -0.1f, 0.35f)), seed * 9 + i, V(seed * 5 + i, 0.22f, 0.4f), 0f);
            for (int i = 0; i < 4; i++)
                k.Lump(_rock, new Vector3(V(seed * 7 + i, -0.4f, 0.4f) - 1.8f + i * 1.2f, 0.1f, i % 2 == 0 ? -0.62f : 0.8f), new Vector3(0.7f, 0.5f, 0.55f) * V(seed + i * 5, 0.6f, 1.15f), seed + i * 3, 0.18f, 8);
            if (seed % 2 == 0)
            {
                k.Cyl(_bark, new Vector3(-1.9f, 0.68f, -0.1f), new Vector3(1.7f, 0.74f, 0.08f), 0.2f, 0.16f, 10, 0.02f);
                k.Cyl(_woodLight, new Vector3(-1.93f, 0.68f, -0.1f), new Vector3(-1.89f, 0.68f, -0.1f), 0.16f, -1f, 10, 0f);
            }
            else
                for (int r = 0; r < 3; r++)
                {
                    float x = -1.2f + r * 1.15f;
                    k.Tube(_bark, 0.05f, new Vector3(x, 0.8f, 0.2f), new Vector3(x + 0.1f, 0.72f, -0.35f), new Vector3(x + V(seed + r, -0.2f, 0.2f), 0.3f, -0.6f), new Vector3(x + V(seed + r * 3, -0.3f, 0.3f), 0f, -0.72f));
                }
        }

        /// <summary>A stake with a rag and a paw sign: here one can get down to the water.</summary>
        private static void FordPost(PropKit k, int side)
        {
            k.Cyl(_woodDark, Vector3.down * 0.1f, new Vector3(side * 0.05f, 1.6f, 0f), 0.09f, 0.07f, 8, 0.02f);
            k.Ring(_sack, new Vector3(side * 0.04f, 1.28f, 0f), Vector3.up, 0.1f, 0.03f, 10);
            k.Box(_amber, new Vector3(side * 0.05f, 1.34f, -0.1f), new Vector3(0.34f, 0.34f, 0.05f), 0.015f, Quaternion.Euler(12f, 0f, side * 4f));
            k.Picture(_stencilPaw, new Vector3(side * 0.05f, 1.34f, -0.132f), 0.27f, 0.27f, Quaternion.Euler(12f, 0f, side * 4f));
            k.Lump(_rock, new Vector3(-side * 0.1f, 0.06f, 0.08f), new Vector3(0.5f, 0.3f, 0.45f), side + 5, 0.18f, 7);
        }
    }
}
#endif
