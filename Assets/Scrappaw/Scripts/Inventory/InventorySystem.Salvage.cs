using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Inventory
{
    /// <summary>Tí takes things apart, and valuables are turned into money.</summary>
    public partial class InventorySystem
    {
        /// <summary>
        /// How many can be taken apart or sold: unlocked stacks of the stash and the backpack, never the turtle. A save can
        /// hold a locked stack in the stash too, so this has to count exactly what <see cref="TakeUnlocked"/> takes.
        /// </summary>
        public int SalvageableCount(string itemId)
        {
            int n = 0;
            foreach (var list in new[] { bunkerStash, backpack })
                foreach (var s in list) if (s.def.id == itemId && !s.locked) n += s.count;
            return n;
        }

        public bool Salvage(string itemId, int count)
        {
            SalvageRecipe recipe = StationCatalog.SalvageFor(itemId);
            if (count <= 0 || !RequireBunker()) return false;
            if (recipe == null) { GameManager.Instance?.PushToast("Không thể tháo chìa khóa hoặc phụ tùng súng đặc biệt."); return false; }
            if (workbenchLevel < recipe.level) { GameManager.Instance?.PushToast($"Cần Bàn chế tạo cấp {recipe.level} để tháo món này:", itemId); return false; }
            if (SalvageableCount(itemId) < count)
            {
                if (CountTotal(itemId) >= count) GameManager.Instance?.PushToast("Không tháo được đồ đang khóa ô.", itemId);
                return false;
            }
            count = TakeUnlocked(itemId, count);
            if (count == 0) return false;
            foreach (var part in recipe.gives) Stash(ItemCatalog.Get(part.id), part.count * count);
            AudioSynth.Play("reload", 0.65f);
            GameManager.Instance?.PushToast("Đã tháo rã, nhận về Kho:", Pictures(recipe.gives));
            return true;
        }

        /// <summary>Returns how many were really taken: only that is paid for.</summary>
        private int TakeUnlocked(string itemId, int count)
        {
            int left = count;
            foreach (var list in new[] { bunkerStash, backpack })
                for (int i = list.Count - 1; i >= 0 && left > 0; i--)
                {
                    if (list[i].def.id != itemId || list[i].locked) continue;
                    int take = Mathf.Min(left, list[i].count);
                    list[i].count -= take;
                    left -= take;
                    if (list[i].count <= 0) list.RemoveAt(i);
                }
            return count - left;
        }

        private void Stash(ItemDef def, int count)
        {
            for (; count > 0; count -= def.maxStack) AddToStashMerged(new ItemStack(def, Mathf.Min(count, def.maxStack)));
        }

        // ---------------------------------------------------------------- selling
        /// <summary>Sells part of one unlocked stack of valuables, also when a station still needs it: the player picked it.</summary>
        public bool SellStack(ItemStack stack, int count)
        {
            if (stack == null || stack.def.category != ItemCategory.Valuable || count <= 0 || !RequireBunker()) return false;
            List<ItemStack> list = bunkerStash.Contains(stack) ? bunkerStash : backpack.Contains(stack) ? backpack : null;
            if (list == null) return false;
            if (stack.locked) { GameManager.Instance?.PushToast("Ô đang khóa! Mở khóa trước khi bán.", stack.def.id); return false; }
            count = Mathf.Min(count, stack.count);
            int gained = stack.def.value * count;
            stack.count -= count;
            if (stack.count <= 0) list.Remove(stack);
            cash += gained;
            AudioSynth.Play("rare", 0.65f);
            GameManager.Instance?.PushToast(count > 1 ? $"Đã bán ×{count} nhận +{gained} Xu:" : $"Đã bán +{gained} Xu:", stack.def.id);
            return true;
        }

        /// <summary>
        /// Sells the unlocked valuables in the stash and the backpack, except for what the stations still need.
        /// Locked stacks and the turtle are never touched and count towards that first.
        /// </summary>
        public void SellValuables()
        {
            if (!RequireBunker()) return;
            int gained = 0;
            var kept = new List<string>();
            foreach (var def in ItemCatalog.All.Values)
            {
                if (def.category != ItemCategory.Valuable || def.id == ItemCatalog.CoinPouch) continue;
                int loose = SalvageableCount(def.id);
                if (loose == 0) continue;
                int keep = Mathf.Clamp(ReservedCount(def.id) - (CountTotal(def.id) - loose), 0, loose);
                if (keep > 0) kept.Add(def.id);
                gained += def.value * KeepUnlocked(def.id, keep);
            }
            if (gained > 0)
            {
                cash += gained;
                AudioSynth.Play("rare", 0.65f);
            }
            string text = gained > 0
                ? kept.Count > 0 ? $"Bán nhận +{gained} Xu • Chừa lại cho công trình:" : $"Đã bán đồ giá trị nhận +{gained} Xu!"
                : kept.Count > 0 ? "Đã chừa toàn bộ đồ còn cần cho công trình / Máy Đào:" : "Chưa có đồ giá trị nào để bán.";
            GameManager.Instance?.PushToast(text, kept.ToArray());
        }

        /// <summary>Leaves so many of an item, first in the stash, then in the backpack. Returns how many were taken away.</summary>
        private int KeepUnlocked(string itemId, int keep)
        {
            int taken = 0;
            foreach (var list in new[] { bunkerStash, backpack })
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].def.id != itemId || list[i].locked) continue;
                    int stay = Mathf.Min(keep, list[i].count);
                    keep -= stay;
                    taken += list[i].count - stay;
                    list[i].count = stay;
                    if (stay == 0) list.RemoveAt(i--);
                }
            return taken;
        }
    }
}
