using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// The main switch of the power station. Closing it feeds the gate behind the lorry at G4, lights the turbine hall
    /// and takes the current off the torn cable on the floor.
    /// </summary>
    public class MasterBreaker : PowerGenerator
    {
        private static readonly string[] Needs = { "fuse", "car_battery" };
        /// <summary>The blades of the lever point to the south at 0, up when the switch is open, down when it is closed.</summary>
        public const float Up = 74f, Down = -66f;

        public Transform lever;
        /// <summary>Lamps that are dead until there is power, each with its glowing bulb under it.</summary>
        public Light[] lamps = new Light[0];
        /// <summary>The lamps on the cabinet itself: red, amber while it starts, green.</summary>
        public Renderer[] signals = new Renderer[0];
        public Material off, starting, running;

        public override string[] Fuels => Needs;
        public override string MapLabel => "Cầu Dao Tổng";
        protected override string Verb => "Đóng";
        protected override string Starting => "Điện đang lên";

        private void Start() => Show(false);

        protected override void OnPulse() => AudioSynth.PlayAt("zap", transform.position, 0.4f);

        protected override void OnRunning()
        {
            Show(true);
            LiveWire.SetPower(false);
            GameManager.Instance?.QueueToast("Cầu Dao Tổng đã đóng: gian tua-bin sáng đèn, đoạn cáp rò hết điện.");
        }

        public override void ResetForRaid()
        {
            base.ResetForRaid();
            Show(false);
            LiveWire.SetPower(true);
        }

        private void Show(bool on)
        {
            foreach (Light l in lamps) if (l != null) l.gameObject.SetActive(on);
        }

        private void LateUpdate()
        {
            Material now = State == GenState.Off ? off : State == GenState.SpinningUp ? starting : running;
            foreach (Renderer r in signals) if (r != null && r.sharedMaterial != now) r.sharedMaterial = now;
            if (lever == null) return;
            Quaternion to = Quaternion.Euler(State == GenState.Off ? Up : Down, 0f, 0f);
            lever.localRotation = Quaternion.RotateTowards(lever.localRotation, to, 300f * Time.deltaTime);
        }
    }
}
