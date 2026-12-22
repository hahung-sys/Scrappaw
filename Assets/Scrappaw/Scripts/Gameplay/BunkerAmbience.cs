using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Switches the scene between "underground home" and "raid at dusk". In the bunker the sun and fog give way to
    /// the lamps and a cutaway of dark earth hides the streets; in a raid the bunker gets its roof back and its
    /// interior is switched off, so it costs nothing.
    /// </summary>
    public class BunkerAmbience : MonoBehaviour
    {
        public GameObject interior;
        public GameObject earthCutaway;
        public GameObject roof;
        [Tooltip("Everything drawn outside: switched off in the bunker")]
        public GameObject streets;
        public Light sun;
        public ReflectionProbe probe;
        public Vector3 dripSpot;

        private const float BunkerViewDistance = 60f;
        /// <summary>The camera looks no further than this, or half the screen would show bare earth.</summary>
        private static readonly Bounds BunkerView = new Bounds(new Vector3(0f, 0f, -74.7f), new Vector3(12f, 100f, 9f));

        private bool? _inside;
        private Color _sunColor, _sky, _equator, _ground;
        private float _sunIntensity, _farClip;
        private LightShadows _sunShadows;
        private bool _fog;
        private int _probeFrames = -1;
        private float _nextDrip;
        private Camera _cam;

        private void Awake()
        {
            _cam = Camera.main;
            if (_cam != null) _farClip = _cam.farClipPlane;
            _sunColor = sun.color;
            _sunIntensity = sun.intensity;
            _sunShadows = sun.shadows;
            _sky = RenderSettings.ambientSkyColor;
            _equator = RenderSettings.ambientEquatorColor;
            _ground = RenderSettings.ambientGroundColor;
            _fog = RenderSettings.fog;
        }

        private void LateUpdate()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            if (_inside != gm.InBunker) Apply(gm.InBunker);
            if (!gm.InBunker) return;

            // One reflection capture per visit, once the lamps and cats are in place
            if (_probeFrames > 0 && --_probeFrames == 0) probe.RenderProbe();

            if (Time.time >= _nextDrip)
            {
                _nextDrip = Time.time + Random.Range(2.2f, 6f);
                var p = PlayerController.Instance;
                if (p == null) return;
                float near = Mathf.Clamp01(1f - Vector3.Distance(p.transform.position, dripSpot) / 16f);
                if (near > 0f) AudioSynth.Play("drip", 0.35f * near, 0.18f);
            }
        }

        private void Apply(bool inside)
        {
            _inside = inside;
            interior.SetActive(inside);
            earthCutaway.SetActive(inside);
            roof.SetActive(!inside);
            if (streets != null) streets.SetActive(!inside);

            sun.color = inside ? Palette.BunkerFill : _sunColor;
            sun.intensity = inside ? 0.55f : _sunIntensity;
            sun.shadows = inside ? LightShadows.None : _sunShadows;
            RenderSettings.ambientSkyColor = inside ? Palette.BunkerAmbientSky : _sky;
            RenderSettings.ambientEquatorColor = inside ? Palette.BunkerAmbientMid : _equator;
            RenderSettings.ambientGroundColor = inside ? Palette.BunkerAmbientGround : _ground;
            RenderSettings.fog = !inside && _fog;
            if (_cam != null) _cam.farClipPlane = inside ? BunkerViewDistance : _farClip;
            if (inside) _probeFrames = 3;
            if (TopDownCameraRig.Instance != null) TopDownCameraRig.Instance.LimitView(inside ? BunkerView : (Bounds?)null);
        }
    }
}
