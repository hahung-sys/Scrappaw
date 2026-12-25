#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;

namespace Scrappaw.Editor
{
    /// <summary>
    /// Dresses the raid map: an old Vietnamese market quarter at dusk after the rain. The plain boxes placed by
    /// ScrappawSetupEditor stay as colliders (cover, navigation and loot spots do not change); each one is replaced
    /// by a detailed model of the same size, picked by its name. The empty corners get a cat park and a scrapyard.
    /// Models are merged per 46m cell and material, so only what the camera sees is drawn.
    /// </summary>
    public static partial class DistrictBuilder
    {
        private const string MeshPath = "Assets/Scrappaw/Models/District_Meshes.asset";
        private const string WestMeshPath = "Assets/Scrappaw/Models/District_Meshes_West.asset";
        private const string NorthMeshPath = "Assets/Scrappaw/Models/District_Meshes_North.asset";
        private const string EastMeshPath = "Assets/Scrappaw/Models/District_Meshes_East.asset";
        private const float CellSize = 46f;

        internal static Material _asphalt, _paving, _checker, _grass, _yard, _plaster, _ochre, _mint, _rose, _sea, _rustPaint;
        // Calmer street versions of the bunker's paint and stone: same names, so the models read the same
        internal static Material _wall, _brick, _teal, _red, _green, _cream, _amber, _olive, _black, _patch, _sack;
        internal static Material _zebra, _leaves, _rustStain, _wetPatch, _stencilCargo, _stencilP, _stencilSlow, _stencilPaw;
        internal static Material _winCat, _winWarm, _winDark, _screen, _vending, _server, _clock, _carGlass, _tail, _pond, _leafWarm, _ice, _void, _lanternRed, _leafSprite, _gas;
        internal static Material[] _posters, _boards;
        internal static Material _boardMarket, _boardGarage, _boardBus, _boardFuel, _boardTickets, _boardCoach, _fuelPrices, _pumpDial;

        internal static readonly Dictionary<Vector2Int, PropKit> Cells = new Dictionary<Vector2Int, PropKit>();
        internal static System.Random _rng;

        public static GameObject Build(Transform mapRoot)
        {
            LoadStreetMaterials();
            _site = HemChoCuLayout.Map;
            _groundY = MarketGroundY;
            _base = 0f;
            _meshes = MeshStore.Open(MeshPath);
            Mesh west = MeshStore.Open(WestMeshPath);
            Mesh north = MeshStore.Open(NorthMeshPath);
            Mesh east = MeshStore.Open(EastMeshPath);
            _rng = new System.Random(2204);
            Cells.Clear();
            _keepClear = null;
            _stallIndex = 0;

            _room = new GameObject("District_Look").transform;      // switched off while the player is in the bunker
            _solid = new GameObject("District_Colliders").transform; // part of the NavMesh
            _solid.SetParent(mapRoot, false);

            var parts = new List<Transform>();
            foreach (Transform t in mapRoot) parts.Add(t);
            var unknown = new HashSet<string>();
            foreach (Transform t in parts)
            {
                if (t == _solid || t.name.StartsWith("Bunker_") || t.name == "Floor_SouthBunker") continue;
                if (Replace(t)) Strip(t);
                else unknown.Add(t.name);
            }
            if (unknown.Count > 0) Debug.LogWarning("[SCRAPPAW] No street model for: " + string.Join(", ", unknown));

            BuildGroundDetails();
            BuildMarketDressing();
            BuildInteriors();
            BuildSignsAndNeon();
            BuildPark();
            BuildScrapyard();
            BuildNorthStrip();
            BuildSideLanes();
            BuildHouses();
            BuildPowerLines();
            BuildStreetAir();
            BuildRelays();
            BuildStation();
            BuildNorthStreets();
            BuildMotel();
            BuildScrapHill();
            BuildNorthNeighbours();
            BuildEast();
            foreach (var pair in Cells) pair.Value.Build($"Cell_{pair.Key.x}_{pair.Key.y}", _room, CellStore(pair.Key, west, north, east));

            DressGameplayObjects();
            MeshStore.Close(_meshes);
            MeshStore.Close(west);
            MeshStore.Close(north);
            MeshStore.Close(east);
            AssetDatabase.SaveAssets();
            return _room.gameObject;
        }

        private static Object CellStore(Vector2Int cell, Object west, Object north, Object east)
        {
            float x = (cell.x + 0.5f) * CellSize - 92f;
            float z = (cell.y + 0.5f) * CellSize - 92f;
            if (z > 88f) return north;
            if (x < -88f) return west;
            if (x > 88f) return east;
            return _meshes;
        }

        /// <summary>Kit of the map cell at this point, with its frame reset.</summary>
        internal static PropKit K(Vector3 p)
        {
            var c = new Vector2Int(Mathf.FloorToInt((p.x + 92f) / CellSize), Mathf.FloorToInt((p.z + 92f) / CellSize));
            if (!Cells.TryGetValue(c, out PropKit k)) Cells[c] = k = new PropKit();
            return k.At(0f, 0f, 0f);
        }

        private static PropKit K(Transform t) => K(t.position).At(t.position, t.rotation);

        internal static float Rand(float a, float b) => a + (float)_rng.NextDouble() * (b - a);
        internal static T Pick<T>(params T[] list) => list[_rng.Next(list.Length)];

        internal static void Strip(Transform t)
        {
            foreach (var r in t.GetComponentsInChildren<MeshRenderer>(true))
            {
                Object.DestroyImmediate(r.GetComponent<MeshFilter>());
                Object.DestroyImmediate(r);
            }
        }

        private static Material PaintLike(Transform t)
        {
            Color c = t.GetComponentInChildren<MeshRenderer>().sharedMaterial.GetColor("_BaseColor");
            (Color, Material)[] map =
            {
                (Palette.PropContainer, _teal), (Palette.PropContainer2, _rustPaint), (Palette.GearOlive, _olive),
                (Palette.WallCream, _cream), (Palette.PropMetalDark, _black)
            };
            Material best = _cream;
            float bestD = 9f;
            foreach (var (col, mat) in map)
            {
                float d = Mathf.Abs(col.r - c.r) + Mathf.Abs(col.g - c.g) + Mathf.Abs(col.b - c.b);
                if (d >= bestD) continue;
                bestD = d;
                best = mat;
            }
            return best;
        }

        // ------------------------------------------------------------------ box name -> model

        private static bool Replace(Transform t)
        {
            Vector3 p = t.position, s = t.localScale;
            string n = t.name;
            PropKit k = K(t);
            switch (n)
            {
                case "Ground_Asphalt": // one slab under old and new streets, so the asphalt has no seam
                    k.Box(_asphalt, new Vector3(-17.5f, 0f, 0f), new Vector3(217f, s.y, s.z), 0f, null, new Vector3(-16.5f, 0f, 0f));
                    return true;
                case "Ground_AsphaltNorth": // the streets run on: same pattern as that slab
                    K(p).At(0f, p.y, 0f).Box(_asphalt, new Vector3(p.x, 0f, p.z), s, 0f, null, new Vector3(-17.5f, 0f, 0f));
                    return true;
                case "Ground_AsphaltWest": return true;
                case "Floor_EntryPlaza": case "Floor_CentralMarket": case "Floor_DinerPad": case "Floor_TechDistrict": case "Floor_MotelYard": Pavement(k, s, _paving, true); return true;
                case "Floor_GarageConcrete": case "Floor_WarehouseDock": case "Floor_ContainerYard": case "Floor_StationForecourt": case "Floor_StationSouthYard": case "Floor_ScrapHill": Pavement(k, s, _yard, false); return true;
                case "RoadDash_W": case "RoadDash_E": Flat(k, _lane, 0.004f, s.z, s.x, 90f); return true;
                case "RoadDash_S": case "RoadDash_N": Flat(k, _lane, 0.004f, s.x, s.z, 0f); return true;
                case "ZebraStripe": Flat(k, _zebra, 0.004f, s.z * 1.15f, s.x, 90f); return true;
                case "BusStopShelter": BusStop(k); return true;
                case "Dumpster": Dumpster(k, PaintLike(t)); return true;
                case "JerseyBarrier": JerseyBarrier(k); return true;
                case "DistrictSignpost": Signpost(k); return true;
                case "MarketHandcart": Handcart(k); return true;
                case "TireStack":
                    k.Ring(_rubber, new Vector3(Rand(-0.05f, 0.05f), 0f, Rand(-0.05f, 0.05f)) * 1f, Vector3.up, 0.38f, 0.19f, 20);
                    return true;
                case "CargoBoxTruck": Truck(k); return true;
                case "Forklift": Forklift(k); return true;
                case "WalkInContainer": OpenContainer(k); return true;
                case "MarketStall": Stall(k, _stallIndex++); return true;
                case "AbandonedCar": Car(k, PaintLike(t), true); return true;
                case "AbandonedVan": Van(k, PaintLike(t)); return true;
                case "ShippingContainer": Container(k, PaintLike(t)); return true;

                case "GuardBooth_W": GuardBooth(k); return true;
                case "GuardBooth_Window": case "GuardBooth_Roof": return true; // part of the booth
                case "GateBarrier_Post":
                    k.Box(_amber, Vector3.zero, new Vector3(0.6f, 1.4f, 0.6f), 0.06f);
                    k.Box(_dark, new Vector3(0f, 0.72f, 0f), new Vector3(0.68f, 0.08f, 0.68f), 0.02f);
                    k.Ball(_tail, new Vector3(0f, 0.86f, 0f), Vector3.one * 0.22f, 10);
                    return true;
                case "GateBarrier_Arm":
                    for (int i = 0; i < 10; i++) k.Box(i % 2 == 0 ? _red : _cream, new Vector3(-s.x * 0.5f + (i + 0.5f) * s.x / 10f, 0f, 0f), new Vector3(s.x / 10f, 0.18f, 0.12f), 0.01f);
                    k.Box(_dark, new Vector3(-s.x * 0.5f - 0.35f, -0.05f, 0f), new Vector3(0.7f, 0.42f, 0.34f), 0.05f);
                    return true;
                case "Sandbag": Sandbags(k); return true;
                case "PalletBase": Pallet(k, -0.2f, 2.2f, 2); return true;
                case "PalletCargo": PalletCargo(k); return true;

                case "Market_MonumentBase": Monument(k); return true;
                case "Market_ClockPillar": case "ClockFace_S": case "ClockFace_N": return true; // part of the monument
                case "Market_CashCounter": CashCounter(k); return true;

                case "Diner_SignArch": return true; // replaced by the neon sign
                case "Diner_KitchenCounter": KitchenCounter(k); return true;
                case "Diner_CheckoutDesk": CheckoutDesk(k); return true;
                case "Diner_StoreShelf": StoreShelf(k); return true;
                case "Diner_Trim": case "TechShop_Trim": k.Box(_woodDark, Vector3.zero, s, 0.02f); return true;
                case "TableTop": TableTop(k); return true;
                case "TableLeg": TableLeg(k); return true;
                case "BenchL": case "BenchR": TableBench(k); return true;
                case "VendingMachine_1": VendingMachine(k, _red); return true;
                case "VendingMachine_2": VendingMachine(k, _sea); return true;

                case "Garage_BackWall": case "Garage_SideW": Wall(p, s, _brick, _dark); return true;
                case "Garage_DividerPillar":
                    k.Box(_brick, Vector3.zero, new Vector3(0.86f, 3.8f, 0.86f), 0.03f);
                    k.Box(_hazard, new Vector3(0f, -1.2f, -0.44f), new Vector3(0.84f, 0.9f, 0.02f), 0f);
                    k.Box(_dark, new Vector3(0f, -1.8f, 0f), new Vector3(1.0f, 0.2f, 1.0f), 0.03f);
                    return true;
                case "Garage_CanopyRoof": TinRoof(k, s); return true;
                case "Garage_WorkBench1": GarageBench(k, 0); return true;
                case "Garage_WorkBench2": GarageBench(k, 1); return true;
                case "HydraulicLift_PostL": case "HydraulicLift_PostR": LiftPost(k, n.EndsWith("L") ? 1f : -1f); return true;

                case "Wh_West": case "Wh_East": case "Wh_North": case "Wh_SouthL": case "Wh_SouthR": Wall(p, s, _brick, _wall); return true;
                case "Wh_VaultL": case "Wh_VaultR": VaultWall(k, s); return true;
                case "Wh_VaultHeader":
                    k.Box(_dark, Vector3.zero, s, 0.05f);
                    k.Box(_hazard, new Vector3(0f, 0f, -0.76f), new Vector3(4f, 0.5f, 0.02f), 0f);
                    k.Box(_hazard, new Vector3(0f, 0.36f, 0f), new Vector3(4f, 0.02f, 1.2f), 0f);
                    return true;
                case "Wh_CommandDesk": CommandDesk(k); return true;
                case "ShelfRack": StorageRack(k); return true;
                case "ShelfCargo": return true; // part of the rack

                case "Tech_Workbench": TechBench(k); return true;
                case "Tech_Monitor1": case "Tech_Monitor2":
                    k.Box(_black, new Vector3(0f, 0.02f, 0f), new Vector3(1.24f, 0.76f, 0.1f), 0.03f);
                    k.Picture(_screen, new Vector3(0f, 0.02f, -0.055f), 1.14f, 0.66f);
                    k.Box(_dark, new Vector3(0f, -0.3f, 0.08f), new Vector3(0.14f, 0.5f, 0.08f), 0.02f);
                    return true;
                case "Substation_Pad":
                    k.Box(_wall, Vector3.zero, s, 0.03f);
                    foreach (int e in new[] { -1, 1 })
                    {
                        k.Box(_hazard, new Vector3(0f, s.y * 0.5f, e * (s.z * 0.5f - 0.2f)), new Vector3(s.x, 0.02f, 0.3f), 0f);
                        k.Box(_hazard, new Vector3(e * (s.x * 0.5f - 0.2f), s.y * 0.5f + 0.002f, 0f), new Vector3(0.3f, 0.02f, s.z), 0f);
                    }
                    return true;
                case "Transformer_Unit": Transformer(k); return true;
                case "Transformer_CoilA": case "Transformer_CoilB":
                    for (int i = 0; i < 5; i++) k.Cyl(_rustPaint, new Vector3(0f, -0.42f + i * 0.16f, 0f), new Vector3(0f, -0.32f + i * 0.16f, 0f), 0.24f - i * 0.02f, 0.15f, 14);
                    k.Cyl(_steel, new Vector3(0f, 0.3f, 0f), new Vector3(0f, 0.6f, 0f), 0.04f, -1f, 8);
                    return true;

                case "Lantern":
                    bool clockTower = Mathf.Abs(p.x) < 0.1f && Mathf.Abs(p.z + 6f) < 0.1f;
                    if (clockTower) t.position += Vector3.up * 0.9f; // a globe on a post, so it lights the square and not just its own roof
                    LampShade(clockTower ? K(t) : k, clockTower);
                    return true;
                case "Lantern_Pole":
                    k.Cyl(_dark, Vector3.forward * -0.5f * s.z, Vector3.forward * 0.5f * s.z, 0.095f, 0.065f, 12);
                    return true;
                case "Lantern_Base":
                    k.Cyl(_dark, new Vector3(0f, -0.14f, 0f), new Vector3(0f, 0.22f, 0f), 0.24f, 0.13f, 14);
                    k.Cyl(_wall, new Vector3(0f, -0.14f, 0f), new Vector3(0f, -0.04f, 0f), 0.36f, -1f, 16);
                    return true;
                case "Lantern_Arm": case "Lantern_Cable": case "Lantern_Anchor": case "Lantern_Post":
                    k.Cyl(_dark, Vector3.forward * -0.5f * s.z, Vector3.forward * 0.5f * s.z, Mathf.Min(s.x * 0.4f, 0.045f), -1f, 7);
                    return true;
                case "Lantern_Drop": case "Lantern_Cap": case "Lantern_Socket": return true; // part of the lamp shade
            }
            if (n.StartsWith("Perimeter_")) { Wall(p, s, _ochre, _wall, 6f); return true; }
            if (n.StartsWith("Diner_")) { Wall(p, s, _mint, _wall); return true; }
            if (n.StartsWith("TechShop_")) { Wall(p, s, _plaster, _wall); return true; }
            if (n.StartsWith("ServerRack_")) { ServerRack(k); return true; }
            return ReplaceEastGround(t);
        }

        // ------------------------------------------------------------------ table of the diner, in four boxes

        internal static void TableTop(PropKit k)
        {
            k.Box(_woodLight, Vector3.zero, new Vector3(3.2f, 0.12f, 1.8f), 0.04f);
            for (int i = -1; i <= 1; i++) k.Box(_woodDark, new Vector3(0f, 0.062f, i * 0.45f), new Vector3(3.1f, 0.006f, 0.02f), 0f);
            k.Cyl(_teal, new Vector3(1.2f, 0.06f, 0.4f), new Vector3(1.2f, 0.3f, 0.4f), 0.07f, 0.05f, 10);  // chopsticks and chilli sauce
            for (int i = 0; i < 4; i++) k.Cyl(_woodDark, new Vector3(1.18f + i * 0.015f, 0.2f, 0.4f), new Vector3(1.14f + i * 0.04f, 0.46f, 0.38f + i * 0.02f), 0.01f, -1f, 4);
            k.Cyl(_red, new Vector3(1.38f, 0.06f, 0.5f), new Vector3(1.38f, 0.27f, 0.5f), 0.05f, 0.03f, 10);
            k.Cyl(_plaster, new Vector3(-1.1f, 0.06f, 0.3f), new Vector3(-1.1f, 0.18f, 0.3f), 0.1f, 0.2f, 14);
            k.Cyl(_food, new Vector3(-1.1f, 0.15f, 0.3f), new Vector3(-1.1f, 0.165f, 0.3f), 0.17f, -1f, 14, 0f);
        }

        internal static void TableLeg(PropKit k)
        {
            k.Cyl(_dark, new Vector3(0f, -0.4f, 0f), new Vector3(0f, 0.42f, 0f), 0.09f);
            k.Cyl(_dark, new Vector3(0f, -0.45f, 0f), new Vector3(0f, -0.39f, 0f), 0.5f, 0.4f, 18);
        }

        internal static void TableBench(PropKit k)
        {
            k.Box(_woodLight, new Vector3(0f, 0.18f, 0f), new Vector3(2.8f, 0.1f, 0.58f), 0.03f);
            for (int i = -1; i <= 1; i += 2) k.Box(_dark, new Vector3(i * 1.1f, -0.14f, 0f), new Vector3(0.1f, 0.58f, 0.48f), 0.02f);
        }

        // ------------------------------------------------------------------ surfaces

        private static void Flat(PropKit k, Material mat, float y, float w, float d, float yaw) => k.Picture(mat, new Vector3(0f, y, 0f), w, d, Quaternion.Euler(90f, yaw, 0f));

        internal static void GroundDecal(Material mat, float x, float z, float w, float d, float yaw, float y = 0.012f)
            => K(new Vector3(x, 0f, z)).Picture(mat, new Vector3(x, y, z), w, d, Quaternion.Euler(90f, yaw, 0f));

        internal static void Pavement(PropKit k, Vector3 s, Material mat, bool kerb)
        {
            k.Box(mat, Vector3.zero, s, 0f);
            if (!kerb) // poured slabs with joints
            {
                for (float x = 6f - s.x * 0.5f; x < s.x * 0.5f - 1f; x += 6f) k.Box(_joint, new Vector3(x, s.y * 0.5f, 0f), new Vector3(0.05f, 0.006f, s.z), 0f);
                for (float z = 6f - s.z * 0.5f; z < s.z * 0.5f - 1f; z += 6f) k.Box(_joint, new Vector3(0f, s.y * 0.5f, z), new Vector3(s.x, 0.006f, 0.05f), 0f);
                return;
            }
            for (int e = -1; e <= 1; e += 2)
            {
                k.Box(_wall, new Vector3(0f, 0.01f, e * (s.z * 0.5f)), new Vector3(s.x + 0.35f, s.y + 0.03f, 0.35f), 0.015f);
                k.Box(_wall, new Vector3(e * (s.x * 0.5f), 0.01f, 0f), new Vector3(0.35f, s.y + 0.03f, s.z - 0.35f), 0.015f);
            }
        }

        /// <summary>Wall with plinth, coping and piers. Works along X or Z, taken from the size.</summary>
        internal static void Wall(Vector3 c, Vector3 s, Material body, Material cap, float pierEvery = 4.6f)
        {
            bool alongX = s.x >= s.z;
            float len = alongX ? s.x : s.z, th = alongX ? s.z : s.x, h = c.y + s.y * 0.5f;
            int parts = Mathf.Max(1, Mathf.RoundToInt(len / CellSize)); // long walls are split for culling
            for (int i = 0; i < parts; i++)
            {
                float part = len / parts, off = (i + 0.5f - parts * 0.5f) * part;
                Vector3 pc = new Vector3(c.x + (alongX ? off : 0f), 0f, c.z + (alongX ? 0f : off));
                PropKit k = K(pc).At(pc, Quaternion.Euler(0f, alongX ? 0f : 90f, 0f));
                k.Box(body, new Vector3(0f, h * 0.5f, 0f), new Vector3(part, h, th), 0.02f);
                k.Box(_wall, new Vector3(0f, 0.2f, 0f), new Vector3(part + 0.04f, 0.4f, th + 0.1f), 0.03f);
                k.Box(cap, new Vector3(0f, h + 0.04f, 0f), new Vector3(part + 0.1f, 0.12f, th + 0.2f), 0.03f);
                int piers = Mathf.Max(1, Mathf.RoundToInt(part / pierEvery));
                for (int j = 0; j <= piers; j++)
                {
                    float x = -part * 0.5f + 0.22f + j * (part - 0.44f) / piers;
                    k.Box(body, new Vector3(x, h * 0.5f, 0f), new Vector3(0.44f, h, th + 0.16f), 0.03f);
                    k.Box(cap, new Vector3(x, h + 0.11f, 0f), new Vector3(0.6f, 0.12f, th + 0.34f), 0.03f);
                }
                k.At(0f, 0f, 0f);
            }
        }

        /// <summary>Framed window or picture on a wall that faces the camera (south).</summary>
        internal static void Window(PropKit k, Vector3 p, float w, float h, Material pane, bool sill = true)
        {
            k.Box(_woodDark, p + new Vector3(0f, 0f, 0.02f), new Vector3(w + 0.18f, h + 0.18f, 0.1f), 0.02f);
            k.Picture(pane, p + new Vector3(0f, 0f, -0.035f), w, h);
            if (sill) k.Box(_wall, p + new Vector3(0f, -h * 0.5f - 0.12f, -0.06f), new Vector3(w + 0.34f, 0.1f, 0.3f), 0.02f);
        }

        /// <summary>
        /// Garage canopy: tin sheets over the benches at the back wall. The front has lost its sheets, only the
        /// rafters are left, so the cars and loot under it can be seen from above.
        /// </summary>
        private static void TinRoof(PropKit k, Vector3 s)
        {
            float back = s.z * 0.5f, front = back - 3.1f, mid = (back + front) * 0.5f, depth = back - front;
            int sheets = Mathf.RoundToInt(s.x / 1.75f);
            for (int i = 0; i < sheets; i++)
            {
                float w = s.x / sheets, x = -s.x * 0.5f + (i + 0.5f) * w;
                Material m = i % 7 == 3 ? _rust : i % 5 == 1 ? _rustPaint : _teal;
                float lift = i % 2 * 0.012f, longer = i % 4 == 2 ? 0.5f : 0f;
                k.Box(m, new Vector3(x, 0.06f + lift, mid - longer * 0.5f), new Vector3(w, 0.03f, depth + longer), 0f);
                for (int r = 0; r < 5; r++) k.Box(m, new Vector3(x - w * 0.5f + (r + 0.5f) * w / 5f, 0.095f + lift, mid - longer * 0.5f), new Vector3(0.12f, 0.06f, depth + longer), 0.02f);
            }
            for (int i = 0; i <= 6; i++) k.Box(i % 3 == 0 ? _rust : _dark, new Vector3(-s.x * 0.5f + 0.2f + i * (s.x - 0.4f) / 6f, -0.06f, 0f), new Vector3(0.16f, 0.2f, s.z), 0.02f);
            foreach (float z in new[] { -4.3f, -1.2f, front }) k.Box(_dark, new Vector3(0f, 0.03f, z), new Vector3(s.x, 0.12f, 0.12f), 0.02f);
            k.Ring(_rubber, new Vector3(-12.5f, 0.26f, mid), Vector3.up, 0.34f, 0.13f, 16); // tyres keep the sheets down
            k.Ring(_rubber, new Vector3(4.1f, 0.26f, mid + 0.5f), Vector3.up, 0.34f, 0.13f, 16);
        }

        private static void VaultWall(PropKit k, Vector3 s)
        {
            k.Box(_dark, Vector3.zero, s, 0.04f);
            int n = Mathf.RoundToInt(s.x / 2.4f);
            for (int i = 0; i < n; i++)
            {
                float w = s.x / n, x = -s.x * 0.5f + (i + 0.5f) * w;
                k.Box(_steel, new Vector3(x, 0.1f, -s.z * 0.5f - 0.02f), new Vector3(w - 0.2f, s.y - 0.7f, 0.06f), 0.025f);
                for (int a = -1; a <= 1; a += 2)
                    for (int b = -1; b <= 1; b += 2) k.Ball(_dark, new Vector3(x + a * (w * 0.5f - 0.24f), 0.1f + b * (s.y * 0.5f - 0.52f), -s.z * 0.5f - 0.05f), Vector3.one * 0.12f, 6);
                k.Box(_tread, new Vector3(x, s.y * 0.5f + 0.02f, 0f), new Vector3(w - 0.12f, 0.04f, s.z - 0.12f), 0.01f);
            }
            k.Box(_hazard, new Vector3(0f, -s.y * 0.5f + 0.22f, -s.z * 0.5f - 0.03f), new Vector3(s.x, 0.3f, 0.02f), 0f);
        }

        // ------------------------------------------------------------------ materials

        internal static void LoadStreetMaterials()
        {
            MatDir = "Assets/Scrappaw/Materials/District/";
            Directory.CreateDirectory(MatDir);
            Color white = Color.white;
            _asphalt = Surface("Asphalt", "Asphalt", new Color(1.75f, 1.85f, 2.1f), 0.16f, 1.05f, 1f);
            _patch = Surface("AsphaltPatch", "Asphalt", new Color(1.42f, 1.5f, 1.72f), 0.31f, 1.1f, 1f);
            _paving = Surface("Paving", "Paving", Color.Lerp(white, Palette.SmokeGray, 0.55f) * 0.98f, 0.33f, 0.95f, 1.1f);
            _checker = Surface("Checker", "Checker", Palette.HeroCream * 0.85f, 0.3f, 1f, 0.6f);
            _grass = Surface("Grass", "Grass", Color.Lerp(white, Palette.RarityUncommon, 0.3f) * 1.08f, 0.3f, 0.5f, 1f);
            _yard = Surface("YardConcrete", "Yard", Color.Lerp(Color.Lerp(white, Palette.SmokeGray, 0.6f), Palette.DuskSky, 0.22f) * 0.86f, 0.2f, 0.9f, 1f);
            _plaster = Surface("Plaster_Cream", "Plaster", Palette.WallCream, 0.3f, 0.6f, 1.2f);
            _ochre = Surface("Plaster_Ochre", "Plaster", Palette.HouseOchre, 0.3f, 0.6f, 1.2f);
            _mint = Surface("Plaster_Mint", "Plaster", Palette.HouseMint, 0.3f, 0.6f, 1.2f);
            _rose = Surface("Plaster_Rose", "Plaster", Palette.HouseRose, 0.3f, 0.6f, 1.2f);
            _sea = Surface("Plaster_Sea", "Plaster", Palette.HouseSea, 0.3f, 0.6f, 1.2f);
            _wall = Surface("StreetStone", "WallConcrete", Color.Lerp(white, Palette.SmokeGray, 0.4f) * 1.25f, 0.3f, 0.5f, 1.2f);
            _brick = Surface("StreetBrick", "Brick", Color.Lerp(Palette.WallBrick, Palette.SmokeGray, 0.34f), 0.55f, 0.6f, 1.3f);
            Material Paint(string name, Color c) => Surface("Street_" + name, "PaintSoft", c, 0.4f, 0.8f, 0.8f);
            _teal = Paint("Teal", Palette.PropContainer * 1.1f);
            _red = Paint("Red", Palette.EnemyRusher);
            _green = Paint("Green", Palette.PropAwningSage);
            _cream = Paint("Cream", Palette.WallCream);
            _amber = Paint("Amber", Palette.LanternAmber * 0.92f);
            _olive = Paint("Olive", Palette.GearOlive);
            _black = Paint("Black", Palette.BossBlack);
            _rustPaint = Paint("Rust", Palette.PropContainer2 * 1.12f);

            _zebra = Overlay("ZebraPaint", "Lane.png", Fade(Palette.HeroCream, 0.75f), 0.35f);
            _leaves = Overlay("LeafLitter", "Leaves.png", white, 0.15f);
            _rustStain = Overlay("RustStain", "Stain.png", Fade(Palette.WallTrim, 0.5f), 0.15f);
            _wetPatch = Overlay("RainPuddle", "Puddle.png", Fade(Color.Lerp(Palette.SmokeGray, Palette.DuskSky, 0.45f) * 0.78f, 0.8f), 0.97f); // half mirror: shows the evening sky
            _wetPatch.SetFloat("_Metallic", 0.85f);
            _stencilCargo = Overlay("Stencil_Cargo", "Stencil_Cargo.png", Fade(Palette.HeroCream, 0.8f), 0.3f);
            _stencilP = Overlay("Stencil_P", "Stencil_P.png", Fade(Palette.HeroCream, 0.7f), 0.3f);
            _stencilSlow = Overlay("Stencil_Slow", "Stencil_Slow.png", Fade(Palette.HeroCream, 0.7f), 0.3f);
            _stencilPaw = Overlay("Stencil_Paw", "Stencil_Paw.png", Fade(Palette.PropAwningWarm, 0.85f), 0.2f);

            _winCat = Lit("Window_Cat", "Window_Cat.png", 1.1f);
            _winWarm = Lit("Window_Warm", "Window_Warm.png", 0.95f);
            _winDark = Plain("Window_Dark", Palette.ShadowSlate * 0.55f, 0.92f, 0f);
            _screen = Lit("Screen", "Screen.png", 1.7f);
            _vending = Lit("VendingFront", "Vending.png", 1.5f);
            _server = Lit("ServerLeds", "Server.png", 2.0f);
            _clock = Lit("ClockFace", "Clock.jpg", 0.75f);
            _carGlass = Plain("CarGlass", Palette.ShadowSlate * 0.5f, 0.93f, 0f);
            _tail = Glow("TailLight", Palette.DangerCoral, 1.1f);
            _pond = Plain("Pond", Palette.PropContainer * 0.45f, 0.96f, 0f);
            _leafWarm = Plain("Leaf_Warm", Color.Lerp(Palette.RarityUncommon * 0.62f, Palette.LanternAmber, 0.24f), 0.25f, 0f);
            _ice = Plain("CrushedIce", Palette.HeroCream * 0.95f, 0.75f, 0f);
            _void = Plain("Void", Palette.ManholeVoid, 0f, 0f);

            _lanternRed = Glow("PaperLantern", Palette.DangerCoral, 1.0f);
            _sack = Surface("Burlap", "Fabric", Color.Lerp(Palette.PropCrateWood, Palette.WallCream, 0.55f), 1.1f, 0.4f, 1.4f);
            _gas = Paint("Gas", Palette.PropGasRed * 1.1f);
            _leafSprite = AlphaSprite("FallingLeaf", "Leaf.png");

            _posters = new[] { Printed("Poster_Wanted", "Poster_Wanted.jpg", 0.1f), Printed("Poster_Fish", "Poster_Fish.jpg", 0.1f), Printed("Poster_Milk", "Poster_Milk.jpg", 0.1f) };
            _boards = new[]
            {
                Printed("Board_Pho", "Board_Pho.jpg", 0.3f), Printed("Board_Fruit", "Board_Fruit.jpg", 0.3f), Printed("Board_Fish", "Board_Fish.jpg", 0.3f),
                Printed("Board_BanhMi", "Board_BanhMi.jpg", 0.3f), Printed("Board_Parts", "Board_Parts.jpg", 0.3f)
            };
            _boardMarket = Printed("Board_ToMarket", "Board_ToMarket.jpg", 0.3f);
            _boardGarage = Printed("Board_ToTech", "Board_ToTech.jpg", 0.3f);
            _boardBus = Printed("Board_Bus", "Board_Bus.jpg", 0.3f);
            _boardFuel = Printed("Board_Fuel", "Board_Fuel.jpg", 0.3f);
            _boardTickets = Printed("Board_Tickets", "Board_Tickets.jpg", 0.3f);
            _boardCoach = Printed("Board_Coach", "Board_Coach.jpg", 0.3f);
            _fuelPrices = Printed("Board_FuelPrices", "Board_FuelPrices.jpg", 0.3f);
            _pumpDial = Printed("PumpDial", "PumpDial.jpg", 0.3f);
            LoadNorthMaterials();
        }

        /// <summary>Picture that glows by itself: windows, screens, machine fronts.</summary>
        private static Material Lit(string name, string tex, float strength)
        {
            Material m = Plain(name, Palette.EarthDark, 0.6f, 0f);
            m.SetTexture("_EmissionMap", Tex(tex, clamp: true));
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            m.SetColor("_EmissionColor", Color.white * strength);
            return m;
        }
    }
}
#endif
