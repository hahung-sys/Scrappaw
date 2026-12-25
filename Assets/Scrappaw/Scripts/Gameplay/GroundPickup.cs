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
        private int _dropped;  // how many lie here because the player left them, 0 for what the map put out
        private int _finds;    // how many of those were found on this raid
        private static MaterialPropertyBlock _tint;
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        public ItemDef Item => _cachedItem;
        public int Count => _dropped > 0 ? _dropped : _cachedItem != null ? _cachedItem.bundle : 1;
        /// <summary>Left here a moment ago: the cat has not walked away yet and wants something else.</summary>
        public bool JustDropped { get; private set; }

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

        /// <summary>Puts things at the player's feet, on top of the same things left there before. They are gone on the next raid.</summary>
        public static bool Drop(ItemDef item, int count, int finds, Vector3 feet)
        {
            GroundPickup sample = null;
            int near = 0;
            foreach (var other in FindObjectsByType<GroundPickup>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (other._dropped <= 0)
                {
                    if (sample == null && other.glow != null && other.transform.childCount > 0) sample = other;
                    continue;
                }
                if (other.IsPickedUp || (other.transform.position - feet).sqrMagnitude > 1.2f) continue;
                near++;
                if (other._cachedItem != item || SealedRoom.Bars(other.transform.position, feet)) continue;
                other._dropped += count;
                other._finds += finds;
                other.JustDropped = true;
                return true;
            }
            if (sample == null) return false;

            // On the camera's side of the cat, where it can be seen; under the cat when something is in the way
            float turn = near * 137.5f * Mathf.Deg2Rad, away = near == 0 ? 0f : 0.34f;
            var spot = new Vector3(feet.x + Mathf.Cos(turn) * away, feet.y, feet.z - 0.62f + Mathf.Sin(turn) * away);
            Vector3 chest = feet + Vector3.up * 0.5f, over = spot + Vector3.up * 0.5f;
            if (Physics.Linecast(chest, over + (over - chest).normalized * 0.25f, ~0, QueryTriggerInteraction.Ignore)) spot = feet;
            RaidMapDef map = RaidMaps.Here;
            spot.y = map.GroundBelow(spot) + (map.Wades(feet) ? 0.4f : 0.1f);
            GroundPickup made = Instantiate(sample, spot, Quaternion.identity);
            made.name = "Dropped_" + item.id;
            made.gameObject.AddComponent<RaidSpawned>();
            made.itemId = item.id;
            made._dropped = count;
            made._finds = finds;
            made.JustDropped = true;
            made.gameObject.SetActive(true);
            foreach (Transform old in made.transform.GetChild(0)) Destroy(old.gameObject); // what the sample was showing
            made.RefreshItem();
            return true;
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
            if (JustDropped && PlayerController.Instance != null
                && (PlayerController.Instance.transform.position - transform.position).sqrMagnitude > 9f) JustDropped = false;
        }

        public void PickUp()
        {
            if (IsPickedUp || _cachedItem == null || InventorySystem.Instance == null) return;
            if (_dropped > 0) { TakeBack(); return; }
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

        private void TakeBack()
        {
            int taken = InventorySystem.Instance.TakeBack(_cachedItem, _dropped, _finds);
            if (taken > 0)
            {
                AudioSynth.Play("loot", 0.65f);
                FloatingCombatText.Spawn(transform.position, $"+{taken}", _cachedItem.RarityColor(), 1.0f, _cachedItem.id);
                _dropped -= taken;
                _finds = Mathf.Max(0, _finds - taken);
            }
            if (_dropped > 0)
            {
                GameManager.Instance?.PushToast("Ba lô đầy! Mở [B] để dọn chỗ.");
                return;
            }
            IsPickedUp = true;
            Destroy(gameObject);
        }
    }
}
