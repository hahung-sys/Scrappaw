using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// A bridge whose middle has fallen into the water. Materials and some noisy hammering close the gap
    /// for this raid. The map is told about the hole, so bullets, grenades and the turtle fall through it as well.
    /// </summary>
    public class BrokenBridge : MapInteractable
    {
        public const float HalfGap = 1.55f;
        private const float MendTime = 4f, ToolTime = 2.4f, NoiseRadius = 14f, KnockEvery = 0.5f;

        public static readonly List<BrokenBridge> All = new List<BrokenBridge>();

        [Serializable]
        public struct Cost
        {
            public string itemId;
            public int count;
        }

        public RaidMapId map = RaidMapId.RungCam;
        [Tooltip("Name of its piece in the layout")] public string piece;
        public Cost[] needs = { new Cost { itemId = "wood", count = 2 } };
        public string questId = "q13_bridge";
        public string bridgeName = "Cầu";
        public string hint;
        public bool alongX;
        public float halfGap = HalfGap;
        [Tooltip("The new planks with their floor")] public GameObject mended;
        public GameObject blocker;
        public bool IsMended { get; private set; }

        private NavMeshObstacle _hole;
        private readonly Dictionary<string, int> _cost = new Dictionary<string, int>();
        private readonly NoisyWork _hammering = new NoisyWork("hammer", NoiseRadius, KnockEvery);

        private void Awake()
        {
            _hole = GetComponent<NavMeshObstacle>();
            ResetForRaid();
        }

        private void OnEnable()
        {
            All.Add(this);
            UpdateGap();
        }

        private void OnDisable()
        {
            All.Remove(this);
            _hammering.Stop();
            RaidMaps.Get(map).SetGap(piece, 0f);
        }

        private void Show(bool whole)
        {
            IsMended = whole;
            _hammering.Stop();
            if (mended != null) mended.SetActive(whole);
            if (_hole != null) _hole.enabled = !whole;
            if (blocker != null) blocker.SetActive(!whole);
            if (isActiveAndEnabled) UpdateGap();
        }

        private void UpdateGap() => RaidMaps.Get(map).SetGap(piece, IsMended ? 0f : halfGap);

        public override void ResetForRaid()
        {
            _cost.Clear();
            foreach (Cost cost in needs ?? Array.Empty<Cost>())
                if (!string.IsNullOrEmpty(cost.itemId) && cost.count > 0)
                    _cost[cost.itemId] = _cost.TryGetValue(cost.itemId, out int count) ? count + cost.count : cost.count;
            Show(false);
        }

        private bool HasMaterials(InventorySystem inventory)
        {
            if (inventory == null) return false;
            foreach (var cost in _cost)
                if (inventory.CountInRaidBags(cost.Key) < cost.Value) return false;
            return true;
        }

        /// <summary>From below the new planks would come down on the cat's head.</summary>
        private bool OnDeck(PlayerController p) => p.FloorY > (map == RaidMapId.RungCam ? 0f : transform.position.y) - 0.5f;

        public override string GetPrompt(PlayerController p)
        {
            if (IsMended) return "";
            if (!OnDeck(p)) return $"{bridgeName} gãy — lên bờ mới sửa được";
            bool ready = HasMaterials(InventorySystem.Instance);
            if (map == RaidMapId.RungCam && bridgeName == "Cầu" && _cost.Count == 1
                && _cost.TryGetValue("wood", out int wood) && wood == 2)
                return ready ? "[Giữ E] Sửa cầu, tốn 2" : "[Khóa] Cầu gãy — cần 2";

            var materials = new List<string>();
            foreach (var cost in _cost)
                materials.Add($"{cost.Value} {ItemCatalog.Get(cost.Key)?.displayName ?? cost.Key}");
            string costText = string.Join(" + ", materials);
            if (ready) return $"[Giữ E] Sửa {bridgeName}, tốn {costText}";
            string where = string.IsNullOrEmpty(hint) ? "" : $" · {hint}";
            return $"[Khóa] {bridgeName} gãy — cần {costText}{where}";
        }

        public override string[] GetPromptIcons(PlayerController p)
        {
            if (!OnDeck(p)) return null;
            var inventory = InventorySystem.Instance;
            bool showAll = map == RaidMapId.RungCam || HasMaterials(inventory);
            var icons = new List<string>();
            foreach (var cost in _cost)
                if (showAll || inventory == null || inventory.CountInRaidBags(cost.Key) < cost.Value) icons.Add(cost.Key);
            return icons.ToArray();
        }

        public override bool CanInteract(PlayerController p) => !IsMended && OnDeck(p) && HasMaterials(InventorySystem.Instance);
        public override float GetHoldDuration(PlayerController p) => CanBreachSteel(p) ? ToolTime : MendTime;

        public override void OnHoldStart(PlayerController p) => _hammering.Begin();
        private void Update() => _hammering.Tick(transform.position);

        public override void Interact(PlayerController p)
        {
            var inventory = InventorySystem.Instance;
            if (!CanInteract(p)) return;
            // Costs are combined and checked before touching either bag.
            foreach (var cost in _cost) inventory.ConsumeFromRaidBags(cost.Key, cost.Value);
            ClearBelow();
            Show(true);
            AudioSynth.PlayAt("hammer", transform.position, 0.9f);
            Fx.Dust(transform.position + Vector3.up * 0.1f, 10, 2.4f, 0.7f, Fx.Faded(Palette.FloorTile, 0.45f));
            GameManager.Instance?.PushToast("Đã sửa xong cầu! Địch cũng đi qua được.");
            if (RaidMaps.Here.id == map && !string.IsNullOrEmpty(questId)) inventory.AddQuestProgress(questId, 1);
        }

        /// <summary>Whoever stands in the water under the gap is moved aside before the planks close it.</summary>
        private void ClearBelow()
        {
            foreach (EnemyAI e in EnemyAI.ActiveEnemies)
                if (e != null) Aside(e.transform);
            var turtle = FindFirstObjectByType<TurtleCompanion>();
            if (turtle != null) Aside(turtle.transform);
        }

        private void Aside(Transform who)
        {
            Vector3 d = who.position - transform.position;
            float across = alongX ? d.z : d.x, along = alongX ? d.x : d.z;
            float halfWidth = 1.8f;
            if (map != RaidMapId.RungCam)
            {
                TerrainPiece deck = Array.Find(RaidMaps.Get(map).pieces, p => p.name == piece);
                if (deck.size.x > 0f) halfWidth = deck.size.x * 0.5f;
            }
            if (d.y > -0.5f || Mathf.Abs(across) > halfWidth + 0.6f || Mathf.Abs(along) > halfGap + 0.6f) return;
            float edge = (halfWidth + 1f) * (across < 0f ? -1f : 1f);
            Vector3 side = alongX ? Vector3.forward : Vector3.right;
            var body = who.GetComponent<CharacterController>();
            if (body != null) body.enabled = false;
            who.position = new Vector3(transform.position.x, who.position.y, transform.position.z) + side * edge;
            if (body != null) body.enabled = true;
        }
    }
}
