#if UNITY_EDITOR
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Gameplay.HemChoCuLayout;

namespace Scrappaw.Editor
{
    // A working canal behind the old perimeter, with the same street stone, brick and warm lights.
    public static partial class DistrictBuilder
    {
        private static Material _boardCanal, _boardBridge, _boardDepot, _boardDrainE5, _canalWater, _canalWetStone;

        private static void LoadEastMaterials()
        {
            _boardCanal = Printed("Board_Canal", "Board_Canal.jpg", 0.3f);
            _boardBridge = Printed("Board_Bridge", "Board_Bridge.jpg", 0.3f);
            _boardDepot = Printed("Board_Depot", "Board_Depot.jpg", 0.3f);
            _boardDrainE5 = Printed("Board_DrainE5", "Board_DrainE5.jpg", 0.3f);
            _canalWater = Surface("CanalWater", "PaintSoft", Color.Lerp(Palette.PropContainer, Palette.SmokeGray, 0.2f) * 0.68f, 0.8f, 0.9f, 0.35f);
            _canalWetStone = Surface("CanalWetStone", "WallConcrete", Color.Lerp(Palette.ShadowSlate, Palette.PropContainer, 0.35f), 0.3f, 0.9f, 1.2f);
        }

        private static void BuildEast()
        {
            _rng = new System.Random(1986);
            LoadEastMaterials();
            BuildEastOpenings();
            BuildCanal();
            BuildDepot();
            BuildEastYards();
            DressEastBridges();
            BuildEastNeighbours();
        }

        /// <summary>Keep the dark land under the back streets clear of the canal and the depot cutaway.</summary>
        private static void BuildEastBackdrop()
        {
            Land(-185f, 90f, -150f, 150f);
            Land(90f, 150f, -150f, CanalSouth);
            Land(90f, 150f, CanalNorth, 150f);
            Land(123f, 150f, CanalSouth, CanalNorth);

            void Land(float x0, float x1, float z0, float z1)
            {
                var p = new Vector3((x0 + x1) * 0.5f, -0.7f, (z0 + z1) * 0.5f);
                K(p).Box(_earth, p, new Vector3(x1 - x0, 1f, z1 - z0), 0f);
            }
        }

        internal static void BuildEastGround(Transform map)
        {
            Material floor = Palette.MakeToyMaterial(Palette.FloorBunker);
            Ground("Floor_EastCanalBed", Canal, CanalBedY).AddComponent<NavMeshModifier>().ignoreFromBuild = true;
            FloorStrip("Floor_EastQuay", CanalEast, DepotWest, CanalSouth, CanalNorth, 0f);
            FloorStrip("Floor_EastApron", DepotEast, 123f, DepotSouth, DepotNorth, 0f);
            FloorStrip("Floor_EastPlaza", DepotWest, 123f, DepotNorth, CanalNorth, 0f);
            FloorStrip("Floor_EastYard", DepotWest, 123f, CanalSouth, DepotSouth, 0f);
            FloorStrip("Floor_EastDepot", DepotWest, DepotEast, DepotSouth, DepotNorth, DepotY);

            void FloorStrip(string name, float x0, float x1, float z0, float z1, float top)
            {
                // Keep the rendered slabs in their local culling cells.
                for (float z = z0; z < z1; z += 14f)
                    Ground(name, Rect.MinMaxRect(x0, z, x1, Mathf.Min(z + 14f, z1)), top);
            }

            GameObject Ground(string name, Rect r, float top)
            {
                const float depth = 0.5f;
                var p = new Vector3(r.center.x, top - depth * 0.5f, r.center.y);
                return ScrappawSetupEditor.MakeBox(name, map, p, new Vector3(r.width, depth, r.height), floor);
            }
        }

        private static bool ReplaceEastGround(Transform t)
        {
            Material material = t.name switch
            {
                "Floor_EastCanalBed" => _wall,
                "Floor_EastQuay" or "Floor_EastPlaza" => _paving,
                "Floor_EastApron" or "Floor_EastYard" or "Floor_EastDepot" => _yard,
                _ => null,
            };
            if (material == null) return false;
            // The pattern hangs on the world, not on the strip, so it runs on from one strip to the next
            if (material == _yard) Pavement(K(t), t.localScale, material, false);
            else K(t).Box(material, Vector3.zero, t.localScale, 0f, null, new Vector3(-t.position.x, 0f, -t.position.z));
            return true;
        }

        private static void BuildEastOpenings()
        {
            foreach (float mid in new[] { StreetNorth, StreetSouth })
            {
                foreach (float s in new[] { -1f, 1f })
                {
                    float z = mid + s * 6.55f;
                    PropKit k = Put(OldEastWall, z, s > 0f ? 0f : 180f);
                    k.Box(_brick, new Vector3(0f, 2.45f, 0f), new Vector3(2.4f, 4.9f, 1.1f), 0.04f);
                    k.Box(_wall, new Vector3(0f, 0.24f, 0f), new Vector3(2.56f, 0.48f, 1.26f), 0.04f);
                    k.Box(_wall, new Vector3(0f, 4.96f, 0f), new Vector3(2.64f, 0.16f, 1.34f), 0.04f);
                    k.Box(_hazard, new Vector3(0f, 0.95f, -0.56f), new Vector3(2.2f, 0.5f, 0.02f), 0f);
                    k.Box(_dark, new Vector3(0f, 4.02f, 0f), new Vector3(3.2f, 0.08f, 0.08f), 0.02f);
                    foreach (float side in new[] { -1f, 1f }) PaperLantern(k, new Vector3(side * 1.5f, 3.4f, 0f), 0.28f);
                    k.Picture(_posters[s < 0f ? 0 : 2], new Vector3(0f, 2f, -0.57f), 1f, 1.4f);
                    Block(OldEastWall, z, 2.4f, 4.9f, 1.1f);
                }
                foreach (float x in new[] { 87.1f, 88.9f })
                    BulbString(new Vector3(x, 4.95f, mid - 6f), new Vector3(x, 4.95f, mid + 6f), 13);

                Mark(_lane, 84.1f, mid, 3.9f, 0.21f, 0f, 0.002f);
                Mark(_wetPatch, 87.5f, mid - 2.8f, 3.2f, 0.83f, 0f, 0.004f);
                Mark(_leaves, 86f, mid + 4.5f, 2.2f, 1.7f, 19f, 0.006f);
                PropKit sign = Put(OldEastWall, mid - 6.56f, 90f);
                if (mid == StreetNorth)
                    EastSign(sign, new Vector3(0f, 3.03f, -1.24f), 2.65f, 160f / 768f, _boardBridge);
                else
                    EastSign(sign, new Vector3(0f, 3.03f, -1.24f), 3.45f, 160f / 1024f, _boardCanal);
            }
            EastSign(Put(OldEastWall, StreetNorth + 6.55f), new Vector3(0f, 3.93f, -0.61f), 3.45f, 160f / 1024f, _boardCanal);
            SortingBench(Put(86.3f, 22f), false);
            Block(86.3f, 22f, 2.7f, 1.04f, 0.85f);
        }

        private static void EastSign(PropKit k, Vector3 pos, float w, float ratio, Material face)
        {
            float h = w * ratio;
            k.Box(_woodDark, pos, new Vector3(w + 0.16f, h + 0.13f, 0.12f), 0.025f);
            k.Picture(face, pos + Vector3.back * 0.064f, w, h);
            foreach (float x in new[] { -w * 0.5f - 0.045f, w * 0.5f + 0.045f })
                k.Ball(_steel, pos + new Vector3(x, 0f, -0.067f), Vector3.one * 0.045f, 7);
        }

        private static void BuildCanal()
        {
            var water = GameObject.CreatePrimitive(PrimitiveType.Quad);
            water.name = "Canal_Water";
            water.transform.SetParent(_room, false);
            water.transform.SetPositionAndRotation(new Vector3(Canal.center.x, CanalWaterY, Canal.center.y), Quaternion.Euler(90f, 0f, 0f));
            water.transform.localScale = new Vector3(Canal.width, Canal.height, 1f);
            Object.DestroyImmediate(water.GetComponent<Collider>());
            var r = water.GetComponent<MeshRenderer>();
            r.sharedMaterial = _canalWater;
            r.shadowCastingMode = ShadowCastingMode.Off;
            water.AddComponent<WaterFlow>().speed = new Vector2(0.004f, 0.035f);
            _canalWater.SetTexture("_BaseMap", CanalRipples());
            _canalWater.SetTextureScale("_BaseMap", new Vector2(3f, 20f));

            foreach (float x in new[] { CanalWest, CanalEast })
            {
                bool west = x == CanalWest;
                for (float z = CanalSouth; z < CanalNorth; z += 7f)
                {
                    float length = Mathf.Min(7f, CanalNorth - z), mid = z + length * 0.5f;
                    PropKit k = Put(x, mid, west ? 90f : -90f);
                    k.Box(_wall, new Vector3(0f, -1.17f, 0.23f), new Vector3(length, 2.1f, 0.46f), 0.025f);
                    k.Box(_brick, new Vector3(0f, -0.54f, 0.21f), new Vector3(length - 0.02f, 0.94f, 0.47f), 0.018f);
                    k.Box(_canalWetStone, new Vector3(0f, -1.57f, -0.014f), new Vector3(length - 0.02f, 0.49f, 0.065f), 0.012f);
                    k.Box(_wall, new Vector3(0f, -0.068f, 0.065f), new Vector3(length - 0.018f, 0.13f, 0.56f), 0.022f);
                    k.Box(_wall, new Vector3(length * 0.5f - 0.29f, -1.04f, -0.01f), new Vector3(0.38f, 1.97f, 0.18f), 0.02f);
                    if (west) continue;
                    for (int tick = 0; tick < 5; tick++)
                        k.Box(_cream, new Vector3(-0.55f, -1.51f + tick * 0.24f, -0.05f), new Vector3(tick % 2 == 0 ? 0.29f : 0.17f, 0.035f, 0.016f), 0f);
                    GroundDecal(_wetPatch, 100f, mid + 0.8f, 1.1f, 2.8f, 4f, 0.004f);
                }

                CanalRail(x, CanalSouth, StreetSouth - SteelBridgeWidth / 2f);
                CanalRail(x, StreetSouth + SteelBridgeWidth / 2f, StreetNorth - ServiceBridgeWidth / 2f);
                CanalRail(x, StreetNorth + ServiceBridgeWidth / 2f, CanalNorth);
            }

            CanalCulvert(CanalSouth, 180f);
            CanalCulvert(CanalNorth, 0f);
            foreach (PlaceDef place in EastDigSpots)
            {
                PropKit k = Put(place.x, place.z, place.yaw);
                for (int i = 0; i < 6; i++)
                {
                    float a = i * Mathf.PI * 2f / 6f;
                    var p = new Vector3(Mathf.Cos(a) * 1.03f, 0.022f, Mathf.Sin(a) * 0.82f);
                    k.Box(i % 2 == 0 ? _patch : _wall, p, new Vector3(0.26f, 0.065f, 0.17f), 0.018f,
                        Quaternion.Euler(0f, i * 41f, 0f));
                }
            }
            CanalMaintenanceSteps(98.7f, 6.3f);
            CanalMaintenanceSteps(98.7f, -49.4f);
            MooredPunt(-6.2f, 10f);
            MooredPunt(-53f, -7f);

            foreach (float z in new[] { -57f, -37.5f, -22f, -2.8f, 12.6f, 24f })
                LampPost(new Vector3(99.63f, 0f, z), new Vector3(98.42f, 3.55f, z + 0.35f));
            foreach (float z in new[] { -59f, -45f, -17f, 1.2f, 8.3f })
                GroundDecal(_leaves, 102.08f, z, 1.32f, 2.2f, Rand(-20f, 20f), 0.006f);
            for (int i = 0; i < 7; i++)
                WallLife(Put(122.89f, -59f + i * 13.6f, 90f), i);
        }

        private static Texture2D CanalRipples()
        {
            // Whole periods keep the highlights continuous as WaterFlow scrolls them along the canal.
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true) { name = "CanalRipples", wrapMode = TextureWrapMode.Repeat };
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = x * (2f * Mathf.PI / size), v = y * (2f * Mathf.PI / size);
                    float bend = 0.78f * Mathf.Sin(u + v) + 0.32f * Mathf.Cos(2f * u - v);
                    float crest = Mathf.Pow(0.5f + 0.5f * Mathf.Cos(4f * v + bend), 10f);
                    pixels[y * size + x] = Color.Lerp(Palette.SmokeGray, Palette.HeroCream, 0.18f + crest * 0.62f);
                }
            tex.SetPixels(pixels);
            tex.Apply(true, true);
            AssetDatabase.AddObjectToAsset(tex, _meshes);
            return tex;
        }

        private static void CanalRail(float x, float a, float b)
        {
            for (float z = a; z < b; z += 6f)
            {
                float end = Mathf.Min(z + 6f, b);
                float len = end - z;
                PropKit k = Put(x, (end + z) * 0.5f);
                k.Box(_wall, new Vector3(0f, 0.11f, 0f), new Vector3(0.36f, 0.22f, len - 0.018f), 0.035f);
                foreach (float h in new[] { 0.5f, 0.82f })
                    k.Cyl(_steel, new Vector3(0f, h, -len * 0.5f), new Vector3(0f, h, len * 0.5f), 0.043f, -1f, 8);
                int bays = Mathf.Max(1, Mathf.CeilToInt(len / 2f));
                for (int j = 0; j < bays; j++)
                {
                    float p = len * ((j + 0.5f) / bays - 0.5f);
                    k.Cyl(_dark, new Vector3(0f, 0.2f, p), new Vector3(0f, 0.89f, p), 0.061f, -1f, 8);
                    k.Box(_hazard, new Vector3(0f, 0.232f, p), new Vector3(0.29f, 0.025f, 0.34f), 0.004f);
                }
            }
            // The rail is solid to paws. Shots and sight rays use the default raycast layers.
            BoxCollider box = Solid(new Vector3(x, 0.27f, (a + b) * 0.5f), new Vector3(0.33f, 1.2f, b - a), "Canal_Rail");
            box.gameObject.layer = 2;
            var nav = box.gameObject.AddComponent<NavMeshModifier>();
            nav.overrideArea = true;
            nav.area = NavMesh.GetAreaFromName("Not Walkable");
        }

        private static void CanalCulvert(float z, float yaw)
        {
            PropKit k = Put(Canal.center.x, z, yaw);
            k.Box(_void, new Vector3(0f, -1.07f, 0.72f), new Vector3(9f, 2.16f, 0.24f), 0.04f);
            k.Box(_wall, new Vector3(0f, -0.17f, 0.03f), new Vector3(9.04f, 0.44f, 0.82f), 0.06f);
            foreach (float x in new[] { -4.28f, -1.43f, 1.43f, 4.28f })
                k.Box(_brick, new Vector3(x, -1.18f, -0.088f), new Vector3(0.44f, 2.06f, 0.78f), 0.035f);
            for (int i = -10; i <= 10; i++)
                k.Cyl(i % 3 == 0 ? _rust : _steel, new Vector3(i * 0.39f, -2.2f, 0.06f), new Vector3(i * 0.39f, -0.34f, 0.06f), 0.058f, -1f, 9);
            foreach (float y in new[] { -1.76f, -0.79f })
                k.Box(_steel, new Vector3(0f, y, -0.021f), new Vector3(8.7f, 0.11f, 0.1f), 0.018f);
            var col = Solid(new Vector3(Canal.center.x, -1.1f, z), new Vector3(9f, 2.2f, 0.7f), "Canal_Culvert");
            col.gameObject.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
        }

        private static void CanalMaintenanceSteps(float x, float z)
        {
            PropKit k = Put(x, z, 90f);
            for (int i = 0; i < 5; i++)
            {
                float height = 2.02f - i * 0.36f;
                k.Box(i % 2 == 0 ? _wall : _canalWetStone, new Vector3(0f, CanalBedY + height * 0.5f, -i * 0.37f),
                    new Vector3(1.55f, height, 0.42f), 0.025f);
            }
        }

        private static void MooredPunt(float z, float yaw)
        {
            PropKit k = Put(97.25f, z, yaw, CanalWaterY);
            k.Box(_woodDark, new Vector3(0f, 0.045f, 0f), new Vector3(1.28f, 0.21f, 3.25f), 0.1f);
            foreach (float side in new[] { -1f, 1f })
            {
                k.Box(_woodFloor, new Vector3(side * 0.58f, 0.23f, 0f), new Vector3(0.15f, 0.42f, 3.25f), 0.045f);
                k.Box(_rust, new Vector3(0f, 0.22f, side * 1.55f), new Vector3(1.08f, 0.36f, 0.2f), 0.045f);
                k.Box(_woodFloor, new Vector3(0f, 0.32f, side * 0.9f), new Vector3(1.15f, 0.08f, 0.32f), 0.018f);
            }
            CrateAt(k, new Vector3(0.1f, 0.15f, 0.4f), 0.61f);
            k.Ring(_rubber, new Vector3(0.67f, 0.26f, 0.17f), Vector3.right, 0.27f, 0.09f, 14);
            var cleat = new Vector3(0.56f, 0.48f, 1.23f);
            k.Cyl(_steel, cleat - Vector3.up * 0.13f, cleat + Vector3.up * 0.045f, 0.047f, -1f, 8);
            Vector3 at = new Vector3(97.25f, CanalWaterY, z) + Quaternion.Euler(0f, yaw, 0f) * cleat;
            var tie = new Vector3(98.8f, CanalWaterY + 1.06f, z + 1.93f);
            k = K(tie);
            k.Tube(_woodDark, 0.031f, at, (at + tie) * 0.5f + Vector3.down * 0.14f, tie);
            k.Ring(_steel, tie + Vector3.right * 0.03f, Vector3.right, 0.12f, 0.032f, 12);
        }

        private static void BuildEastNeighbours()
        {
            for (float z = -71f; z < 37f;)
            {
                float d = Mathf.Min(Rand(5.7f, 8.4f), 37f - z);
                if (37f - z - d < 4f) d = 37f - z;
                House(131f, z + d * 0.5f, 11f, d - 0.45f, Rand(5.5f, 9.5f), true);
                House(143.5f, z + d * 0.5f, 11.5f, d - 0.46f, Rand(7f, 11f));
                z += d;
            }
            foreach (float z in new[] { 34.9f, -71.9f })
                for (float x = 90f; x < 125f;)
                {
                    float w = Mathf.Min(Rand(5.8f, 8.5f), 125f - x);
                    if (125f - x - w < 4f) w = 125f - x;
                    House(x + w * 0.5f, z, w - 0.25f, 10.6f, Rand(5.2f, 8.5f));
                    x += w;
                }
        }
    }
}
#endif
