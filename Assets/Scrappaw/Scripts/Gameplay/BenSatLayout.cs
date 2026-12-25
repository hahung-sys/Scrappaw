using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Single source of truth for Map 3 "Thị Trấn Bến Sắt". The numbers are those of the whole town, 280 x 280 m around
    /// the origin; so far only its south and south-east can be entered: the southern station, the streets in front of the
    /// supermarket and the goods yard. Later parts move the northern wall, not what stands here.
    /// </summary>
    public static class BenSatLayout
    {
        /// <summary>Middle lines of the walls around the open part.</summary>
        public const float WestWall = -65f, EastWall = 132f, SouthWall = -132.4f, NorthWall = 9f;
        public const float StreetSouth = -62f, StreetNorth = -16f, Avenue = 0f, Lane = 61f, WestLane = -60f;
        /// <summary>Level of the ballast. Low enough to hide behind the platform, too high for a step.</summary>
        public const float TrackBed = -0.8f;
        /// <summary>The edge of the platforms, and the middle lines of the two tracks.</summary>
        public const float PlatformEdge = -118f, RampRun = 4f, NearTrack = -119.85f, FarTrack = -127.2f;
        /// <summary>The goods spur, laid into the street.</summary>
        public const float Spur = 117f;

        /// <summary>Rooms whose roofs are cut away for the camera, between the outer faces of their walls.</summary>
        public static readonly Rect StationHouse = Rect.MinMaxRect(-30f, -104f, 30f, -92f), Pharmacy = Rect.MinMaxRect(-52f, -54f, -37f, -42f), Grocery = Rect.MinMaxRect(-31f, -54f, -13f, -42f),
            Hardware = Rect.MinMaxRect(12f, -54f, 31f, -41f), Depot = Rect.MinMaxRect(68f, -53f, 102f, -28f);
        /// <summary>The coach one can walk through, standing at the platform, and the tin roof over the benches.</summary>
        public static readonly Rect Coach = Rect.MinMaxRect(-24f, -121.3f, -4f, -118f), Canopy = Rect.MinMaxRect(-30f, -114.6f, 30f, -105.6f);

        private static readonly TerrainPiece[] Pieces =
        {
            new TerrainPiece { name = "CoachFloor", center = Coach.center, size = Coach.size, deck = true }
        };

        private static readonly TerrainPiece[] Sunken =
        {
            new TerrainPiece
            {
                name = "TrackBed", low = TrackBed, high = TrackBed, center = new Vector2((WestWall + EastWall) * 0.5f, (SouthWall + PlatformEdge) * 0.5f),
                size = new Vector2(EastWall - WestWall, PlatformEdge - SouthWall)
            },
            // Ways up, cut into the edge at both ends of the platform and by the goods yard
            Ramp(-50f, 5f), Ramp(47f, 5f), Ramp(104f, 6f)
        };

        private static readonly MapLineDef[] Walls =
        {
            new MapLineDef("S", WestWall, SouthWall, EastWall, SouthWall), new MapLineDef("N", WestWall, NorthWall, EastWall, NorthWall),
            new MapLineDef("W", WestWall, SouthWall, WestWall, NorthWall), new MapLineDef("E", EastWall, SouthWall, EastWall, NorthWall)
        };

        private static readonly MapLineDef[] Roads =
        {
            new MapLineDef("PhoGa", WestWall + 1f, StreetSouth, EastWall - 1f, StreetSouth), new MapLineDef("PhoMeoVang", WestWall + 1f, StreetNorth, EastWall - 1f, StreetNorth),
            new MapLineDef("DaiLo", Avenue, StreetSouth, Avenue, StreetNorth), new MapLineDef("NgoKho", Lane, StreetSouth, Lane, StreetNorth), new MapLineDef("NgoTay", WestLane, StreetSouth, WestLane, StreetNorth)
        };

        private static readonly MapLineDef[] Rails =
        {
            new MapLineDef("Near", WestWall + 1f, NearTrack, EastWall - 1f, NearTrack), new MapLineDef("Far", WestWall + 1f, FarTrack, EastWall - 1f, FarTrack), new MapLineDef("Spur", Spur, -58f, Spur, 3f)
        };

        // Has to come before Map, which asks it for heights
        private static readonly RaidMapDef Ground = new RaidMapDef { pieces = Pieces, sunken = Sunken };

        public static readonly RaidMapDef Map = new RaidMapDef
        {
            id = RaidMapId.BenSat, sceneName = "BenSat", number = "Khu 3", name = "Thị Trấn Bến Sắt", place = "Bến Sắt",
            features = "Ga tàu cũ, phố ga, kho hàng, bãi container • 200 × 145 m",
            area = Rect.MinMaxRect(-66f, -134f, 134f, 11f), open = new[] { Rect.MinMaxRect(WestWall + 1f, SouthWall + 0.8f, EastWall - 1f, NorthWall - 1f) },
            walls = Walls, roads = Roads, rails = Rails, builtUp = true, pieces = Pieces, sunken = Sunken,
            rolledExtracts = new[] { "G1", "G2" }, unlockQuest = "q16_hunter", unlockHint = "Hạ Đại Ca Sẹo (Khu 1), rồi Thợ Săn Chột (Khu 2)",
            covered = new[] { StationHouse, Canopy, Coach, Pharmacy, Grocery, Hardware, Depot },
            openZone = Zone("town", "Đường Phố Bến Sắt", "PHỐ", "Đường giao thông giữa các dãy nhà", -66f, 134f, -134f, 11f, Palette.FloorAsphalt, 1),
            zones = new[]
            {
                Zone("railway", "Ga Tàu Nam", "GA TÀU", "Phòng chờ • Kho hành lý • Toa khách bỏ lại", -46f, 46f, -131.4f, -91f, Palette.WallBrick, 1),
                Zone("square", "Quảng Trường Ga", "QUẢNG TRƯỜNG", "Tượng mèo • Bến xe buýt • Bãi xe máy", -64f, 46f, -91f, -69f, Palette.FloorTile, 1),
                Zone("shops", "Phố Thuốc & Tạp Hóa", "PHỐ THUỐC", "Thuốc men • Đồ ăn", -56f, -8f, -55f, -24f, Palette.PropAwningSage, 1),
                Zone("tools", "Dãy Kim Khí & Quán Ăn", "KIM KHÍ", "Đồ nghề • Phụ tùng • Đồ ăn", 8f, 56f, -55f, -24f, Palette.PropAwningWarm, 1),
                Zone("goods_hall", "Kho Hàng Ga", "KHO HÀNG", "Hòm súng đạn • Linh kiện • Lính gác", 66f, 104f, -55f, -24f, Palette.EnemyGuard, 3),
                Zone("goods_yard", "Bãi Hàng Ga", "BÃI HÀNG", "Container • Cần trục • Lối ra G1", 50f, 131f, -117f, -69f, Palette.PropContainer, 2),
                Zone("mart", "Bãi Xe Siêu Thị Mèo Vàng", "SIÊU THỊ", "Khoảng trống lớn • Cửa cuốn còn khóa", -40f, 40f, -22f, 8f, Palette.HouseOchre, 2),
                Zone("spur", "Cuối Đường Ray", "ĐƯỜNG RAY", "Toa hàng • Lối ra G2", 106f, 131f, -55f, 8f, Palette.WallTrim, 2)
            },
            enemySpawns = new[]
            {
                // station
                new EnemySpawnDef(EnemyArchetype.Scav, At(20f, -111f), At(20f, -111f), At(36f, -108f), At(38f, -114f), At(4f, -116f)).With("gun_glock19"),
                new EnemySpawnDef(EnemyArchetype.Scav, At(2f, -98f), At(2f, -98f), At(-10f, -96f), At(-4f, -88f), At(8f, -100.4f)).With("gun_sawnoff"),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(20f, -123.4f), At(20f, -123.4f), At(44f, -123.4f), At(-2f, -123.4f)),
                // square and Phố Ga
                new EnemySpawnDef(EnemyArchetype.Scav, At(-24f, -76f), At(-24f, -76f), At(-44f, -66f), At(-48f, -78f), At(-20f, -65f)).With("gun_glock19"),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(24f, -64f), At(24f, -64f), At(46f, -60f), At(30f, -76f), At(4f, -64f)).With("gun_uzi"),
                // the two blocks
                new EnemySpawnDef(EnemyArchetype.Scav, At(-34f, -48f), At(-34f, -48f), At(-34f, -39f), At(-14f, -39f), At(-50f, -39f)).With("gun_sawnoff"),
                new EnemySpawnDef(EnemyArchetype.Scav, At(33.6f, -39f), At(33.6f, -39f), At(16f, -39f), At(2f, -36f), At(48f, -39f)).With("gun_glock19"),
                // goods depot
                new EnemySpawnDef(EnemyArchetype.Guard, At(82f, -36f), At(82f, -36f), At(92f, -36.4f), At(92f, -46f), At(80f, -45.6f)).With("gun_ak74m"),
                new EnemySpawnDef(EnemyArchetype.Guard, At(85f, -58f), At(85f, -58f), At(66f, -58f), At(63f, -30f), At(100f, -60f)).With("gun_ak74m"),
                new EnemySpawnDef(EnemyArchetype.RoboVacuum, At(76f, -44f), At(76f, -44f), At(85f, -40.6f), At(85f, -47f)),
                // goods yard
                new EnemySpawnDef(EnemyArchetype.Guard, At(84f, -84f), At(84f, -84f), At(100f, -84f), At(100f, -98f), At(72f, -98f)).With("gun_m870"),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(60f, -110f), At(60f, -110f), At(82f, -112f), At(98f, -110f), At(58f, -88f)).With("gun_uzi"),
                // in front of the supermarket
                new EnemySpawnDef(EnemyArchetype.Sniper, At(30f, 3.4f), At(30f, 3.4f), At(24f, 4f)).With("gun_mosin"),
                new EnemySpawnDef(EnemyArchetype.Scav, At(-18f, -8f), At(-18f, -8f), At(-34f, -14f), At(-2f, -15f), At(0f, 2f)).With("gun_sawnoff"),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(52f, -14f), At(52f, -14f), At(84f, -16f), At(63f, -20f), At(50f, 0f)),
                // end of the spur
                new EnemySpawnDef(EnemyArchetype.Guard, At(112f, -12f), At(112f, -12f), At(112f, -40f), At(124f, -44f), At(124f, -14f)).With("gun_ak74m")
            },
            airdropSpots = new[] { At(-34f, -62f, 0f), At(22.6f, -84f, 0f), At(6f, -5f, 0f), At(62f, -80f, 0f), At(79.4f, -4f, 0f), At(-54f, -8f, 0f) }
        };

        private static MapZoneDef Zone(string id, string name, string label, string subtitle, float x0, float x1, float z0, float z1, Color color, int danger) => new MapZoneDef
        {
            id = id, name = name, shortLabel = label, subtitle = subtitle, center = new Vector2((x0 + x1) * 0.5f, (z0 + z1) * 0.5f), size = new Vector2(x1 - x0, z1 - z0), color = color, danger = danger
        };

        /// <summary>A spot on the topmost floor.</summary>
        public static Vector3 At(float x, float z, float above = 0.1f) => new Vector3(x, Ground.Top(x, z) + above, z);

        private static TerrainPiece Ramp(float x, float width)
            => new TerrainPiece { name = "TrackRamp", center = new Vector2(x, PlatformEdge + RampRun * 0.5f), size = new Vector2(width, RampRun), low = TrackBed };
    }
}
