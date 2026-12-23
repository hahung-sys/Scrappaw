using UnityEngine;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    /// <summary>Paints the sky that puddles and glass mirror at night and in the rain. It is never on screen itself.</summary>
    public static class MoodSky
    {
        private const int Size = 48;

        public static Cubemap Paint(MoodLight m, Vector3 toSun)
        {
            var cube = new Cubemap(Size, TextureFormat.RGBAHalf, true) { name = "MoodSky" };
            Color low = m.skyLow.linear, high = m.skyHigh.linear, cloudy = m.skyCloud.linear, sun = m.sun.linear;
            for (int f = 0; f < 6; f++)
            {
                var px = new Color[Size * Size];
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        Vector3 d = Direction((CubemapFace)f, (x + 0.5f) / Size * 2f - 1f, 1f - (y + 0.5f) / Size * 2f);
                        Color c = Color.Lerp(low, high, d.y < 0f ? 0.6f : Mathf.Pow(d.y, 0.55f));
                        if (d.y < 0f) c *= 0.35f;
                        else
                        {
                            float cloud = Mathf.PerlinNoise(d.x * 3.1f + 5f, d.z * 6.3f + 9f) * 0.7f + Mathf.PerlinNoise(d.x * 9f + 2f, d.z * 15f + 4f) * 0.3f;
                            c = Color.Lerp(c, cloudy * 1.4f, Mathf.Clamp01((cloud - 0.45f) * 3.2f) * 0.75f);
                        }
                        c += sun * (Mathf.Pow(Mathf.Clamp01(Vector3.Dot(d, toSun)), 40f) * m.skyGlow);
                        c.a = 1f;
                        px[y * Size + x] = c;
                    }
                cube.SetPixels(px, (CubemapFace)f);
            }
            cube.Apply(true);
            cube.SmoothEdges(2);
            return cube;
        }

        private static Vector3 Direction(CubemapFace face, float u, float v)
        {
            Vector3 d = face switch
            {
                CubemapFace.PositiveX => new Vector3(1f, v, -u),
                CubemapFace.NegativeX => new Vector3(-1f, v, u),
                CubemapFace.PositiveY => new Vector3(u, 1f, -v),
                CubemapFace.NegativeY => new Vector3(u, -1f, v),
                CubemapFace.PositiveZ => new Vector3(u, v, 1f),
                _ => new Vector3(-u, v, -1f)
            };
            return d.normalized;
        }
    }
}
