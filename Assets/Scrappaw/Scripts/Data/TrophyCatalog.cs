namespace Scrappaw.Data
{
    /// <summary>What the bunker shows off: finds that stay in the case for good, and the guns on the rack.</summary>
    public static class TrophyCatalog
    {
        public class Trophy
        {
            public string id;
            public string foundIn;
        }

        /// <summary>Only in the chest of a strong room, on top of what it holds anyway.</summary>
        public const string FigureId = "toy_figure";
        public const float FigureChance = 0.10f;

        // From left to right in the case
        public static readonly Trophy[] All =
        {
            new Trophy { id = "vintage_cam", foundIn = "Két VIP, hòm khóa" },
            new Trophy { id = "gold_ring", foundIn = "Két VIP, hòm khóa" },
            new Trophy { id = "boss_badge", foundIn = "Túi của Đại Ca Sẹo" },
            new Trophy { id = "bitcoin_coin", foundIn = "Két VIP, hiếm gặp" },
            new Trophy { id = FigureId, foundIn = "Phòng két, hiếm gặp" }
        };

        /// <summary>The guns on the rack, from left to right.</summary>
        public static readonly string[] RackGuns = { "gun_pkm", "gun_m82", "gun_m32" };

        public static bool Has(string itemId) => System.Array.Exists(All, t => t.id == itemId);
    }
}
