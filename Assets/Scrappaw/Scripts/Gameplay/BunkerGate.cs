using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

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
            return gm.InBunker
                ? "[E] Mở Cửa Hầm — XUẤT KÍCH Khu Chợ Cũ"
                : "[Cửa Hầm khóa từ bên trong] Hãy rút lui qua E1–E4 (xem Bản đồ [M])";
        }

        public override bool CanInteract(PlayerController p) => GameManager.Instance != null && GameManager.Instance.InBunker;

        public override void Interact(PlayerController p)
        {
            AudioSynth.Play("reload", 0.35f, 0.12f);
            GameManager.Instance?.OpenDeploy();
        }
    }
}
