using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    public class LootCrate : MonoBehaviour
    {
        public string crateName = "Thùng gỗ tiếp tế";
        public string lootPool = "general";
        public string guaranteedItemId;
        public int lootCount = 2;
        public bool isLocked;
        public string requiredKeyId;
        public string questIdOnOpen;
        public bool IsEmpty { get; private set; }

        /// <summary>Items still inside after a partial loot (backpack was full).</summary>
        public int RemainingCount => _contents != null ? _contents.Count : 0;
        /// <summary>A crate only has to be unlocked once per raid.</summary>
        public bool NeedsUnlock => isLocked && _contents == null;

        private Vector3 _initialScale;
        private List<ItemDef> _contents; // null = not opened yet this raid

        private void Awake() => _initialScale = transform.localScale;

        public void ResetCrate()
        {
            IsEmpty = false;
            _contents = null;
            transform.localScale = _initialScale;
        }

        public void OpenCrate(PlayerController player)
        {
            var inv = InventorySystem.Instance;
            if (IsEmpty || inv == null) return;

            if (_contents == null)
            {
                bool hasCrowbar = player.equippedMelee != null && player.equippedMelee.isCrowbarUtility;
                if (isLocked && !hasCrowbar && !inv.HasKeyFor(requiredKeyId))
                {
                    GameManager.Instance?.PushToast("Cần Xà Beng / Rìu Cứu Hỏa hoặc Chìa khóa / Thẻ từ đã đăng ký!");
                    return;
                }

                RollContents();
                AudioSynth.Play(hasCrowbar ? "clang" : "loot", 0.55f);
                NoiseSystem.Emit(transform.position, hasCrowbar ? 5.5f : 11f, player.gameObject, false);
                transform.localScale = new Vector3(_initialScale.x, _initialScale.y * 0.45f, _initialScale.z);
                if (!string.IsNullOrEmpty(questIdOnOpen)) inv.AddQuestProgress(questIdOnOpen, 1);
            }

            TakeContents(inv);
        }

        private void RollContents()
        {
            _contents = new List<ItemDef>();
            ItemDef guaranteed = !string.IsNullOrEmpty(guaranteedItemId) ? ItemCatalog.Get(guaranteedItemId) : null;
            if (guaranteed != null) _contents.Add(guaranteed);
            for (int i = 0; i < lootCount; i++)
            {
                ItemDef item = ItemCatalog.RollRandomLoot(lootPool);
                if (item != null) _contents.Add(item);
            }
        }

        private void TakeContents(InventorySystem inv)
        {
            bool gotRare = false;
            int taken = 0;
            for (int i = 0; i < _contents.Count;)
            {
                ItemDef item = _contents[i];
                if (!inv.TryAddItem(item, 1)) { i++; continue; }

                _contents.RemoveAt(i);
                string label = $"{(inv.IsQuestWantedItem(item) ? "★ " : "+ ")}{item.displayName}";
                GameManager.Instance?.PushToast(label);
                if (taken == 0) FloatingCombatText.Spawn(transform.position, label, item.RarityColor(), 0.95f);
                if (item.rarity >= ItemRarity.Rare) gotRare = true;
                taken++;
            }

            if (gotRare) AudioSynth.Play("rare", 0.7f);
            IsEmpty = _contents.Count == 0;
            if (!IsEmpty)
                GameManager.Instance?.PushToast($"Ba lô đầy! Còn {_contents.Count} món trong {crateName} — nhấn Tab dọn chỗ rồi quay lại lấy.");
        }
    }
}
