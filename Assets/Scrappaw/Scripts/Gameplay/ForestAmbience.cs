using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    /// <summary>Wind and birds at dusk, crickets at night. In the rain only the shower is heard, in the cellar only pipes and drops.</summary>
    public class ForestAmbience : MonoBehaviour
    {
        public bool cellarOnly; // the town has no woods around it
        private const float Loudness = 0.32f, HumLoudness = 0.3f;
        private AudioSource _sound, _hum; // the second is the cellar
        private float _level, _under;
        private RaidMood? _mood;

        private void Start()
        {
            _hum = gameObject.AddComponent<AudioSource>();
            _hum.clip = ForestSounds2.CellarHum();
            _hum.loop = true;
            _hum.spatialBlend = 0f;
            _hum.volume = 0f;
            _hum.Play();
            _sound = gameObject.AddComponent<AudioSource>();
            _sound.loop = true;
            _sound.spatialBlend = 0f;
        }

        private void Listen(RaidMood mood)
        {
            _mood = mood;
            _sound.volume = _level = 0f;
            _sound.Stop();
            _sound.clip = mood == RaidMood.Night ? ForestSounds.NightWoods() : mood == RaidMood.Dusk ? ForestSounds.DayWoods() : null;
            if (_sound.clip != null) _sound.Play();
        }

        private void Update()
        {
            // The choice comes along from the bunker a moment after the scene has started
            GameManager gm = GameManager.Instance;
            if (!cellarOnly && gm != null && gm.IsRaidActive && _mood != gm.raidMood) Listen(gm.raidMood);
            var p = PlayerController.Instance;
            bool below = p != null && RaidMaps.Here.Below(p.transform.position);
            _under = Mathf.MoveTowards(_under, below ? HumLoudness : 0f, Time.unscaledDeltaTime * 0.4f);
            if (_hum != null) _hum.volume = _under * SoundSettings.Ambient;
            if (_mood == null) return;
            _level = Mathf.MoveTowards(_level, below ? 0f : Loudness, Time.unscaledDeltaTime * 0.2f);
            _sound.volume = _level * SoundSettings.Ambient;
        }
    }
}
