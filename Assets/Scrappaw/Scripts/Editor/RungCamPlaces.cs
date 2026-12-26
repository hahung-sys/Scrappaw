#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The seven zones: what stands where, which of it is solid, and the lamps and fires between them.
    public static partial class RungCamBuilder
    {
        private const string ModelPath = "Assets/Scrappaw/Models/RungCam_";
        private static readonly List<Transform> Covers = new List<Transform>();
        private static readonly List<Bounds> Volumes = new List<Bounds>();

        private static void BuildLook()
        {
            Models.Clear();
            Shades.Clear();
            Taken.Clear();
            Late.Clear();
            Covers.Clear();
            Volumes.Clear();
            _ledge = 0;
            foreach (var c in Object.FindObjectsByType<LootCrate>(FindObjectsSortMode.None)) (InOutskirts(c.transform.position) ? Late : Taken).Add(new Vector3(c.transform.position.x, c.transform.position.z, 1.1f));
            foreach (var e in Object.FindObjectsByType<ExtractZone>(FindObjectsSortMode.None)) (InOutskirts(e.transform.position) ? Late : Taken).Add(new Vector3(e.transform.position.x, e.transform.position.z, 3.2f));

            BuildLedges();
            Flush("Ledges");

            NewMeshFile(ModelPath + "Places.asset");
            BuildOutlet();
            BuildForestPaths();
            BuildFord();
            BuildLake();
            BuildHill();
            BuildCamp();
            BuildTower();
            BuildSawmill();
            BuildExits();
            BuildForestFloor();
            BuildLamps();
            Flush("Places");

            NewMeshFile(ModelPath + "Outskirts.asset");
            BuildOutskirts();
            BuildCellar();
            Flush("Outskirts");

            NewMeshFile(ModelPath + "Woods.asset");
            BuildWoods();
            Flush("Woods");
            BuildDriftingAir();
            PaintGround(Shades);

            var see = new GameObject("SeeThrough").AddComponent<SeeThrough>();
            see.covers = Covers.ToArray();
            see.volumes = Volumes.ToArray();
            MakeVeils(see, MatPath);
        }

        private static void Flush(string name)
        {
            foreach (var pair in Cells) pair.Value.Build($"{name}_{pair.Key.x}_{pair.Key.y}", _room, _meshes);
            Cells.Clear();
        }

        // ------------------------------------------------------------------ tools

        /// <summary>A model on the ground. With a size it is also solid, and keeps plants away.</summary>
        private static void Prop(float x, float z, float yaw, System.Action<PropKit> model, Vector3 solid = default, string name = "Prop")
        {
            float y = Map.Top(x, z);
            model(Put(x, z, yaw, y));
            if (solid == default) Taken.Add(new Vector3(x, z, 0.6f));
            else Block(name, x, y, z, yaw, solid);
        }

        private static void Block(string name, float x, float y, float z, float yaw, Vector3 size)
        {
            Solid(new Vector3(x, y + size.y * 0.5f, z), size, name).transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            float along = Mathf.Max(size.x, size.z), thin = Mathf.Min(size.x, size.z);
            Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * (size.x > size.z ? Vector3.right : Vector3.forward);
            for (float t = -along * 0.5f + thin * 0.5f; t <= along * 0.5f; t += Mathf.Max(0.6f, thin)) Taken.Add(new Vector3(x + dir.x * t, z + dir.z * t, thin * 0.6f));

            Quaternion back = Quaternion.Euler(0f, -yaw, 0f);
            foreach (EnemySpawnDef e in Map.enemySpawns)
                foreach (Vector3 r in e.route)
                {
                    Vector3 d = back * new Vector3(r.x - x, 0f, r.z - z);
                    if (Mathf.Abs(d.x) < size.x * 0.5f + 0.7f && Mathf.Abs(d.z) < size.z * 0.5f + 0.7f) Debug.LogWarning($"[SCRAPPAW] {name} at {x}, {z} stands on a patrol point");
                }
        }

        /// <summary>A model of its own that turns into a veil when the cat is behind or under it. The volume is relative to the model.</summary>
        private static void Building(string name, float x, float z, System.Action<PropKit> model, params Bounds[] volumes)
        {
            var k = new PropKit();
            model(k);
            GameObject go = k.Build(name, _room, _meshes);
            var at = new Vector3(x, Map.Top(x, z), z);
            go.transform.position = at;
            foreach (Bounds b in volumes) Veil(go.transform, new Bounds(b.center + at, b.size));
        }

        private static Bounds Span(float x0, float x1, float y0, float y1, float z0, float z1)
            => new Bounds(new Vector3(x0 + x1, y0 + y1, z0 + z1) * 0.5f, new Vector3(x1 - x0, y1 - y0, z1 - z0));

        private static void Veil(Transform what, Bounds volume)
        {
            Covers.Add(what);
            Volumes.Add(volume);
        }

        /// <summary>See-through twins of all materials that covers use. As assets, so that builds contain their shader variants.</summary>
        internal static void MakeVeils(SeeThrough see, string folder)
        {
            var solid = new List<Material>();
            foreach (Transform t in see.covers)
                foreach (MeshRenderer r in t.GetComponentsInChildren<MeshRenderer>())
                    foreach (Material m in r.sharedMaterials)
                        if (m.renderQueue < (int)RenderQueue.Transparent && !solid.Contains(m)) solid.Add(m);
            MatDir = folder;
            see.solid = solid.ToArray();
            see.veil = solid.ConvertAll(m =>
            {
                string from = System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(AssetDatabase.GetAssetPath(m)));
                Material v = Get($"Veil_{from}_{m.name}", m.shader.name);
                v.CopyPropertiesFromMaterial(m);
                Transparent(v, BlendMode.SrcAlpha, BlendMode.OneMinusSrcAlpha);
                v.SetFloat("_ZWrite", 1f); // only the front of the crown shows, not every leaf behind it
                return v;
            }).ToArray();
        }

        /// <summary>Lamp that night and rain make stronger: the ambience looks for this name.</summary>
        private static Light Lantern(Vector3 pos, float intensity = 17f, float range = 18.5f, bool flame = false)
        {
            Light l = PointLight("Lantern", pos, flame ? Palette.PropAwningWarm : Palette.LanternAmber, intensity, range);
            if (flame) l.gameObject.AddComponent<LightFlicker>().flame = true;
            return l;
        }

        private static void Fire(float x, float z, float height, float intensity)
        {
            float y = Map.Top(x, z);
            Lantern(new Vector3(x, y + height + 0.9f, z - 0.2f), intensity, 16f, true);
            ParticleSystem fire = Particles("Flames", new Vector3(x, y + height, z), new Vector3(0.42f, 0.02f, 0.42f), 22f, 0.65f, 1.1f, new Vector2(0.16f, 0.34f), Palette.LanternAmber, 1f, 0.3f);
            fire.GetComponent<ParticleSystemRenderer>().sharedMaterial = Additive("Flame_Sprite", "SoftDot.png", Color.Lerp(Palette.PropAwningWarm, Palette.LanternAmber, 0.4f));
            Particles("Smoke", new Vector3(x, y + height + 0.7f, z), new Vector3(0.3f, 0.02f, 0.3f), 4f, 3.4f, 0.8f, new Vector2(0.4f, 0.8f), Fade(Palette.SmokeGray, 0.12f), 3f, 0.3f);
        }

        // ------------------------------------------------------------------ 1. outlet

        private static void BuildOutlet()
        {
            Block("Outlet_Pipe", 0f, 0f, -93f, 0f, new Vector3(9f, 3.2f, 8f));
            Building("OutletPipe", 0f, -93f, OutletPipe, Span(-4.6f, 4.6f, 0f, 3.8f, -4f, 4.9f));
            Particles("OutletSteam", new Vector3(0f, 1.2f, -88.2f), new Vector3(1.6f, 0.02f, 0.6f), 5f, 3.4f, 0.5f, new Vector2(0.6f, 1.1f), Fade(Palette.SmokeGray, 0.1f), 3f);
            GroundDecal(_wetPatch, 0.3f, -86.9f, 3.4f, 2.8f, 20f, 0.016f);

            Building("RangerHut", -16f, -78f, RangerHut, Span(-4.2f, 4.2f, 0f, 3.6f, 0.95f, 3.9f));
            HutWalls("Ranger", -16f, -78f, 8f, 6f);
            Prop(9f, -72f, 0f, JerseyBarrier, new Vector3(3.4f, 1f, 0.8f), "Outlet_Barrier");
            Prop(4.6f, -79f, 0f, k => WarnSign(k, 1), new Vector3(0.3f, 1.9f, 0.3f));
            Prop(-3.6f, -64.5f, 0f, k => WarnSign(k, 0), new Vector3(0.3f, 1.9f, 0.3f));
            Prop(-24f, -71f, 0f, OldWell, new Vector3(1.8f, 1.1f, 1.8f), "Well");
            Prop(-10.6f, -80.4f, 24f, CatBox);
            Prop(-13.2f, -83.6f, 12f, LogBench, new Vector3(1.8f, 0.45f, 0.5f));
            Prop(0f, -80.4f, 0f, k => DuckPlanks(k, 4.4f));
            foreach (var (x, z, mat) in new[] { (6.2f, -90.8f, _rust), (7.1f, -91.5f, _teal), (-6.4f, -91f, _rustPaint) })
                Prop(x, z, x * 50f, k => Drum(k, Vector3.zero, mat), new Vector3(0.76f, 1f, 0.76f), "Drum");
            Prop(-22.4f, -80f, 80f, PlankPile, new Vector3(3f, 0.9f, 1.2f), "Planks");
            foreach (var (x, z) in new[] { (-7.5f, -84f), (12f, -66.5f), (22f, -81f) }) Prop(x, z, x * 13f, Stump, new Vector3(0.7f, 0.42f, 0.7f), "Stump");
        }

        /// <summary>Where the cat comes out: a concrete pipe under a hump of earth. The camera sees it from behind and above.</summary>
        private static void OutletPipe(PropKit k)
        {
            k.Hollow(_wall, new Vector3(0f, 1.5f, -2.6f), new Vector3(0f, 1.5f, 4.35f), 1.62f, 1.36f, 26);
            k.Cyl(_void, new Vector3(0f, 1.5f, 1.2f), new Vector3(0f, 1.5f, 1.3f), 1.38f, -1f, 26, 0f);
            foreach (float z in new[] { 4.3f, 1.8f }) k.Ring(_wall, new Vector3(0f, 1.5f, z), Vector3.forward, 1.62f, 0.12f, 26);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_wall, new Vector3(s * 3.1f, 1.45f, 3.6f), new Vector3(2.8f, 2.9f, 0.6f), 0.08f);
                k.Box(_wall, new Vector3(s * 3.1f, 2.95f, 3.6f), new Vector3(2.95f, 0.18f, 0.78f), 0.04f);
                k.Picture(_rustStain, new Vector3(s * 2.6f, 1.7f, 3.29f), 1.2f, 1.8f);
                k.Lump(_dirt, new Vector3(s * 2.9f, 1.1f, 0.2f), new Vector3(4.6f, 4.1f, 7.6f), s + 3f, 0.07f, 16);
            }
            k.Lump(_dirt, new Vector3(0f, 1.5f, -2.2f), new Vector3(7.2f, 3.6f, 4.2f), 6f, 0.08f, 16);
            k.Lump(_leafDeep, new Vector3(-2.9f, 2.95f, -0.6f), new Vector3(3.2f, 0.7f, 4.4f), 7f, 0.12f, 12);
            k.Lump(_leafDeep, new Vector3(2.9f, 2.95f, 0.1f), new Vector3(3f, 0.66f, 4.8f), 8f, 0.12f, 12);
            k.Lump(_leafDeep, new Vector3(0.4f, 3.12f, -2.4f), new Vector3(3.6f, 0.6f, 2.4f), 9f, 0.12f, 12);
            k.Box(_hazard, new Vector3(0f, 3.17f, 3.1f), new Vector3(1.5f, 0.05f, 0.3f), 0.01f);
            k.Picture(_stencilPaw, new Vector3(0f, 3.135f, 2.35f), 0.95f, 0.95f, Quaternion.Euler(90f, 0f, 0f));
            for (int i = 0; i < 40; i++)
            {
                float x = V(i * 3 + 40, -3.7f, 3.7f), z = V(i * 5 + 40, -3.6f, 2.6f);
                if (Mathf.Abs(x) > 1.3f || z < -1.8f) Tuft(k, new Vector3(x, 3.0f + V(i, -0.08f, 0.1f) - Mathf.Max(0f, Mathf.Abs(x) - 3f) * 0.6f, z), i + 60, 0.34f, 0f);
            }
        }

        /// <summary>Walls without the southern one, so the camera sees inside.</summary>
        private static void HutWalls(string name, float x, float z, float w, float d)
        {
            float y = Map.Top(x, z);
            Block(name + "_Back", x, y, z + d * 0.5f, 0f, new Vector3(w, 2.6f, 0.4f));
            Block(name + "_Left", x - w * 0.5f, y, z, 0f, new Vector3(0.4f, 2.6f, d));
            Block(name + "_Right", x + w * 0.5f, y, z + d * 0.25f, 0f, new Vector3(0.4f, 2.6f, d * 0.5f));
            for (float i = -w * 0.5f; i <= w * 0.5f; i += 1.5f)
                for (float j = -d * 0.5f; j <= d * 0.5f; j += 1.5f) Taken.Add(new Vector3(x + i, z + j, 0.9f)); // no grass on the floor
        }

        // ------------------------------------------------------------------ 2. old forest

        private static void BuildForestPaths()
        {
            DressBridges();
            foreach (var (x, z, yaw) in new[] { (-10f, -46f, 20f), (22f, -54f, 70f), (-46f, -14f, -25f), (50f, 0f, 35f), (44f, 31f, 80f), (-18f, 38f, 15f), (-80f, 30f, -40f), (82f, -8f, 60f), (24f, -78f, -15f), (-72f, -78f, 30f), (12f, 42f, -20f), (84f, 26f, 10f), (-88f, 70f, 50f),
                         (-112f, 24f, 70f), (-104f, 72f, 15f), (-44f, 116f, -10f), (24f, 115f, 20f), (102f, 24f, 85f), (117f, -30f, 60f), (62f, -114f, 5f), (-26f, -112f, -30f), (-64f, -96f, 40f), (56f, -34f, 75f) })
                Prop(x, z, yaw, FallenTree, new Vector3(5f, 0.8f, 0.8f), "FallenTree");
            foreach (var (x, z) in new[] { (-20f, -62f), (28f, -66f), (-60f, -72f), (14f, -14f), (-42f, 8f), (70f, -44f), (28f, 52f), (-36f, 80f), (76f, 66f), (-98f, 20f), (-10f, 116f), (102f, 54f), (118f, -62f), (32f, -112f), (-92f, -96f), (60f, -44f) }) Prop(x, z, x * 13f, Stump, new Vector3(0.7f, 0.42f, 0.7f), "Stump");
            Prop(-8.6f, -57f, 0f, Shrine, new Vector3(0.6f, 1.6f, 0.6f), "Shrine");
            Prop(-31.2f, -34f, 0f, k => WarnSign(k, 0), new Vector3(0.3f, 1.9f, 0.3f));
            Prop(27.4f, -37.4f, 0f, k => WarnSign(k, 2), new Vector3(0.3f, 1.9f, 0.3f));
            Prop(4.4f, -41f, 0f, k => WarnSign(k, 0), new Vector3(0.3f, 1.9f, 0.3f));
            Prop(-39f, 20f, 0f, k => WarnSign(k, 1), new Vector3(0.3f, 1.9f, 0.3f));
            Prop(35.4f, 35f, 0f, k => WarnSign(k, 2), new Vector3(0.3f, 1.9f, 0.3f));
            Prop(-6f, -20f, 40f, CatBox);

            // The old national road breaks up on its way to the checkpoint
            for (int i = 0; i < 24; i++)
            {
                float t = i / 23f, x = Mathf.Lerp(54f, 97.5f, t), z = (t < 0.46f ? Mathf.Lerp(-66f, -70f, t / 0.46f) : Mathf.Lerp(-70f, -73f, (t - 0.46f) / 0.54f)) + V(i, -1.3f, 1.3f);
                if ((new Vector2(x, z) - F2).sqrMagnitude < 9f) continue;
                Put(x, z).Box(i % 3 == 0 ? _patch : _asphalt, new Vector3(0f, -0.02f, 0f), new Vector3(V(i * 3, 1.5f, 2.6f), 0.1f, V(i * 5, 1.6f, 3f)), 0.03f, Quaternion.Euler(V(i * 7, -1.5f, 1.5f), V(i * 9, -35f, 35f), V(i * 11, -1.5f, 1.5f)));
                Taken.Add(new Vector3(x, z, 0.9f));
            }
            Prop(66f, -75.5f, 100f, k => Car(k, _rustPaint, true), new Vector3(2.3f, 1.5f, 4.8f), "Wreck");
            Prop(82.6f, -77f, 8f, JerseyBarrier, new Vector3(3.4f, 1f, 0.8f), "Barrier");
            Prop(93.4f, -66.6f, -30f, JerseyBarrier, new Vector3(3.4f, 1f, 0.8f), "Barrier");
            Prop(79.4f, -65.4f, 0f, k => WarnSign(k, 2), new Vector3(0.3f, 1.9f, 0.3f));

            // Rain stands in the ruts, leaves drift in the stream
            int n = 0;
            foreach (Vector2[] trail in Map.trails)
                for (int i = 1; i < trail.Length; i++)
                {
                    Vector2 p = Vector2.Lerp(trail[i - 1], trail[i], V(++n * 3, 0.25f, 0.75f));
                    if (Map.Top(p.x, p.y) != 0f || Map.InStream(p.x, p.y) || !Calm(p.x, p.y, 0.8f)) continue;
                    float s = V(n * 5, 1.1f, 2.3f);
                    GroundDecal(_wetPatch, p.x + V(n, -0.5f, 0.5f), p.y, s, s * 0.8f, n * 53f, 0.016f);
                }
            for (float x = -92f; x < 122f; x += 6.5f)
            {
                n++;
                Map.Banks(x, out float south, out float north);
                float z = Mathf.Lerp(south, north, V(n * 7, 0.25f, 0.75f));
                if (Map.Top(x, z) < Map.streamBed + 0.02f) GroundDecal(_leaves, x, z, 2.4f, 2.4f, n * 61f, Map.streamBed + 0.112f);
                float side = Mathf.Lerp(south, north, n % 2 == 0 ? 0.14f : 0.86f);
                if (Map.Top(x + 2f, side) < Map.streamBed + 0.02f)
                    for (int i = 0; i < 3; i++) Put(x + 2f + i * 0.55f, side + V(n + i, -0.4f, 0.4f), 0f, Map.streamBed).Lump(_rock, new Vector3(0f, 0.06f, 0f), new Vector3(0.6f, 0.34f, 0.5f) * V(n * 3 + i, 0.6f, 1.2f), n + i, 0.18f, 7);
            }
        }

        private static void Bridge(PropKit k, float seed)
        {
            int s0 = Mathf.RoundToInt(Mathf.Abs(seed));
            for (int s = -1; s <= 1; s += 2) k.Cyl(_bark, new Vector3(s * 1.15f, -0.26f, -4.7f), new Vector3(s * 1.15f, -0.26f, 4.7f), 0.2f, 0.18f, 10, 0.02f);
            for (int i = 0; i < 24; i++)
            {
                float z = -4.42f + i * 0.384f;
                Material m = (i + s0) % 5 == 0 ? _woodLight : (i + s0) % 3 == 0 ? _woodFloor : _woodDark;
                k.Box(m, new Vector3(V(i + s0, -0.06f, 0.06f), -0.035f + V(i * 3 + s0, -0.012f, 0.012f), z), new Vector3(3.5f + V(i * 5 + s0, -0.12f, 0.1f), 0.08f, 0.35f), 0.018f, Quaternion.Euler(0f, V(i * 7 + s0, -1.6f, 1.6f), 0f));
            }
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_bark, new Vector3(s * 1.68f, 0.07f, -4.3f), new Vector3(s * 1.68f, 0.07f, 4.3f), 0.08f, 0.07f, 8, 0.01f);
                foreach (float z in new[] { -4.35f, 0f, 4.35f })
                {
                    k.Cyl(_woodDark, new Vector3(s * 1.88f, -1.2f, z), new Vector3(s * 1.88f, z == 0f ? 0.2f : 0.85f, z), 0.12f, 0.1f, 8, 0.02f);
                    k.Ring(_sack, new Vector3(s * 1.88f, -0.02f, z), Vector3.up, 0.13f, 0.025f, 10);
                }
            }
            k.Box(_amber, new Vector3(1.88f, 0.72f, -4.48f), new Vector3(0.34f, 0.34f, 0.05f), 0.015f, Quaternion.Euler(20f, 0f, 0f));
            k.Picture(_stencilPaw, new Vector3(1.88f, 0.73f, -4.512f), 0.27f, 0.27f, Quaternion.Euler(20f, 0f, 0f));
        }

        // ------------------------------------------------------------------ 3. lake

        private static void BuildLake()
        {
            Building("LakeHouse", -84f, 12f, LakeHouse, Span(-4.7f, 4.7f, 0f, 3.7f, 1.05f, 4.5f));
            HutWalls("LakeHouse", -84f, 12f, 9f, 7f);
            Prop(-72f, 0f, 0f, k => RowBoat(k, _teal), new Vector3(2f, 0.8f, 5f), "Pier_Boat"); // pulled ashore
            Vector2 pier = RungCamLayout.Pier;
            Pier(Put(pier.x, pier.y, 0f, 0.05f), 9f);
            RowBoat(Put(pier.x + 2.7f, pier.y - 1.6f, 14f, Map.streamBed + 0.05f), _red);
            Block("Boat", pier.x + 2.7f, Map.streamBed, pier.y - 1.6f, 14f, new Vector3(1.9f, 0.85f, 4.8f));
            Prop(-76.4f, 13f, 90f, FishRack, new Vector3(2.6f, 1.5f, 0.5f), "FishRack");
            Prop(-90.6f, 6f, 0f, FishRack, new Vector3(2.6f, 1.5f, 0.5f), "FishRack");
            for (int i = 0; i < 4; i++) { int kind = i; Prop(new[] { -76.4f, -75.5f, -79.2f, -87.4f }[i], new[] { -5.6f, -5.2f, 3.4f, 5.6f }[i], i * 40f, k => FishBasket(k, kind)); }
            Prop(-81.4f, 6.6f, -20f, CatBox);
            Prop(-83.4f, 3.6f, 0f, k => WarnSign(k, 2), new Vector3(0.3f, 1.9f, 0.3f));
            BulbString(new Vector3(-79.4f, 2.7f, 12.2f), new Vector3(-77.4f, 2.32f, 7f), 6);
            BulbString(new Vector3(-88.5f, 2.7f, 8.6f), new Vector3(-79.5f, 2.7f, 11.9f), 9);
            PropKit lanterns = Put(-84f, 12f);
            foreach (float x in new[] { -2.6f, 2.6f }) PaperLantern(lanterns, new Vector3(x, 2.15f, 0.2f), 0.2f);
            Fire(-87.05f, 14.35f, 0.55f, 9f); // the stove
        }

        // ------------------------------------------------------------------ 4. hill

        private static void BuildHill()
        {
            Transform stones = new GameObject("HillRocks").transform;
            stones.SetParent(_map, false);
            PlaceRock(stones, "Hill_RockW", -10f, 20f, 3f, 1.15f, 2f, 0f, 0);
            PlaceRock(stones, "Hill_RockE", 17f, 8f, 2.4f, 1.15f, 3f, 0f, 6);
            Lookout(Put(10f, 20f, 0f, RungCamLayout.HillTop));
            for (float x = 7.6f; x < 12.6f; x += 0.8f)
                for (float z = 17.6f; z < 22.6f; z += 0.8f) Taken.Add(new Vector3(x, z, 0.8f));
            Prop(6.4f, 9.4f, 0f, WatchFire, new Vector3(0.8f, 0.95f, 0.8f), "WatchFire");
            Fire(6.4f, 9.4f, 0.95f, 12f);
            Prop(8.6f, 10.4f, -30f, LogBench, new Vector3(1.8f, 0.45f, 0.5f));
            Prop(-6f, 24.5f, 10f, SupplyPile, new Vector3(2.2f, 1.2f, 1.6f), "Supplies");
            Prop(-3.8f, 1.6f, 0f, k => WarnSign(k, 1), new Vector3(0.3f, 1.9f, 0.3f));
            JumpSpot(4f, 27.6f, 0f);
            JumpSpot(21.6f, 14f, 90f);
            JumpSpot(-17.6f, 7f, -90f);
        }

        /// <summary>Four posts with boards all round: nobody can crawl below and get lost. Origin on the hill, deck at 1.8.</summary>
        private static void Lookout(PropKit k)
        {
            const float top = RungCamLayout.LookoutDeck - RungCamLayout.HillTop, half = 2.75f;
            for (int a = -1; a <= 1; a += 2)
                for (int b = -1; b <= 1; b += 2)
                {
                    k.Cyl(_bark, new Vector3(a * (half - 0.1f), -0.1f, b * (half - 0.1f)), new Vector3(a * (half - 0.1f), top + 0.95f, b * (half - 0.1f)), 0.17f, 0.14f, 10, 0.03f);
                    k.Lump(_rock, new Vector3(a * half, 0.08f, b * half), new Vector3(0.8f, 0.4f, 0.8f), a + b * 3 + 9, 0.16f, 8);
                }
            for (int side = 0; side < 4; side++)
            {
                Quaternion q = Quaternion.Euler(0f, side * 90f, 0f);
                for (int i = 0; i < 14; i++)
                {
                    float x = -half + 0.32f + i * (half * 2f - 0.64f) / 13f, h = top - 0.12f + V(side * 20 + i, -0.05f, 0.02f);
                    k.Box((i + side) % 4 == 0 ? _woodLight : (i * 3 + side) % 7 == 0 ? _rustPaint : _woodDark, q * new Vector3(x, h * 0.5f, -half + 0.05f), new Vector3(0.36f, h, 0.07f), 0.015f, q * Quaternion.Euler(0f, 0f, V(side * 30 + i, -1.2f, 1.2f)));
                }
                k.Box(_woodDark, q * new Vector3(0f, 0.55f, -half - 0.02f), new Vector3(half * 2f - 0.2f, 0.14f, 0.08f), 0.02f, q);
                k.Cyl(_woodDark, q * new Vector3(-half + 0.3f, 0.3f, -half - 0.05f), q * new Vector3(half - 0.3f, top - 0.3f, -half - 0.05f), 0.05f, -1f, 7, 0.01f);
                if (side != 1) k.Cyl(_sack, q * new Vector3(-half + 0.1f, top + 0.78f, -half + 0.1f), q * new Vector3(half - 0.1f, top + 0.78f, -half + 0.1f), 0.028f, -1f, 6, 0f); // the stairs come from the west
            }
            for (int i = 0; i < 14; i++)
                k.Box(i % 5 == 1 ? _woodLight : i % 3 == 0 ? _woodDark : _woodFloor, new Vector3(0f, top - 0.04f + V(i, -0.008f, 0.004f), -half + 0.2f + i * 0.393f), new Vector3(half * 2f + V(i * 3, -0.05f, 0.16f), 0.08f, 0.37f), 0.015f);
            k.Picture(_stencilPaw, new Vector3(0.4f, top + 0.012f, -1.2f), 1.1f, 1.1f, Quaternion.Euler(90f, 20f, 0f));
            k.Box(_fabricSage, new Vector3(1.75f, top + 0.05f, 1.6f), new Vector3(1.2f, 0.1f, 1.7f), 0.04f, Quaternion.Euler(0f, 8f, 0f)); // the scout's bed
            k.Cyl(_woodDark, new Vector3(half - 0.1f, top, half - 0.1f), new Vector3(half - 0.1f, top + 2.7f, half - 0.1f), 0.05f, 0.035f, 7, 0.01f);
            k.Box(_red, new Vector3(half - 0.62f, top + 2.35f, half - 0.1f), new Vector3(1f, 0.6f, 0.03f), 0.01f, Quaternion.Euler(0f, 12f, 0f));

            // Stairs up from the west
            TerrainPiece stairs = System.Array.Find(Map.pieces, p => p.name == "Lookout_Stairs");
            const int steps = 8;
            float x0 = stairs.center.x - 10f - stairs.size.y * 0.5f, run = stairs.size.y / steps;
            for (int i = 0; i < steps; i++) k.Box(i % 3 == 0 ? _woodLight : _woodDark, new Vector3(x0 + (i + 0.5f) * run, (i + 0.72f) * top / steps - 0.05f, 0f), new Vector3(run + 0.06f, 0.08f, stairs.size.x), 0.015f);
            for (int s = -1; s <= 1; s += 2)
            {
                float z = s * stairs.size.x * 0.5f;
                k.Cyl(_woodDark, new Vector3(x0, 0.02f, z), new Vector3(x0 + stairs.size.y, top - 0.06f, z), 0.09f, -1f, 8, 0.02f);
                for (int i = 0; i < 9; i++)
                {
                    float x = (i + 0.5f) * stairs.size.y / 9f, h = Mathf.Max(0.05f, x / stairs.size.y * top - 0.1f);
                    k.Box(i % 4 == 1 ? _woodLight : _woodDark, new Vector3(x0 + x, h * 0.5f, z), new Vector3(0.38f, h, 0.05f), 0.01f);
                }
            }
        }

        // ------------------------------------------------------------------ 5. camp

        private static void BuildCamp()
        {
            Prop(-67f, 57f, 0f, k => Tent(k, 5f, 4f, _fabricSage), new Vector3(5f, 2f, 4f), "Camp_TentA");
            Prop(-54f, 58f, 0f, k => Tent(k, 4f, 4f, _olive), new Vector3(4f, 2f, 4f), "Camp_TentB");
            Prop(-38f, 42f, 0f, Pickup, new Vector3(2.4f, 1.8f, 5.2f), "Camp_Pickup");
            Prop(-60f, 43f, 0f, k => LogStack(k, 5f, 0.9f, 1f), new Vector3(5f, 1f, 0.9f), "Camp_Logs");
            Prop(-61f, 50.6f, 0f, CampFire, new Vector3(1.3f, 0.4f, 1.3f), "CampFire");
            Fire(-61f, 50.6f, 0.3f, 19f);
            Prop(-63.4f, 50.4f, 84f, LogBench, new Vector3(1.8f, 0.45f, 0.5f));
            Prop(-60.6f, 53.2f, 4f, LogBench, new Vector3(1.8f, 0.45f, 0.5f));
            Prop(-58.4f, 50.6f, 100f, LogBench, new Vector3(1.8f, 0.45f, 0.5f));
            foreach (var (x, z, yaw, length) in new[] { (-69.6f, 38.7f, 0f, 9f), (-50.6f, 38.7f, 0f, 9f), (-74.3f, 50f, 90f, 13f), (-61f, 61.4f, 0f, 9f), (-45.7f, 58.4f, 90f, 5.5f) })
                Prop(x, z, yaw, k => Palisade(k, length), new Vector3(length, 1.5f, 0.35f), "Palisade");
            Prop(-64.4f, 40.6f, 0f, WatchFire, new Vector3(0.8f, 0.95f, 0.8f), "WatchFire");
            Fire(-64.4f, 40.6f, 0.95f, 10f);
            Prop(-72f, 45f, 20f, SupplyPile, new Vector3(2.2f, 1.2f, 1.6f), "Supplies");
            Prop(-48.4f, 41.4f, -14f, SupplyPile, new Vector3(2.2f, 1.2f, 1.6f), "Supplies");
            Prop(-70.4f, 41.6f, 0f, k => WashingLine(k, 4.4f));
            Prop(-47.4f, 45.4f, 0f, CableReel, new Vector3(1.5f, 0.8f, 1.5f), "Reel");
            Prop(-55.6f, 34.4f, 0f, k => WarnSign(k, 1), new Vector3(0.3f, 1.9f, 0.3f));
            BulbString(new Vector3(-64.6f, 2.7f, 55.2f), new Vector3(-56f, 2.8f, 56.2f), 10);
            JumpSpot(-74.6f, 58.9f, -90f);
        }

        // ------------------------------------------------------------------ 6. tower

        private static void BuildTower()
        {
            Building("TowerMast", 58f, 52f, TowerMast, Span(-1.7f, 1.7f, 2.4f, 10.8f, -1.6f, 1.6f));
            float y = Map.Top(58f, 52f);
            foreach (Vector2 leg in new[] { new Vector2(-2f, -2f), new Vector2(2f, -2f), new Vector2(-2f, 2f), new Vector2(2f, 2f) })
                Block("Tower_Leg", 58f + leg.x, y, 52f + leg.y, 0f, new Vector3(0.35f, 9f, 0.35f));
            Light beacon = PointLight("TowerBeacon", new Vector3(58f, y + 10.4f, 51.6f), Palette.DangerCoral, 30f, 22f);
            beacon.gameObject.AddComponent<LightFlicker>().calmSeconds = new Vector2(1f, 1.3f);
            Object.FindFirstObjectByType<SignalTower>().beacon = beacon;
            Prop(52f, 51.5f, 0f, SignalDesk, new Vector3(1.9f, 1.4f, 1f), "Tower_Desk");
            Prop(63.4f, 56.2f, 0f, Dish, new Vector3(0.7f, 1.2f, 0.7f), "Dish");
            Prop(65f, 41f, 0f, Cabinet, new Vector3(2f, 1.8f, 1.2f), "Tower_Cabinet");
            Prop(66f, 56f, -12f, FallenDish, new Vector3(2.3f, 1.2f, 1.6f), "Dish");
            Prop(67.4f, 45.4f, 0f, CableReel, new Vector3(1.5f, 0.8f, 1.5f), "Reel");
            Prop(50.6f, 57f, 30f, CableReel, new Vector3(1.5f, 0.8f, 1.5f), "Reel");
            Prop(49.6f, 39.8f, 6f, JerseyBarrier, new Vector3(3.4f, 1f, 0.8f), "Barrier");
            Prop(53.4f, 34f, 0f, k => WarnSign(k, 1), new Vector3(0.3f, 1.9f, 0.3f));
            for (int i = 0; i < 3; i++) // cables from mast to generator and cabinet
                Wire(new Vector3(56.4f, y + 2.6f, 51.4f), new Vector3(53.2f + i * 0.2f, y + 1.1f, 53f), 0.5f + i * 0.12f);
            Wire(new Vector3(59.8f, y + 2.6f, 50.2f), new Vector3(64.6f, y + 1.8f, 41.4f), 0.8f);
            JumpSpot(68.6f, 50.6f, 90f);
            JumpSpot(60f, 57.6f, 0f);
        }

        // ------------------------------------------------------------------ 7. sawmill

        private static void BuildSawmill()
        {
            float y = RungCamLayout.SawmillFloor;
            Building("MillRoof", -4f, 78f, k =>
            {
                MillRoof(k, 46f, 8.4f, 2f, -4f);
                BrickWall(k, new Vector3(0f, 0f, 8f), 0f, 46f, true);
            }, Span(-23f, 23f, 0f, 5f, 2.3f, 9f));
            Block("Mill_North", -4f, y, 86f, 0f, new Vector3(46f, 3f, 0.8f));
            void Wall(string name, float x, float z, float length)
            {
                BrickWall(Put(x, z, 0f, y), Vector3.zero, 90f, length, false);
                Block(name, x, y, z, 0f, new Vector3(0.8f, 3f, length));
            }
            Wall("Mill_West", -27.6f, 78f, 17f);
            Wall("Mill_East", 19.6f, 82f, 9f);
            Wall("Mill_VaultWall", -16f, 80f, 12f);
            DressVault();
            Prop(12.4f, 84.7f, 0f, HunterTrophies, new Vector3(3f, 1.2f, 1.1f), "Trophies");
            Prop(-14f, 66f, 0f, k => LogStack(k, 7f, 2f, 1.2f), new Vector3(7f, 1.2f, 2f), "Mill_LogsA");
            Prop(8f, 71f, 90f, k => LogStack(k, 6f, 2f, 1.2f), new Vector3(6f, 1.2f, 2f), "Mill_LogsB");
            Prop(15.6f, 66f, -12f, k => LogStack(k, 6f, 2f, 1.2f), new Vector3(6f, 1.2f, 2f), "Mill_LogsC");
            Prop(-2f, 78f, 0f, SawTable, new Vector3(4f, 1.1f, 1.8f), "Mill_Saw");
            Prop(2.6f, 81.6f, 20f, k => SawdustHeap(k, 1.3f));
            Prop(6.4f, 84.6f, 0f, PlankPile, new Vector3(3f, 0.9f, 1.2f), "Planks");
            Prop(-24.4f, 66.4f, 90f, PlankPile, new Vector3(3f, 0.9f, 1.2f), "Planks");
            Prop(-8.4f, 85.2f, 0f, MillShelf, new Vector3(2.4f, 1.9f, 0.6f), "Shelf");
            Prop(17.4f, 85.2f, 0f, MillShelf, new Vector3(2.4f, 1.9f, 0.6f), "Shelf");
            Prop(-9.6f, 81.6f, 0f, ChainHoist);
            foreach (float x in new[] { -12.6f, -6.6f }) Block("Hoist", x, y, 81.6f, 0f, new Vector3(0.4f, 2.8f, 1.2f));
            foreach (float x in new[] { -4f, 10.9f, 18.4f }) Prop(x, 74.3f, 0f, MillPost, new Vector3(0.32f, 3.4f, 0.32f), "Post");
            Prop(-24f, 71.6f, 0f, CableReel, new Vector3(1.5f, 0.8f, 1.5f), "Reel");
            Prop(4.4f, 63f, 10f, k => WarnSign(k, 1), new Vector3(0.3f, 1.9f, 0.3f));
            Prop(-19.4f, 84.6f, 30f, CatBox);
            GroundDecal(_wetPatch, 13f, 70.4f, 2.6f, 2.2f, 40f, y + 0.016f);
            GroundDecal(_wetPatch, -20.4f, 68.8f, 2.2f, 1.8f, 130f, y + 0.016f);
            GroundDecal(_leaves, -12f, 73f, 3f, 3f, 70f, y + 0.014f);
            BulbString(new Vector3(-15.6f, y + 3f, 74.3f), new Vector3(-4f, y + 3.2f, 74.2f), 12);
            BulbString(new Vector3(-4f, y + 3.2f, 74.2f), new Vector3(10.9f, y + 3.2f, 74.2f), 15);
            JumpSpot(-28.6f, 69.6f, -90f);
            JumpSpot(8f, 61.4f, 180f);
        }

        /// <summary>Brick wall three metres high, worn at the top. <paramref name="yaw"/> 0 runs from west to east.</summary>
        private static void BrickWall(PropKit k, Vector3 at, float yaw, float length, bool windows)
        {
            Quaternion q = Quaternion.Euler(0f, yaw, 0f);
            Vector3 P(float x, float y, float z) => at + q * new Vector3(x, y, z);
            int parts = Mathf.RoundToInt(length / 3.2f);
            float w = length / parts;
            k.Box(_wall, P(0f, 0.16f, 0f), new Vector3(length, 0.36f, 0.84f), 0.03f, q);
            for (int i = 0; i < parts; i++)
            {
                float x = -length * 0.5f + (i + 0.5f) * w, h = 2.72f + V(i * 3 + (int)length, -0.2f, 0.14f);
                k.Box(_brick, P(x, h * 0.5f + 0.1f, 0f), new Vector3(w + 0.01f, h, 0.66f), 0.03f, q);
                k.Box(_wall, P(x, h + 0.14f, 0f), new Vector3(w - 0.04f, 0.12f, 0.78f), 0.03f, q * Quaternion.Euler(0f, V(i, -1f, 1f), 0f));
                k.Box(_wall, P(x - w * 0.5f, 1.45f, 0f), new Vector3(0.34f, 2.9f, 0.78f), 0.03f, q);
                if (windows && i % 3 == 1)
                {
                    k.Box(_woodDark, P(x, 1.75f, -0.33f), new Vector3(1.5f, 1.16f, 0.08f), 0.02f, q);
                    k.Picture(i % 2 == 0 ? _winCat : _winWarm, P(x, 1.75f, -0.38f), 1.34f, 1f, q);
                }
                else if (windows && i % 3 == 2) k.Picture(_posters[i % 3], P(x + 0.3f, 1.6f, -0.345f), 0.75f, 1.05f, q * Quaternion.Euler(0f, 0f, V(i, -4f, 4f)));
                else if (i % 2 == 0) k.Picture(_rustStain, P(x, 1.7f, -0.342f), 1.3f, 1.9f, q);
                if (i % 2 == 1) k.Lump(_leafDeep, P(x + 0.4f, h + 0.18f, 0.05f), new Vector3(1.1f, 0.2f, 0.7f), i, 0.2f, 7, q);
            }
        }

        // ------------------------------------------------------------------ ways out

        /// <summary>Lid, collar and scenery of an extract, and how high its centre is above the ground.</summary>
        internal static (string key, System.Action<PropKit> lid, System.Action<PropKit> collar, System.Action<PropKit> scenery, float above) ExitLook(string id) => id switch
        {
            "F1" => ("Boat", BoatLid, BoatCollar, BoatScenery, 0.05f),
            "F2" => ("Road", RoadLid, RoadCollar, RoadScenery, 0.05f),
            "F3" => ("Grate", GrateLid, GrateCollar, GrateScenery, 0.05f),
            "F5" => ("Sewer", SewerLid, SewerCollar, SewerScenery, 0.05f),
            "F4" => ("Winch", WinchLid, WinchCollar, WinchScenery, 0.05f),
            "G4" => ("Truck", BenSatBuilder.TruckLid, BenSatBuilder.TruckCollar, BenSatBuilder.TruckScenery, 0.05f),
            _ => ("Manhole", null, null, null, 0.05f)
        };

        private static void BuildExits()
        {
            DressGameplayObjects();
            foreach (Vector2 f in new[] { F1, F2 }) ExitScenery(f);
            // What the loggers left behind when they moved the winch to their yard; as wide as it was, for the trees behind it
            Prop(OldWinch.x, OldWinch.y + 4.4f, 0f, k => LogStack(k, 6f, 1f, 0.9f), new Vector3(6.2f, 0.9f, 1f), "Old_Logs");
            Prop(OldWinch.x + 1.6f, OldWinch.y + 0.6f, 40f, Stump, new Vector3(0.7f, 0.42f, 0.7f), "Stump");
            GroundDecal(_leaves, OldWinch.x - 0.8f, OldWinch.y + 0.4f, 3f, 3f, 25f, 0.016f);
        }

        private static void ExitScenery(Vector2 f) => Block("ExitScenery", f.x, Map.Top(f.x, f.y), f.y + 4.4f, 0f, new Vector3(6.2f, 1.7f, 1f));

        /// <summary>The mound the sewer mouth by the boat landing sticks out of.</summary>
        private static void CulvertMound(PropKit k)
        {
            k.Lump(_dirt, new Vector3(0f, 1.1f, 0f), new Vector3(6.4f, 3f, 3f), 11f, 0.12f, 10);
            k.Lump(_dirt, new Vector3(-2.1f, 0.7f, -0.1f), new Vector3(2.8f, 2f, 2.6f), 23f, 0.13f, 9);
            k.Lump(_dirt, new Vector3(2.2f, 0.65f, 0f), new Vector3(2.6f, 1.9f, 2.5f), 31f, 0.13f, 9);
            k.Lump(_leafDeep, new Vector3(-0.5f, 2.45f, 0f), new Vector3(3.6f, 0.5f, 1.9f), 5f, 0.18f, 9);
            k.Lump(_leafDeep, new Vector3(2.3f, 1.55f, 0.1f), new Vector3(1.7f, 0.4f, 1.5f), 9f, 0.18f, 8);
            k.Lump(_rock, new Vector3(-3.1f, 0.35f, 0.7f), new Vector3(1f, 0.9f, 0.9f), 3f, 0.13f, 8);
            k.Lump(_rock, new Vector3(3.1f, 0.3f, -0.6f), new Vector3(0.9f, 0.8f, 0.8f), 6f, 0.13f, 8);
        }

        // ------------------------------------------------------------------ lamps

        private static void BuildLamps()
        {
            foreach (var (x, z) in new[] { (-6.4f, -80f), (7.4f, -74.6f), (3.4f, -27.6f), (-30f, -20.6f), (34f, -22.6f), (-77.4f, 7f), (2.6f, 15f), (54f, 43.4f), (64f, 54f), (-9.4f, 71.4f),
                         (1.4f, 55.6f), (84.4f, -66f), (-52f, 0.4f), (30.6f, 8f), (-12f, -54.6f), (46f, -62f), (-32.4f, 40f), (38f, 62f), (62f, 78f), (-64f, 27f),
                         (100f, -76.4f), (111f, -48f), (108.6f, 9f), (106f, 66f), (92f, 111f), (38f, 105.4f), (-32f, 105.4f), (-86.5f, 95f), (-104.6f, 29f), (-61.6f, -64f), (-100f, -75f), (42f, -101f), (-42f, -103f), (61.6f, 10.4f), (71f, -13.6f) })
            {
                float y = Map.Top(x, z);
                Place(Shared("StormLantern", StormLantern), "LampPost", _room, new Vector3(x, y, z), 0f, Vector3.one);
                Block("LampPost", x, y, z, 0f, new Vector3(0.24f, 2.3f, 0.24f));
                Lantern(new Vector3(x, y + 2.35f, z - 0.55f));
            }
            // Under the roof of the sawmill
            foreach (float x in new[] { -21.8f, 7f })
            {
                Vector3 p = new Vector3(x, RungCamLayout.SawmillFloor + 2.9f, 79.4f);
                PropKit k = K(p);
                k.Cyl(_dark, p + Vector3.up * 0.1f, p + Vector3.up * 0.5f, 0.02f, -1f, 6);
                k.Cyl(_teal, p + Vector3.down * 0.06f, p + Vector3.up * 0.14f, 0.4f, 0.1f, 18, 0.01f);
                k.Ball(_bulb, p + Vector3.down * 0.08f, new Vector3(0.24f, 0.2f, 0.24f), 10);
                Lantern(p + Vector3.down * 0.4f);
            }
            Lantern(On(-16.6f, -77.8f, 2.2f), 10f, 12f); // in the ranger's hut
        }
    }
}
#endif
