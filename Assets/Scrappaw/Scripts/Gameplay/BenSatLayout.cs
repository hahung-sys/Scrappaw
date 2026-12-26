using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Single source of truth for Map 3 "Thị Trấn Bến Sắt", 270 x 272 m around the origin. Blocks between three streets
    /// from west to east; the south belongs to the railway. The quarry lies below the streets, the building site above.
    /// </summary>
    public static class BenSatLayout
    {
        /// <summary>Middle lines of the walls around the open part.</summary>
        public const float WestWall = -138f, EastWall = 132f, SouthWall = -132.4f, NorthWall = 139f;
        /// <summary>Middle lines of the streets: three from west to east, the others between them.</summary>
        public const float StreetSouth = -62f, StreetNorth = -16f, StreetFar = 50f, Avenue = 0f, Lane = 61f, WestLane = -60f, Passage = 43f;
        /// <summary>The cutting of the southern tracks ends here, in a tunnel mouth.</summary>
        public const float TrackWest = -65f;
        /// <summary>Level of the ballast. Low enough to hide behind the platform, too high for a step.</summary>
        public const float TrackBed = -0.8f;
        /// <summary>The edge of the platforms, and the middle lines of the two tracks.</summary>
        public const float PlatformEdge = -118f, RampRun = 4f, NearTrack = -119.85f, FarTrack = -127.2f;
        /// <summary>Levels of the quarry and of the building site.</summary>
        public const float Terrace = -1.1f, Pit = -2.2f, Slab = 1.8f, Deck = 3.4f;
        /// <summary>The goods spur, laid into the street. It runs on to the wagon works in the north.</summary>
        public const float Spur = 117f;

        /// <summary>Rooms whose roofs are cut away for the camera, between the outer faces of their walls.</summary>
        public static readonly Rect StationHouse = Rect.MinMaxRect(-30f, -104f, 30f, -92f), Pharmacy = Rect.MinMaxRect(-52f, -54f, -37f, -42f), Grocery = Rect.MinMaxRect(-31f, -54f, -13f, -42f),
            Hardware = Rect.MinMaxRect(12f, -54f, 31f, -41f), Depot = Rect.MinMaxRect(68f, -53f, 102f, -28f),
            Mart = Rect.MinMaxRect(-37.4f, 8f, 37.4f, 42f), School = Rect.MinMaxRect(-132f, -38f, -78f, -25f), TubeWest = Rect.MinMaxRect(-131f, 14f, -124f, 26f), TubeMiddle = Rect.MinMaxRect(-108f, 14f, -101f, 26f), TubeFront = Rect.MinMaxRect(-116.5f, -5f, -109.5f, 7f), TubeBroken = Rect.MinMaxRect(-101.4f, 14f, -94.4f, 26f),
            TubeNorth = Rect.MinMaxRect(-97f, 31f, -90f, 42f), Turbines = Rect.MinMaxRect(-42f, 84f, 4f, 110f), Works = Rect.MinMaxRect(56f, 84f, 90f, 112f), NightMarket = Rect.MinMaxRect(-126f, 92f, -92f, 116f);
        /// <summary>The coach one can walk through, standing at the platform, and the tin roof over the benches.</summary>
        public static readonly Rect Coach = Rect.MinMaxRect(-24f, -121.3f, -4f, -118f), Canopy = Rect.MinMaxRect(-30f, -114.6f, 30f, -105.6f);

        /// <summary>The two steps of the quarry, the concrete floor of the building site and the scaffold on it.</summary>
        public static readonly Rect QuarryRim = Rect.MinMaxRect(-132f, -126f, -76f, -76f), QuarryPit = Rect.MinMaxRect(-122f, -118f, -90f, -90f), SiteSlab = Rect.MinMaxRect(58f, 18f, 98f, 38f), SiteDeck = Rect.MinMaxRect(74f, 31f, 94f, 37f);

        /// <summary>The house with the red cross. Its door is in the middle of the southern wall and only opens to its key.</summary>
        public static readonly Rect RedHouse = Rect.MinMaxRect(-86.5f, 31f, -78f, 42f);
        /// <summary>The powder store of the quarry: brick all around, its doorway in the south has been walled up.</summary>
        public static readonly Rect BlastStore = Rect.MinMaxRect(-86.5f, -92f, -79.5f, -86f);
        /// <summary>What lies inside the two: nothing in there can be reached through the walls.</summary>
        public static readonly Rect RedHouseFloor = Rect.MinMaxRect(-86f, 31.5f, -78.5f, 41.5f), BlastStoreFloor = Rect.MinMaxRect(-86.1f, -91.6f, -79.9f, -86.4f);
        public static readonly PlaceDef BlastWall = new PlaceDef("town_blast_store", -83f, -91.8f);
        /// <summary>The wet floor in the turbine hall, on the short way to the main switch. Around it: west of the sets or through the control room.</summary>
        public static readonly Rect Leak = Rect.MinMaxRect(-17f, 99.2f, -8.4f, 103.2f);
        /// <summary>The main switch, in the middle of the board on the northern wall of the hall. The cat stands south of it.</summary>
        public static readonly Vector2 Breaker = new Vector2(-14f, 109.08f);
        /// <summary>Behind the lorry in the north-west.</summary>
        public static readonly Vector2 TruckExit = new Vector2(-126.6f, 120.6f);

        // The vestibule of K-09 under the black market. Everything in it is given from its middle, north is up:
        // landing -> watch room -> hall, from there to the south the drain with G5 and to the east the gas and the store.
        public static readonly Vector2 Cellar = new Vector2(280f, 110f);
        public static readonly Rect Landing = Rect.MinMaxRect(-26f, -6f, -14f, 7f), WatchRoom = Rect.MinMaxRect(-14f, -8f, 2f, 7f), Vestibule = Rect.MinMaxRect(2f, -8f, 20f, 9f),
            Drain = Rect.MinMaxRect(5f, -18f, 17f, -8f), GasWay = Rect.MinMaxRect(20f, -3f, 28f, 3f), Store = Rect.MinMaxRect(28f, -5f, 38f, 6f);
        /// <summary>Middles of the doorways, each 3.2 m wide.</summary>
        public static readonly Vector2 DoorWatch = new Vector2(-14f, 0f), DoorHall = new Vector2(2f, -2f), DoorDrain = new Vector2(11f, -8f), DoorGas = new Vector2(20f, 0f), DoorStore = new Vector2(28f, 0f);
        public static readonly Vector2 Ladder = new Vector2(-23f, 5.6f), Broker = new Vector2(-17.4f, 4.6f), PressureDoor = new Vector2(11f, 8.6f), DrainExit = new Vector2(11f, -14f), WatchCamera = new Vector2(-6f, 6.5f);
        /// <summary>The poisoned part, a little shorter than its corridor. Nobody has to go through it to get home.</summary>
        public static readonly Rect Gas = Rect.MinMaxRect(20.8f, -3f, 27.6f, 3f);
        public static Vector3 Under(float x, float z, float above = 0.1f) => new Vector3(Cellar.x + x, above, Cellar.y + z);
        /// <summary>The strong room in the north-east corner of the night market, its door in the south, and the hatch in it.</summary>
        public static readonly Rect Shaft = Rect.MinMaxRect(-100.2f, 108.6f, -92.5f, 115.5f), ShaftFloor = Rect.MinMaxRect(-99.7f, 109.1f, -92.5f, 115.5f);
        public const float ShaftDoor = -98.2f;
        public static readonly Vector2 Hatch = new Vector2(-94.8f, 113.4f);

        public static readonly PlaceDef[] DigSpots =
        {
            new PlaceDef("town_dig_quarry", -130f, -78f, 24f), new PlaceDef("town_dig_school", -134.6f, -30f, 80f), new PlaceDef("town_dig_spur", 128.6f, 28f, -30f)
        };
        /// <summary>The ranger went on from the forest. His papers and those of the people he asked.</summary>
        public static readonly PlaceDef[] Notes =
        {
            new PlaceDef("town_station", 8f, -100f, 14f, 0.05f), new PlaceDef("town_school", -126.6f, -28.9f, -12f, 0.05f), new PlaceDef("town_power", -3.4f, 98.7f, 16f, 0.05f), new PlaceDef("town_redhouse", -80.4f, 39f, -10f, 0.05f),
            new PlaceDef("k09_market", -102.4f, 110.6f, 12f, 0.05f), new PlaceDef("k09_watch", Cellar.x - 11.6f, Cellar.y + 5.4f, -14f, 0.05f), new PlaceDef("k09_ranger", Cellar.x + 14.6f, Cellar.y + 7.2f, 18f, 0.05f)
        };

        private static readonly TerrainPiece[] Pieces =
        {
            new TerrainPiece { name = "CoachFloor", center = Coach.center, size = Coach.size, deck = true },
            new TerrainPiece { name = "SiteSlab", center = SiteSlab.center, size = SiteSlab.size, low = Slab, high = Slab }, new TerrainPiece { name = "SiteDeck", center = SiteDeck.center, size = SiteDeck.size, low = Deck, high = Deck },
            Slope("SiteRampSouth", 66f, 14f, 5f, 8f, 0f, 0f, Slab), Slope("SiteRampWest", 54f, 31f, 5f, 8f, 90f, 0f, Slab), Slope("SiteDeckRamp", 70.5f, 34f, 3f, 7f, 90f, Slab, Deck)
        };

        private static readonly TerrainPiece[] Sunken =
        {
            new TerrainPiece
            {
                name = "TrackBed", low = TrackBed, high = TrackBed, center = new Vector2((TrackWest + EastWall) * 0.5f, (SouthWall + PlatformEdge) * 0.5f),
                size = new Vector2(EastWall - TrackWest, PlatformEdge - SouthWall)
            },
            // Ways up, cut into the edge at both ends of the platform and by the goods yard
            Ramp(-50f, 5f), Ramp(47f, 5f), Ramp(104f, 6f),
            new TerrainPiece { name = "QuarryRim", center = QuarryRim.center, size = QuarryRim.size, low = Terrace, high = Terrace }, new TerrainPiece { name = "QuarryPit", center = QuarryPit.center, size = QuarryPit.size, low = Pit, high = Pit },
            Slope("QuarryRampNorth", -104f, -73f, 7f, 6f, 0f, Terrace, 0f), Slope("QuarryRampEast", -73f, -100f, 7f, 6f, 90f, Terrace, 0f),
            Slope("PitRampNorth", -112f, -87f, 6f, 6f, 0f, Pit, Terrace), Slope("PitRampEast", -87f, -108f, 6f, 6f, 90f, Pit, Terrace)
        };

        private static readonly MapLineDef[] Walls =
        {
            new MapLineDef("S", WestWall, SouthWall, EastWall, SouthWall), new MapLineDef("N", WestWall, NorthWall, EastWall, NorthWall),
            new MapLineDef("W", WestWall, SouthWall, WestWall, NorthWall), new MapLineDef("E", EastWall, SouthWall, EastWall, NorthWall)
        };

        private static readonly MapLineDef[] Roads =
        {
            new MapLineDef("PhoGa", WestWall + 1f, StreetSouth, EastWall - 1f, StreetSouth), new MapLineDef("PhoMeoVang", WestWall + 1f, StreetNorth, EastWall - 1f, StreetNorth), new MapLineDef("PhoBac", WestWall + 1f, StreetFar, EastWall - 1f, StreetFar),
            new MapLineDef("DaiLo", Avenue, StreetSouth, Avenue, StreetNorth), new MapLineDef("NgoKho", Lane, StreetSouth, Lane, StreetNorth), new MapLineDef("NgoTay", WestLane, StreetSouth, WestLane, NorthWall - 1f),
            new MapLineDef("NgoSieuThi", Passage, StreetNorth, Passage, NorthWall - 1f)
        };

        private static readonly MapLineDef[] Rails =
        {
            new MapLineDef("Near", TrackWest + 1f, NearTrack, EastWall - 1f, NearTrack), new MapLineDef("Far", TrackWest + 1f, FarTrack, EastWall - 1f, FarTrack), new MapLineDef("Spur", Spur, -58f, Spur, 134f)
        };

        // Has to come before Map, which asks it for heights
        private static readonly RaidMapDef Ground = new RaidMapDef { pieces = Pieces, sunken = Sunken };

        public static readonly RaidMapDef Map = new RaidMapDef
        {
            id = RaidMapId.BenSat, sceneName = "BenSat", number = "Khu 3", name = "Thị Trấn Bến Sắt", place = "Bến Sắt",
            features = "Ga tàu, siêu thị, mỏ đá, nhà máy điện • 270 × 272 m",
            area = Rect.MinMaxRect(-139.5f, -134f, 133.5f, 140.5f), open = new[] { Rect.MinMaxRect(WestWall + 1f, SouthWall + 0.8f, EastWall - 1f, NorthWall - 1f) },
            walls = Walls, roads = Roads, rails = Rails, builtUp = true, pieces = Pieces, sunken = Sunken,
            cellar = new CellarDef
            {
                area = new Rect(Cellar.x - 40f, Cellar.y - 40f, 80f, 80f), hatch = At(Hatch.x, Hatch.y - 1.8f), foot = Under(Ladder.x, Ladder.y - 1.6f),
                zone = Zone("k09", "Tiền Sảnh K-09", "HẦM K-09", "Cò Mũ Phớt • Camera • Khí độc • Lối ra G5", Cellar.x - 40f, Cellar.x + 40f, Cellar.y - 40f, Cellar.y + 40f, Palette.ArmorBlue, 3)
            },
            rolledExtracts = new[] { "G1", "G2" }, unlockQuest = "q16_hunter", unlockHint = "Hạ Đại Ca Sẹo (Khu 1), rồi Thợ Săn Chột (Khu 2)",
            covered = new[] { StationHouse, Canopy, Coach, Pharmacy, Grocery, Hardware, Depot, Mart, School, TubeWest, TubeMiddle, TubeNorth, TubeFront, TubeBroken, Turbines, Works, NightMarket, RedHouse, BlastStore },
            openZone = Zone("town", "Đường Phố Bến Sắt", "PHỐ", "Đường giao thông giữa các dãy nhà", -139.5f, 133.5f, -134f, 140.5f, Palette.FloorAsphalt, 1),
            zones = new[]
            {
                Zone("railway", "Ga Tàu Nam", "GA TÀU", "Phòng chờ • Kho hành lý • Toa khách bỏ lại", -46f, 46f, -131.4f, -91f, Palette.WallBrick, 1),
                Zone("square", "Quảng Trường Ga", "QUẢNG TRƯỜNG", "Tượng mèo • Bến xe buýt • Bãi xe máy", -64f, 46f, -91f, -69f, Palette.FloorTile, 1),
                Zone("shops", "Phố Thuốc & Tạp Hóa", "PHỐ THUỐC", "Thuốc men • Đồ ăn", -56f, -8f, -55f, -24f, Palette.PropAwningSage, 1),
                Zone("tools", "Dãy Kim Khí & Quán Ăn", "KIM KHÍ", "Đồ nghề • Phụ tùng • Đồ ăn", 8f, 56f, -55f, -24f, Palette.PropAwningWarm, 1),
                Zone("goods_hall", "Kho Hàng Ga", "KHO HÀNG", "Hòm súng đạn • Linh kiện • Lính gác", 66f, 104f, -55f, -24f, Palette.EnemyGuard, 3),
                Zone("goods_yard", "Bãi Hàng Ga", "BÃI HÀNG", "Container • Cần trục • Lối ra G1", 50f, 131f, -117f, -69f, Palette.PropContainer, 2),
                Zone("mart", "Siêu Thị Mèo Vàng", "SIÊU THỊ", "Bãi xe • Quầy hàng • Kho sau", -53f, 40f, -22f, 43f, Palette.HouseOchre, 2),
                Zone("spur", "Đường Ray Nhánh", "ĐƯỜNG RAY", "Toa hàng • Đường lên xưởng", 106f, 131f, -55f, 43f, Palette.WallTrim, 2),
                Zone("quarry", "Mỏ Đá Lộ Thiên", "MỎ ĐÁ", "Quản Đốc Mỏ • Kho mìn • Lối ra G3", -136f, -67f, -131.4f, -69f, Palette.SmokeGray, 3),
                Zone("school", "Trường Học Cũ", "TRƯỜNG HỌC", "Lớp học • Thư viện • Đầu Gấu ở sân", -136f, -67f, -55f, -24f, Palette.HouseMint, 2),
                Zone("tubes", "Khu Nhà Ống & Dấu X Đỏ", "NHÀ ỐNG", "Hẻm nhỏ • Nhà bỏ hoang • Dấu X đỏ", -136f, -67f, -8f, 43f, Palette.HouseRose, 2),
                Zone("site", "Công Trường", "CÔNG TRƯỜNG", "Sàn cao • Giàn giáo • Lão Pháo Dây", 48f, 105f, 9f, 43f, Palette.PropCrateWood, 3),
                Zone("power", "Nhà Máy Điện", "NHÀ MÁY ĐIỆN", "Cầu Dao Tổng • Đại Tá Sắt • Đội Tốc Độ", -52f, 36f, 58f, 137f, Palette.ArmorBlue, 3),
                Zone("works", "Xưởng & Bãi Toa Tàu", "XƯỞNG", "Nhà xưởng • Toa hỏng • Lối ra G2", 50f, 131f, 58f, 137f, Palette.PropContainer2, 2),
                Zone("market", "Trạm Gác & Chợ Ngầm", "CHỢ NGẦM", "Chốt chặn • Sạp hàng lậu • Lối ra G4", -136f, -67f, 58f, 137f, Palette.CatnipPurple, 3)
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
                new EnemySpawnDef(EnemyArchetype.Shielder, At(112f, -12f), At(112f, -12f), At(112f, -40f), At(124f, -44f), At(124f, -14f)).With("gun_glock19"),
                // quarry
                new EnemySpawnDef(EnemyArchetype.Guard, At(-112f, -80f), At(-112f, -80f), At(-94f, -80f), At(-116f, -96f)).With("gun_ak74m"),
                new EnemySpawnDef(EnemyArchetype.Scav, At(-80f, -118f), At(-80f, -118f), At(-104f, -122f), At(-82f, -97f)).With("gun_sawnoff"),
                // school
                new EnemySpawnDef(EnemyArchetype.Scav, At(-104f, -46f), At(-104f, -46f), At(-124f, -46f), At(-84f, -48f)).With("gun_glock19"),
                // tube houses
                new EnemySpawnDef(EnemyArchetype.Scav, At(-114f, 10f), At(-114f, 10f), At(-90f, 10f), At(-74f, 10f)).With("gun_sawnoff"),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(-90f, 28f), At(-90f, 28f), At(-114f, 28f), At(-128f, 28f)).With("gun_uzi").Feuding(),
                // supermarket
                new EnemySpawnDef(EnemyArchetype.RoboVacuum, At(0f, 24.4f), At(0f, 24.4f), At(-21.6f, 24.4f), At(21.6f, 24.4f)),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(24f, 37f), At(24f, 37f), At(-10f, 37f), At(30f, 20f)).With("gun_uzi").Feuding(),
                // building site
                new EnemySpawnDef(EnemyArchetype.Sniper, At(86f, 33f), At(86f, 33f), At(78f, 33f)).With("gun_mosin"),
                new EnemySpawnDef(EnemyArchetype.Shielder, At(78f, 24f), At(78f, 24f), At(64f, 24f), At(92f, 24f)).With("gun_glock19"),
                // power station
                new EnemySpawnDef(EnemyArchetype.Guard, At(-18f, 98f), At(-18f, 98f), At(-29f, 87.6f), At(-2f, 104f)).With("gun_ak74m"),
                new EnemySpawnDef(EnemyArchetype.Guard, At(8.4f, 73f), At(8.4f, 73f), At(-20f, 72f), At(-46f, 75f)).With("gun_ak74m").Feuding(),
                // wagon works
                new EnemySpawnDef(EnemyArchetype.Guard, At(69.4f, 92f), At(69.4f, 92f), At(73f, 78f), At(98f, 78f)).With("gun_uzi"),
                new EnemySpawnDef(EnemyArchetype.Scav, At(110f, 116f), At(110f, 116f), At(110f, 90f), At(100f, 124f)).With("gun_glock19"),
                // checkpoint
                new EnemySpawnDef(EnemyArchetype.Shielder, At(-104f, 70f), At(-104f, 70f), At(-80f, 70f), At(-80f, 100f), At(-126f, 72f)).With("gun_glock19").Feuding(),
                // The four bosses, each in the most open place of his block
                new EnemySpawnDef(EnemyArchetype.BossColonel, At(-15f, 71f), At(-15f, 71f), At(-27f, 74f), At(-1f, 73f)).With("colonel"),
                new EnemySpawnDef(EnemyArchetype.Speeder, At(-24f, 67f), At(-24f, 67f), At(-42f, 75f), At(-5f, 76f)).With("gun_uzi"),
                new EnemySpawnDef(EnemyArchetype.Speeder, At(-11f, 68f), At(-11f, 68f), At(0f, 78f), At(-30f, 70f)).With("gun_uzi"),
                new EnemySpawnDef(EnemyArchetype.Speeder, At(-19f, 74f), At(-19f, 74f), At(4f, 75f), At(-23f, 77f)).With("gun_uzi"),
                new EnemySpawnDef(EnemyArchetype.BossCrackers, At(65f, 25f), At(65f, 25f), At(64f, 32f), At(75f, 26f)),
                new EnemySpawnDef(EnemyArchetype.BossForeman, At(-105f, -102f), At(-105f, -102f), At(-115f, -98f), At(-97f, -105f)),
                new EnemySpawnDef(EnemyArchetype.BossBully, At(-118f, -47f), At(-118f, -47f), At(-110f, -50f), At(-83f, -50f)),
                // The recovery squad of K-09 comes down the northern street and is at war with everybody
                new EnemySpawnDef(EnemyArchetype.Recovery, At(-88f, 52f), At(-88f, 52f), At(-33f, 51f), At(8f, 53f)).With("gun_ak74m").Feuding(),
                new EnemySpawnDef(EnemyArchetype.Recovery, At(-91f, 48f), At(-91f, 48f), At(-28f, 48f), At(6f, 48f)).With("gun_uzi").Feuding(),
                new EnemySpawnDef(EnemyArchetype.Recovery, At(-95f, 52f), At(-95f, 52f), At(-42f, 47f), At(0f, 48f)).With("gun_m870").Feuding(),
                // Under the market: those who watch the vestibule
                new EnemySpawnDef(EnemyArchetype.Recovery, Under(-4f, 3f), Under(-4f, 3f), Under(-3f, -5f), Under(-10f, -5f)).With("gun_ak74m"),
                new EnemySpawnDef(EnemyArchetype.Recovery, Under(6f, 5f), Under(6f, 5f), Under(16f, 5f), Under(16f, -1f)).With("gun_uzi"),
                new EnemySpawnDef(EnemyArchetype.Shielder, Under(11f, -4f), Under(11f, -4f), Under(6f, -4f), Under(16f, -5f)).With("gun_glock19")
            },
            relays = new[]
            {
                new RelayDef { id = "bensat_spur", name = "Cuối Đường Ray Nhánh", where = "Lề phố phía bắc, sát tường đông", pos = At(128.6f, 47f, 0f), yaw = 0f, spawn = At(128.6f, 44.2f, 1f) },
                new RelayDef { id = "bensat_tubes", name = "Sau Khu Nhà Ống", where = "Góc phố phía bắc nhà ống, sát tường tây", pos = At(-134.4f, 48f, 0f), yaw = 0f, spawn = At(-134.4f, 45.2f, 1f) },
                new RelayDef { id = "bensat_coal", name = "Bãi Than Nhà Máy Điện", where = "Góc tây bắc bãi than", pos = At(-46.4f, 134.6f, 0f), yaw = 0f, spawn = At(-46.8f, 131.8f, 1f) }
            },
            powerHint = "Cổng phía sau xe tải chưa có điện — đóng Cầu Dao Tổng trong Nhà Máy Điện!",
            airdropSpots = new[] { At(-34f, -62f, 0f), At(22.6f, -84f, 0f), At(6f, -5f, 0f), At(62f, -80f, 0f), At(79.4f, -4f, 0f), At(-54f, -8f, 0f), At(-98f, -62f, 0f), At(-88f, 50f, 0f), At(10f, 52f, 0f), At(88f, 50f, 0f), At(40f, 100f, 0f) }
        };

        private static MapZoneDef Zone(string id, string name, string label, string subtitle, float x0, float x1, float z0, float z1, Color color, int danger) => new MapZoneDef
        {
            id = id, name = name, shortLabel = label, subtitle = subtitle, center = new Vector2((x0 + x1) * 0.5f, (z0 + z1) * 0.5f), size = new Vector2(x1 - x0, z1 - z0), color = color, danger = danger
        };

        /// <summary>A spot on the topmost floor.</summary>
        public static Vector3 At(float x, float z, float above = 0.1f) => new Vector3(x, Ground.Top(x, z) + above, z);

        /// <summary>From low to high; with yaw 0 it climbs to the north, with 90 to the east.</summary>
        private static TerrainPiece Slope(string name, float x, float z, float width, float run, float yaw, float low, float high)
            => new TerrainPiece { name = name, center = new Vector2(x, z), size = new Vector2(width, run), yaw = yaw, low = low, high = high };

        private static TerrainPiece Ramp(float x, float width)
            => new TerrainPiece { name = "TrackRamp", center = new Vector2(x, PlatformEdge + RampRun * 0.5f), size = new Vector2(width, RampRun), low = TrackBed };
    }
}
