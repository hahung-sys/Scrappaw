using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>A light that is brightest at once and dies away.</summary>
    public class FlashLight : MonoBehaviour
    {
        private Light _light;
        private float _peak, _life, _age;

        public static void Spawn(Vector3 pos, Color color, float range, float intensity, float life)
        {
            var go = new GameObject("FlashLight");
            go.transform.position = pos;
            var f = go.AddComponent<FlashLight>();
            f._light = go.AddComponent<Light>();
            f._light.type = LightType.Point;
            f._light.color = color;
            f._light.range = range;
            f._light.intensity = f._peak = intensity;
            f._life = life;
        }

        private void Update()
        {
            _age += Time.deltaTime;
            float k = 1f - _age / _life;
            if (k <= 0f) { Destroy(gameObject); return; }
            _light.intensity = _peak * k * k;
        }
    }
}
