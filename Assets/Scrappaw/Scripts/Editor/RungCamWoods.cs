#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // Plants and stones. Trees, bushes and boulders are a few models that stand in many places; grass is one mesh per cell.
    public static partial class RungCamBuilder
    {
        private class Model
        {
            public Mesh mesh;
            public Material[] materials;
        }

        private static readonly Dictionary<string, Model> Models = new Dictionary<string, Model>();
        private static readonly List<Vector3> Shades = new List<Vector3>();  // x, z, radius of what keeps grass and light away
        private static readonly List<Vector3> Taken = new List<Vector3>();   // x, z, radius of everything solid
        private static readonly List<Vector3> Late = new List<Vector3>();    // the same for the places around the old middle

        private static Model Shared(string key, System.Action<PropKit> build)
        {
            if (Models.TryGetValue(key, out Model m)) return m;
            var k = new PropKit();
            build(k);
            m = new Model();
            m.mesh = k.BuildShared("Shared_" + key, _meshes, out m.materials);
            return Models[key] = m;
        }

        private static GameObject Place(Model m, string name, Transform parent, Vector3 pos, float yaw, Vector3 scale, bool shadows = true)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = m.mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterials = m.materials;
            r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            return go;
        }

        // ------------------------------------------------------------------ models

        private const int TreeKinds = 5, Plants = 280, OuterPlants = 170; // trees and boulders cats and bullets have to go around

        private static Vector3[] Limbs(int kind)
        {
            int n = 3 + kind % 2;
            var tips = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n + V(kind * 9 + i, -0.5f, 0.5f), out_ = V(kind * 11 + i, 0.65f, 1.15f);
                tips[i] = new Vector3(Mathf.Cos(a) * out_, V(kind * 13 + i, 2.9f, 3.5f), Mathf.Sin(a) * out_);
            }
            return tips;
        }

        private static void Trunk(PropKit k, int kind)
        {
            Vector3 bend = new Vector3(V(kind + 70, -0.16f, 0.16f), 1.15f, V(kind + 80, -0.12f, 0.12f)), fork = new Vector3(V(kind + 90, -0.2f, 0.2f), 2.1f, V(kind + 95, -0.15f, 0.15f));
            k.Cyl(_bark, Vector3.down * 0.1f, bend, 0.27f, 0.2f, 10, 0f);
            k.Cyl(_bark, bend + Vector3.down * 0.02f, fork, 0.2f, 0.15f, 10, 0f);
            for (int i = 0; i < 5; i++)
            {
                float a = i * Mathf.PI * 0.4f + kind;
                var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                float reach = V(kind * 5 + i, 0.5f, 0.85f);
                k.Cyl(_bark, d * 0.1f + Vector3.up * 0.34f, d * reach + Vector3.up * 0.0f, 0.12f, 0.035f, 6, 0f);
            }
            foreach (Vector3 tip in Limbs(kind))
            {
                Vector3 mid = Vector3.Lerp(fork, tip, 0.5f) + Vector3.down * 0.08f;
                k.Cyl(_bark, fork + Vector3.down * 0.12f, mid, 0.11f, 0.075f, 7, 0f);
                k.Cyl(_bark, mid, tip, 0.075f, 0.03f, 6, 0f);
            }
            if (kind % 2 == 0) k.Lump(_leafDeep, new Vector3(-0.12f, 0.35f, -0.16f), new Vector3(0.3f, 0.6f, 0.24f), kind, 0.2f, 6); // moss
        }

        /// <summary>Leaves in uneven clusters around the ends of the branches, light between them.</summary>
        private static void Crown(PropKit k, int kind)
        {
            int n = 0;
            foreach (Vector3 tip in Limbs(kind))
            {
                n++;
                float s = V(kind * 17 + n, 1.25f, 1.7f);
                Cluster(k, n == 2 ? _leafWarm : _leaf, tip + Vector3.up * 0.15f, new Vector3(s, s * 0.62f, s * 0.95f), kind * 40 + n);
                Cluster(k, _leafDeep, tip + new Vector3(-tip.x * 0.4f, -0.22f, -tip.z * 0.4f), new Vector3(s * 0.9f, s * 0.45f, s * 0.9f), kind * 40 + n + 20);
            }
            Cluster(k, _leaf, new Vector3(V(kind, -0.2f, 0.2f), 3.75f, V(kind + 3, -0.1f, 0.3f)), new Vector3(1.5f, 0.85f, 1.4f), kind * 40 + 9);
        }

        private static void Cluster(PropKit k, Material mat, Vector3 at, Vector3 size, int seed)
        {
            k.Lump(mat, at, size * 0.86f, seed, 0.2f, 8);
            int leaves = mat == _leafDeep ? 10 : 26;
            for (int i = 0; i < leaves; i++)
            {
                float a = i * 2.4f + seed, up = V(seed * 31 + i, mat == _leafDeep ? -0.5f : -0.15f, 1f), flat = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up));
                var n = new Vector3(Mathf.Cos(a) * flat, up, Mathf.Sin(a) * flat);
                Vector3 p = at + Vector3.Scale(n, size * 0.46f), along = (new Vector3(n.x, -0.25f, n.z) + new Vector3(-n.z, 0f, n.x) * V(seed + i * 7, -0.9f, 0.9f)).normalized;
                k.Leaf(i % 6 == 0 && mat == _leaf ? _leafWarm : mat, p - along * 0.1f, along * V(seed + i * 3, 0.26f, 0.42f), (n + Vector3.up * 0.7f).normalized, V(seed + i * 5, 0.13f, 0.2f));
            }
        }

        private static void Bush(PropKit k, int kind)
        {
            for (int i = 0; i < 4; i++)
            {
                float a = i * 1.7f + kind, r = i == 0 ? 0f : 0.42f, s = V(kind * 7 + i, 0.6f, 0.95f);
                Cluster(k, i == 1 ? _leafDeep : i == 3 && kind == 1 ? _leafWarm : _leaf, new Vector3(Mathf.Cos(a) * r, s * 0.32f, Mathf.Sin(a) * r), new Vector3(s, s * 0.8f, s), kind * 90 + i + 500);
            }
        }

        /// <summary>One metre in every direction; stretched to fit where it stands.</summary>
        private static void Boulder(PropKit k, int kind)
        {
            k.Lump(_rock, new Vector3(0f, 0.38f, 0f), new Vector3(1.08f, 1.12f, 1.08f), kind * 3 + 1, 0.13f, 12);
            k.Lump(_rock, new Vector3(0.38f, 0.14f, -0.34f), new Vector3(0.5f, 0.42f, 0.46f), kind * 3 + 2, 0.16f, 8);
            k.Lump(_leafDeep, new Vector3(-0.1f, 0.86f, 0.08f), new Vector3(0.62f, 0.14f, 0.55f), kind * 3 + 3, 0.16f, 8);
        }

        private static void FallenTree(PropKit k)
        {
            k.Cyl(_bark, new Vector3(-2.5f, 0.42f, 0f), new Vector3(0.4f, 0.4f, 0.06f), 0.42f, 0.37f, 12, 0.03f);
            k.Cyl(_bark, new Vector3(0.38f, 0.4f, 0.06f), new Vector3(2.6f, 0.36f, -0.05f), 0.37f, 0.28f, 12, 0.03f);
            k.Cyl(_woodLight, new Vector3(-2.53f, 0.42f, 0f), new Vector3(-2.47f, 0.42f, 0f), 0.34f, -1f, 12, 0f);
            for (int i = 0; i < 6; i++) // the torn-out roots
            {
                float a = i * Mathf.PI / 3f;
                k.Cyl(_bark, new Vector3(-2.4f, 0.42f, 0f), new Vector3(-2.75f, 0.42f + Mathf.Sin(a) * 0.62f, Mathf.Cos(a) * 0.66f), 0.1f, 0.03f, 6, 0f);
            }
            for (int i = 0; i < 3; i++) k.Cyl(_bark, new Vector3(0.4f + i * 0.7f, 0.5f, 0f), new Vector3(0.7f + i * 0.75f, 0.85f + V(i, 0f, 0.25f), (i % 2 == 0 ? -1 : 1) * 0.4f), 0.08f, 0.025f, 6, 0f);
            k.Lump(_leafDeep, new Vector3(-1.2f, 0.78f, 0f), new Vector3(1.6f, 0.16f, 0.5f), 3f, 0.2f, 8);
            k.Lump(_leafDeep, new Vector3(1.1f, 0.68f, 0.02f), new Vector3(0.9f, 0.14f, 0.4f), 5f, 0.2f, 8);
            for (int i = 0; i < 4; i++) // shelf fungus
                k.Cyl(_cream, new Vector3(-0.5f + i * 0.24f, 0.36f + (i % 2) * 0.12f, -0.4f), new Vector3(-0.5f + i * 0.24f, 0.4f + (i % 2) * 0.12f, -0.42f), 0.12f, 0.09f, 8, 0.01f);
        }

        private static void Stump(PropKit k)
        {
            k.Cyl(_bark, Vector3.down * 0.05f, new Vector3(0f, 0.42f, 0f), 0.42f, 0.34f, 12, 0.02f);
            k.Cyl(_woodLight, new Vector3(0f, 0.4f, 0f), new Vector3(0f, 0.435f, 0f), 0.3f, -1f, 12, 0f);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.26f;
                k.Cyl(_bark, new Vector3(Mathf.Cos(a) * 0.25f, 0.2f, Mathf.Sin(a) * 0.25f), new Vector3(Mathf.Cos(a) * 0.72f, 0f, Mathf.Sin(a) * 0.72f), 0.1f, 0.03f, 6, 0f);
            }
        }

        /// <param name="lean">Metres the tips hang over towards +Z.</param>
        private static void Tuft(PropKit k, Vector3 p, int seed, float tall, float lean)
        {
            Material mat = seed % 5 == 0 ? _bladeDry : _blade;
            for (int i = 0; i < 6; i++)
            {
                float a = i * 1.05f + seed * 0.7f, r = V(seed * 6 + i, 0.03f, 0.13f), h = tall * V(seed * 9 + i, 0.65f, 1.15f);
                var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                k.Blade(mat, p + d * r, p + d * (r * 2.3f + 0.05f) + new Vector3(0f, h, lean), 0.065f);
            }
            if (seed % 11 != 0 || lean > 0f) return;
            for (int i = 0; i < 3; i++) // a few wild flowers
            {
                float a = i * 2.1f + seed;
                Vector3 top = p + new Vector3(Mathf.Cos(a) * 0.16f, tall * V(seed + i * 5, 0.9f, 1.3f), Mathf.Sin(a) * 0.16f);
                k.Blade(_blade, p + new Vector3(Mathf.Cos(a) * 0.05f, 0f, Mathf.Sin(a) * 0.05f), top, 0.03f);
                k.Lump(seed % 3 == 0 ? _amber : seed % 3 == 1 ? _cream : _fabricBlue, top, new Vector3(0.13f, 0.07f, 0.13f), seed, 0.1f, 6);
            }
        }

        // ------------------------------------------------------------------ planting

        private static void BuildWoods()
        {
            var trees = new GameObject("Trees").transform;
            trees.SetParent(_map, false); // their trunks stop cats and bullets
            var rng = new System.Random(27);
            float Next(float a, float b) => a + (float)rng.NextDouble() * (b - a);
            var placed = new List<Vector2>();
            const float old = RungCamLayout.CoreHalf - 5f;
            for (int tries = 0; tries < 30000 && placed.Count < Plants + OuterPlants; tries++)
            {
                bool outer = placed.Count >= Plants; // first the middle, as it always was, then the ring around it
                float reach = outer ? Map.half - 5f : old;
                var p = new Vector2(Next(-reach, reach), Next(-reach, reach));
                if (outer && Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y)) < old) continue;
                if (!FreeGround(p, outer) || placed.Exists(o => (o - p).sqrMagnitude < 27f)) continue;
                placed.Add(p);
                int n = placed.Count;
                if (n % 6 == 0)
                {
                    float w = Next(1.4f, 2.8f), h = Next(0.8f, 1.5f), d = Next(1.4f, 2.4f);
                    float turn = Next(0f, 180f);
                    if (!NearRelay(p) && !OnTrail(p) && !InNewPlace(p)) PlaceRock(trees, "Rock", p.x, p.y, w, h, d, turn, n);
                    continue;
                }
                int kind = n % TreeKinds;
                float s = Next(0.98f, 1.22f), yaw = Next(0f, 360f);
                if (NearRelay(p) || OnTrail(p) || InNewPlace(p)) continue; // after the dice, so that the rest of the wood stays as it was
                GameObject tree = Place(Shared("Trunk" + kind, k => Trunk(k, kind)), "Tree", trees, On(p.x, p.y, 0f), yaw, Vector3.one * s);
                var col = tree.AddComponent<BoxCollider>();
                col.center = new Vector3(0f, 1.5f, 0f);
                col.size = new Vector3(0.55f, 3f, 0.55f);
                GameObject crown = Place(Shared("Crown" + kind, k => Crown(k, kind)), "Crown", tree.transform, Vector3.zero, 0f, Vector3.one);
                crown.transform.localPosition = Vector3.zero;
                crown.transform.localRotation = Quaternion.identity;
                Bounds b = crown.GetComponent<MeshRenderer>().bounds;
                b.size *= 0.9f;
                Veil(crown.transform, b);
                Shades.Add(new Vector3(p.x, p.y, 2.5f * s));
                if (n % 2 == 0) GroundDecal(_leaves, p.x + 0.4f, p.y - 1.1f, 2.8f, 2.8f, n * 47f, 0.014f + n % 3 * 0.002f);
            }
            if (placed.Count < Plants + OuterPlants) Debug.LogWarning("[SCRAPPAW] Only room for " + placed.Count + " trees");
            BuildRelays(trees);
            PlantRim();
            PlantUndergrowth(placed);
            PlantGrass();
        }

        private static bool OnTrail(Vector2 p) => Map.TrailDistance(p.x, p.y) < 2.3f;

        /// <summary>The places around the old middle came later: they take trees away, but do not move the others.</summary>
        private static bool InNewPlace(Vector2 p)
        {
            foreach (Vector3 t in Late)
                if ((new Vector2(t.x, t.y) - p).sqrMagnitude < (t.z + 1.7f) * (t.z + 1.7f)) return true;
            for (int i = RungCamLayout.CoreEnemies; i < Map.enemySpawns.Length; i++)
                foreach (Vector3 r in Map.enemySpawns[i].route)
                    if (new Vector2(p.x - r.x, p.y - r.z).sqrMagnitude < 9f) return true;
            foreach (Rect yard in Yards)
                if (yard.Contains(p)) return true;
            return false;
        }

        private static bool NearRelay(Vector2 p)
        {
            foreach (RelayDef r in Map.relays)
                if ((new Vector2(r.pos.x, r.pos.z) - p).sqrMagnitude < 12f || (new Vector2(r.spawn.x, r.spawn.z) - p).sqrMagnitude < 7f) return true;
            return false;
        }

        /// <summary>Logs, rope and rust: the relay as the forest would build it, with boulders to hide behind on arrival.</summary>
        private static void BuildRelays(Transform rocks)
        {
            var look = new SignalRelays.Look { floor = _rock, legs = _woodDark, braces = _woodLight, paint = _olive, trim = _woodDark, strap = _sack };
            foreach (RelayDef r in Map.relays)
            {
                SignalRelays.Build(r, look, _room);
                Block("SignalRelay", r.pos.x, r.pos.y, r.pos.z, r.yaw, SignalRelays.Size);
                Taken.Add(new Vector3(r.pos.x, r.pos.z, 1.3f));
                Taken.Add(new Vector3(r.spawn.x, r.spawn.z, 0.8f));
                Shades.Add(new Vector3(r.pos.x, r.pos.z, 2.4f));
            }
            PlaceRock(rocks, "Rock", 31.4f, 23.4f, 2.2f, 1.35f, 1.7f, 70f, 6);
            PlaceRock(rocks, "Rock", 26.5f, 20.9f, 2.3f, 2f, 1.5f, 85f, 0); // hides the arrival from the lookout
            PlaceRock(rocks, "Rock", 26.4f, 18.9f, 1.9f, 1.2f, 1.5f, 20f, 12);
            PlaceRock(rocks, "Rock", -78.8f, 54.2f, 2.1f, 1.4f, 1.6f, 80f, 0);
            PlaceRock(rocks, "Rock", -82f, 49f, 2f, 1.25f, 1.6f, 10f, 6);
        }

        private static void PlaceRock(Transform parent, string name, float x, float z, float w, float h, float d, float yaw, int seed)
        {
            int kind = seed / 6 % 3;
            GameObject rock = Place(Shared("Boulder" + kind, k => Boulder(k, kind)), name, parent, On(x, z, 0f), yaw, new Vector3(w, h, d));
            var col = rock.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.42f, 0f);
            col.size = new Vector3(0.94f, 0.96f, 0.94f);
            Shades.Add(new Vector3(x, z, Mathf.Max(w, d) * 0.75f));
            Taken.Add(new Vector3(x, z, Mathf.Max(w, d) * 0.5f));
        }

        /// <summary>A hedge of boulders and bushes in front of the fence, and a thick wood behind it.</summary>
        private static void PlantRim()
        {
            var rim = new GameObject("Rim").transform;
            rim.SetParent(_room, false);
            int n = 0;
            for (int side = 0; side < 4; side++)
                for (float t = -Map.half; t < Map.half; t += 1.9f)
                {
                    n++;
                    float off = Map.half - 0.9f + V(n, -0.25f, 0.35f);
                    Vector2 p = side == 0 ? new Vector2(t, -off) : side == 1 ? new Vector2(t, off) : side == 2 ? new Vector2(-off, t) : new Vector2(off, t);
                    float y = InWater(p.x, p.y, out _) ? Map.streamBed : 0f, low = side == 0 ? 0.72f : 1f; // the southern one is between camera and cat
                    if (n % 3 != 2) Place(Shared("Boulder" + n % 3, k => Boulder(k, n % 3)), "Hedge", rim, new Vector3(p.x, y, p.y), V(n * 3, 0f, 360f), new Vector3(2.5f, V(n * 5, 1.5f, 2.5f) * low, 2.2f));
                    else Place(Shared("Bush" + n / 3 % 3, k => Bush(k, n / 3 % 3)), "Hedge", rim, new Vector3(p.x, y, p.y), V(n * 3, 0f, 360f), new Vector3(1.9f, 1.9f * low, 1.9f));
                    if (y == 0f) Shades.Add(new Vector3(p.x, p.y, 2f));
                }
            for (float z = -Rim + 22f; z < Rim - 12f; z += 4.7f)
                for (float x = -Rim + 4f; x < Rim - 4f; x += 4.7f)
                {
                    n++;
                    float px = x + V(n * 7, -1.7f, 1.7f), pz = z + V(n * 11, -1.7f, 1.7f);
                    if (Mathf.Max(Mathf.Abs(px), Mathf.Abs(pz)) < Map.half + 2.6f || (pz < 0f && Mathf.Abs(px) < Map.half && pz > -Map.half - 3.5f) || InWater(px, pz, out float shore) || shore < 1.5f) continue;
                    int kind = n % TreeKinds;
                    float s = V(n * 13, 1.25f, 1.7f);
                    Model whole = Shared("Tree" + kind, k => { Trunk(k, kind); Crown(k, kind); });
                    Place(whole, "RimTree", rim, new Vector3(px, 0f, pz), V(n * 17, 0f, 360f), new Vector3(s * 1.1f, s, s * 1.1f));
                    Shades.Add(new Vector3(px, pz, 3.4f * s));
                    if (n % 2 == 0) Place(Shared("Bush" + kind % 3, k => Bush(k, kind % 3)), "RimBush", rim, new Vector3(px + 1.9f, 0f, pz + 1.2f), V(n * 19, 0f, 360f), Vector3.one * V(n * 23, 1f, 1.7f), false);
                }
            PlantOutletHill(rim);
        }

        /// <summary>The hill the pipe comes out of is as overgrown as the wood outside: boulders along the edge, trees behind them.</summary>
        private static void PlantOutletHill(Transform rim)
        {
            TerrainPiece hill = System.Array.Find(Map.pieces, p => p.name == "OutletHill");
            float w = hill.size.x * 0.5f, d = hill.size.y * 0.5f;
            int n = 9000;
            for (int side = 0; side < 3; side++)
                for (float t = -1f; t <= 1f; t += side == 0 ? 0.146f : 0.152f)
                {
                    n++;
                    float off = 1.1f + V(n, -0.2f, 0.5f);
                    Vector2 p = hill.center + (side == 0 ? new Vector2(t * (w - 1f), d - off) : new Vector2((side == 1 ? -1f : 1f) * (w - off), t * (d - 1f)));
                    if (n % 3 != 2) Place(Shared("Boulder" + n % 3, k => Boulder(k, n % 3)), "Hedge", rim, new Vector3(p.x, hill.high - 0.3f, p.y), V(n * 3, 0f, 360f), new Vector3(2.4f, V(n * 5, 1f, 1.7f), 2.1f));
                    else Place(Shared("Bush" + n / 3 % 3, k => Bush(k, n / 3 % 3)), "Hedge", rim, new Vector3(p.x, hill.high, p.y), V(n * 3, 0f, 360f), new Vector3(1.8f, 1.5f, 1.8f));
                }
            for (float z = -d + 1.5f; z < d - 4.5f; z += 4.6f)
                for (float x = -w + 3f; x < w - 2f; x += 4.6f)
                {
                    n++;
                    float px = hill.center.x + x + V(n * 7, -1.1f, 1.1f), pz = hill.center.y + z + V(n * 11, -1.1f, 1.1f), s = V(n * 13, 0.95f, 1.3f);
                    int kind = n % TreeKinds;
                    Place(Shared("Tree" + kind, k => { Trunk(k, kind); Crown(k, kind); }), "RimTree", rim, new Vector3(px, hill.high, pz), V(n * 17, 0f, 360f), new Vector3(s * 1.1f, s, s * 1.1f));
                    Shades.Add(new Vector3(px, pz, 3.4f * s));
                    if (n % 2 == 0) Place(Shared("Bush" + kind % 3, k => Bush(k, kind % 3)), "RimBush", rim, new Vector3(px + 1.6f, hill.high, pz + 1.1f), V(n * 19, 0f, 360f), Vector3.one * V(n * 23, 0.9f, 1.4f), false);
                }
        }

        /// <summary>Low plants one walks through. None is taller than a crouching cat.</summary>
        private static void PlantUndergrowth(List<Vector2> trees)
        {
            var low = new GameObject("Undergrowth").transform;
            low.SetParent(_room, false);
            for (int i = 0; i < trees.Count; i++)
                for (int j = 0; j < 2; j++)
                {
                    int seed = i * 2 + j;
                    float a = V(seed * 3, 0f, Mathf.PI * 2f), r = V(seed * 5, 1.1f, 2.3f), x = trees[i].x + Mathf.Cos(a) * r, z = trees[i].y + Mathf.Sin(a) * r;
                    if (!CalmNow(x, z, 0.6f) || (Map.TrailDistance(x, z) < 1.6f && Map.TrailDistance(x, z, RungCamLayout.CoreTrails) > 2.3f)) continue;
                    if (seed % 5 == 1) Place(Shared("Mushrooms" + seed % 2, k => Mushrooms(k, seed % 2)), "Mushrooms", low, On(x, z, 0f), seed * 71f, Vector3.one, false);
                    else if (seed % 5 == 3) Place(Shared("Bush" + seed % 3, k => Bush(k, seed % 3)), "Bush", low, On(x, z, 0f), seed * 71f, new Vector3(0.95f, 0.8f, 0.95f));
                    else Place(Shared("Ferns" + seed % 3, k => Ferns(k, seed % 3)), "Ferns", low, On(x, z, 0f), seed * 71f, Vector3.one * V(seed, 0.85f, 1.25f), false);
                }
            const int inner = 330;
            for (int i = 0; i < inner + 210; i++) // and in the open between them
            {
                float reach = i < inner ? RungCamLayout.CoreHalf - 4f : Map.half - 4f, x = V(i * 3 + 2000, -reach, reach), z = V(i * 5 + 2000, -reach, reach);
                if (i >= inner && Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) < RungCamLayout.CoreHalf - 4f)
                    if (Mathf.Abs(x) > Mathf.Abs(z)) x += x > 0f ? 26f : -26f; else z += z > 0f ? 26f : -26f;
                if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) > Map.half - 3f || (i >= inner && Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) < RungCamLayout.CoreHalf - 4f)) continue;
                if (Map.Top(x, z) != 0f || InWater(x, z, out float shore) || shore < 1.2f || Map.TrailDistance(x, z) < 2f || !CalmNow(x, z, 0.7f)) continue;
                int kind = i % 3;
                if (i % 4 == 0) Place(Shared("Bush" + kind, k => Bush(k, kind)), "Bush", low, On(x, z, 0f), i * 71f, new Vector3(0.95f, 0.8f, 0.95f));
                else Place(Shared("Ferns" + kind, k => Ferns(k, kind)), "Ferns", low, On(x, z, 0f), i * 71f, Vector3.one * V(i, 0.8f, 1.2f), false);
            }
            for (float x = -Map.half + 1.8f; x < Map.half - 2f; x += 2.6f) // the water's edge
                foreach (bool north in new[] { false, true })
                {
                    int seed = Mathf.RoundToInt(x * 10f) + (north ? 5000 : 3000);
                    Map.Banks(x, out float south, out float upper);
                    float z = north ? upper - V(seed, 0.8f, 1.7f) : south + V(seed, 0.8f, 1.7f), chance = x < -56f ? 0.62f : 0.2f;
                    if (V(seed * 3, 0f, 1f) > chance || Map.Top(x, z) > Map.streamBed + 0.02f || !CalmNow(x, z, 1f)) continue;
                    Place(Shared("Reeds" + (seed & 1), k => Reeds(k, seed & 1)), "Reeds", low, new Vector3(x, 0f, z), seed * 31f, Vector3.one, false);
                }
            for (int i = 0; i < 26; i++)
            {
                float x = V(i * 3 + 900, -95f, -62f), z = V(i * 7 + 900, -56f, -14f);
                if (!InWater(x, z, out float shore) || shore < 2f) continue;
                Place(Shared("LilyPads" + i % 3, k => LilyPads(k, i % 3)), "LilyPads", low, new Vector3(x, Map.streamBed + 0.108f, z), i * 67f, Vector3.one, false);
            }
        }

        private static void PlantGrass()
        {
            int n = 0;
            for (float z = -Map.half + 1f; z < Map.half + 6f; z += 1.35f)
                for (float x = -Map.half - 6f; x < Map.half + 6f; x += 1.35f)
                {
                    n++;
                    float px = x + V(n * 3, -0.6f, 0.6f), pz = z + V(n * 5, -0.6f, 0.6f);
                    float lush = Noise(px, pz, 9f, 5f);
                    if (V(n * 7, 0f, 1f) > Mathf.Lerp(0.22f, 0.95f, Step(0.32f, 0.66f, lush)) || InWater(px, pz, out _) || !CalmNow(px, pz, 0.25f) || Map.TrailDistance(px, pz) < 1.3f) continue;
                    if (Shades.Exists(s => (s.x - px) * (s.x - px) + (s.y - pz) * (s.y - pz) < s.z * s.z * 0.16f)) continue;
                    float y = Map.Top(px, pz);
                    if (y > 0f && (n % 3 != 0 || Mathf.Abs(Map.Top(px + 0.3f, pz) - y) > 0.02f || Mathf.Abs(Map.Top(px, pz + 0.3f) - y) > 0.02f)) continue;
                    Tuft(Put(px, pz, 0f, y), Vector3.zero, n, 0.2f + 0.24f * lush, 0f);
                }
        }

        /// <summary>Nothing solid within reach, no crate, no way out.</summary>
        private static bool Calm(float x, float z, float gap)
        {
            foreach (Vector3 t in Taken)
                if ((t.x - x) * (t.x - x) + (t.y - z) * (t.y - z) < (t.z + gap) * (t.z + gap)) return false;
            return true;
        }

        private static bool CalmNow(float x, float z, float gap)
        {
            foreach (Vector3 t in Late)
                if ((t.x - x) * (t.x - x) + (t.y - z) * (t.y - z) < (t.z + gap) * (t.z + gap)) return false;
            return Calm(x, z, gap);
        }

        /// <summary>Clear of water, slopes, paths, lanes to the extracts, houses, enemy routes and crates.</summary>
        private static bool FreeGround(Vector2 p, bool outer)
        {
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f, x = p.x + Mathf.Cos(a) * 3.5f, z = p.y + Mathf.Sin(a) * 3.5f;
                if (Map.InStream(x, z) || (Map.Top(x, z) != 0f && !RungCamLayout.LateRamp.Contains(new Vector2(x, z)))) return false;
            }
            foreach (MapZoneDef zone in Map.zones.Take(RungCamLayout.CoreZones))
                if (zone.id != "lake" && zone.id != "outlet" && zone.Contains(new Vector3(p.x, 0f, p.y))) return false;
            if (Mathf.Abs(p.x) < 5f || new Vector2(p.x + 82f, p.y - 8f).sqrMagnitude < 170f || new Vector2(p.x + 16f, p.y + 78f).sqrMagnitude < 60f) return false;
            if (Map.TrailDistance(p.x, p.y, outer ? RungCamLayout.PlantedTrails : RungCamLayout.CoreTrails) < 2.3f || !Calm(p.x, p.y, 1.6f)) return false;
            foreach (EnemySpawnDef e in Map.enemySpawns.Take(RungCamLayout.CoreEnemies))
                foreach (Vector3 r in e.route)
                    if (new Vector2(p.x - r.x, p.y - r.z).sqrMagnitude < 9f) return false;
            foreach (Vector3 a in Map.airdropSpots)
                if (new Vector2(p.x - a.x, p.y - a.z).sqrMagnitude < 25f) return false;
            foreach (Vector2 c in Clear)
                if ((p - c).sqrMagnitude < 25f) return false;
            return true;
        }
    }
}
#endif
