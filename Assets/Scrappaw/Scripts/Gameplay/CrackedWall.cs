using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// A bricked-up doorway that has cracked. A hand grenade or a launcher shell next to it brings it down for this raid;
    /// everybody around hears that. The hole is as wide as it looks: the whole wall is one collider and one obstacle.
    /// </summary>
    public class CrackedWall : SealedRoom, IDamageable
    {
        public const float Width = 2.4f, Height = 2.6f;
        private const float NoiseRadius = 34f, FoundFrom = 7.5f;

        [Tooltip("Its id in the layout")] public string placeId;
        public GameObject whole, broken;

        private NavMeshObstacle _obstacle;
        private Collider _body;

        /// <summary>The player has been close enough to see the cracks, now or in an earlier raid.</summary>
        public bool IsFound => FoundPlaces.Has(placeId);
        public bool IsAlive => !IsOpen;

        private void Awake()
        {
            _obstacle = GetComponent<NavMeshObstacle>();
            _body = whole != null ? whole.GetComponent<Collider>() : null;
            Show(false);
        }

        private void Show(bool open)
        {
            IsOpen = open;
            if (whole != null) whole.SetActive(!open);
            if (broken != null) broken.SetActive(open);
            if (_obstacle != null) _obstacle.enabled = !open;
        }

        public override void ResetForRaid() => Show(false);

        private void Update() => FoundPlaces.Notice(transform, placeId, FoundFrom, "tường nứt", !IsOpen);

        private static readonly string[] Breakers = { "thr_frag", "gun_m32" };
        public override string GetPrompt(PlayerController p) => IsOpen ? "" : "Tường nứt, chỉ thuốc nổ mới phá được";
        public override string[] GetPromptIcons(PlayerController p) => Breakers;
        public override bool CanInteract(PlayerController p) => false;
        public override void Interact(PlayerController p) { }

        public void TakeDamage(float amount, int armorPen, Vector3 hitPoint, Vector3 pushDir, float knockback, GameObject attacker)
        {
            if (IsOpen || !DamageSource.Current.breaches || !Reaches(Blast.At)) return;
            Show(true);
            Vector3 middle = transform.position + Vector3.up * 1.2f;
            for (int i = 0; i < 5; i++)
            {
                Vector3 at = middle + new Vector3((i - 2) * 0.45f, Random.Range(-0.7f, 0.9f), 0f);
                Fx.Dust(at, 5, 3.6f, 1.2f, Fx.Faded(Palette.FloorTile, 0.6f));
                Fx.Bits(at, i % 2 == 0 ? Palette.WallBrick : Palette.SmokeGray, 6, 6.5f, 0.22f);
            }
            AudioSynth.PlayAt("slam", transform.position, 0.9f, 0.05f);
            NoiseSystem.Emit(transform.position, NoiseRadius, attacker, true);
            FoundPlaces.Add(placeId);
            GameManager.Instance?.PushToast("Tường đã sập! Tiếng nổ vang khắp khu, coi chừng địch kéo tới.");
            InventorySystem.Instance?.AddQuestProgress("q17_wall", 1);
        }

        /// <summary>A burst behind another wall does nothing to this one. Cats in between do not count.</summary>
        private bool Reaches(Vector3 burst)
        {
            foreach (float height in new[] { 0.7f, 2.1f })
            {
                Vector3 to = new Vector3(Mathf.Clamp(burst.x, transform.position.x - Width * 0.4f, transform.position.x + Width * 0.4f), transform.position.y + height, transform.position.z);
                Vector3 from = new Vector3(burst.x, Mathf.Max(burst.y, transform.position.y + 0.3f) + (height > 1f ? 1.2f : 0.2f), burst.z);
                bool free = true;
                foreach (RaycastHit hit in Physics.RaycastAll(from, to - from, (to - from).magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    free &= hit.collider == _body || hit.collider.GetComponentInParent<CharacterController>() != null;
                if (free) return true;
            }
            return false;
        }
    }
}
