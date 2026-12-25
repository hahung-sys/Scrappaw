using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    /// <summary>Box with two hand grenades, full again in every raid: whoever finds a cracked wall can always open it.</summary>
    public class GrenadeBox : MapInteractable
    {
        private const int Full = 2;
        private const string Frag = "thr_frag";

        public GameObject content;
        /// <summary>Nothing left in it.</summary>
        public bool IsTaken => _count == 0;

        private ThrowableDef _kind; // hand grenades, or what somebody left here in exchange
        private int _count;

        private void Awake() => ResetForRaid();
        public override void ResetForRaid() => Put(ArsenalCatalog.Throwables.Find(t => t.id == Frag), Full);

        private void Put(ThrowableDef kind, int count)
        {
            _kind = kind;
            _count = kind != null ? count : 0;
            if (content != null) content.SetActive(_count > 0);
        }

        /// <summary>The slot that has such grenades, else an empty one, else the one in the paw, whose content stays here.</summary>
        private int SlotFor(PlayerController p, out bool swaps)
        {
            swaps = false;
            int own = System.Array.FindIndex(p.throwSlots, t => t != null && t.id == _kind.id);
            if (own >= 0) return own;
            for (int i = 0; i < p.throwSlots.Length; i++)
                if (p.throwSlots[i] == null || p.throwCounts[i] <= 0) return i;
            swaps = true;
            return p.selectedThrowIndex;
        }

        public override string GetPrompt(PlayerController p)
        {
            if (IsTaken) return "";
            SlotFor(p, out bool swaps);
            string what = $"{_count} {(_kind.id == Frag ? "quả M67" : _kind.displayName)}";
            return swaps ? $"[Giữ E] Lấy {what}, bỏ lại" : $"[E] Lấy {what}";
        }

        public override string[] GetPromptIcons(PlayerController p)
        {
            if (IsTaken) return null;
            int slot = SlotFor(p, out bool swaps);
            return new[] { swaps ? p.throwSlots[slot].id : _kind.id };
        }

        public override bool CanInteract(PlayerController p) => !IsTaken;

        public override float GetHoldDuration(PlayerController p)
        {
            if (IsTaken) return 0f;
            SlotFor(p, out bool swaps);
            return swaps ? 0.8f : 0f;
        }

        public override void Interact(PlayerController p)
        {
            if (IsTaken) return;
            int slot = SlotFor(p, out bool swaps), taken = _count;
            ThrowableDef kind = _kind, old = p.throwSlots[slot];
            int left = p.throwCounts[slot];
            bool same = old != null && old.id == kind.id;
            p.throwSlots[slot] = kind;
            p.throwCounts[slot] = same ? left + taken : taken;
            Put(swaps ? old : null, left);
            AudioSynth.PlayAt("clink", transform.position, 0.7f);
            FloatingCombatText.Spawn(transform.position, $"+{taken}", Palette.UiAccent, 1.2f, kind.id);
        }
    }
}
