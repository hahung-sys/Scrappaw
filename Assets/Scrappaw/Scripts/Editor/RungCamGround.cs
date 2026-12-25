#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The ground of the forest: its materials, the painted map of grass, paths and mud, and everything along the ledges.
    public static partial class RungCamBuilder
    {
        private const string MatPath = "Assets/Scrappaw/Materials/RungCam/", PaintPath = "Assets/Scrappaw/Textures/RungCam/GroundPaint.png";

        // The street versions of paint and stone; the bunker has materials of the same names
        private static Material _wall, _brick, _teal, _red, _green, _cream, _amber, _olive, _black;
        private static Material _boardForest, _ground, _stream, _bark, _rock, _dirt, _leaf, _leafWarm, _leafDeep, _blade, _bladeDry;

        private static void LoadForestMaterials()
        {
            LoadMaterials();
            LoadStreetMaterials();
            _rng = new System.Random(2711);
            Cells.Clear();
            _wall = DistrictBuilder._wall;
            _brick = DistrictBuilder._brick;
            _teal = DistrictBuilder._teal;
            _red = DistrictBuilder._red;
            _green = DistrictBuilder._green;
            _cream = DistrictBuilder._cream;
            _amber = DistrictBuilder._amber;
            _olive = DistrictBuilder._olive;
            _black = DistrictBuilder._black;

            _boardForest = Printed("Board_FuelForest", "Board_FuelForest.jpg", 0.3f);

            MatDir = MatPath;
            Directory.CreateDirectory(MatDir);
            Color sage = Palette.PropAwningSage, olive = Palette.GearOlive, earth = Palette.WallTrim;
            _bark = Surface("Bark", "WallConcrete", Color.Lerp(earth, Palette.PropCrateWood, 0.18f) * 2f, 0.9f, 0.3f, 2.2f);
            _rock = Surface("Rock", "WallConcrete", Color.Lerp(Palette.SteelNeutral, earth, 0.22f) * 1.75f, 0.45f, 0.45f, 1.8f);
            _dirt = Surface("Dirt", "Asphalt", Color.Lerp(earth, Palette.FloorTile, 0.35f) * 5f, 0.4f, 0.5f, 1.4f);
            _leaf = Plain("Leaf_Forest", Color.Lerp(sage, Palette.TurtleShell, 0.35f) * 0.92f, 0.28f, 0f);
            _leafWarm = Plain("Leaf_Dry", Color.Lerp(sage, Palette.HouseOchre, 0.3f) * 0.95f, 0.25f, 0f);
            _leafDeep = Plain("Leaf_Deep", Color.Lerp(olive, Palette.TurtleShell, 0.5f) * 0.72f, 0.3f, 0f);
            _blade = Plain("Grass_Blade", Color.Lerp(sage, olive, 0.45f) * 0.9f, 0.15f, 0f);
            _bladeDry = Plain("Grass_Dry", Color.Lerp(sage, Palette.HouseOchre, 0.42f) * 0.82f, 0.15f, 0f);

            _stream = Overlay("Stream", "SoftDot.png", Fade(Color.Lerp(Palette.PropContainer, Palette.SmokeGray, 0.42f) * 0.85f, 0.74f), 0.94f);
            _stream.SetFloat("_Metallic", 0.8f); // half mirror, like the puddles
            _stream.SetTexture("_BaseMap", null);
            _stream.SetTexture("_BumpMap", Tex("Plaster_Normal.jpg", normal: true));
            _stream.SetFloat("_BumpScale", 0.55f);
            _stream.EnableKeyword("_NORMALMAP");
            _stream.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent - 10; // below leaves and puddles
            _stream.SetTextureScale("_BaseMap", Vector2.one * (Rim * 2f / 5f));

            _ground = Get("ForestGround", "Scrappaw/ForestGround");
            _ground.SetFloat("_Area", Rim);
            foreach (var (slot, tex) in new[] { ("Grass", "Grass"), ("Earth", "Asphalt"), ("Mud", "FloorConcrete") })
            {
                _ground.SetTexture($"_{slot}Map", Tex(tex + "_Color.jpg"));
                _ground.SetTexture($"_{slot}Bump", Tex(tex + "_Normal.jpg", normal: true));
            }
            _ground.SetTexture("_LeafMap", Tex("Leaves.png", clamp: true));
            _ground.SetColor("_GrassColor", Color.Lerp(Color.white, olive, 0.22f) * 1.12f);
            _ground.SetColor("_DryColor", Color.Lerp(Color.white, Palette.HouseOchre, 0.55f) * 1.2f);
            _ground.SetColor("_LitterColor", Color.Lerp(Color.Lerp(earth, Palette.FloorTile, 0.4f), Palette.GearOlive, 0.35f) * 1.05f);
            _ground.SetColor("_EarthColor", Color.Lerp(Palette.FloorTile, Palette.HouseOchre, 0.16f) * 1.12f);
            _ground.SetColor("_MudColor", Color.Lerp(Color.Lerp(earth, Palette.FloorTile, 0.3f), Palette.PropMetalDark, 0.3f) * 0.95f);
        }

        // ------------------------------------------------------------------ paint

        private static float Noise(float x, float z, float size, float seed = 0f) => Mathf.PerlinNoise(x / size + 311.7f + seed * 17.3f, z / size + 127.1f + seed * 9.1f);

        private static float Step(float from, float to, float v) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, v));

        /// <summary>
        /// One pixel per 32 cm of ground. Red grass, green trodden earth, blue mud, the rest leaf litter; alpha is how much
        /// light gets there: less below ledges, under trees and in deep water.
        /// </summary>
        private static void PaintGround(List<Vector3> shades)
        {
            const int size = 1024;
            var px = new Color[size * size];
            float cell = Rim * 2f / size;
            for (int j = 0; j < size; j++)
                for (int i = 0; i < size; i++)
                {
                    float x = (i + 0.5f) * cell - Rim, z = (j + 0.5f) * cell - Rim;
                    float rough = (Noise(x, z, 2.6f) - 0.5f) * 0.75f + (Noise(x, z, 0.8f, 7f) - 0.5f) * 0.5f, wide = Noise(x, z, 17f, 1f), top = Map.Top(x, z), light = 1f;
                    float path = Step(2.3f, 0.7f, Map.TrailDistance(x, z) + rough * 1.7f);
                    float leaves = Step(0.5f, 0.82f, wide + rough * 0.4f), mud = 0f;

                    if (InWater(x, z, out float shore))
                    {
                        mud = 1f - Step(0.5f, 0.75f, Noise(x, z, 5f, 3f)) * 0.5f;
                        mud *= 1f - FordBed(x, z, rough);
                        path = 1f - mud;
                        leaves = 0f;
                        light = 0.62f + 0.38f * Step(0f, 1.3f, shore);
                        Rect d = RungCamLayout.DeepWater;
                        float inside = Mathf.Min(Mathf.Min(x - d.xMin, d.xMax - x), Mathf.Min(z - d.yMin, d.yMax - z));
                        light *= Mathf.Lerp(1f, 0.3f, Step(-4f, 5f, inside + rough * 3f));
                        if (top > Map.streamBed + 0.03f) { path = 0.6f; mud = 0.4f; light = 0.95f; } // the ways out
                    }
                    else
                    {
                        mud = Step(2.6f, 0.4f, shore + rough * 2.4f);
                        foreach (MapZoneDef zone in Map.zones)
                        {
                            if (zone.id == "lake" || zone.id == "outlet") continue;
                            Vector2 off = new Vector2(Mathf.Abs(x - zone.center.x) / zone.size.x, Mathf.Abs(z - zone.center.y) / zone.size.y) * 2f;
                            float worn = Step(1f, 0.55f, Mathf.Max(off.x, off.y) + rough * 0.5f);
                            if (zone.id == "hill") worn *= 0.25f;
                            path = Mathf.Max(path, worn * (zone.id == "sawmill" ? Step(0.12f, 0.45f, Noise(x, z, 7f, 2f) + rough * 0.4f) : Step(0.3f, 0.65f, Noise(x, z, 7f, 2f) + rough * 0.4f)));
                        }
                        if (Map.IsCovered(new Vector3(x, 0f, z))) path = 1f; // no rain, no grass
                        float ledge = 0f; // higher ground close by keeps the light away
                        for (int k = 0; k < 8; k++)
                        {
                            float a = k * Mathf.PI / 4f, rise = Map.Top(x + Mathf.Cos(a) * 0.55f, z + Mathf.Sin(a) * 0.55f) - top;
                            ledge = Mathf.Max(ledge, rise);
                        }
                        light = 1f - 0.42f * Mathf.Clamp01(ledge * 1.4f);
                    }
                    path = Mathf.Min(path, 1f - mud);
                    leaves = Mathf.Min(leaves, 1f - mud - path);
                    px[j * size + i] = new Color(1f - mud - path - leaves, path, mud, light);
                }

            foreach (Vector3 s in shades) // x, z, radius
            {
                int reach = Mathf.CeilToInt(s.z / cell), ci = Mathf.FloorToInt((s.x + Rim) / cell), cj = Mathf.FloorToInt((s.y + Rim) / cell);
                for (int j = Mathf.Max(0, cj - reach); j <= Mathf.Min(size - 1, cj + reach); j++)
                    for (int i = Mathf.Max(0, ci - reach); i <= Mathf.Min(size - 1, ci + reach); i++)
                    {
                        float d = Mathf.Sqrt((i - ci) * (i - ci) + (j - cj) * (j - cj)) * cell / s.z;
                        if (d >= 1f) continue;
                        Color c = px[j * size + i];
                        float under = (1f - d * d) * 0.8f;
                        c.r *= 1f - under; // no grass at the foot of a tree
                        c.a *= 1f - 0.4f * (1f - d) * (1f - d);
                        px[j * size + i] = c;
                    }
            }

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
            tex.SetPixels(px);
            Directory.CreateDirectory(Path.GetDirectoryName(PaintPath));
            File.WriteAllBytes(PaintPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(PaintPath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(PaintPath);
            if (importer.sRGBTexture || importer.wrapMode != TextureWrapMode.Clamp)
            {
                importer.sRGBTexture = false;
                importer.alphaIsTransparency = false;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.anisoLevel = 4;
                importer.SaveAndReimport();
            }
            _ground.SetTexture("_Control", AssetDatabase.LoadAssetAtPath<Texture2D>(PaintPath));
            EditorUtility.SetDirty(_ground);
        }

        /// <summary>In the stream or lake, also behind the fence. <paramref name="shore"/>: metres to the bank, north-south.</summary>
        private static bool InWater(float x, float z, out float shore)
        {
            Map.Banks(Mathf.Clamp(x, -Map.half, Map.half), out float south, out float north);
            shore = Mathf.Min(Mathf.Abs(z - south), Mathf.Abs(z - north));
            return z > south && z < north;
        }

        // ------------------------------------------------------------------ ledges

        private enum Edge { Rocks, Stakes, Stone }

        /// <summary>Boulders, roots and overhanging grass on every step of the ground. Slopes and stairs stay free.</summary>
        private static void BuildLedges()
        {
            Vector3[] s = Map.stream;
            for (int i = 0; i <= s.Length; i++)
            {
                Vector3 a = i == 0 ? new Vector3(-Rim, s[0].y, s[0].z) : s[i - 1], b = i == s.Length ? new Vector3(Rim, s[i - 1].y, s[i - 1].z) : s[i];
                Ledge(new Vector2(b.x, b.y), new Vector2(a.x, a.y), Edge.Rocks); // walked with the low side on the right
                Ledge(new Vector2(a.x, a.z), new Vector2(b.x, b.z), Edge.Rocks);
            }
            foreach (TerrainPiece p in Map.pieces)
            {
                if (p.deck || p.name.StartsWith("Lookout")) continue;
                Edge kind = p.name.StartsWith("Camp") ? Edge.Stakes : p.name.StartsWith("Sawmill") ? Edge.Stone : Edge.Rocks;
                Vector2 h = p.size * 0.5f;
                float yaw = p.yaw * Mathf.Deg2Rad;
                Vector2 C(float x, float y) => p.center + new Vector2(x * Mathf.Cos(yaw) + y * Mathf.Sin(yaw), -x * Mathf.Sin(yaw) + y * Mathf.Cos(yaw));
                Vector2[] c = { C(-h.x, -h.y), C(-h.x, h.y), C(h.x, h.y), C(h.x, -h.y) };
                for (int i = 0; i < 4; i++)
                    if (p.low == p.high || i % 2 == 0) Ledge(c[(i + 1) % 4], c[i], kind); // the ends of a slope are open
            }
        }

        private static int _ledge;

        /// <summary>From a to b with the low ground on the right-hand side.</summary>
        private static void Ledge(Vector2 a, Vector2 b, Edge kind)
        {
            float length = Vector2.Distance(a, b);
            int steps = Mathf.Max(1, Mathf.RoundToInt(length / 0.95f));
            Vector2 along = (b - a) / length, low = new Vector2(along.y, -along.x);
            float yaw = Mathf.Atan2(low.x, low.y) * Mathf.Rad2Deg; // local +Z points to the low side
            for (int i = 0; i < steps; i++)
            {
                int seed = ++_ledge;
                Vector2 p = Vector2.Lerp(a, b, (i + 0.5f) / steps);
                float upper = Map.Top(p.x - low.x * 0.2f, p.y - low.y * 0.2f), lower = Map.Top(p.x + low.x * 0.3f, p.y + low.y * 0.3f), rise = upper - lower;
                if (rise < 0.22f || OnBridge(p)) continue;
                bool far = low.y > 0.75f, outside = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y)) > Map.half + 2f;
                PropKit k = Put(p.x, p.y, yaw, lower);
                float w = length / steps;
                if (kind == Edge.Stone) StoneStep(k, seed, w, rise);
                else if (kind == Edge.Stakes) StakeStep(k, seed, w, rise);
                else if (!far) RockStep(k, seed, w, rise);
                else if (seed % 2 == 0) k.Lump(_rock, new Vector3(0f, rise * 0.4f, 0.02f), new Vector3(w * 1.1f, rise * 0.9f, 0.7f), seed, 0.16f, 6);
                if (outside) continue;
                if (kind != Edge.Stone || seed % 3 == 0)
                    for (int t = 0; t < 2; t++) Tuft(k, new Vector3(V(seed + t * 31, -0.5f, 0.5f) * w, rise - 0.01f, V(seed + t * 47, -0.22f, 0.02f)), seed + t, 0.3f, kind == Edge.Rocks ? 0.22f : 0f);
            }
        }

        private static bool OnBridge(Vector2 p)
        {
            foreach (Vector2 pier in new[] { RungCamLayout.Pier, RungCamLayout.PierWest })
                if (Mathf.Abs(p.x - pier.x) < 1.2f && Mathf.Abs(p.y - pier.y) < 5f) return true;
            foreach (Vector2 b in RungCamLayout.Bridges)
                if (Mathf.Abs(p.x - b.x) < 1.5f && Mathf.Abs(p.y - b.y) < 5f) return true;
            return false;
        }

        private static void RockStep(PropKit k, int seed, float w, float rise)
        {
            // Turf that hangs over, with the dark earth it grows in
            k.Lump(_dirt, new Vector3(0f, rise - 0.14f, 0.0f), new Vector3(w * 1.35f, 0.3f, 0.42f), seed, 0.12f, 6);
            float tall = Mathf.Min(rise, 1.5f);
            switch (seed % 4)
            {
                case 0:
                    k.Lump(_rock, new Vector3(0f, tall * 0.34f, 0.12f), new Vector3(w * 1.25f, tall * 0.95f, 0.8f), seed, 0.17f, 8);
                    k.Lump(_leafDeep, new Vector3(-0.1f, tall * 0.72f, 0.16f), new Vector3(w * 0.7f, 0.16f, 0.4f), seed, 0.1f, 6); // moss
                    break;
                case 1:
                    k.Lump(_rock, new Vector3(-w * 0.22f, tall * 0.2f, 0.18f), new Vector3(w * 0.8f, tall * 0.6f, 0.62f), seed, 0.18f, 7);
                    k.Lump(_rock, new Vector3(w * 0.3f, tall * 0.5f, 0.02f), new Vector3(w * 0.7f, tall * 0.5f, 0.5f), seed + 5, 0.16f, 7);
                    break;
                case 2: // roots feel their way down
                    for (int r = 0; r < 3; r++)
                    {
                        float x = (r - 1) * w * 0.3f + V(seed + r, -0.08f, 0.08f);
                        k.Tube(_bark, 0.045f - r * 0.008f, new Vector3(x, rise + 0.02f, -0.3f), new Vector3(x + 0.05f, rise - 0.1f, 0.1f), new Vector3(x + V(seed + r * 3, -0.2f, 0.2f), rise * 0.45f, 0.17f), new Vector3(x + V(seed + r * 7, -0.35f, 0.35f), 0.02f, 0.26f));
                    }
                    k.Lump(_rock, new Vector3(w * 0.25f, 0.1f, 0.3f), new Vector3(0.5f, 0.34f, 0.42f), seed, 0.2f, 6);
                    break;
                default:
                    k.Lump(_rock, new Vector3(w * 0.1f, tall * 0.28f, 0.1f), new Vector3(w * 1.15f, tall * 0.72f, 0.66f), seed, 0.2f, 8);
                    k.Lump(_rock, new Vector3(-w * 0.35f, 0.08f, 0.42f), new Vector3(0.42f, 0.26f, 0.36f), seed + 9, 0.2f, 6);
                    break;
            }
        }

        private static void StakeStep(PropKit k, int seed, float w, float rise)
        {
            for (int i = 0; i < 3; i++)
            {
                float x = (i - 1) * w / 3f, top = rise + V(seed * 3 + i, -0.05f, 0.12f);
                k.Cyl(i == seed % 3 ? _woodLight : _woodDark, new Vector3(x, -0.1f, 0.12f), new Vector3(x + V(seed + i, -0.03f, 0.03f), top, 0.1f), 0.15f, 0.13f, 8, 0.03f);
            }
            k.Box(_woodDark, new Vector3(0f, rise * 0.55f, 0.27f), new Vector3(w + 0.04f, 0.12f, 0.07f), 0.02f);
        }

        private static void StoneStep(PropKit k, int seed, float w, float rise)
        {
            k.Box(_wall, new Vector3(0f, rise * 0.5f - 0.05f, 0.06f), new Vector3(w + 0.02f, rise + 0.02f, 0.26f), 0.03f);
            k.Box(_brick, new Vector3(0f, rise - 0.01f, 0.05f), new Vector3(w - 0.02f, 0.1f, 0.4f), 0.03f);
            if (seed % 3 == 0) k.Lump(_leafDeep, new Vector3(V(seed, -0.3f, 0.3f), rise * 0.35f, 0.18f), new Vector3(0.7f, rise * 0.5f, 0.14f), seed, 0.2f, 6);
            if (seed % 5 == 0) k.Lump(_rock, new Vector3(0.1f, 0.1f, 0.4f), new Vector3(0.55f, 0.32f, 0.45f), seed, 0.2f, 6);
        }

        /// <summary>Places where one is meant to jump: boards that stick out and a slide of mud below.</summary>
        private static void JumpSpot(float x, float z, float yaw)
        {
            float top = Map.Top(x, z);
            Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward, foot = new Vector3(x, 0f, z) + dir * 1.7f;
            float drop = top - Map.Top(foot.x, foot.z);
            PropKit k = Put(x, z, yaw, top);
            for (int i = -1; i <= 1; i++) k.Box(i == 0 ? _woodLight : _woodDark, new Vector3(i * 0.36f, 0.035f, 0.2f + i * 0.09f), new Vector3(0.32f, 0.06f, 1.7f), 0.015f, Quaternion.Euler(0f, V(i + 60, -4f, 4f), 0f));
            k.Box(_woodDark, new Vector3(0f, -0.04f, 0.45f), new Vector3(1.2f, 0.1f, 0.12f), 0.02f);
            k.Lump(_dirt, new Vector3(0f, -drop, 0.55f), new Vector3(1.9f, drop * 1.75f, 2.7f), 4f, 0.08f, 14);
            GroundDecal(_stencilPaw, x - dir.x * 1.1f, z - dir.z * 1.1f, 0.6f, 0.6f, yaw, top + 0.02f);
        }

        private static int Hash(int i)
        {
            unchecked
            {
                uint h = (uint)i * 2654435761u;
                h ^= h >> 15;
                h *= 2246822519u;
                h ^= h >> 13;
                return (int)(h & 0xffffff);
            }
        }

        /// <summary>The same small variation every time the scene is built.</summary>
        private static float V(int i, float a, float b) => a + (b - a) * (Hash(i + 1) / 16777216f);
    }
}
#endif
