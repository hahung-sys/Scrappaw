using System.Collections.Generic;

namespace Scrappaw.Data
{
    /// <summary>Something that can be built in the bunker, with the price of each level.</summary>
    public class StationDef
    {
        public StationId id;
        public string name;      // on its window
        public string label;     // on the [E] prompt, after "Xây" as long as it is not built
        public string buildLabel;
        public string wing;      // where it stands
        public string pitch;     // what it is for, shown before it is built
        public string[] perLevel;
        public StationUpgrade[] steps; // the first one builds it

        public int Top => steps.Length;
    }

    /// <summary>One branch of the training station: three levels.</summary>
    public class SkillDef
    {
        public SkillId id;
        public string name;
        public string about;
        public string shortEffect; // "Nạp đạn nhanh hơn", followed by a percentage
        public float[] effect;     // share for level 1, 2 and 3
        public StationUpgrade[] steps;
    }

    /// <summary>Something the black market may have in stock.</summary>
    public class MarketWare
    {
        public string id;
        public int weight;
        public int most; // highest number in stock
    }

    /// <summary>What Tí gets out of one piece when he takes it apart.</summary>
    public class SalvageRecipe
    {
        public string id;
        public int level; // workbench level
        public Need[] gives;
    }

    /// <summary>Prices and contents of the stations in the bunker, and what can be taken apart.</summary>
    public static class StationCatalog
    {
        // Gate
        public const int GateFare = 50; // each raid that begins at a relay
        // Miner
        public const int CardSlots = 4, SafeLimit = 2000, CoinsPerRaid = 200, CoinsPerCard = 100;
        public const string CardId = "gpu_card";
        // Black market
        public const int MarketRefreshCost = 120, MarketMost = 5;
        private const float MarketMarkup = 1.5f; // always above the value, so that nothing is worth buying just to sell it

        public static readonly StationDef[] Stations =
        {
            new StationDef
            {
                id = StationId.Miner, name = "Máy Đào Bitcoin", label = "Máy Đào Bitcoin", buildLabel = "Xây Máy Đào Bitcoin", wing = "Cánh Đông",
                pitch = "Cắm tối đa 4 card RTX để kiếm 200–600 Xu sau mỗi trận từ 3 phút trở lên.",
                perLevel = new[] { "200 Xu/trận + 100 Xu mỗi card RTX (tối đa 600 Xu/trận, két chứa 2000 Xu)." },
                steps = new[] { new StationUpgrade(600, new Need("pcb", 2), new Need("wire", 3), new Need("ssd_drive", 1), new Need("car_battery", 1)) }
            },
            new StationDef
            {
                id = StationId.Market, name = "Chợ Đen", label = "Trạm Liên Lạc Chợ Đen", buildLabel = "Xây Trạm Chợ Đen", wing = "Cánh Đông",
                pitch = "Đổi 4–5 món hiếm và chìa khóa chưa có, làm mới sau mỗi trận hợp lệ.",
                perLevel = new[] { "Hàng hiếm đổi mới sau mỗi trận ≥ 3 phút, hoặc làm mới ngay với 120 Xu." },
                steps = new[] { new StationUpgrade(500, new Need("mil_radio", 1), new Need("pcb", 2), new Need("fuse", 2), new Need("wire", 2)) }
            },
            new StationDef
            {
                id = StationId.Medic, name = "Trạm Y Tế", label = "Trạm Y Tế", buildLabel = "Xây Trạm Y Tế", wing = "Cánh Tây",
                pitch = "Chế đồ sơ cứu từ phế liệu và tăng lượng máu hồi của mọi đồ y tế.",
                perLevel = new[]
                {
                    "Đồ y tế hồi thêm 10% máu. Chế được Túi Sơ Cứu, Băng Gạc và Thuốc Giảm Đau.",
                    "Đồ y tế hồi thêm 20% máu. Mở thêm Bộ Phẫu Thuật Dã Chiến và Ống Tiêm Adrenaline."
                },
                steps = new[]
                {
                    new StationUpgrade(400, new Need("cloth", 4), new Need("epoxy", 2), new Need("tape", 3), new Need("aa_battery", 2)),
                    new StationUpgrade(550, new Need("pcb", 2), new Need("metal_pipe", 2), new Need("catnip", 2))
                }
            },
            new StationDef
            {
                id = StationId.Skills, name = "Trạm Cường Hóa", label = "Trạm Cường Hóa Kỹ Năng", buildLabel = "Xây Trạm Cường Hóa", wing = "Cánh Tây",
                pitch = "Luyện 4 kỹ năng thường trực: nạp đạn, bước chân, bình tĩnh và thao tác.",
                perLevel = new[] { "4 nhánh kỹ năng (3 cấp mỗi nhánh), tăng sức chiến đấu vĩnh viễn." },
                steps = new[] { new StationUpgrade(450, new Need("robo_core", 1), new Need("pcb", 2), new Need("wrench", 1), new Need("wire", 2)) }
            },
            new StationDef
            {
                id = StationId.Gate, name = "Cổng Dịch Chuyển", label = "Cổng Dịch Chuyển", buildLabel = "Xây Cổng Dịch Chuyển", wing = "Cánh Đông",
                pitch = "Vào trận ngay tại Cột Tín Hiệu đã kích hoạt, mỗi lần tốn 50 Xu.",
                perLevel = new[] { "Mỗi khu có 2 Cột Tín Hiệu, tới cột giữ [E] 3 giây để kích hoạt vĩnh viễn." },
                steps = new[] { new StationUpgrade(800, new Need("robo_core", 2), new Need("ssd_drive", 2), new Need("car_battery", 1), new Need("pcb", 3), new Need("fuse", 2)) }
            },
            new StationDef
            {
                id = StationId.Range, name = "Bia Bắn Bọc Giáp", label = "Bia Bắn Bọc Giáp", buildLabel = "Nâng cấp Trường Bắn", wing = "Trường Bắn",
                pitch = "Bốn bia giáp 0, 1, 2 và 3 để thử độ xuyên của súng và phụ kiện.",
                perLevel = new[] { "Bốn bia giáp 0–3 trong làn bắn. Bảng điện tử hiện sát thương sau giáp." },
                steps = new[] { new StationUpgrade(250, new Need("metal_pipe", 3), new Need("screw", 4), new Need("tape", 2)) }
            }
        };

        public static StationDef Get(StationId id) => System.Array.Find(Stations, s => s.id == id);

        // ---------------------------------------------------------------- medic
        /// <summary>Share of health medicine gives on top, per level of the medic station.</summary>
        public const float HealPerLevel = 0.1f;

        public static readonly CraftRecipe[] Medicines =
        {
            new CraftRecipe { id = "medkit", level = 1, anyOf = new[] { new Need("cloth", 1), new Need("tape", 1) }, parts = new Need[0] },
            new CraftRecipe { id = "bandage", amount = 2, level = 1, parts = new[] { new Need("cloth", 1) } },
            // Milk goes first: the herb is scarce
            new CraftRecipe { id = "painkiller", level = 1, anyOf = new[] { new Need("warm_milk", 1), new Need("catnip", 1) }, parts = new[] { new Need("epoxy", 1) } },
            new CraftRecipe { id = "surv12", level = 2, parts = new[] { new Need("medkit", 1), new Need("epoxy", 1), new Need("screw", 2) } },
            new CraftRecipe { id = "adrenaline", level = 2, parts = new[] { new Need("catnip", 1), new Need("energy_drink", 1), new Need("painkiller", 1) } }
        };

        // ---------------------------------------------------------------- skills
        public static readonly SkillDef[] Skills =
        {
            new SkillDef
            {
                id = SkillId.Reload, name = "Tay Nhanh", about = "Nạp đạn nhanh hơn cho mọi loại súng.", shortEffect = "Nạp đạn nhanh hơn",
                effect = new[] { 0.08f, 0.16f, 0.24f },
                steps = new[]
                {
                    new StationUpgrade(200, new Need("screw", 4)),
                    new StationUpgrade(400, new Need("metal_pipe", 2), new Need("wire", 2)),
                    new StationUpgrade(700, new Need("pcb", 2), new Need("spark_plug", 1))
                }
            },
            new SkillDef
            {
                id = SkillId.Steps, name = "Bước Mèo", about = "Giảm tầm vang tiếng bước chân khi đi và chạy.", shortEffect = "Tiếng bước chân nhỏ hơn",
                effect = new[] { 0.12f, 0.24f, 0.35f },
                steps = new[]
                {
                    new StationUpgrade(200, new Need("cloth", 3)),
                    new StationUpgrade(400, new Need("cloth", 4), new Need("tape", 2)),
                    new StationUpgrade(700, new Need("epoxy", 3), new Need("tape", 3))
                }
            },
            new SkillDef
            {
                id = SkillId.Calm, name = "Bình Tĩnh", about = "Hoảng loạn tăng chậm hơn và dịu xuống nhanh hơn.", shortEffect = "Hoảng loạn chậm tăng, nhanh hạ",
                effect = new[] { 0.15f, 0.30f, 0.45f },
                steps = new[]
                {
                    new StationUpgrade(200, new Need("warm_milk", 2)),
                    new StationUpgrade(400, new Need("painkiller", 2)),
                    new StationUpgrade(700, new Need("painkiller", 2), new Need("energy_drink", 2))
                }
            },
            new SkillDef
            {
                id = SkillId.Hands, name = "Mắt Tinh", about = "Mở cửa khóa, gỡ bẫy, sửa cầu, bật máy phát nhanh hơn.", shortEffect = "Thao tác nhanh hơn",
                effect = new[] { 0.15f, 0.30f, 0.45f },
                steps = new[]
                {
                    new StationUpgrade(200, new Need("wrench", 1)),
                    new StationUpgrade(400, new Need("wrench", 1), new Need("screw", 4)),
                    new StationUpgrade(700, new Need("wrench", 2), new Need("spark_plug", 2))
                }
            }
        };

        public static SkillDef Get(SkillId id) => System.Array.Find(Skills, s => s.id == id);

        // ---------------------------------------------------------------- black market
        /// <summary>
        /// .50 and 40 mm rounds are left out on purpose: the shop limits them. The key of the sawmill is a boss's.
        /// </summary>
        public static readonly MarketWare[] Wares =
        {
            new MarketWare { id = "gunpowder", weight = 4, most = 2 },
            new MarketWare { id = "pcb", weight = 4, most = 2 },
            new MarketWare { id = "surv12", weight = 3, most = 2 },
            new MarketWare { id = "adrenaline", weight = 3, most = 2 },
            new MarketWare { id = "car_battery", weight = 3, most = 2 },
            new MarketWare { id = CardId, weight = 1, most = 1 },
            new MarketWare { id = "key_tech", weight = 1, most = 1 },
            new MarketWare { id = "key_backroom", weight = 1, most = 1 }
        };

        public static int MarketPrice(string id) => (int)System.Math.Ceiling(ItemCatalog.Get(id).value * MarketMarkup / 5f) * 5;

        // ---------------------------------------------------------------- taking things apart
        public static readonly SalvageRecipe[] Salvage =
        {
            new SalvageRecipe { id = "tape", level = 1, gives = new[] { new Need("cloth", 1) } },
            new SalvageRecipe { id = "aa_battery", level = 1, gives = new[] { new Need("screw", 1) } },
            new SalvageRecipe { id = "metal_pipe", level = 1, gives = new[] { new Need("screw", 2) } },
            new SalvageRecipe { id = "fuse", level = 1, gives = new[] { new Need("wire", 1) } },
            new SalvageRecipe { id = "wrench", level = 1, gives = new[] { new Need("metal_pipe", 1) } },
            new SalvageRecipe { id = "spark_plug", level = 1, gives = new[] { new Need("metal_pipe", 1) } },
            new SalvageRecipe { id = "fuel_can", level = 1, gives = new[] { new Need("gunpowder", 1), new Need("metal_pipe", 1) } },
            new SalvageRecipe { id = "pcb", level = 2, gives = new[] { new Need("wire", 2) } },
            new SalvageRecipe { id = "car_battery", level = 2, gives = new[] { new Need("wire", 2), new Need("fuse", 2) } },
            new SalvageRecipe { id = "old_watch", level = 2, gives = new[] { new Need("screw", 3) } },
            new SalvageRecipe { id = "vintage_cam", level = 2, gives = new[] { new Need("pcb", 1), new Need("screw", 2) } },
            new SalvageRecipe { id = "ssd_drive", level = 2, gives = new[] { new Need("pcb", 1), new Need("aa_battery", 1) } },
            new SalvageRecipe { id = "mil_radio", level = 2, gives = new[] { new Need("pcb", 1), new Need("wire", 2) } }
        };

        public static SalvageRecipe SalvageFor(string id) => System.Array.Find(Salvage, s => s.id == id);
    }
}
