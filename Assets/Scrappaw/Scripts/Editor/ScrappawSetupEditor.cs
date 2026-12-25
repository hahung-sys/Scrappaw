#if UNITY_EDITOR
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;
using Scrappaw.UI;

namespace Scrappaw.Editor
{
    /// <summary>
    /// Map 1 Builder ("Khu Hẻm Chợ Cũ" — 250 x 215m, edges in HemChoCuLayout):
    /// 9 detailed architectural districts, full cross-avenue street network & tactical street cover,
    /// sealed Bunker Blast Door, Locked VIP Vault Door, Substation Power Generator wired to E4,
    /// enterable open-top buildings & cargo container, 7 vehicles + forklift + hydraulic lift,
    /// 35 specialized loot containers + 45 district-aware loose pickups, 4 dynamic beacon extracts,
    /// and automatic NavMeshSurface baking for smart AI patrol & combat pathfinding!
    /// </summary>
    public static class ScrappawSetupEditor
    {
        [MenuItem("SCRAPPAW/1. Build Playable Prototype Scene (Hem Cho Cu)")]
        public static void BuildPrototypeScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Light sun = SetupLightingAndVolume();
            GameObject mapRoot = BuildExpandedDistrictGeometry(out GameObject doorBlockers);
            BunkerBuilder.Build(mapRoot.transform, sun, doorBlockers);
            BuildManagersAndCamera();
            BuildPlayerAndTurtle();
            BuildLootPickupsInteractablesAndExtracts();
            BuildEnemies();
            BuildLanterns(mapRoot.transform); // after the rest: poles look for free ground between everything else
            var ambience = Object.FindFirstObjectByType<BunkerAmbience>();
            ambience.streets = DistrictBuilder.Build(mapRoot.transform);

            System.IO.Directory.CreateDirectory("Assets/Scrappaw/Scenes");
            string path = "Assets/Scrappaw/Scenes/HemChoCu.unity";
            EditorSceneManager.SaveScene(scene, path);

            // Bake NavMesh on static map architecture after scene path exists so NavMeshData saves cleanly
            var navSurface = mapRoot.AddComponent<NavMeshSurface>();
            navSurface.collectObjects = CollectObjects.Children;
            navSurface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            navSurface.BuildNavMesh();
            // Bake the sealed raid layout. The saved scene opens in the bunker.
            doorBlockers.SetActive(false);
            ambience.wingColliders.SetActive(true);

            // Keep the baked data in its own asset: embedding it forces the whole scene file to binary.
            const string navPath = "Assets/Scrappaw/Scenes/HemChoCu_NavMesh.asset";
            AssetDatabase.DeleteAsset(navPath);
            AssetDatabase.CreateAsset(navSurface.navMeshData, navPath);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, path);
            RaidScenes.Register();
            AssetDatabase.SaveAssets();
            Debug.Log("[SCRAPPAW] Built Map 1 + Baked NavMesh at " + path + " — Press PLAY!");
        }

        private static Light SetupLightingAndVolume()
        {
            Light sun = MakeDuskSun();
            RenderSettings.customReflectionTexture = BuildDuskReflection();

            MakeDuskVolume("Assets/Scrappaw/Settings/HemChoCu_Volume.asset");
            return sun;
        }

        internal static void MakeDuskVolume(string profilePath)
        {
            var volGo = new GameObject("GlobalVolume_Dusk");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);
            var bloom = profile.Add<Bloom>(true);
            bloom.intensity.Override(0.32f);
            bloom.threshold.Override(1.05f);
            var vig = profile.Add<Vignette>(true);
            vig.intensity.Override(0.22f);
            var colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.saturation.Override(10f);
            colorAdj.contrast.Override(6f);

            System.IO.Directory.CreateDirectory("Assets/Scrappaw/Settings");
            if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath) != null)
                AssetDatabase.DeleteAsset(profilePath);
            AssetDatabase.CreateAsset(profile, profilePath);
            // Overrides are separate objects: without this they are saved as null references.
            foreach (var component in profile.components)
                AssetDatabase.AddObjectToAsset(component, profile);
            AssetDatabase.SaveAssets();
            vol.sharedProfile = profile; // 'profile' is a runtime-only instance and is not serialized
        }

        /// <summary>Sun, ambient light and fog of the evening after the rain, the same on every map.</summary>
        internal static Light MakeDuskSun()
        {
            var sunGo = new GameObject("Sun_DuskKey");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = Palette.DuskSun;
            sun.intensity = 1.9f;
            sun.shadowStrength = 0.82f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(42f, -35f, 0f);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Palette.DuskSky;
            RenderSettings.ambientEquatorColor = Palette.DuskHorizon;
            RenderSettings.ambientGroundColor = Palette.DuskGround;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = Palette.DuskFog;
            RenderSettings.fogStartDistance = 40f;
            RenderSettings.fogEndDistance = 138f;

            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            return sun;
        }

        /// <summary>Evening sky for reflections in puddles, glass and car paint. The sky itself is never on screen.</summary>
        private static Cubemap BuildDuskReflection()
        {
            const int size = 64;
            var cube = new Cubemap(size, TextureFormat.RGBAHalf, true);
            Vector3 toSun = Quaternion.Euler(42f, -35f, 0f) * Vector3.back;
            for (int f = 0; f < 6; f++)
            {
                var face = (CubemapFace)f;
                var px = new Color[size * size];
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float u = (x + 0.5f) / size * 2f - 1f, v = 1f - (y + 0.5f) / size * 2f;
                        Vector3 d;
                        switch (face)
                        {
                            case CubemapFace.PositiveX: d = new Vector3(1f, v, -u); break;
                            case CubemapFace.NegativeX: d = new Vector3(-1f, v, u); break;
                            case CubemapFace.PositiveY: d = new Vector3(u, 1f, -v); break;
                            case CubemapFace.NegativeY: d = new Vector3(u, -1f, v); break;
                            case CubemapFace.PositiveZ: d = new Vector3(u, v, 1f); break;
                            default: d = new Vector3(-u, v, -1f); break;
                        }
                        d.Normalize();
                        Color c = d.y < 0f
                            ? Color.Lerp(Palette.DuskHorizon.linear * 0.35f, Palette.DuskGround.linear * 0.3f, -d.y * 4f)
                            : Color.Lerp(Palette.DuskGlow.linear * 1.1f, Palette.DuskZenith.linear * 2.2f, Mathf.Pow(d.y, 0.55f));
                        float cloud = Mathf.PerlinNoise(d.x * 3.1f + 5f, d.z * 6.3f + 9f) * 0.7f + Mathf.PerlinNoise(d.x * 9f + 2f, d.z * 15f + 4f) * 0.3f;
                        if (d.y > 0f) c = Color.Lerp(c, Palette.DuskGlow.linear * 1.5f, Mathf.Clamp01((cloud - 0.45f) * 3.2f) * 0.75f);
                        float glow = Mathf.Pow(Mathf.Clamp01(Vector3.Dot(d, toSun)), 14f);
                        c += Palette.DuskSun.linear * glow * 1.6f;
                        c.a = 1f;
                        px[y * size + x] = c;
                    }
                cube.SetPixels(px, face);
            }
            cube.Apply(true);
            cube.SmoothEdges(2);
            const string path = "Assets/Scrappaw/Settings/HemChoCu_DuskReflection.cubemap";
            System.IO.Directory.CreateDirectory("Assets/Scrappaw/Settings");
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(cube, path);
            return cube;
        }

        private static GameObject BuildExpandedDistrictGeometry(out GameObject doorBlockers)
        {
            var mapGo = new GameObject("Map_HemChoCu");
            var map = mapGo.transform;
            var hazards = new GameObject("Dynamic_Hazards").transform;

            Material matAsphalt = Palette.MakeToyMaterial(Palette.FloorAsphalt, 0.22f, 0f);
            Material matTile    = Palette.MakeToyMaterial(Palette.FloorTile, 0.28f, 0f);
            Material matBunker  = Palette.MakeToyMaterial(Palette.FloorBunker, 0.30f, 0.05f);
            Material matWall    = Palette.MakeToyMaterial(Palette.WallCream, 0.24f, 0f);
            Material matBrick   = Palette.MakeToyMaterial(Palette.WallBrick, 0.22f, 0f);
            Material matTrim    = Palette.MakeToyMaterial(Palette.WallTrim, 0.28f, 0.1f);
            Material matMetal   = Palette.MakeToyMaterial(Palette.PropMetalDark, 0.40f, 0.35f);
            Material matRoof    = Palette.MakeToyMaterial(Palette.RoofCorrugated, 0.32f, 0.2f);
            Material matWood    = Palette.MakeToyMaterial(Palette.PropCrateWood, 0.24f, 0.04f);
            Material matCont1   = Palette.MakeToyMaterial(Palette.PropContainer, 0.34f, 0.2f);
            Material matCont2   = Palette.MakeToyMaterial(Palette.PropContainer2, 0.34f, 0.2f);
            Material matOlive   = Palette.MakeToyMaterial(Palette.GearOlive, 0.34f, 0.2f);
            Material matAwnWarm = Palette.MakeToyMaterial(Palette.PropAwningWarm, 0.20f, 0f);
            Material matAwnSage = Palette.MakeToyMaterial(Palette.PropAwningSage, 0.20f, 0f);
            Material matStripe  = Palette.MakeToyMaterial(Palette.LanternAmber, 0.25f, 0f);
            Material matZebra   = Palette.MakeToyMaterial(Palette.HeroCream, 0.22f, 0f);

            // 1. Base Grounds & District Pavements
            MakeBox("Ground_Asphalt", map, new Vector3(-1f, -0.5f, 0f), new Vector3(182f, 1f, 184f), matAsphalt); // ends at the canal
            MakeBox("Ground_AsphaltWest", map, new Vector3(-109f, -0.5f, -9.5f), new Vector3(34f, 1f, 75f), matAsphalt);
            foreach (float side in new[] { -1f, 1f }) MakeBox("Ground_AsphaltNorth", map, new Vector3(side * 56f, -0.5f, 108.5f), new Vector3(68f, 1f, 33f), matAsphalt); // houses stand between the two
            MakeBox("Floor_SouthBunker", map, new Vector3(0f, 0.02f, -75f), new Vector3(40f, 0.06f, 22f), matBunker);
            MakeBox("Floor_EntryPlaza", map, new Vector3(0f, 0.01f, -46f), new Vector3(36f, 0.04f, 24f), matTile);
            MakeBox("Floor_CentralMarket", map, new Vector3(0f, 0.015f, -6f), new Vector3(56f, 0.05f, 44f), matTile);
            MakeBox("Floor_DinerPad", map, new Vector3(-56f, 0.015f, -10f), new Vector3(38f, 0.05f, 38f), matTile);
            MakeBox("Floor_GarageConcrete", map, new Vector3(-55f, 0.015f, 42f), new Vector3(44f, 0.05f, 46f), matBunker);
            MakeBox("Floor_WarehouseDock", map, new Vector3(0f, 0.02f, 46f), new Vector3(48f, 0.06f, 42f), matBunker);
            MakeBox("Floor_TechDistrict", map, new Vector3(54f, 0.015f, 42f), new Vector3(42f, 0.05f, 44f), matTile);
            MakeBox("Floor_ContainerYard", map, new Vector3(56f, 0.015f, -14f), new Vector3(42f, 0.05f, 48f), matBunker);

            // Road lane markings (North-South & East-West avenues) + Zebra Crosswalks
            for (int i = -60; i <= 108; i += 12)
            {
                MakeNoColBox("RoadDash_W", map, new Vector3(-31f, 0.02f, i), new Vector3(0.35f, 0.02f, 4.5f), matStripe);
                MakeNoColBox("RoadDash_E", map, new Vector3(31f, 0.02f, i), new Vector3(0.35f, 0.02f, 4.5f), matStripe);
            }
            for (int i = -108; i <= 72; i += 12)
            {
                MakeNoColBox("RoadDash_S", map, new Vector3(i, 0.02f, HemChoCuLayout.StreetSouth), new Vector3(4.5f, 0.02f, 0.35f), matStripe);
                MakeNoColBox("RoadDash_N", map, new Vector3(i, 0.02f, HemChoCuLayout.StreetNorth), new Vector3(4.5f, 0.02f, 0.35f), matStripe);
            }
            MakeCrosswalk(map, new Vector3(-31f, 0.022f, -26f), true, matZebra);
            MakeCrosswalk(map, new Vector3(31f, 0.022f, -26f), true, matZebra);
            MakeCrosswalk(map, new Vector3(-31f, 0.022f, 15f), true, matZebra);
            MakeCrosswalk(map, new Vector3(31f, 0.022f, 15f), true, matZebra);

            // Street tactical cover: Bus stop, concrete jersey barriers & dumpsters
            MakeBusStop(map, new Vector3(-34.5f, 0f, -2f), matMetal, matRoof, matAwnWarm);
            MakeDumpster(map, new Vector3(-35f, 0f, -24f), 0f, matOlive, matMetal);
            MakeDumpster(map, new Vector3(35f, 0f, 8f), 90f, matCont1, matMetal);
            MakeDumpster(map, new Vector3(-73f, 0f, -22f), 0f, matCont2, matMetal);
            MakeJerseyBarrier(map, new Vector3(-28f, 0f, -34f), 20f, matBunker, matStripe);
            MakeJerseyBarrier(map, new Vector3(28f, 0f, -33f), -18f, matBunker, matStripe);
            MakeJerseyBarrier(map, new Vector3(-28f, 0f, 22f), -12f, matBunker, matStripe);
            MakeJerseyBarrier(map, new Vector3(29f, 0f, 21f), 15f, matBunker, matStripe);

            // Walls around the map and between the old quarter and the station
            foreach (MapLineDef w in HemChoCuLayout.Walls)
            {
                Vector2 mid = (w.from + w.to) * 0.5f, run = w.to - w.from;
                MakeBox("Perimeter_" + w.name, map, new Vector3(mid.x, 2.2f, mid.y), new Vector3(Mathf.Max(2f, Mathf.Abs(run.x)), 4.4f, Mathf.Max(2f, Mathf.Abs(run.y))), matWall);
            }

            // 2. South Bunker Walls & Sealed Blast Door Frame (Z = -64)
            MakeBox("Bunker_WallL", map, new Vector3(-12.5f, 1.8f, -64f), new Vector3(17f, 3.6f, 1.4f), matTrim);
            MakeBox("Bunker_WallR", map, new Vector3(12.5f, 1.8f, -64f), new Vector3(17f, 3.6f, 1.4f), matTrim);
            doorBlockers = new GameObject("Bunker_DoorBlockers");
            doorBlockers.transform.SetParent(map, false);
            BuildBunkerSide(map, doorBlockers.transform, "Bunker_SideW", -20.5f,
                BunkerBuilder.WestDoorSouth, BunkerBuilder.WestDoorNorth, matTrim);
            BuildBunkerSide(map, doorBlockers.transform, "Bunker_SideE", 20.5f,
                BunkerBuilder.EastDoorSouth, BunkerBuilder.EastDoorNorth, matTrim);
            // Blast door bulkhead (solid so raid & bunker stay cleanly separated)
            MakeBox("Bunker_BlastBulkhead", map, new Vector3(0f, 1.8f, -64f), new Vector3(8.2f, 3.6f, 1.1f), matMetal);
            MakeBox("Bunker_BlastHeader", map, new Vector3(0f, 3.75f, -64f), new Vector3(9.4f, 0.5f, 1.8f), matStripe);

            // 3. Zone 1: Entry Courtyard & Guard Checkpoint (Z = -54 .. -34)
            MakeBox("GuardBooth_W", map, new Vector3(-11f, 1.4f, -46f), new Vector3(4.2f, 2.8f, 4.2f), matBrick);
            MakeBox("GuardBooth_Window", map, new Vector3(-8.85f, 1.65f, -46f), new Vector3(0.15f, 1.0f, 2.2f), Palette.MakeToyMaterial(Palette.ShadowSlate, 0.7f, 0.2f));
            MakeBox("GuardBooth_Roof", map, new Vector3(-11f, 2.95f, -46f), new Vector3(5.0f, 0.3f, 5.0f), matRoof);
            MakeBox("GateBarrier_Post", map, new Vector3(-8.4f, 0.7f, -46f), new Vector3(0.6f, 1.4f, 0.6f), matMetal);
            MakeBox("GateBarrier_Arm", map, new Vector3(-3.5f, 1.1f, -46f), new Vector3(9.5f, 0.22f, 0.25f), matStripe);
            MakeSandbagLine(map, new Vector3(9f, 0f, -44f), 4, matWood);
            MakeSandbagLine(map, new Vector3(-4f, 0f, -36f), 3, matWood);
            MakePalletStack(map, new Vector3(-16f, 0f, -38f), matWood);
            MakePalletStack(map, new Vector3(15f, 0f, -37f), matWood);
            MakeDirectionSignpost(map, new Vector3(4.8f, 0f, -50f), matMetal, matAwnWarm, matAwnSage);

            // 4. Zone 2: Central Night Market (10 Detailed Stalls + Clock Tower + Cash Booth)
            MakeBox("Market_MonumentBase", map, new Vector3(0f, 0.6f, -6f), new Vector3(3.8f, 1.2f, 3.8f), matTrim);
            MakeBox("Market_ClockPillar", map, new Vector3(0f, 2.6f, -6f), new Vector3(1.3f, 3.4f, 1.3f), matBrick);
            Material clockFaceMat = Palette.MakeToyMaterial(Palette.HeroCream, 0.3f, 0f, Palette.LanternAmber * 0.45f);
            MakeNoColBox("ClockFace_S", map, new Vector3(0f, 3.6f, -6.68f), new Vector3(0.85f, 0.85f, 0.08f), clockFaceMat);
            MakeNoColBox("ClockFace_N", map, new Vector3(0f, 3.6f, -5.32f), new Vector3(0.85f, 0.85f, 0.08f), clockFaceMat);
            MakeBox("Market_CashCounter", map, new Vector3(3.8f, 0.55f, -6f), new Vector3(1.8f, 1.1f, 2.6f), matWood);

            Vector3[] stallPositions = {
                new Vector3(-16f, 0f, -20f), new Vector3(16f, 0f, -20f),
                new Vector3(-16f, 0f, -10f), new Vector3(16f, 0f, -10f),
                new Vector3(-16f, 0f, 1f),   new Vector3(16f, 0f, 1f),
                new Vector3(-16f, 0f, 11f),  new Vector3(16f, 0f, 11f),
                new Vector3(-7f, 0f, -16f),  new Vector3(7f, 0f, 7f)
            };
            for (int i = 0; i < stallPositions.Length; i++)
                MakeDetailedStall(map, stallPositions[i], i % 2 == 0 ? matAwnWarm : matAwnSage, matTrim, matWood, matStripe);

            MakeHandcart(map, new Vector3(-8f, 0f, -3f), 28f, matWood, matMetal);
            MakeHandcart(map, new Vector3(9f, 0f, -17f), -40f, matWood, matMetal);

            // 5. Zone 3: West Street Diner & Convenience Store (Enterable Room X = -72..-40, Z = -26..6)
            BuildRoomWithDoorway(map, "Diner", new Vector3(-56f, 0f, -10f), 26f, 24f, 3.4f, matWall, matTrim, doorOnEast: true);
            // Glowing Diner Entrance Signboard
            Material dinerNeon = Palette.MakeToyMaterial(Palette.PropAwningWarm, 0.4f, 0f, Palette.LanternAmber * 1.4f);
            MakeBox("Diner_SignArch", map, new Vector3(-42.6f, 3.65f, -10f), new Vector3(0.5f, 0.75f, 5.2f), dinerNeon);
            // Diner interior kitchen counter, dining booths, store shelf & checkout
            MakeBox("Diner_KitchenCounter", map, new Vector3(-63.5f, 0.6f, -10f), new Vector3(2.2f, 1.2f, 14f), matMetal);
            MakeBox("Diner_CheckoutDesk", map, new Vector3(-46.5f, 0.58f, -18.5f), new Vector3(3.2f, 1.16f, 1.4f), matTrim);
            MakeBox("Diner_StoreShelf", map, new Vector3(-56f, 1.0f, 0.2f), new Vector3(7.0f, 2.0f, 1.1f), matTrim);
            MakeDinerTable(map, new Vector3(-52f, 0f, -15.5f), matWood, matTrim);
            MakeDinerTable(map, new Vector3(-52f, 0f, -6.5f), matWood, matTrim);
            MakeBox("VendingMachine_1", map, new Vector3(-42f, 1.2f, 3.5f), new Vector3(1.6f, 2.4f, 1.4f), Palette.MakeToyMaterial(Palette.DangerCoral, 0.45f, 0.2f, Palette.DangerCoral * 0.35f));
            MakeBox("VendingMachine_2", map, new Vector3(-42f, 1.2f, 1.4f), new Vector3(1.6f, 2.4f, 1.4f), Palette.MakeToyMaterial(Palette.ArmorBlue, 0.45f, 0.2f, Palette.ArmorBlue * 0.35f));
            // Outdoor patio tables south of Diner
            MakeDinerTable(map, new Vector3(-50f, 0f, -26f), matAwnWarm, matMetal);

            // 6. Zone 4: NW Parking Lot & Mechanic Garage (X = -76..-34, Z = 20..65)
            MakeBox("Garage_BackWall", map, new Vector3(-56f, 1.9f, 62f), new Vector3(34f, 3.8f, 1.2f), matBrick);
            MakeBox("Garage_SideW", map, new Vector3(-72.5f, 1.9f, 54f), new Vector3(1.2f, 3.8f, 17f), matBrick);
            MakeBox("Garage_DividerPillar", map, new Vector3(-56f, 1.9f, 54f), new Vector3(0.9f, 3.8f, 0.9f), matMetal);
            MakeBox("Garage_CanopyRoof", map, new Vector3(-56f, 3.9f, 57.5f), new Vector3(35f, 0.35f, 10f), matRoof);
            MakeBox("Garage_WorkBench1", map, new Vector3(-64f, 0.6f, 60f), new Vector3(7f, 1.2f, 1.6f), matMetal);
            MakeBox("Garage_WorkBench2", map, new Vector3(-48f, 0.6f, 60f), new Vector3(7f, 1.2f, 1.6f), matMetal);
            // Hydraulic 2-post car lift & Tire Stacks
            MakeBox("HydraulicLift_PostL", map, new Vector3(-66.2f, 1.5f, 52f), new Vector3(0.45f, 3.0f, 0.45f), matStripe);
            MakeBox("HydraulicLift_PostR", map, new Vector3(-61.8f, 1.5f, 52f), new Vector3(0.45f, 3.0f, 0.45f), matStripe);
            MakeTireStack(map, new Vector3(-58f, 0f, 44f));
            MakeTireStack(map, new Vector3(-41f, 0f, 48f));
            MakeTireStack(map, new Vector3(-71f, 0f, 38f));

            // 7 Multi-Part Vehicles (Cars, Vans & Cargo Box Truck near NW Dock)
            MakeVehicle(map, new Vector3(-64f, 0f, 52f), 0f, matCont2, isVan: false);
            MakeVehicle(map, new Vector3(-48f, 0f, 51f), -8f, matCont1, isVan: true);
            MakeVehicle(map, new Vector3(-66f, 0f, 32f), 85f, Palette.MakeToyMaterial(Palette.WallCream, 0.4f, 0.2f), isVan: false);
            MakeVehicle(map, new Vector3(-45f, 0f, 34f), 2f, matOlive, isVan: true);
            MakeVehicle(map, new Vector3(-36f, 0f, 22f), -32f, matMetal, isVan: false);
            MakeVehicle(map, new Vector3(-22f, 0f, -34f), 74f, matCont1, isVan: false);
            MakeCargoTruck(map, new Vector3(-68f, 0f, 70f), 18f, matCont1, matWall);

            // 7. Zone 5: North-Central Boss Warehouse Compound ("Kho Hàng Sau Chợ", X = -24..24, Z = 26..66)
            MakeBox("Wh_West", map, new Vector3(-22f, 2.1f, 46f), new Vector3(1.5f, 4.2f, 38f), matBrick);
            MakeBox("Wh_East", map, new Vector3(22f, 2.1f, 46f), new Vector3(1.5f, 4.2f, 38f), matBrick);
            MakeBox("Wh_North", map, new Vector3(0f, 2.1f, 65f), new Vector3(45.5f, 4.2f, 1.5f), matBrick);
            MakeBox("Wh_SouthL", map, new Vector3(-14.5f, 2.1f, 27f), new Vector3(16f, 4.2f, 1.5f), matBrick);
            MakeBox("Wh_SouthR", map, new Vector3(14.5f, 2.1f, 27f), new Vector3(16f, 4.2f, 1.5f), matBrick);
            // VIP Vault Divider with 2.6m central doorway (sealed by LockedDoor!)
            MakeBox("Wh_VaultL", map, new Vector3(-11.8f, 1.9f, 55f), new Vector3(19.4f, 3.8f, 1.3f), matTrim);
            MakeBox("Wh_VaultR", map, new Vector3(11.8f, 1.9f, 55f), new Vector3(19.4f, 3.8f, 1.3f), matTrim);
            MakeBox("Wh_VaultHeader", map, new Vector3(0f, 3.45f, 55f), new Vector3(4.2f, 0.7f, 1.5f), matStripe);
            MakeBox("Wh_CommandDesk", map, new Vector3(6.5f, 0.58f, 60.5f), new Vector3(3.6f, 1.16f, 1.6f), matWood);

            MakeIndustrialShelf(map, new Vector3(-13f, 0f, 38f), matMetal, matWood);
            MakeIndustrialShelf(map, new Vector3(13f, 0f, 38f), matMetal, matWood);
            MakeIndustrialShelf(map, new Vector3(-13f, 0f, 47f), matMetal, matWood);
            MakeIndustrialShelf(map, new Vector3(13f, 0f, 47f), matMetal, matWood);
            MakeSandbagLine(map, new Vector3(0f, 0f, 34f), 5, matWood);
            MakeForklift(map, new Vector3(-6.5f, 0f, 23f), 25f, matStripe, matMetal);

            // 8. Zone 6: NE Electronics Shop & Server Substation (X = 34..76, Z = 22..64)
            BuildRoomWithDoorway(map, "TechShop", new Vector3(55f, 0f, 44f), 28f, 26f, 3.5f, matWall, matMetal, doorOnEast: false);
            Material serverGlow = Palette.MakeToyMaterial(Palette.BossBlack, 0.5f, 0.5f, Palette.ArmorBlue * 0.75f);
            for (int i = 0; i < 4; i++)
                MakeBox($"ServerRack_{i}", map, new Vector3(48.5f + i * 4.5f, 1.3f, 52f), new Vector3(1.8f, 2.6f, 1.4f), serverGlow);

            MakeBox("Tech_Workbench", map, new Vector3(60f, 0.6f, 36f), new Vector3(9f, 1.2f, 1.8f), matMetal);
            MakeBox("Tech_Monitor1", map, new Vector3(58.5f, 1.45f, 36.4f), new Vector3(1.2f, 0.7f, 0.15f), serverGlow);
            MakeBox("Tech_Monitor2", map, new Vector3(61.5f, 1.45f, 36.4f), new Vector3(1.2f, 0.7f, 0.15f), serverGlow);
            // Substation Transformer Yard outside SW corner of Tech Shop
            MakeBox("Substation_Pad", map, new Vector3(40f, 0.08f, 25f), new Vector3(10f, 0.16f, 9f), matTrim);
            MakeBox("Transformer_Unit", map, new Vector3(38.2f, 1.4f, 23.2f), new Vector3(3.6f, 2.8f, 2.8f), matMetal);
            MakeBox("Transformer_CoilA", map, new Vector3(37.4f, 3.1f, 23.2f), new Vector3(0.55f, 0.9f, 0.55f), matCont2);
            MakeBox("Transformer_CoilB", map, new Vector3(39.0f, 3.1f, 23.2f), new Vector3(0.55f, 0.9f, 0.55f), matCont2);

            // 9. Zone 7: SE Shipping Container Maze (X = 34..78, Z = -38..12)
            MakeShippingContainer(map, new Vector3(44f, 0f, -26f), 0f, matCont1);
            MakeOpenWalkInContainer(map, new Vector3(56f, 0f, -24f), 8f, matCont2, matWood);
            MakeShippingContainer(map, new Vector3(68f, 0f, -28f), -5f, matCont1);
            MakeShippingContainer(map, new Vector3(45f, 0f, -8f), 90f, matCont2);
            MakeShippingContainer(map, new Vector3(64f, 0f, -6f), 0f, matOlive);
            MakeShippingContainer(map, new Vector3(46f, 0f, 8f), 0f, matCont1);
            MakeShippingContainer(map, new Vector3(66f, 0f, 9f), -20f, matCont2);
            // Stacked second-tier container on outer eastern edge for industrial silhouette
            MakeShippingContainer(map, new Vector3(68f, 3.15f, -28f), -2f, matOlive);
            MakePalletStack(map, new Vector3(54f, 0f, -12f), matWood);
            MakePalletStack(map, new Vector3(37f, 0f, 0f), matWood);

            // 10. Petrol station and bus yard: only the ground here, DistrictBuilder.BuildStation puts up the rest
            MakeBox("Floor_StationForecourt", map, new Vector3(-107f, 0.015f, -5.75f), new Vector3(29f, 0.05f, 39.5f), matBunker);
            MakeBox("Floor_StationSouthYard", map, new Vector3(-105.5f, 0.015f, -39.9f), new Vector3(32f, 0.05f, 7.8f), matBunker);

            // The north: grounds of the boarding house and of the scrapyard, see BuildMotel and BuildScrapHill
            MakeBox("Floor_MotelYard", map, new Vector3(-62.5f, 0.015f, 105.5f), new Vector3(49f, 0.05f, 32.8f), matTile);
            MakeBox("Floor_ScrapHill", map, new Vector3(62.5f, 0.015f, 105.5f), new Vector3(49f, 0.05f, 32.8f), matBunker);
            DistrictBuilder.BuildEastGround(map);

            // 11. Explosive Propane Gas Barrels (parented outside NavMesh root + NavMeshObstacle so destroyed barrels free paths)
            Vector3[] barrels = {
                new Vector3(-5f, 0.65f, -12f), new Vector3(9f, 0.65f, 4f),
                new Vector3(-44f, 0.65f, -14f), new Vector3(-56f, 0.65f, 44f),
                new Vector3(-8f, 0.65f, 38f),  new Vector3(10f, 0.65f, 48f),
                new Vector3(46f, 0.65f, 36f),  new Vector3(56f, 0.65f, -16f),
                new Vector3(-26f, 0.65f, -32f), new Vector3(34f, 0.65f, 18f)
            };
            Material gasMat = Palette.MakeToyMaterial(Palette.PropGasRed, 0.35f, 0.2f);
            foreach (var pos in barrels)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                b.name = "GasBarrel";
                b.transform.SetParent(hazards);
                b.transform.position = pos;
                b.transform.localScale = new Vector3(0.85f, 0.65f, 0.85f);
                b.GetComponent<Renderer>().sharedMaterial = gasMat;
                b.AddComponent<GasBarrel>();
                var obs = b.AddComponent<NavMeshObstacle>();
                obs.shape = NavMeshObstacleShape.Capsule;
                obs.radius = 0.52f;
                obs.height = 1.3f;
                obs.carving = true;
            }
            // Petrol pumps blow up the same way, and take the other one on their island with them
            foreach (Vector3 pos in HemChoCuLayout.FuelPumps) MakeFuelPump(hazards, pos);

            return mapGo;
        }

        internal static void MakeFuelPump(Transform parent, Vector3 pos)
        {
            var pump = MakeBox("FuelPump", parent, pos + Vector3.up * 0.95f, new Vector3(0.9f, 1.9f, 0.7f), Palette.MakeToyMaterial(Palette.PropGasRed, 0.35f, 0.2f));
            pump.AddComponent<GasBarrel>();
            var obs = pump.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.size = Vector3.one;
            obs.carving = true;
        }

        private static void BuildBunkerSide(Transform map, Transform blockers, string name, float x,
            float doorSouth, float doorNorth, Material trim)
        {
            Segment(map, "_South", -88f, doorSouth);
            Segment(map, "_North", doorNorth, -64f);
            Segment(blockers, "_DoorBlocker", doorSouth, doorNorth);

            void Segment(Transform parent, string suffix, float south, float north)
            {
                MakeBox(name + suffix, parent, new Vector3(x, 1.8f, (south + north) * 0.5f),
                    new Vector3(1.4f, 3.6f, north - south), trim);
            }
        }

        /// <summary>
        /// 18 warm lamps for the raid map (the bunker has its own, see BunkerBuilder). Street lamps hang from a pole, lamps inside roofless buildings from a cable
        /// strung between the walls, so no bulb floats in the air.
        /// </summary>
        private static void BuildLanterns(Transform map)
        {
            Material metal = Palette.MakeToyMaterial(Palette.PropMetalDark, 0.40f, 0.35f);
            Material bulb = Palette.MakeToyMaterial(Palette.LanternAmber, 0.2f, 0f, Palette.LanternAmber * 2.2f);

            // Cables: wall-top anchor, lamp(s), wall-top anchor
            HangLampsOnCable(map, metal, bulb, new Vector3(-69f, 3.4f, -6f), new Vector3(-43f, 3.4f, -12.93f), new Vector3(-54f, 3.8f, -10f)); // Diner
            HangLampsOnCable(map, metal, bulb, new Vector3(-22f, 4.2f, 42f), new Vector3(22f, 4.2f, 42f), new Vector3(0f, 4.6f, 42f)); // Warehouse
            HangLampsOnCable(map, metal, bulb, new Vector3(-22f, 4.2f, 60f), new Vector3(22f, 4.2f, 60f), new Vector3(0f, 4.4f, 60f)); // VIP vault
            HangLampsOnCable(map, metal, bulb, new Vector3(41f, 3.5f, 47.5f), new Vector3(69f, 3.5f, 40.5f), new Vector3(55f, 3.8f, 44f)); // Tech shop

            // Bracket on the edge of the garage canopy, and a socket on top of the market clock tower
            MakeLamp(map, new Vector3(-56f, 4.2f, 52f), metal, bulb);
            MakeRod("Lantern_Post", map, new Vector3(-56f, 4.05f, 53.2f), new Vector3(-56f, 4.75f, 53.2f), 0.12f, metal);
            MakeRod("Lantern_Arm", map, new Vector3(-56f, 4.75f, 53.2f), new Vector3(-56f, 4.75f, 52f), 0.08f, metal);
            MakeLamp(map, new Vector3(0f, 4.6f, -6f), metal, bulb, hanging: false);
            MakeNoColBox("Lantern_Socket", map, new Vector3(0f, 4.36f, -6f), new Vector3(0.5f, 0.14f, 0.5f), metal);

            Vector3[] street = {
                new Vector3(0f, 4.4f, -46f),   new Vector3(-12f, 4.0f, -15f), new Vector3(12f, 4.0f, -15f),
                new Vector3(-12f, 4.0f, 6f),   new Vector3(12f, 4.0f, 6f),    new Vector3(-52f, 4.2f, 30f),
                new Vector3(54f, 4.4f, -16f),  new Vector3(-30f, 4.4f, 6f),   new Vector3(30f, 4.4f, 12f),
                new Vector3(-31f, 4.4f, -30f), new Vector3(31f, 4.4f, -30f),  new Vector3(41f, 3.8f, 26f)
            };
            Physics.SyncTransforms();
            Collider[] obstacles = Object.FindObjectsByType<Collider>(FindObjectsSortMode.InstanceID);
            foreach (Vector3 lamp in street)
            {
                Vector3 foot = FindPoleSpot(lamp, obstacles);
                Vector3 top = new Vector3(foot.x, lamp.y + LampDrop, foot.z);
                MakeLamp(map, lamp, metal, bulb);
                MakeRod("Lantern_Pole", map, foot, top, 0.16f, metal).AddComponent<BoxCollider>();
                MakeNoColBox("Lantern_Base", map, foot + Vector3.up * 0.14f, new Vector3(0.42f, 0.28f, 0.42f), metal);
                MakeRod("Lantern_Arm", map, top, new Vector3(lamp.x, top.y, lamp.z), 0.1f, metal);
            }
        }

        private const float LampDrop = 0.55f; // bulb centre to the arm or cable it hangs from

        private static void HangLampsOnCable(Transform map, Material metal, Material bulb, Vector3 wallTopA, Vector3 wallTopB, params Vector3[] lamps)
        {
            float anchorY = lamps[0].y + LampDrop + 0.25f;
            Vector3 from = new Vector3(wallTopA.x, anchorY, wallTopA.z);
            Vector3 end = new Vector3(wallTopB.x, anchorY, wallTopB.z);
            MakeRod("Lantern_Anchor", map, wallTopA, from, 0.14f, metal);
            MakeRod("Lantern_Anchor", map, wallTopB, end, 0.14f, metal);
            foreach (Vector3 lamp in lamps)
            {
                Vector3 hook = lamp + Vector3.up * LampDrop;
                MakeRod("Lantern_Cable", map, from, hook, 0.05f, metal);
                MakeLamp(map, lamp, metal, bulb);
                from = hook;
            }
            MakeRod("Lantern_Cable", map, from, end, 0.05f, metal);
        }

        internal static void MakeLamp(Transform map, Vector3 pos, Material metal, Material bulbMat, bool hanging = true)
        {
            var lamp = new GameObject("Lantern");
            lamp.transform.SetParent(map);
            lamp.transform.position = pos;
            var l = lamp.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = Palette.LanternAmber;
            l.intensity = 17f;
            l.range = 18.5f;

            var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(bulb.GetComponent<Collider>());
            bulb.transform.SetParent(lamp.transform, false);
            bulb.transform.localScale = Vector3.one * 0.46f;
            bulb.GetComponent<Renderer>().sharedMaterial = bulbMat;
            if (!hanging) return;

            MakeRod("Lantern_Drop", map, pos + Vector3.up * 0.2f, pos + Vector3.up * LampDrop, 0.05f, metal);
            MakeNoColBox("Lantern_Cap", map, pos + Vector3.up * 0.24f, new Vector3(0.34f, 0.08f, 0.34f), metal);
        }

        /// <summary>
        /// Picks the pole position around a lamp with room to walk past on every side
        /// (agents are about 1m wide), preferring a short arm.
        /// </summary>
        private static Vector3 FindPoleSpot(Vector3 lamp, Collider[] obstacles)
        {
            Vector3 best = new Vector3(lamp.x, 0f, lamp.z);
            float bestScore = float.MinValue;
            float bestClearance = 0f;
            foreach (float arm in new[] { 1.4f, 1.9f, 2.4f, 3.0f })
            {
                for (int a = 0; a < 8; a++)
                {
                    Vector3 spot = new Vector3(lamp.x, 0f, lamp.z) + Quaternion.Euler(0f, a * 45f, 0f) * Vector3.right * arm;
                    if (Mathf.Abs(spot.x) < 1.5f) continue; // keep the walk from the bunker gate to the market open
                    float clearance = 2f;
                    foreach (var c in obstacles)
                    {
                        Bounds b = c.bounds;
                        if (b.max.y < 0.3f || b.min.y > 5f) continue; // floors and anything overhead
                        float dx = Mathf.Max(0f, Mathf.Abs(spot.x - b.center.x) - b.extents.x);
                        float dz = Mathf.Max(0f, Mathf.Abs(spot.z - b.center.z) - b.extents.z);
                        clearance = Mathf.Min(clearance, Mathf.Sqrt(dx * dx + dz * dz));
                    }
                    float score = clearance - arm * 0.15f;
                    if (score <= bestScore) continue;
                    bestScore = score;
                    bestClearance = clearance;
                    best = spot;
                }
            }
            if (bestClearance < 1.3f)
                Debug.LogWarning($"[SCRAPPAW] Lamp pole at {best} is only {bestClearance:0.0}m from other objects.");
            return best;
        }

        /// <summary>Thin square bar between two points, without a collider.</summary>
        private static GameObject MakeRod(string name, Transform parent, Vector3 from, Vector3 to, float thickness, Material mat)
        {
            Vector3 dir = to - from;
            var rod = MakeNoColBox(name, parent, (from + to) * 0.5f, new Vector3(thickness, thickness, dir.magnitude), mat);
            rod.transform.rotation = Quaternion.LookRotation(dir, Mathf.Abs(dir.normalized.y) > 0.99f ? Vector3.forward : Vector3.up);
            return rod;
        }

        private static void MakeCrosswalk(Transform parent, Vector3 center, bool eastWestStripes, Material mat)
        {
            for (int i = -2; i <= 2; i++)
            {
                Vector3 offset = eastWestStripes ? new Vector3(i * 1.15f, 0f, 0f) : new Vector3(0f, 0f, i * 1.15f);
                Vector3 scale  = eastWestStripes ? new Vector3(0.65f, 0.02f, 3.2f) : new Vector3(3.2f, 0.02f, 0.65f);
                MakeNoColBox("ZebraStripe", parent, center + offset, scale, mat);
            }
        }

        private static void MakeBusStop(Transform parent, Vector3 pos, Material frameMat, Material roofMat, Material benchMat)
        {
            var root = new GameObject("BusStopShelter").transform;
            root.SetParent(parent);
            root.position = pos;
            MakeLocalBox("BackPanel", root, new Vector3(-1.1f, 1.35f, 0f), new Vector3(0.2f, 2.7f, 5.2f), frameMat);
            MakeLocalBox("Roof", root, new Vector3(-0.2f, 2.8f, 0f), new Vector3(2.2f, 0.22f, 5.6f), roofMat);
            MakeLocalBox("Bench", root, new Vector3(-0.55f, 0.45f, 0f), new Vector3(0.7f, 0.45f, 3.6f), benchMat);
        }

        private static void MakeDumpster(Transform parent, Vector3 pos, float yaw, Material bodyMat, Material lidMat)
        {
            var d = new GameObject("Dumpster").transform;
            d.SetParent(parent);
            d.position = pos;
            d.rotation = Quaternion.Euler(0f, yaw, 0f);
            MakeLocalBox("Bin", d, new Vector3(0f, 0.65f, 0f), new Vector3(2.4f, 1.3f, 1.5f), bodyMat);
            MakeLocalBox("Lid", d, new Vector3(0f, 1.36f, 0f), new Vector3(2.5f, 0.14f, 1.6f), lidMat);
        }

        private static void MakeJerseyBarrier(Transform parent, Vector3 pos, float yaw, Material concreteMat, Material stripeMat)
        {
            var jb = new GameObject("JerseyBarrier").transform;
            jb.SetParent(parent);
            jb.position = pos;
            jb.rotation = Quaternion.Euler(0f, yaw, 0f);
            MakeLocalBox("Body", jb, new Vector3(0f, 0.52f, 0f), new Vector3(3.4f, 1.04f, 0.72f), concreteMat);
            MakeLocalBox("Reflector", jb, new Vector3(0f, 0.92f, 0f), new Vector3(3.2f, 0.16f, 0.76f), stripeMat);
        }

        private static void MakeDirectionSignpost(Transform parent, Vector3 pos, Material poleMat, Material signWarm, Material signSage)
        {
            var sp = new GameObject("DistrictSignpost").transform;
            sp.SetParent(parent);
            sp.position = pos;
            MakeLocalBox("Pole", sp, new Vector3(0f, 1.45f, 0f), new Vector3(0.22f, 2.9f, 0.22f), poleMat);
            MakeLocalBox("Sign_Market", sp, new Vector3(0.45f, 2.5f, 0f), new Vector3(1.4f, 0.32f, 0.14f), signWarm);
            MakeLocalBox("Sign_Tech", sp, new Vector3(-0.45f, 2.1f, 0f), new Vector3(1.4f, 0.32f, 0.14f), signSage);
        }

        private static void MakeHandcart(Transform parent, Vector3 pos, float yaw, Material woodMat, Material metalMat)
        {
            var hc = new GameObject("MarketHandcart").transform;
            hc.SetParent(parent);
            hc.position = pos;
            hc.rotation = Quaternion.Euler(0f, yaw, 0f);
            MakeLocalBox("Bed", hc, new Vector3(0f, 0.48f, 0f), new Vector3(1.3f, 0.25f, 2.1f), woodMat);
            MakeLocalBox("Handle", hc, new Vector3(0f, 0.85f, -1.1f), new Vector3(1.2f, 0.65f, 0.15f), metalMat);
        }

        private static void MakeTireStack(Transform parent, Vector3 pos)
        {
            Material tireMat = Palette.MakeToyMaterial(Palette.BossBlack, 0.22f, 0.05f);
            for (int i = 0; i < 3; i++)
            {
                var t = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                t.name = "TireStack";
                t.transform.SetParent(parent);
                t.transform.position = pos + new Vector3(0f, 0.22f + i * 0.42f, 0f);
                t.transform.localScale = new Vector3(1.15f, 0.20f, 1.15f);
                t.GetComponent<Renderer>().sharedMaterial = tireMat;
            }
        }

        private static void MakeCargoTruck(Transform parent, Vector3 pos, float yaw, Material cabMat, Material boxMat)
        {
            var tr = new GameObject("CargoBoxTruck").transform;
            tr.SetParent(parent);
            tr.position = pos;
            tr.rotation = Quaternion.Euler(0f, yaw, 0f);
            Material tireMat = Palette.MakeToyMaterial(Palette.BossBlack, 0.2f, 0.05f);
            MakeLocalBox("Cab", tr, new Vector3(0f, 1.25f, 3.1f), new Vector3(2.6f, 2.1f, 2.4f), cabMat);
            MakeLocalBox("CargoBox", tr, new Vector3(0f, 1.65f, -1.2f), new Vector3(2.85f, 2.7f, 6.2f), boxMat);
            float[] wz = { 3.1f, -0.4f, -3.0f };
            foreach (float z in wz)
            {
                MakeLocalBox("WheelL", tr, new Vector3(-1.42f, 0.48f, z), new Vector3(0.36f, 0.92f, 0.92f), tireMat);
                MakeLocalBox("WheelR", tr, new Vector3(1.42f, 0.48f, z), new Vector3(0.36f, 0.92f, 0.92f), tireMat);
            }
        }

        private static void MakeForklift(Transform parent, Vector3 pos, float yaw, Material bodyMat, Material forkMat)
        {
            var fl = new GameObject("Forklift").transform;
            fl.SetParent(parent);
            fl.position = pos;
            fl.rotation = Quaternion.Euler(0f, yaw, 0f);
            MakeLocalBox("Body", fl, new Vector3(0f, 0.72f, -0.2f), new Vector3(1.45f, 1.1f, 2.1f), bodyMat);
            MakeLocalBox("Mast", fl, new Vector3(0f, 1.35f, 0.95f), new Vector3(1.1f, 2.3f, 0.18f), forkMat);
            MakeLocalBox("ForkL", fl, new Vector3(-0.38f, 0.14f, 1.55f), new Vector3(0.18f, 0.10f, 1.2f), forkMat);
            MakeLocalBox("ForkR", fl, new Vector3(0.38f, 0.14f, 1.55f), new Vector3(0.18f, 0.10f, 1.2f), forkMat);
        }

        private static void MakeOpenWalkInContainer(Transform parent, Vector3 pos, float yaw, Material wallMat, Material floorMat)
        {
            var c = new GameObject("WalkInContainer").transform;
            c.SetParent(parent);
            c.position = pos;
            c.rotation = Quaternion.Euler(0f, yaw, 0f);
            MakeLocalBox("Floor", c, new Vector3(0f, 0.08f, 0f), new Vector3(3.4f, 0.16f, 8.8f), floorMat);
            MakeLocalBox("WallL", c, new Vector3(-1.62f, 1.45f, 0f), new Vector3(0.22f, 2.9f, 8.8f), wallMat);
            MakeLocalBox("WallR", c, new Vector3(1.62f, 1.45f, 0f), new Vector3(0.22f, 2.9f, 8.8f), wallMat);
        }

        private static void BuildRoomWithDoorway(Transform parent, string prefix, Vector3 center, float w, float d, float h, Material wallMat, Material trimMat, bool doorOnEast)
        {
            float hw = w * 0.5f;
            float hd = d * 0.5f;
            MakeBox(prefix + "_N", parent, center + new Vector3(0f, h * 0.5f, hd), new Vector3(w, h, 1.2f), wallMat);
            MakeBox(prefix + "_SL", parent, center + new Vector3(-hw * 0.55f, h * 0.5f, -hd), new Vector3(w * 0.42f, h, 1.2f), wallMat);
            MakeBox(prefix + "_SR", parent, center + new Vector3(hw * 0.55f, h * 0.5f, -hd), new Vector3(w * 0.42f, h, 1.2f), wallMat);

            if (doorOnEast)
            {
                MakeBox(prefix + "_W", parent, center + new Vector3(-hw, h * 0.5f, 0f), new Vector3(1.2f, h, d), wallMat);
                MakeBox(prefix + "_EN", parent, center + new Vector3(hw, h * 0.5f, hd * 0.58f), new Vector3(1.2f, h, d * 0.38f), wallMat);
                MakeBox(prefix + "_ES", parent, center + new Vector3(hw, h * 0.5f, -hd * 0.58f), new Vector3(1.2f, h, d * 0.38f), wallMat);
            }
            else
            {
                MakeBox(prefix + "_E", parent, center + new Vector3(hw, h * 0.5f, 0f), new Vector3(1.2f, h, d), wallMat);
                MakeBox(prefix + "_WN", parent, center + new Vector3(-hw, h * 0.5f, hd * 0.58f), new Vector3(1.2f, h, d * 0.38f), wallMat);
                MakeBox(prefix + "_WS", parent, center + new Vector3(-hw, h * 0.5f, -hd * 0.58f), new Vector3(1.2f, h, d * 0.38f), wallMat);
            }
            MakeBox(prefix + "_Trim", parent, center + new Vector3(0f, 0.15f, hd - 0.65f), new Vector3(w - 1f, 0.3f, 0.25f), trimMat);
        }

        private static void MakeDetailedStall(Transform parent, Vector3 pos, Material awningMat, Material frameMat, Material boxMat, Material signMat)
        {
            var root = new GameObject("MarketStall").transform;
            root.SetParent(parent);
            root.position = pos;
            MakeBox("Counter", root, pos + new Vector3(0f, 0.58f, 0f), new Vector3(5.6f, 1.16f, 2.2f), frameMat);
            MakeBox("DisplayTrayL", root, pos + new Vector3(-1.4f, 1.21f, 0.15f), new Vector3(1.7f, 0.12f, 1.2f), boxMat);
            MakeBox("DisplayTrayR", root, pos + new Vector3(1.4f, 1.21f, 0.15f), new Vector3(1.7f, 0.12f, 1.2f), boxMat);
            MakeBox("PostL", root, pos + new Vector3(-2.5f, 1.5f, -0.9f), new Vector3(0.22f, 3.0f, 0.22f), frameMat);
            MakeBox("PostR", root, pos + new Vector3(2.5f, 1.5f, -0.9f), new Vector3(0.22f, 3.0f, 0.22f), frameMat);
            var awn = MakeBox("Awning", root, pos + new Vector3(0f, 2.95f, 0.1f), new Vector3(6.2f, 0.24f, 3.5f), awningMat);
            awn.transform.rotation = Quaternion.Euler(8f, 0f, 0f);
            MakeNoColBox("SignBanner", root, pos + new Vector3(0f, 2.55f, 1.55f), new Vector3(2.6f, 0.36f, 0.08f), signMat);
            MakeBox("SideBox", root, pos + new Vector3(3.3f, 0.4f, -0.3f), new Vector3(0.9f, 0.8f, 0.9f), boxMat);
        }

        private static void MakeDinerTable(Transform parent, Vector3 pos, Material topMat, Material legMat)
        {
            MakeBox("TableTop", parent, pos + new Vector3(0f, 0.9f, 0f), new Vector3(3.2f, 0.18f, 1.8f), topMat);
            MakeBox("TableLeg", parent, pos + new Vector3(0f, 0.45f, 0f), new Vector3(0.4f, 0.9f, 0.4f), legMat);
            MakeBox("BenchL", parent, pos + new Vector3(0f, 0.45f, -1.4f), new Vector3(2.8f, 0.5f, 0.6f), legMat);
            MakeBox("BenchR", parent, pos + new Vector3(0f, 0.45f, 1.4f), new Vector3(2.8f, 0.5f, 0.6f), legMat);
        }

        private static void MakeVehicle(Transform parent, Vector3 pos, float yaw, Material bodyMat, bool isVan)
        {
            var car = new GameObject(isVan ? "AbandonedVan" : "AbandonedCar").transform;
            car.SetParent(parent);
            car.position = pos;
            car.rotation = Quaternion.Euler(0f, yaw, 0f);

            Material tireMat  = Palette.MakeToyMaterial(Palette.BossBlack, 0.2f, 0.05f);
            Material glassMat = Palette.MakeToyMaterial(Palette.ShadowSlate, 0.65f, 0.2f);
            Material lightMat = Palette.MakeToyMaterial(Palette.LanternAmber, 0.4f, 0f, Palette.LanternAmber * 0.6f);

            MakeLocalBox("Chassis", car, new Vector3(0f, 0.65f, 0f), new Vector3(2.4f, 0.85f, isVan ? 5.6f : 4.8f), bodyMat);
            MakeLocalBox("Cabin", car, new Vector3(0f, isVan ? 1.45f : 1.32f, isVan ? -0.2f : -0.3f), new Vector3(2.15f, isVan ? 0.95f : 0.72f, isVan ? 4.2f : 2.5f), bodyMat);
            MakeLocalBox("Windshield", car, new Vector3(0f, 1.32f, isVan ? 1.92f : 0.96f), new Vector3(1.9f, 0.52f, 0.12f), glassMat);
            MakeLocalBox("HeadlightL", car, new Vector3(-0.8f, 0.72f, isVan ? 2.82f : 2.42f), new Vector3(0.38f, 0.22f, 0.1f), lightMat);
            MakeLocalBox("HeadlightR", car, new Vector3(0.8f, 0.72f, isVan ? 2.82f : 2.42f), new Vector3(0.38f, 0.22f, 0.1f), lightMat);

            float wz = isVan ? 1.8f : 1.5f;
            Vector3[] wheels = { new Vector3(-1.2f, 0.38f, wz), new Vector3(1.2f, 0.38f, wz), new Vector3(-1.2f, 0.38f, -wz), new Vector3(1.2f, 0.38f, -wz) };
            foreach (var w in wheels)
                MakeLocalBox("Wheel", car, w, new Vector3(0.32f, 0.74f, 0.74f), tireMat);
        }

        private static void MakeShippingContainer(Transform parent, Vector3 pos, float yaw, Material mat)
        {
            var c = new GameObject("ShippingContainer").transform;
            c.SetParent(parent);
            c.position = pos;
            c.rotation = Quaternion.Euler(0f, yaw, 0f);
            MakeLocalBox("Hull", c, new Vector3(0f, 1.55f, 0f), new Vector3(3.2f, 3.1f, 8.8f), mat);
            MakeLocalBox("EndTrimF", c, new Vector3(0f, 1.55f, 4.42f), new Vector3(3.3f, 3.15f, 0.18f), Palette.MakeToyMaterial(Palette.WallTrim, 0.3f, 0.2f));
            MakeLocalBox("EndTrimB", c, new Vector3(0f, 1.55f, -4.42f), new Vector3(3.3f, 3.15f, 0.18f), Palette.MakeToyMaterial(Palette.WallTrim, 0.3f, 0.2f));
        }

        private static void MakeIndustrialShelf(Transform parent, Vector3 pos, Material frameMat, Material boxMat)
        {
            MakeBox("ShelfRack", parent, pos + new Vector3(0f, 1.3f, 0f), new Vector3(6.5f, 2.6f, 1.5f), frameMat);
            MakeBox("ShelfCargo", parent, pos + new Vector3(-1.4f, 1.1f, 0f), new Vector3(1.6f, 0.9f, 1.6f), boxMat);
        }

        private static void MakeSandbagLine(Transform parent, Vector3 pos, int segments, Material bagMat)
        {
            for (int i = 0; i < segments; i++)
                MakeBox("Sandbag", parent, pos + new Vector3((i - segments * 0.5f) * 1.35f, 0.48f, 0f), new Vector3(1.28f, 0.96f, 0.75f), bagMat);
        }

        private static void MakePalletStack(Transform parent, Vector3 pos, Material woodMat)
        {
            MakeBox("PalletBase", parent, pos + new Vector3(0f, 0.2f, 0f), new Vector3(2.2f, 0.4f, 2.2f), woodMat);
            MakeBox("PalletCargo", parent, pos + new Vector3(0.2f, 0.85f, -0.1f), new Vector3(1.4f, 0.9f, 1.4f), woodMat);
        }

        internal static void BuildManagersAndCamera()
        {
            var sys = new GameObject("_SCRAPPAW_Systems");
            sys.AddComponent<GameManager>();
            sys.AddComponent<AudioSynth>();
            sys.AddComponent<InventorySystem>();
            sys.AddComponent<AirdropDirector>();
            sys.AddComponent<ScrappawHUD>();

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 52f;
            cam.allowHDR = true;
            var urpCam = camGo.AddComponent<UniversalAdditionalCameraData>();
            urpCam.renderPostProcessing = true;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<TopDownCameraRig>();
        }

        internal static void BuildPlayerAndTurtle()
        {
            var player = new GameObject("Player_Cat");
            player.transform.position = new Vector3(0f, 0.1f, -74f); // GameManager.bunkerSpawn
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.6f;
            cc.radius = 0.48f;
            cc.center = new Vector3(0f, 0.8f, 0f);
            player.AddComponent<PlayerController>();

            var turtle = new GameObject("Turtle_MaiKet");
            turtle.transform.position = new Vector3(-1.35f, 0f, -75.4f);
            var tc = turtle.AddComponent<TurtleCompanion>();
            tc.target = player.transform;
        }

        private static void BuildEnemies()
        {
            var root = new GameObject("Enemies").transform;
            foreach (var def in HemChoCuLayout.EnemySpawns)
                RaidMapDef.SpawnEnemy(def, root);
        }

        private static void BuildLootPickupsInteractablesAndExtracts()
        {
            var root = new GameObject("Loot_Pickups_And_Extracts").transform;

            // --- Interactive Map Gates & Generators ---
            BuildBunkerGateInteractable(root, new Vector3(0f, 0f, -64f));
            BuildVipVaultDoor(root, new Vector3(0f, 0f, 55f));
            BuildSubstationGenerator<PowerGenerator>(root, new Vector3(41.8f, 0f, 26.8f));

            // --- Specialized loot containers in every zone ---
            // Entry Courtyard & Streets
            MakeStyledCrate(root, "Thùng Gỗ Trạm Gác", new Vector3(-8f, 0f, -44f), "general", 2, false, Palette.PropCrateWood, false);
            MakeStyledCrate(root, "Túi Y Tế Cổng Chợ", new Vector3(11f, 0f, -42f), "meds", 2, false, Palette.HeroCream, false);
            MakeStyledCrate(root, "Ba Lô Bỏ Quên Trạm Xe Buýt", new Vector3(-34.2f, 0f, -0.5f), "general", 2, false, Palette.PropAwningWarm, false);

            // Central Night Market
            MakeStyledCrate(root, "Thùng Hàng Sạp Nam", new Vector3(-13f, 0f, -19f), "general", 2, false, Palette.PropCrateWood, false);
            MakeStyledCrate(root, "Giỏ Thực Phẩm Chợ Đêm", new Vector3(13f, 0f, -9f), "food", 3, false, Palette.PropAwningSage, false);
            MakeStyledCrate(root, "Hộp Thu Ngân Sạp Giữa (Khóa)", new Vector3(3.2f, 0f, -4.4f), "vip", 3, true, Palette.BossGold, false);
            MakeStyledCrate(root, "Thùng Quân Nhu Sạp Bắc", new Vector3(-13f, 0f, 12f), "weapon", 2, false, Palette.GearOlive, true);
            MakeStyledCrate(root, "Hộp Sơ Cứu Chợ Trung Tâm", new Vector3(13f, 0f, 12f), "meds", 2, false, Palette.HeroCream, false);

            // West Diner & Convenience Store
            MakeStyledCrate(root, "Tủ Mát Quán Ăn Đêm", new Vector3(-61f, 0f, -15f), "food", 3, false, Palette.ArmorBlue, false);
            MakeStyledCrate(root, "Kho Lương Thực Bếp", new Vector3(-61f, 0f, -4f), "food", 3, false, Palette.PropAwningWarm, false);
            MakeStyledCrate(root, "Tủ Thuốc Quầy Thu Ngân", new Vector3(-45f, 0f, -19f), "meds", 3, false, Palette.HeroCream, false);
            MakeStyledCrate(root, "Thùng Hàng Tạp Hóa Sau Quán", new Vector3(-71f, 0f, -18f), "general", 2, false, Palette.PropCrateWood, false);

            // NW Parking & Garage
            MakeStyledCrate(root, "Tủ Đồ Nghề Cơ Khí #1", new Vector3(-64f, 0f, 58f), "garage", 3, false, Palette.PropGasRed, false);
            MakeStyledCrate(root, "Tủ Đồ Nghề Cơ Khí #2", new Vector3(-48f, 0f, 58f), "garage", 3, false, Palette.PropGasRed, false);
            MakeStyledCrate(root, "Cốp Xe Bán Tải Cũ", new Vector3(-45f, 0f, 30f), "garage", 2, false, Palette.PropContainer, false);
            MakeStyledCrate(root, "Thùng Hàng Xe Tải Tây Bắc", new Vector3(-68f, 0f, 66f), "garage", 3, false, Palette.PropContainer2, false);
            MakeStyledCrate(root, "Hòm Vũ Khí Giấu Trong Xưởng", new Vector3(-70f, 0f, 58f), "weapon", 2, false, Palette.GearOlive, true);

            // Boss Warehouse Compound & Locked VIP Vault
            MakeStyledCrate(root, "Hòm Vũ Khí Quân Dụng Kho Sau #1", new Vector3(-16f, 0f, 34f), "weapon", 3, false, Palette.GearOlive, true);
            MakeStyledCrate(root, "Hòm Vũ Khí Quân Dụng Kho Sau #2", new Vector3(16f, 0f, 44f), "weapon", 3, false, Palette.GearOlive, true);
            MakeStyledCrate(root, "Két Sắt Chỉ Huy VIP (Khóa)", new Vector3(0f, 0f, 61f), "vip", 4, true, Palette.BossGold, false, "backroom_vip");
            GameObject.Find("Két Sắt Chỉ Huy VIP (Khóa)").GetComponent<LootCrate>().vaultChest = true;
            MakeStyledCrate(root, "Hòm Vũ Khí Đặc Nhiệm Phòng VIP", new Vector3(12f, 0f, 61f), "weapon", 3, false, Palette.GearOlive, true);
            MakeStyledCrate(root, "Hòm Quân Y Phòng VIP", new Vector3(-9f, 0f, 61f), "meds", 3, false, Palette.HeroCream, false);

            // NE Electronics Shop & Server Room
            MakeStyledCrate(root, "Tủ Linh Kiện Điện Tử #1", new Vector3(60f, 0f, 34f), "tech", 3, false, Palette.ArmorBlue, false);
            MakeStyledCrate(root, "Hòm Máy Chủ Bảo Mật (Khóa)", new Vector3(56f, 0f, 54f), "vip", 4, true, Palette.BossGold, false, "tech_room");
            MakeStyledCrate(root, "Thùng Kỹ Thuật Trạm Biến Áp", new Vector3(36.5f, 0f, 26.5f), "tech", 3, false, Palette.PropContainer, false);

            // Petrol Station & Bus Yard (tools and fuel; the store behind the cashier is locked)
            BuildStationDoor(root, new Vector3(-101.9f, 0f, 6.85f));
            MakeStyledCrate(root, "Tủ Phụ Tùng Kho Trạm Xăng #1", new Vector3(-103.7f, 0f, 11.9f), "garage", 3, false, Palette.PropGasRed, false);
            MakeStyledCrate(root, "Tủ Phụ Tùng Kho Trạm Xăng #2", new Vector3(-101.9f, 0f, 11.9f), "garage", 3, false, Palette.PropGasRed, false);
            MakeStyledCrate(root, "Thùng Hàng Kho Trạm Xăng", new Vector3(-99.6f, 0f, 9.8f), "general", 3, false, Palette.PropCrateWood, false);
            MakeStyledCrate(root, "Tủ Đồ Ăn Quầy Trạm Xăng", new Vector3(-114.6f, 0f, 10.7f), "food", 2, false, Palette.PropAwningSage, false);
            MakeStyledCrate(root, "Ba Lô Bỏ Quên Bến Xe", new Vector3(-106.6f, 0f, -15.6f), "general", 2, false, Palette.PropAwningWarm, false);
            MakeStyledCrate(root, "Túi Y Tế Phòng Vé", new Vector3(-99f, 0f, -39.9f), "meds", 2, false, Palette.HeroCream, false);

            // Boarding house: clothes and what guests hid. Behind the key of 204 and behind two cracked walls lies the better half
            BuildRoomDoor(root, new Vector3(HemChoCuLayout.CorridorE, 0f, 117.7f));
            MakeStyledCrate(root, "Tủ Áo Phòng 201", new Vector3(-77.3f, 0f, 105.35f), "motel", 2, false, Palette.PropCrateWood, false);
            MakeStyledCrate(root, "Ba Lô Bỏ Quên Phòng 202", new Vector3(-80.8f, 0f, 112.8f), "general", 2, false, Palette.PropAwningWarm, false);
            MakeStyledCrate(root, "Tủ Áo Phòng 203", new Vector3(-77.5f, 0f, 120.3f), "motel", 2, false, Palette.PropCrateWood, false);
            MakeStyledCrate(root, "Tủ Thuốc Lễ Tân", new Vector3(-51.4f, 0f, 112.6f), "meds", 2, false, Palette.HeroCream, false);
            MakeStyledCrate(root, "Két Nhỏ Phòng 204", new Vector3(-62.2f, 0f, 120.2f), "motel_safe", 2, false, Palette.BossGold, false);
            MakeStyledCrate(root, "Tủ Áo Phòng 204", new Vector3(-64.2f, 0f, 120.2f), "motel", 2, false, Palette.PropCrateWood, false);
            MakeStyledCrate(root, "Thùng Hàng Kho Kín 205", new Vector3(-67.6f, 0f, 112.6f), "motel", 2, false, Palette.PropCrateWood, false);
            MakeStyledCrate(root, "Hòm Vũ Khí Kho Kín", new Vector3(-56.6f, 0f, 119.9f), "weapon", 1, false, Palette.GearOlive, true);
            MakeStyledCrate(root, "Thùng Đồ Cũ Kho Kín", new Vector3(-53.6f, 0f, 119.9f), "motel", 2, false, Palette.PropCrateWood, false);
            BuildGrenadeBox(root, new Vector3(-60.1f, 0f, 105.4f));

            // Scrapyard: parts below, the better heap and the guns up on the mound
            const float hill = HemChoCuLayout.MoundHeight;
            MakeStyledCrate(root, "Thùng Phế Liệu Trên Gò", new Vector3(67.6f, hill, 120.2f), "scrap", 3, false, Palette.PropContainer2, false);
            MakeStyledCrate(root, "Thùng Phế Liệu Bãi Dưới", new Vector3(48.6f, 0f, 120.2f), "scrap", 2, false, Palette.PropContainer2, false);
            MakeStyledCrate(root, "Cốp Xe Nát Bãi Phế Liệu", new Vector3(49.9f, 0f, 99.6f), "garage", 2, false, Palette.PropContainer, false);
            MakeStyledCrate(root, "Hòm Vũ Khí Chốt Đồi", new Vector3(78.6f, HemChoCuLayout.LookoutHeight, 119.8f), "weapon", 2, false, Palette.GearOlive, true);

            // SE Container Yard
            MakeStyledCrate(root, "Hòm Vũ Khí Bãi Container #1", new Vector3(50f, 0f, -25f), "weapon", 3, false, Palette.GearOlive, true);
            MakeStyledCrate(root, "Hòm Hàng Lậu Trong Container Mở", new Vector3(56f, 0.2f, -24f), "vip", 3, false, Palette.PropContainer2, true);
            MakeStyledCrate(root, "Hòm Vũ Khí Bãi Container #2", new Vector3(62f, 0f, 4f), "weapon", 3, false, Palette.GearOlive, true);
            MakeStyledCrate(root, "Thùng Tiếp Tế Cảng Cạn", new Vector3(41f, 0f, -14f), "general", 3, false, Palette.PropCrateWood, false);

            // --- District-aware loose pickups on tables, stalls, workbenches & floors ---
            MakeLoosePickup(root, new Vector3(-3f, 0.2f, -39f), "bandage", "meds");
            MakeLoosePickup(root, new Vector3(-9.5f, 0.2f, -48f), "cloth", "general");
            MakeLoosePickup(root, new Vector3(-16f, 1.30f, -20f), "fish_can", "food");
            MakeLoosePickup(root, new Vector3(16f, 1.30f, -20f), "energy_drink", "food");
            MakeLoosePickup(root, new Vector3(-16f, 1.30f, -10f), "tape", "general");
            MakeLoosePickup(root, new Vector3(16f, 1.30f, -10f), "warm_milk", "food");
            MakeLoosePickup(root, new Vector3(-16f, 1.30f, 1f), "screw", "general");
            MakeLoosePickup(root, new Vector3(16f, 1.30f, 1f), "old_watch", "vip");
            MakeLoosePickup(root, new Vector3(-7f, 1.30f, -16f), "painkiller", "meds");
            MakeLoosePickup(root, new Vector3(7f, 1.30f, 7f), "gunpowder", "weapon");
            MakeLoosePickup(root, new Vector3(-16f, 1.30f, 11f), "wood", "general");

            // Diner tables & store shelves
            MakeLoosePickup(root, new Vector3(-52f, 1.05f, -15.5f), "mre_pack", "food");
            MakeLoosePickup(root, new Vector3(-51f, 1.05f, -15.1f), "energy_drink", "food");
            MakeLoosePickup(root, new Vector3(-52f, 1.05f, -6.5f), "gold_salmon", "food");
            MakeLoosePickup(root, new Vector3(-42f, 0.2f, -1f), "medkit", "meds");
            MakeLoosePickup(root, new Vector3(-46.5f, 1.22f, -18.5f), "key_backroom", "vip", spawnChance: 0.70f, rerollChance: 0.25f);
            MakeLoosePickup(root, new Vector3(-50f, 1.05f, -26f), "catnip", "meds");

            // Garage benches & vehicles (reliable Fuse / Fuel / Battery for Generator & Quests!)
            MakeLoosePickup(root, new Vector3(-64f, 1.25f, 60f), "car_battery", "garage", spawnChance: 0.95f, rerollChance: 0.15f);
            MakeLoosePickup(root, new Vector3(-62f, 1.25f, 60f), "wrench", "garage");
            MakeLoosePickup(root, new Vector3(-48f, 1.25f, 60f), "spark_plug", "garage");
            MakeLoosePickup(root, new Vector3(-46f, 1.25f, 60f), "fuse", "tech", spawnChance: 0.95f, rerollChance: 0.10f);
            MakeLoosePickup(root, new Vector3(-55f, 0.2f, 47f), "fuel_can", "garage", spawnChance: 0.90f, rerollChance: 0.20f);
            MakeLoosePickup(root, new Vector3(-39f, 0.2f, 34f), "metal_pipe", "garage");

            // Petrol station & bus yard
            MakeLoosePickup(root, new Vector3(-104.72f, 0.75f, -20.9f), "key_station", "garage", spawnChance: 0.70f, rerollChance: 0f);
            MakeLoosePickup(root, new Vector3(-118.7f, 0.2f, 6.4f), "fuel_can", "garage", spawnChance: 0.90f, rerollChance: 0.20f);
            MakeLoosePickup(root, new Vector3(-96.7f, 0.2f, -6f), "car_battery", "garage", spawnChance: 0.60f, rerollChance: 0.35f);
            MakeLoosePickup(root, new Vector3(-107.4f, 0.2f, -18.6f), "wrench", "garage");
            MakeLoosePickup(root, new Vector3(-106.4f, 1.22f, 9.7f), "spark_plug", "garage");
            MakeLoosePickup(root, new Vector3(-111.6f, 0.2f, 10.6f), "energy_drink", "food");
            MakeLoosePickup(root, new Vector3(-99.4f, 0.2f, 12.2f), "metal_pipe", "garage");
            MakeLoosePickup(root, new Vector3(-108.8f, 0.2f, -39.4f), "wood", "general");
            MakeLoosePickup(root, new Vector3(-117.4f, 0.2f, -13.2f), "tape", "general");

            // Boarding house: the key of 204 is somewhere in the open rooms
            MakeLoosePickup(root, new Vector3(-76.7f, 0.72f, 113.1f), "key_motel", "motel", spawnChance: 0.55f, rerollChance: 0f);
            MakeLoosePickup(root, new Vector3(-75.4f, 0.98f, 107.4f), "old_watch", "motel", spawnChance: 0.40f, rerollChance: 0.50f);
            MakeLoosePickup(root, new Vector3(-66.2f, 0.82f, 100.7f), "warm_milk", "food");
            MakeLoosePickup(root, new Vector3(-79f, 0.2f, 101.2f), "cloth", "motel");
            MakeLoosePickup(root, new Vector3(-62.6f, 0.98f, 115f), "gold_ring", "motel_safe", spawnChance: 0.40f, rerollChance: 0.40f);
            MakeLoosePickup(root, new Vector3(-63.4f, 0.2f, 109f), "vintage_cam", "motel", spawnChance: 0.35f, rerollChance: 0.60f);
            MakeLoosePickup(root, new Vector3(-84.6f, 0.2f, 109.4f), "tape", "general");
            MakeLoosePickup(root, new Vector3(-45.6f, 0.2f, 117.4f), "wood", "general");

            // Scrapyard and forge
            MakeLoosePickup(root, new Vector3(62.3f, hill + 1.05f, 118.3f), "robo_core", "scrap", spawnChance: 0.50f, rerollChance: 0.30f);
            MakeLoosePickup(root, new Vector3(56.8f, hill + 0.2f, 116f), "metal_pipe", "scrap");
            MakeLoosePickup(root, new Vector3(68.6f, hill + 0.2f, 116.6f), "wrench", "garage");
            MakeLoosePickup(root, new Vector3(84.6f, hill + 0.2f, 110.6f), "gunpowder", "scrap");
            MakeLoosePickup(root, new Vector3(82.4f, HemChoCuLayout.LookoutHeight + 0.2f, 114.2f), "energy_drink", "food");
            MakeLoosePickup(root, new Vector3(74f, 0.2f, 100.6f), "metal_pipe", "scrap");
            MakeLoosePickup(root, new Vector3(43.6f, 0.2f, 102.4f), "wood", "general");
            MakeLoosePickup(root, new Vector3(65f, 0.2f, 98.4f), "wire", "scrap");

            // Tech shop & Substation
            MakeLoosePickup(root, new Vector3(58f, 1.25f, 36f), "pcb", "tech");
            MakeLoosePickup(root, new Vector3(61f, 1.25f, 36f), "ssd_drive", "tech");
            MakeLoosePickup(root, new Vector3(63f, 0.2f, 52f), "gpu_card", "tech");
            MakeLoosePickup(root, new Vector3(48f, 0.2f, 42f), "key_tech", "tech", spawnChance: 0.85f, rerollChance: 0.15f);
            MakeLoosePickup(root, new Vector3(43.8f, 0.25f, 23.5f), "fuse", "tech", spawnChance: 0.95f, rerollChance: 0.10f);
            MakeLoosePickup(root, new Vector3(52f, 0.2f, 35f), "wire", "tech");

            // Boss Warehouse & Container Yard
            MakeLoosePickup(root, new Vector3(9f, 0.2f, 61f), "bitcoin_coin", "vip");
            MakeLoosePickup(root, new Vector3(6.5f, 1.22f, 60.5f), "gold_ring", "vip");
            MakeLoosePickup(root, new Vector3(-5f, 0.2f, 58f), "adrenaline", "meds");
            MakeLoosePickup(root, new Vector3(14f, 0.2f, 32f), "drop_supp", "weapon");
            MakeLoosePickup(root, new Vector3(55f, 0.2f, -11f), "drop_ak74m", "weapon");
            MakeLoosePickup(root, new Vector3(67f, 0.2f, -18f), "mil_radio", "tech");
            MakeLoosePickup(root, new Vector3(44f, 0.2f, 11f), "surv12", "meds");

            // --- Secrets, at the places the layout names ---
            foreach (PlaceDef place in HemChoCuLayout.CrackedWalls) BuildCrackedWall(root, place);
            foreach (PlaceDef place in HemChoCuLayout.DigSpots) BuildDigSpot(root, place);
            foreach (PlaceDef place in HemChoCuLayout.Notes) BuildLoreNote(root, place);

            // --- Canal and depot, with their bridges and E5 ---
            DistrictBuilder.BuildEastLoot(root);

            // --- The 4 old extraction manholes with beacon poles ---
            MakeExtract(root, "E1", "E1: Nắp Cống Phía Bắc", new Vector3(0f, 0.05f, 80f), 10f, needsCrowbar: false, needsPower: false, alwaysOpen: false);
            MakeExtract(root, "E2", "E2: Nắp Cống Kỹ Thuật Đông Bắc", new Vector3(76f, 0.05f, 74f), 5f, needsCrowbar: true, needsPower: false, alwaysOpen: true);
            MakeExtract(root, "E3", "E3: Nắp Cống Bến Xe Tải Tây Bắc", new Vector3(-76f, 0.05f, 74f), 10f, needsCrowbar: false, needsPower: false, alwaysOpen: false);
            MakeExtract(root, "E4", "E4: Nắp Cống Điện Bãi Container", new Vector3(78f, 0.05f, -34f), 7f, needsCrowbar: false, needsPower: true, alwaysOpen: true);
        }

        private static void BuildBunkerGateInteractable(Transform parent, Vector3 pos)
        {
            var gate = new GameObject("Bunker_ExitBlastDoor");
            gate.transform.SetParent(parent);
            gate.transform.position = pos;
            var trig = gate.AddComponent<BoxCollider>();
            trig.isTrigger = true;
            trig.center = new Vector3(0f, 1.5f, 0f);
            trig.size = new Vector3(7.5f, 3.0f, 3.6f);

            var panel = MakeLocalBox("DoorPanel_Visual", gate.transform, new Vector3(0f, 1.65f, 0f), new Vector3(5.6f, 3.3f, 1.35f),
                Palette.MakeToyMaterial(Palette.PropContainer, 0.4f, 0.45f));
            Object.DestroyImmediate(panel.GetComponent<Collider>());

            gate.AddComponent<BunkerGate>();
        }

        internal static LockedDoor BuildVipVaultDoor(Transform parent, Vector3 pos)
        {
            var root = new GameObject("LockedDoor_VIPVault");
            root.transform.SetParent(parent);
            root.transform.position = pos;

            var trig = root.AddComponent<BoxCollider>();
            trig.isTrigger = true;
            trig.center = new Vector3(0f, 1.6f, 0f);
            trig.size = new Vector3(3.6f, 3.2f, 3.2f);

            var obs = root.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.center = new Vector3(0f, 1.6f, 0f);
            obs.size = new Vector3(3.2f, 3.2f, 1.3f);
            obs.carving = true;

            var panel = MakeLocalBox("Panel", root.transform, new Vector3(0f, 1.6f, 0f), new Vector3(3.1f, 3.2f, 0.55f),
                Palette.MakeToyMaterial(Palette.BossGold, 0.45f, 0.55f, Palette.BossGold * 0.25f));
            MakeLocalBox("LockBar", panel.transform, new Vector3(0f, 0f, 0f), new Vector3(0.95f, 0.18f, 1.15f),
                Palette.MakeToyMaterial(Palette.DangerCoral, 0.35f, 0.2f, Palette.DangerCoral * 0.6f));

            var ld = root.AddComponent<LockedDoor>();
            ld.doorName = "Cửa Thép Phòng Két VIP";
            ld.requiredKeyId = "backroom_vip";
            ld.allowAxeBreach = true;
            ld.breachTime = 4.2f;
            ld.slideDistance = 3.2f;
            ld.questIdOnOpen = "q10_vault";
            return ld;
        }

        /// <summary>Steel door of the station's store.</summary>
        private static void BuildStationDoor(Transform parent, Vector3 pos)
        {
            LockedDoor ld = MakeRoomDoor(parent, "LockedDoor_StationStore", pos, 0f);
            ld.doorName = "Cửa Kho Trạm Xăng";
            ld.requiredKeyId = LockedDoor.StationStore;
            ld.room = HemChoCuLayout.StationStore;
        }

        /// <summary>Room 204: its key is the only way in.</summary>
        private static void BuildRoomDoor(Transform parent, Vector3 pos)
        {
            LockedDoor ld = MakeRoomDoor(parent, "LockedDoor_Motel204", pos, 90f);
            ld.doorName = "Phòng 204";
            ld.requiredKeyId = LockedDoor.Motel204;
            ld.room = HemChoCuLayout.Room204;
            ld.allowAxeBreach = false;
        }

        /// <summary>Door of 2.2 m that slides into the wall on its right.</summary>
        internal static LockedDoor MakeRoomDoor(Transform parent, string name, Vector3 pos, float yaw)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent);
            root.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));

            var trig = root.AddComponent<BoxCollider>();
            trig.isTrigger = true;
            trig.center = new Vector3(0f, 1.5f, 0f);
            trig.size = new Vector3(2.8f, 3f, 3f);

            var obs = root.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.center = new Vector3(0f, 1.4f, 0f);
            obs.size = new Vector3(2.3f, 2.8f, 0.8f);
            obs.carving = true;

            MakeLocalBox("Panel", root.transform, new Vector3(0f, 1.4f, 0f), new Vector3(2.2f, 2.8f, 0.3f), Palette.MakeToyMaterial(Palette.PropGasRed, 0.4f, 0.4f));

            var ld = root.AddComponent<LockedDoor>();
            ld.breachTime = 4.2f;
            ld.slideDistance = 2.1f;
            ld.questIdOnOpen = "";
            return ld;
        }

        // ------------------------------------------------------------------ secrets

        /// <summary>Something with an id of the layout, standing on the floor there.</summary>
        private static GameObject MakePlace(Transform parent, string kind, PlaceDef place, RaidMapDef map)
        {
            var root = new GameObject($"{kind}_{place.id}");
            root.transform.SetParent(parent);
            root.transform.SetPositionAndRotation(new Vector3(place.x, (map ?? HemChoCuLayout.Map).Top(place.x, place.z) + place.lift, place.z), Quaternion.Euler(0f, place.yaw, 0f));
            return root;
        }

        private static GameObject MakeChild(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go;
        }

        /// <summary>Fills a gap in a wall. The looks come from DistrictBuilder.DressFinds, as for everything here.</summary>
        internal static void BuildCrackedWall(Transform parent, PlaceDef place, RaidMapDef map = null, Rect room = default)
        {
            GameObject root = MakePlace(parent, "CrackedWall", place, map);
            var reach = root.AddComponent<BoxCollider>();
            reach.isTrigger = true;
            reach.center = new Vector3(0f, 1.2f, 0f);
            reach.size = new Vector3(CrackedWall.Width, 2.4f, 2.4f);
            AddBoxObstacle(root, new Vector3(0f, CrackedWall.Height * 0.5f, 0f), new Vector3(CrackedWall.Width, CrackedWall.Height, 0.8f));
            var wall = root.AddComponent<CrackedWall>();
            wall.placeId = place.id;
            wall.room = room.width > 0f ? room : place.id switch
            {
                "motel_store" => HemChoCuLayout.MotelStore,
                "depot_store" => HemChoCuLayout.DepotStore,
                _ => HemChoCuLayout.Room205
            };
            wall.whole = MakeLocalBox("Whole", root.transform, new Vector3(0f, CrackedWall.Height * 0.5f, 0f), new Vector3(CrackedWall.Width, CrackedWall.Height, 0.5f), Palette.MakeToyMaterial(Palette.WallCream, 0.24f, 0f));
            wall.broken = MakeChild("Broken", root.transform);
        }

        internal static void BuildDigSpot(Transform parent, PlaceDef place, RaidMapDef map = null)
        {
            GameObject root = MakePlace(parent, "DigSpot", place, map);
            var reach = root.AddComponent<SphereCollider>();
            reach.isTrigger = true;
            reach.radius = 1f;
            var spot = root.AddComponent<DigSpot>();
            spot.placeId = place.id;
            spot.untouched = MakeChild("Untouched", root.transform);
            spot.dug = MakeChild("Dug", root.transform);
        }

        internal static void BuildLoreNote(Transform parent, PlaceDef place, RaidMapDef map = null)
        {
            GameObject root = MakePlace(parent, "LoreNote", place, map);
            var reach = root.AddComponent<SphereCollider>();
            reach.isTrigger = true;
            reach.radius = 0.6f;
            root.AddComponent<LoreNote>().placeId = place.id;
        }

        internal static void BuildGrenadeBox(Transform parent, Vector3 pos)
        {
            var root = new GameObject("GrenadeBox");
            root.transform.SetParent(parent);
            root.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, 90f, 0f));
            var body = root.AddComponent<BoxCollider>();
            body.center = new Vector3(0f, 0.22f, 0f);
            body.size = new Vector3(0.95f, 0.44f, 0.62f);
            AddBoxObstacle(root, body.center, body.size);
            root.AddComponent<GrenadeBox>().content = MakeChild("Content", root.transform);
        }

        internal static T BuildSubstationGenerator<T>(Transform parent, Vector3 pos) where T : PowerGenerator
        {
            var root = new GameObject("Substation_PowerGenerator");
            root.transform.SetParent(parent);
            root.transform.position = pos;

            var trig = root.AddComponent<BoxCollider>();
            trig.isTrigger = true;
            trig.center = new Vector3(0f, 1.1f, 0f);
            trig.size = new Vector3(3.4f, 2.4f, 3.4f);

            MakeLocalBox("Housing", root.transform, new Vector3(0f, 0.85f, 0f), new Vector3(2.3f, 1.7f, 1.5f),
                Palette.MakeToyMaterial(Palette.LanternAmber, 0.36f, 0.25f));
            MakeLocalBox("ExhaustPipe", root.transform, new Vector3(-0.85f, 2.0f, -0.45f), new Vector3(0.24f, 1.1f, 0.24f),
                Palette.MakeToyMaterial(Palette.PropMetalDark, 0.4f, 0.5f));

            var rotor = MakeLocalBox("Rotor", root.transform, new Vector3(0.55f, 1.82f, 0f), new Vector3(0.85f, 0.18f, 0.85f),
                Palette.MakeToyMaterial(Palette.TurtleMetal, 0.45f, 0.5f));
            Object.DestroyImmediate(rotor.GetComponent<Collider>());

            var lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            lamp.name = "Lamp_Status";
            Object.DestroyImmediate(lamp.GetComponent<Collider>());
            lamp.transform.SetParent(root.transform, false);
            lamp.transform.localPosition = new Vector3(0f, 1.95f, 0.55f);
            lamp.transform.localScale = Vector3.one * 0.36f;

            var lGo = new GameObject("GenStatusLight");
            lGo.transform.SetParent(root.transform, false);
            lGo.transform.localPosition = new Vector3(0f, 2.25f, 0.55f);
            var l = lGo.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 10f;
            l.intensity = 4f;
            l.color = Palette.DangerCoral;

            AddBoxObstacle(root, new Vector3(0f, 0.85f, 0f), new Vector3(2.3f, 1.7f, 1.5f));

            var gen = root.AddComponent<T>();
            gen.generatorName = "Máy Phát Điện Trạm Biến Áp";
            gen.linkedExtractId = "E4";
            gen.spinUpTime = 9f;
            gen.questIdOnRun = "q9_power";
            return gen;
        }

        internal static void MakeStyledCrate(Transform parent, string name, Vector3 pos, string pool, int count, bool locked, Color color, bool longWeaponCase, string keyId = null)
        {
            Vector3 size = longWeaponCase ? new Vector3(1.85f, 0.65f, 0.85f) : new Vector3(1.15f, 0.92f, 1.15f);
            var go = MakeBox(name, parent, pos + new Vector3(0f, size.y * 0.5f, 0f), size,
                Palette.MakeToyMaterial(color, 0.32f, (locked || longWeaponCase) ? 0.35f : 0.06f));
            MakeBox("LidRim", go.transform, pos + new Vector3(0f, size.y + 0.03f, 0f), new Vector3(size.x * 0.92f, 0.08f, size.z * 0.92f),
                Palette.MakeToyMaterial(locked ? Palette.DangerCoral : Palette.WallTrim, 0.3f, 0.2f));

            AddBoxObstacle(go, Vector3.zero, Vector3.one);

            var c = go.AddComponent<LootCrate>();
            c.crateName = name;
            c.lootPool = pool;
            c.lootCount = count;
            c.isLocked = locked;
            c.requiredKeyId = keyId;
        }

        internal static void MakeLoosePickup(Transform parent, Vector3 pos, string itemId, string fallbackPool = "general", float spawnChance = 0.78f, float rerollChance = 0.50f)
        {
            var go = new GameObject("Pickup_" + itemId);
            go.transform.SetParent(parent);
            go.transform.position = pos;
            var col = go.AddComponent<SphereCollider>();
            col.radius = 0.65f;
            col.isTrigger = true;

            var vis = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(vis.GetComponent<Collider>());
            vis.transform.SetParent(go.transform, false);
            vis.transform.localPosition = new Vector3(0f, 0.14f, 0f);
            vis.transform.localScale = new Vector3(0.36f, 0.24f, 0.36f);
            vis.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(Palette.LanternAmber, 0.4f, 0.15f, Palette.LanternAmber * 0.4f);

            var gp = go.AddComponent<GroundPickup>();
            gp.itemId = itemId;
            gp.lootPoolFallback = fallbackPool;
            gp.spawnChance = spawnChance;
            gp.rerollChance = rerollChance;
        }

        internal static void MakeExtract(Transform parent, string id, string name, Vector3 pos, float duration, bool needsCrowbar, bool needsPower, bool alwaysOpen)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = pos;
            var trigger = go.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 2.4f;
            Color col = needsPower ? Palette.ArmorBlue : (needsCrowbar ? Palette.LanternAmber : Palette.ExtractGreen);

            // Manhole, layered from the ground up: status ring, metal rim, dark shaft with ladder rungs, cover
            Material metal = Palette.MakeToyMaterial(Palette.PropMetalDark, 0.40f, 0.35f);
            Material lidMat = Palette.MakeToyMaterial(Palette.TurtleMetal, 0.45f, 0.4f);
            MakeDisc("StatusRing", go.transform, 3.7f, 0.03f, Palette.MakeToyMaterial(col, 0.2f, 0f, col * 1.4f));
            MakeDisc("Rim", go.transform, 3.1f, 0.06f, metal);
            MakeDisc("Shaft", go.transform, 2.5f, 0.09f, Palette.MakeToyMaterial(Palette.ManholeVoid, 0f, 0f));
            for (int i = 0; i < 4; i++)
                Object.DestroyImmediate(MakeLocalBox("Rung", go.transform, new Vector3(0f, 0.1f, 0.95f - i * 0.3f), new Vector3(0.8f, 0.02f, 0.08f), metal).GetComponent<Collider>());

            var lid = new GameObject("Lid").transform;
            lid.SetParent(go.transform, false);
            lid.localPosition = new Vector3(0f, 0.12f, 0f);
            MakeDisc("Plate", lid, 2.65f, 0.12f, lidMat);
            for (int i = -2; i <= 2; i++)
            {
                float half = Mathf.Sqrt(1.2f * 1.2f - i * i * 0.2f); // bars stay inside the round plate
                Object.DestroyImmediate(MakeLocalBox("Tread", lid, new Vector3(i * 0.45f, 0.13f, 0f), new Vector3(0.09f, 0.04f, half * 2f), metal).GetComponent<Collider>());
                Object.DestroyImmediate(MakeLocalBox("Tread", lid, new Vector3(0f, 0.13f, i * 0.45f), new Vector3(half * 2f, 0.04f, 0.09f), metal).GetComponent<Collider>());
            }

            // Tall Beacon Pole + Light so players can read extract status from down the street!
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name = name + "_Beacon";
            Object.DestroyImmediate(pole.GetComponent<Collider>());
            pole.transform.SetParent(parent);
            pole.transform.position = pos + new Vector3(0f, 2.4f, 3.3f);
            pole.transform.localScale = new Vector3(0.38f, 2.4f, 0.38f);
            pole.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(col, 0.3f, 0.1f, col * 1.5f);

            var blGo = new GameObject("ExtractBeaconLight");
            blGo.transform.SetParent(pole.transform, false);
            blGo.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            var bl = blGo.AddComponent<Light>();
            bl.type = LightType.Point;
            bl.color = col;
            bl.range = 15f;
            bl.intensity = 12f;

            var ez = go.AddComponent<ExtractZone>();
            ez.extractId = id;
            ez.zoneName = name;
            ez.extractTime = duration;
            ez.requiresCrowbar = needsCrowbar;
            ez.requiresPower = needsPower;
            ez.alwaysOpen = alwaysOpen;
        }

        /// <summary>Flat cylinder resting on its parent's origin, without a collider.</summary>
        private static void MakeDisc(string name, Transform parent, float diameter, float height, Material mat)
        {
            var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            disc.name = name;
            Object.DestroyImmediate(disc.GetComponent<Collider>());
            disc.transform.SetParent(parent, false);
            disc.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
            disc.transform.localScale = new Vector3(diameter, height * 0.5f, diameter); // cylinders are 2m tall
            disc.GetComponent<Renderer>().sharedMaterial = mat;
        }

        /// <summary>Solid props outside the baked map root must carve the NavMesh or AI walks into them.</summary>
        internal static void AddBoxObstacle(GameObject go, Vector3 localCenter, Vector3 localSize)
        {
            var obs = go.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.center = localCenter;
            obs.size = localSize;
            obs.carving = true;
        }

        internal static GameObject MakeBox(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        internal static GameObject MakeNoColBox(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = MakeBox(name, parent, pos, scale, mat);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        private static GameObject MakeLocalBox(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }
    }
}
#endif
