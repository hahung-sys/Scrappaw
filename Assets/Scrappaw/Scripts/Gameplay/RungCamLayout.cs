using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Single source of truth for Map 2 "Rừng Cấm Ngoại Ô" (250 x 250 m): ground levels, stream, zones, enemies and
    /// supply drops. A stream runs from the lake in the west to the north-east and cuts off the south.
    /// </summary>
    public static class RungCamLayout
    {
        public const float StreamBed = -1.1f, HillTop = 1.4f, LookoutDeck = 3.2f, TowerMound = 1.5f, SawmillFloor = 1.3f, CampFloor = 0.8f;
        private const float BankRun = 3.4f;

        // x, southern bank, northern bank. Level stretches carry the bridges.
        private static readonly Vector3[] Stream =
        {
            new Vector3(-125f, -64f, -6f), new Vector3(-100f, -64f, -6f), new Vector3(-68f, -62f, -8f), new Vector3(-54f, -40f, -26f),
            new Vector3(-36f, -31f, -23f), new Vector3(-24f, -31f, -23f), new Vector3(-8f, -38f, -30f), new Vector3(8f, -38f, -30f),
            new Vector3(28f, -33f, -25f), new Vector3(40f, -33f, -25f), new Vector3(58f, -20f, -9f), new Vector3(74f, 2f, 24f),
            new Vector3(86f, 34f, 64f), new Vector3(100f, 80f, 112f), new Vector3(125f, 80f, 112f)
        };

        /// <summary>Too deep to wade: blocks the way, not the bullets.</summary>
        public static readonly Rect DeepWater = new Rect(-94f, -54f, 20f, 38f);

        public static readonly Vector2[] Bridges = { new Vector2(-27f, -27f), new Vector2(0f, -34f), new Vector2(31f, -29f) };

        /// <summary>Where the trail wades the stream (x). Banks of earth hide the bed from here to the next way down in the west.</summary>
        public const float Ford = 66f, FordWidth = 6f;
        /// <summary>Banks of earth above the stream: x, 1 on the northern side. Nobody further back looks over them into the bed.</summary>
        public static readonly Vector2[] Levees =
        {
            new Vector2(43f, 0f), new Vector2(49f, 0f), new Vector2(55f, 0f), new Vector2(61.6f, 0f), new Vector2(70.4f, 0f),
            new Vector2(44f, 1f), new Vector2(50f, 1f), new Vector2(61.8f, 1f), new Vector2(70.2f, 1f), new Vector2(75f, 1f)
        };

        /// <summary>The old jetty by the lake house, from the bank out to the deep water.</summary>
        public static readonly Vector2 Pier = new Vector2(-79f, -11.4f);

        /// <summary>The boat landing in the south-west, out over the shallow end of the lake.</summary>
        public static readonly Vector2 PierWest = new Vector2(-104f, -60.5f);

        // The places around the old middle: where their houses stand, all open to the south
        public static readonly Vector2 GasRoof = new Vector2(88f, -84f), GasShop = new Vector2(75f, -94f), Garage = new Vector2(90f, -97f),
            ArmyHut = new Vector2(75f, 113.5f), Hatch = new Vector2(62.5f, 113f), Den = new Vector2(-107.5f, 110f), Cabin = new Vector2(-71f, 84f),
            BoatShed = new Vector2(-112.5f, -74f), MedRoom = new Vector2(-92f, 12.2f);
        /// <summary>Petrol pumps that blow up like barrels.</summary>
        public static readonly Vector2[] Pumps = { new Vector2(85f, -84f), new Vector2(91f, -84f) };
        /// <summary>Behind the locked doors: nothing in there can be reached through the walls.</summary>
        public static readonly Rect MedRoomFloor = new Rect(-95.2f, 9.6f, 6.4f, 5.4f), VaultFloor = new Rect(-27.6f, 74f, 11.6f, 12f);

        /// <summary>The bolted gate at the back of the camp and what the forest hides.</summary>
        public static readonly PlaceDef CampGate = new PlaceDef("forest_gate_camp", -70.8f, 61.4f);
        /// <summary>The ground there was level when the old wood was planted.</summary>
        public static readonly Rect LateRamp = new Rect(-72.4f, 61.9f, 3.2f, 3.2f);
        public static readonly Vector2 Blockhouse = new Vector2(-40f, 114.6f);
        public static readonly PlaceDef BlockhouseWall = new PlaceDef("forest_blockhouse", Blockhouse.x, Blockhouse.y - 2.8f);
        public static readonly Rect BlockhouseFloor = new Rect(Blockhouse.x - 3.3f, Blockhouse.y - 2.6f, 6.6f, 5.4f);
        // The cellar under the army store. Everything in it is given from its middle
        public static readonly Vector2 Cellar = new Vector2(260f, 110f);
        public static readonly Vector2 CellarLadder = new Vector2(-20.2f, 8.8f), CellarMerchant = new Vector2(-13.6f, 7.1f), CellarExit = new Vector2(20.5f, 1f);
        /// <summary>The bad air in the corridor.</summary>
        public static readonly Rect CellarGas = new Rect(4.6f, -3f, 10f, 6f);
        public static Vector3 Under(float x, float z, float above = 0.1f) => new Vector3(Cellar.x + x, above, Cellar.y + z);

        public static readonly PlaceDef[] DigSpots =
        {
            new PlaceDef("forest_dig_landing", -118.4f, -68.6f, 20f), new PlaceDef("forest_dig_east", 117f, -19f, 70f), new PlaceDef("forest_dig_north", 27.6f, 113.4f, -30f)
        };
        /// <summary>The papers of the lost ranger and of those who looked for him.</summary>
        public static readonly PlaceDef[] Notes =
        {
            new PlaceDef("forest_ranger_cabin", -18.7f, -76.3f, 12f, 0.03f), new PlaceDef("forest_lake_stilt", -84f, 13.2f, -10f, 0.03f), new PlaceDef("forest_watchtower", 8.3f, 21.7f, 20f, 0.03f),
            new PlaceDef("forest_pass_camp", -56.8f, 53f, -20f, 0.02f), new PlaceDef("forest_radio_tower", 55f, 45.6f, 15f, 0.02f), new PlaceDef("forest_sawmill", 8.6f, 81.4f, -8f, 0.03f),
            new PlaceDef("forest_stream_ford", 62.6f, -5.6f, 30f, 0.14f),
            new PlaceDef("forest_cellar_trader", Cellar.x - 17.4f, Cellar.y + 5.4f, 16f, 0.05f), new PlaceDef("forest_cellar_log", Cellar.x + 2.6f, Cellar.y - 3.8f, -14f, 0.05f)
        };
        /// <summary>Dead trees with crows on them: x, z, yaw. Beside the trails, a running cat passes under them.</summary>
        public static readonly Vector3[] CrowTrees =
        {
            new Vector3(8.4f, -56f, 10f), new Vector3(-42.6f, 17f, 60f), new Vector3(29f, 54.4f, -20f), new Vector3(-96.6f, 71f, 35f), new Vector3(112.6f, -8f, -40f), new Vector3(-12f, 104.4f, 15f)
        };
        /// <summary>Strings of cans across both ways up into the camp: x, z, yaw.</summary>
        public static readonly Vector3[] CanLines = { new Vector3(-60f, 34f, 0f), new Vector3(-41.3f, 50f, 90f) };

        private static readonly TerrainPiece[] Pieces =
        {
            // Out of the stream bed
            BankRamp(-60f, true), BankRamp(-60f, false), BankRamp(-33.4f, true), BankRamp(-33.4f, false),
            BankRamp(-5.4f, false), BankRamp(5.4f, true), BankRamp(37.4f, true), BankRamp(37.4f, false),
            BankRamp(Ford, true, FordWidth), BankRamp(Ford, false, FordWidth), BankRamp(93f, true), BankRamp(110f, true), BankRamp(110f, false),
            Bridge(0), Bridge(1), Bridge(2),
            new TerrainPiece { name = "Pier", center = Pier, size = new Vector2(2f, 9f), low = 0.05f, high = 0.05f, deck = true },
            new TerrainPiece { name = "PierWest", center = PierWest, size = new Vector2(2f, 9f), low = 0.05f, high = 0.05f, deck = true },
            Block("OutletHill", 0f, -109.5f, 26f, 26f, 2.4f), // the pipe comes out of it, there is no way up
            // Central hill with the ranger's lookout
            Block("Hill", 2f, 14f, 40f, 28f, HillTop),
            Slope("Hill_RampS", 2f, -2.5f, 6f, 5f, 0f, 0f, HillTop), Slope("Hill_RampW", -20.5f, 18f, 5f, 5f, 90f, 0f, HillTop),
            Block("Lookout", 10f, 20f, 5.5f, 5.5f, LookoutDeck), // solid: nobody gets lost under it
            Slope("Lookout_Stairs", 5.45f, 20f, 1.9f, 3.6f, 90f, HillTop, LookoutDeck),
            // Signal tower
            Block("TowerMound", 58f, 48f, 22f, 20f, TowerMound),
            Slope("Tower_RampS", 58f, 35.5f, 5f, 5f, 0f, 0f, TowerMound), Slope("Tower_RampW", 44.5f, 50f, 4.5f, 5f, 90f, 0f, TowerMound),
            // Sawmill
            Block("Sawmill", -4f, 74f, 50f, 26f, SawmillFloor),
            Slope("Sawmill_RampS", -4f, 58.5f, 7f, 5f, 0f, 0f, SawmillFloor), Slope("Sawmill_RampE", 23.5f, 74f, 5f, 5f, -90f, 0f, SawmillFloor),
            // Camp on the pass
            Block("Camp", -60f, 50f, 30f, 24f, CampFloor),
            Slope("Camp_RampS", -60f, 36.5f, 6f, 3f, 0f, 0f, CampFloor), Slope("Camp_RampE", -43.5f, 50f, 6f, 3f, -90f, 0f, CampFloor),
            Slope("Camp_RampN", CampGate.x, 63.5f, 3.2f, 3f, 180f, 0f, CampFloor) // behind the gate
        };

        // From the outlet over the three bridges to every place, and the old road to the checkpoint in the south-east
        private static readonly Vector2[][] Trails =
        {
            Path(0f, -92f, 0f, -76f, -2f, -62f, 1f, -48f, 0f, -39f, 0f, -29f, -2f, -16f, 2f, -5f),
            Path(-2f, -62f, -14f, -52f, -25f, -40f, -27f, -32f, -27f, -22f, -36f, -8f, -52f, 2f, -70f, 5f, -82f, 5f, -88f, 0f),
            Path(-36f, -8f, -46f, 14f, -58f, 26f, -60f, 35f),
            Path(1f, -48f, 16f, -46f, 28f, -40f, 31f, -34f, 31f, -24f, 32f, -8f, 38f, 10f, 52f, 22f, 58f, 33f),
            Path(-23f, 18f, -34f, 22f, -38f, 36f, -41f, 50f),
            Path(-34f, 22f, -28f, 40f, -14f, 50f, -4f, 56f),
            Path(38f, 10f, 32f, 30f, 40f, 44f, 42f, 50f),
            Path(40f, 44f, 34f, 62f, 26f, 74f),
            Path(34f, 62f, 50f, 76f, 70f, 83f),
            Path(16f, -46f, 34f, -60f, 52f, -66f, 72f, -70f, 97f, -73f),
            Path(52f, 22f, 60f, 14f, 65f, 9f),
            // Outer ring, from the checkpoint round by the east, the north and the west; and over the ford
            Path(97f, -73f, 108f, -74f, 118f, -74f),
            Path(104f, -74f, 104f, -86f, 104f, -98f),
            Path(110f, -74f, 114f, -50f, 109f, -22f, 106f, 8f, 111f, 40f, 108f, 62f, 110f, 78f),
            Path(110f, 114f, 104f, 117f, 90f, 108f, 72f, 106f),
            Path(58f, 79f, 62f, 90f, 66f, 100f, 72f, 106f),
            Path(72f, 106f, 40f, 108f, 6f, 110f, -30f, 108f, -62f, 110f, -79f, 104f),
            Path(-60f, 35f, -76f, 31f, -89f, 44f, -91f, 64f, -92f, 84f, -90f, 95f, -79f, 104f),
            Path(-89f, 44f, -103f, 32f, -107f, 12f, -98f, 2f, -88f, 0f),
            Path(-2f, -62f, -20f, -66f, -34f, -69f, -44f, -68f, -60f, -67.5f, -78f, -70f, -97f, -72f, -108f, -83f),
            Path(-44f, -68f, -55f, -58f, -60f, -51f),
            Path(-60f, -16f, -64f, -5f, -66f, 4.6f),
            Path(65f, 9f, 66f, 7f),
            Path(66f, -10f, 68f, -20f, 66f, -36f, 66f, -50f, 72f, -70f),
            Path(4f, -86f, 18f, -96f, 44f, -104f, 80f, -106f, 104f, -98f),
            Path(-5f, -88f, -18f, -93f, -44f, -106f, -80f, -104f, -108f, -83f),
            Path(-70.8f, 65.4f, -73f, 71f, -80f, 77f, -91.6f, 80f), // from the gate of the camp to the timber yard
            // To the ways out in the far corners
            Path(-90f, -96.5f, -94f, -103.4f, -98.5f, -107.4f),
            Path(-62f, 110f, -62.4f, 112f)
        };
        /// <summary>Where a trail goes on through the water, from the top of one slope to the top of the other.</summary>
        private static readonly Vector2[][] Fords = { Path(65.6f, 8f, 66f, 7.5f, 66f, -9f, 66f, -10f), Path(110f, 80f, 110f, 112f) };
        /// <summary>So many of the trails belong to the old middle of the map: the trees there were planted around these.</summary>
        public const int CoreTrails = 11, CoreZones = 6, CoreEnemies = 19;
        /// <summary>The same for the ring around it. Trails after these only take trees away.</summary>
        public const int PlantedTrails = 27;
        public const float CoreHalf = 100f;

        /// <summary>Things of the forest floor: x, z, yaw.</summary>
        public static readonly Vector3[] Thickets =
        {
            new Vector3(-7.5f, -44f, 20f), new Vector3(9f, -23f, 70f), new Vector3(-33f, -15f, 10f), new Vector3(-51f, 9f, 40f), new Vector3(-48.5f, 28f, 80f),
            new Vector3(-31f, 45f, 15f), new Vector3(-17f, 54f, 50f), new Vector3(10f, 53f, 0f), new Vector3(43f, 24f, 60f), new Vector3(47f, 33f, 30f), new Vector3(27f, -47f, 45f), new Vector3(29f, 66f, 85f),
            new Vector3(-99f, 58f, 30f), new Vector3(-24f, 112f, 10f), new Vector3(34f, 104f, 60f), new Vector3(112f, 12f, 45f), new Vector3(107.5f, -38f, 15f), new Vector3(50f, -100f, 70f),
            new Vector3(-52f, -101f, 20f), new Vector3(-84f, -76f, 50f), new Vector3(71f, -21f, 35f), new Vector3(61f, 18f, 5f)
        },
        Twigs =
        {
            new Vector3(-55f, 31.5f, 10f), new Vector3(-30f, 37f, 80f), new Vector3(-9f, 52.5f, 35f), new Vector3(17f, 57f, 120f), new Vector3(53f, 28.5f, 60f),
            new Vector3(63.5f, 31f, 15f), new Vector3(-19f, -47f, 100f), new Vector3(27f, -13f, 70f), new Vector3(-31f, 13f, 20f), new Vector3(31f, 79f, 45f),
            new Vector3(-93.2f, 74f, 25f), new Vector3(8f, 111.6f, 70f), new Vector3(105f, -4f, 110f), new Vector3(30f, -98.6f, 40f), new Vector3(67.8f, -44f, 85f), new Vector3(-58.6f, -56f, 15f)
        },
        Traps = // two in the stream beside the bridges, the others where one would like to cut a corner
        {
            new Vector3(-22f, -27.5f, 0f), new Vector3(35.6f, -29f, 30f), new Vector3(-30f, 29f, 60f), new Vector3(25f, 34f, 10f), new Vector3(-13f, 41f, 45f), new Vector3(46f, 66f, 80f)
        };

        // Has to come before Map, which asks it for heights
        private static readonly RaidMapDef Ground = new RaidMapDef { stream = Stream, streamBed = StreamBed, pieces = Pieces };

        public static readonly RaidMapDef Map = new RaidMapDef
        {
            id = RaidMapId.RungCam, sceneName = "RungCamNgoaiO", number = "Khu 2", name = "Rừng Cấm Ngoại Ô", place = "Rừng Cấm",
            features = "Đồi, suối, xưởng cưa, hầm quân nhu • 250 × 250 m",
            half = 125f, rolledExtracts = new[] { "F1", "F2" },
            powerHint = "Tời cáp chưa có điện, hãy bật Tháp Viễn Thông!",
            stream = Stream, streamBed = StreamBed, pieces = Pieces, trails = Trails, fords = Fords, lake = DeepWater,
            covered = new[] { new Rect(-20f, -77.1f, 8f, 2.6f), new Rect(-88.5f, 13f, 9f, 3f), new Rect(-27.6f, 80f, 47.6f, 6.4f), // ranger's hut, lake house, sawmill
                new Rect(81.5f, -87.75f, 13f, 7.5f), new Rect(71f, -93.2f, 8f, 2.4f), new Rect(85f, -96f, 10f, 2.7f), new Rect(69f, 114.5f, 12f, 2.7f),
                new Rect(-74.5f, 84.8f, 7f, 2.2f), new Rect(-116.5f, -73f, 8f, 2.3f), new Rect(-95.2f, 9.4f, 6.4f, 5.6f) }, // petrol station, army hut, cabin, boat shed, medical store
            cellar = new CellarDef
            {
                area = new Rect(Cellar.x - 40f, Cellar.y - 40f, 80f, 80f), hatch = At(Hatch.x, Hatch.y - 4.7f), foot = Under(CellarLadder.x, CellarLadder.y - 1.6f),
                zone = Zone("cellar", "Hầm Quân Nhu", "HẦM QUÂN NHU", "Thương nhân • Khí độc • Cống Ngầm F5", Cellar.x, Cellar.y, 80f, 80f, Palette.EnemyGuard, 2)
            },
            openZone = Zone("woods", "Rừng Già & Khe Suối", "RỪNG", "Đường mòn giữa các phân khu", 0f, 0f, 250f, 250f, Palette.PropAwningSage, 1),
            zones = new[]
            {
                Zone("outlet", "Miệng Cống Xả & Bìa Rừng Nam", "BÌA RỪNG", "Lối ra từ Trạm Bơm • Lán kiểm lâm", 0f, -78f, 56f, 36f, Palette.WallTrim, 1),
                Zone("lake", "Hồ Nước Lặng & Nhà Sàn", "HỒ", "Đồ ăn • Thuốc men", -80f, -34f, 38f, 62f, Palette.ArmorBlue, 1),
                Zone("hill", "Đồi Trung Tâm & Chòi Canh", "ĐỒI", "Nhìn xa • Lính bắn tỉa", 2f, 14f, 44f, 34f, Palette.GearOlive, 2),
                Zone("camp", "Trại Phỉ Đường Đèo", "TRẠI PHỈ", "Đạn dược • Can xăng • Ắc quy", -60f, 50f, 36f, 32f, Palette.PropAwningWarm, 2),
                Zone("tower", "Tháp Viễn Thông Rỉ Sét", "THÁP", "Phát sóng để mở F4 • Tiếp tế", 58f, 48f, 30f, 32f, Palette.EnemyGuard, 2),
                Zone("sawmill", "Xưởng Cưa Hoang", "XƯỞNG CƯA", "Thợ Săn Chột • Phòng két", -4f, 73f, 56f, 38f, Palette.WallBrick, 3),
                Zone("gas", "Trạm Xăng & Gara Rừng", "TRẠM XĂNG", "Đồ nghề, phụ tùng • Dễ bị úp sọt", 89.5f, -82f, 47f, 60f, Palette.PropGasRed, 1),
                Zone("army", "Kho Quân Nhu & Sân Cửa Hầm", "QUÂN NHU", "Súng đạn, máy móc • Lính gác", 72f, 108f, 32f, 20f, Palette.EnemyGuard, 2),
                Zone("den", "Bãi Gỗ & Hang Thú", "HANG THÚ", "Tời cáp F4 • Đồ thợ rừng • Chó hoang", -87.5f, 98.5f, 61f, 37f, Palette.PropCrateWood, 2),
                Zone("dock", "Bến Thuyền Cũ", "BẾN THUYỀN", "Cửa cống F3 • Hàng ghe mắc cạn", -109.5f, -84.5f, 17f, 55f, Palette.ArmorBlue, 1)
            },
            enemySpawns = new[]
            {
                // edge of the forest and paths
                new EnemySpawnDef(EnemyArchetype.Scav, At(-14f, -52f), At(-14f, -52f), At(14f, -54f), At(20f, -44f), At(-20f, -44f)).With("gun_glock19"),
                new EnemySpawnDef(EnemyArchetype.Scav, At(50f, -50f), At(50f, -50f), At(76f, -60f), At(60f, -36f)).With("gun_sawnoff"),
                new EnemySpawnDef(EnemyArchetype.Scav, At(-54f, -62f), At(-54f, -62f), At(-34f, -48f), At(-48f, -76f)).With("gun_glock19"),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(-14f, -26f), At(-14f, -26f), At(16f, -22f), At(26f, -8f)),
                new EnemySpawnDef(EnemyArchetype.Feral, At(-48f, -34f, 0f), At(-48f, -34f, 0f), At(-60f, -36f, 0f)),
                new EnemySpawnDef(EnemyArchetype.Feral, At(-44f, -31f, 0f), At(-44f, -31f, 0f), At(-57f, -33f, 0f)),
                new EnemySpawnDef(EnemyArchetype.Feral, At(80f, -20f), At(80f, -20f), At(66f, -26f), At(84f, -40f)),
                new EnemySpawnDef(EnemyArchetype.Feral, At(83f, -17f), At(83f, -17f), At(69f, -23f), At(87f, -37f)),
                // hill
                new EnemySpawnDef(EnemyArchetype.Sniper, At(10f, 20f), At(10f, 20f), At(11f, 18.6f)),
                new EnemySpawnDef(EnemyArchetype.Scav, At(-8f, 8f), At(-8f, 8f), At(2f, 4f), At(2f, -10f), At(-26f, 18f)).With("gun_sawnoff"),
                new EnemySpawnDef(EnemyArchetype.ForestScout, At(-14f, 25f), At(-14f, 25f), At(-15f, 12f)).With("gun_mosin"),
                // camp
                new EnemySpawnDef(EnemyArchetype.Rusher, At(-60f, 46f), At(-60f, 46f), At(-50f, 54f), At(-66f, 53f)),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(-60f, 30f), At(-60f, 30f), At(-36f, 34f), At(-36f, 52f)).With("gun_uzi"),
                // tower
                new EnemySpawnDef(EnemyArchetype.Guard, At(58f, 44f), At(58f, 44f), At(64f, 52f), At(50f, 50f), At(58f, 30f)).With("gun_ak74m"),
                new EnemySpawnDef(EnemyArchetype.ForestScout, At(66.4f, 48f), At(66.4f, 48f), At(65f, 53f)).With("gun_mosin"),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(34f, 70f), At(34f, 70f), At(36f, 48f), At(30f, 88f)).With("gun_uzi"),
                // sawmill: the hunter and his guards
                new EnemySpawnDef(EnemyArchetype.Guard, At(-12f, 68f), At(-12f, 68f), At(10f, 68f), At(-4f, 52f)).With("gun_ak74m"),
                new EnemySpawnDef(EnemyArchetype.Guard, At(12f, 78f), At(12f, 78f), At(-12f, 77f), At(-4f, 72f)).With("gun_ak74m"),
                new EnemySpawnDef(EnemyArchetype.BossHunter, At(3f, 74f), At(3f, 74f), At(-9f, 75f), At(1f, 69f)).With("gun_pkm"),
                // the ring around it: petrol station, the road east, army store, den, landing
                new EnemySpawnDef(EnemyArchetype.Scav, At(85f, -79f), At(85f, -79f), At(70f, -80f), At(84f, -90f), At(97f, -80f)).With("gun_sawnoff"),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(112f, -46f), At(112f, -46f), At(109f, -22f), At(106f, 6f)).With("gun_uzi"),
                new EnemySpawnDef(EnemyArchetype.Guard, At(75f, 108.4f), At(75f, 108.4f), At(62f, 107.6f), At(86f, 105f)).With("gun_ak74m"),
                new EnemySpawnDef(EnemyArchetype.ForestScout, At(56f, 105f), At(56f, 105f), At(64f, 104.4f)).With("gun_mosin"),
                new EnemySpawnDef(EnemyArchetype.Feral, At(-99f, 98f), At(-99f, 98f), At(-92.6f, 90.6f), At(-107f, 95f)).Feuding(),
                new EnemySpawnDef(EnemyArchetype.Feral, At(-101.6f, 96f), At(-101.6f, 96f), At(-94.6f, 88.8f), At(-109.6f, 93f)).Feuding(),
                new EnemySpawnDef(EnemyArchetype.Scav, At(-105f, -88f), At(-105f, -88f), At(-103.6f, -73f), At(-114f, -82f)).With("gun_glock19"),
                // the timber yard: bandits against the beasts, and the fox who rules the place
                new EnemySpawnDef(EnemyArchetype.Scav, At(-80.4f, 84.4f), At(-80.4f, 84.4f), At(-88f, 90.8f), At(-90.4f, 76f)).With("gun_glock19").Feuding(),
                new EnemySpawnDef(EnemyArchetype.Scav, At(-82f, 80f), At(-82f, 80f), At(-83.6f, 92.8f), At(-91.6f, 72f)).With("gun_sawnoff").Feuding(),
                new EnemySpawnDef(EnemyArchetype.BossFox, At(-107.4f, 100.6f), At(-107.4f, 100.6f), At(-101f, 104f), At(-111f, 94.6f)),
                // the northern trail: a marksman with two hounds
                new EnemySpawnDef(EnemyArchetype.Marksman, At(4f, 109.6f), At(4f, 109.6f), At(30f, 108.4f), At(-22f, 108.6f)).With("gun_mosin").Pack(1),
                new EnemySpawnDef(EnemyArchetype.Hound, At(2.4f, 111f), At(2.4f, 111f)).Pack(1),
                new EnemySpawnDef(EnemyArchetype.Hound, At(2.4f, 108f), At(2.4f, 108f)).Pack(1),
                // the cellar: the store behind the merchant's corner
                new EnemySpawnDef(EnemyArchetype.Guard, Under(-4f, 5.6f), Under(-4f, 5.6f), Under(2f, 5.4f), Under(1.6f, -3.6f)).With("gun_ak74m"),
                new EnemySpawnDef(EnemyArchetype.Rusher, Under(-1f, -4f), Under(-1f, -4f), Under(-9f, -4f), Under(-9f, 5.4f)).With("gun_uzi")
            },
            relays = new[]
            {
                new RelayDef { id = "rungcam_hill", name = "Đồi Trung Tâm", where = "Chân đồi phía đông, giữa các tảng đá", pos = At(27.4f, 23.6f, 0f), yaw = -30f, spawn = At(28.6f, 21.2f, 1f) },
                new RelayDef { id = "rungcam_camp", name = "Trại Phỉ Đường Đèo", where = "Bìa rừng phía tây trại", pos = At(-83.6f, 53.4f, 0f), yaw = -50f, spawn = At(-81.4f, 52.2f, 1f) },
                new RelayDef { id = "rungcam_gas", name = "Trạm Xăng Rừng", where = "Sau gara trạm xăng, dưới tán cây rừng", pos = At(99f, -94f, 0f), yaw = 20f, spawn = At(99f, -97f, 1f) }
            },
            airdropSpots = new[] { At(-30f, 2f, 0f), At(34f, 14f, 0f), At(-26f, -58f, 0f), At(56f, -70f, 0f), At(-34f, 70f, 0f), At(37f, 56f, 0f) }
        };

        private static MapZoneDef Zone(string id, string name, string label, string subtitle, float x, float z, float w, float d, Color color, int danger) => new MapZoneDef
        {
            id = id, name = name, shortLabel = label, subtitle = subtitle, center = new Vector2(x, z), size = new Vector2(w, d), color = color, danger = danger
        };

        private static Vector2[] Path(params float[] xz)
        {
            var points = new Vector2[xz.Length / 2];
            for (int i = 0; i < points.Length; i++) points[i] = new Vector2(xz[i * 2], xz[i * 2 + 1]);
            return points;
        }

        /// <summary>A spot on the topmost floor.</summary>
        public static Vector3 At(float x, float z, float above = 0.1f) => new Vector3(x, Ground.Top(x, z) + above, z);

        private static TerrainPiece Block(string name, float x, float z, float w, float d, float top)
            => new TerrainPiece { name = name, center = new Vector2(x, z), size = new Vector2(w, d), low = top, high = top };

        private static TerrainPiece Slope(string name, float x, float z, float w, float run, float yaw, float low, float high)
            => new TerrainPiece { name = name, center = new Vector2(x, z), size = new Vector2(w, run), yaw = yaw, low = low, high = high };

        private static TerrainPiece Bridge(int i)
            => new TerrainPiece { name = "Bridge_" + (i + 1), center = Bridges[i], size = new Vector2(3.6f, 9f), low = 0.05f, high = 0.05f, deck = true };

        /// <summary>The edge of the bank at x and the direction away from the water.</summary>
        public static Vector2 Bank(float x, bool north, out Vector2 up)
        {
            int i = 1;
            while (Stream[i].x < x) i++;
            Vector3 a = Stream[i - 1], b = Stream[i];
            float za = north ? a.z : a.y, zb = north ? b.z : b.y;
            Vector2 along = new Vector2(b.x - a.x, zb - za).normalized;
            up = north ? new Vector2(-along.y, along.x) : new Vector2(along.y, -along.x);
            return new Vector2(x, Mathf.Lerp(za, zb, Mathf.InverseLerp(a.x, b.x, x)));
        }

        /// <summary>A slope from the stream bed up to its bank, square to the bank.</summary>
        private static TerrainPiece BankRamp(float x, bool north, float width = 4f)
        {
            Vector2 bank = Bank(x, north, out Vector2 up);
            Vector2 c = bank - up * (BankRun * 0.5f);
            return Slope("Bank_" + (north ? "N" : "S") + Mathf.RoundToInt(x), c.x, c.y, width, BankRun, Mathf.Atan2(up.x, up.y) * Mathf.Rad2Deg, StreamBed, 0f);
        }
    }
}
