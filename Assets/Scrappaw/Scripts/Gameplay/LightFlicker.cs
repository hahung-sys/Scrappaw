using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>An old bulb that stutters now and then, or a flame that never stands still.</summary>
    [RequireComponent(typeof(Light))]
    public class LightFlicker : MonoBehaviour
    {
        public bool flame;
        [System.NonSerialized] public float boost = 1f;
        public Vector2 calmSeconds = new Vector2(5f, 14f);

        private Light _light;
        private float _base;
        private float _nextStutter;
        private float _stutterEnd;

        private void Awake()
        {
            _light = GetComponent<Light>();
            _base = _light.intensity;
        }

        private void OnEnable() => _nextStutter = Time.time + Random.Range(calmSeconds.x, calmSeconds.y);

        private void Update()
        {
            if (flame)
            {
                _light.intensity = _base * boost * (0.75f + 0.5f * Mathf.PerlinNoise(Time.time * 7f, 0.3f));
                return;
            }
            if (Time.time >= _nextStutter)
            {
                _stutterEnd = Time.time + Random.Range(0.25f, 0.6f);
                _nextStutter = _stutterEnd + Random.Range(calmSeconds.x, calmSeconds.y);
            }
            bool dim = Time.time < _stutterEnd && Mathf.PerlinNoise(Time.time * 22f, 7f) > 0.45f;
            _light.intensity = _base * boost * (dim ? 0.35f : 1f);
        }
    }
}
