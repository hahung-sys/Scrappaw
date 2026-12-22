using System.Collections.Generic;
using UnityEngine;

namespace Scrappaw.Core
{
    /// <summary>
    /// Procedural SFX generator so the prototype has crisp toy-tactical audio
    /// with zero external audio assets required.
    /// </summary>
    public class AudioSynth : MonoBehaviour
    {
        public static AudioSynth Instance { get; private set; }

        private AudioSource _source;
        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();
        private const int SampleRate = 22050;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
            PrebakeClips();
        }

        private void PrebakeClips()
        {
            _clips["pistol"]    = MakeNoiseBurst("pistol",    0.10f, 950f, 0.45f, true);
            _clips["smg"]       = MakeNoiseBurst("smg",       0.07f, 1250f, 0.36f, true);
            _clips["shotgun"]   = MakeNoiseBurst("shotgun",   0.22f, 420f, 0.65f, true);
            _clips["rifle"]     = MakeNoiseBurst("rifle",     0.14f, 680f, 0.52f, true);
            _clips["silenced"]  = MakeNoiseBurst("silenced",  0.07f, 1800f, 0.22f, true);
            _clips["reload"]    = MakeTone("reload",          0.12f, 420f, 680f, 0.22f);
            _clips["swing"]     = MakeNoiseBurst("swing",     0.11f, 700f, 0.25f, false);
            _clips["melee_hit"] = MakeNoiseBurst("melee_hit", 0.14f, 260f, 0.50f, true);
            _clips["clang"]     = MakeTone("clang",           0.18f, 920f, 520f, 0.30f);
            _clips["boom"]      = MakeBoom("boom",            1.10f, 92f, 30f, 0.95f);
            _clips["bang"]      = MakeBoom("bang",            0.45f, 190f, 70f, 0.85f);
            _clips["whoomp"]    = MakeBoom("whoomp",          0.70f, 70f, 42f, 0.60f);
            _clips["slam"]      = MakeBoom("slam",            0.28f, 120f, 48f, 0.75f);
            _clips["whoosh"]    = MakeNoiseBurst("whoosh",    0.20f, 520f, 0.42f, false);
            _clips["zap"]       = MakeCrackle("zap",          0.42f, 5200f, 0.34f, 70f);
            _clips["burn"]      = MakeCrackle("burn",         0.80f, 1500f, 0.30f, 16f);
            _clips["glass"]     = MakeCrackle("glass",        0.26f, 9000f, 0.40f, 42f);
            _clips["clink"]     = MakeTone("clink",           0.07f, 2300f, 1700f, 0.20f);
            _clips["pin"]       = MakeTone("pin",             0.06f, 1500f, 2600f, 0.18f);
            _clips["charged"]   = MakeTone("charged",         0.16f, 900f, 1800f, 0.20f);
            _clips["smoke"]     = MakeNoiseBurst("smoke",     0.35f, 1600f, 0.22f, false);
            _clips["flash"]     = MakeTone("flash",           0.30f, 1900f, 1200f, 0.25f);
            _clips["catnip"]    = MakeTone("catnip",          0.28f, 520f, 980f, 0.24f);
            _clips["hit"]       = MakeTone("hit",             0.05f, 640f, 420f, 0.22f);
            _clips["loot"]      = MakeTone("loot",            0.09f, 560f, 840f, 0.22f);
            _clips["rare"]      = MakeTone("rare",            0.26f, 660f, 1320f, 0.30f);
            _clips["alert"]     = MakeTone("alert",           0.15f, 480f, 880f, 0.22f);
            _clips["heal"]      = MakeTone("heal",            0.22f, 380f, 740f, 0.22f);
            _clips["extract"]   = MakeTone("extract",         0.45f, 440f, 880f, 0.30f);
            _clips["door"]      = MakeTone("door",            0.38f, 210f, 120f, 0.30f);
            _clips["engine"]    = MakeNoiseBurst("engine",    0.55f, 160f, 0.55f, false);
            _clips["drip"]      = MakeTone("drip",            0.07f, 1500f, 620f, 0.30f);
            _clips["plane"]     = MakeNoiseBurst("plane",     1.40f, 260f, 0.40f, false);
        }

        public static void Play(string key, float volume = 1f, float pitchJitter = 0.06f)
        {
            if (Instance == null || !Instance._clips.TryGetValue(key, out AudioClip clip))
                return;
            Instance._source.pitch = Random.Range(1f - pitchJitter, 1f + pitchJitter);
            Instance._source.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        private AudioClip MakeNoiseBurst(string name, float duration, float cutoffFreq, float gain, bool punchy)
        {
            int count = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[count];
            float lp = 0f;
            float rc = 1f / (2f * Mathf.PI * cutoffFreq);
            float dt = 1f / SampleRate;
            float alpha = dt / (rc + dt);

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float env = punchy ? Mathf.Pow(1f - t, 2.2f) : Mathf.Sin(t * Mathf.PI);
                float n = Random.Range(-1f, 1f);
                lp += alpha * (n - lp);
                float body = punchy ? Mathf.Sin(2f * Mathf.PI * (cutoffFreq * 0.25f) * (i * dt) * (1f - 0.5f * t)) * 0.45f : 0f;
                data[i] = Mathf.Clamp((lp * 0.9f + body) * env * gain, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>A deep falling thump under a burst of noise that rolls away.</summary>
        private AudioClip MakeBoom(string name, float duration, float fStart, float fEnd, float gain)
        {
            int count = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[count];
            float phase = 0f, low = 0f, mid = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                phase += 2f * Mathf.PI * Mathf.Lerp(fStart, fEnd, Mathf.Sqrt(t)) / SampleRate;
                float n = Random.Range(-1f, 1f);
                low += 0.045f * (n - low);
                mid += 0.32f * (n - mid);
                float v = Mathf.Sin(phase) * Mathf.Exp(-4.2f * t) * 0.9f + low * 2.6f * Mathf.Exp(-3.4f * t) + mid * 0.9f * Mathf.Exp(-16f * t);
                data[i] = (float)System.Math.Tanh(v * 1.5f) * gain * Mathf.Clamp01((1f - t) * 8f);
            }
            AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>Random snaps, for sparks, fire and breaking glass.</summary>
        private AudioClip MakeCrackle(string name, float duration, float cutoff, float gain, float snapsPerSecond)
        {
            int count = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[count];
            float env = 1f, lp = 0f, alpha = Mathf.Clamp01(cutoff / (cutoff + SampleRate / (2f * Mathf.PI)));
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                if (Random.value < snapsPerSecond / SampleRate) env = Random.Range(0.5f, 1f);
                env *= 0.9975f;
                lp += alpha * (Random.Range(-1f, 1f) - lp);
                data[i] = lp * env * gain * (1f - t);
            }
            AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip MakeTone(string name, float duration, float fStart, float fEnd, float gain)
        {
            int count = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[count];
            float phase = 0f;
            float dt = 1f / SampleRate;

            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float freq = Mathf.Lerp(fStart, fEnd, t);
                phase += 2f * Mathf.PI * freq * dt;
                float env = Mathf.Sin(t * Mathf.PI) * Mathf.Pow(1f - t, 0.7f);
                data[i] = Mathf.Sin(phase) * env * gain;
            }

            AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
