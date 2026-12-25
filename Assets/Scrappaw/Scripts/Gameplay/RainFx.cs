using UnityEngine;
using UnityEngine.Rendering;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Slanting drops, rings where they land and the sound of the shower. Drops are aimed at ground that is on
    /// screen, so their number does not depend on the size of the map, and none falls into a covered building.
    /// </summary>
    public class RainFx : MonoBehaviour
    {
        private const float DropsPerSecond = 1000f, RingsPerSecond = 480f, FallSeconds = 0.42f;
        private const float OpenVolume = 0.13f, CoveredVolume = 0.07f;
        private const float StormMore = 1.6f, StormLouder = 1.5f;
        private static readonly Vector3 Shower = new Vector3(-3.2f, -21f, -1f), Gale = new Vector3(-11.5f, -22f, -2.4f);

        private ParticleSystem _drops, _rings;
        private AudioSource _sound;
        private float _level; // before the player's own setting
        private Camera _cam;
        private RaidMapDef _map;
        private float _dropsDue, _ringsDue;
        private static bool Storming => GameManager.Instance != null && GameManager.Instance.Mood.storm;

        private void Awake()
        {
            _cam = Camera.main;
            _drops = Make("Drops", Streak(), 800, ParticleSystemRenderMode.Stretch);
            _rings = Make("Rings", Ring(), 380, ParticleSystemRenderMode.HorizontalBillboard);
            var r = _drops.GetComponent<ParticleSystemRenderer>();
            r.lengthScale = 1f;
            r.velocityScale = 0.036f;
            var grow = _rings.sizeOverLifetime;
            grow.enabled = true;
            grow.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.15f, 1f, 1f));
            var fade = _rings.colorOverLifetime;
            fade.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Palette.HeroCream, 0f), new GradientColorKey(Palette.HeroCream, 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            fade.color = g;

            _sound = gameObject.AddComponent<AudioSource>();
            _sound.clip = ShowerSound();
            _sound.loop = true;
            _sound.spatialBlend = 0f;
            _sound.volume = 0f;
        }

        private void OnEnable()
        {
            _sound.volume = _level = 0f;
            _sound.Play();
        }

        private void OnDisable()
        {
            _drops.Clear();
            _rings.Clear();
        }

        private void OnDestroy()
        {
            foreach (ParticleSystem ps in new[] { _drops, _rings })
            {
                if (ps == null) continue;
                Material m = ps.GetComponent<ParticleSystemRenderer>().sharedMaterial;
                Destroy(m.mainTexture);
                Destroy(m);
            }
            Destroy(_sound.clip);
        }

        private void Update()
        {
            _map = RaidMaps.Here; // asked for each drop below
            var p = PlayerController.Instance;
            bool covered = p != null && _map.IsCovered(p.transform.position);
            _level = Mathf.MoveTowards(_level, (covered ? CoveredVolume : OpenVolume) * (Storming ? StormLouder : 1f), Time.unscaledDeltaTime * 0.12f);
            _sound.volume = _level * SoundSettings.Ambient;

            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            float more = Storming ? StormMore : 1f;
            Vector3 Fall = Storming ? Gale * (0.85f + 0.3f * Mathf.PerlinNoise(Time.time * 0.6f, 0f)) : Shower;
            _dropsDue += DropsPerSecond * more * dt;
            _ringsDue += RingsPerSecond * more * dt;
            var e = new ParticleSystem.EmitParams();
            for (; _dropsDue >= 1f; _dropsDue--)
            {
                if (!GroundOnScreen(out Vector3 at)) continue;
                e.position = at - Fall * FallSeconds;
                e.velocity = Fall;
                e.startLifetime = FallSeconds;
                e.startSize = Random.Range(0.03f, 0.055f);
                e.startColor = Fx.Faded(Palette.RainDrop, Random.Range(0.22f, 0.5f));
                _drops.Emit(e, 1);
            }
            e = new ParticleSystem.EmitParams();
            for (; _ringsDue >= 1f; _ringsDue--)
            {
                if (!GroundOnScreen(out Vector3 at)) continue;
                e.position = at + Vector3.up * 0.06f;
                e.velocity = Vector3.zero;
                e.startLifetime = Random.Range(0.28f, 0.45f);
                e.startSize = Random.Range(0.3f, 0.6f);
                e.startColor = Fx.Faded(Palette.RainDrop, 0.75f);
                _rings.Emit(e, 1);
            }
        }

        private bool GroundOnScreen(out Vector3 at)
        {
            Ray ray = _cam.ViewportPointToRay(new Vector3(Random.Range(-0.05f, 1.05f), Random.Range(-0.05f, 1.05f), 0f));
            at = ray.direction.y < -0.05f ? _map.RoughlyUnderRay(ray) : default;
            return ray.direction.y < -0.05f && !_map.IsCovered(at);
        }

        private ParticleSystem Make(string label, Texture2D tex, int most, ParticleSystemRenderMode mode)
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = most;
            main.startSpeed = 0f;
            var emission = ps.emission;
            emission.enabled = false;
            var shape = ps.shape;
            shape.enabled = false;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = mode;
            r.sharedMaterial = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex };
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return ps;
        }

        private static Texture2D Streak() => Draw((x, y) => Mathf.Clamp01(1f - Mathf.Abs(x)) * Mathf.Clamp01(1f - y * y));
        private static Texture2D Ring() => Draw((x, y) => Mathf.Clamp01(1f - Mathf.Abs(Mathf.Sqrt(x * x + y * y) - 0.8f) / 0.14f));

        private static Texture2D Draw(System.Func<float, float, float> alpha)
        {
            const int n = 32;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int i = 0; i < px.Length; i++)
                px[i] = White(alpha((i % n + 0.5f) / n * 2f - 1f, (i / n + 0.5f) / n * 2f - 1f));
            tex.SetPixels(px);
            tex.Apply(true);
            return tex;
        }

        private static Color White(float a) => new Color(1f, 1f, 1f, a);

        /// <summary>Soft rush with single drops in it, five seconds that loop without a seam.</summary>
        private static AudioClip ShowerSound()
        {
            const int rate = 22050, length = rate * 5;
            var rng = new System.Random(11);
            var noise = new float[length];
            for (int i = 0; i < length; i++) noise[i] = (float)rng.NextDouble() * 2f - 1f;
            var data = new float[length];
            float low = 0f, soft = 0f;
            for (int pass = 0; pass < 2; pass++) // the first pass only warms up the filters
                for (int i = 0; i < length; i++)
                {
                    soft += (noise[i] - soft) * 0.42f;
                    low += (soft - low) * 0.05f;
                    data[i] = (soft - low) * 0.55f + low * 0.8f;
                }
            for (int n = 0; n < 240; n++)
            {
                int at = rng.Next(length);
                float freq = 900f + (float)rng.NextDouble() * 1900f, gain = 0.05f + (float)rng.NextDouble() * 0.12f;
                for (int i = 0; i < 500; i++)
                    data[(at + i) % length] += Mathf.Sin(2f * Mathf.PI * freq * i / rate) * Mathf.Exp(-i / 90f) * gain;
            }
            var clip = AudioClip.Create("rain", length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
