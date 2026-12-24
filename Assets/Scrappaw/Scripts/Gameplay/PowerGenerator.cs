using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.Gameplay
{
    // -----------------------------------------------------------------------------------------
    // POWER GENERATOR — feed it a Fuse or Fuel Can, survive the loud spin-up, power the E4 gate.
    // -----------------------------------------------------------------------------------------
    public class PowerGenerator : MapInteractable
    {
        public enum GenState { Off, SpinningUp, Running }

        public string generatorName = "Máy Phát Điện Trạm Biến Áp";
        public string linkedExtractId = "E4";
        public float spinUpTime = 9f;
        public string questIdOnRun = "q9_power";
        public GenState State { get; private set; } = GenState.Off;
        public float SpinUpProgress => State == GenState.Running ? 1f : (State == GenState.SpinningUp ? 1f - _timer / spinUpTime : 0f);

        private float _timer;
        private float _pulse;
        private Light _statusLight;
        private Renderer[] _lamps;
        private Transform _rotor;
        private Material _lampMat;

        private static readonly string[] FuelIds = { "fuse", "fuel_can", "car_battery" };
        public virtual string[] Fuels => FuelIds;
        public virtual string MapLabel => "Máy phát điện";
        protected virtual string Verb => "Khởi động";
        protected virtual string Starting => "Máy phát đang khởi động";
        /// <summary>Every now and then while it spins up.</summary>
        protected virtual void OnPulse() { }
        protected virtual void OnRunning() { }

        private void Awake()
        {
            _statusLight = GetComponentInChildren<Light>();
            var lamps = new List<Renderer>();
            foreach (var r in GetComponentsInChildren<Renderer>())
                if (r.name.StartsWith("Lamp")) lamps.Add(r);
            _lamps = lamps.ToArray();
            _rotor = transform.Find("Rotor");
            _lampMat = Palette.MakeToyMaterial(Palette.DangerCoral, 0.3f, 0f, Palette.DangerCoral);
            foreach (var r in _lamps) r.sharedMaterial = _lampMat;
            ApplyVisual();
        }

        private string FindFuel()
        {
            var inv = InventorySystem.Instance;
            if (inv == null) return null;
            foreach (var id in Fuels)
                if (inv.CountInRaidBags(id) > 0) return id;
            return null;
        }

        public override string GetPrompt(PlayerController p)
        {
            switch (State)
            {
                case GenState.SpinningUp: return $"{Starting}… {Mathf.RoundToInt(SpinUpProgress * 100f)}% (giữ vị trí!)";
                case GenState.Running:    return "";
            }
            string fuel = FindFuel();
            return fuel == null ? $"[Khóa] {generatorName} — cần 1 trong" : $"[Giữ E] {Verb} {generatorName} bằng";
        }

        public override string[] GetPromptIcons(PlayerController p)
        {
            if (State != GenState.Off) return null;
            string fuel = FindFuel();
            return fuel == null ? Fuels : new[] { fuel };
        }

        public override bool CanInteract(PlayerController p) => State == GenState.Off && FindFuel() != null;
        public override float GetHoldDuration(PlayerController p) => 2.2f;

        public override void Interact(PlayerController p)
        {
            string fuel = FindFuel();
            if (State != GenState.Off || fuel == null) return;
            if (!InventorySystem.Instance.ConsumeFromRaidBags(fuel, 1)) return;
            State = GenState.SpinningUp;
            _timer = spinUpTime;
            _pulse = 0f;
            AudioSynth.PlayAt("engine", transform.position, 0.8f);
            GameManager.Instance?.PushToast($"{Starting} — tiếng máy sẽ thu hút kẻ địch xung quanh!");
            ApplyVisual();
        }

        private void Update()
        {
            if (_rotor != null && State != GenState.Off)
                _rotor.Rotate(Vector3.up, (State == GenState.Running ? 540f : 220f) * Time.deltaTime, Space.Self);

            if (State != GenState.SpinningUp) return;
            _timer -= Time.deltaTime;
            _pulse -= Time.deltaTime;
            if (_pulse <= 0f)
            {
                _pulse = 2f;
                AudioSynth.PlayAt("engine", transform.position, 0.45f, 0.1f);
                OnPulse();
                NoiseSystem.Emit(transform.position, 20f, PlayerController.Instance != null ? PlayerController.Instance.gameObject : gameObject, true);
            }
            if (_statusLight != null) _statusLight.intensity = 6f + Mathf.PingPong(Time.time * 18f, 6f);

            if (_timer <= 0f)
            {
                State = GenState.Running;
                ApplyVisual();
                AudioSynth.Play("rare", 0.8f);
                foreach (var ez in ExtractZone.All)
                    if (ez != null && ez.extractId == linkedExtractId) ez.SetPowered(true);
                GameManager.Instance?.PushToast($"★ Có điện! Điểm rút lui {linkedExtractId} đã mở — xem Bản đồ [M]");
                if (!string.IsNullOrEmpty(questIdOnRun)) InventorySystem.Instance?.AddQuestProgress(questIdOnRun, 1);
                InventorySystem.Instance?.gunUnlocks.Count(GoalKind.StartGenerator, transform.position);
                OnRunning();
            }
        }

        private void ApplyVisual()
        {
            Color c = State == GenState.Running ? Palette.ExtractGreen : (State == GenState.SpinningUp ? Palette.LanternAmber : Palette.DangerCoral);
            if (_lampMat != null)
            {
                _lampMat.color = c;
                if (_lampMat.HasProperty("_BaseColor")) _lampMat.SetColor("_BaseColor", c);
                if (_lampMat.HasProperty("_EmissionColor")) _lampMat.SetColor("_EmissionColor", c * 1.6f);
            }
            if (_statusLight != null)
            {
                _statusLight.color = c;
                _statusLight.intensity = State == GenState.Off ? 3f : 9f;
            }
        }

        public override void ResetForRaid()
        {
            State = GenState.Off;
            _timer = 0f;
            ApplyVisual();
        }
    }
}
