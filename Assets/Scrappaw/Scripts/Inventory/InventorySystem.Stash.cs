using System.Collections.Generic;
using Scrappaw.Data;
using Scrappaw.Gameplay;

namespace Scrappaw.Inventory
{
    /// <summary>The sections of the bunker stash, in the order they are shown.</summary>
    public enum StashGroup { Gear, Ammo, Medicine, Food, Material, Valuable, KeyItem }

    /// <summary>The stash always lies in order: by section, then as in the catalog, full stacks first.</summary>
    public partial class InventorySystem
    {
        public static readonly StashGroup[] StashGroups = (StashGroup[])System.Enum.GetValues(typeof(StashGroup));

        private static Dictionary<string, int> _catalogPlace;

        public static StashGroup GroupOf(ItemDef def) => def.category switch
        {
            ItemCategory.Equipment => StashGroup.Gear,
            ItemCategory.Ammo => StashGroup.Ammo,
            ItemCategory.Survival => StashShelves.IsFood(def.id) ? StashGroup.Food : StashGroup.Medicine,
            ItemCategory.Valuable => StashGroup.Valuable,
            ItemCategory.KeyOrQuest => StashGroup.KeyItem,
            _ => StashGroup.Material
        };

        public void SortStash() => bunkerStash.Sort((a, b) =>
        {
            int order = GroupOf(a.def).CompareTo(GroupOf(b.def));
            if (order == 0) order = CatalogPlace(a.def.id).CompareTo(CatalogPlace(b.def.id));
            return order != 0 ? order : b.count.CompareTo(a.count);
        });

        private static int CatalogPlace(string id)
        {
            if (_catalogPlace == null)
            {
                _catalogPlace = new Dictionary<string, int>();
                foreach (string key in ItemCatalog.All.Keys) _catalogPlace[key] = _catalogPlace.Count;
            }
            return _catalogPlace.TryGetValue(id, out int place) ? place : int.MaxValue;
        }
    }
}
