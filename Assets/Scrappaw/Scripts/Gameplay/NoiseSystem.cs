using System;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Broadcasts sound ripples to nearby AI and draws a clean expanding ring on the ground.
    /// </summary>
    public static class NoiseSystem
    {
        public static event Action<Vector3, float, GameObject> OnNoiseEmitted;

        public static void Emit(Vector3 position, float radius, GameObject source, bool showRing = true, bool soft = false)
        {
            // Rain drowns steps and prying, but no shot, blast or door that is broken down
            if (soft && GameManager.Instance != null) radius *= GameManager.Instance.Mood.softNoise;
            if (radius <= 0.5f) return;
            OnNoiseEmitted?.Invoke(position, radius, source);
            if (showRing)
            {
                NoiseRingFx.Spawn(position, radius);
            }
        }
    }

    public class NoiseRingFx : MonoBehaviour
    {
        private LineRenderer _line;
        private float _targetRadius;
        private float _elapsed;
        private const float Duration = 0.48f;
        private const int Segments = 36;

        public static void Spawn(Vector3 pos, float radius)
        {
            var go = new GameObject("NoiseRing");
            go.transform.position = new Vector3(pos.x, RaidMaps.Here.GroundBelow(pos) + 0.08f, pos.z);
            var fx = go.AddComponent<NoiseRingFx>();
            fx.Init(radius);
        }

        private void Init(float radius)
        {
            _targetRadius = radius;
            _line = gameObject.AddComponent<LineRenderer>();
            _line.loop = true;
            _line.useWorldSpace = false;
            _line.positionCount = Segments;
            _line.startWidth = 0.14f;
            _line.endWidth = 0.14f;
            _line.material = new Material(Shader.Find("Sprites/Default"));
            UpdateRing(0.05f, 0.55f);
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            float t = _elapsed / Duration;
            if (t >= 1f)
            {
                Destroy(gameObject);
                return;
            }
            float ease = 1f - Mathf.Pow(1f - t, 3f);
            UpdateRing(Mathf.Lerp(0.4f, _targetRadius, ease), (1f - t) * 0.45f);
        }

        private void UpdateRing(float r, float alpha)
        {
            Color c = Palette.LanternAmber;
            c.a = alpha;
            _line.startColor = c;
            _line.endColor = c;
            for (int i = 0; i < Segments; i++)
            {
                float a = (i / (float)Segments) * Mathf.PI * 2f;
                _line.SetPosition(i, new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r));
            }
        }
    }
}
