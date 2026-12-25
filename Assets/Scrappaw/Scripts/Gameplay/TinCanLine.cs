using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// A string of tin cans across the way into the bandits' camp. Whoever walks into it rings it, once: the guards come
    /// to look. It can be taken down quietly from a step away, walked around, or shot from afar to lure them out.
    /// </summary>
    public class TinCanLine : MapInteractable, IDamageable
    {
        public const float NoiseRadius = 27f;
        private const float Thick = 0.3f;

        public GameObject hung, fallen;
        public float half = 3.2f;

        public bool IsHung { get; private set; } = true;
        public bool IsAlive => IsHung;
        private float _side; // where the cat was a moment ago, 0: nowhere near

        private void Awake() => Show(true);
        public override void ResetForRaid() => Show(true);

        private void Show(bool up)
        {
            IsHung = up;
            _side = 0f;
            if (hung != null) hung.SetActive(up);
            if (fallen != null) fallen.SetActive(!up);
        }

        private void Update()
        {
            var p = PlayerController.Instance;
            if (!IsHung || p == null || !p.IsAlive) return;
            Vector3 d = transform.InverseTransformPoint(p.transform.position);
            if (Mathf.Abs(d.x) > half || Mathf.Abs(d.z) > 3f || Mathf.Abs(p.FloorY - transform.position.y) > 0.9f) { _side = 0f; return; }
            bool through = _side != 0f && Mathf.Sign(d.z) != Mathf.Sign(_side);
            _side = d.z;
            if (through || Mathf.Abs(d.z) < Thick) Ring(p.gameObject);
        }

        private void Ring(GameObject who)
        {
            Show(false);
            AudioSynth.PlayAt("cans", transform.position, 1f);
            Fx.SparkFan(transform.position + Vector3.up * 0.4f, Vector3.up, Palette.LanternAmber, 5, 3f);
            NoiseSystem.Emit(transform.position, NoiseRadius, who);
            GameManager.Instance?.PushToast("Loảng xoảng! Dây lon kêu, lính gần đó sẽ ra xem.");
        }

        public void TakeDamage(float amount, int armorPen, Vector3 hitPoint, Vector3 pushDir, float knockback, GameObject attacker)
        {
            if (IsHung && attacker != null && attacker.GetComponent<PlayerController>() != null) Ring(attacker);
        }

        public override string GetPrompt(PlayerController p) => IsHung ? "[Giữ E] Gỡ dây lon" : "";
        public override bool CanInteract(PlayerController p) => IsHung;
        public override float GetHoldDuration(PlayerController p) => 2.2f;
        public override void OnHoldStart(PlayerController p) => AudioSynth.PlayAt("clink", transform.position, 0.25f, 0.2f);

        public override void Interact(PlayerController p)
        {
            if (!IsHung) return;
            Show(false);
            AudioSynth.PlayAt("clink", transform.position, 0.45f);
            ItemDef wire = ItemCatalog.Get("wire");
            if (InventorySystem.Instance != null && InventorySystem.Instance.TryAddItem(wire))
                FloatingCombatText.Spawn(transform.position, "+1", wire.RarityColor(), 1.1f, wire.id);
        }
    }
}
