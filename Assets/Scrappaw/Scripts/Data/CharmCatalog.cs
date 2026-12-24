using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Data
{
    /// <summary>The eight kinds of charms the altar gives.</summary>
    public enum CharmId { Wind, Steel, Steady, Wolf, Claw, Catnip, Turtle, Hunter }

    /// <summary>One kind of charm with its strength in each of the three tiers.</summary>
    public class CharmDef
    {
        public CharmId id;
        public string item;      // name of its picture, and of its place in the save
        public string name;
        public string effect;    // {0} is the number of the tier
        public string more;      // second line for the wolf: {0} metres
        public float[] power;    // share, health, kilos, stamina or health per second, for tier 1, 2 and 3
        public bool share;       // shown as a percentage

        public string EffectText(int tier) => string.Format(effect, share ? $"{power[tier - 1] * 100f:0}%" : $"{power[tier - 1]:0.#}");
    }

    /// <summary>A charm as it is owned: kind and tier. Saved as "charm_wind_2".</summary>
    public readonly struct Charm
    {
        public readonly CharmDef def;
        public readonly int tier; // 1 to 3

        public Charm(CharmDef def, int tier)
        {
            this.def = def;
            this.tier = tier;
        }

        public string Key => def.item + "_" + tier;
        public Color Color => CharmCatalog.TierColors[tier - 1];
        public string TierName => CharmCatalog.TierNames[tier - 1];
    }

    /// <summary>What the altar gives for feathers, and what Tí gives back.</summary>
    public static class CharmCatalog
    {
        public const string FeatherId = "spirit_feather";
        public const int OfferCost = 8, BigOffer = 10, MostWorn = 2, Tiers = 3;
        public const float KillChance = 0.12f, CrateChance = 0.10f; // of a feather
        public const int BossFeathers = 2;
        public const float CatnipCalmSeconds = 8f; // without being hit, before it heals

        public static readonly string[] TierNames = { "Thường", "Hiếm", "Cực Hiếm" };
        public static readonly Color[] TierColors = { Palette.RarityCommon, Palette.RarityRare, Palette.RarityLegend };
        public static readonly float[] TierChance = { 0.75f, 0.20f, 0.05f };
        /// <summary>Feathers out of a charm that is taken apart.</summary>
        public static readonly int[] FeathersBack = { 3, 5, 7 };
        /// <summary>How far a cat with the wolf charm makes out its surroundings in the dark.</summary>
        public static readonly float[] WolfSight = { 3f, 4f, 5f };

        public static readonly CharmDef[] All =
        {
            new CharmDef { id = CharmId.Wind, item = "charm_wind", name = "Bước Gió", effect = "Chạy nhanh hơn {0}", share = true, power = new[] { 0.05f, 0.09f, 0.14f } },
            new CharmDef { id = CharmId.Steel, item = "charm_steel", name = "Thân Thép", effect = "+{0} máu tối đa", power = new[] { 15f, 30f, 45f } },
            new CharmDef { id = CharmId.Steady, item = "charm_steady", name = "Bàn Tay Vững", effect = "Độ giật giảm {0}", share = true, power = new[] { 0.10f, 0.18f, 0.25f } },
            new CharmDef { id = CharmId.Wolf, item = "charm_wolf", name = "Sói Đêm", effect = "Đèn pin chiếu xa hơn {0}", more = "Trong tối nhìn rõ hơn trong vòng {0} m", share = true, power = new[] { 0.15f, 0.25f, 0.35f } },
            new CharmDef { id = CharmId.Claw, item = "charm_claw", name = "Cận Chiến", effect = "Sát thương cận chiến +{0}", share = true, power = new[] { 0.15f, 0.28f, 0.40f } },
            new CharmDef { id = CharmId.Catnip, item = "charm_catnip", name = "Cỏ Mèo", effect = "Hồi {0} máu mỗi giây sau 8 giây không trúng đòn", power = new[] { 0.3f, 0.5f, 0.8f } },
            new CharmDef { id = CharmId.Turtle, item = "charm_turtle", name = "Rùa Vàng", effect = "Mang thêm {0} kg", power = new[] { 2f, 4f, 6f } },
            new CharmDef { id = CharmId.Hunter, item = "charm_hunter", name = "Thợ Săn", effect = "Hồi {0} thể lực mỗi khi hạ một địch", power = new[] { 12f, 22f, 35f } }
        };

        public static CharmDef Get(CharmId id) => All[(int)id];

        /// <summary>False for anything that is not a charm of this game.</summary>
        public static bool TryParse(string key, out Charm charm)
        {
            charm = default;
            if (string.IsNullOrEmpty(key) || key.Length < 3 || key[key.Length - 2] != '_') return false;
            int tier = key[key.Length - 1] - '0';
            string item = key.Substring(0, key.Length - 2);
            CharmDef def = System.Array.Find(All, c => c.item == item);
            if (def == null || tier < 1 || tier > Tiers) return false;
            charm = new Charm(def, tier);
            return true;
        }

        /// <summary>Two independent rolls from 0 to 1: the tier, then the kind. Within a tier every kind is as likely.</summary>
        public static Charm Pick(float tierRoll, float kindRoll)
        {
            int tier = tierRoll < TierChance[0] ? 1 : tierRoll < TierChance[0] + TierChance[1] ? 2 : 3;
            return new Charm(All[Mathf.Clamp((int)(kindRoll * All.Length), 0, All.Length - 1)], tier);
        }

        public static Charm Roll() => Pick(Random.value, Random.value);
    }
}
