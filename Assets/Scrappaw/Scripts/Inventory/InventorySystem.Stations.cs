using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Inventory
{
    public class MarketOffer
    {
        public string itemId;
        public int left;

        public int Price => StationCatalog.MarketPrice(itemId);
    }

    /// <summary>The stations of the two bunker wings: building them, the miner's safe and the black market's stock.</summary>
    public partial class InventorySystem
    {
        private readonly Dictionary<StationId, int> _stations = new Dictionary<StationId, int>();
        private readonly List<MarketOffer> _market = new List<MarketOffer>();

        /// <summary>0 = not built yet.</summary>
        public int StationLevel(StationId id) => _stations.TryGetValue(id, out int level) ? level : 0;

        /// <summary>What the next level costs, null at the top.</summary>
        public StationUpgrade NextStation(StationId id) => StationCatalog.Get(id) is StationDef def ? At(def.steps, StationLevel(id)) : null;

        /// <summary>Builds a station, or raises it by one level.</summary>
        public bool BuildStation(StationId id)
        {
            StationDef def = StationCatalog.Get(id);
            if (def == null || !RequireBunker()) return false;
            int level = StationLevel(id);
            if (!Pay(NextStation(id), level == 0 ? "xây" : "nâng cấp")) return false;
            _stations[id] = ++level;
            if (id == StationId.Market) RollMarket();
            GameManager.Instance?.PushToast(id switch
            {
                StationId.Gate => "Đã xây xong Cổng Dịch Chuyển! Kích hoạt Cột Tín Hiệu trong trận để tới thẳng đó.",
                StationId.Range => "Đã nâng cấp Trường Bắn: bốn bia giáp 0–3 sẵn sàng!",
                StationId.Miner => "Đã xây xong Máy Đào Bitcoin! Cắm card RTX để tăng thu nhập.",
                StationId.Market => "Đã mở Trạm Chợ Đen! Hàng mới về sau mỗi trận từ 3 phút.",
                StationId.Medic when level == 1 => "Đã xây Trạm Y Tế cấp 1: đồ y tế hồi thêm 10% máu!",
                StationId.Medic => "Trạm Y Tế lên cấp 2: đồ y tế hồi thêm 20% máu, mở thêm công thức!",
                _ => "Đã xây Trạm Cường Hóa! Bấm [E] để luyện 4 nhánh kỹ năng."
            });
            return true;
        }

        /// <summary>A raid of at least three minutes is over, whichever way. Called once per raid, before saving.</summary>
        public void OnValidRaidEnded()
        {
            var gm = GameManager.Instance;
            if (StationLevel(StationId.Miner) > 0)
            {
                int earned = Mathf.Min(MinerRate, StationCatalog.SafeLimit - MinerCoins);
                MinerCoins += earned;
                if (MinerCoins >= StationCatalog.SafeLimit) gm?.QueueToast($"Két Máy Đào đã đầy {StationCatalog.SafeLimit} Xu! Nhớ về thu hoạch.", "ui_cash");
                else gm?.QueueToast($"Máy Đào vừa thu thêm +{earned} Xu (két: {MinerCoins}/{StationCatalog.SafeLimit} Xu).", "ui_cash");
            }
            if (StationLevel(StationId.Market) > 0)
            {
                RollMarket();
                gm?.QueueToast("Chợ Đen vừa về lô hàng mới ở Cánh Đông!");
            }
        }

        // ---------------------------------------------------------------- miner
        /// <summary>RTX cards in the miner, 0 to 4.</summary>
        public int MinerCards { get; private set; }
        /// <summary>Waiting in the safe.</summary>
        public int MinerCoins { get; private set; }
        /// <summary>Earned per raid with the cards that are in it.</summary>
        public int MinerRate => StationCatalog.CoinsPerRaid + StationCatalog.CoinsPerCard * MinerCards;

        public bool InsertCard()
        {
            if (!RequireBunker() || StationLevel(StationId.Miner) == 0) return false;
            if (MinerCards >= StationCatalog.CardSlots) { GameManager.Instance?.PushToast("Máy Đào đã lắp đủ 4/4 card RTX!", StationCatalog.CardId); return false; }
            if (!ConsumeItemFromAnyStorage(StationCatalog.CardId, 1)) { GameManager.Instance?.PushToast("Chưa có Card Đồ Họa RTX trong Kho hoặc Ba lô:", StationCatalog.CardId); return false; }
            MinerCards++;
            AudioSynth.Play("reload", 0.65f);
            GameManager.Instance?.PushToast($"Đã lắp card RTX ({MinerCards}/{StationCatalog.CardSlots}): {MinerRate} Xu mỗi trận hợp lệ!", StationCatalog.CardId);
            return true;
        }

        public bool RemoveCard()
        {
            if (!RequireBunker() || MinerCards == 0) return false;
            MinerCards--;
            AddToStashMerged(new ItemStack(ItemCatalog.Get(StationCatalog.CardId)));
            AudioSynth.Play("loot", 0.5f);
            GameManager.Instance?.PushToast("Đã rút card RTX và cất vào Kho.", StationCatalog.CardId);
            return true;
        }

        /// <summary>Empties the safe. Returns how much was in it.</summary>
        public int CollectCoins()
        {
            if (!RequireBunker()) return 0;
            int amount = MinerCoins;
            if (amount == 0) { GameManager.Instance?.PushToast("Két Máy Đào đang trống. Chơi trận ≥ 3 phút để sinh Xu!", "ui_cash"); return 0; }
            MinerCoins = 0;
            cash += amount;
            AudioSynth.Play("rare", 0.65f);
            GameManager.Instance?.PushToast($"Đã thu hoạch +{amount} Xu từ Máy Đào!", "ui_cash");
            return amount;
        }

        // ---------------------------------------------------------------- black market
        public IReadOnlyList<MarketOffer> Market => _market;

        /// <summary>A key that was found, bought or noted down since the stock came in.</summary>
        public bool AlreadyHasKey(string itemId)
        {
            ItemDef def = ItemCatalog.Get(itemId);
            return def != null && def.isKey && (registeredKeys.Contains(def.keyDoorId) || CountTotal(itemId) > 0);
        }

        /// <summary>Four or five different things, common ones more often.</summary>
        private void RollMarket()
        {
            _market.Clear();
            var pool = new List<MarketWare>(StationCatalog.Wares);
            pool.RemoveAll(w => AlreadyHasKey(w.id));
            int kinds = Random.Range(StationCatalog.MarketMost - 1, StationCatalog.MarketMost + 1);
            while (_market.Count < kinds && pool.Count > 0)
            {
                int total = 0, at = 0;
                foreach (var w in pool) total += w.weight;
                for (int roll = Random.Range(0, total); roll >= pool[at].weight; at++) roll -= pool[at].weight;
                _market.Add(new MarketOffer { itemId = pool[at].id, left = Random.Range(1, pool[at].most + 1) });
                pool.RemoveAt(at);
            }
        }

        public bool BuyOffer(int index)
        {
            if (!RequireBunker() || StationLevel(StationId.Market) == 0 || index < 0 || index >= _market.Count) return false;
            MarketOffer offer = _market[index];
            if (AlreadyHasKey(offer.itemId)) { GameManager.Instance?.PushToast("Bạn đã có món này rồi!", offer.itemId); return false; }
            if (offer.left <= 0) { GameManager.Instance?.PushToast("Món này đã hết hàng! Chờ trận sau hoặc bấm Làm mới.", offer.itemId); return false; }
            if (cash < offer.Price) { GameManager.Instance?.PushToast($"Thiếu Xu! Cần {offer.Price} Xu để mua", offer.itemId); return false; }
            cash -= offer.Price;
            offer.left--;
            ItemDef def = ItemCatalog.Get(offer.itemId);
            if (def.isKey) registeredKeys.Add(def.keyDoorId);
            else Give(def, 1);
            AudioSynth.Play("rare", 0.7f);
            GameManager.Instance?.PushToast(def.isKey ? "Đã mua và lưu chìa vĩnh viễn!" : "Đã mua ở Chợ Đen:", offer.itemId);
            return true;
        }

        public bool RefreshMarket()
        {
            const int cost = StationCatalog.MarketRefreshCost;
            if (!RequireBunker() || StationLevel(StationId.Market) == 0) return false;
            if (cash < cost) { GameManager.Instance?.PushToast($"Thiếu Xu! Cần {cost} Xu để làm mới Chợ Đen", "ui_cash"); return false; }
            cash -= cost;
            RollMarket();
            AudioSynth.Play("reload", 0.65f);
            GameManager.Instance?.PushToast($"Đã làm mới hàng Chợ Đen (-{cost} Xu)!", "ui_cash");
            return true;
        }

        // ---------------------------------------------------------------- what "sell all" must leave alone
        /// <summary>How many of an item are still needed to build or raise a station, or to fill the miner.</summary>
        public int ReservedCount(string itemId)
        {
            int n = itemId == StationCatalog.CardId ? StationCatalog.CardSlots - MinerCards : 0;
            foreach (var def in StationCatalog.Stations)
                for (int level = StationLevel(def.id); level < def.Top; level++)
                    foreach (var part in def.steps[level].parts)
                        if (part.id == itemId) n += part.count;
            return n;
        }

        // ---------------------------------------------------------------- saving
        public void SaveStations(SaveData d)
        {
            foreach (StationId id in System.Enum.GetValues(typeof(StationId)))
                if (StationLevel(id) > 0) d.stations.Add(new SavedStack { id = KeyOf(id), count = StationLevel(id) });
            d.minerCards = MinerCards;
            d.minerCoins = MinerCoins;
            foreach (var offer in _market) d.marketStock.Add(new SavedStack { id = offer.itemId, count = offer.left });
            foreach (var skill in StationCatalog.Skills)
                if (SkillLevel(skill.id) > 0) d.skills.Add(new SavedStack { id = KeyOf(skill.id), count = SkillLevel(skill.id) });
            SaveCharms(d);
            SaveDiscoveries(d);
        }

        /// <summary>Saves from before the wings have none of this: everything counts as not built.</summary>
        public void RestoreStations(SaveData d)
        {
            _stations.Clear();
            _skills.Clear();
            _market.Clear();
            foreach (StationId id in System.Enum.GetValues(typeof(StationId)))
            {
                int level = Find(d.stations, KeyOf(id));
                StationDef def = StationCatalog.Get(id);
                if (def != null && level > 0) _stations[id] = Mathf.Min(level, def.Top);
            }
            foreach (var skill in StationCatalog.Skills)
            {
                int level = Find(d.skills, KeyOf(skill.id));
                if (level > 0) _skills[skill.id] = Mathf.Min(level, skill.steps.Length);
            }
            MinerCards = Mathf.Clamp(d.minerCards, 0, StationCatalog.CardSlots);
            MinerCoins = Mathf.Clamp(d.minerCoins, 0, StationCatalog.SafeLimit);
            foreach (var saved in d.marketStock ?? new List<SavedStack>())
            {
                MarketWare ware = System.Array.Find(StationCatalog.Wares, w => w.id == saved.id);
                if (ware == null || _market.Count >= StationCatalog.MarketMost || _market.Exists(o => o.itemId == ware.id)) continue;
                _market.Add(new MarketOffer { itemId = ware.id, left = Mathf.Clamp(saved.count, 0, ware.most) });
            }
            if (StationLevel(StationId.Market) > 0 && _market.Count == 0) RollMarket();
            RestoreCharms(d);
            RestoreDiscoveries(d);
        }

        private static string KeyOf(System.Enum id) => id.ToString().ToLowerInvariant();

        private static int Find(List<SavedStack> list, string id) => list?.Find(s => s.id == id)?.count ?? 0;
    }
}
