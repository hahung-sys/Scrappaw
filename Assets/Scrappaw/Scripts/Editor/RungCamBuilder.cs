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
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    /// <summary>
    /// Map 2 "Rừng Cấm Ngoại Ô". This part makes everything one can bump into from the numbers in
    /// <see cref="RungCamLayout"/>: ground, fence, buildings, trees, crates, extracts. The other parts make it look like a
    /// forest: Ground (paint, banks, water), Woods (plants) and Places (the seven zones and their light).
    /// </summary>
    public static partial class RungCamBuilder
    {
        private const string TerrainPath = "Assets/Scrappaw/Models/RungCam_Terrain.asset", NavPath = "Assets/Scrappaw/Scenes/RungCam_NavMesh.asset";
        private const string ReflectionPath = "Assets/Scrappaw/Settings/HemChoCu_DuskReflection.cubemap";
        private const float Rim = 165f, Deep = -1.7f; // the ground goes on behind the fence, as far as the camera sees

        private static readonly RaidMapDef Map = RungCamLayout.Map;
        private static Transform _map;

        [MenuItem("SCRAPPAW/2. Build Map 2 Scene (Rung Cam Ngoai O)")]
        public static void BuildScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Light sun = ScrappawSetupEditor.MakeDuskSun();
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = AssetDatabase.LoadAssetAtPath<Cubemap>(ReflectionPath); // made with Map 1
            ScrappawSetupEditor.MakeDuskVolume("Assets/Scrappaw/Settings/RungCam_Volume.asset");

            LoadForestMaterials();
            DistrictBuilder._base = 0f; // another map may have been left half built
            NewMeshFile(TerrainPath);
            _map = new GameObject("Map_RungCam_250x250").transform;
            _room = new GameObject("RungCam_Look").transform;
            _solid = new GameObject("RungCam_Colliders").transform;
            _solid.SetParent(_map, false);
            BuildGround();
            BuildFence();
            BuildBridges();

            ScrappawSetupEditor.BuildManagersAndCamera();
            Object.FindFirstObjectByType<GameManager>().raidSpawn = RungCamLayout.At(0f, -84f, 1f);
            ScrappawSetupEditor.BuildPlayerAndTurtle();
            Object.FindFirstObjectByType<PlayerController>().transform.position = RungCamLayout.At(0f, -84f);
            Object.FindFirstObjectByType<TurtleCompanion>().transform.position = RungCamLayout.At(-1.35f, -85.4f, 0f);
            BuildLootAndExtracts();
            var enemies = new GameObject("Enemies").transform;
            foreach (EnemySpawnDef def in Map.enemySpawns) RaidMapDef.SpawnEnemy(def, enemies);
            new GameObject("Ambience").AddComponent<BunkerAmbience>().sun = sun;

            BuildLook();
            MeshStore.Close(_meshes);

            string path = RaidScenes.PathOf(Map);
            EditorSceneManager.SaveScene(scene, path);
            var surface = _map.gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            BakeWays(surface, _map);
            AssetDatabase.DeleteAsset(NavPath);
            AssetDatabase.CreateAsset(surface.navMeshData, NavPath);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, path);
            RaidScenes.Register();
            AssetDatabase.SaveAssets();
            Debug.Log("[SCRAPPAW] Built Map 2 + NavMesh at " + path);
        }

        /// <summary>
        /// As NavMeshSurface bakes it, but with a lower step: with the project's 0.75 m, rounded to voxels, the way led straight
        /// up the 0.8 m ledges around the camp, where nobody can walk.
        /// </summary>
        internal static void BakeWays(NavMeshSurface surface, Transform map)
        {
            const float step = 0.45f;
            var sources = new List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources(map, surface.layerMask, surface.useGeometry, surface.defaultArea, new List<NavMeshBuildMarkup>(), sources);
            sources.RemoveAll(s => s.component != null && (s.component.TryGetComponent(out NavMeshObstacle _) || s.component.TryGetComponent(out NavMeshAgent _)));
            NavMeshBuildSettings settings = surface.GetBuildSettings();
            settings.agentClimb = step;
            Physics.SyncTransforms();
            var around = new Bounds(map.position, Vector3.zero);
            foreach (Collider c in map.GetComponentsInChildren<Collider>()) around.Encapsulate(c.bounds);
            around.Expand(1f);
            around.center -= map.position;
            NavMeshData data = NavMeshBuilder.BuildNavMeshData(settings, sources, around, map.position, map.rotation);
            data.name = surface.gameObject.name;
            surface.RemoveData();
            surface.navMeshData = data;
            surface.AddData();
        }

        /// <summary>Meshes made from here on go into this file. Several files, because GitHub refuses big ones.</summary>
        private static void NewMeshFile(string path)
        {
            MeshStore.Close(_meshes);
            _meshes = MeshStore.Open(path);
        }

        // ---------------------------------------------------------------- ground
        private static void BuildGround()
        {
            Box("StreamBed", new Vector3(0f, Map.streamBed - 0.5f, 0f), new Vector3(Rim * 2f, 1f, Rim * 2f), _ground);
            Vector3[] s = Map.stream;
            var bends = new List<Vector3>(s);
            bends.Insert(0, new Vector3(-Rim, s[0].y, s[0].z)); // straight on behind the fence
            bends.Add(new Vector3(Rim, s[s.Length - 1].y, s[s.Length - 1].z));
            for (int i = 1; i < bends.Count; i++)
            {
                Vector3 a = bends[i - 1], b = bends[i];
                float x0 = a.x, x1 = b.x;
                Prism("Ground_South_" + i, _ground, new Vector2(x0, -Rim), new Vector2(x0, a.y), new Vector2(x1, b.y), new Vector2(x1, -Rim));
                Prism("Ground_North_" + i, _ground, new Vector2(x0, a.z), new Vector2(x0, Rim), new Vector2(x1, Rim), new Vector2(x1, Mathf.Min(b.z, Rim - 0.5f)));
            }
            GameObject water = Box("Water", new Vector3(0f, Map.streamBed + 0.08f, 0f), new Vector3(Rim * 2f, 0.04f, Rim * 2f), _stream);
            Object.DestroyImmediate(water.GetComponent<Collider>());
            water.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            water.AddComponent<WaterFlow>();
            Rect deep = RungCamLayout.DeepWater;
            var lake = new GameObject("Lake_DeepWater") { layer = 2 }; // Ignore Raycast: stops cats, not bullets or views
            lake.transform.SetParent(_map);
            lake.transform.position = new Vector3(deep.center.x, 0f, deep.center.y);
            lake.AddComponent<BoxCollider>().size = new Vector3(deep.width, 3f, deep.height);
            var off = lake.AddComponent<NavMeshModifier>();
            off.overrideArea = true;
            off.area = NavMesh.GetAreaFromName("Not Walkable");

            foreach (TerrainPiece p in Map.pieces)
            {
                if (p.name.StartsWith("Bridge")) continue; // broken ones are more than a block, see BuildBridges
                float bottom = p.deck ? p.high - 0.22f : Mathf.Min(p.low, 0f) - 0.4f;
                Vector2 h = p.size * 0.5f;
                Quaternion turn = Quaternion.Euler(0f, p.yaw, 0f);
                Vector3 at = new Vector3(p.center.x, 0f, p.center.y);
                Vector3 C(float x, float y, float z) => at + turn * new Vector3(x, y, z);
                Solid(p.name, p.deck || p.name.StartsWith("Lookout") ? null : _ground,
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
            mesh = MeshStore.Put(mesh, _meshes);
            var go = new GameObject(name);
            go.transform.SetParent(_map);
            if (mat != null) // otherwise a model stands in its place
            {
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            }
            var col = go.AddComponent<MeshCollider>();
            col.sharedMesh = mesh;
            col.convex = true;
        }

        /// <summary>The edge of the map, hidden in a hedge of boulders and bushes.</summary>
        private static void BuildFence()
        {
            float edge = Map.half - 1f, span = Map.half * 2f;
            foreach (float side in new[] { -1f, 1f })
            {
                Solid(new Vector3(0f, 0.6f, side * edge), new Vector3(span, 4.4f, 1.6f), "Fence_NS");
                Solid(new Vector3(side * edge, 0.6f, 0f), new Vector3(1.6f, 4.4f, span), "Fence_WE");
            }
        }

        // ---------------------------------------------------------------- loot
        private static readonly Vector2 F1 = new Vector2(-88f, -1f), F2 = new Vector2(88f, -72f), F3 = new Vector2(-102f, -108f), F4 = new Vector2(-62.5f, 114.3f);
        /// <summary>Where the cable winch used to stand. The trees around it were planted with it there.</summary>
        private static readonly Vector2 OldWinch = new Vector2(70f, 84f);
        private static readonly Vector2[] Clear = { F1, F2, OldWinch, new Vector2(40f, -62f), new Vector2(-40f, -58f), new Vector2(36f, 22f), new Vector2(72f, -30f) };

        private static void BuildLootAndExtracts()
        {
            var root = new GameObject("Loot_Pickups_And_Extracts").transform;
            SignalTower gen = ScrappawSetupEditor.BuildSubstationGenerator<SignalTower>(root, On(52f, 53f, 0f));
            gen.generatorName = "Tháp Viễn Thông";
            gen.linkedExtractId = "F4";
            gen.questIdOnRun = "q14_tower";
            BuildVault(root);

            void Crate(string name, float x, float z, string pool, int count, Color color, bool weapon = false)
                => ScrappawSetupEditor.MakeStyledCrate(root, name, On(x, z, 0f), pool, count, false, color, weapon);
            Crate("Thùng Đồ Lán Kiểm Lâm", -16f, -77f, "general", 2, Palette.PropCrateWood);
            Crate("Túi Cứu Thương Bìa Rừng", 14f, -70f, "meds", 2, Palette.HeroCream);
            Crate("Thùng Bỏ Quên Ven Đường", 40f, -62f, "general", 2, Palette.PropCrateWood);
            Crate("Ba Lô Người Đi Rừng", -40f, -58f, "food", 2, Palette.PropAwningWarm);
            Crate("Thùng Gỗ Quốc Lộ Cũ", 72f, -30f, "garage", 2, Palette.PropCrateWood);
            Crate("Tủ Đồ Ăn Nhà Sàn", -86f, 14f, "food", 3, Palette.PropAwningSage);
            GameObject.Find("Tủ Đồ Ăn Nhà Sàn").GetComponent<LootCrate>().questIdOnOpen = "q12_lakehouse";
            Crate("Tủ Thuốc Nhà Sàn", -82f, 14f, "meds", 3, Palette.HeroCream);
            Crate("Hòm Trinh Sát Đỉnh Đồi", 16f, 23f, "weapon", 3, Palette.GearOlive, true);
            Crate("Thùng Tiếp Tế Trên Đồi", -12f, 9f, "general", 2, Palette.PropCrateWood);
            Crate("Hòm Đạn Trại Phỉ", -70f, 50f, "weapon", 3, Palette.GearOlive, true);
            Crate("Thùng Đồ Nghề Trại Phỉ", -52f, 45f, "garage", 3, Palette.PropGasRed);
            Crate("Tủ Linh Kiện Chân Tháp", 65f, 50f, "tech", 3, Palette.ArmorBlue);
            Crate("Thùng Kỹ Thuật Chân Tháp", 50f, 42f, "tech", 2, Palette.PropContainer);
            Crate("Hòm Vũ Khí Xưởng Cưa #1", -22f, 82f, "weapon", 3, Palette.GearOlive, true);
            Crate("Hòm Vũ Khí Xưởng Cưa #2", 14f, 82f, "weapon", 3, Palette.GearOlive, true);
            Crate("Hòm Hàng Quý Xưởng Cưa", -18.8f, 80.4f, "vip", 3, Palette.BossGold);
            GameObject.Find("Hòm Hàng Quý Xưởng Cưa").GetComponent<LootCrate>().vaultChest = true;
            Crate("Thùng Đồ Lòng Suối", 14f, -33f, "general", 2, Palette.PropCrateWood);
            // around the old middle
            Crate("Tủ Đồ Nghề Gara", 86.5f, -94.5f, "garage", 3, Palette.PropGasRed);
            Crate("Quầy Thu Ngân Trạm Xăng", 77.6f, -92f, "food", 2, Palette.PropAwningSage);
            Crate("Cốp Xe Khách Bỏ Hoang", 100.4f, -64.6f, "general", 2, Palette.PropAwningWarm);
            Crate("Hòm Súng Đạn Kho Quân Nhu", 70.8f, 115.8f, "weapon", 3, Palette.GearOlive, true);
            Crate("Thùng Máy Móc Cửa Hầm", 57.2f, 112.6f, "tech", 2, Palette.PropContainer);
            Crate("Thùng Đồ Lán Thợ Rừng", -68.9f, 85.8f, "garage", 2, Palette.PropCrateWood);
            Crate("Đống Đồ Hang Chó Hoang", -107.5f, 110.2f, "scrap", 3, Palette.PropCrateWood);
            Crate("Hòm Dưới Mui Ghe Mắc Cạn", -107.4f, -99.6f, "food", 2, Palette.PropCrateWood);
            Crate("Tủ Thuốc Kho Y Tế", -92f, 13.9f, "meds", 3, Palette.HeroCream);
            Crate("Hòm Quân Y Kho Y Tế", -90.2f, 13f, "meds", 3, Palette.HeroCream);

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
            Loose("fuel_can", 93f, -94.6f, "garage", 0.9f);
            Loose("energy_drink", 73.2f, -92.4f, "food");
            Loose("gunpowder", 75f, 113f, "weapon");
            Loose("tape", 84.6f, 113.4f, "garage");
            Loose("cloth", -104.4f, 104.4f, "general");
            Loose("fish_can", -111f, -75f, "food");
            ScrappawSetupEditor.MakeLoosePickup(root, On(-109.9f, -72.4f, 0.95f), "key_medroom", "meds", 0.7f, 0f); // on the boat builder's table
            BuildMedDoor(root);
            MakeSecrets(root);
            foreach (Vector2 p in RungCamLayout.Pumps) ScrappawSetupEditor.MakeFuelPump(root, On(p.x, p.y, 0f));

            MakeCellar(root);

            Extract("F1", "F1: Bến Xuồng Ven Hồ", F1, 10f, false, false, false);
            Extract("F2", "F2: Trạm Chắn Quốc Lộ Cũ", F2, 10f, false, false, false);
            Extract("F3", "F3: Cửa Cống Bến Thuyền", F3, 5f, true, false, true);
            Extract("F4", "F4: Trạm Tời Cáp Chở Gỗ", F4, 7f, false, true, true);
            Extract("F5", "F5: Cống Ngầm Bìa Rừng", RungCamLayout.Cellar + RungCamLayout.CellarExit, 8f, false, false, true);
            void Extract(string id, string name, Vector2 at, float time, bool crowbar, bool power, bool always)
                => ScrappawSetupEditor.MakeExtract(root, id, name, On(at.x, at.y, 0.05f), time, crowbar, power, always);
        }

        // ---------------------------------------------------------------- shapes
        private static Vector3 On(float x, float z, float above) => RungCamLayout.At(x, z, above);
        private static GameObject Box(string name, Vector3 pos, Vector3 size, Material mat) => ScrappawSetupEditor.MakeBox(name, _map, pos, size, mat);
        private static BoxCollider Solid(Vector3 center, Vector3 size, string name) => PropLibrary.Solid(center, size, name);
    }
}
#endif
