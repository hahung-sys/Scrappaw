using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// A wooden bridge whose middle has fallen into the stream. Two pieces of wood and some noisy hammering close the gap
    /// for this raid. The map is told about the hole, so bullets, grenades and the turtle fall through it as well.
    /// </summary>
    public class BrokenBridge : MapInteractable
    {
        public const float HalfGap = 1.55f;
        private const int Wood = 2;
        private const float MendTime = 4f, ToolTime = 2.4f, NoiseRadius = 14f, KnockEvery = 0.5f;

        public static readonly List<BrokenBridge> All = new List<BrokenBridge>();

        [Tooltip("Name of its piece in the layout")] public string piece;
        [Tooltip("The new planks with their floor")] public GameObject mended;
        public bool IsMended { get; private set; }

        private NavMeshObstacle _hole;
        private bool _hammering;
        private float _nextKnock, _since;

        private void Awake()
        {
            _hole = GetComponent<NavMeshObstacle>();
            Show(false);
        }

        private void OnEnable() => All.Add(this);

        private void OnDisable()
        {
            All.Remove(this);
            RaidMaps.Get(RaidMapId.RungCam).SetGap(piece, 0f);
        }

        private void Show(bool whole)
        {
            IsMended = whole;
            _hammering = false;
            if (mended != null) mended.SetActive(whole);
            if (_hole != null) _hole.enabled = !whole;
            RaidMaps.Get(RaidMapId.RungCam).SetGap(piece, whole ? 0f : HalfGap);
        }

        public override void ResetForRaid() => Show(false);

        private static bool HasWood => InventorySystem.Instance != null && InventorySystem.Instance.CountInRaidBags("wood") >= Wood;
        /// <summary>From below the new planks would come down on the cat's head.</summary>
        private static bool OnDeck(PlayerController p) => p.FloorY > -0.5f;

        public override string GetPrompt(PlayerController p)
        {
            if (IsMended) return "";
            if (!OnDeck(p)) return "Cầu gãy — lên bờ mới sửa được";
            return HasWood ? $"[Giữ E] Sửa cầu, tốn {Wood}" : $"[Khóa] Cầu gãy — cần {Wood}";
        }

        public override string[] GetPromptIcons(PlayerController p) => OnDeck(p) ? new[] { "wood" } : null;
        public override bool CanInteract(PlayerController p) => !IsMended && HasWood && OnDeck(p);
        public override float GetHoldDuration(PlayerController p) => CanBreachSteel(p) ? ToolTime : MendTime;

        public override void OnHoldStart(PlayerController p)
        {
            _hammering = true;
            _nextKnock = 0f;
            _since = Time.time;
        }

        private void Update()
        {
            if (!_hammering) return;
            var p = PlayerController.Instance;
            if (p == null || (Time.time > _since + 0.15f && p.interactHoldProgress <= 0f)) { _hammering = false; return; }
            _nextKnock -= Time.deltaTime;
            if (_nextKnock > 0f) return;
            _nextKnock = KnockEvery;
            AudioSynth.PlayAt("hammer", transform.position, 0.7f, 0.1f);
            NoiseSystem.Emit(transform.position, NoiseRadius, p.gameObject, true, soft: true);
        }

        public override void Interact(PlayerController p)
        {
            if (!CanInteract(p) || !InventorySystem.Instance.ConsumeFromRaidBags("wood", Wood)) return;
            ClearBelow();
            Show(true);
            AudioSynth.PlayAt("hammer", transform.position, 0.9f);
            Fx.Dust(transform.position + Vector3.up * 0.1f, 10, 2.4f, 0.7f, Fx.Faded(Palette.FloorTile, 0.45f));
            GameManager.Instance?.PushToast("Đã sửa xong cầu! Địch cũng đi qua được.");
            InventorySystem.Instance.AddQuestProgress("q13_bridge", 1);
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
            if (d.y > -0.5f || Mathf.Abs(d.x) > 2.4f || Mathf.Abs(d.z) > HalfGap + 0.6f) return;
            var body = who.GetComponent<CharacterController>();
            if (body != null) body.enabled = false;
            who.position = new Vector3(transform.position.x + (d.x < 0f ? -2.8f : 2.8f), who.position.y, transform.position.z);
            if (body != null) body.enabled = true;
        }
    }
}
