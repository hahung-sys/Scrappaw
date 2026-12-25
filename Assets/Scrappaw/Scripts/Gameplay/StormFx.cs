using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// What a storm adds to the rain: gusts one can hear, and lightning. For the moment of a flash everybody sees as far as
    /// in daylight, the cat as well as its enemies.
    /// </summary>
    public class StormFx : MonoBehaviour
    {
        public static float Flash { get; private set; } // 0..1
        /// <summary>Bright enough to see somebody by.</summary>
        public static bool Lit => Flash > 0.25f;

        private const float WindVolume = 0.34f, CoveredVolume = 0.16f;
        private AudioSource _wind;
        private float _level, _next, _strike, _thunder = -1f, _far;

        private void Awake()
        {
            _wind = gameObject.AddComponent<AudioSource>();
            _wind.clip = ForestSounds2.StormWind();
            _wind.loop = true;
            _wind.spatialBlend = 0f;
            _wind.volume = 0f;
        }

        private void OnEnable()
        {
            _wind.volume = _level = 0f;
            _wind.Play();
            _next = Random.Range(5f, 10f);
            _strike = 0f;
            _thunder = -1f;
        }

        private void OnDisable() => Flash = 0f;

        private void Update()
        {
            var p = PlayerController.Instance;
            bool below = p != null && RaidMaps.Here.Below(p.transform.position), covered = below || (p != null && RaidMaps.Here.IsCovered(p.transform.position));
            float gust = 0.75f + 0.25f * Mathf.PerlinNoise(Time.time * 0.23f, 3f);
            _level = Mathf.MoveTowards(_level, below ? 0f : covered ? CoveredVolume : WindVolume, Time.unscaledDeltaTime * 0.25f);
            _wind.volume = _level * gust * SoundSettings.Ambient;

            _next -= Time.deltaTime;
            if (_next <= 0f)
            {
                _next = Random.Range(9f, 21f);
                _strike = 0.62f;
                _far = Random.value;
                _thunder = Mathf.Lerp(0.25f, 2.2f, _far);
            }
            // Two flickers and an afterglow
            _strike = Mathf.Max(0f, _strike - Time.deltaTime);
            float t = 0.62f - _strike;
            Flash = _strike <= 0f || below ? 0f : (t < 0.07f || (t > 0.13f && t < 0.24f) ? 1f : t < 0.13f ? 0.3f : Mathf.Clamp01(1f - (t - 0.24f) / 0.38f) * 0.8f) * Mathf.Lerp(1f, 0.6f, _far);
            if (_thunder < 0f) return;
            _thunder -= Time.deltaTime;
            if (_thunder < 0f) AudioSynth.Play("thunder", Mathf.Lerp(0.85f, 0.4f, _far) * (below ? 0.35f : 1f) * SoundSettings.Ambient, 0.14f);
        }
    }
}
