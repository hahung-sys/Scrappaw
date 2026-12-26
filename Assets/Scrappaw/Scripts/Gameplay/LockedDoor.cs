using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    // -----------------------------------------------------------------------------------------
    // LOCKED DOOR — opened by key (registered or carried) or chopped open with the Fire Axe (loud!)
    // -----------------------------------------------------------------------------------------
    public class LockedDoor : SealedRoom
    {
        public string doorName = "Cửa Phòng Két VIP";
        public string requiredKeyId = "backroom_vip";
        public bool allowAxeBreach = true;
        public float breachTime = 4.5f;
        public float slideDistance = 3.8f;
        public string questIdOnOpen = "q10_vault";

        /// <summary>Short name for the map.</summary>
        public string MapName => requiredKeyId switch
        {
            "backroom_vip" => "Phòng két VIP",
            "sawmill_vault" => "Két quân nhu",
            StationStore => "Kho trạm xăng",
            Motel204 => "Phòng 204",
            MedRoom => "Kho y tế",
            RedCross => "Nhà Dấu X Đỏ",
            Vestibule => "Hầm K-09",
            _ => "Cửa khóa"
        };
        public const string StationStore = "station_store", Motel204 = "motel_204", MedRoom = "lake_medroom", RedCross = "red_x", Vestibule = "k09_vestibule";

        private Transform _panel;
        private Vector3 _closedLocal;
        private NavMeshObstacle _obstacle;
        private float _openT;

        private void Awake()
        {
            _panel = transform.Find("Panel");
            if (_panel == null && transform.childCount > 0) _panel = transform.GetChild(0);
            if (_panel != null) _closedLocal = _panel.localPosition;
            _obstacle = GetComponent<NavMeshObstacle>();
        }

        private bool HasKey() => InventorySystem.Instance != null && InventorySystem.Instance.HasKeyFor(requiredKeyId);

        public override string GetPrompt(PlayerController p)
        {
            if (IsOpen) return "";
            if (HasKey()) return $"[Giữ E] Mở {doorName}";
            if (CanForce(p)) return $"[Giữ E] Phá {doorName} (RẤT ỒN!)";
            return $"[Khóa] {doorName} — cần";
        }

        public override string[] GetPromptIcons(PlayerController p)
        {
            if (HasKey()) return new[] { KeyItemId };
            return CanForce(p) ? new[] { AxeId } : Needs;
        }

        private const string AxeId = "melee_axe";
        /// <summary>What opens it, for the prompt and the map.</summary>
        public string[] Needs => allowAxeBreach ? new[] { KeyItemId, AxeId } : new[] { KeyItemId };
        private string KeyItemId => ItemCatalog.KeyFor(requiredKeyId)?.id;
        private bool CanForce(PlayerController p) => allowAxeBreach && CanBreachSteel(p);

        public override bool CanInteract(PlayerController p) => !IsOpen && (HasKey() || CanForce(p));

        public override float GetHoldDuration(PlayerController p) => HasKey() ? 0.6f : breachTime;

        public override void OnHoldStart(PlayerController p)
        {
            if (!HasKey())
            {
                AudioSynth.PlayAt("clang", transform.position, 0.6f);
                NoiseSystem.Emit(transform.position, 14f, p.gameObject, true, soft: true);
            }
        }

        public override void Interact(PlayerController p)
        {
            if (!CanInteract(p)) return;
            bool usedKey = HasKey();
            IsOpen = true;
            if (_obstacle != null) _obstacle.enabled = false;
            AudioSynth.PlayAt("door", transform.position, 0.8f);
            if (!usedKey)
            {
                AudioSynth.PlayAt("clang", transform.position, 0.8f);
                NoiseSystem.Emit(transform.position, 24f, p.gameObject, true);
                TopDownCameraRig.Shake(0.15f, 0.12f);
            }
            GameManager.Instance?.PushToast(usedKey ? $"Đã mở khóa {doorName}!" : $"Đã phá tung {doorName}! Tiếng ồn vang khắp kho…");
            if (!string.IsNullOrEmpty(questIdOnOpen)) InventorySystem.Instance?.AddQuestProgress(questIdOnOpen, 1);
        }

        public override void ResetForRaid()
        {
            IsOpen = false;
            _openT = 0f;
            if (_obstacle != null) _obstacle.enabled = true;
            if (_panel != null) _panel.localPosition = _closedLocal;
        }

        private void Update()
        {
            if (_panel == null) return;
            float target = IsOpen ? 1f : 0f;
            if (Mathf.Approximately(_openT, target)) return;
            _openT = Mathf.MoveTowards(_openT, target, Time.deltaTime * 1.6f);
            float e = 1f - Mathf.Pow(1f - _openT, 3f);
            _panel.localPosition = _closedLocal + Vector3.right * (slideDistance * e);
        }
    }
}
