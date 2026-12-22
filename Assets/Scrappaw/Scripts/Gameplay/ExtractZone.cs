using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    public class ExtractZone : MonoBehaviour
    {
        public static readonly List<ExtractZone> All = new List<ExtractZone>();

        public string extractId = "E1";
        public string zoneName = "E1: Cổng Chính Phía Bắc";
        public float extractTime = 10f;
        public bool requiresCrowbar;
        public bool requiresPower;
        public bool alwaysOpen;
        public bool isOpenThisRaid = true;
        public bool isPowered;
        public float currentTimer;
        public bool isPlayerInside;

        private Material _discMat;
        private Light _beacon;
        private Renderer _beaconPole;
        private Material _poleMat;

        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        private void Awake()
        {
            var r = GetComponent<Renderer>();
            if (r != null)
            {
                _discMat = new Material(r.sharedMaterial);
                r.sharedMaterial = _discMat;
            }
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
                if (!isOpenThisRaid) return "ĐÓNG lượt này";
                if (requiresPower && !isPowered) return "Cần điện (Máy Phát)";
                if (requiresCrowbar) return "Mở • cần Xà Beng/Rìu";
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
            SetMatColor(_discMat, c, glow);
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
            if (GameManager.Instance.phase != GamePhase.Playing) return;

            if (!isOpenThisRaid)
            {
                isPlayerInside = false;
                GameManager.Instance.PushToast($"{extractId} bị chặn trong lượt này! Mở Bản đồ [M] để xem điểm rút lui khác.");
                return;
            }

            if (requiresPower && !isPowered)
            {
                isPlayerInside = false;
                GameManager.Instance.PushToast("Cổng điện chưa có nguồn — khởi động Máy Phát ở Trạm Biến Áp (Phố Điện Tử)!");
                return;
            }

            if (requiresCrowbar && (p.equippedMelee == null || !p.equippedMelee.isCrowbarUtility))
            {
                isPlayerInside = false;
                GameManager.Instance.PushToast("Cần trang bị Xà Beng / Rìu Cứu Hỏa để cạy Hầm Cống!");
                return;
            }

            isPlayerInside = true;
            currentTimer += Time.deltaTime;
            GameManager.Instance.SetExtractStatus(zoneName, Mathf.Max(0f, extractTime - currentTimer));

            if (currentTimer >= extractTime)
            {
                currentTimer = 0f;
                isPlayerInside = false;
                AudioSynth.Play("extract", 0.85f);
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
