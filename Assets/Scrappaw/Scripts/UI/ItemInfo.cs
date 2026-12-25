using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.UI
{
    /// <summary>
    /// What the interface knows about anything with an id: items, guns, attachments, melee weapons, throwables,
    /// armour and meals. The picture stands for the item everywhere; name and stats appear when it is pointed at.
    /// </summary>
    public class ItemInfo
    {
        public struct Line
        {
            public Glyph glyph;
            public string text;
        }

        public string name;
        public string kind;
        public Color color = Palette.RarityCommon;
        public int value;
        public Texture2D icon;
        public readonly List<Line> lines = new List<Line>();

        private static readonly Dictionary<string, ItemInfo> Cache = new Dictionary<string, ItemInfo>();
        private static float _healBonus; // the cached texts were written with this
        private static readonly Color[] TierColors =
            { Palette.RarityCommon, Palette.RarityCommon, Palette.RarityUncommon, Palette.RarityRare, Palette.RarityLegend };

        /// <summary>Never null; unknown ids get a question mark without a picture.</summary>
        public static ItemInfo Of(string id)
        {
            if (string.IsNullOrEmpty(id)) id = "?";
            InventorySystem inv = InventorySystem.Instance;
            if (inv != null && inv.HealBonus != _healBonus) { _healBonus = inv.HealBonus; Cache.Clear(); }
            if (Cache.TryGetValue(id, out ItemInfo info)) return info;
            info = Describe(id) ?? new ItemInfo { name = id, kind = "" };
            info.icon = Resources.Load<Texture2D>("ItemIcons/" + PictureId(id));
            Cache[id] = info;
            return info;
        }

        /// <summary>Guns and attachments found in crates use the picture of the real thing.</summary>
        public static string PictureId(string id)
        {
            ItemDef def = ItemCatalog.Get(id);
            if (CharmCatalog.TryParse(id, out Charm charm)) return charm.def.item; // the three tiers share a picture
            if (def == null) return id;
            if (!string.IsNullOrEmpty(def.unlocksGunId)) return def.unlocksGunId;
            return string.IsNullOrEmpty(def.unlocksAttachmentId) ? id : def.unlocksAttachmentId;
        }

        private void Add(Glyph glyph, string text) => lines.Add(new Line { glyph = glyph, text = text });

        private static ItemInfo Describe(string id)
        {
            ItemDef item = ItemCatalog.Get(id);
            if (item != null) return FromItem(item);
            if (CharmCatalog.TryParse(id, out Charm charm))
            {
                var info = new ItemInfo { name = "Bùa " + charm.def.name, kind = $"Bùa hộ mệnh  •  {charm.TierName}", color = charm.Color };
                info.Add(Glyph.Sparkle, charm.def.EffectText(charm.tier));
                if (charm.def.more != null) info.Add(Glyph.Ghost, string.Format(charm.def.more, CharmCatalog.WolfSight[charm.tier - 1]));
                info.Add(Glyph.Hammer, $"Tháo ở bàn của Tí: {CharmCatalog.FeathersBack[charm.tier - 1]} Lông Vũ");
                return info;
            }
            GunDef gun = ArsenalCatalog.Guns.Find(g => g.id == id);
            if (gun != null) return FromGun(gun);
            AttachmentDef part = ArsenalCatalog.Attachments.Find(a => a.id == id);
            if (part != null)
            {
                var info = new ItemInfo { name = part.displayName, kind = SlotName(part.slot), value = part.price, color = part.price == 0 ? Palette.RarityCommon : part.price < 180 ? Palette.RarityUncommon : Palette.RarityRare };
                info.Add(Glyph.Sparkle, part.summary);
                return info;
            }
            MeleeDef melee = ArsenalCatalog.Melees.Find(m => m.id == id);
            if (melee != null) return FromMelee(melee);
            ThrowableDef thrown = ArsenalCatalog.Throwables.Find(t => t.id == id);
            if (thrown != null)
            {
                var info = new ItemInfo { name = thrown.displayName, kind = "Đồ ném", color = Palette.RarityUncommon };
                if (thrown.damage > 0f) info.Add(Glyph.Target, $"Sát thương {thrown.damage:0}");
                info.Add(Glyph.Ruler, $"Bán kính {thrown.radius:0.0} m  •  ném xa {thrown.maxRange:0} m");
                info.Add(Glyph.Timer, thrown.duration > 0.5f ? $"Tác dụng {thrown.duration:0.0} giây" : $"Nổ sau {thrown.fuseTime:0.0} giây");
                return info;
            }
            ArmorDef armor = ItemCatalog.Armors.Find(a => a.id == id);
            if (armor != null)
            {
                var info = new ItemInfo { name = armor.displayName, kind = "Áo giáp", value = armor.price, color = TierColors[Mathf.Min(armor.armorTier + 1, 4)] };
                info.Add(Glyph.Shield, armor.maxArmorPoints > 0f ? $"{armor.maxArmorPoints:0} điểm giáp, cấp {armor.armorTier}" : "Không có giáp");
                return info;
            }
            MealBuffDef meal = ItemCatalog.Meals.Find(m => m.id == id);
            if (meal != null)
            {
                var info = new ItemInfo { name = meal.displayName, kind = "Món ăn", color = Palette.RarityUncommon };
                info.Add(Glyph.Sparkle, meal.description);
                info.Add(Glyph.Timer, $"Kéo dài {meal.duration / 60f:0.#} phút, bếp cấp cao thì lâu hơn");
                if (meal.kitchenLevel > 1) info.Add(Glyph.Pot, $"Cần Bếp cấp {meal.kitchenLevel}");
                return info;
            }
            return null;
        }

        private static ItemInfo FromItem(ItemDef item)
        {
            var info = new ItemInfo { name = item.displayName, color = item.RarityColor(), value = item.value };
            string category = item.category switch
            {
                ItemCategory.Scrap => "Vật liệu",
                ItemCategory.Valuable => "Đồ giá trị",
                ItemCategory.Survival => "Đồ ăn & thuốc",
                ItemCategory.Equipment => "Trang bị",
                ItemCategory.Ammo => "Đạn",
                _ => item.isKey ? "Chìa khóa" : "Vật phẩm đặc biệt"
            };
            string rarity = item.rarity switch
            {
                ItemRarity.Common => "Thường",
                ItemRarity.Uncommon => "Khá",
                ItemRarity.Rare => "Hiếm",
                ItemRarity.Epic => "Rất hiếm",
                _ => "Huyền thoại"
            };
            info.kind = $"{category}  •  {rarity}";
            if (item.healAmount > 0f) info.Add(Glyph.Heart, $"Hồi {(InventorySystem.Instance != null ? InventorySystem.Instance.HealAmount(item) : item.healAmount):0} máu");
            if (item.staminaRestore > 0f) info.Add(Glyph.Lightning, $"Hồi {item.staminaRestore:0} thể lực");
            if (item.spookRestore > 0f) info.Add(Glyph.Ghost, $"Giảm {item.spookRestore:0} hoảng loạn");
            if (item.IsAmmo) info.Add(Glyph.Crosshair, "Dùng cho " + GunsUsing(item.id));
            if (item.scarce) info.Add(Glyph.Warning, "Hiếm: hòm quân dụng, két, thùng tiếp tế");
            if (item.id == CharmCatalog.FeatherId) info.Add(Glyph.Ghost, $"Dâng {CharmCatalog.OfferCost} lông ở Bàn Thờ để nhận 1 bùa");
            if (item.id == LaidTrap.ItemId) info.Add(Glyph.Hand, "Giữ [T] để đặt: giữ chân địch đầu tiên giẫm vào");
            if (item.id == ItemCatalog.GasMask) info.Add(Glyph.Shield, "Bấm [X] để đeo: qua khí độc mà không mất máu");
            if (item.id == ItemCatalog.CoinPouch) info.Add(Glyph.Storefront, "Đổi 100 Xu ở bảng xuất kích, trả cho thương nhân dưới hầm");
            if (item.isKey) info.Add(Glyph.Key, "Mang về Căn cứ để lưu vĩnh viễn");
            if (!string.IsNullOrEmpty(item.gunPartOf))
            {
                info.Add(Glyph.Wrench, "Mang về Căn cứ để ráp " + ArsenalCatalog.GetGun(item.gunPartOf).displayName);
                info.Add(Glyph.Pin, item.foundIn);
            }
            info.Add(Glyph.Scales, $"{item.weight:0.##} kg{(item.maxStack > 1 ? $"  •  xếp chồng {item.maxStack}" : "")}");
            return info;
        }

        private static ItemInfo FromGun(GunDef gun)
        {
            var info = new ItemInfo { name = gun.displayName, kind = $"{CategoryName(gun.category)}  •  cấp {gun.tier}", value = gun.price, color = TierColors[Mathf.Clamp(gun.tier, 0, 4)] };
            info.Add(Glyph.Target, $"Sát thương {gun.damage:0}{(gun.pellets > 1 ? $" × {gun.pellets}" : "")}  •  xuyên giáp {gun.armorPen}");
            info.Add(Glyph.Gauge, $"{gun.rpm:0} viên/phút  •  băng {gun.magSize} viên");
            foreach (string trait in Traits(gun)) info.Add(Glyph.Sparkle, trait);
            info.Add(Glyph.Ruler, $"Tầm bắn {gun.range:0} m");
            info.Add(Glyph.Crosshair, "Dùng " + ItemCatalog.Get(gun.AmmoId).displayName);
            return info;
        }

        /// <summary>What sets a gun apart besides its numbers.</summary>
        private static IEnumerable<string> Traits(GunDef gun)
        {
            if (gun.blastRadius > 0f) yield return $"Nổ lan {gun.blastRadius:0.0} m, gần quá sẽ tự thương";
            if (gun.burst > 1) yield return $"Mỗi lần bấm bắn loạt {gun.burst} viên";
            if (gun.piercesCover) yield return $"Xuyên qua {gun.pierce} địch và vật chắn mỏng";
            if (gun.loadsSingly) yield return "Nạp từng viên, bắn được giữa chừng";
            if (gun.hasSuppressor) yield return "Giảm thanh sẵn trong nòng";
            if (gun.moveMult < 0.95f) yield return $"Nặng: đi chậm hơn {(1f - gun.moveMult) * 100f:0}%";
            if (!gun.canSuppress && !gun.hasSuppressor) yield return $"Không giảm thanh được, vang xa {gun.noiseRadius:0} m";
        }

        private static string GunsUsing(string ammoId)
        {
            var kinds = new List<string>();
            foreach (var gun in ArsenalCatalog.Guns)
            {
                string kind = gun.category == WeaponCategory.Special || !string.IsNullOrEmpty(gun.ammoId) ? gun.displayName : CategoryName(gun.category).ToLowerInvariant();
                if (gun.AmmoId == ammoId && !kinds.Contains(kind)) kinds.Add(kind);
            }
            return string.Join(", ", kinds);
        }

        private static ItemInfo FromMelee(MeleeDef melee)
        {
            var info = new ItemInfo { name = melee.displayName, kind = $"Cận chiến  •  cấp {melee.tier}", value = melee.price, color = TierColors[Mathf.Clamp(melee.tier, 0, 4)] };
            info.Add(Glyph.Target, $"Đánh nhẹ {melee.lightDamage:0}  •  đánh mạnh {melee.heavyDamage:0}");
            info.Add(Glyph.Ruler, $"Tầm {melee.reach:0.0} m  •  mỗi {melee.attackCooldown:0.00} giây");
            info.Add(Glyph.Ghost, $"Đánh lén ×{melee.stealthMultiplier:0.0}");
            if (melee.isCrowbarUtility) info.Add(Glyph.LockOpen, melee.breachesSteel ? "Cạy hòm, nắp cống và phá cả cửa két" : "Cạy hòm khóa và nắp cống");
            if (melee.blocksBackShots) info.Add(Glyph.Shield, "Đỡ đạn bắn sau lưng");
            if (melee.isElectricStun) info.Add(Glyph.Lightning, "Giật điện làm choáng");
            if (melee.dashDistance > 0f) info.Add(Glyph.Run, "Lướt tới khi chém");
            return info;
        }

        public static string SlotName(AttachmentSlot slot) => slot switch
        {
            AttachmentSlot.Muzzle => "Đầu nòng",
            AttachmentSlot.Optic => "Kính ngắm",
            AttachmentSlot.Underbarrel => "Đèn / Laser",
            AttachmentSlot.Magazine => "Băng đạn",
            _ => "Loại đạn"
        };

        private static string CategoryName(WeaponCategory c) => c switch
        {
            WeaponCategory.Pistol => "Súng ngắn",
            WeaponCategory.SMG => "Tiểu liên",
            WeaponCategory.Shotgun => "Súng hoa cải",
            WeaponCategory.AR => "Súng trường",
            WeaponCategory.DMR => "Súng trường thiện xạ",
            WeaponCategory.Sniper => "Súng bắn tỉa",
            WeaponCategory.LMG => "Súng máy",
            _ => "Vũ khí đặc biệt"
        };
    }
}
