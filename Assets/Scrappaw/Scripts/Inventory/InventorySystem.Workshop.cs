using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;

namespace Scrappaw.Inventory
{
    /// <summary>Upgrades of the four bunker stations, and what the workbench makes from scrap.</summary>
    public partial class InventorySystem
    {
        public const int MaxWorkbenchLevel = 3;
        public const int MaxKitchenLevel = 3;

        // The next upgrade of each station, null at the top
        public StationUpgrade NextWorkbench => At(WorkshopCatalog.Workbench, workbenchLevel - 1);
        public StationUpgrade NextKitchen => At(WorkshopCatalog.Kitchen, kitchenLevel - 1);
        public StationUpgrade NextGym => At(WorkshopCatalog.Gym, gymLevel);
        public StationUpgrade NextBackpack => At(WorkshopCatalog.Backpack, backpackLevel);

        private static StationUpgrade At(StationUpgrade[] steps, int i) => i >= 0 && i < steps.Length ? steps[i] : null;

        /// <summary>Filling all three throwable slots gets cheaper with a better workbench.</summary>
        public int GrenadeRefillCost => workbenchLevel >= 2 ? 40 : 70;

        /// <summary>A better kitchen makes every meal last longer: +25% at level 2, +50% at level 3.</summary>
        public float MealDuration(MealBuffDef meal) => meal.duration * (1f + 0.25f * (kitchenLevel - 1));

        public bool HasAll(Need[] parts)
        {
            foreach (var n in parts) if (CountTotal(n.id) < n.count) return false;
            return true;
        }

        public bool CanAfford(StationUpgrade step) => step != null && cash >= step.cash && HasAll(step.parts);

        private void Consume(Need[] parts)
        {
            foreach (var n in parts) ConsumeItemFromAnyStorage(n.id, n.count);
        }

        private static string[] Pictures(Need[] parts) => System.Array.ConvertAll(parts, n => n.id);

        private bool Pay(StationUpgrade step, string what = "nâng cấp")
        {
            if (step == null) { GameManager.Instance?.PushToast("Trạm này đã đạt cấp tối đa!"); return false; }
            if (!HasAll(step.parts)) { GameManager.Instance?.PushToast($"Chưa đủ vật liệu để {what}:", Pictures(step.parts)); return false; }
            if (cash < step.cash) { GameManager.Instance?.PushToast($"Thiếu Xu! Cần {step.cash} Xu để {what}", "ui_cash"); return false; }
            cash -= step.cash;
            Consume(step.parts);
            AudioSynth.Play("rare", 0.75f);
            return true;
        }

        public void UpgradeWorkbench()
        {
            if (!RequireBunker() || !Pay(NextWorkbench)) return;
            workbenchLevel++;
            GameManager.Instance?.PushToast($"Bàn chế tạo lên cấp {workbenchLevel}: có thêm công thức mới!");
        }

        public void UpgradeKitchen()
        {
            if (!RequireBunker() || !Pay(NextKitchen)) return;
            kitchenLevel++;
            GameManager.Instance?.PushToast($"Bếp lên cấp {kitchenLevel}: món ăn kéo dài thêm {(kitchenLevel - 1) * 25}%!");
        }

        public void UpgradeGym()
        {
            if (!RequireBunker() || !Pay(NextGym)) return;
            ApplyGymLevel();
            GameManager.Instance?.PushToast($"Phòng tập lên cấp {gymLevel}: +20 máu, +22 thể lực, +5 kg, +1 ô rùa!");
        }

        public void UpgradeBackpackSize()
        {
            if (!RequireBunker() || !Pay(NextBackpack)) return;
            ApplyBackpackLevel();
            GameManager.Instance?.PushToast($"Mít đã may xong: Ba lô giờ có {backpackCapacity} ô (+4 kg)!");
        }

        /// <summary>Attachments are made once and kept; rounds as often as there is scrap.</summary>
        public bool AlreadyMade(CraftRecipe recipe) => ItemCatalog.Get(recipe.id) == null && unlockedAttachments.Contains(recipe.id);

        public bool CanCraft(CraftRecipe recipe) => workbenchLevel >= recipe.level && !AlreadyMade(recipe) && HasAll(recipe.parts);

        public void Craft(CraftRecipe recipe)
        {
            if (recipe == null || !RequireBunker()) return;
            if (workbenchLevel < recipe.level) { GameManager.Instance?.PushToast($"Cần Bàn chế tạo cấp {recipe.level}:", recipe.id); return; }
            if (AlreadyMade(recipe)) { GameManager.Instance?.PushToast("Bạn đã có món này rồi!", recipe.id); return; }
            if (!HasAll(recipe.parts)) { GameManager.Instance?.PushToast("Chưa đủ vật liệu:", Pictures(recipe.parts)); return; }
            Consume(recipe.parts);
            ItemDef item = ItemCatalog.Get(recipe.id);
            if (item != null)
            {
                Give(item, recipe.amount);
                AudioSynth.Play("reload", 0.65f);
                GameManager.Instance?.PushToast($"Chế tạo thành công +{recipe.amount}", recipe.id);
                return;
            }
            unlockedAttachments.Add(recipe.id);
            AudioSynth.Play("rare", 0.8f);
            GameManager.Instance?.PushToast("Chế tạo thành công! (lắp ở tab Độ Súng)", recipe.id);
        }
    }
}
