using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    /// <summary>A letter or paper left behind. [E] holds it up to read; the raid goes on meanwhile.</summary>
    public class LoreNote : MapInteractable
    {
        [Tooltip("Its id in the layout and in the catalogue")] public string placeId;

        /// <summary>The paper in the cat's paws, or null.</summary>
        public static LoreNote Reading { get; private set; }
        public LoreText Text => LoreCatalog.Get(placeId);
        public bool IsFound => FoundPlaces.Has(placeId);

        private const float PutAwayAt = 3.6f;

        private void OnDisable() => PutAway();
        public override void ResetForRaid() => PutAway();
        private void PutAway() { if (Reading == this) Reading = null; }

        private void Update()
        {
            if (Reading != this) return;
            var p = PlayerController.Instance;
            if (p == null || !p.IsAlive || GameManager.Instance == null || !GameManager.Instance.IsRaidActive || (p.transform.position - transform.position).sqrMagnitude > PutAwayAt * PutAwayAt) PutAway();
        }

        public override string GetPrompt(PlayerController p) => Reading == this ? "[E] Cất đi" : $"[E] Đọc {Text.kind}";
        public override bool CanInteract(PlayerController p) => true;

        public override void Interact(PlayerController p)
        {
            if (Reading == this) { PutAway(); return; }
            Reading = this;
            AudioSynth.Play("rustle", 0.6f);
            FoundPlaces.Add(placeId);
        }
    }
}
