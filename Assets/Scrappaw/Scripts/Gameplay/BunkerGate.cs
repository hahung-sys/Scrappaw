using System.Linq;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    // -----------------------------------------------------------------------------------------
    // BUNKER BLAST DOOR — the only way from the safe bunker into the raid. Locked from outside.
    // -----------------------------------------------------------------------------------------
    public class BunkerGate : MapInteractable
    {
        public override string GetPrompt(PlayerController p)
        {
            var gm = GameManager.Instance;
            if (gm == null) return "";
            if (gm.InBunker) return "[E] Mở Cửa Hầm — XUẤT KÍCH";
            var exits = ExtractZone.All.Where(e => e.gameObject.scene == gameObject.scene)
                .Select(e => e.extractId).Distinct().OrderBy(id => id, System.StringComparer.Ordinal).ToArray();
            bool consecutive = exits.Length >= 3 && exits.Select((id, i) => id == $"E{i + 1}").All(match => match);
            string names = consecutive ? $"{exits[0]}–{exits[exits.Length - 1]}" : string.Join(", ", exits);
            string via = exits.Length == 0 ? "" : $" qua {names}";
            return $"[Cửa Hầm khóa từ bên trong] Hãy rút lui{via} (xem Bản đồ [M])";
        }

        public override bool CanInteract(PlayerController p) => GameManager.Instance != null && GameManager.Instance.InBunker;

        public override void Interact(PlayerController p)
        {
            AudioSynth.Play("reload", 0.35f, 0.12f);
            GameManager.Instance?.OpenDeploy();
        }
    }
}
