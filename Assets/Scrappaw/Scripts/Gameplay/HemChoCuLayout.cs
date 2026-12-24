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

        public EnemySpawnDef(EnemyArchetype type, Vector3 home, params Vector3[] route)
        {
            this.type = type;
            this.home = home;
            this.route = route;
            gun = null;
        }

        public EnemySpawnDef With(string gunId)
        {
            gun = gunId;
            return this;
        }
    }

    /// <summary>
    /// Single source of truth for Map 1 "Khu Hẻm Chợ Cũ" (180 x 180m):
    /// districts (mini-map + zone banner), enemy spawn table with patrol routes,
    /// airdrop landing spots. Shared by the Editor builder, GameManager and HUD.
    /// </summary>
    public static class HemChoCuLayout
    {
        public const float WorldHalf = 90f;
        /// <summary>AI never paths south of this line (bunker is a safe zone).</summary>
        public const float BunkerNorthZ = -62.5f;

        public static readonly MapZoneDef StreetZone = new MapZoneDef
        {
            id = "street", name = "Đường Phố Hẻm Chợ", shortLabel = "PHỐ", subtitle = "Đường giao thông giữa các phân khu",
            center = Vector2.zero, size = new Vector2(180f, 180f), color = Palette.FloorAsphalt, danger = 1
        };

        public static MapZoneDef Bunker => Zones[0];

        public static readonly MapZoneDef[] Zones =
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
        };

        // Halls whose roof is cut away for the camera: warehouse and garage bays
        private static readonly Rect[] Covered = { new Rect(-22f, 27f, 44f, 38f), new Rect(-73f, 52.5f, 34.5f, 10f) };

        /// <summary>
        /// Balanced, well-spaced enemies with readable patrol loops (Duckov-like "Chill" pacing).
        /// Route points are snapped to the NavMesh at runtime, so they only need to be roughly correct.
        /// </summary>
        public static readonly EnemySpawnDef[] EnemySpawns =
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
        };

        /// <summary>Open spaces where the mid-raid supply drop can land.</summary>
        public static readonly Vector3[] AirdropSpots =
        {
            new Vector3(0f, 0f, 19f),
            new Vector3(-30f, 0f, 32f),
            new Vector3(28f, 0f, -44f),
            new Vector3(-56f, 0f, 13f),
            new Vector3(76f, 0f, 26f),
            new Vector3(0f, 0f, -29f),
        };

        public static readonly RaidMapDef Map = new RaidMapDef
        {
            id = RaidMapId.HemChoCu, sceneName = "HemChoCu", number = "Khu 1", name = "Hẻm Chợ Cũ", place = "Khu Chợ Cũ",
            features = "Phố chợ, kho hàng, phòng máy chủ • 180 × 180 m",
            half = WorldHalf, hasBunker = true, northOfBunker = BunkerNorthZ,
            zones = Zones, openZone = StreetZone, enemySpawns = EnemySpawns, airdropSpots = AirdropSpots, covered = Covered,
            roadsX = new[] { -31f, 31f }, roadsZ = new[] { 19f, -30f }, rolledExtracts = new[] { "E1", "E3" },
            relays = new[]
            {
                new RelayDef { id = "hemchocu_garage", name = "Bãi Xe & Xưởng Cơ Khí", where = "Sau tường tây của xưởng", pos = new Vector3(-84.4f, 0f, 62.4f), yaw = -60f, spawn = new Vector3(-81.8f, 1f, 61.2f) },
                new RelayDef { id = "hemchocu_tech", name = "Phố Điện Tử", where = "Lề đường phía bắc dãy nhà điện tử", pos = new Vector3(56.4f, 0f, 67.4f), yaw = 40f, spawn = new Vector3(53.6f, 1f, 66.8f) }
            },
            powerHint = "Nắp cống điện chưa có nguồn — khởi động Máy Phát ở Trạm Biến Áp (Phố Điện Tử)!"
        };
    }
}
