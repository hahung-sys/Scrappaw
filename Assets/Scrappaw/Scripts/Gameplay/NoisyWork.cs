using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>Hammering or digging that is heard for as long as [E] is held.</summary>
    public class NoisyWork
    {
        private readonly string _sound;
        private readonly float _radius, _every;
        private bool _working;
        private float _next, _since;

        public NoisyWork(string sound, float radius, float every)
        {
            _sound = sound;
            _radius = radius;
            _every = every;
        }

        public void Begin()
        {
            _working = true;
            _next = 0f;
            _since = Time.time;
        }

        public void Stop() => _working = false;

        /// <summary>True in the moment of a knock.</summary>
        public bool Tick(Vector3 at)
        {
            if (!_working) return false;
            var p = PlayerController.Instance;
            if (p == null || (Time.time > _since + 0.15f && p.interactHoldProgress <= 0f)) { _working = false; return false; }
            _next -= Time.deltaTime;
            if (_next > 0f) return false;
            _next = _every;
            AudioSynth.PlayAt(_sound, at, 0.7f, 0.1f);
            NoiseSystem.Emit(at, _radius, p.gameObject, true, soft: true);
            return true;
        }
    }
}
