using System.Collections.Generic;
using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>Glowing ribbon left behind by a blade: a strip between the places the blade has been.</summary>
    public class SwingTrail : MonoBehaviour
    {
        private struct Sample { public Vector3 root, tip; public float born; }

        // Across the ribbon, from the hilt side to the tip: how far along and how bright
        private static readonly float[] Along = { 0f, 0.6f, 0.93f, 1f };
        private static readonly float[] Bright = { 0f, 0.32f, 1f, 0f };

        private readonly List<Sample> _samples = new List<Sample>();
        private readonly List<Vector3> _verts = new List<Vector3>();
        private readonly List<Color> _colors = new List<Color>();
        private readonly List<int> _tris = new List<int>();
        private Mesh _mesh;
        private Color _color;
        private float _life;
        private bool _closed;

        public static SwingTrail Begin(Color color, float life)
        {
            var go = new GameObject("SwingTrail");
            var trail = go.AddComponent<SwingTrail>();
            trail._color = color;
            trail._life = life;
            trail._mesh = new Mesh { name = "SwingTrail" };
            trail._mesh.MarkDynamic();
            go.AddComponent<MeshFilter>().sharedMesh = trail._mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = Fx.Ribbon;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return trail;
        }

        /// <summary>A whole sweep in front of someone who has no blade to follow.</summary>
        public static void Sweep(Vector3 origin, Vector3 forward, float reach, float arc, Color color)
        {
            var trail = Begin(color, 0.16f);
            var facing = Quaternion.LookRotation(forward);
            const int n = 20;
            for (int i = 0; i <= n; i++)
            {
                Vector3 dir = facing * Quaternion.Euler(0f, Mathf.Lerp(-arc, arc, i / (float)n) * 0.5f, 0f) * Vector3.forward;
                trail.Add(origin + dir * (reach * 0.4f), origin + dir * reach, Time.time + 0.09f * i / n);
            }
            trail.End();
        }

        public void Add(Vector3 root, Vector3 tip, float time) => _samples.Add(new Sample { root = root, tip = tip, born = time });
        public void End() => _closed = true;

        private void LateUpdate()
        {
            float now = Time.time;
            _samples.RemoveAll(s => now - s.born > _life);
            if (_samples.Count == 0)
            {
                if (_closed) Destroy(gameObject);
                _mesh.Clear();
                return;
            }
            _verts.Clear();
            _colors.Clear();
            _tris.Clear();
            int cols = Along.Length;
            for (int i = 0; i < _samples.Count; i++)
            {
                Sample s = _samples[i];
                float age = (now - s.born) / _life;
                float fade = age < 0f ? 0f : (1f - age) * (1f - age);
                for (int c = 0; c < cols; c++)
                {
                    _verts.Add(Vector3.LerpUnclamped(s.root, s.tip, Along[c]));
                    Color k = Color.Lerp(_color, Color.white, Bright[c] * fade * 0.6f);
                    k.a = Bright[c] * fade * _color.a;
                    _colors.Add(k);
                }
                if (i == 0) continue;
                for (int c = 0; c < cols - 1; c++)
                {
                    int a = (i - 1) * cols + c, b = i * cols + c;
                    _tris.Add(a); _tris.Add(a + 1); _tris.Add(b + 1);
                    _tris.Add(a); _tris.Add(b + 1); _tris.Add(b);
                }
            }
            _mesh.Clear();
            _mesh.SetVertices(_verts);
            _mesh.SetColors(_colors);
            _mesh.SetTriangles(_tris, 0);
            _mesh.RecalculateBounds();
        }

        private void OnDestroy() => Destroy(_mesh);
    }
}
