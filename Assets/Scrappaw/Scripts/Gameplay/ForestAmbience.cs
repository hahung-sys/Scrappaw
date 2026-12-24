using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    /// <summary>Wind and birds at dusk, crickets at night. In the rain only the shower is heard.</summary>
    public class ForestAmbience : MonoBehaviour
    {
        private const float Loudness = 0.32f;
        private AudioSource _sound;
        private float _level;

        private void Start()
        {
            RaidMood mood = GameManager.Instance != null ? GameManager.Instance.raidMood : RaidMood.Dusk;
            if (mood == RaidMood.Rain) return;
            _sound = gameObject.AddComponent<AudioSource>();
            _sound.clip = mood == RaidMood.Night ? ForestSounds.NightWoods() : ForestSounds.DayWoods();
            _sound.loop = true;
            _sound.spatialBlend = 0f;
            _sound.volume = 0f;
            _sound.Play();
        }

        private void Update()
        {
            if (_sound == null) return;
            _level = Mathf.MoveTowards(_level, Loudness, Time.unscaledDeltaTime * 0.2f);
            _sound.volume = _level * SoundSettings.Ambient;
        }
    }
}
