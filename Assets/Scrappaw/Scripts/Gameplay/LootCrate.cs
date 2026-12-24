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
        [System.NonSerialized] public string ammoId;      // rounds of whoever dropped it
        [System.NonSerialized] public string partOfGun;   // one missing part of this gun is inside
        [System.NonSerialized] public float ammoChance = -1f; // below zero: by loot pool
        [System.NonSerialized] public int feathers = -1;      // for the altar; below zero: one with some luck
        public string guaranteedItemId;
        public int lootCount = 2;
        public bool isLocked;
        [Tooltip("The chest of a strong room: with some luck the collector's figure is in it as well")]
        public bool vaultChest;
        public string requiredKeyId;
        public string questIdOnOpen;
        public bool IsEmpty { get; private set; }

        /// <summary>Items still inside after a partial loot (backpack was full).</summary>
        public int RemainingCount => _contents != null ? _contents.Count : 0;
        /// <summary>A crate only has to be unlocked once per raid.</summary>
        public bool NeedsUnlock => isLocked && _contents == null;

        /// <summary>Key-locked safes only give in to their key or the fire axe; plain locks also to a crowbar.</summary>
        public bool CanUnlock(PlayerController p) => InventorySystem.Instance != null && InventorySystem.Instance.HasKeyFor(requiredKeyId) || CanForce(p);

        private bool CanForce(PlayerController p)
            => p.equippedMelee != null && (string.IsNullOrEmpty(requiredKeyId) ? p.equippedMelee.isCrowbarUtility : p.equippedMelee.breachesSteel);

        /// <summary>Ids of the items that open this crate, for the prompt.</summary>
        public string[] UnlockItemIds()
        {
            if (string.IsNullOrEmpty(requiredKeyId)) return new[] { "melee_crowbar", "melee_axe" };
            ItemDef key = ItemCatalog.KeyFor(requiredKeyId);
            return key != null ? new[] { key.id, "melee_axe" } : new[] { "melee_axe" };
        }

        private Vector3 _initialScale;
        private List<ItemDef> _contents; // null = not opened yet this raid
        private Transform _lid;          // hinged lid of the street models; airdrops and enemy bags have none
        private float _lidAngle;
        private const float LidOpenAngle = 82f;

        private void Awake()
        {
            _initialScale = transform.localScale;
            _lid = transform.Find("Model/Lid");
        }

        private void Update()
        {
            if (_lid == null) return;
            float target = _contents != null ? LidOpenAngle : 0f;
            if (Mathf.Approximately(_lidAngle, target)) return;
            _lidAngle = Mathf.MoveTowards(_lidAngle, target, 260f * Time.deltaTime);
            _lid.localRotation = Quaternion.Euler(_lidAngle, 0f, 0f);
        }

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
                bool hasCrowbar = CanForce(player);
                if (isLocked && !CanUnlock(player))
                {
                    GameManager.Instance?.PushToast("Đang khóa! Cần một trong các món:", UnlockItemIds());
                    return;
                }

                RollContents();
                if (hasCrowbar) AudioSynth.PlayAt("clang", transform.position, 0.55f);
                else AudioSynth.Play("loot", 0.55f);
                bool smashed = isLocked && !string.IsNullOrEmpty(requiredKeyId) && !inv.HasKeyFor(requiredKeyId);
                NoiseSystem.Emit(transform.position, smashed ? 16f : hasCrowbar ? 5.5f : 11f, player.gameObject, false, soft: !smashed);
                if (_lid == null) transform.localScale = new Vector3(_initialScale.x, _initialScale.y * 0.45f, _initialScale.z);
                if (!string.IsNullOrEmpty(questIdOnOpen)) inv.AddQuestProgress(questIdOnOpen, 1);
            }

            TakeContents(inv);
        }

        private void RollContents()
        {
            _contents = new List<ItemDef>();
            ItemDef guaranteed = !string.IsNullOrEmpty(guaranteedItemId) ? ItemCatalog.Get(guaranteedItemId) : null;
            ItemDef part = InventorySystem.Instance.gunUnlocks.PartIn(this);
            if (part != null) _contents.Add(part); // first, so that a full bag leaves something else behind
            if (guaranteed != null) _contents.Add(guaranteed);
            float luck = GameManager.Instance != null ? GameManager.Instance.Mood.secondRoll : 0f;
            for (int i = 0; i < lootCount; i++)
            {
                ItemDef item = ItemCatalog.RollRandomLoot(lootPool, luck);
                if (item != null) _contents.Add(item);
            }
            if (vaultChest && Random.value < TrophyCatalog.FigureChance) _contents.Add(ItemCatalog.Get(TrophyCatalog.FigureId));
            if (Random.value < (ammoChance >= 0f ? ammoChance : ItemCatalog.AmmoChance(lootPool))) _contents.Add(RollAmmo());
            int extra = feathers >= 0 ? feathers : Random.value < CharmCatalog.CrateChance ? 1 : 0;
            for (int i = 0; i < extra; i++) _contents.Add(ItemCatalog.Get(CharmCatalog.FeatherId));
        }

        /// <summary>Mostly rounds for a gun the player carries, so that a find is usually of use.</summary>
        private ItemDef RollAmmo()
        {
            if (!string.IsNullOrEmpty(ammoId)) return ItemCatalog.Get(ammoId);
            var p = PlayerController.Instance;
            GunDef gun = p == null || Random.value > 0.75f ? null : Random.value < 0.65f ? p.primaryGun : p.secondaryGun;
            return ItemCatalog.RollAmmo(lootPool, gun);
        }

        private void TakeContents(InventorySystem inv)
        {
            bool gotRare = false;
            int taken = 0;
            for (int i = 0; i < _contents.Count;)
            {
                ItemDef item = _contents[i];
                if (!inv.TryAddItem(item, item.bundle)) { i++; continue; }

                _contents.RemoveAt(i);
                FloatingCombatText.Spawn(transform.position + Vector3.right * (taken * 1.5f), inv.IsQuestWantedItem(item) ? "★" : $"+{item.bundle}", item.RarityColor(), 1.1f, item.id);
                if (item.rarity >= ItemRarity.Rare) gotRare = true;
                taken++;
            }

            if (gotRare) AudioSynth.Play("rare", 0.7f);
            IsEmpty = _contents.Count == 0;
            if (!IsEmpty)
                GameManager.Instance?.PushToast($"Ba lô đầy! Còn {_contents.Count} món trong {crateName} — mở [B] dọn chỗ rồi quay lại lấy.");
        }
    }
}
