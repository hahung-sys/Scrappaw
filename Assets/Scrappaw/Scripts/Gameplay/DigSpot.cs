using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Ground that somebody has dug up before. With a crowbar or axe in the paws it can be opened once per raid: slow, and
    /// everybody near hears it. There is always some money in it, sometimes more.
    /// </summary>
    public class DigSpot : MapInteractable
    {
        private const float DigTime = 6.5f, NoiseRadius = 15f, FoundFrom = 5.5f;
        private const int CashLow = 40, CashHigh = 120;

        [Tooltip("Its id in the layout")] public string placeId;
        public GameObject untouched, dug;

        public bool IsDug { get; private set; }
        public bool IsFound => FoundPlaces.Has(placeId);

        private readonly NoisyWork _work = new NoisyWork("hammer", NoiseRadius, 0.75f);
        private readonly List<ItemDef> _left = new List<ItemDef>(); // did not fit into the bag

        private void Awake() => Show(false);

        public override void ResetForRaid()
        {
            _left.Clear();
            Show(false);
        }

        private void Show(bool open)
        {
            IsDug = open;
            _work.Stop();
            if (untouched != null) untouched.SetActive(!open);
            if (dug != null) dug.SetActive(open);
        }

        private void Update()
        {
            FoundPlaces.Notice(transform, placeId, FoundFrom, "chỗ đất đào được", !IsDug);
            if (_work.Tick(transform.position)) Fx.Dust(transform.position + Vector3.up * 0.1f, 5, 2.2f, 0.5f, Fx.Faded(Palette.WallTrim, 0.55f));
        }

        private static readonly string[] Tools = { "melee_crowbar", "melee_axe" };
        private static bool CanDig(PlayerController p) => p.equippedMelee != null && p.equippedMelee.isCrowbarUtility;

        public override string GetPrompt(PlayerController p)
        {
            if (IsDug) return _left.Count > 0 ? "[E] Lấy nốt đồ dưới hố" : "";
            return CanDig(p) ? "[Giữ E] Đào chỗ đất tơi (ỒN!)" : "[Khóa] Đất mới lấp, cần cầm";
        }

        public override string[] GetPromptIcons(PlayerController p)
        {
            if (IsDug) return _left.Count > 0 ? new[] { _left[0].id } : null;
            return CanDig(p) ? new[] { p.equippedMelee.id } : Tools;
        }

        public override bool CanInteract(PlayerController p) => IsDug ? _left.Count > 0 : CanDig(p);
        public override float GetHoldDuration(PlayerController p) => IsDug ? 0f : DigTime;
        public override void OnHoldStart(PlayerController p) => _work.Begin();

        public override void Interact(PlayerController p)
        {
            var inv = InventorySystem.Instance;
            if (inv == null || !CanInteract(p)) return;
            if (!IsDug)
            {
                Show(true);
                FoundPlaces.Add(placeId);
                Fx.Dust(transform.position + Vector3.up * 0.2f, 12, 3f, 0.8f, Fx.Faded(Palette.WallTrim, 0.6f));
                int cash = Random.Range(CashLow / 5, CashHigh / 5 + 1) * 5;
                inv.cash += cash;
                FloatingCombatText.Spawn(transform.position + Vector3.up * 0.4f, $"+{cash}", Palette.UiAccent, 1.4f, "ui_cash");
                Roll(inv);
                inv.AddQuestProgress("q18_dig", 1);
            }
            Take(inv);
        }

        private void Roll(InventorySystem inv)
        {
            float r = Random.value;
            ItemDef key = r < DigLoot.Key ? DigLoot.MissingKey(inv) : null;
            if (key != null) _left.Add(key);
            else if (r < DigLoot.Drive) _left.Add(ItemCatalog.Get("ssd_drive"));
            else if (r < DigLoot.Feather) _left.Add(ItemCatalog.Get(CharmCatalog.FeatherId));
            else _left.Add(ItemCatalog.RollRandomLoot("buried"));
        }

        private void Take(InventorySystem inv)
        {
            for (int i = 0; i < _left.Count;)
            {
                ItemDef item = _left[i];
                if (!inv.TryAddItem(item, item.bundle)) { i++; continue; }
                _left.RemoveAt(i);
                FloatingCombatText.Spawn(transform.position + Vector3.right * 1.2f, "+1", item.RarityColor(), 1.4f, item.id);
                AudioSynth.Play(item.rarity >= ItemRarity.Rare ? "rare" : "loot", 0.6f);
            }
            if (_left.Count > 0) GameManager.Instance?.PushToast("Ba lô đầy! Đồ vẫn nằm dưới hố, mở [B] dọn chỗ rồi quay lại lấy.");
        }
    }

    /// <summary>Chances of a buried find, each counted from the one before.</summary>
    public static class DigLoot
    {
        public const float Key = 0.10f, Drive = 0.25f, Feather = 0.50f;
        private static readonly string[] Doors = { "motel_204", "station_store", "tech_room", "backroom_vip" }, ForestDoors = { LockedDoor.MedRoom }, TownDoors = { LockedDoor.RedCross };

        /// <summary>A key of this map that is neither in the bag nor noted down at home.</summary>
        public static ItemDef MissingKey(InventorySystem inv)
        {
            var missing = new List<ItemDef>();
            foreach (string door in RaidMaps.Here.id == RaidMapId.RungCam ? ForestDoors : RaidMaps.Here.id == RaidMapId.BenSat ? TownDoors : Doors)
                if (!inv.HasKeyFor(door)) missing.Add(ItemCatalog.KeyFor(door));
            return missing.Count > 0 ? missing[Random.Range(0, missing.Count)] : null;
        }
    }
}
