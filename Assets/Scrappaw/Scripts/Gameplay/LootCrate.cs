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

        private Vector3 _initialScale;

        private void Awake() => _initialScale = transform.localScale;

        public void ResetCrate()
        {
            if (!IsEmpty) return;
            IsEmpty = false;
            transform.localScale = _initialScale;
        }

        public void OpenCrate(PlayerController player)
        {
            if (IsEmpty) return;

            bool hasCrowbar = player.equippedMelee != null && player.equippedMelee.isCrowbarUtility;
            bool hasRegisteredKey = !string.IsNullOrEmpty(requiredKeyId) && InventorySystem.Instance != null && InventorySystem.Instance.HasKeyFor(requiredKeyId);

            if (isLocked && !hasCrowbar && !hasRegisteredKey)
            {
                GameManager.Instance?.PushToast("Cần Xà Beng / Rìu Cứu Hỏa hoặc Chìa khóa / Thẻ từ đã đăng ký!");
                return;
            }

            IsEmpty = true;
            AudioSynth.Play(hasCrowbar ? "clang" : "loot", 0.55f);
            NoiseSystem.Emit(transform.position, hasCrowbar ? 5.5f : 11f, player.gameObject, false);
            if (!string.IsNullOrEmpty(questIdOnOpen)) InventorySystem.Instance?.AddQuestProgress(questIdOnOpen, 1);

            bool gotRare = false;
            if (!string.IsNullOrEmpty(guaranteedItemId))
            {
                ItemDef g = ItemCatalog.Get(guaranteedItemId);
                if (g != null && InventorySystem.Instance.TryAddItem(g, 1))
                {
                    GameManager.Instance?.PushToast($"+ {g.displayName}!");
                    FloatingCombatText.Spawn(transform.position, $"+{g.displayName}", g.RarityColor(), 1.0f);
                    if (g.rarity >= ItemRarity.Rare) gotRare = true;
                }
            }

            for (int i = 0; i < lootCount; i++)
            {
                ItemDef item = ItemCatalog.RollRandomLoot(lootPool);
                if (item != null && InventorySystem.Instance != null)
                {
                    if (InventorySystem.Instance.TryAddItem(item, 1))
                    {
                        bool questStar = InventorySystem.Instance.IsQuestWantedItem(item);
                        GameManager.Instance?.PushToast($"{(questStar ? "★ " : "+ ")}{item.displayName}");
                        if (i == 0) FloatingCombatText.Spawn(transform.position, $"{(questStar ? "★ " : "+")}{item.displayName}", item.RarityColor(), 0.9f);
                        if (item.rarity >= ItemRarity.Rare) gotRare = true;
                    }
                    else
                    {
                        GameManager.Instance?.PushToast("Ba lô đầy! Nhấn Tab để xếp hoặc bỏ vào Rùa Mai Két.");
                    }
                }
            }

            if (gotRare) AudioSynth.Play("rare", 0.7f);
            transform.localScale = new Vector3(_initialScale.x, _initialScale.y * 0.45f, _initialScale.z);
        }
    }

    /// <summary>
    /// Visible loose world item lying directly on tables, market stalls, shelves, or car hoods.
    /// </summary>
    public class GroundPickup : MonoBehaviour
    {
        public string itemId = "energy_drink";
        public string lootPoolFallback = "general";
        [Range(0f, 1f)] public float spawnChance = 0.75f;   // chance the spot has an item on later raids
        [Range(0f, 1f)] public float rerollChance = 0.55f;  // chance to roll the zone pool instead of the authored item
        public bool IsPickedUp { get; private set; }

        private ItemDef _cachedItem;
        private Transform _visual;
        private float _bobOffset;
        private string _rolledId;

        public string DisplayName => _cachedItem != null ? _cachedItem.displayName : "Vật phẩm";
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

            if (_visual != null && _cachedItem != null)
            {
                var r = _visual.GetComponent<Renderer>();
                if (r != null)
                    r.sharedMaterial = Palette.MakeToyMaterial(_cachedItem.RarityColor(), 0.42f, 0.15f, _cachedItem.RarityColor() * 0.45f);
            }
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
            if (InventorySystem.Instance.TryAddItem(_cachedItem, 1))
            {
                IsPickedUp = true;
                bool questStar = InventorySystem.Instance.IsQuestWantedItem(_cachedItem);
                AudioSynth.Play(_cachedItem.rarity >= ItemRarity.Rare ? "rare" : "loot", 0.65f);
                FloatingCombatText.Spawn(transform.position, $"{(questStar ? "★ " : "+")}{_cachedItem.displayName}", _cachedItem.RarityColor(), 0.9f);
                GameManager.Instance?.PushToast($"Nhặt: {(questStar ? "★ " : "")}{_cachedItem.displayName}");
                gameObject.SetActive(false);
            }
            else
            {
                GameManager.Instance?.PushToast("Ba lô đầy! Nhấn Tab để dọn chỗ.");
            }
        }
    }

    public class ExtractZone : MonoBehaviour
    {
        public static readonly List<ExtractZone> All = new List<ExtractZone>();

        public string extractId = "E1";
        public string zoneName = "E1: Cổng Chính Phía Bắc";
        public float extractTime = 10f;
        public bool requiresCrowbar;
        public bool requiresPower;
        public bool alwaysOpen;
        public bool isOpenThisRaid = true;
        public bool isPowered;
        public float currentTimer;
        public bool isPlayerInside;

        private Material _discMat;
        private Light _beacon;
        private Renderer _beaconPole;
        private Material _poleMat;

        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        private void Awake()
        {
            var r = GetComponent<Renderer>();
            if (r != null)
            {
                _discMat = new Material(r.sharedMaterial);
                r.sharedMaterial = _discMat;
            }
            _beacon = GetComponentInChildren<Light>();
            var pole = transform.parent != null ? transform.parent.Find(name + "_Beacon") : null;
            if (pole != null)
            {
                _beaconPole = pole.GetComponent<Renderer>();
                if (_beacon == null) _beacon = pole.GetComponentInChildren<Light>();
                if (_beaconPole != null)
                {
                    _poleMat = new Material(_beaconPole.sharedMaterial);
                    _beaconPole.sharedMaterial = _poleMat;
                }
            }
            RefreshVisual();
        }

        public bool IsUsable => isOpenThisRaid && (!requiresPower || isPowered);

        public Color StatusColor
        {
            get
            {
                if (!isOpenThisRaid) return Palette.DangerCoral;
                if (requiresPower && !isPowered) return Palette.ArmorBlue;
                if (requiresCrowbar) return Palette.LanternAmber;
                return Palette.ExtractGreen;
            }
        }

        public string StatusText
        {
            get
            {
                if (!isOpenThisRaid) return "ĐÓNG lượt này";
                if (requiresPower && !isPowered) return "Cần điện (Máy Phát)";
                if (requiresCrowbar) return "Mở • cần Xà Beng/Rìu";
                return "MỞ";
            }
        }

        public void ApplyRaidState(bool open)
        {
            isOpenThisRaid = open || alwaysOpen;
            isPowered = false;
            currentTimer = 0f;
            isPlayerInside = false;
            RefreshVisual();
        }

        public void SetPowered(bool powered)
        {
            isPowered = powered;
            RefreshVisual();
        }

        private void RefreshVisual()
        {
            Color c = StatusColor;
            float glow = IsUsable ? 1.4f : 0.35f;
            SetMatColor(_discMat, c, glow);
            SetMatColor(_poleMat, c, glow * 1.3f);
            if (_beacon != null)
            {
                _beacon.color = c;
                _beacon.intensity = IsUsable ? 14f : 3f;
            }
        }

        private static void SetMatColor(Material m, Color c, float glow)
        {
            if (m == null) return;
            m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * glow); }
        }

        private void OnTriggerStay(Collider other)
        {
            var p = other.GetComponentInParent<PlayerController>();
            if (p == null || !p.IsAlive || GameManager.Instance == null || GameManager.Instance.InBunker) return;
            if (GameManager.Instance.phase != GamePhase.Playing) return;

            if (!isOpenThisRaid)
            {
                isPlayerInside = false;
                GameManager.Instance.PushToast($"{extractId} bị chặn trong lượt này! Mở Bản đồ [M] để xem điểm rút lui khác.");
                return;
            }

            if (requiresPower && !isPowered)
            {
                isPlayerInside = false;
                GameManager.Instance.PushToast("Cổng điện chưa có nguồn — khởi động Máy Phát ở Trạm Biến Áp (Phố Điện Tử)!");
                return;
            }

            if (requiresCrowbar && (p.equippedMelee == null || !p.equippedMelee.isCrowbarUtility))
            {
                isPlayerInside = false;
                GameManager.Instance.PushToast("Cần trang bị Xà Beng / Rìu Cứu Hỏa để cạy Hầm Cống!");
                return;
            }

            isPlayerInside = true;
            currentTimer += Time.deltaTime;
            GameManager.Instance.SetExtractStatus(zoneName, Mathf.Max(0f, extractTime - currentTimer));

            if (currentTimer >= extractTime)
            {
                currentTimer = 0f;
                isPlayerInside = false;
                AudioSynth.Play("extract", 0.85f);
                GameManager.Instance.OnPlayerExtracted(this);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<PlayerController>() != null)
            {
                isPlayerInside = false;
                currentTimer = 0f;
                GameManager.Instance?.ClearExtractStatus();
            }
        }
    }

    public class BunkerStation : MonoBehaviour
    {
        public string stationLabel = "Bàn Chế Tạo & Kho Đồ";
        public int targetTabIndex;
    }
}
