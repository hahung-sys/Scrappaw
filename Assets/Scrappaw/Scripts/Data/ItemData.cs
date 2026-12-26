using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Data
{
    public enum ItemCategory { Scrap, Valuable, Survival, Equipment, KeyOrQuest, Ammo }
    public enum ItemRarity { Common, Uncommon, Rare, Epic, Legend }

    [System.Serializable]
    public class ArmorDef
    {
        public string id;
        public string displayName;
        public int armorTier;
        public float maxArmorPoints;
        public int price;
        public Color vestColor;
    }

    [System.Serializable]
    public class MealBuffDef
    {
        public string id;
        public string displayName;
        public string description;
        public string ingredientId;
        public int ingredientCount;
        public string extraId;       // second ingredient, one of it; null = none
        public int kitchenLevel = 1; // needed to cook it
        public float duration = 300f;
        public float bonusCarryWeight;
        public float staminaRegenMult = 1f;
        public float calmMult = 1f;
        public float flatHealPerSec;
    }

    [System.Serializable]
    public class ItemDef
    {
        public string id;
        public string displayName;
        public ItemCategory category;
        public ItemRarity rarity;
        public int value;
        public float weight;
        public int maxStack = 1;
        public int bundle = 1; // how many come together when found or bought (rounds)
        public float healAmount;
        public float staminaRestore;
        public float spookRestore;
        public bool isKey;
        public string keyDoorId;
        public bool isHeavy;
        public string questTag;
        public string unlocksGunId;
        public string unlocksAttachmentId;
        public string gunPartOf;    // gun this part or drawing is needed for
        public string foundIn;      // where to look for it
        public bool scarce;         // rounds that are mostly found, and paid for even when leaving the bunker

        public bool IsAmmo => category == ItemCategory.Ammo;
        public int BundlePrice => value * bundle;

        public Color RarityColor()
        {
            return rarity switch
            {
                ItemRarity.Common   => Palette.RarityCommon,
                ItemRarity.Uncommon => Palette.RarityUncommon,
                ItemRarity.Rare     => Palette.RarityRare,
                ItemRarity.Epic     => Palette.RarityEpic,
                ItemRarity.Legend   => Palette.RarityLegend,
                _ => Palette.RarityCommon
            };
        }
    }

    [System.Serializable]
    public class ItemStack
    {
        public ItemDef def;
        public int count;
        public bool locked;

        public float TotalWeight => def != null ? def.weight * count : 0f;
        public int TotalValue => def != null ? def.value * count : 0;

        public ItemStack(ItemDef def, int count = 1, bool locked = false)
        {
            this.def = def;
            this.count = count;
            this.locked = locked;
        }
    }

    public static class ItemCatalog
    {
        private static Dictionary<string, ItemDef> _items;

        public static readonly List<ArmorDef> Armors = new List<ArmorDef>
        {
            new ArmorDef { id = "arm_0", displayName = "Áo Khoác Vải (Cấp 0)",       armorTier = 0, maxArmorPoints = 0f,   price = 0,   vestColor = Palette.GearOlive },
            new ArmorDef { id = "arm_1", displayName = "Áo Giáp Kevlar PACA (Cấp 1)", armorTier = 1, maxArmorPoints = 50f,  price = 180, vestColor = Palette.PropAwningSage },
            new ArmorDef { id = "arm_2", displayName = "Áo Giáp 6B13 Tác Chiến (Cấp 2)", armorTier = 2, maxArmorPoints = 90f, price = 380, vestColor = Palette.EnemyGuard },
            new ArmorDef { id = "arm_3", displayName = "Giáp Nặng Defender-2 (Cấp 3)", armorTier = 3, maxArmorPoints = 140f, price = 680, vestColor = Palette.GearSlate }
        };

        /// <summary>The key that opens a door or safe, or null.</summary>
        public static ItemDef KeyFor(string doorId)
        {
            foreach (var item in All.Values)
                if (item.isKey && item.keyDoorId == doorId) return item;
            return null;
        }

        public static readonly List<MealBuffDef> Meals = new List<MealBuffDef>
        {
            new MealBuffDef {
                id = "meal_fish", displayName = "Cá Nướng Bơ Thơm",
                description = "+40% hồi Thể lực",
                ingredientId = "fish_can", ingredientCount = 1,
                duration = 300f, staminaRegenMult = 1.4f
            },
            new MealBuffDef {
                id = "meal_milk", displayName = "Sữa Ấm Mật Ong",
                description = "+6kg Tải trọng & tự hồi máu nhẹ",
                ingredientId = "warm_milk", ingredientCount = 1,
                duration = 300f, bonusCarryWeight = 6f, flatHealPerSec = 1.5f
            },
            new MealBuffDef {
                id = "meal_mre", displayName = "Khẩu Phần Quân Đội Nóng",
                description = "+8kg Tải trọng, +35% hồi Thể lực, giảm 70% Hoảng loạn",
                ingredientId = "mre_pack", ingredientCount = 1,
                duration = 360f, bonusCarryWeight = 8f, staminaRegenMult = 1.35f, calmMult = 0.3f
            },
            new MealBuffDef {
                id = "meal_soup", displayName = "Súp Cá Kem Sữa",
                description = "+6kg Tải trọng, +30% hồi Thể lực, tự hồi máu nhẹ",
                ingredientId = "fish_can", ingredientCount = 1, extraId = "warm_milk", kitchenLevel = 2,
                duration = 300f, bonusCarryWeight = 6f, staminaRegenMult = 1.3f, flatHealPerSec = 1.5f
            },
            new MealBuffDef {
                id = "meal_hotpot", displayName = "Lẩu Xuất Kích",
                description = "+10kg Tải trọng, +50% hồi Thể lực, tự hồi máu nhẹ, giảm 70% Hoảng loạn",
                ingredientId = "mre_pack", ingredientCount = 1, extraId = "energy_drink", kitchenLevel = 3,
                duration = 360f, bonusCarryWeight = 10f, staminaRegenMult = 1.5f, flatHealPerSec = 1.5f, calmMult = 0.3f
            }
        };

        public static Dictionary<string, ItemDef> All
        {
            get
            {
                if (_items == null) BuildCatalog();
                return _items;
            }
        }

        /// <summary>Money that can be carried on a raid, and what keeps poison out.</summary>
        public const string CoinPouch = "coin_pouch", GasMask = "gas_mask";

        public static ItemDef Get(string id)
        {
            return All.TryGetValue(id, out ItemDef def) ? def : null;
        }

        private static void BuildCatalog()
        {
            _items = new Dictionary<string, ItemDef>();

            // 1. Scrap, Hardware & Crafting Materials (15 items)
            Add(new ItemDef { id = "wood", displayName = "Gỗ vụn", category = ItemCategory.Scrap, rarity = ItemRarity.Common, value = 25, weight = 0.4f, maxStack = 10, questTag = "workbench" });
            Add(new ItemDef { id = "screw", displayName = "Ốc vít & Bu-lông", category = ItemCategory.Scrap, rarity = ItemRarity.Common, value = 32, weight = 0.2f, maxStack = 15, questTag = "workbench" });
            Add(new ItemDef { id = "tape", displayName = "Cuộn Băng Keo Công Nghiệp", category = ItemCategory.Scrap, rarity = ItemRarity.Uncommon, value = 55, weight = 0.25f, maxStack = 8, questTag = "workbench" });
            Add(new ItemDef { id = "cloth", displayName = "Vải Bạt Quân Nhu", category = ItemCategory.Scrap, rarity = ItemRarity.Common, value = 35, weight = 0.3f, maxStack = 10, questTag = "turtle" });
            Add(new ItemDef { id = "metal_pipe", displayName = "Ống Thép Tiện", category = ItemCategory.Scrap, rarity = ItemRarity.Uncommon, value = 70, weight = 0.8f, maxStack = 6 });
            Add(new ItemDef { id = "wrench", displayName = "Cờ Lê Lực", category = ItemCategory.Scrap, rarity = ItemRarity.Uncommon, value = 85, weight = 0.7f, maxStack = 4 });
            Add(new ItemDef { id = "epoxy", displayName = "Keo Dán Epoxy", category = ItemCategory.Scrap, rarity = ItemRarity.Uncommon, value = 65, weight = 0.2f, maxStack = 6 });
            Add(new ItemDef { id = "gunpowder", displayName = "Hộp Thuốc Súng Eagle", category = ItemCategory.Scrap, rarity = ItemRarity.Rare, value = 165, weight = 0.5f, maxStack = 5 });
            Add(new ItemDef { id = "aa_battery", displayName = "Pin Kiềm AA", category = ItemCategory.Scrap, rarity = ItemRarity.Common, value = 45, weight = 0.15f, maxStack = 12 });
            Add(new ItemDef { id = "wire", displayName = "Cuộn Dây Đồng", category = ItemCategory.Scrap, rarity = ItemRarity.Uncommon, value = 68, weight = 0.25f, maxStack = 10 });
            Add(new ItemDef { id = "fuse", displayName = "Cầu Chì Cao Áp", category = ItemCategory.Scrap, rarity = ItemRarity.Uncommon, value = 80, weight = 0.15f, maxStack = 8 });
            Add(new ItemDef { id = "spark_plug", displayName = "Bugi Đánh Lửa", category = ItemCategory.Scrap, rarity = ItemRarity.Uncommon, value = 95, weight = 0.25f, maxStack = 6 });
            Add(new ItemDef { id = "pcb", displayName = "Bo Mạch Điện Tử (PCB)", category = ItemCategory.Scrap, rarity = ItemRarity.Rare, value = 150, weight = 0.25f, maxStack = 6 });
            Add(new ItemDef { id = "fuel_can", displayName = "Can Xăng Nhựa 5L", category = ItemCategory.Scrap, rarity = ItemRarity.Rare, value = 210, weight = 3.2f, maxStack = 1, isHeavy = true });
            Add(new ItemDef { id = "car_battery", displayName = "Ắc Quy Ô Tô 12V (Nặng!)", category = ItemCategory.Scrap, rarity = ItemRarity.Rare, value = 340, weight = 5.5f, maxStack = 1, isHeavy = true, questTag = "gym" });

            // 2. Survival, Food & Medical (10 items)
            Add(new ItemDef { id = "fish_can", displayName = "Cá Ngừ Đóng Hộp", category = ItemCategory.Survival, rarity = ItemRarity.Common, value = 45, weight = 0.4f, maxStack = 5, healAmount = 22f, staminaRestore = 25f, questTag = "kitchen" });
            Add(new ItemDef { id = "warm_milk", displayName = "Sữa Đặc Có Đường", category = ItemCategory.Survival, rarity = ItemRarity.Common, value = 48, weight = 0.35f, maxStack = 5, healAmount = 16f, staminaRestore = 45f, spookRestore = 20f, questTag = "kitchen" });
            Add(new ItemDef { id = "energy_drink", displayName = "Nước Tăng Lực HotRod", category = ItemCategory.Survival, rarity = ItemRarity.Uncommon, value = 85, weight = 0.3f, maxStack = 5, healAmount = 10f, staminaRestore = 85f, spookRestore = 25f });
            Add(new ItemDef { id = "mre_pack", displayName = "Lương Khô Quân Đội MRE", category = ItemCategory.Survival, rarity = ItemRarity.Rare, value = 140, weight = 0.6f, maxStack = 3, healAmount = 45f, staminaRestore = 60f, spookRestore = 30f, questTag = "kitchen" });
            Add(new ItemDef { id = "bandage", displayName = "Băng Gạc Y Tế", category = ItemCategory.Survival, rarity = ItemRarity.Common, value = 50, weight = 0.15f, maxStack = 6, healAmount = 38f });
            Add(new ItemDef { id = "painkiller", displayName = "Vỉ Thuốc Giảm Đau", category = ItemCategory.Survival, rarity = ItemRarity.Uncommon, value = 90, weight = 0.1f, maxStack = 5, healAmount = 25f, spookRestore = 60f });
            Add(new ItemDef { id = "medkit", displayName = "Túi Sơ Cứu IFAK", category = ItemCategory.Survival, rarity = ItemRarity.Uncommon, value = 150, weight = 0.45f, maxStack = 3, healAmount = 75f, spookRestore = 25f });
            Add(new ItemDef { id = "surv12", displayName = "Bộ Phẫu Thuật Dã Chiến", category = ItemCategory.Survival, rarity = ItemRarity.Rare, value = 260, weight = 0.9f, maxStack = 2, healAmount = 120f, spookRestore = 50f });
            Add(new ItemDef { id = "adrenaline", displayName = "Ống Tiêm Adrenaline", category = ItemCategory.Survival, rarity = ItemRarity.Epic, value = 280, weight = 0.1f, maxStack = 3, healAmount = 65f, staminaRestore = 100f, spookRestore = 100f });
            Add(new ItemDef { id = "catnip", displayName = "Thảo Mộc Trấn Tĩnh", category = ItemCategory.Survival, rarity = ItemRarity.Rare, value = 160, weight = 0.1f, maxStack = 4, healAmount = 20f, staminaRestore = 60f, spookRestore = 85f });

            // 3. Valuables & High-Tier Loot (10 items)
            Add(new ItemDef { id = "old_watch", displayName = "Đồng Hồ Cơ Rolex Cũ", category = ItemCategory.Valuable, rarity = ItemRarity.Rare, value = 260, weight = 0.2f, maxStack = 2 });
            Add(new ItemDef { id = "vintage_cam", displayName = "Máy Ảnh Film Leica Cổ", category = ItemCategory.Valuable, rarity = ItemRarity.Rare, value = 310, weight = 0.6f, maxStack = 1 });
            Add(new ItemDef { id = "ssd_drive", displayName = "Ổ Cứng SSD NVMe", category = ItemCategory.Valuable, rarity = ItemRarity.Rare, value = 290, weight = 0.1f, maxStack = 4 });
            Add(new ItemDef { id = "mil_radio", displayName = "Bộ Đàm Quân Dụng", category = ItemCategory.Valuable, rarity = ItemRarity.Rare, value = 330, weight = 1.1f, maxStack = 2 });
            Add(new ItemDef { id = "gold_ring", displayName = "Nhẫn Vàng 24K", category = ItemCategory.Valuable, rarity = ItemRarity.Epic, value = 440, weight = 0.05f, maxStack = 4 });
            Add(new ItemDef { id = "gold_salmon", displayName = "Hộp Trứng Cá Muối Caviar", category = ItemCategory.Valuable, rarity = ItemRarity.Epic, value = 490, weight = 0.5f, maxStack = 2 });
            Add(new ItemDef { id = "toy_figure", displayName = "Tượng Đồng Sưu Tầm", category = ItemCategory.Valuable, rarity = ItemRarity.Rare, value = 320, weight = 1.2f, maxStack = 1 });
            Add(new ItemDef { id = "robo_core", displayName = "Vi Xử Lý Lidar AI", category = ItemCategory.Valuable, rarity = ItemRarity.Epic, value = 430, weight = 0.4f, maxStack = 2 });
            Add(new ItemDef { id = "gpu_card", displayName = "Card Đồ Họa RTX", category = ItemCategory.Valuable, rarity = ItemRarity.Legend, value = 780, weight = 1.1f, maxStack = 1 });
            Add(new ItemDef { id = "bitcoin_coin", displayName = "Đồng Xu Bitcoin Vật Lý", category = ItemCategory.Valuable, rarity = ItemRarity.Legend, value = 950, weight = 0.05f, maxStack = 3 });

            // 4. Direct Field Weapon / Attachment Drops & Keys (7 items)
            Add(new ItemDef { id = "drop_ak74m", displayName = "[Súng] AK-74M Trong Hòm", category = ItemCategory.Equipment, rarity = ItemRarity.Rare, value = 320, weight = 3.5f, unlocksGunId = "gun_ak74m" });
            Add(new ItemDef { id = "drop_m4a1", displayName = "[Súng] Colt M4A1 Trong Hòm", category = ItemCategory.Equipment, rarity = ItemRarity.Epic, value = 380, weight = 3.2f, unlocksGunId = "gun_m4a1" });
            Add(new ItemDef { id = "drop_m870", displayName = "[Súng] Remington M870", category = ItemCategory.Equipment, rarity = ItemRarity.Uncommon, value = 210, weight = 3.4f, unlocksGunId = "gun_m870" });
            Add(new ItemDef { id = "drop_svd", displayName = "[Súng] SVD Dragunov", category = ItemCategory.Equipment, rarity = ItemRarity.Epic, value = 420, weight = 4.2f, unlocksGunId = "gun_svd" });
            Add(new ItemDef { id = "drop_supp", displayName = "[Phụ kiện] Ống Giảm Thanh", category = ItemCategory.Equipment, rarity = ItemRarity.Rare, value = 160, weight = 0.3f, unlocksAttachmentId = "muz_supp" });
            Add(new ItemDef { id = "drop_scope", displayName = "[Phụ kiện] Ống Ngắm ACOG 4x", category = ItemCategory.Equipment, rarity = ItemRarity.Rare, value = 220, weight = 0.35f, unlocksAttachmentId = "opt_scope" });

            Add(new ItemDef { id = "boss_badge", displayName = "Huy Hiệu Chỉ Huy Chợ Đêm", category = ItemCategory.KeyOrQuest, rarity = ItemRarity.Legend, value = 900, weight = 0.2f, maxStack = 1, questTag = "boss" });
            Add(new ItemDef { id = CharmCatalog.FeatherId, displayName = "Lông Vũ Mờ Ảo", category = ItemCategory.KeyOrQuest, rarity = ItemRarity.Epic, weight = 0.02f, maxStack = 99 });
            Add(new ItemDef { id = "bear_trap", displayName = "Bẫy Kẹp", category = ItemCategory.Equipment, rarity = ItemRarity.Uncommon, value = 75, weight = 1.4f, maxStack = 2 });
            Add(new ItemDef { id = "gas_mask", displayName = "Mặt Nạ Phòng Độc", category = ItemCategory.Equipment, rarity = ItemRarity.Rare, value = 180, weight = 0.8f });
            Add(new ItemDef { id = CoinPouch, displayName = "Túi Xu", category = ItemCategory.Valuable, rarity = ItemRarity.Uncommon, value = 100, weight = 0.15f, maxStack = 10 });
            Add(new ItemDef { id = "key_backroom", displayName = "Chìa Khóa Phòng Két Kho Sau", category = ItemCategory.KeyOrQuest, rarity = ItemRarity.Epic, value = 420, weight = 0.08f, maxStack = 1, isKey = true, keyDoorId = "backroom_vip" });
            Add(new ItemDef { id = "key_tech", displayName = "Thẻ Từ Phòng Máy Chủ", category = ItemCategory.KeyOrQuest, rarity = ItemRarity.Rare, value = 340, weight = 0.05f, maxStack = 1, isKey = true, keyDoorId = "tech_room" });
            Add(new ItemDef { id = "key_station", displayName = "Chìa Khóa Kho Trạm Xăng", category = ItemCategory.KeyOrQuest, rarity = ItemRarity.Rare, value = 220, weight = 0.08f, maxStack = 1, isKey = true, keyDoorId = "station_store" });
            Add(new ItemDef { id = "key_medroom", displayName = "Chìa Khóa Kho Y Tế", category = ItemCategory.KeyOrQuest, rarity = ItemRarity.Rare, value = 220, weight = 0.08f, maxStack = 1, isKey = true, keyDoorId = "lake_medroom" });
            Add(new ItemDef { id = "key_motel", displayName = "Chìa Khóa Phòng 204", category = ItemCategory.KeyOrQuest, rarity = ItemRarity.Rare, value = 200, weight = 0.08f, maxStack = 1, isKey = true, keyDoorId = "motel_204" });
            Add(new ItemDef { id = "key_sawmill", displayName = "Chìa Khóa Két Quân Nhu Xưởng Cưa", category = ItemCategory.KeyOrQuest, rarity = ItemRarity.Epic, value = 460, weight = 0.12f, maxStack = 1, isKey = true, keyDoorId = "sawmill_vault" });
            Add(new ItemDef { id = "key_redx", displayName = "Chìa X Đỏ", category = ItemCategory.KeyOrQuest, rarity = ItemRarity.Epic, value = 440, weight = 0.1f, maxStack = 1, isKey = true, keyDoorId = "red_x" });
            Add(new ItemDef { id = "key_vestibule", displayName = "Chìa Tiền Sảnh K-09", category = ItemCategory.KeyOrQuest, rarity = ItemRarity.Epic, value = 480, weight = 0.1f, maxStack = 1, isKey = true, keyDoorId = "k09_vestibule" });

            // 5. Rounds: carried loose in the bags, reloading takes them from there
            Add(new ItemDef { id = "rounds_pistol", displayName = "Đạn 9mm", category = ItemCategory.Ammo, rarity = ItemRarity.Common, value = 1, weight = 0.01f, maxStack = 120, bundle = 30 });
            Add(new ItemDef { id = "rounds_rifle", displayName = "Đạn Súng Trường", category = ItemCategory.Ammo, rarity = ItemRarity.Uncommon, value = 2, weight = 0.015f, maxStack = 90, bundle = 30 });
            Add(new ItemDef { id = "rounds_shell", displayName = "Đạn Hoa Cải", category = ItemCategory.Ammo, rarity = ItemRarity.Uncommon, value = 4, weight = 0.04f, maxStack = 40, bundle = 8 });
            Add(new ItemDef { id = "rounds_sniper", displayName = "Đạn Bắn Tỉa", category = ItemCategory.Ammo, rarity = ItemRarity.Rare, value = 5, weight = 0.03f, maxStack = 40, bundle = 10 });
            Add(new ItemDef { id = "rounds_cell", displayName = "Pin Xung Điện", category = ItemCategory.Ammo, rarity = ItemRarity.Rare, value = 4, weight = 0.03f, maxStack = 40, bundle = 10 });
            Add(new ItemDef { id = "rounds_50", displayName = "Đạn .50 BMG", category = ItemCategory.Ammo, rarity = ItemRarity.Epic, value = 40, weight = 0.12f, maxStack = 20, bundle = 5, scarce = true });
            Add(new ItemDef { id = "rounds_40", displayName = "Lựu đạn 40 mm", category = ItemCategory.Ammo, rarity = ItemRarity.Epic, value = 65, weight = 0.25f, maxStack = 12, bundle = 3, scarce = true });

            // 6. What the legendary guns are put together from; noted down for good once it reaches the bunker
            AddPart("part_m82_barrel", "Nòng Barrett M82", "gun_m82", 4f, "Két VIP trong Kho Sau Chợ");
            AddPart("part_m82_receiver", "Thân súng Barrett M82", "gun_m82", 3.5f, "Thùng Tiếp Tế thả dù");
            AddPart("part_m82_scope", "Kính ngắm Barrett M82", "gun_m82", 1.2f, "Túi của Đại Ca Sẹo");
            AddPart("part_pkm_barrel", "Nòng PKM", "gun_pkm", 2.6f, PkmSource);
            AddPart("part_pkm_receiver", "Thân súng PKM", "gun_pkm", 3.2f, PkmSource);
            AddPart("part_pkm_box", "Hộp dây đạn PKM", "gun_pkm", 1.5f, PkmSource);
            AddPart("blueprint_m32", "Bản vẽ M32 MGL", "gun_m32", 0.1f, "Hòm trong Phòng Máy Chủ");
        }

        private const string PkmSource = "Hòm ở Bãi Container, túi Thợ Săn Chột";

        private static void AddPart(string id, string name, string gunId, float weight, string where)
            => Add(new ItemDef { id = id, displayName = name, category = ItemCategory.KeyOrQuest, rarity = ItemRarity.Legend, weight = weight, gunPartOf = gunId, foundIn = where });

        private static void Add(ItemDef def) => _items[def.id] = def;

        public static readonly string[] AmmoIds = { "rounds_pistol", "rounds_rifle", "rounds_shell", "rounds_sniper", "rounds_cell", "rounds_50", "rounds_40" };
        private const int CommonAmmo = 5; // the first ones; the rest are scarce

        /// <summary>Rounds for a crate. Scarce ones only lie in military crates and safes, and even there not often.</summary>
        public static ItemDef RollAmmo(string pool, GunDef heldGun)
        {
            bool rich = pool == "weapon" || pool == "airdrop" || pool == "vip";
            if (heldGun != null)
            {
                ItemDef fits = Get(heldGun.AmmoId);
                if (!fits.scarce || (rich && Random.value < 0.6f)) return fits;
            }
            bool rare = rich && Random.value < 0.1f;
            return Get(AmmoIds[rare ? Random.Range(CommonAmmo, AmmoIds.Length) : Random.Range(0, CommonAmmo)]);
        }

        /// <summary>Chance that a crate of this pool holds a bundle of rounds on top of its usual contents.</summary>
        public static float AmmoChance(string poolType) => poolType switch
        {
            "weapon" => 1f,
            "airdrop" => 1f,
            "vip" => 0.6f,
            "general" => 0.25f,
            _ => 0.08f
        };

        /// <summary>With some luck two items are rolled and the rarer one is kept.</summary>
        public static ItemDef RollRandomLoot(string poolType, float secondRoll)
        {
            ItemDef item = RollRandomLoot(poolType);
            if (secondRoll <= 0f || Random.value >= secondRoll) return item;
            ItemDef other = RollRandomLoot(poolType);
            if (item == null || other == null) return item ?? other;
            return other.rarity > item.rarity || (other.rarity == item.rarity && other.value > item.value) ? other : item;
        }

        public static ItemDef RollRandomLoot(string poolType)
        {
            float r = Random.value;
            return poolType switch
            {
                "food" => r < 0.28f ? Get("fish_can") : r < 0.52f ? Get("warm_milk") : r < 0.75f ? Get("energy_drink") : r < 0.90f ? Get("mre_pack") : Get("gold_salmon"),
                "meds" => r < 0.32f ? Get("bandage") : r < 0.54f ? Get("painkiller") : r < 0.74f ? Get("medkit") : r < 0.86f ? Get("surv12") : r < 0.94f ? Get("adrenaline") : Get("catnip"),
                "tech" => r < 0.22f ? Get("aa_battery") : r < 0.42f ? Get("wire") : r < 0.58f ? Get("fuse") : r < 0.74f ? Get("pcb") : r < 0.88f ? Get("ssd_drive") : r < 0.96f ? Get("mil_radio") : Get("gpu_card"),
                "garage" => r < 0.20f ? Get("spark_plug") : r < 0.40f ? Get("wrench") : r < 0.58f ? Get("metal_pipe") : r < 0.75f ? Get("tape") : r < 0.90f ? Get("fuel_can") : Get("car_battery"),
                "weapon" => r < 0.25f ? Get("gunpowder") : r < 0.45f ? Get("drop_m870") : r < 0.65f ? Get("drop_supp") : r < 0.82f ? Get("drop_ak74m") : r < 0.93f ? Get("drop_scope") : Get("drop_svd"),
                "airdrop" => r < 0.16f ? Get("drop_m4a1") : r < 0.28f ? Get("drop_scope") : r < 0.40f ? Get("drop_supp") : r < 0.54f ? Get("mre_pack") : r < 0.68f ? Get("surv12") : r < 0.80f ? Get("mil_radio") : r < 0.90f ? Get("gold_ring") : r < 0.96f ? Get("gpu_card") : Get("bitcoin_coin"),
                "vip" => r < 0.20f ? Get("gold_ring") : r < 0.38f ? Get("vintage_cam") : r < 0.55f ? Get("drop_m4a1") : r < 0.72f ? Get("key_backroom") : r < 0.88f ? Get("gpu_card") : Get("bitcoin_coin"),
                "motel" => r < 0.16f ? Get("cloth") : r < 0.30f ? Get("warm_milk") : r < 0.42f ? Get("energy_drink") : r < 0.54f ? Get("aa_battery") : r < 0.64f ? Get("painkiller") : r < 0.72f ? Get("tape") : r < 0.83f ? Get("old_watch") : r < 0.90f ? Get("ssd_drive") : r < 0.94f ? Get("gold_ring") : Get("vintage_cam"),
                "motel_safe" => r < 0.30f ? Get("gold_ring") : r < 0.55f ? Get("old_watch") : r < 0.80f ? Get("ssd_drive") : Get("vintage_cam"),
                "scrap" => r < 0.18f ? Get("metal_pipe") : r < 0.32f ? Get("wrench") : r < 0.46f ? Get("screw") : r < 0.59f ? Get("wire") : r < 0.69f ? Get("spark_plug") : r < 0.79f ? Get("pcb") : r < 0.87f ? Get("epoxy") : r < 0.92f ? Get("car_battery") : r < 0.96f ? Get("robo_core") : Get("mil_radio"),
                "forge" => r < 0.20f ? Get("metal_pipe") : r < 0.38f ? Get("screw") : r < 0.54f ? Get("gunpowder") : r < 0.68f ? Get("spark_plug") : r < 0.82f ? Get("wire") : r < 0.96f ? Get("pcb") : Get("gpu_card"),
                "depot" => r < 0.22f ? Get("screw") : r < 0.42f ? Get("wire") : r < 0.72f ? Get("pcb") : r < 0.96f ? Get("ssd_drive") : Get("gpu_card"),
                "depot_vip" => r < 0.12f ? Get("pcb") : r < 0.71f ? Get("ssd_drive") : r < 0.91f ? Get("gpu_card") : Get("bitcoin_coin"),
                // the fox of the timber yard: wires and gadgets, nothing priceless
                "fox" => r < 0.22f ? Get("wire") : r < 0.42f ? Get("spark_plug") : r < 0.64f ? Get("pcb") : r < 0.84f ? Get("ssd_drive") : r < 0.94f ? Get("mil_radio") : Get("gold_ring"),
                // the marked house in the town: what its people had to leave behind
                "redx" => r < 0.24f ? Get("ssd_drive") : r < 0.42f ? Get("gold_ring") : r < 0.58f ? Get("vintage_cam") : r < 0.74f ? Get("mil_radio") : r < 0.90f ? Get("gpu_card") : Get("bitcoin_coin"),
                // the store of the vestibule under the black market: what the institute keeps for itself
                "k09" => r < 0.26f ? Get("ssd_drive") : r < 0.46f ? Get("mil_radio") : r < 0.62f ? Get("adrenaline") : r < 0.76f ? Get("pcb") : r < 0.86f ? Get("gold_ring") : r < 0.95f ? Get("gpu_card") : Get("bitcoin_coin"),
                // the four bosses of the town, each with what he is after
                "colonel" => r < 0.22f ? Get("drop_ak74m") : r < 0.42f ? Get("mil_radio") : r < 0.60f ? Get("drop_supp") : r < 0.76f ? Get("ssd_drive") : r < 0.90f ? Get("gold_ring") : r < 0.95f ? Get("drop_svd") : Get("gpu_card"),
                "crackers" => r < 0.30f ? Get("gunpowder") : r < 0.48f ? Get("spark_plug") : r < 0.64f ? Get("fuel_can") : r < 0.80f ? Get("wire") : r < 0.92f ? Get("mil_radio") : Get("gold_ring"),
                "foreman" => r < 0.22f ? Get("metal_pipe") : r < 0.40f ? Get("gunpowder") : r < 0.56f ? Get("wrench") : r < 0.72f ? Get("car_battery") : r < 0.88f ? Get("old_watch") : Get("gold_ring"),
                "bully" => r < 0.22f ? Get("energy_drink") : r < 0.42f ? Get("tape") : r < 0.58f ? Get("aa_battery") : r < 0.74f ? Get("old_watch") : r < 0.90f ? Get("vintage_cam") : Get("gold_ring"),
                "buried" => r < 0.30f ? Get("screw") : r < 0.55f ? Get("cloth") : r < 0.75f ? Get("wire") : r < 0.90f ? Get("metal_pipe") : Get("old_watch"),
                _ => r < 0.20f ? Get("wood") : r < 0.38f ? Get("screw") : r < 0.54f ? Get("cloth") : r < 0.68f ? Get("tape") : r < 0.80f ? Get("epoxy") : r < 0.92f ? Get("bandage") : Get("old_watch"),
            };
        }
    }
}
