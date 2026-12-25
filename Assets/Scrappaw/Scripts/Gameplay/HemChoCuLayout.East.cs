using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    // The canal, the depot below the quay and the way out through the drain. Read once by the arrays of the other file: values on demand,
    // because nothing says which of the two files is set up first.
    public static partial class HemChoCuLayout
    {
        public const float OldEastWall = 88f, EastOuterWall = 124f;
        public const float CanalWest = 90f, CanalEast = 99f, CanalSouth = -64f, CanalNorth = 27f;
        public const float CanalWaterY = -1.6f, CanalBedY = -2.2f;
        public const float DepotWest = 103f, DepotEast = 122f, DepotSouth = -44f, DepotNorth = 12f, DepotY = -2.4f;
        public const float DepotRampX = 111f, DepotRampWidth = 7f, DepotRampRun = 8f;
        public const float E5X = 111f, E5Z = -56f;
        public const float ServiceBridgeWidth = 5f, SteelBridgeWidth = 4f, ServiceGap = 1.55f, SteelGap = 1.7f;
        public const string ServiceBridgePiece = "BridgeService", SteelBridgePiece = "BridgeSteel";
        public const string ServiceBridgeName = "Cầu công vụ", SteelBridgeName = "Cầu thép";
        public const float DepotStoreX = 112f, DepotStoreSouth = -27f, DepotStoreNorth = -15.5f, DepotStoreGapX = 116.2f;

        public static Rect Canal => Rect.MinMaxRect(CanalWest, CanalSouth, CanalEast, CanalNorth);
        public static Rect Depot => Rect.MinMaxRect(DepotWest, DepotSouth, DepotEast, DepotNorth);
        public static Rect DepotStore => Rect.MinMaxRect(DepotStoreX, DepotStoreSouth, DepotEast, DepotStoreNorth);

        public static MapLineDef[] EastWalls => new[]
        {
            new MapLineDef("E_South", OldEastWall, -90f, OldEastWall, StreetSouth - HalfOpening),
            new MapLineDef("E_Middle", OldEastWall, StreetSouth + HalfOpening, OldEastWall, StreetNorth - HalfOpening),
            new MapLineDef("E_North", OldEastWall, StreetNorth + HalfOpening, OldEastWall, 90f),
            new MapLineDef("Canal_N", OldEastWall + 1f, CanalNorth + 1f, EastOuterWall + 1f, CanalNorth + 1f),
            new MapLineDef("Canal_S", OldEastWall + 1f, CanalSouth - 1f, EastOuterWall + 1f, CanalSouth - 1f),
            new MapLineDef("Depot_E", EastOuterWall, CanalSouth, EastOuterWall, CanalNorth),
        };

        public static MapLineDef[] EastRoads => new[]
        {
            new MapLineDef("Cầu công vụ", OldEastWall - 1f, StreetNorth, 111f, StreetNorth),
            new MapLineDef("Cầu thép", OldEastWall - 1f, StreetSouth, 101f, StreetSouth),
            new MapLineDef("Bờ kè", 101f, CanalSouth, 101f, CanalNorth),
            new MapLineDef("Hầm kho", DepotRampX, DepotSouth, DepotRampX, DepotNorth),
        };

        public static Rect[] EastOpen => new[]
        {
            Rect.MinMaxRect(CanalEast, CanalSouth, EastOuterWall - 1f, CanalNorth),
            Rect.MinMaxRect(OldEastWall, StreetNorth - 6f, CanalWest, StreetNorth + 6f),
            Rect.MinMaxRect(OldEastWall, StreetSouth - 6f, CanalWest, StreetSouth + 6f),
            Rect.MinMaxRect(CanalWest, StreetNorth - ServiceBridgeWidth / 2f, CanalEast, StreetNorth + ServiceBridgeWidth / 2f),
            Rect.MinMaxRect(CanalWest, StreetSouth - SteelBridgeWidth / 2f, CanalEast, StreetSouth + SteelBridgeWidth / 2f),
        };

        public static MapZoneDef[] EastZones => new[]
        {
            new MapZoneDef
            {
                id = "canal", name = "Kênh Nước Đen", shortLabel = "KÊNH ĐEN", subtitle = "Hai cầu gãy • Đường sang Hầm Kho Ngầm",
                center = new Vector2(95.5f, -18.5f), size = new Vector2(15f, 91f), color = Palette.PropContainer, danger = 1
            },
            new MapZoneDef
            {
                id = "depot", name = "Hầm Kho Ngầm", shortLabel = "KHO NGẦM", subtitle = "Kho linh kiện • Cửa cống E5",
                center = new Vector2(113f, -18.5f), size = new Vector2(20f, 91f), color = Palette.WallTrim, danger = 3
            },
        };

        public static TerrainPiece[] EastSunken => new[]
        {
            Level("CanalBed", Canal, CanalBedY),
            Level("DepotFloor", Depot, DepotY),
        };

        public static TerrainPiece[] EastPieces => new[]
        {
            EastRamp("DepotRampNorth", DepotNorth - DepotRampRun * 0.5f, DepotY, 0f),
            EastRamp("DepotRampSouth", DepotSouth + DepotRampRun * 0.5f, 0f, DepotY),
            EastBridge(ServiceBridgePiece, StreetNorth, ServiceBridgeWidth, ServiceGap),
            EastBridge(SteelBridgePiece, StreetSouth, SteelBridgeWidth, SteelGap),
        };

        private static TerrainPiece EastRamp(string name, float z, float south, float north) => new TerrainPiece
        {
            name = name, center = new Vector2(DepotRampX, z), size = new Vector2(DepotRampWidth, DepotRampRun), low = south, high = north,
        };

        private static TerrainPiece EastBridge(string name, float z, float width, float gap) => new TerrainPiece
        {
            name = name, center = new Vector2(Canal.center.x, z), size = new Vector2(width, Canal.width), yaw = 90f, deck = true, gap = gap,
        };

        public static Rect[] EastCovered => new[] { Depot };

        public static EnemySpawnDef[] EastEnemies => new[]
        {
            new EnemySpawnDef(EnemyArchetype.Guard, new Vector3(110f, DepotY + 0.1f, -3f),
                new Vector3(110f, DepotY, -3f), new Vector3(117f, DepotY, -4.5f), new Vector3(117.5f, DepotY, -13f), new Vector3(109f, DepotY, -13.5f)),
            new EnemySpawnDef(EnemyArchetype.RoboVacuum, new Vector3(108.6f, DepotY + 0.1f, -19f),
                new Vector3(108.6f, DepotY, -19f), new Vector3(108.6f, DepotY, -31f), new Vector3(116f, DepotY, -33f), new Vector3(116f, DepotY, -29f)),
        };

        public static PlaceDef[] EastDigSpots => new[]
        {
            new PlaceDef("canal_west", 88.8f, 23.15f, 20f),
            new PlaceDef("canal_quay", 101.1f, -12.8f, 85f),
        };

        public static PlaceDef[] EastNotes => new[]
        {
            new PlaceDef("canal_bridge", 86.3f, 22f, 8f, 1.04f),
            new PlaceDef("depot_log", 105.9f, -24.5f, -10f, 1.04f),
        };

        public static PlaceDef[] EastCrackedWalls => new[] { new PlaceDef("depot_store", DepotStoreGapX, DepotStoreSouth) };
    }
}
