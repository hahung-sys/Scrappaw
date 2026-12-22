using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Visible loose world item lying directly on tables, market stalls, shelves, or car hoods.
    /// </summary>
    public class GroundPickup : MonoBehaviour
    {
        public string itemId = "energy_drink";
        public string lootPoolFallback = "general";
        [Range(0f, 1f)] public float spawnChance = 0.75f;   // chance the spot has an item on later raids
        [Range(0f, 1f)] public float rerollChance = 0.55f;  // chance to roll the zone pool instead of the authored item
        [Tooltip("Hidden template props, same order as StashShelves.templates")]
        public GameObject[] models;
        public Renderer glow;
        public bool IsPickedUp { get; private set; }

        private ItemDef _cachedItem;
        private Transform _visual;
        private float _bobOffset;
        private string _rolledId;
        private GameObject _model;
        private int _modelKind = -1;
        private static MaterialPropertyBlock _tint;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        public ItemDef Item => _cachedItem;

        private void Start()
        {
            _bobOffset = Random.Range(0f, 10f);
            RefreshItem();
        }

        /// <summary>Called on every redeploy. randomize=false restores the authored item (first raid).</summary>
        public void ResetPickup(bool randomize = true)
        {
            _rolledId = null;
            if (randomize)
            {
                if (Random.value > spawnChance)
                {
                    IsPickedUp = true;
                    gameObject.SetActive(false);
                    return;
                }
                if (Random.value < rerollChance)
                {
                    ItemDef rolled = ItemCatalog.RollRandomLoot(lootPoolFallback);
                    if (rolled != null) _rolledId = rolled.id;
                }
            }
            IsPickedUp = false;
            gameObject.SetActive(true);
            RefreshItem();
        }

        private void RefreshItem()
        {
            string id = !string.IsNullOrEmpty(_rolledId) ? _rolledId : itemId;
            _cachedItem = !string.IsNullOrEmpty(id) ? ItemCatalog.Get(id) : null;
            if (_cachedItem == null)
                _cachedItem = ItemCatalog.RollRandomLoot(lootPoolFallback);

            if (_visual == null && transform.childCount > 0)
                _visual = transform.GetChild(0);

            if (_visual != null && _cachedItem != null && models != null && models.Length > 0)
            {
                ShowModel(StashShelves.KindOf(_cachedItem));
                if (glow == null) return;
                if (_tint == null) _tint = new MaterialPropertyBlock();
                _tint.SetColor(BaseColor, _cachedItem.RarityColor() * 0.9f);
                glow.SetPropertyBlock(_tint);
            }
            else if (_visual != null && _cachedItem != null)
            {
                var r = _visual.GetComponent<Renderer>();
                if (r != null)
                    r.sharedMaterial = Palette.MakeToyMaterial(_cachedItem.RarityColor(), 0.42f, 0.15f, _cachedItem.RarityColor() * 0.45f);
            }
        }

        private void ShowModel(int kind)
        {
            if (kind == _modelKind) return;
            _modelKind = kind;
            if (_model != null) Destroy(_model);
            _model = Instantiate(models[kind], _visual);
            _model.transform.localPosition = Vector3.zero;
            _model.transform.localRotation = Quaternion.identity;
            _model.SetActive(true);
        }

        private void Update()
        {
            if (IsPickedUp || _visual == null) return;
            _visual.Rotate(Vector3.up, 42f * Time.deltaTime, Space.World);
            float y = Mathf.Sin((Time.time + _bobOffset) * 2.8f) * 0.06f;
            _visual.localPosition = new Vector3(0f, 0.12f + y, 0f);
        }

        public void PickUp()
        {
            if (IsPickedUp || _cachedItem == null || InventorySystem.Instance == null) return;
            if (InventorySystem.Instance.TryAddItem(_cachedItem, _cachedItem.bundle))
            {
                IsPickedUp = true;
                bool questStar = InventorySystem.Instance.IsQuestWantedItem(_cachedItem);
                AudioSynth.Play(_cachedItem.rarity >= ItemRarity.Rare ? "rare" : "loot", 0.65f);
                FloatingCombatText.Spawn(transform.position, questStar ? "★" : $"+{_cachedItem.bundle}", _cachedItem.RarityColor(), 1.0f, _cachedItem.id);
                gameObject.SetActive(false);
            }
            else
            {
                GameManager.Instance?.PushToast("Ba lô đầy! Mở [B] để dọn chỗ.");
            }
        }
    }
}
