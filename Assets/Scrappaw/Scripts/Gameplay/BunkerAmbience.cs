using UnityEngine;
using Scrappaw.Data;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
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
        private RaidMood _mood;
        private Volume _volume;
        private Bloom _bloom;
        private ColorAdjustments _grade;
        private float _bloomAsBuilt, _saturation, _contrast, _fogStart, _fogEnd;
        private Color _fogColor;
        private Texture _reflection;
        private Light[] _lamps;
        private float[] _lampAsBuilt;
        private readonly Cubemap[] _skies = new Cubemap[RaidMoodCatalog.All.Length];
        private RainFx _rain;
        private GameObject _leaves;
        private Color _sunColor, _sky, _equator, _ground;
        private float _sunIntensity, _sunShadow, _farClip, _torchAsBuilt;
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
            _sunShadow = sun.shadowStrength;
            _sky = RenderSettings.ambientSkyColor;
            _equator = RenderSettings.ambientEquatorColor;
            _ground = RenderSettings.ambientGroundColor;
            _fog = RenderSettings.fog;
            _fogColor = RenderSettings.fogColor;
            _fogStart = RenderSettings.fogStartDistance;
            _fogEnd = RenderSettings.fogEndDistance;
            _reflection = RenderSettings.customReflectionTexture;

            _volume = FindFirstObjectByType<Volume>();
            if (_volume != null && _volume.profile.TryGet(out _bloom)) _bloomAsBuilt = _bloom.intensity.value; // .profile is a copy: the asset stays as it is
            if (_volume != null && _volume.profile.TryGet(out _grade))
            {
                _saturation = _grade.saturation.value;
                _contrast = _grade.contrast.value;
            }
            _lamps = System.Array.FindAll(FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None), l => l.name == "Lantern");
            _lampAsBuilt = System.Array.ConvertAll(_lamps, l => l.intensity);
            var air = FindFirstObjectByType<FollowPlayer>(FindObjectsInactive.Include);
            if (air != null) _leaves = air.gameObject;
        }

        private void OnDestroy()
        {
            foreach (Cubemap sky in _skies)
                if (sky != null) Destroy(sky);
        }

        private void LateUpdate()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            if (_inside != gm.InBunker || (!gm.InBunker && _mood != gm.raidMood)) Apply(gm.InBunker, gm.Mood);
            if (!gm.InBunker) return;

            // One reflection capture per visit, once the lamps and cats are in place
            if (_probeFrames > 0 && --_probeFrames == 0) probe.RenderProbe();

            if (Time.time >= _nextDrip)
            {
                _nextDrip = Time.time + Random.Range(2.2f, 6f);
                var p = PlayerController.Instance;
                if (p == null) return;
                float near = Mathf.Clamp01(1f - Vector3.Distance(p.transform.position, dripSpot) / 16f);
                if (near > 0f) AudioSynth.Play("drip", 0.35f * near * SoundSettings.Ambient, 0.18f);
            }
        }

        /// <summary>The only place that changes the light: bunker, streets as built, or streets in another mood.</summary>
        private void Apply(bool inside, RaidMoodDef mood)
        {
            _inside = inside;
            _mood = mood.id;
            MoodLight m = mood.light;
            if (interior != null) // the bunker is part of one scene only
            {
                interior.SetActive(inside);
                earthCutaway.SetActive(inside);
                roof.SetActive(!inside);
            }
            if (streets != null) streets.SetActive(!inside);

            sun.color = inside ? Palette.BunkerFill : m != null ? m.sun : _sunColor;
            sun.intensity = inside ? 0.55f : m != null ? m.sunIntensity : _sunIntensity;
            sun.shadows = inside ? LightShadows.None : _sunShadows;
            sun.shadowStrength = m != null ? m.shadow : _sunShadow;
            RenderSettings.ambientSkyColor = inside ? Palette.BunkerAmbientSky : m != null ? m.sky : _sky;
            RenderSettings.ambientEquatorColor = inside ? Palette.BunkerAmbientMid : m != null ? m.equator : _equator;
            RenderSettings.ambientGroundColor = inside ? Palette.BunkerAmbientGround : m != null ? m.ground : _ground;
            RenderSettings.fog = !inside && _fog;
            RenderSettings.fogColor = m != null ? m.fog : _fogColor;
            RenderSettings.fogStartDistance = m != null ? m.fogStart : _fogStart;
            RenderSettings.fogEndDistance = m != null ? m.fogEnd : _fogEnd;
            RenderSettings.customReflectionTexture = m != null ? Sky(mood) : _reflection;
            if (_bloom != null) _bloom.intensity.value = m != null ? m.bloom : _bloomAsBuilt;
            if (_grade != null)
            {
                _grade.saturation.value = m != null ? m.saturation : _saturation;
                _grade.contrast.value = m != null ? m.contrast : _contrast;
            }
            for (int i = 0; i < _lamps.Length; i++)
            {
                float boost = m != null ? m.lamps : 1f;
                if (_lamps[i].TryGetComponent(out LightFlicker flicker)) flicker.boost = boost;
                else _lamps[i].intensity = _lampAsBuilt[i] * boost;
            }
            Light torch = PlayerController.Instance != null ? PlayerController.Instance.Torch : null;
            if (torch != null)
            {
                if (_torchAsBuilt <= 0f) _torchAsBuilt = torch.intensity;
                torch.intensity = _torchAsBuilt * (m != null ? m.torch : 1f);
            }
            if (mood.rain && _rain == null) _rain = new GameObject("Rain").AddComponent<RainFx>();
            if (_rain != null) _rain.gameObject.SetActive(mood.rain);
            if (_leaves != null) _leaves.SetActive(!mood.rain);
            if (_cam != null) _cam.farClipPlane = inside ? BunkerViewDistance : _farClip;
            if (inside) _probeFrames = 3;
            if (TopDownCameraRig.Instance != null) TopDownCameraRig.Instance.LimitView(inside ? BunkerView : (Bounds?)null);
        }

        private Cubemap Sky(RaidMoodDef mood)
        {
            int i = (int)mood.id;
            if (_skies[i] == null) _skies[i] = MoodSky.Paint(mood.light, -sun.transform.forward);
            return _skies[i];
        }
    }
}
