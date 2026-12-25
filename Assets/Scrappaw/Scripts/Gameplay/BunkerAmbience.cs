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
        public GameObject wings;             // all visuals, lamps and probes of both wings: active only in the bunker
        public GameObject wingColliders;     // walls and solids of the wings: active only in the bunker
        public GameObject doorBlockers;      // colliders that plug both doorways: active only during a raid
        public Light sun;
        public ReflectionProbe probe;
        public ReflectionProbe[] wingProbes; // [0] west, [1] east
        public Vector3 dripSpot;

        private enum BunkerZone { Hall, WestWing, EastWing }

        private const float BunkerViewDistance = 60f;
        private const float WingBoundaryX = 20.5f;
        private const float ZoneHysteresis = 0.8f;
        private const float TeleportStep = 4f;

        /// <summary>
        /// The camera looks no further than each zone's bounds, or half the screen would show bare earth.
        /// Hall is unchanged. Each wing is 12 m wide (x = +-20..+-32, z = -87..-64.7); with offset (0, 17, -12.5),
        /// pitch 52 deg and 52 deg FOV, X = +-19.5 keeps the outer wall and south corner inside the frame on both
        /// 16:9 and 16:10 with minimal bare earth while keeping the doorway side of the hall in view.
        /// </summary>
        private static readonly Bounds HallView     = new Bounds(new Vector3(0f,     0f, -74.7f), new Vector3(12f, 100f, 9f));
        private static readonly Bounds WestWingView = new Bounds(new Vector3(-19.5f, 0f, -74.7f), new Vector3(0f,  100f, 9f));
        private static readonly Bounds EastWingView = new Bounds(new Vector3(19.5f,  0f, -74.7f), new Vector3(0f,  100f, 9f));

        private bool? _inside;
        private bool _below; // in the cellar of a map: lamps instead of sky
        private BunkerZone _zone;
        private float _lastX;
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
        private StormFx _storm;
        private float _sunNow;
        private GameObject _leaves;
        private Color _sunColor, _sky, _equator, _ground;
        private float _sunIntensity, _sunShadow, _farClip, _torchAsBuilt;
        private LightShadows _sunShadows;
        private bool _fog;
        private int _probeFrames = -1;
        private int _probeIndex;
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
            bool below = !gm.InBunker && PlayerController.Instance != null && RaidMaps.Here.Below(PlayerController.Instance.transform.position);
            if (_inside != gm.InBunker || _below != below || (!gm.InBunker && _mood != gm.raidMood)) Apply(gm.InBunker, gm.Mood, below);
            if (_storm != null && _storm.gameObject.activeSelf && !below) sun.intensity = _sunNow + StormFx.Flash * 3.4f;
            if (!gm.InBunker) return;

            UpdateZone();
            TickProbes();

            if (Time.time >= _nextDrip)
            {
                _nextDrip = Time.time + Random.Range(2.2f, 6f);
                var p = PlayerController.Instance;
                if (p == null) return;
                float near = Mathf.Clamp01(1f - Vector3.Distance(p.transform.position, dripSpot) / 16f);
                if (near > 0f) AudioSynth.Play("drip", 0.35f * near * SoundSettings.Ambient, 0.18f);
            }
        }

        private static Bounds BoundsFor(BunkerZone zone) => zone switch
        {
            BunkerZone.WestWing => WestWingView,
            BunkerZone.EastWing => EastWingView,
            _ => HallView
        };

        /// <summary>Zone for this spot. The one the cat is in reaches a little further, so a doorway never flips back and forth.</summary>
        private static BunkerZone PickZone(float x, BunkerZone current)
        {
            float west = -WingBoundaryX + (current == BunkerZone.WestWing ? ZoneHysteresis : -ZoneHysteresis);
            float east = WingBoundaryX + (current == BunkerZone.EastWing ? -ZoneHysteresis : ZoneHysteresis);
            return x < west ? BunkerZone.WestWing : x > east ? BunkerZone.EastWing : BunkerZone.Hall;
        }

        private void UpdateZone()
        {
            var p = PlayerController.Instance;
            var rig = TopDownCameraRig.Instance;
            if (p == null || rig == null) return;
            float x = p.transform.position.x;
            bool jumped = Mathf.Abs(x - _lastX) > TeleportStep; // back to the title from a wing: no glide
            _lastX = x;
            BunkerZone next = PickZone(x, _zone);
            if (next == _zone) return;
            _zone = next;
            rig.LimitView(BoundsFor(_zone), snap: jumped);
        }

        // One reflection capture per visit, spread one probe per frame once the lamps and cats are in place
        private void TickProbes()
        {
            if (_probeFrames < 0) return;
            if (_probeFrames > 0 && --_probeFrames > 0) return;

            int total = 1 + (wingProbes != null ? wingProbes.Length : 0);
            while (_probeIndex < total)
            {
                ReflectionProbe p = _probeIndex == 0 ? probe : wingProbes[_probeIndex - 1];
                _probeIndex++;
                if (p != null && p.isActiveAndEnabled)
                {
                    p.RenderProbe();
                    break;
                }
            }
            _probeFrames = _probeIndex < total ? 1 : -1;
        }

        /// <summary>The only place that changes the light: bunker, streets as built, or streets in another mood.</summary>
        private void Apply(bool inside, RaidMoodDef mood, bool below)
        {
            _inside = inside;
            _mood = mood.id;
            _below = below;
            bool lamplit = inside || below;
            MoodLight m = below ? null : mood.light;
            if (interior != null) interior.SetActive(inside);
            if (earthCutaway != null) earthCutaway.SetActive(inside);
            if (roof != null) roof.SetActive(!inside);
            if (streets != null) streets.SetActive(!inside);
            if (wings != null) wings.SetActive(inside);
            if (wingColliders != null) wingColliders.SetActive(inside);
            if (doorBlockers != null) doorBlockers.SetActive(!inside);

            sun.color = lamplit ? Palette.BunkerFill : m != null ? m.sun : _sunColor;
            sun.intensity = inside ? 0.55f : below ? 1.05f : m != null ? m.sunIntensity : _sunIntensity;
            sun.shadows = lamplit ? LightShadows.None : _sunShadows;
            sun.shadowStrength = m != null ? m.shadow : _sunShadow;
            RenderSettings.ambientSkyColor = lamplit ? Palette.BunkerAmbientSky : m != null ? m.sky : _sky;
            RenderSettings.ambientEquatorColor = lamplit ? Palette.BunkerAmbientMid : m != null ? m.equator : _equator;
            RenderSettings.ambientGroundColor = lamplit ? Palette.BunkerAmbientGround : m != null ? m.ground : _ground;
            RenderSettings.fog = !lamplit && _fog;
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
            if (_rain != null) _rain.gameObject.SetActive(mood.rain && !below);
            _sunNow = sun.intensity;
            if (mood.storm && _storm == null) _storm = new GameObject("Storm").AddComponent<StormFx>();
            if (_storm != null) _storm.gameObject.SetActive(mood.storm && !inside); // goes on above the cellar: one hears it
            if (_leaves != null) _leaves.SetActive((!mood.rain || mood.storm) && !below);
            if (_leaves != null)
                foreach (ParticleSystem air in _leaves.GetComponentsInChildren<ParticleSystem>(true))
                {
                    ParticleSystem.MainModule main = air.main;
                    main.simulationSpeed = mood.storm ? 3.4f : 1f;
                }
            if (_cam != null) _cam.farClipPlane = inside ? BunkerViewDistance : _farClip;
            _probeFrames = inside ? 3 : -1;
            _probeIndex = 0;
            _lastX = PlayerController.Instance != null ? PlayerController.Instance.transform.position.x : 0f;
            _zone = PickZone(_lastX, BunkerZone.Hall);
            if (TopDownCameraRig.Instance != null) TopDownCameraRig.Instance.LimitView(inside ? BoundsFor(_zone) : (Bounds?)null);
        }

        private Cubemap Sky(RaidMoodDef mood)
        {
            int i = (int)mood.id;
            if (_skies[i] == null) _skies[i] = MoodSky.Paint(mood.light, -sun.transform.forward);
            return _skies[i];
        }
    }
}
