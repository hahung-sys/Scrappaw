using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// The two who trade during a raid: Ông Ba Mũ Trùm under the forest, Cò Mũ Phớt under the town. They take nothing but coin pouches out of the bags, have little
    /// of anything and do not care what is in the bunker.
    /// </summary>
    public class RaidMerchant : MapInteractable
    {
        public bool broker; // Cò Mũ Phớt, not the old man of the forest
        public string Name => broker ? "Cò Mũ Phớt" : "Ông Ba Mũ Trùm";

        public class Offer
        {
            public ItemDef item;
            public int price, left; // coin pouches
        }

        public enum Deal { Done, Poor, Full, SoldOut }

        public readonly List<Offer> stock = new List<Offer>();
        public string Line { get; private set; } = "";

        private static readonly string[] Hello =
        {
            "Đứng gọn vô, mùi khí độc bám đầy lông rồi kìa. Đem Túi Xu không?", "Xuống được tới đây là gan đấy. Ngó hàng đi.",
            "Dưới này yên ắng, mỗi tội ẩm quá. Mua gì thì mua lẹ.", "Ta chỉ lấy Túi Xu nằm trong ba lô. Đừng kể chuyện trên căn cứ.",
            "Nhẹ cái chân thôi, lính gác bên kho thính tai lắm."
        };
        private static readonly string[] Thanks = { "Cầm chắc vào, ra khỏi hầm rồi mất ta không đền đâu.", "Xong xuôi. Tiền trao cháo múc, gọn ghẽ.", "Hợp mắt đấy. Dùng cho khéo kẻo uổng công xuống đây." };
        private static readonly string[] TooPoor = { "Thiếu Túi Xu rồi nhóc. Về lục thêm rồi hẵng quay lại.", "Ta không ghi sổ nợ đâu. Có đủ Túi Xu trong ba lô hãy nói." };
        private static readonly string[] TooFull = { "Ba lô căng như bụng mèo no cá rồi, bỏ bớt đồ ra đi.", "Chật cứng rồi kìa. Dọn bớt rồi quay lại lấy." };
        private static readonly string[] NoneLeft = { "Món đó sạch bách rồi. Chờ chuyến sau nếu ta còn ngồi đây.", "Hết hàng rồi. Dưới hầm này đâu có xưởng đẻ ra thêm được." };

        // The broker: smooth, always in a hurry, knows a price for everything
        private static readonly string[] BrokerHello =
        {
            "Khẽ thôi, camera bên kia có tai đấy. Cần gì, tôi có mối.", "Cò Mũ Phớt đây. Hàng thật, giá thật, chỉ có tên là giả.",
            "Ông kiểm lâm có ghé đây, mua đúng một cái mặt nạ rồi đi thẳng.", "Túi Xu để lên bàn, chuyện khác khỏi bàn.",
            "Cửa Áp Suất trong kia hả? Tôi chưa có mối nào mở được đâu."
        };
        private static readonly string[] BrokerThanks = { "Chốt! Coi như hai bên chưa từng gặp nhau.", "Nhanh gọn. Khách sộp phải thế chứ.", "Của bạn đó. Lối ra G5 ở phía nam, đừng quên đường." };
        private static readonly string[] BrokerPoor = { "Thiếu Túi Xu rồi, bạn hiền. Mối quen cũng không bớt.", "Chừng đó mới đủ tiền nước thôi. Kiếm thêm đi." };
        private static readonly string[] BrokerFull = { "Ba lô chật thế kia thì nhét vào đâu? Bỏ bớt đi.", "Dọn chỗ trước đã, hàng tôi giữ cho." };
        private static readonly string[] BrokerNone = { "Món đó có người lấy mất rồi. Hẹn chuyến sau.", "Hết sạch. Mối của tôi cũng chỉ có vậy thôi." };

        private static readonly string[] Purse = { ItemCatalog.CoinPouch };

        private void Start()
        {
            if (transform.Find("CatVisual") != null) return;
            if (broker) TraderModels.DressBroker(CatModelBuilder.BuildCat(transform, Palette.EnemyTabby, Palette.HeroCream, Palette.PropMetalDark, 1.04f, false));
            else
                ForestFoeModels2.DressTrader(CatModelBuilder.BuildCat(transform, Palette.SmokeGray, Palette.HeroCream, Palette.PropMetalDark, 1.08f, false));
        }

        public override void ResetForRaid()
        {
            stock.Clear();
            void Put(string id, int price, int left) => stock.Add(new Offer { item = ItemCatalog.Get(id), price = price, left = left });
            Put(ItemCatalog.GasMask, 2, 1);
            if (broker)
            {
                Put("medkit", 2, 2);
                Put("adrenaline", 2, 2);
                Put("fuse", 1, 1); // for the main switch
                Put("key_redx", 5, 1);
                return;
            }
            Put("medkit", 2, 2);
            Put(LaidTrap.ItemId, 1, 2);
            Put("energy_drink", 1, 2);
            Put(CharmCatalog.FeatherId, 8, 1); // the one precious thing
        }

        private void Awake() => ResetForRaid(); // the builder has set who he is

        public override string GetPrompt(PlayerController p) => $"[E] Xem hàng của {Name}";
        public override string[] GetPromptIcons(PlayerController p) => Purse;
        public override bool CanInteract(PlayerController p) => true;

        public override void Interact(PlayerController p)
        {
            Say(broker ? BrokerHello : Hello);
            GameManager.Instance?.OpenTrade(this);
        }

        /// <summary>One piece for its price. Either both change hands or nothing does.</summary>
        public Deal Buy(int i)
        {
            Offer offer = stock[i];
            var inv = InventorySystem.Instance;
            Deal deal = offer.left <= 0 ? Deal.SoldOut
                : inv.CountInRaidBags(ItemCatalog.CoinPouch) < offer.price ? Deal.Poor
                : inv.TradePouches(offer.price, offer.item) ? Deal.Done : Deal.Full;
            Say(broker ? deal switch { Deal.Done => BrokerThanks, Deal.Poor => BrokerPoor, Deal.Full => BrokerFull, _ => BrokerNone }
                : deal switch { Deal.Done => Thanks, Deal.Poor => TooPoor, Deal.Full => TooFull, _ => NoneLeft });
            if (deal != Deal.Done) { AudioSynth.Play("reload", 0.35f, 0.2f); return deal; }
            offer.left--;
            AudioSynth.Play("loot", 0.7f);
            return deal;
        }

        private void Say(string[] lines) => Line = lines[Random.Range(0, lines.Length)];
    }
}
