using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Inventory
{
    /// <summary>Money for the road: coin pouches lie in the backpack like anything else and are lost like anything else.</summary>
    public partial class InventorySystem
    {
        /// <summary>In the bunker only, always for exactly what a pouch is worth.</summary>
        public bool PackPouch()
        {
            if (!RequireBunker()) return false;
            ItemDef pouch = ItemCatalog.Get(ItemCatalog.CoinPouch);
            if (cash < pouch.value) { GameManager.Instance?.PushToast($"Thiếu Xu! Mỗi Túi Xu cần {pouch.value} Xu.", "ui_cash"); return false; }
            if (Space(backpack, backpackCapacity, pouch) < 1) { GameManager.Instance?.PushToast("Ba lô đầy! Dọn chỗ rồi hãy lấy Túi Xu."); return false; }
            AddStacks(backpack, backpackCapacity, pouch, FillStacks(backpack, pouch, 1));
            cash -= pouch.value;
            AudioSynth.Play("loot", 0.5f);
            return true;
        }

        public bool UnpackPouch()
        {
            if (!RequireBunker() || !ConsumeFromRaidBags(ItemCatalog.CoinPouch, 1)) return false;
            cash += ItemCatalog.Get(ItemCatalog.CoinPouch).value;
            AudioSynth.Play("loot", 0.5f);
            return true;
        }

        /// <summary>Hands over pouches and puts the ware into the bags. When it does not fit, not even into the room the pouches leave, nothing has changed.</summary>
        public bool TradePouches(int price, ItemDef ware)
        {
            List<ItemStack> bag = Copy(backpack), turtle = Copy(turtleSafe);
            if (!ConsumeFromRaidBags(ItemCatalog.CoinPouch, price)) return false;
            if (!AddToBags(ware, 1))
            {
                Restore(backpack, bag);
                Restore(turtleSafe, turtle);
                return false;
            }
            NoteTrophy(ware);
            LootFeed.Add(ware, 1);
            // Pouches that were found and are spent now are no haul any more
            ItemStack found = raidFinds.Find(s => s.def.id == ItemCatalog.CoinPouch);
            if (found != null && (found.count = Mathf.Min(found.count, CountInRaidBags(ItemCatalog.CoinPouch))) <= 0) raidFinds.Remove(found);
            return true;
        }

        private static List<ItemStack> Copy(List<ItemStack> bag) => bag.ConvertAll(s => new ItemStack(s.def, s.count, s.locked));

        private static void Restore(List<ItemStack> bag, List<ItemStack> was)
        {
            bag.Clear();
            bag.AddRange(was);
        }
    }
}
