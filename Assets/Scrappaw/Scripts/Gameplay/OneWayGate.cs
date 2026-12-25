using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// A gate with a bolt on one side only: from there it opens at once, from the other side not at all. Open, it is a way
    /// in both directions until the raid ends. The bolt is on the side the gate's back (-Z) points to.
    /// </summary>
    public class OneWayGate : MapInteractable
    {
        private const float FoundFrom = 7f, OpenAngle = 104f;

        [Tooltip("Its id in the layout")] public string placeId;
        public string gateName = "Cổng chốt";
        public Transform leaf; // turns around its own origin
        public bool IsOpen { get; private set; }
        public bool IsFound => FoundPlaces.Has(placeId);

        private NavMeshObstacle _obstacle;
        private Collider _body;
        private float _swing;

        private void Awake()
        {
            _obstacle = GetComponent<NavMeshObstacle>();
            _body = leaf.GetComponent<Collider>();
            Show(false);
        }

        public override void ResetForRaid() => Show(false);

        private void Show(bool open)
        {
            IsOpen = open;
            if (_obstacle != null) _obstacle.enabled = !open;
            _body.enabled = !open; // it stands aside against the fence
            if (open) return;
            _swing = 0f;
            leaf.localRotation = Quaternion.identity;
        }

        private void Update()
        {
            FoundPlaces.Notice(transform, placeId, FoundFrom, "cổng chốt", !IsOpen);
            if (!IsOpen || _swing >= 1f) return;
            _swing = Mathf.Min(1f, _swing + Time.deltaTime / 0.7f);
            leaf.localRotation = Quaternion.Euler(0f, OpenAngle * Mathf.SmoothStep(0f, 1f, _swing), 0f);
        }

        private bool AtBolt(PlayerController p) => transform.InverseTransformPoint(p.transform.position).z < 0f;

        public override string GetPrompt(PlayerController p) => IsOpen ? "" : AtBolt(p) ? "[Giữ E] Rút then cổng" : "[Khóa] Then cài ở phía bên kia";
        public override bool CanInteract(PlayerController p) => !IsOpen && AtBolt(p);
        public override float GetHoldDuration(PlayerController p) => 1.4f;
        public override void OnHoldStart(PlayerController p) => AudioSynth.PlayAt("reload", transform.position, 0.45f, 0.2f);

        public override void Interact(PlayerController p)
        {
            if (!CanInteract(p)) return;
            Show(true);
            FoundPlaces.Add(placeId);
            AudioSynth.PlayAt("door", transform.position, 0.6f);
            NoiseSystem.Emit(transform.position, 9f, p.gameObject, true, soft: true);
            GameManager.Instance?.PushToast("Cổng đã mở. Đường tắt này dùng được cả hai chiều tới hết lượt.");
        }
    }
}
