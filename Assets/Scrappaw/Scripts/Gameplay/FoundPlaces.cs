using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Small secrets of a map (loose ground, cracked walls, letters). The big map shows them only once the cat has been
    /// near one; that is noted down for good.
    /// </summary>
    public static class FoundPlaces
    {
        public static bool Has(string placeId) => InventorySystem.Instance != null && InventorySystem.Instance.HasFound(placeId);
        public static bool Add(string placeId) => InventorySystem.Instance != null && InventorySystem.Instance.NotePlace(placeId);

        /// <summary>Call every frame: tells and notes down the place when the player comes close enough to see it.</summary>
        public static void Notice(Transform place, string placeId, float range, string what, bool there)
        {
            var p = PlayerController.Instance;
            var gm = GameManager.Instance;
            if (!there || p == null || gm == null || !gm.IsRaidActive || !p.IsAlive || Has(placeId)) return;
            Vector3 way = p.transform.position - place.position;
            if (way.x * way.x + way.z * way.z > range * range || Mathf.Abs(p.FloorY - place.position.y) > 1.5f) return;
            Vector3 eye = p.transform.position + Vector3.up * 1.2f, at = place.position + Vector3.up * 0.9f;
            if (Physics.Linecast(eye, at, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && (hit.point - at).sqrMagnitude > 1.6f && !hit.collider.transform.IsChildOf(place)) return;
            if (!Add(placeId)) return;
            AudioSynth.Play("loot", 0.4f);
            gm.PushToast($"Đã đánh dấu {what} trên bản đồ [M]");
        }
    }
}
