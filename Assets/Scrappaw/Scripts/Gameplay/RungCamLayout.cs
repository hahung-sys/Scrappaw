using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Single source of truth for Map 2 "Rừng Cấm Ngoại Ô" (200 x 200 m): ground levels, stream, zones, enemies and
    /// supply drops. A stream runs from the lake in the west to a sewer grate in the north-east and cuts off the south.
    /// </summary>
    public static class RungCamLayout
    {
        public const float StreamBed = -1.1f, HillTop = 1.4f, LookoutDeck = 3.2f, TowerMound = 1.5f, SawmillFloor = 1.3f, CampFloor = 0.8f;
        private const float BankRun = 3.4f;

        // x, southern bank, northern bank. Level stretches carry the bridges.
        private static readonly Vector3[] Stream =
        {
            new Vector3(-100f, -64f, -6f), new Vector3(-68f, -62f, -8f), new Vector3(-54f, -40f, -26f),
            new Vector3(-36f, -31f, -23f), new Vector3(-24f, -31f, -23f), new Vector3(-8f, -38f, -30f), new Vector3(8f, -38f, -30f),
            new Vector3(28f, -33f, -25f), new Vector3(40f, -33f, -25f), new Vector3(58f, -20f, -9f), new Vector3(74f, 2f, 24f),
            new Vector3(86f, 34f, 64f), new Vector3(100f, 80f, 112f)
        };

        /// <summary>Too deep to wade: blocks the way, not the bullets.</summary>
        public static readonly Rect DeepWater = new Rect(-94f, -54f, 20f, 38f);

        public static readonly Vector2[] Bridges = { new Vector2(-27f, -27f), new Vector2(0f, -34f), new Vector2(31f, -29f) };

        private static readonly TerrainPiece[] Pieces =
        {
            // Out of the stream bed
            BankRamp(-60f, true), BankRamp(-60f, false), BankRamp(-33.4f, true), BankRamp(-33.4f, false),
            BankRamp(-5.4f, false), BankRamp(5.4f, true), BankRamp(37.4f, true), BankRamp(37.4f, false),
            BankRamp(66f, true), BankRamp(66f, false), BankRamp(93f, true),
            Bridge(0), Bridge(1), Bridge(2),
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
            Slope("Camp_RampS", -60f, 36.5f, 6f, 3f, 0f, 0f, CampFloor), Slope("Camp_RampE", -43.5f, 50f, 6f, 3f, -90f, 0f, CampFloor)
        };

        // Has to come before Map, which asks it for heights
        private static readonly RaidMapDef Ground = new RaidMapDef { stream = Stream, streamBed = StreamBed, pieces = Pieces };

        public static readonly RaidMapDef Map = new RaidMapDef
        {
            id = RaidMapId.RungCam, sceneName = "RungCamNgoaiO", number = "Khu 2", name = "Rừng Cấm Ngoại Ô", place = "Rừng Cấm",
            features = "Đồi cao, suối trũng, xưởng cưa • 200 × 200 m",
            half = 100f, rolledExtracts = new[] { "F1", "F2" },
            powerHint = "Tời cáp chưa có điện, hãy khởi động Máy Phát ở Tháp Viễn Thông!",
            stream = Stream, streamBed = StreamBed, pieces = Pieces,
            openZone = Zone("woods", "Rừng Già & Khe Suối", "RỪNG", "Đường mòn giữa các phân khu", 0f, 0f, 200f, 200f, Palette.PropAwningSage, 1),
            zones = new[]
            {
                Zone("outlet", "Miệng Cống Xả & Bìa Rừng Nam", "BÌA RỪNG", "Lối ra từ Trạm Bơm • Lán kiểm lâm", 0f, -78f, 56f, 36f, Palette.WallTrim, 1),
                Zone("lake", "Hồ Nước Lặng & Nhà Sàn", "HỒ", "Đồ ăn • Thuốc men", -80f, -34f, 38f, 62f, Palette.ArmorBlue, 1),
                Zone("hill", "Đồi Trung Tâm & Chòi Canh", "ĐỒI", "Nhìn xa • Lính bắn tỉa", 2f, 14f, 44f, 34f, Palette.GearOlive, 2),
                Zone("camp", "Trại Phỉ Đường Đèo", "TRẠI PHỈ", "Đạn dược • Can xăng • Ắc quy", -60f, 50f, 36f, 32f, Palette.PropAwningWarm, 2),
                Zone("tower", "Tháp Viễn Thông Rỉ Sét", "THÁP", "Máy phát điện cho F4", 58f, 48f, 30f, 32f, Palette.EnemyGuard, 2),
                Zone("sawmill", "Xưởng Cưa Hoang", "XƯỞNG CƯA", "Canh gác đông • Hòm vũ khí", -4f, 73f, 56f, 38f, Palette.WallBrick, 3)
            },
            enemySpawns = new[]
            {
                new EnemySpawnDef(EnemyArchetype.Scav, At(-14f, -52f), At(-14f, -52f), At(14f, -54f), At(20f, -44f), At(-20f, -44f)),
                new EnemySpawnDef(EnemyArchetype.Scav, At(50f, -50f), At(50f, -50f), At(76f, -60f), At(60f, -36f)),
                new EnemySpawnDef(EnemyArchetype.Scav, At(-54f, -62f), At(-54f, -62f), At(-34f, -48f), At(-48f, -76f)),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(-14f, -26f), At(-14f, -26f), At(16f, -22f), At(26f, -8f)),
                new EnemySpawnDef(EnemyArchetype.Sniper, At(10f, 20f), At(10f, 20f), At(11f, 18.6f)),
                new EnemySpawnDef(EnemyArchetype.Scav, At(-8f, 8f), At(-8f, 8f), At(2f, 4f), At(2f, -10f), At(-26f, 18f)),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(-60f, 46f), At(-60f, 46f), At(-50f, 54f), At(-66f, 53f)),
                new EnemySpawnDef(EnemyArchetype.Scav, At(-60f, 30f), At(-60f, 30f), At(-36f, 34f), At(-36f, 52f)),
                new EnemySpawnDef(EnemyArchetype.Guard, At(58f, 44f), At(58f, 44f), At(64f, 52f), At(50f, 50f), At(58f, 30f)),
                new EnemySpawnDef(EnemyArchetype.Guard, At(-12f, 68f), At(-12f, 68f), At(10f, 68f), At(-4f, 52f)),
                new EnemySpawnDef(EnemyArchetype.Guard, At(12f, 78f), At(12f, 78f), At(-20f, 80f), At(-4f, 72f)),
                new EnemySpawnDef(EnemyArchetype.Rusher, At(34f, 70f), At(34f, 70f), At(36f, 48f), At(30f, 88f))
            },
            airdropSpots = new[] { At(-30f, 2f, 0f), At(34f, 14f, 0f), At(-26f, -58f, 0f), At(56f, -70f, 0f), At(-34f, 70f, 0f) }
        };

        private static MapZoneDef Zone(string id, string name, string label, string subtitle, float x, float z, float w, float d, Color color, int danger) => new MapZoneDef
        {
            id = id, name = name, shortLabel = label, subtitle = subtitle, center = new Vector2(x, z), size = new Vector2(w, d), color = color, danger = danger
        };

        /// <summary>A spot on the topmost floor.</summary>
        public static Vector3 At(float x, float z, float above = 0.1f) => new Vector3(x, Ground.Top(x, z) + above, z);

        private static TerrainPiece Block(string name, float x, float z, float w, float d, float top)
            => new TerrainPiece { name = name, center = new Vector2(x, z), size = new Vector2(w, d), low = top, high = top };

        private static TerrainPiece Slope(string name, float x, float z, float w, float run, float yaw, float low, float high)
            => new TerrainPiece { name = name, center = new Vector2(x, z), size = new Vector2(w, run), yaw = yaw, low = low, high = high };

        private static TerrainPiece Bridge(int i)
            => new TerrainPiece { name = "Bridge_" + (i + 1), center = Bridges[i], size = new Vector2(3.6f, 9f), low = 0.05f, high = 0.05f, deck = true };

        /// <summary>A slope from the stream bed up to its bank, square to the bank.</summary>
        private static TerrainPiece BankRamp(float x, bool north)
        {
            int i = 1;
            while (Stream[i].x < x) i++;
            Vector3 a = Stream[i - 1], b = Stream[i];
            float za = north ? a.z : a.y, zb = north ? b.z : b.y;
            Vector2 along = new Vector2(b.x - a.x, zb - za).normalized;
            Vector2 up = north ? new Vector2(-along.y, along.x) : new Vector2(along.y, -along.x);
            Vector2 bank = new Vector2(x, Mathf.Lerp(za, zb, Mathf.InverseLerp(a.x, b.x, x)));
            Vector2 c = bank - up * (BankRun * 0.5f);
            return Slope("Bank_" + (north ? "N" : "S") + Mathf.RoundToInt(x), c.x, c.y, 4f, BankRun, Mathf.Atan2(up.x, up.y) * Mathf.Rad2Deg, StreamBed, 0f);
        }
    }
}
