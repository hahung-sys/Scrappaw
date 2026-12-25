using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Bear trap: holds the cat that runs into it for a moment and rings through the forest. From a step away it can be
    /// taken apart. Enemies know where they put them.
    /// </summary>
    public class ForestTrap : MapInteractable
    {
        private const float Reach = 0.62f, CarefulReach = 0.36f, HoldSeconds = 1.2f, Damage = 12f, NoiseRadius = 12f;

        public GameObject open, shut, glint;
        public bool IsArmed { get; private set; } = true;
        private bool _taken;

        private void Awake() => Show(true, false);
        public override void ResetForRaid() => Show(true, false);

        private void Show(bool armed, bool taken)
        {
            IsArmed = armed;
            _taken = taken;
            if (open != null) open.SetActive(armed);
            if (shut != null) shut.SetActive(!armed && !taken);
            if (glint != null) glint.SetActive(armed);
        }

        private void Update()
        {
            var p = PlayerController.Instance;
            if (!IsArmed || p == null || !p.IsAlive || p.IsDodging) return;
            Vector3 d = p.transform.position - transform.position;
            float reach = p.isCrouching ? CarefulReach : Reach;
            if (Mathf.Abs(p.FloorY - transform.position.y) > 0.3f || d.x * d.x + d.z * d.z > reach * reach) return;
            Show(false, false);
            p.Hold(HoldSeconds);
            p.TakeDamage(Damage, 5, transform.position, Vector3.zero, 0f, null);
            AudioSynth.PlayAt("trap", transform.position, 0.9f);
            NoiseSystem.Emit(transform.position, NoiseRadius, p.gameObject);
            TopDownCameraRig.Shake(0.16f, 0.14f);
            FloatingCombatText.Spawn(p.transform.position, "KẸP CHÂN!", Palette.DangerCoral, 1f);
        }

        public override string GetPrompt(PlayerController p) => IsArmed ? "[Giữ E] Gỡ bẫy kẹp" : "";
        public override bool CanInteract(PlayerController p) => IsArmed;
        public override float GetHoldDuration(PlayerController p) => 2f;
        public override void OnHoldStart(PlayerController p) => AudioSynth.PlayAt("reload", transform.position, 0.4f, 0.2f);

        public override void Interact(PlayerController p)
        {
            if (!IsArmed || _taken) return;
            ItemDef item = ItemCatalog.Get(LaidTrap.ItemId);
            var inv = InventorySystem.Instance;
            if (inv == null || !inv.TryAddItem(item))
            {
                GameManager.Instance?.PushToast("Ba lô đầy! Mở [B] dọn chỗ rồi gỡ bẫy.");
                return;
            }
            Show(false, true);
            AudioSynth.PlayAt("clink", transform.position, 0.6f);
            FloatingCombatText.Spawn(transform.position, "+1", item.RarityColor(), 1.1f, item.id);
            GameManager.Instance?.PushToast("Bẫy đã vào ba lô. Giữ [T] để đặt chặn đường địch.", item.id);
        }
    }
}
