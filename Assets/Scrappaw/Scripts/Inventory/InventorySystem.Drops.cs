using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;

namespace Scrappaw.Inventory
{
    /// <summary>Leaving things behind in the streets to make room.</summary>
    public partial class InventorySystem
    {
        /// <summary>Puts part of a backpack stack at the cat's feet. Locked slots stay where they are.</summary>
        public bool DropStack(int index, int count)
        {
            var player = PlayerController.Instance;
            if (index < 0 || index >= backpack.Count || player == null) return false;
            if (GameManager.Instance == null || !GameManager.Instance.IsRaidActive) return false;
            ItemStack stack = backpack[index];
            count = Mathf.Min(count, stack.count);
            if (stack.locked || count <= 0) return false;

            // What was brought from home goes first. A find is no longer one while it lies on the ground
            ItemStack found = raidFinds.Find(s => s.def.id == stack.def.id);
            int finds = found != null ? Mathf.Clamp(found.count - (CountInRaidBags(stack.def.id) - count), 0, Mathf.Min(found.count, count)) : 0;
            if (!GroundPickup.Drop(stack.def, count, finds, player.transform.position)) return false;

            if (found != null && (found.count -= finds) <= 0) raidFinds.Remove(found);
            if ((stack.count -= count) <= 0) backpack.RemoveAt(index);
            AudioSynth.Play("loot", 0.45f);
            return true;
        }

        /// <summary>Takes back as much as fits of something that was dropped. Returns how many went into the bags.</summary>
        public int TakeBack(ItemDef def, int count, int finds)
        {
            count = Mathf.Min(count, Space(backpack, backpackCapacity, def) + Space(turtleSafe, turtleCapacity, def));
            if (count <= 0 || !AddToBags(def, count)) return 0;
            finds = Mathf.Min(finds, count);
            if (finds > 0)
            {
                ItemStack found = raidFinds.Find(s => s.def.id == def.id);
                if (found != null) found.count += finds;
                else raidFinds.Add(new ItemStack(def, finds));
            }
            LootFeed.Add(def, count);
            return count;
        }
    }
}
