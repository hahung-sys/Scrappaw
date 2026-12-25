using System.Linq;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    public struct MapZoneDef
    {
        public string id;
        public string name;
        public string shortLabel;
        public string subtitle;
        public Vector2 center;
        public Vector2 size;
        public Color color;
        public int danger;

        public bool Contains(Vector3 p)
        {
            return Mathf.Abs(p.x - center.x) <= size.x * 0.5f && Mathf.Abs(p.z - center.y) <= size.y * 0.5f;
        }
    }

    public struct EnemySpawnDef
    {
        public EnemyArchetype type;
        public Vector3 home;
        public Vector3[] route;
        public string gun; // of the catalogue; null: fights as its kind does in the market
        public bool feuds; // with those of the other side who do so too
        public int pack;   // hounds and their master share a number, 0: none

        public EnemySpawnDef(EnemyArchetype type, Vector3 home, params Vector3[] route)
        {
            this.type = type;
            this.home = home;
            this.route = route;
            gun = null;
            feuds = false;
            pack = 0;
        }

        public EnemySpawnDef With(string gunId)
        {
            gun = gunId;
            return this;
        }

        public EnemySpawnDef Feuding()
        {
            feuds = true;
            return this;
        }

        public EnemySpawnDef Pack(int number)
        {
            pack = number;
            return this;
        }
    }

    /// <summary>
    /// Single source of truth for Map 1 "Khu Hẻm Chợ Cũ": edges, walls, roads,
    /// districts (mini-map + zone banner), enemy spawn table with patrol routes,
    /// airdrop landing spots. Shared by the Editor builder, GameManager and HUD.
    /// </summary>
    public static partial class HemChoCuLayout
    {
        /// <summary>
        /// The edges of the map, each on its own. The west has been moved out for the petrol station, the north for the
        /// boarding house and the scrapyard, the east for the canal and the depot. The south stays.
        /// </summary>
        public const float West = -125f, East = 125f, South = -90f, North = 125f;
        /// <summary>Middle lines of the four streets, for the paint on the ground and for the map.</summary>
        public const float AvenueWest = -31f, AvenueEast = 31f, StreetSouth = -31f, StreetNorth = 19f;
        /// <summary>The old west wall is open where the two streets run on to the station.</summary>
        public const float OldWestWall = -88f, StationWestWall = -123f, StationSouthWall = -45f, StationNorthWall = 26f;
        /// <summary>The old north wall is open where the two avenues run on, to the boarding house in the west and the scrapyard in the east.</summary>
        public const float OldNorthWall = 88f, NorthWall = 123f, MotelEastWall = -23f, HillWestWall = 23f;
        private const float HalfOpening = 6f;

        /// <summary>AI never paths south of this line (bunker is a safe zone).</summary>
        public const float BunkerNorthZ = -62.5f;

        public static readonly MapZoneDef StreetZone = new MapZoneDef
        {
            id = "street", name = "Đường Phố Hẻm Chợ", shortLabel = "PHỐ", subtitle = "Đường giao thông giữa các phân khu",
            center = new Vector2((West + East) * 0.5f, (South + North) * 0.5f), size = new Vector2(East - West, North - South), color = Palette.FloorAsphalt, danger = 1
        };

        /// <summary>Middle lines of the walls around the map, 2 m thick. The builder makes them, the map draws them.</summary>
        public static readonly MapLineDef[] Walls = new[]
        {
            new MapLineDef("N_West", -90f, OldNorthWall, AvenueWest - HalfOpening, OldNorthWall),
            new MapLineDef("N_Middle", AvenueWest + HalfOpening, OldNorthWall, AvenueEast - HalfOpening, OldNorthWall),
            new MapLineDef("N_East", AvenueEast + HalfOpening, OldNorthWall, 90f, OldNorthWall),
            new MapLineDef("S", -90f, -88f, 90f, -88f),
            new MapLineDef("W_South", OldWestWall, -90f, OldWestWall, StreetSouth - HalfOpening),
            new MapLineDef("W_Middle", OldWestWall, StreetSouth + HalfOpening, OldWestWall, StreetNorth - HalfOpening),
            new MapLineDef("W_North", OldWestWall, StreetNorth + HalfOpening, OldWestWall, 90f),
            new MapLineDef("Station_S", StationWestWall - 1f, StationSouthWall, OldWestWall - 1f, StationSouthWall),
            new MapLineDef("Station_N", StationWestWall - 1f, StationNorthWall, OldWestWall - 1f, StationNorthWall),
            new MapLineDef("Station_W", StationWestWall, StationSouthWall + 1f, StationWestWall, StationNorthWall - 1f),
            new MapLineDef("Motel_W", OldWestWall, OldNorthWall + 1f, OldWestWall, NorthWall - 1f),
            new MapLineDef("Motel_E", MotelEastWall, OldNorthWall + 1f, MotelEastWall, NorthWall - 1f),
            new MapLineDef("Motel_N", OldWestWall - 1f, NorthWall, MotelEastWall + 1f, NorthWall),
            new MapLineDef("Hill_W", HillWestWall, OldNorthWall + 1f, HillWestWall, NorthWall - 1f),
            new MapLineDef("Hill_E", 88f, OldNorthWall + 1f, 88f, NorthWall - 1f),
            new MapLineDef("Hill_N", HillWestWall - 1f, NorthWall, 89f, NorthWall),
        }.Concat(EastWalls).ToArray();

        private static readonly MapLineDef[] Roads = new[]
        {
            new MapLineDef("West", AvenueWest, -87f, AvenueWest, NorthWall - 1f), new MapLineDef("East", AvenueEast, -87f, AvenueEast, NorthWall - 1f),
            new MapLineDef("South", StationWestWall + 1f, StreetSouth, 87f, StreetSouth), new MapLineDef("North", StationWestWall + 1f, StreetNorth, 87f, StreetNorth),
        }.Concat(EastRoads).ToArray();

        /// <summary>What lies between the walls. The rest of the square map is other people's houses.</summary>
        private static readonly Rect[] Open = new[]
        {
            Rect.MinMaxRect(-88f, -88f, 88f, 88f), Rect.MinMaxRect(StationWestWall, StationSouthWall, -88f, StationNorthWall),
            Rect.MinMaxRect(OldWestWall, OldNorthWall, MotelEastWall, NorthWall), Rect.MinMaxRect(HillWestWall, OldNorthWall, 88f, NorthWall)
        }.Concat(EastOpen).ToArray();

        public static MapZoneDef Bunker => Zones[0];

        public static readonly MapZoneDef[] Zones = new[]
        {
            new MapZoneDef { id = "bunker",    name = "Hầm Trú Ẩn Bunker",        shortLabel = "BUNKER",    subtitle = "Vùng an toàn • NPC, Kho đồ, Độ súng",
                             center = new Vector2(0f, -74f),  size = new Vector2(40f, 20f), color = Palette.FloorBunker,   danger = 0 },
            new MapZoneDef { id = "entry",     name = "Sân Cổng & Trạm Gác Cũ",    shortLabel = "CỔNG",      subtitle = "Chốt barie, bốt gác, kiện tiếp tế",
                             center = new Vector2(0f, -46f),  size = new Vector2(36f, 24f), color = Palette.WallTrim,      danger = 1 },
            new MapZoneDef { id = "market",    name = "Chợ Đêm Trung Tâm",          shortLabel = "CHỢ ĐÊM",   subtitle = "10 sạp hàng • Két thu ngân • Bình gas",
                             center = new Vector2(0f, -6f),   size = new Vector2(56f, 44f), color = Palette.FloorTile,     danger = 2 },
            new MapZoneDef { id = "diner",     name = "Quán Ăn Đêm & Tạp Hóa",      shortLabel = "QUÁN ĂN",   subtitle = "Tủ mát, kho bếp, tủ thuốc",
                             center = new Vector2(-56f, -10f),size = new Vector2(38f, 38f), color = Palette.PropAwningWarm,danger = 1 },
            new MapZoneDef { id = "garage",    name = "Bãi Xe & Xưởng Cơ Khí",      shortLabel = "GARAGE",    subtitle = "Xe bỏ hoang • Ắc quy • Can xăng",
                             center = new Vector2(-55f, 42f), size = new Vector2(44f, 46f), color = Palette.PropContainer, danger = 2 },
            new MapZoneDef { id = "warehouse", name = "Kho Hàng Sau Chợ",           shortLabel = "KHO BOSS",  subtitle = "BOSS Đại Ca Sẹo • Phòng Két VIP khóa",
                             center = new Vector2(0f, 46f),   size = new Vector2(48f, 42f), color = Palette.WallBrick,     danger = 3 },
            new MapZoneDef { id = "tech",      name = "Phố Điện Tử & Phòng Máy Chủ", shortLabel = "ĐIỆN TỬ",  subtitle = "Robot tuần tra • Máy phát điện Trạm Biến Áp",
                             center = new Vector2(54f, 42f),  size = new Vector2(42f, 44f), color = Palette.EnemyGuard,    danger = 2 },
            new MapZoneDef { id = "container", name = "Bãi Container Đông Nam",     shortLabel = "CONTAINER", subtitle = "Mê cung container • Bắn tỉa • Cổng điện E4",
                             center = new Vector2(56f, -14f), size = new Vector2(42f, 48f), color = Palette.GearOlive,     danger = 2 },
            new MapZoneDef { id = "station",   name = "Trạm Xăng & Bến Xe Cũ",     shortLabel = "TRẠM XĂNG", subtitle = "Trụ bơm dễ nổ • Kho khóa • Phụ tùng xe",
                             center = new Vector2(-106f, -14f), size = new Vector2(34f, 60f), color = Palette.PropGasRed,  danger = 2 },
            new MapZoneDef { id = "motel",     name = "Nhà Trọ Mèo Hoang",         shortLabel = "NHÀ TRỌ",   subtitle = "Phòng 204 khóa • Tường nứt • Tủ áo cũ",
                             center = new Vector2(-58f, 105.5f), size = new Vector2(58f, 33f), color = Palette.HouseRose, danger = 2 },
            new MapZoneDef { id = "scrap",     name = "Bãi Phế Liệu & Chốt Đồi",   shortLabel = "PHẾ LIỆU",  subtitle = "Lão Thợ Rèn • Gò cao • Bắn tỉa trên chốt",
                             center = new Vector2(62f, 105.5f), size = new Vector2(50f, 33f), color = Palette.PropContainer2, danger = 3 },
        }.Concat(EastZones).ToArray();

        /// <summary>Roof over the pumps, and the cashier's house behind it.</summary>
        public static readonly Rect StationCanopy = new Rect(-116.5f, -10.5f, 19f, 11f), StationHouse = new Rect(-116f, 6.5f, 18f, 7f);

        /// <summary>The locked half of the cashier's house, between the middle lines of its walls, and the roof of the bus shelter.</summary>
        public static readonly Rect StationStore = new Rect(-105f, 6.5f, 7f, 7f), StationShelter = new Rect(-105.5f, -22.8f, 2.2f, 5.6f);

        /// <summary>Feet of the petrol pumps. The islands are far enough apart that one going up leaves the other standing.</summary>
        public static readonly Vector3[] FuelPumps =
        {
            new Vector3(-108.9f, 0.16f, -8f), new Vector3(-105.1f, 0.16f, -8f), new Vector3(-108.9f, 0.16f, -1.9f), new Vector3(-105.1f, 0.16f, -1.9f)
        };

        // ---------------------------------------------------------------- boarding house, on a grid of walls

        /// <summary>
        /// Middle lines of the walls. West to east: outer wall, both sides of the corridor, west side of the lobby, outer
        /// wall. South to north: front, two partitions, back.
        /// </summary>
        public const float MotelW = -82f, CorridorW = -74f, CorridorE = -71f, LobbyW = -61f, MotelE = -50f, MotelS = 99f, Motel1 = 106.4f, Motel2 = 113.8f, MotelN = 121.4f;

        /// <summary>The room that only its key opens, and the two that somebody has bricked up.</summary>
        public static readonly Rect Room204 = Rect.MinMaxRect(CorridorE, Motel2, LobbyW, MotelN), Room205 = Rect.MinMaxRect(CorridorE, Motel1, LobbyW, Motel2), MotelStore = Rect.MinMaxRect(LobbyW, Motel2, MotelE, MotelN);
        private static readonly Rect MotelRoof = Rect.MinMaxRect(MotelW, MotelS, MotelE, MotelN);

        // ---------------------------------------------------------------- mound of the scrapyard

        public const float MoundHeight = 1.8f, LookoutHeight = 3.9f;
        public static readonly Rect Mound = Rect.MinMaxRect(52f, 103f, 87f, 122f), Lookout = Rect.MinMaxRect(76f, 112f, 86f, 121f), Forge = Rect.MinMaxRect(54f, 113.4f, 66f, 121.4f), ForgeRoof = Rect.MinMaxRect(54f, 117.4f, 66f, 121.4f);

        private static readonly TerrainPiece[] Pieces = new[]
        {
            Level("ScrapMound", Mound, MoundHeight),
            Level("Lookout", Lookout, LookoutHeight),
            new TerrainPiece { name = "RampSouth", center = new Vector2(61f, 99.5f), size = new Vector2(6f, 7f), high = MoundHeight },
            new TerrainPiece { name = "RampWest", center = new Vector2(48.5f, 111.4f), size = new Vector2(6f, 7f), yaw = 90f, high = MoundHeight },
            new TerrainPiece { name = "LookoutStairs", center = new Vector2(73.2f, 115.2f), size = new Vector2(2.4f, 5.6f), yaw = 90f, low = MoundHeight, high = LookoutHeight },
        }.Concat(EastPieces).ToArray();

        private static TerrainPiece Level(string name, Rect r, float height) => new TerrainPiece { name = name, center = r.center, size = r.size, low = height, high = height };

        // ---------------------------------------------------------------- things to find

        /// <summary>Loose ground worth a crowbar.</summary>
        public static readonly PlaceDef[] DigSpots = new[]
        {
            new PlaceDef("motel_garden", -40.4f, 119.3f), new PlaceDef("motel_alley", -85.1f, 117.2f), new PlaceDef("scrap_mound", 84.3f, 105.4f), new PlaceDef("scrap_corner", 41f, 119.4f),
            new PlaceDef("station_back", -118.4f, 14.8f), new PlaceDef("station_yard", -98.9f, -42.9f),
        }.Concat(EastDigSpots).ToArray();

        /// <summary>Letters and papers. What they say stands in the catalogue under the same id.</summary>
        public static readonly PlaceDef[] Notes = new[]
        {
            new PlaceDef("station_log", -108.4f, 9.6f, 8f, 1.17f), new PlaceDef("bus_ticket", -101.1f, -24.1f, -12f, 0.55f), new PlaceDef("motel_ledger", -57.6f, 110.4f, 6f, 1.13f),
            new PlaceDef("motel_guest", -80.4f, 119.6f, 70f, 0.62f), new PlaceDef("smith_order", 64.7f, 118.2f, -10f, 1.0f), new PlaceDef("lookout_log", 84.9f, 113.2f, 14f, 0.36f),
        }.Concat(EastNotes).ToArray();

        /// <summary>
        /// Cracked walls, seen from the south, 2.4 m wide. A grenade or a launcher shell opens them.
        /// </summary>
        public static readonly PlaceDef[] CrackedWalls = new[] { new PlaceDef("motel_store", -55.5f, Motel2), new PlaceDef("motel_205", -66f, Motel1) }.Concat(EastCrackedWalls).ToArray();

        // Halls whose roof is cut away for the camera (warehouse, garage bays, cashier's house, boarding house, depot), the roof over the pumps, the bus shelter and the forge
        private static readonly Rect[] Covered = new[] { new Rect(-22f, 27f, 44f, 38f), new Rect(-73f, 52.5f, 34.5f, 10f), StationHouse, StationCanopy, StationShelter, MotelRoof, ForgeRoof }.Concat(EastCovered).ToArray();

        /// <summary>
        /// Balanced, well-spaced enemies with readable patrol loops (Duckov-like "Chill" pacing).
        /// Route points are snapped to the NavMesh at runtime, so they only need to be roughly correct.
        /// </summary>
        public static readonly EnemySpawnDef[] EnemySpawns = new[]
        {
            // Entry courtyard & streets
            new EnemySpawnDef(EnemyArchetype.Scav,   new Vector3(-8f, 0.1f, -34f),  new Vector3(-8f, 0f, -34f), new Vector3(8f, 0f, -36f), new Vector3(12f, 0f, -28f), new Vector3(-12f, 0f, -28f)),
            new EnemySpawnDef(EnemyArchetype.Scav,   new Vector3(30f, 0.1f, 10f),   new Vector3(30f, 0f, 10f), new Vector3(30f, 0f, -30f), new Vector3(24f, 0f, -40f), new Vector3(26f, 0f, 22f)),
            new EnemySpawnDef(EnemyArchetype.Scav,   new Vector3(-36f, 0.1f, 18f),  new Vector3(-36f, 0f, 18f), new Vector3(-30f, 0f, 4f), new Vector3(-30f, 0f, -30f), new Vector3(-36f, 0f, -36f)),
            // Central market
            new EnemySpawnDef(EnemyArchetype.Scav,   new Vector3(11f, 0.1f, -15f),  new Vector3(10f, 0f, -15f), new Vector3(10f, 0f, 4f), new Vector3(-10f, 0f, 4f), new Vector3(-11f, 0f, -8f)),
            new EnemySpawnDef(EnemyArchetype.Rusher, new Vector3(-4f, 0.1f, 2f),    new Vector3(-4f, 0f, 2f), new Vector3(4f, 0f, -2f), new Vector3(0f, 0f, 14f), new Vector3(-6f, 0f, -11f)),
            // Diner
            new EnemySpawnDef(EnemyArchetype.Scav,   new Vector3(-48f, 0.1f, -12f), new Vector3(-48f, 0f, -12f), new Vector3(-56f, 0f, -10f), new Vector3(-46f, 0f, 0f), new Vector3(-38f, 0f, -12f)),
            // Garage
            new EnemySpawnDef(EnemyArchetype.Rusher, new Vector3(-56f, 0.1f, 40f),  new Vector3(-56f, 0f, 40f), new Vector3(-40f, 0f, 44f), new Vector3(-56f, 0f, 26f), new Vector3(-70f, 0f, 42f)),
            new EnemySpawnDef(EnemyArchetype.RoboVacuum, new Vector3(-52f, 0.1f, 56f), new Vector3(-62f, 0f, 56f), new Vector3(-48f, 0f, 56f), new Vector3(-52f, 0f, 47f)),
            // Warehouse (Boss + escort)
            new EnemySpawnDef(EnemyArchetype.Guard,  new Vector3(-10f, 0.1f, 31f),  new Vector3(-10f, 0f, 31f), new Vector3(10f, 0f, 31f), new Vector3(10f, 0f, 22f), new Vector3(-10f, 0f, 22f)),
            new EnemySpawnDef(EnemyArchetype.Guard,  new Vector3(8f, 0.1f, 47f),    new Vector3(8f, 0f, 47f), new Vector3(-6f, 0f, 47f), new Vector3(0f, 0f, 42f)),
            new EnemySpawnDef(EnemyArchetype.BossScar, new Vector3(0f, 0.1f, 48f),  new Vector3(0f, 0f, 48f), new Vector3(-6f, 0f, 40f), new Vector3(6f, 0f, 40f)),
            // Tech district
            new EnemySpawnDef(EnemyArchetype.Guard,  new Vector3(38f, 0.1f, 30f),   new Vector3(38f, 0f, 30f), new Vector3(36f, 0f, 46f), new Vector3(46f, 0f, 18f), new Vector3(60f, 0f, 20f)),
            new EnemySpawnDef(EnemyArchetype.RoboVacuum, new Vector3(54f, 0.1f, 44f), new Vector3(48f, 0f, 44f), new Vector3(62f, 0f, 44f), new Vector3(62f, 0f, 38f), new Vector3(48f, 0f, 38f)),
            // Container yard
            new EnemySpawnDef(EnemyArchetype.Guard,  new Vector3(50f, 0.1f, -18f),  new Vector3(50f, 0f, -18f), new Vector3(60f, 0f, -15f), new Vector3(74f, 0f, -18f), new Vector3(56f, 0f, -36f)),
            new EnemySpawnDef(EnemyArchetype.Sniper, new Vector3(58f, 0.1f, 2f),    new Vector3(58f, 0f, 2f), new Vector3(54f, 0f, -2f)),
            // Petrol station and bus yard
            new EnemySpawnDef(EnemyArchetype.Guard,  new Vector3(-95.5f, 0.1f, 4.2f), new Vector3(-95.5f, 0f, 4.2f), new Vector3(-118f, 0f, 3.6f), new Vector3(-118.4f, 0f, -12f), new Vector3(-96.5f, 0f, -12f)),
            new EnemySpawnDef(EnemyArchetype.Scav,   new Vector3(-113.6f, 0.1f, -19f), new Vector3(-113.6f, 0f, -18f), new Vector3(-113.6f, 0f, -31f), new Vector3(-98f, 0f, -34f), new Vector3(-100.4f, 0f, -15f)),
            // Boarding house: one in the corridor, one between lobby and yard
            new EnemySpawnDef(EnemyArchetype.Rusher, new Vector3(-72.5f, 0.1f, 112f), new Vector3(-72.5f, 0f, 119.6f), new Vector3(-72.5f, 0f, 96f), new Vector3(-66f, 0f, 102.4f), new Vector3(-78f, 0f, 110f)),
            new EnemySpawnDef(EnemyArchetype.Scav,   new Vector3(-43f, 0.1f, 108f),  new Vector3(-43.6f, 0f, 112f), new Vector3(-44f, 0f, 99.8f), new Vector3(-55.5f, 0f, 103.4f), new Vector3(-31f, 0f, 108f)),
            // Scrapyard: its master at the forge, a marksman on the lookout
            new EnemySpawnDef(EnemyArchetype.Blacksmith, new Vector3(60f, MoundHeight + 0.1f, 112f), new Vector3(60f, MoundHeight, 112f), new Vector3(56f, MoundHeight, 107f), new Vector3(67f, MoundHeight, 106.6f)),
            new EnemySpawnDef(EnemyArchetype.Sniper, new Vector3(80f, LookoutHeight + 0.1f, 115f), new Vector3(79f, LookoutHeight, 114.4f), new Vector3(83.2f, LookoutHeight, 114.4f)),
        }.Concat(EastEnemies).ToArray();

        /// <summary>Open spaces where the mid-raid supply drop can land.</summary>
        public static readonly Vector3[] AirdropSpots =
        {
            new Vector3(0f, 0f, 19f),
            new Vector3(-30f, 0f, 32f),
            new Vector3(28f, 0f, -44f),
            new Vector3(-56f, 0f, 13f),
            new Vector3(76f, 0f, 26f),
            new Vector3(0f, 0f, -29f),
            new Vector3(-96.5f, 0f, -19.6f),
            new Vector3(-42f, 0f, 97f),
            new Vector3(44f, 0f, 97f),
        };

        public static readonly RaidMapDef Map = new RaidMapDef
        {
            id = RaidMapId.HemChoCu, sceneName = "HemChoCu", number = "Khu 1", name = "Hẻm Chợ Cũ", place = "Khu Chợ Cũ",
            features = "Phố chợ, trạm xăng, nhà trọ, bãi phế liệu, hầm kho ven kênh • 250 × 215 m",
            area = Rect.MinMaxRect(West, South, East, North), open = Open, walls = Walls, roads = Roads, hasBunker = true, northOfBunker = BunkerNorthZ, builtUp = true, pieces = Pieces, sunken = EastSunken,
            zones = Zones, openZone = StreetZone, enemySpawns = EnemySpawns, airdropSpots = AirdropSpots, covered = Covered,
            rolledExtracts = new[] { "E1", "E3" },
            relays = new[]
            {
                new RelayDef { id = "hemchocu_garage", name = "Bãi Xe & Xưởng Cơ Khí", where = "Sau tường tây của xưởng", pos = new Vector3(-84.4f, 0f, 62.4f), yaw = -60f, spawn = new Vector3(-81.8f, 1f, 61.2f) },
                new RelayDef { id = "hemchocu_tech", name = "Phố Điện Tử", where = "Lề đường phía bắc dãy nhà điện tử", pos = new Vector3(56.4f, 0f, 67.4f), yaw = 40f, spawn = new Vector3(53.6f, 1f, 66.8f) }
            },
            powerHint = "Nắp cống điện chưa có nguồn — khởi động Máy Phát ở Trạm Biến Áp (Phố Điện Tử)!"
        };
    }
}
