using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// A manhole leading back to the bunker. Standing on it slides the cover aside; once it is fully open
    /// GameManager lets the player climb down.
    /// </summary>
    public class ExtractZone : MonoBehaviour
    {
        public static readonly List<ExtractZone> All = new List<ExtractZone>();

        public const string DrainId = "E5", VestibuleId = "G5";
        public const string DrainBlockedText = "Đường tới E5 đang bị chặn: sửa cầu";

        public static bool DrainRouteBlocked => All.Exists(e => e.RouteBlocked);

        public bool RouteBlocked => extractId == DrainId && gameObject.scene == UnityEngine.SceneManagement.SceneManager.GetActiveScene()
            && !BrokenBridge.All.Exists(b => b.map == RaidMaps.Here.id && b.gameObject.scene == gameObject.scene
                && b.IsMended && b.piece != null && b.piece.StartsWith("Bridge", System.StringComparison.Ordinal));

        public string extractId = "E1";
        public string zoneName = "E1: Nắp Cống Phía Bắc";
        public float extractTime = 10f;
        public bool requiresCrowbar;
        public bool requiresPower;
        public bool alwaysOpen;
        public bool isOpenThisRaid = true;
        public bool isPowered;
        public float currentTimer;
        public bool isPlayerInside;

        private const float LidTravel = 2.7f;
        private Transform _lid;
        private Vector3 _lidClosedPos;
        private float _lidOpen;      // 0 = closed, 1 = fully aside
        private bool _holdLidOpen;

        private Material _ringMat;
        private Light _beacon;
        private Renderer _beaconPole;
        private Material _poleMat;

        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        private void Awake()
        {
            var ring = transform.Find("StatusRing");
            if (ring != null)
            {
                var r = ring.GetComponent<Renderer>();
                _ringMat = new Material(r.sharedMaterial);
                r.sharedMaterial = _ringMat;
            }
            _lid = transform.Find("Lid");
            if (_lid != null) _lidClosedPos = _lid.localPosition;
            _beacon = GetComponentInChildren<Light>();
            var pole = transform.parent != null ? transform.parent.Find(name + "_Beacon") : null;
            if (pole != null)
            {
                _beaconPole = pole.GetComponent<Renderer>();
                if (_beacon == null) _beacon = pole.GetComponentInChildren<Light>();
                if (_beaconPole != null)
                {
                    _poleMat = new Material(_beaconPole.sharedMaterial);
                    _beaconPole.sharedMaterial = _poleMat;
                }
            }
            RefreshVisual();
        }

        /// <summary>Keeps the cover aside while the player climbs down, whatever the timer says.</summary>
        public void HoldLidOpen(bool hold) => _holdLidOpen = hold;

        private void Update()
        {
            if (_lid == null) return;
            float target = _holdLidOpen ? 1f : Mathf.Clamp01(currentTimer / Mathf.Max(0.1f, extractTime));
            float speed = target > _lidOpen ? 3f : 1.2f;
            _lidOpen = Mathf.MoveTowards(_lidOpen, target, speed * Time.deltaTime);
            _lid.localPosition = _lidClosedPos + Vector3.right * (_lidOpen * LidTravel);
        }

        public bool IsUsable => isOpenThisRaid && (!requiresPower || isPowered);

        public Color StatusColor
        {
            get
            {
                if (!isOpenThisRaid) return Palette.DangerCoral;
                if (requiresPower && !isPowered) return Palette.ArmorBlue;
                if (requiresCrowbar) return Palette.LanternAmber;
                return Palette.ExtractGreen;
            }
        }

        public string StatusText
        {
            get
            {
                if (RouteBlocked) return DrainBlockedText;
                if (!isOpenThisRaid) return "ĐÓNG lượt này";
                if (requiresPower && !isPowered) return "Chưa có điện";
                if (requiresCrowbar) return "Mở • phải cạy nắp";
                return "MỞ";
            }
        }

        public void ApplyRaidState(bool open)
        {
            isOpenThisRaid = open || alwaysOpen;
            isPowered = false;
            currentTimer = 0f;
            isPlayerInside = false;
            RefreshVisual();
        }

        public void SetPowered(bool powered)
        {
            isPowered = powered;
            RefreshVisual();
        }

        private void RefreshVisual()
        {
            Color c = StatusColor;
            float glow = IsUsable ? 1.4f : 0.35f;
            SetMatColor(_ringMat, c, glow);
            SetMatColor(_poleMat, c, glow * 1.3f);
            if (_beacon != null)
            {
                _beacon.color = c;
                _beacon.intensity = IsUsable ? 14f : 3f;
            }
        }

        private static void SetMatColor(Material m, Color c, float glow)
        {
            if (m == null) return;
            m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * glow); }
        }

        private void OnTriggerStay(Collider other)
        {
            var p = other.GetComponentInParent<PlayerController>();
            if (p == null || !p.IsAlive || GameManager.Instance == null || GameManager.Instance.InBunker) return;
            if (!GameManager.Instance.IsRaidActive) return;

            if (!isOpenThisRaid)
            {
                isPlayerInside = false;
                GameManager.Instance.PushToast($"{extractId} bị chặn trong lượt này! Mở Bản đồ [M] để xem điểm rút lui khác.");
                return;
            }

            if (requiresPower && !isPowered)
            {
                isPlayerInside = false;
                GameManager.Instance.PushToast(RaidMaps.Here.powerHint);
                return;
            }

            if (requiresCrowbar && (p.equippedMelee == null || !p.equippedMelee.isCrowbarUtility))
            {
                isPlayerInside = false;
                GameManager.Instance.PushToast("Muốn cạy nắp cống này phải cầm:", "melee_crowbar", "melee_axe");
                return;
            }

            if (!isPlayerInside) AudioSynth.PlayAt("door", transform.position, 0.6f);
            isPlayerInside = true;
            currentTimer += Time.deltaTime;
            GameManager.Instance.SetExtractStatus(zoneName, Mathf.Max(0f, extractTime - currentTimer));

            if (currentTimer >= extractTime)
            {
                currentTimer = 0f;
                isPlayerInside = false;
                AudioSynth.Play("extract", 0.85f);
                if (extractId == DrainId && RaidMaps.Here.id == RaidMapId.HemChoCu)
                    InventorySystem.Instance?.AddQuestProgress("q21_drain", 1);
                if (extractId == VestibuleId) InventorySystem.Instance?.AddQuestProgress("q24_vestibule", 1);
                GameManager.Instance.OnPlayerExtracted(this);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<PlayerController>() != null)
            {
                isPlayerInside = false;
                currentTimer = 0f;
                GameManager.Instance?.ClearExtractStatus();
            }
        }
    }
}
