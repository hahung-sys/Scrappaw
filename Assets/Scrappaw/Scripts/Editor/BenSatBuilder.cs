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
    /// Map 3 "Thị Trấn Bến Sắt", built from the numbers in <see cref="BenSatLayout"/> with the paint and the props of the
    /// market quarter. This part makes the scene, the ground, the walls around it and the loot. The others: Station (tracks,
    /// platform, trains), Town (streets, shops, supermarket) and Goods (depot, yard, spur).
    /// </summary>
    public static partial class BenSatBuilder
    {
        private const string ModelPath = "Assets/Scrappaw/Models/BenSat_", NavPath = "Assets/Scrappaw/Scenes/BenSat_NavMesh.asset";
        private const string ReflectionPath = "Assets/Scrappaw/Settings/HemChoCu_DuskReflection.cubemap";
        private const float PadTop = 0.04f;

        private static readonly RaidMapDef Map = BenSatLayout.Map;
        private static readonly List<Transform> Covers = new List<Transform>();
        private static readonly List<Bounds> Volumes = new List<Bounds>();
        private static readonly List<Rect> Pads = new List<Rect>();
        private static Transform _town;
        // The bunker has paint of the same names: here it is always the street's
        private static Material _wall => DistrictBuilder._wall;
        private static Material _brick => DistrictBuilder._brick;
        private static Material _teal => DistrictBuilder._teal;
        private static Material _red => DistrictBuilder._red;
        private static Material _green => DistrictBuilder._green;
        private static Material _cream => DistrictBuilder._cream;
        private static Material _amber => DistrictBuilder._amber;
        private static Material _olive => DistrictBuilder._olive;
        private static Material _black => DistrictBuilder._black;
        private static Material _ballast, _platformBoard, _townBoard, _waitingBoard, _quarryBoard, _checkBoard, _libraryBoard, _teachersBoard, _toPower, _toQuarry, _toWorks, _noEntry, _luggageBoard, _toStation, _toMart, _timetable;

        [MenuItem("SCRAPPAW/3. Build Map 3 Scene (Thi Tran Ben Sat)")]
        public static void BuildScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Light sun = ScrappawSetupEditor.MakeDuskSun();
            RenderSettings.customReflectionTexture = AssetDatabase.LoadAssetAtPath<Cubemap>(ReflectionPath); // made with Map 1
            ScrappawSetupEditor.MakeDuskVolume("Assets/Scrappaw/Settings/BenSat_Volume.asset");

            LoadMaterials(); // the bunker's, some of the street props use them
            LoadStreetMaterials();
            LoadTownMaterials();
            _town = new GameObject("Map_BenSat").transform;
            _room = new GameObject("BenSat_Look").transform;
            _solid = new GameObject("BenSat_Colliders").transform;
            _solid.SetParent(_town, false);
            _site = Map;
            _groundY = FloorY;
            _keepClear = null;
            _base = 0f;
            _piers = 4.6f;
            _rng = new System.Random(1936);
            Cells.Clear();
            Covers.Clear();
            Volumes.Clear();
            Pads.Clear();

            ScrappawSetupEditor.BuildManagersAndCamera();
            Object.FindFirstObjectByType<GameManager>().raidSpawn = BenSatLayout.At(-36f, -112f, 1f);
            ScrappawSetupEditor.BuildPlayerAndTurtle();
            Object.FindFirstObjectByType<PlayerController>().transform.position = BenSatLayout.At(-36f, -112f);
            Object.FindFirstObjectByType<TurtleCompanion>().transform.position = BenSatLayout.At(-37.35f, -113.4f, 0f);
            BuildLootAndExtracts();
            var enemies = new GameObject("Enemies").transform;
            foreach (EnemySpawnDef def in Map.enemySpawns) RaidMapDef.SpawnEnemy(def, enemies);
            new GameObject("Ambience").AddComponent<BunkerAmbience>().sun = sun;

            NewMeshFile("Ground");
            BuildGround();
            BuildTracks();
            Flush("Ground");
            NewMeshFile("Station");
            BuildStation();
            BuildTrains();
            Flush("Station");
            NewMeshFile("Town");
            BuildStreets();
            BuildSquare();
            BuildShops();
            BuildMart();
            Flush("Town");
            NewMeshFile("Goods");
            BuildDepot();
            BuildYard();
            BuildSpur();
            Flush("Goods");
            Part("Streets", 1200, BuildFarStreets);
            Part("Mart", 1201, BuildMartHall);
            Part("Quarry", 1202, BuildQuarry);
            Part("Site", 1203, BuildSite);
            Part("School", 1204, BuildSchool);
            Part("Tubes", 1205, BuildTubes);
            Part("Power", 1206, BuildPower);
            Part("Market", 1207, BuildMarket);
            Part("Works", 1208, BuildWorks);
            Part("RedHouse", 1209, BuildRedHouse);
            Part("Breaker", 1210, BuildBreaker);
            Part("Secrets", 1211, BuildSecrets);
            Part("VestibuleRooms", 1212, BuildVestibuleRooms);
            Part("VestibuleEnds", 1213, BuildVestibuleEnds);
            NewMeshFile("Houses");
            BuildEdges();
            Flush("Houses");
            NewMeshFile("Things");
            DressGameplayObjects();
            BuildDriftingAir();
            MeshStore.Close(_meshes);

            // This town has far more street lamps than the market quarter, and every one costs time for each spot it reaches.
            // Beyond 14 m their light is too faint to see, so it ends there.
            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.name == "Lantern") l.range = Mathf.Min(l.range, 14f);

            var see = new GameObject("SeeThrough").AddComponent<SeeThrough>();
            see.covers = Covers.ToArray();
            see.volumes = Volumes.ToArray();
            RungCamBuilder.MakeVeils(see, MatDir);
            _site = HemChoCuLayout.Map;
            _groundY = MarketGroundY;
            _keepClear = null;

            string path = RaidScenes.PathOf(Map);
            EditorSceneManager.SaveScene(scene, path);
            var surface = _town.gameObject.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            RungCamBuilder.BakeWays(surface, _town);
            AssetDatabase.DeleteAsset(NavPath);
            AssetDatabase.CreateAsset(surface.navMeshData, NavPath);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, path);
            RaidScenes.Register();
            AssetDatabase.SaveAssets();
            Debug.Log("[SCRAPPAW] Built Map 3 + NavMesh at " + path);
        }

        /// <summary>Meshes made from here on go into this file. Several files, because GitHub refuses big ones.</summary>
        private static void NewMeshFile(string name)
        {
            MeshStore.Close(_meshes);
            _meshes = MeshStore.Open(ModelPath + name + ".asset");
        }

        /// <summary>A part with its own file and its own dice, so that changes in it move nothing elsewhere.</summary>
        private static void Part(string name, int seed, System.Action build)
        {
            System.Random was = _rng;
            _rng = new System.Random(seed);
            NewMeshFile(name);
            build();
            _base = 0f;
            Flush(name);
            _rng = was;
        }

        private static void Flush(string name)
        {
            foreach (var pair in Cells) pair.Value.Build($"{name}_{pair.Key.x}_{pair.Key.y}", _room, _meshes);
            Cells.Clear();
        }

        private static void LoadTownMaterials()
        {
            _ballast = Surface("Ballast", "Asphalt", new Color(2.15f, 2.02f, 1.95f), 0.55f, 0.3f, 1.8f);
            Material Board(string name) => Printed("Board_" + name, "Board_" + name + ".jpg", 0.3f);
            _platformBoard = Board("Platform");
            _townBoard = Board("BenSat");
            _waitingBoard = Board("Waiting");
            _luggageBoard = Board("Luggage");
            _toStation = Board("ToStation");
            _toMart = Board("ToMart");
            _timetable = Board("Timetable");
            _quarryBoard = Board("Quarry");
            _checkBoard = Board("Checkpoint");
            _libraryBoard = Board("Library");
            _teachersBoard = Board("Teachers");
            _toPower = Board("ToPower");
            _toQuarry = Board("ToQuarry");
            _toWorks = Board("ToWorkshop");
            _noEntry = Board("NoEntry");
        }

        // ------------------------------------------------------------------ ground

        /// <summary>Where paint lies: on the pavements a little higher than on the asphalt, on the ballast lower.</summary>
        private static float FloorY(float x, float z)
        {
            var p = new Vector2(x, z);
            float top = Map.Top(x, z);
            if (top < -0.1f || top > 0.1f) return top + 0.006f;
            foreach (Rect r in Pads) if (r.Contains(p)) return PadTop + 0.006f;
            return top + 0.006f;
        }

        private static void BuildGround()
        {
            const float w = BenSatLayout.WestWall, e = BenSatLayout.EastWall, s = BenSatLayout.SouthWall, n = BenSatLayout.NorthWall, edge = BenSatLayout.PlatformEdge, bed = BenSatLayout.TrackBed, west = BenSatLayout.TrackWest;
            const float inland = edge + BenSatLayout.RampRun;
            // Asphalt from wall to wall, with the ramps cut out of its southern edge
            Level(_asphalt, west, e, inland, n + 1f, 0f);
            LevelAround(_asphalt, Rect.MinMaxRect(w, s - 1f, west, n + 1f), 0f, BenSatLayout.QuarryRim, Outline("QuarryRampNorth"), Outline("QuarryRampEast"));
            float from = west;
            foreach (TerrainPiece ramp in System.Array.FindAll(Map.sunken, p => p.name == "TrackRamp"))
            {
                float left = ramp.center.x - ramp.size.x * 0.5f, right = left + ramp.size.x;
                Level(_asphalt, from, left, edge, inland, 0f);
                CutRamp(ramp, _yard);
                from = right;
            }
            Level(_asphalt, from, e, edge, inland, 0f);
            Level(_ballast, west, e, s - 1f, edge, bed);
            // The dark land under the houses around
            void Land(float x0, float x1, float z0, float z1, float top)
            {
                var p = new Vector3((x0 + x1) * 0.5f, top - 0.5f, (z0 + z1) * 0.5f);
                K(p).Box(_earth, p, new Vector3(x1 - x0, 1f, z1 - z0), 0f);
            }
            Land(w - 60f, w, -190f, n + 60f, -0.2f);
            Land(e, e + 60f, -190f, n + 60f, -0.2f);
            Land(w, e, n, n + 60f, -0.2f);
            Land(w, e, -190f, s, -0.2f);

            // Station and square share one pavement, the garden and the yard lie beside it
            Pad(-46f, 44f, edge, -69f, _paving);
            Pad(-64f, -46f, inland, -69f, _grass);
            Yard(50f, 131f, inland, -69f);
            Pad(-56f, -8f, -55f, -23f, _paving);
            Pad(8f, 56f, -55f, -23f, _paving);
            Yard(66f, 106f, -55f, -23f);
            Pad(-38f, 38f, 1.6f, 8f, _paving);

            // Down to the edge between the ramps
            Pad(-64f, -52.5f, edge, inland, _paving);
            Pad(-47.5f, -46f, edge, inland, _paving);
            Yard(50f, 101f, edge, inland);
            Yard(107f, 131f, edge, inland);
            // Corners where nothing was built: pavement for a stall, a table, a row of stands
            Pad(-64f, -49.5f, -6.6f, 8f, _paving);
            Pad(50f, 85.5f, 4.2f, 8f, _paving);

            GroundMart();
            GroundQuarry();
            GroundSite();
            GroundSchool();
            GroundTubes();
            GroundPower();
            GroundMarket();
            GroundWorks();

            // Facing of the edge above the tracks
            foreach (var (x0, x1) in new[] { (west, -52.5f), (-47.5f, 44.5f), (49.5f, 101f), (107f, e) })
                for (float x = x0; x < x1 - 0.1f;)
                {
                    float to = Mathf.Min(x + 12f, x1), mid = (x + to) * 0.5f;
                    PropKit k = Put(mid, edge);
                    k.Box(_brick, new Vector3(0f, -0.45f, 0.1f), new Vector3(to - x, 0.8f, 0.24f), 0.01f);
                    k.Box(_wall, new Vector3(0f, -0.02f, 0.18f), new Vector3(to - x, 0.14f, 0.52f), 0.03f);
                    x = to;
                }
            for (float x = -45f; x < 43.5f; x += 3f) // never cross this line
                Mark(_lane, x + 1.5f, edge + 1.1f, 2.9f, 0.22f, 0f, 0.004f);

            // What rain and years leave behind
            for (int i = 0; i < 46; i++)
            {
                float x = Rand(-62f, 129f), z = Rand(-68f, 7f), size = Rand(1.6f, 3.6f);
                Mark(i % 3 == 0 ? _wetPatch : i % 3 == 1 ? _stain : _leaves, x, z, size, size * Rand(0.6f, 1f), Rand(0f, 180f), 0.003f + i % 5 * 0.001f);
            }
            for (int i = 0; i < 26; i++)
            {
                float x = Rand(-44f, 128f), z = Rand(-116f, -72f), size = Rand(1.2f, 2.8f);
                Mark(i % 3 == 0 ? _wetPatch : i % 3 == 1 ? _leaves : _stain, x, z, size, size * 0.8f, Rand(0f, 180f), 0.003f + i % 5 * 0.001f);
            }
            foreach (var (x, z) in new[] { (-30f, -58f), (18f, -66f), (72f, -58f), (4.2f, -40f), (-24f, -20f), (46f, -12f), (84f, -20f) }) DrainGrate(x, z);
            foreach (var (x, z, a, b) in new[] { (-20f, -60f, 5f, 3f), (40f, -64f, 4f, 3.4f), (70f, -13f, 6f, 3f), (-44f, -14f, 4.6f, 3f), (2f, -30f, 3f, 5f) }) Mark(_patch, x, z, a, b, 0f, -0.002f);
        }

        private static TerrainPiece Terrain(string name) => System.Array.Find(Map.sunken, p => p.name == name).name != null ? System.Array.Find(Map.sunken, p => p.name == name) : System.Array.Find(Map.pieces, p => p.name == name);

        /// <summary>Outline of a piece that is turned by quarters only.</summary>
        private static Rect Outline(string name)
        {
            TerrainPiece p = Terrain(name);
            Vector2 size = Mathf.Abs(p.yaw) % 180f > 45f ? new Vector2(p.size.y, p.size.x) : p.size;
            return new Rect(p.center - size * 0.5f, size);
        }

        /// <summary>Level floor with rectangular holes in it.</summary>
        private static void LevelAround(Material mat, Rect all, float top, params Rect[] holes)
        {
            var xs = new SortedSet<float> { all.xMin, all.xMax };
            var zs = new SortedSet<float> { all.yMin, all.yMax };
            foreach (Rect h in holes)
            {
                xs.UnionWith(new[] { h.xMin, h.xMax });
                zs.UnionWith(new[] { h.yMin, h.yMax });
            }
            float[] x = System.Linq.Enumerable.ToArray(xs), z = System.Linq.Enumerable.ToArray(zs);
            for (int j = 1; j < z.Length; j++)
                for (int i = 1, start = 0; i <= x.Length; i++)
                {
                    bool hole = i == x.Length || System.Array.Exists(holes, h => h.Contains(new Vector2((x[i - 1] + x[i]) * 0.5f, (z[j - 1] + z[j]) * 0.5f)));
                    if (!hole) continue;
                    if (i - 1 > start) Level(mat, x[start], x[i - 1], z[j - 1], z[j], top);
                    start = i;
                }
        }

        /// <summary>Level floor: solid, and drawn in tiles whose pattern hangs on the world, so no seam shows.</summary>
        private static void Level(Material mat, float x0, float x1, float z0, float z1, float top)
        {
            Solid(new Vector3((x0 + x1) * 0.5f, top - 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, 1f, z1 - z0), "Ground");
            Tiles(mat, x0, x1, z0, z1, top, 1f);
        }

        private static void Tiles(Material mat, float x0, float x1, float z0, float z1, float top, float thick)
        {
            const float side = 23f;
            for (float x = x0; x < x1 - 0.01f; x += side)
                for (float z = z0; z < z1 - 0.01f; z += side)
                {
                    float to = Mathf.Min(x + side, x1), up = Mathf.Min(z + side, z1);
                    var p = new Vector3((x + to) * 0.5f, top - thick * 0.5f, (z + up) * 0.5f);
                    K(p).Box(mat, p, new Vector3(to - x, thick, up - z), 0f, null, new Vector3(0f, p.y, 0f));
                }
        }

        /// <summary>Pavement or lawn with kerb stones, low enough to walk on.</summary>
        private static void Pad(float x0, float x1, float z0, float z1, Material mat)
        {
            Raise(x0, x1, z0, z1);
            Tiles(mat, x0, x1, z0, z1, PadTop, 0.1f);
            for (float x = x0; x < x1; x += 23f)
                foreach (float z in new[] { z0, z1 })
                {
                    float to = Mathf.Min(x + 23f, x1);
                    if (z > BenSatLayout.PlatformEdge) Put((x + to) * 0.5f, z).Box(_wall, new Vector3(0f, 0.01f, 0f), new Vector3(to - x + 0.02f, 0.1f, 0.35f), 0.015f);
                }
            for (float z = z0; z < z1; z += 23f)
                foreach (float x in new[] { x0, x1 })
                {
                    float to = Mathf.Min(z + 23f, z1);
                    Put(x, (z + to) * 0.5f).Box(_wall, new Vector3(0f, 0.01f, 0f), new Vector3(0.35f, 0.1f, to - z + 0.02f), 0.015f);
                }
        }

        /// <summary>Poured concrete with joints.</summary>
        private static void Yard(float x0, float x1, float z0, float z1)
        {
            Raise(x0, x1, z0, z1);
            int nx = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / 24f)), nz = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 24f));
            float w = (x1 - x0) / nx, d = (z1 - z0) / nz;
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++) Pavement(Put(x0 + (i + 0.5f) * w, z0 + (j + 0.5f) * d, 0f, PadTop - 0.025f), new Vector3(w, 0.05f, d), _yard, false);
        }

        private static void Raise(float x0, float x1, float z0, float z1)
        {
            Pads.Add(Rect.MinMaxRect(x0, z0, x1, z1));
            Solid(new Vector3((x0 + x1) * 0.5f, PadTop - 0.05f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, 0.1f, z1 - z0), "Pavement");
        }

        /// <summary>Slope between two cheeks, cut into the floor it climbs to.</summary>
        private static void CutRamp(TerrainPiece p, Material floor)
        {
            float rise = p.high - p.low, run = p.size.y, length = Mathf.Sqrt(run * run + rise * rise);
            Quaternion turn = Quaternion.Euler(0f, p.yaw, 0f), slope = turn * Quaternion.Euler(-Mathf.Atan2(rise, run) * Mathf.Rad2Deg, 0f, 0f);
            var mid = new Vector3(p.center.x, (p.low + p.high) * 0.5f, p.center.y);
            var size = new Vector3(p.size.x, 0.3f, length + 0.06f);
            Vector3 c = mid + slope * Vector3.down * 0.15f;
            Solid(c, size, p.name).transform.rotation = slope;
            PropKit k = K(mid).At(c, slope);
            k.Box(floor, Vector3.zero, size, 0f);
            int joints = Mathf.RoundToInt(length / 0.56f);
            for (int i = 0; i < joints; i++) k.Box(_joint, new Vector3(0f, 0.152f, (i - (joints - 1) * 0.5f) * 0.56f), new Vector3(size.x - 0.5f, 0.006f, 0.07f), 0f);
            foreach (float s in new[] { -1f, 1f }) // hazard line at the foot of each cheek, brick below the pavement
            {
                k.At(c, slope).Box(_hazard, new Vector3(s * (size.x * 0.5f - 0.14f), 0.155f, 0f), new Vector3(0.16f, 0.01f, length - 0.2f), 0f);
                Vector3 side = mid + turn * new Vector3(s * (p.size.x * 0.5f + 0.1f), 0f, 0f);
                k.At(new Vector3(side.x, p.high, side.z), turn);
                k.Box(_brick, new Vector3(0f, -rise * 0.5f - 0.02f, 0f), new Vector3(0.2f, rise + 0.04f, run), 0.01f);
                k.Box(_wall, new Vector3(0f, 0.03f, 0f), new Vector3(0.36f, 0.12f, run + 0.1f), 0.03f);
            }
        }

        // ------------------------------------------------------------------ walls and houses around

        private static void BuildEdges()
        {
            const float w = BenSatLayout.WestWall, e = BenSatLayout.EastWall, s = BenSatLayout.SouthWall, n = BenSatLayout.NorthWall, west = BenSatLayout.TrackWest;
            const float high = 3.6f;
            void Long(float x0, float x1, float z0, float z1, Material body)
            {
                var c = new Vector3((x0 + x1) * 0.5f, high * 0.5f, (z0 + z1) * 0.5f);
                var size = new Vector3(x1 - x0, high, z1 - z0);
                Wall(c, size, body, _wall, 6f);
                Solid(c, size, "Perimeter");
            }
            Long(w - 1f, w + 1f, s - 1f, n - 1f, _ochre);
            Long(e - 1f, e + 1f, BenSatLayout.PlatformEdge, n - 1f, _brick);
            Long(w - 1f, e + 1f, n - 1f, n + 1f, _ochre);
            Long(w - 1f, west - 1f, s - 1f, s + 0.6f, _brick);

            // The cutting: a stone wall along the tracks, tunnel mouths at both ends
            for (float x = west; x < e - 1f;)
            {
                float to = Mathf.Min(x + 9f, e), mid = (x + to) * 0.5f;
                PropKit k = Put(mid, s);
                k.Box(_brick, new Vector3(0f, 0.1f, 0f), new Vector3(to - x, 1.9f, 0.7f), 0.02f);
                k.Box(_wall, new Vector3(0f, 1.1f, 0f), new Vector3(to - x + 0.04f, 0.16f, 0.96f), 0.03f);
                k.Box(_wall, new Vector3((x - to) * 0.5f + 0.3f, 0.14f, 0.1f), new Vector3(0.6f, 2f, 0.8f), 0.03f);
                x = to;
            }
            Solid(new Vector3((west + e) * 0.5f, 0.4f, s), new Vector3(e - west, 4f, 0.7f), "Perimeter").gameObject.layer = 2; // nobody climbs out over it
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side < 0f ? west : e, mid = (s + BenSatLayout.PlatformEdge) * 0.5f, deep = BenSatLayout.PlatformEdge - s;
                PropKit k = Put(x - side * 0.6f, mid, side * 90f); // seen from the bed: two dark arches in a brick front
                k.Box(_brick, new Vector3(0f, 2f, 0.9f), new Vector3(deep, 5.6f, 1f), 0.03f);
                k.Box(_wall, new Vector3(0f, 4.86f, 0.7f), new Vector3(deep + 0.3f, 0.2f, 1.7f), 0.04f);
                foreach (float track in new[] { BenSatLayout.NearTrack, BenSatLayout.FarTrack })
                {
                    float at = (track - mid) * -side;
                    k.Box(_void, new Vector3(at, 0.9f, 0.36f), new Vector3(3.1f, 3.4f, 0.1f), 0f);
                    k.Cyl(_void, new Vector3(at, 2.6f, 0.42f), new Vector3(at, 2.6f, 0.31f), 1.55f, -1f, 24, 0f);
                    for (int i = 0; i <= 10; i++) // stones of the arch
                    {
                        float a = Mathf.PI * i / 10f;
                        k.Box(_wall, new Vector3(at + Mathf.Cos(a) * 1.72f, 2.6f + Mathf.Sin(a) * 1.72f, 0.3f), new Vector3(0.36f, 0.5f, 0.34f), 0.03f, Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg - 90f));
                    }
                    k.Box(_hazard, new Vector3(at, 0.2f, 0.26f), new Vector3(3.2f, 0.4f, 0.06f), 0f); // boarded up
                    foreach (float y in new[] { 0.8f, 1.5f, 2.2f }) k.Box(_woodDark, new Vector3(at, y, 0.24f), new Vector3(3.3f, 0.3f, 0.08f), 0.02f, Quaternion.Euler(0f, 0f, (y - 1.5f) * 9f));
                }
                Solid(new Vector3(x, 1.6f, mid), new Vector3(1.4f, 4.8f, deep), "Perimeter");
            }

            HouseRow(w - 6f, e + 6f, n + 7f, 11f, 6.5f, 11f);
            HouseRow(w, e, s - 9.5f, 11f, 3.4f, 4.6f); // far enough not to hide a cat behind the last track
            Tiles(_grass, w - 2.5f, e + 2.5f, s - 5f, s - 0.3f, 1f, 0.1f);
            // Life on the walls
            for (int i = 0; i < 28; i++)
            {
                float z = -112f + i * 8.8f;
                WallLife(Put(w + 1.02f, z, -90f), i);
                WallLife(Put(e - 1.02f, z + 3f, 90f), i + 1);
            }
            for (int i = 0; i < 29; i++) WallLife(Put(-130f + i * 9f, n - 1.02f), i + 2);
            Flush("Houses");

            NewMeshFile("Houses_Sides");
            foreach (float side in new[] { -1f, 1f })
                for (float z = -150f; z < n + 7f;)
                {
                    float d = Rand(5.5f, 8.5f), x = side < 0f ? w - 7f : e + 7f;
                    House(x, z + d * 0.5f, 11f, d - 0.7f, Rand(5.5f, 9.5f), true);
                    House(x + side * 12.5f, z + d * 0.5f, 11.5f, d - 0.5f, Rand(7f, 12f));
                    z += d;
                }
        }

        // ------------------------------------------------------------------ loot

        /// <summary>A crate on the floor of that spot.</summary>
        private static void Chest(Transform root, string name, float x, float z, string pool, int count, Color color, bool weapon = false)
            => ScrappawSetupEditor.MakeStyledCrate(root, name, BenSatLayout.At(x, z, Mathf.Abs(BenSatLayout.At(x, z, 0f).y) < 0.05f ? PadTop : 0f), pool, count, false, color, weapon);

        /// <summary>Something that lies about, so high above the floor.</summary>
        private static void Find(Transform root, string id, float x, float z, string pool, float y = 0.2f, float chance = 0.78f)
            => ScrappawSetupEditor.MakeLoosePickup(root, BenSatLayout.At(x, z, y), id, pool, chance);

        private static void BuildLootAndExtracts()
        {
            var root = new GameObject("Loot_Pickups_And_Extracts").transform;
            void Crate(string name, float x, float z, string pool, int count, Color color, bool weapon = false) => Chest(root, name, x, z, pool, count, color, weapon);
            // station
            Crate("Kiện Hành Lý Thất Lạc", -28.3f, -93.6f, "motel", 3, Palette.PropCrateWood);
            Crate("Tủ Hồ Sơ Trưởng Ga", 28.2f, -93.6f, "motel", 2, Palette.PropContainer);
            Crate("Ngăn Kéo Quầy Vé", 18.6f, -93.6f, "general", 2, Palette.PropCrateWood);
            Crate("Va Li Trong Toa Khách", -22.7f, -120.2f, "motel", 2, Palette.PropCrateWood);
            Crate("Ba Lô Khách Lỡ Tàu", 37.4f, -106.4f, "food", 2, Palette.PropAwningWarm);
            Crate("Thùng Đồ Nghề Đường Sắt", -42f, -123.6f, "garage", 2, Palette.PropGasRed);
            Crate("Thùng Đồ Trạm Xe Buýt", 33.2f, -83.6f, "general", 2, Palette.PropCrateWood);
            // shops
            Crate("Tủ Thuốc Bến Sắt", -50.4f, -43.7f, "meds", 3, Palette.HeroCream);
            Crate("Hộp Thuốc Sau Quầy", -38.6f, -43.7f, "meds", 2, Palette.HeroCream);
            Crate("Tủ Đồ Hộp Tạp Hóa", -29.4f, -43.7f, "food", 3, Palette.PropAwningSage);
            Crate("Thùng Hàng Tạp Hóa", -14.6f, -43.7f, "general", 2, Palette.PropCrateWood);
            Crate("Tủ Đồ Nghề Kim Khí", 13.7f, -42.7f, "garage", 3, Palette.PropGasRed);
            Crate("Thùng Phụ Tùng Kim Khí", 29.3f, -42.7f, "garage", 2, Palette.PropGasRed);
            Crate("Thùng Đồ Quán Ăn", 52.6f, -43.4f, "food", 2, Palette.PropCrateWood);
            // goods depot: the only wires and chips of this part of the town, behind three guards
            Crate("Hòm Súng Kho Hàng #1", 71f, -29.6f, "weapon", 3, Palette.GearOlive, true);
            Crate("Hòm Súng Kho Hàng #2", 99f, -29.6f, "weapon", 3, Palette.GearOlive, true);
            Crate("Tủ Linh Kiện Kho Hàng", 85f, -29.6f, "tech", 3, Palette.ArmorBlue);
            // goods yard and spur
            Crate("Thùng Phế Liệu Bãi Hàng", 53.4f, -100.6f, "scrap", 3, Palette.PropCrateWood);
            Crate("Hòm Đạn Chốt Cần Trục", 94f, -74.6f, "weapon", 2, Palette.GearOlive, true);
            Crate("Kiện Hàng Trong Container", 110f, -75.6f, "general", 3, Palette.PropCrateWood);
            Crate("Kiện Hàng Rơi Khỏi Toa", 126.4f, -33f, "garage", 3, Palette.PropCrateWood);
            // supermarket
            Crate("Hàng Khuyến Mãi Quên Dọn", -30f, 5.6f, "food", 2, Palette.PropAwningWarm);
            Crate("Thùng Hàng Trước Cửa Cuốn", 22f, 5.6f, "general", 2, Palette.PropCrateWood);

            void Loose(string id, float x, float z, string pool, float y = 0.2f, float chance = 0.78f) => Find(root, id, x, z, pool, y, chance);
            Loose("cloth", -40f, -109f, "general");
            Loose("old_watch", 14.1f, -101.5f, "motel", 1.24f);
            Loose("energy_drink", -9f, -94.4f, "food");
            Loose("tape", -23f, -97f, "general");
            Loose("warm_milk", -12f, -119.6f, "food");
            Loose("wrench", 26f, -123.6f, "garage");
            Loose("metal_pipe", 66f, -124f, "garage");
            Loose("screw", 92f, -123.2f, "general");
            Loose("cloth", -52f, -84f, "general");
            Loose("bandage", -40.7f, -50.4f, "meds", 1.24f);
            Loose("painkiller", -42f, -46f, "meds");
            Loose("fish_can", -22f, -47.4f, "food");
            Loose("mre_pack", -28f, -50.6f, "food");
            Loose("spark_plug", 21f, -47f, "garage");
            Loose("car_battery", 27.2f, -52f, "garage", 0.2f, 0.9f);
            Loose("fish_can", 43f, -47.6f, "food");
            Loose("wood", 12f, -38f, "general");
            Loose("gunpowder", 78f, -39f, "weapon");
            Loose("gunpowder", 96f, -49.6f, "weapon");
            Loose("fuel_can", 88f, -108.6f, "garage", 0.2f, 0.9f);
            Loose("metal_pipe", 72f, -78f, "garage");
            Loose("wood", 126f, -88f, "general");
            Loose("warm_milk", -8f, 5f, "food");
            Loose("tape", 109f, -30f, "garage");

            LootMart(root);
            LootQuarry(root);
            LootSite(root);
            LootSchool(root);
            LootTubes(root);
            LootPower(root);
            LootMarket(root);
            LootWorks(root);

            void Extract(string id, string name, float x, float z, float time = 10f, bool crowbar = false)
                => ScrappawSetupEditor.MakeExtract(root, id, name, BenSatLayout.At(x, z, 0.05f), time, crowbar, false, crowbar);
            Extract("G1", "G1: Cống Bãi Hàng Ga", 121f, -100f);
            Extract("G2", "G2: Cống Đường Ray Đông Bắc", 124f, 128f);
            Extract("G3", "G3: Cống Đáy Mỏ Đá", -127f, -121f, 7f, true);
            ScrappawSetupEditor.MakeExtract(root, "G4", "G4: Xe Tải Chợ Ngầm", BenSatLayout.At(BenSatLayout.TruckExit.x, BenSatLayout.TruckExit.y, 0.05f), 9f, false, true, true);
            MakeSecrets(root);
        }

        // ------------------------------------------------------------------ tools

        /// <summary>Straight wall along X or Z with openings in it, each with its wooden frame. The line is its middle.</summary>
        private static void Run(bool alongX, float line, float from, float to, Material body, params (float at, float wide)[] gaps)
        {
            const float high = 3.4f, half = 0.25f;
            float a = from;
            foreach (var (at, wide) in gaps)
            {
                Part(a, at - wide * 0.5f);
                Doorway(alongX ? at : line, alongX ? line : at, alongX ? 0f : 90f, wide, half * 2f);
                a = at + wide * 0.5f;
            }
            Part(a, to);
            void Part(float p, float q)
            {
                if (alongX) MotelWall(p, q, line - half, line + half, high, body, _piers);
                else MotelWall(line - half, line + half, p, q, high, body, _piers);
            }
        }

        /// <summary>Distance of the piers on the walls of the house at hand. Wide where they would stand in front of its windows.</summary>
        private static float _piers = 4.6f;

        /// <summary>The four outer walls of a house without a roof, on the inside of its outline, and its floor.</summary>
        private static void Hall(Rect r, Material body, Material floor, (float, float)[] south, (float, float)[] north, (float, float)[] west = null, (float, float)[] east = null)
        {
            const float half = 0.25f;
            var none = new (float, float)[0];
            Put(r.center.x, r.center.y).Box(floor, new Vector3(0f, PadTop + 0.008f, 0f), new Vector3(r.width - 0.4f, 0.03f, r.height - 0.4f), 0f);
            Run(true, r.yMin + half, r.xMin, r.xMax, body, south ?? none);
            Run(true, r.yMax - half, r.xMin, r.xMax, body, north ?? none);
            Run(false, r.xMin + half, r.yMin + half * 2f, r.yMax - half * 2f, body, west ?? none);
            Run(false, r.xMax - half, r.yMin + half * 2f, r.yMax - half * 2f, body, east ?? none);
        }

        /// <summary>Painted board on two short irons, tipped up to the camera.</summary>
        private static void HangSign(Material face, float x, float y, float z, float w, float foot, float ratio = 160f / 768f)
        {
            Quaternion tilt = Quaternion.Euler(30f, 0f, 0f);
            PropKit k = Put(x, z);
            k.Box(_woodDark, new Vector3(0f, y, 0f), new Vector3(w + 0.16f, w * ratio + 0.12f, 0.08f), 0.02f, tilt);
            k.Picture(face, new Vector3(0f, y, 0f) + tilt * new Vector3(0f, 0f, -0.045f), w, w * ratio, tilt);
            foreach (float s in new[] { -0.38f, 0.38f }) k.Cyl(_dark, new Vector3(s * w, foot, 0.2f), new Vector3(s * w, y, 0.06f), 0.04f, -1f, 7);
        }

        /// <summary>A model that turns thin when it hides the cat or an enemy.</summary>
        private static void Cover(string name, PropKit k, Vector3 center, Vector3 size)
        {
            Covers.Add(k.Build(name, _room, _meshes).transform);
            Volumes.Add(new Bounds(center, size));
        }

        private static void Prop(System.Action<PropKit> model, float x, float z, float yaw, Vector3 size, float lift = 0f)
        {
            model(Put(x, z, yaw, lift));
            Block(x, z, size.x, size.y, size.z, yaw);
        }

        // Things that are used again and again
        private static readonly Vector3 CarSize = new Vector3(2.4f, 1.5f, 4.8f), VanSize = new Vector3(2.4f, 1.9f, 5.6f), TruckSize = new Vector3(2.86f, 3f, 9f), BoxSize = new Vector3(3.2f, 3f, 8.8f);
        private static void Parked(float x, float z, float yaw, Material paint, bool wreck = false) => Prop(k => Car(k, paint, wreck), x, z, yaw, CarSize);
        private static void ParkedVan(float x, float z, float yaw, Material paint) => Prop(k => Van(k, paint), x, z, yaw, VanSize);
        private static void ParkedTruck(float x, float z, float yaw) => Prop(Truck, x, z, yaw, TruckSize);
        private static void Box(float x, float z, float yaw, Material paint) => Prop(k => Container(k, paint), x, z, yaw, BoxSize);
        private static void Rack(float x, float z, float yaw) => Prop(StorageRack, x, z, yaw, new Vector3(6.48f, 2.6f, 1.48f), 1.3f);
        private static void Shelf(float x, float z, float yaw) => Prop(StoreShelf, x, z, yaw, new Vector3(7f, 2f, 1.1f), 1f);
        private static void Checkout(float x, float z, float yaw) => Prop(CheckoutDesk, x, z, yaw, new Vector3(3.2f, 1.16f, 1.4f), 0.58f);
        private static void Bin(float x, float z, float yaw, Material paint) => Prop(k => Dumpster(k, paint), x, z, yaw, new Vector3(2.4f, 1.3f, 1.5f));
        private static void Barrier(float x, float z, float yaw) => Prop(JerseyBarrier, x, z, yaw, new Vector3(3.4f, 1.05f, 0.74f));
        private static void Drinks(float x, float z, Material paint)
        {
            Prop(k => VendingMachine(k, paint), x, z, 0f, new Vector3(1.6f, 2.4f, 1.4f), 1.2f);
            PointLight("Glow_Vending", new Vector3(x, 1.4f, z - 1.8f), Palette.CatnipPurple, 5f, 7f);
        }
        private static void Bike(float x, float z, float yaw, Material paint)
        {
            Motorbike(new Vector3(x, PadTop, z), yaw, paint);
            Block(x, z, 0.7f, 1.1f, 1.9f, yaw);
        }
        private static void Barrels(float x, float z, bool three = true)
        {
            if (three) Drums((x - 0.42f, z - 0.3f), (x + 0.42f, z - 0.25f), (x, z + 0.42f));
            else Drums((x - 0.42f, z), (x + 0.42f, z));
            Block(x, z, 1.65f, 1f, three ? 1.6f : 0.8f);
        }
        private static void TyrePile(float x, float z, int high = 3)
        {
            Tyres(x, z, high);
            Block(x, z, 1.1f, 0.36f * high, 1.1f);
        }
        private static void TreeBox(float x, float z)
        {
            Planter(x, z);
            Tree(x, z, 0.86f, 0.5f);
        }
        private static void Lamp(float x, float z, float toX, float toZ) => LampPost(new Vector3(x, 0f, z), new Vector3(toX, 4.3f, toZ));
    }
}
#endif
