using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// The radio tower of the forest. Once it is on the air the cable winch at F4 has power, every unopened crate shows on
    /// the map, and a supply plane comes by. Until then the map only knows the crates nearby.
    /// </summary>
    public class SignalTower : PowerGenerator
    {
        private static readonly string[] Needs = { "fuse", "car_battery" };
        private static SignalTower _here;

        public Light beacon;

        /// <summary>This map has a tower and it is still silent.</summary>
        public static bool Silent => _here != null && _here.State != GenState.Running;

        public static bool OnAir => _here != null && _here.State == GenState.Running;

        public override string[] Fuels => Needs;
        public override string MapLabel => "Tháp phát sóng";
        protected override string Verb => "Phát sóng từ";
        protected override string Starting => "Tháp đang dò sóng";

        private void OnEnable() => _here = this;
        private void OnDisable() { if (_here == this) _here = null; }

        protected override void OnPulse() => AudioSynth.PlayAt("signal", transform.position, 0.6f);

        protected override void OnRunning()
        {
            if (beacon != null) beacon.color = Palette.ExtractGreen;
            AudioSynth.PlayAt("signal", transform.position, 0.8f);
            AirdropDirector.Instance?.CallNear(transform.position);
            GameManager.Instance?.QueueToast("Đã bắt được sóng: mọi hòm chưa mở đều hiện trên Bản đồ [M]!");
        }

        public override void ResetForRaid()
        {
            base.ResetForRaid();
            if (beacon != null) beacon.color = Palette.DangerCoral;
        }
    }
}
