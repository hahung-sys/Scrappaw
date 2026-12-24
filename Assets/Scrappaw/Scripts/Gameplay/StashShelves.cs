using UnityEngine;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>Shows the bunker stash on the shelves: one box per stack, shaped by what is inside.</summary>
    public class StashShelves : MonoBehaviour
    {
        public Transform[] slots;
        [Tooltip("Hidden template props: 0 crate, 1 medical, 2 food, 3 gear, 4 valuables, 5 lockbox")]
        public GameObject[] templates;

        private int[] _shown;
        private GameObject[] _props;
        private float _nextCheck;

        public int VisibleCount { get; private set; }

        private void Awake()
        {
            _shown = new int[slots.Length];
            _props = new GameObject[slots.Length];
            for (int i = 0; i < _shown.Length; i++) _shown[i] = -1;
        }

        private void Update()
        {
            if (Time.unscaledTime < _nextCheck || InventorySystem.Instance == null) return;
            _nextCheck = Time.unscaledTime + 0.4f;

            var stash = InventorySystem.Instance.bunkerStash;
            VisibleCount = Mathf.Min(stash.Count, slots.Length);
            for (int i = 0; i < slots.Length; i++)
            {
                int kind = i < stash.Count ? KindOf(stash[i].def) : -1;
                if (kind == _shown[i]) continue;
                _shown[i] = kind;
                if (_props[i] != null) Destroy(_props[i]);
                if (kind < 0) continue;
                _props[i] = Instantiate(templates[kind], slots[i]);
                _props[i].transform.localPosition = Vector3.zero;
                _props[i].transform.localRotation = Quaternion.Euler(0f, (i * 37 % 5 - 2) * 5f, 0f);
                _props[i].SetActive(true);
            }
        }

        private static readonly string[] Food = { "fish_can", "warm_milk", "energy_drink", "mre_pack" };

        public static bool IsFood(string itemId) => System.Array.IndexOf(Food, itemId) >= 0;

        /// <summary>Which template prop stands for an item. Loose loot in the streets uses the same set.</summary>
        public static int KindOf(ItemDef def)
        {
            switch (def.category)
            {
                case ItemCategory.Survival:  return IsFood(def.id) ? 2 : 1;
                case ItemCategory.Equipment: return 3;
                case ItemCategory.Ammo:      return 3;
                case ItemCategory.Valuable:  return 4;
                case ItemCategory.KeyOrQuest: return 5;
                default: return 0;
            }
        }
    }
}
