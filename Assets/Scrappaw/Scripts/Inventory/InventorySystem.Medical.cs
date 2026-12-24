using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;

namespace Scrappaw.Inventory
{
    /// <summary>The medic station: medicine from scrap, and more health from all of it.</summary>
    public partial class InventorySystem
    {
        /// <summary>Share of health that medicine gives on top.</summary>
        public float HealBonus => StationCatalog.HealPerLevel * StationLevel(StationId.Medic);

        /// <summary>Health an item gives back right now. Food does not profit from the medic station.</summary>
        public float HealAmount(ItemDef def)
        {
            bool medicine = def.healAmount > 0f && def.category == ItemCategory.Survival && !StashShelves.IsFood(def.id);
            return medicine ? Mathf.Round(def.healAmount * (1f + HealBonus)) : def.healAmount;
        }

        /// <summary>The first of the alternatives that is there, null when none is.</summary>
        private Need? FirstOf(Need[] anyOf)
        {
            foreach (var n in anyOf) if (CountTotal(n.id) >= n.count) return n;
            return null;
        }

        public bool CanCraftMedicine(CraftRecipe r) => StationLevel(StationId.Medic) >= r.level && HasAll(r.parts) && (r.anyOf == null || FirstOf(r.anyOf).HasValue);

        public bool CraftMedicine(CraftRecipe r)
        {
            if (r == null || !RequireBunker()) return false;
            if (StationLevel(StationId.Medic) < r.level) { GameManager.Instance?.PushToast($"Cần Trạm Y Tế cấp {r.level}:", r.id); return false; }
            Need? either = r.anyOf != null ? FirstOf(r.anyOf) : null;
            if (r.anyOf != null && !either.HasValue) { GameManager.Instance?.PushToast("Cần 1 trong 2 món trong Kho/Ba lô:", Pictures(r.anyOf)); return false; }
            if (!HasAll(r.parts)) { GameManager.Instance?.PushToast("Chưa đủ vật liệu:", Pictures(r.parts)); return false; }
            if (either.HasValue) ConsumeItemFromAnyStorage(either.Value.id, either.Value.count);
            Consume(r.parts);
            Give(ItemCatalog.Get(r.id), r.amount);
            AudioSynth.Play("heal", 0.7f);
            GameManager.Instance?.PushToast($"Chế tạo thành công +{r.amount}", r.id);
            return true;
        }
    }
}
