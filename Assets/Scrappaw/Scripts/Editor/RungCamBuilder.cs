#if UNITY_EDITOR
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Scrappaw.Core;
using Scrappaw.Gameplay;

namespace Scrappaw.Editor
{
    /// <summary>
    /// Map 2 "Rừng Cấm Ngoại Ô" as a rough block-out: every height, slope, bridge, enemy, crate and extract is in its
    /// final place, drawn with plain shapes. The ground is made from the numbers in <see cref="RungCamLayout"/>.
    /// </summary>
    public static class RungCamBuilder
    {
        private const string MeshPath = "Assets/Scrappaw/Models/RungCam_Terrain.asset", NavPath = "Assets/Scrappaw/Scenes/RungCam_NavMesh.asset";
        private const string ReflectionPath = "Assets/Scrappaw/Settings/HemChoCu_DuskReflection.cubemap";
        private const float Rim = 114f, Deep = -1.7f; // the ground goes on a little behind the fence

        private static readonly RaidMapDef Map = RungCamLayout.Map;
        private static Mesh _meshes;
        private static Transform _map;
        private static Material _grass, _high, _slope, _mud, _water, _wood, _trunk, _leaf, _leafWarm, _rock, _metal, _concrete, _brick, _canvas, _bulb;

        [MenuItem("SCRAPPAW/2. Build Map 2 Scene (Rung Cam Ngoai O)")]
        public static void BuildScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Light sun = ScrappawSetupEditor.MakeDuskSun();
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = AssetDatabase.LoadAssetAtPath<Cubemap>(ReflectionPath); // made with Map 1
            ScrappawSetupEditor.MakeDuskVolume("Assets/Scrappaw/Settings/RungCam_Volume.asset");

            MakeMaterials();
            AssetDatabase.DeleteAsset(MeshPath);
            _meshes = new Mesh { name = "RungCam_Terrain" };
            AssetDatabase.CreateAsset(_meshes, MeshPath);
            _map = new GameObject("Map_RungCam_200x200").transform;
            BuildGround();
            BuildFence();
            BuildLandmarks();
            BuildWoods();

            ScrappawSetupEditor.BuildManagersAndCamera();
            Object.FindFirstObjectByType<GameManager>().raidSpawn = RungCamLayout.At(0f, -84f, 1f);
            ScrappawSetupEditor.BuildPlayerAndTurtle();
            Object.FindFirstObjectByType<PlayerController>().transform.position = RungCamLayout.At(0f, -84f);
            Object.FindFirstObjectByType<TurtleCompanion>().transform.position = RungCamLayout.At(-1.35f, -85.4f, 0f);
            BuildLootAndExtracts();
            var enemies = new GameObject("Enemies").transform;
            foreach (EnemySpawnDef def in Map.enemySpawns) RaidMapDef.SpawnEnemy(def, enemies);
            new GameObject("Ambience").AddComponent<BunkerAmbience>().sun = sun;

            string path = RaidScenes.PathOf(Map);
            EditorSceneManager.SaveScene(scene, path);
            var surface = _map.gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.BuildNavMesh();
            AssetDatabase.DeleteAsset(NavPath);
            AssetDatabase.CreateAsset(surface.navMeshData, NavPath);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, path);
            RaidScenes.Register();
            AssetDatabase.SaveAssets();
            Debug.Log("[SCRAPPAW] Built Map 2 block-out + NavMesh at " + path);
        }

        private static void MakeMaterials()
        {
            Color moss = Color.Lerp(Palette.GearOlive, Palette.WallTrim, 0.35f);
            _grass = Palette.MakeToyMaterial(moss, 0.15f, 0f);
            _high = Palette.MakeToyMaterial(Color.Lerp(moss, Palette.WallCream, 0.16f), 0.15f, 0f);
            _slope = Palette.MakeToyMaterial(Palette.FloorTile, 0.15f, 0f);
            _mud = Palette.MakeToyMaterial(Color.Lerp(Palette.WallTrim, Palette.EarthDark, 0.3f), 0.35f, 0f);
            _water = Palette.MakeToyMaterial(Color.Lerp(Palette.ArmorBlue, Palette.EarthDark, 0.72f), 0.9f, 0.3f);
            _wood = Palette.MakeToyMaterial(Palette.PropCrateWood, 0.24f, 0.04f);
            _trunk = Palette.MakeToyMaterial(Palette.WallTrim, 0.15f, 0f);
            _leaf = Palette.MakeToyMaterial(Palette.PropAwningSage, 0.15f, 0f);
            _leafWarm = Palette.MakeToyMaterial(Color.Lerp(Palette.PropAwningSage, Palette.HouseOchre, 0.4f), 0.15f, 0f);
            _rock = Palette.MakeToyMaterial(Palette.FloorBunker, 0.2f, 0f);
            _metal = Palette.MakeToyMaterial(Palette.PropMetalDark, 0.4f, 0.35f);
            _concrete = Palette.MakeToyMaterial(Palette.SteelNeutral, 0.2f, 0f);
            _brick = Palette.MakeToyMaterial(Palette.WallBrick, 0.22f, 0f);
            _canvas = Palette.MakeToyMaterial(Palette.PropAwningWarm, 0.2f, 0f);
            _bulb = Palette.MakeToyMaterial(Palette.LanternAmber, 0.3f, 0f, Palette.LanternAmber * 2f);
        }

        // ---------------------------------------------------------------- ground
        private static void BuildGround()
        {
            Box("StreamBed", new Vector3(0f, Map.streamBed - 0.5f, 0f), new Vector3(Rim * 2f, 1f, Rim * 2f), _mud);
            Vector3[] s = Map.stream;
            var bends = new List<Vector3>(s);
            bends.Insert(0, new Vector3(-Rim, s[0].y, s[0].z)); // straight on behind the fence
            bends.Add(new Vector3(Rim, s[s.Length - 1].y, s[s.Length - 1].z));
            for (int i = 1; i < bends.Count; i++)
            {
                Vector3 a = bends[i - 1], b = bends[i];
                float x0 = a.x, x1 = b.x;
                Prism("Ground_South_" + i, _grass, new Vector2(x0, -Rim), new Vector2(x0, a.y), new Vector2(x1, b.y), new Vector2(x1, -Rim));
                Prism("Ground_North_" + i, _grass, new Vector2(x0, a.z), new Vector2(x0, Rim), new Vector2(x1, Rim), new Vector2(x1, Mathf.Min(b.z, Rim - 0.5f)));
            }
            GameObject water = Box("Water", new Vector3(0f, Map.streamBed + 0.08f, 0f), new Vector3(Rim * 2f, 0.04f, Rim * 2f), _water);
            Object.DestroyImmediate(water.GetComponent<Collider>());
            Rect deep = RungCamLayout.DeepWater;
            var lake = new GameObject("Lake_DeepWater") { layer = 2 }; // Ignore Raycast: stops cats, not bullets or views
            lake.transform.SetParent(_map);
            lake.transform.position = new Vector3(deep.center.x, 0f, deep.center.y);
            lake.AddComponent<BoxCollider>().size = new Vector3(deep.width, 3f, deep.height);
            var off = lake.AddComponent<NavMeshModifier>();
            off.overrideArea = true;
            off.area = NavMesh.GetAreaFromName("Not Walkable");
            Plain(PrimitiveType.Cube, "Lake", new Vector3(deep.center.x, Map.streamBed + 0.12f, deep.center.y), new Vector3(deep.width, 0.06f, deep.height), Palette.MakeToyMaterial(Color.Lerp(Palette.ArmorBlue, Palette.EarthDark, 0.82f), 0.95f, 0.3f));

            foreach (TerrainPiece p in Map.pieces)
            {
                bool level = p.low == p.high;
                float bottom = p.deck ? p.high - 0.22f : Mathf.Min(p.low, 0f) - 0.4f;
                Vector2 h = p.size * 0.5f;
                Quaternion turn = Quaternion.Euler(0f, p.yaw, 0f);
                Vector3 at = new Vector3(p.center.x, 0f, p.center.y);
                Vector3 C(float x, float y, float z) => at + turn * new Vector3(x, y, z);
                Solid(p.name, p.deck || p.name.StartsWith("Lookout") ? _wood : level ? _high : _slope,
                    new[] { C(-h.x, bottom, -h.y), C(-h.x, bottom, h.y), C(h.x, bottom, h.y), C(h.x, bottom, -h.y) },
                    new[] { C(-h.x, p.low, -h.y), C(-h.x, p.high, h.y), C(h.x, p.high, h.y), C(h.x, p.low, -h.y) });
            }
        }

        private static void Prism(string name, Material mat, params Vector2[] outline)
            => Solid(name, mat, System.Array.ConvertAll(outline, p => new Vector3(p.x, Deep, p.y)), System.Array.ConvertAll(outline, p => new Vector3(p.x, 0f, p.y)));

        /// <summary>Convex block between two outlines with four corners each, clockwise seen from above.</summary>
        private static void Solid(string name, Material mat, Vector3[] low, Vector3[] top)
        {
            var v = new List<Vector3>();
            var t = new List<int>();
            void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                int n = v.Count;
                v.AddRange(new[] { a, b, c, d });
                t.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 });
            }
            Face(top[0], top[1], top[2], top[3]);
            Face(low[3], low[2], low[1], low[0]);
            for (int i = 0; i < 4; i++)
            {
                int j = (i + 1) % 4;
                Face(low[i], low[j], top[j], top[i]);
            }
            var mesh = new Mesh { name = name };
            mesh.SetVertices(v);
            mesh.SetTriangles(t, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            AssetDatabase.AddObjectToAsset(mesh, _meshes);
            var go = new GameObject(name);
            go.transform.SetParent(_map);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            var col = go.AddComponent<MeshCollider>();
            col.sharedMesh = mesh;
            col.convex = true;
        }

        private static void BuildFence()
        {
            float edge = Map.half - 1f, span = Map.half * 2f;
            foreach (float side in new[] { -1f, 1f })
            {
                Box("Fence_NS", new Vector3(0f, 0.6f, side * edge), new Vector3(span, 4.4f, 1.6f), _trunk);
                Box("Fence_WE", new Vector3(side * edge, 0.6f, 0f), new Vector3(1.6f, 4.4f, span), _trunk);
            }
        }

        // ---------------------------------------------------------------- places
        private static void BuildLandmarks()
        {
            // Outlet of the pumping station
            Box("Outlet_Pipe", On(0f, -93f, 1.6f), new Vector3(9f, 3.2f, 8f), _concrete);
            Hut("Ranger", -16f, -78f, 8f, 6f, _wood);
            Box("Outlet_Barrier", On(9f, -72f, 0.5f), new Vector3(5f, 1f, 0.8f), _concrete);
            // Fisherman's house on the northern shore, pier
            Hut("LakeHouse", -84f, 12f, 9f, 7f, _wood);
            Box("Pier_Boat", On(-72f, 0f, 0.4f), new Vector3(2f, 0.8f, 5f), _wood);
            // Hill
            Box("Hill_RockW", On(-10f, 20f, 0.55f), new Vector3(3f, 1.1f, 2f), _rock);
            Box("Hill_RockE", On(17f, 8f, 0.55f), new Vector3(2.4f, 1.1f, 3f), _rock);
            // Camp
            Box("Camp_TentA", On(-67f, 57f, 1f), new Vector3(5f, 2f, 4f), _canvas);
            Box("Camp_TentB", On(-54f, 58f, 1f), new Vector3(4f, 2f, 4f), _canvas);
            Box("Camp_Pickup", On(-38f, 42f, 0.9f), new Vector3(2.4f, 1.8f, 5.2f), _metal);
            Box("Camp_Logs", On(-60f, 43f, 0.5f), new Vector3(5f, 1f, 0.9f), _wood);
            // Signal tower
            foreach (Vector2 leg in new[] { new Vector2(-2f, -2f), new Vector2(2f, -2f), new Vector2(-2f, 2f), new Vector2(2f, 2f) })
                Box("Tower_Leg", On(58f + leg.x, 52f + leg.y, 4.5f), new Vector3(0.35f, 9f, 0.35f), _metal);
            Plain(PrimitiveType.Cube, "Tower_Top", On(58f, 52f, 9.2f), new Vector3(4.6f, 0.4f, 4.6f), _metal);
            Box("Tower_Cabinet", On(65f, 41f, 0.9f), new Vector3(2f, 1.8f, 1.2f), _metal);
            // Sawmill: walls open to the south, a vault room and stacks of logs
            Box("Mill_North", On(-4f, 86f, 1.5f), new Vector3(46f, 3f, 0.8f), _brick);
            Box("Mill_West", On(-27.6f, 78f, 1.5f), new Vector3(0.8f, 3f, 17f), _brick);
            Box("Mill_East", On(19.6f, 82f, 1.5f), new Vector3(0.8f, 3f, 9f), _brick);
            Box("Mill_VaultWall", On(-16f, 80f, 1.5f), new Vector3(0.8f, 3f, 12f), _brick);
            Box("Mill_LogsA", On(-14f, 66f, 0.6f), new Vector3(7f, 1.2f, 2f), _wood);
            Box("Mill_LogsB", On(8f, 71f, 0.6f), new Vector3(2f, 1.2f, 6f), _wood);
            Box("Mill_Saw", On(-2f, 78f, 0.55f), new Vector3(4f, 1.1f, 1.8f), _metal);

            foreach (Vector2 l in new[] { new Vector2(-6f, -80f), new Vector2(8f, -74f), new Vector2(0f, -28f), new Vector2(-27f, -20f), new Vector2(31f, -22f), new Vector2(-80f, 6f),
                         new Vector2(6f, 15f), new Vector2(-61f, 50f), new Vector2(54f, 44f), new Vector2(64f, 54f), new Vector2(-10f, 72f), new Vector2(8f, 80f), new Vector2(-4f, 54f), new Vector2(84f, -66f) })
            {
                Vector3 at = On(l.x, l.y, 3f);
                Plain(PrimitiveType.Cylinder, "LampPost", at - Vector3.up * 1.4f, new Vector3(0.14f, 1.6f, 0.14f), _trunk);
                ScrappawSetupEditor.MakeLamp(_map, at + Vector3.forward * 0.4f, _metal, _bulb, hanging: false);
            }
        }

        /// <summary>Four posts' worth of walls without the southern one, so the camera sees inside.</summary>
        private static void Hut(string name, float x, float z, float w, float d, Material mat)
        {
            Box(name + "_Back", On(x, z + d * 0.5f, 1.3f), new Vector3(w, 2.6f, 0.4f), mat);
            Box(name + "_Left", On(x - w * 0.5f, z, 1.3f), new Vector3(0.4f, 2.6f, d), mat);
            Box(name + "_Right", On(x + w * 0.5f, z + d * 0.25f, 1.3f), new Vector3(0.4f, 2.6f, d * 0.5f), mat);
        }

        private static void BuildWoods()
        {
            var rng = new System.Random(27);
            float Next(float a, float b) => a + (float)rng.NextDouble() * (b - a);
            var placed = new List<Vector2>();
            for (int tries = 0; tries < 6000 && placed.Count < 190; tries++)
            {
                var p = new Vector2(Next(-95f, 95f), Next(-95f, 95f));
                if (!FreeGround(p) || placed.Exists(o => (o - p).sqrMagnitude < 36f)) continue;
                placed.Add(p);
                if (placed.Count % 6 == 0)
                {
                    float w = Next(1.4f, 2.8f), h = Next(0.8f, 1.5f);
                    Box("Rock", On(p.x, p.y, h * 0.45f), new Vector3(w, h, Next(1.4f, 2.4f)), _rock).transform.rotation = Quaternion.Euler(0f, Next(0f, 180f), 0f);
                    continue;
                }
                float tall = Next(2.8f, 3.6f), crown = Next(2f, 2.9f);
                Box("Tree", On(p.x, p.y, tall * 0.5f), new Vector3(0.55f, tall, 0.55f), _trunk);
                Plain(PrimitiveType.Sphere, "Crown", On(p.x, p.y, tall), new Vector3(crown, crown * 0.8f, crown), placed.Count % 4 == 0 ? _leafWarm : _leaf);
            }
        }

        /// <summary>Clear of water, slopes, lanes to the extracts, houses, enemy routes and crates.</summary>
        private static bool FreeGround(Vector2 p)
        {
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f, x = p.x + Mathf.Cos(a) * 3.5f, z = p.y + Mathf.Sin(a) * 3.5f;
                if (Map.InStream(x, z) || Map.Top(x, z) != 0f) return false;
            }
            foreach (MapZoneDef zone in Map.zones)
                if (zone.id != "lake" && zone.id != "outlet" && zone.Contains(new Vector3(p.x, 0f, p.y))) return false;
            if (Mathf.Abs(p.x) < 5f || new Vector2(p.x + 82f, p.y - 8f).sqrMagnitude < 170f || new Vector2(p.x + 16f, p.y + 78f).sqrMagnitude < 60f) return false;
            foreach (EnemySpawnDef e in Map.enemySpawns)
                foreach (Vector3 r in e.route)
                    if (new Vector2(p.x - r.x, p.y - r.z).sqrMagnitude < 9f) return false;
            foreach (Vector3 a in Map.airdropSpots)
                if (new Vector2(p.x - a.x, p.y - a.z).sqrMagnitude < 25f) return false;
            foreach (Vector2 c in Clear)
                if ((p - c).sqrMagnitude < 25f) return false;
            return true;
        }

        private static readonly Vector2 F1 = new Vector2(-88f, -1f), F2 = new Vector2(88f, -72f), F3 = new Vector2(92f, 70f), F4 = new Vector2(70f, 84f);
        private static readonly Vector2[] Clear = { F1, F2, F4, new Vector2(40f, -62f), new Vector2(-40f, -58f), new Vector2(36f, 22f), new Vector2(72f, -30f) };

        private static void BuildLootAndExtracts()
        {
            var root = new GameObject("Loot_Pickups_And_Extracts").transform;
            PowerGenerator gen = ScrappawSetupEditor.BuildSubstationGenerator(root, On(52f, 53f, 0f));
            gen.generatorName = "Máy Phát Tháp Viễn Thông";
            gen.linkedExtractId = "F4";
            gen.questIdOnRun = "";

            void Crate(string name, float x, float z, string pool, int count, Color color, bool weapon = false)
                => ScrappawSetupEditor.MakeStyledCrate(root, name, On(x, z, 0f), pool, count, false, color, weapon);
            Crate("Thùng Đồ Lán Kiểm Lâm", -16f, -77f, "general", 2, Palette.PropCrateWood);
            Crate("Túi Cứu Thương Bìa Rừng", 14f, -70f, "meds", 2, Palette.HeroCream);
            Crate("Thùng Bỏ Quên Ven Đường", 40f, -62f, "general", 2, Palette.PropCrateWood);
            Crate("Ba Lô Người Đi Rừng", -40f, -58f, "food", 2, Palette.PropAwningWarm);
            Crate("Thùng Gỗ Quốc Lộ Cũ", 72f, -30f, "garage", 2, Palette.PropCrateWood);
            Crate("Tủ Đồ Ăn Nhà Sàn", -86f, 14f, "food", 3, Palette.PropAwningSage);
            Crate("Tủ Thuốc Nhà Sàn", -82f, 14f, "meds", 3, Palette.HeroCream);
            Crate("Hòm Trinh Sát Đỉnh Đồi", 16f, 23f, "weapon", 3, Palette.GearOlive, true);
            Crate("Thùng Tiếp Tế Trên Đồi", -12f, 9f, "general", 2, Palette.PropCrateWood);
            Crate("Hòm Đạn Trại Phỉ", -70f, 50f, "weapon", 3, Palette.GearOlive, true);
            Crate("Thùng Đồ Nghề Trại Phỉ", -52f, 45f, "garage", 3, Palette.PropGasRed);
            Crate("Tủ Linh Kiện Chân Tháp", 65f, 50f, "tech", 3, Palette.ArmorBlue);
            Crate("Thùng Kỹ Thuật Chân Tháp", 50f, 42f, "tech", 2, Palette.PropContainer);
            Crate("Hòm Vũ Khí Xưởng Cưa #1", -22f, 82f, "weapon", 3, Palette.GearOlive, true);
            Crate("Hòm Vũ Khí Xưởng Cưa #2", 14f, 82f, "weapon", 3, Palette.GearOlive, true);
            Crate("Hòm Hàng Quý Xưởng Cưa", -22f, 76f, "vip", 3, Palette.BossGold);
            Crate("Thùng Đồ Lòng Suối", 14f, -33f, "general", 2, Palette.PropCrateWood);

            void Loose(string id, float x, float z, string pool, float chance = 0.78f)
                => ScrappawSetupEditor.MakeLoosePickup(root, On(x, z, 0.2f), id, pool, chance);
            Loose("wood", 6f, -60f, "general");
            Loose("wood", -30f, -40f, "general");
            Loose("cloth", -13f, -80f, "general");
            Loose("fish_can", -76f, 4f, "food");
            Loose("gold_salmon", -80f, 9f, "food");
            Loose("medkit", 12f, 21.5f, "meds");
            Loose("fuel_can", -48f, 58f, "garage", 0.95f);
            Loose("car_battery", -56f, 52f, "garage", 0.95f);
            Loose("fuse", 60f, 42f, "tech", 0.95f);
            Loose("wire", 34f, 44f, "tech");
            Loose("metal_pipe", 0f, 68f, "garage");
            Loose("gunpowder", 4f, 83f, "weapon");

            Extract("F1", "F1: Bến Xuồng Ven Hồ", F1, 10f, false, false, false);
            Extract("F2", "F2: Trạm Chắn Quốc Lộ Cũ", F2, 10f, false, false, false);
            Extract("F3", "F3: Cửa Cống Thượng Nguồn", F3, 5f, true, false, true);
            Extract("F4", "F4: Trạm Tời Cáp Chở Gỗ", F4, 7f, false, true, true);
            void Extract(string id, string name, Vector2 at, float time, bool crowbar, bool power, bool always)
                => ScrappawSetupEditor.MakeExtract(root, id, name, On(at.x, at.y, id == "F3" ? 0.12f : 0.05f), time, crowbar, power, always);
        }

        // ---------------------------------------------------------------- shapes
        private static Vector3 On(float x, float z, float above) => RungCamLayout.At(x, z, above);
        private static GameObject Box(string name, Vector3 pos, Vector3 size, Material mat) => ScrappawSetupEditor.MakeBox(name, _map, pos, size, mat);

        private static void Plain(PrimitiveType shape, string name, Vector3 pos, Vector3 size, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(shape);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(_map);
            go.transform.position = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }
    }
}
#endif
