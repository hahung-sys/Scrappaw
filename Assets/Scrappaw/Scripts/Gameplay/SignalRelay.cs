using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// A mast with a console: held for three seconds once, it stays on for good and the portal in the bunker can start a
    /// raid here. Off it is dark, on its lamps and light are blue.
    /// </summary>
    public class SignalRelay : MapInteractable
    {
        public const float HoldSeconds = 3f;

        public string relayId;

        private int _seen = -1; // what the inventory had noted down when the lamps were last set
        private Material _lampMat;
        private Light _light;
        private Transform _dish;

        public RelayDef Def => RaidMaps.Relay(relayId);
        public bool Active => InventorySystem.Instance != null && InventorySystem.Instance.RelayActive(relayId);

        private void Awake()
        {
            _light = GetComponentInChildren<Light>(true);
            _dish = transform.Find("Dish");
            _lampMat = Palette.MakeToyMaterial(Palette.PropMetalDark, 0.4f, 0f, Color.black);
            foreach (var r in GetComponentsInChildren<Renderer>())
                if (r.name.StartsWith("Lamp")) r.sharedMaterial = _lampMat;
            Show(false);
        }

        private void OnDestroy() => Destroy(_lampMat);

        private void Update()
        {
            var inv = InventorySystem.Instance;
            if (inv == null) return;
            if (inv.Discoveries != _seen)
            {
                _seen = inv.Discoveries;
                Show(Active);
            }
            if (_dish != null && _light.enabled) _dish.Rotate(0f, 26f * Time.deltaTime, 0f);
        }

        private void Show(bool on)
        {
            _light.enabled = on;
            _lampMat.SetColor("_BaseColor", on ? Color.Lerp(Palette.PropMetalDark, Palette.ArmorBlue, 0.35f) : Color.Lerp(Palette.PropMetalDark, Palette.ArmorBlue, 0.25f));
            _lampMat.SetColor("_EmissionColor", on ? Palette.ArmorBlue.linear * 1.7f : Color.black);
        }

        public override string GetPrompt(PlayerController p) => Active ? "" : "[Giữ E] Kích hoạt Cột Tín Hiệu";
        public override bool CanInteract(PlayerController p) => !Active;
        public override float GetHoldDuration(PlayerController p) => HoldSeconds;
        public override bool SkillSpeedsUp => false;

        public override void Interact(PlayerController p)
        {
            var inv = InventorySystem.Instance;
            if (inv == null || Active || Def == null) return;
            inv.ActivateRelay(Def);
            AudioSynth.PlayAt("rare", transform.position, 0.9f);
            bool portal = inv.StationLevel(StationId.Gate) > 0;
            GameManager.Instance?.PushToast($"★ Đã kích hoạt Cột Tín Hiệu {Def.name}!" + (portal ? " Từ nay xuất kích được tại đây." : " Xây Cổng Dịch Chuyển ở Cánh Đông để dùng."));
        }
    }
}
