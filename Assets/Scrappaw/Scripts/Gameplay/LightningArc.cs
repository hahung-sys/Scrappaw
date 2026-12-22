using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>A jagged spark between two points that jumps around until it dies; straight when it has no jag.</summary>
    public class LightningArc : MonoBehaviour
    {
        private const int Points = 9;
        private LineRenderer _line;
        private Vector3 _a, _b;
        private Color _color;
        private float _life, _age, _redraw, _jag;

        public static void Spawn(Vector3 a, Vector3 b, Color color, float life, float width = 0.11f, float jag = 0.16f)
        {
            var go = new GameObject("LightningArc");
            var arc = go.AddComponent<LightningArc>();
            arc._a = a;
            arc._b = b;
            arc._color = Color.Lerp(color, Color.white, 0.35f);
            arc._life = life;
            arc._jag = jag;
            var line = arc._line = go.AddComponent<LineRenderer>();
            line.sharedMaterial = Fx.Ribbon;
            line.positionCount = Points;
            line.startWidth = width;
            line.endWidth = width * 0.35f;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            arc.Update();
        }

        private void Update()
        {
            _age += Time.deltaTime;
            _redraw -= Time.deltaTime;
            if (_age >= _life) { Destroy(gameObject); return; }
            Color c = _color;
            c.a = 1f - _age / _life;
            _line.startColor = c;
            _line.endColor = c;
            if (_redraw > 0f) return;
            _redraw = 0.045f;
            float reach = Vector3.Distance(_a, _b) * _jag;
            for (int i = 0; i < Points; i++)
            {
                float t = i / (Points - 1f);
                _line.SetPosition(i, Vector3.Lerp(_a, _b, t) + Random.insideUnitSphere * (reach * Mathf.Sin(t * Mathf.PI)));
            }
        }
    }
}
