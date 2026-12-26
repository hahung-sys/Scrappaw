using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Gameplay;

namespace Scrappaw.Core
{
    /// <summary>
    /// Procedural SFX generator so the prototype has crisp toy-tactical audio
    /// with zero external audio assets required.
    /// </summary>
    public class AudioSynth : MonoBehaviour
    {
        public static AudioSynth Instance { get; private set; }

        private const int SampleRate = 22050;
        private const int PoolSize = 20;
        private const float MaxPan = 0.7f;
        private const float PanSoftness = 4f;
        private const float MinAudibleVolume = 0.004f;
        private const float FullCutoffHz = 22000f;
        private const float HighCutoffHz = 11000f;
        private const float LowCutoffHz = 800f;

        private const int PrioritySmall = 0;
        private const int PriorityMid = 1;
        private const int PriorityLoud = 2;
        private const int PriorityBlast = 3;

        private readonly struct SoundProfile
        {
            public readonly float maxRange;
            public readonly int priority;

            public SoundProfile(float maxRange, int priority)
            {
                this.maxRange = maxRange;
                this.priority = priority;
            }
        }

        private struct Voice
        {
            public AudioSource source;
            public AudioLowPassFilter lowPass;
            public float audibleVolume;
            public int priority;
            public int playOrder;
            public float endsAt;
        }

        private static readonly SoundProfile DefaultProfile = new SoundProfile(24f, PriorityMid);

        // Max audible range (m) on the ground plane and voice-stealing priority per clip key.
        private static readonly Dictionary<string, SoundProfile> Profiles = new Dictionary<string, SoundProfile>
        {
            // Airdrop plane
            { "plane",     new SoundProfile(120f, PriorityBlast) },
            // Explosions
            { "boom",      new SoundProfile(70f,  PriorityBlast) },
            { "bang",      new SoundProfile(70f,  PriorityBlast) },
            { "whoomp",    new SoundProfile(70f,  PriorityBlast) },
            // Unsuppressed guns
            { "pistol",    new SoundProfile(48f,  PriorityLoud) },
            { "smg",       new SoundProfile(48f,  PriorityLoud) },
            { "shotgun",   new SoundProfile(48f,  PriorityLoud) },
            { "rifle",     new SoundProfile(48f,  PriorityLoud) },
            { "fifty",     new SoundProfile(90f,  PriorityBlast) },
            { "bolt",      new SoundProfile(14f,  PrioritySmall) },
            // Generator
            { "engine",    new SoundProfile(40f,  PriorityLoud) },
            // Suppressed gun, glass, zap, slam, doors
            { "silenced",  new SoundProfile(24f,  PriorityMid) },
            { "glass",     new SoundProfile(24f,  PriorityMid) },
            { "zap",       new SoundProfile(24f,  PriorityMid) },
            { "slam",      new SoundProfile(24f,  PriorityMid) },
            { "door",      new SoundProfile(24f,  PriorityMid) },
            { "flash",     new SoundProfile(24f,  PriorityMid) },
            { "extract",   new SoundProfile(24f,  PriorityMid) },
            // Melee hits, clang, alert calls
            { "melee_hit", new SoundProfile(20f,  PriorityMid) },
            { "clang",     new SoundProfile(20f,  PriorityMid) },
            { "alert",     new SoundProfile(20f,  PriorityMid) },
            // Small sounds
            { "clink",     new SoundProfile(14f,  PrioritySmall) },
            { "reload",    new SoundProfile(14f,  PrioritySmall) },
            { "burn",      new SoundProfile(14f,  PrioritySmall) },
            { "smoke",     new SoundProfile(14f,  PrioritySmall) },
            { "catnip",    new SoundProfile(14f,  PrioritySmall) },
            { "drip",      new SoundProfile(14f,  PrioritySmall) },
            { "swing",     new SoundProfile(14f,  PrioritySmall) },
            { "whoosh",    new SoundProfile(14f,  PrioritySmall) },
            { "pin",       new SoundProfile(14f,  PrioritySmall) },
            { "charged",   new SoundProfile(14f,  PrioritySmall) },
            // Forest
            { "twig",      new SoundProfile(16f,  PrioritySmall) },
            { "splash",    new SoundProfile(14f,  PrioritySmall) },
            { "rustle",    new SoundProfile(12f,  PrioritySmall) },
            { "hammer",    new SoundProfile(26f,  PriorityMid) },
            { "trap",      new SoundProfile(26f,  PriorityMid) },
            { "growl",     new SoundProfile(22f,  PriorityMid) },
            { "bark",      new SoundProfile(30f,  PriorityMid) },
            { "mg",        new SoundProfile(48f,  PriorityLoud) },
            { "signal",    new SoundProfile(60f,  PriorityLoud) },
            { "crows",     new SoundProfile(75f,  PriorityLoud) },
            { "cans",      new SoundProfile(40f,  PriorityMid) },
            { "foxzap",    new SoundProfile(34f,  PriorityMid) },
            { "hiss",      new SoundProfile(12f,  PrioritySmall) },
            // Vestibule
            { "siren",     new SoundProfile(60f,  PriorityLoud) },
        };

        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();
        private Voice[] _pool;
        private Camera _cachedCam;
        private int _playSeq;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            BuildPool();
            PrebakeClips();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void BuildPool()
        {
            _pool = new Voice[PoolSize];
            for (int i = 0; i < PoolSize; i++)
            {
                var go = new GameObject("Voice_" + i);
                go.transform.SetParent(transform, false);
                var src = go.AddComponent<AudioSource>();
                src.playOnAwake = false;
                src.loop = false;
                src.spatialBlend = 0f;
                src.dopplerLevel = 0f;

                var lpf = go.AddComponent<AudioLowPassFilter>();
                lpf.cutoffFrequency = FullCutoffHz;
                lpf.lowpassResonanceQ = 1f;
                lpf.enabled = false;

                _pool[i] = new Voice
                {
                    source = src,
                    lowPass = lpf,
                    endsAt = -1f
                };
            }
        }

        private void PrebakeClips()
        {
            _clips["pistol"]    = MakeNoiseBurst("pistol",    0.10f, 950f, 0.45f, true);
            _clips["smg"]       = MakeNoiseBurst("smg",       0.07f, 1250f, 0.36f, true);
            _clips["shotgun"]   = MakeNoiseBurst("shotgun",   0.22f, 420f, 0.65f, true);
            _clips["rifle"]     = MakeNoiseBurst("rifle",     0.14f, 680f, 0.52f, true);
            _clips["pistol45"]      = MakeShot("pistol45",      0.15f, 2600f, 150f, 0.62f);
            _clips["magnum"]        = MakeShot("magnum",        0.24f, 3400f, 105f, 0.80f);
            _clips["smg_heavy"]     = MakeShot("smg_heavy",     0.10f, 1900f, 170f, 0.50f);
            _clips["smg_sharp"]     = MakeShot("smg_sharp",     0.07f, 4200f, 230f, 0.44f);
            _clips["shotgun_big"]   = MakeShot("shotgun_big",   0.38f, 1500f, 62f, 0.95f);
            _clips["shotgun_sharp"] = MakeShot("shotgun_sharp", 0.20f, 2100f, 88f, 0.78f);
            _clips["rifle_heavy"]   = MakeShot("rifle_heavy",   0.17f, 2300f, 98f, 0.70f);
            _clips["rifle_sharp"]   = MakeShot("rifle_sharp",   0.12f, 4600f, 160f, 0.58f);
            _clips["bolt_rifle"]    = MakeShot("bolt_rifle",    0.34f, 3800f, 84f, 0.82f);
            _clips["mg"]            = MakeShot("mg",            0.13f, 2000f, 86f, 0.72f);
            _clips["fifty"]         = MakeShot("fifty",         0.62f, 2900f, 48f, 1.00f);
            _clips["thump"]         = MakeShot("thump",         0.20f, 700f, 120f, 0.75f);
            _clips["bolt"]          = MakeClack("bolt",         0.30f, 0.32f);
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
            _clips["rustle"]    = MakeNoiseBurst("rustle",    0.24f, 2600f, 0.16f, false);
            _clips["twig"]      = ForestSounds.Twig();
            _clips["splash"]    = ForestSounds.Splash();
            _clips["hammer"]    = ForestSounds.Hammer();
            _clips["trap"]      = ForestSounds.TrapSnap();
            _clips["signal"]    = ForestSounds.Signal();
            _clips["growl"]     = ForestSounds.Growl();
            _clips["bark"]      = ForestSounds.Bark();
            _clips["crows"]     = ForestSounds2.Crows();
            _clips["cans"]      = ForestSounds2.Cans();
            _clips["thunder"]   = ForestSounds2.Thunder();
            _clips["hiss"]      = ForestSounds2.Hiss();
            _clips["foxzap"]    = ForestSounds2.Zap2();
            _clips["siren"]     = TownSounds.Siren();
            for (int i = 0; i < TownSounds.Beeps.Length; i++) _clips[TownSounds.Beeps[i]] = TownSounds.Beep(i);
        }

        public static void Play(string key, float volume = 1f, float pitchJitter = 0.06f)
        {
            if (Instance == null || string.IsNullOrEmpty(key) || !Instance._clips.TryGetValue(key, out AudioClip clip))
                return;

            float finalVol = Mathf.Clamp01(volume);
            if (finalVol <= 0f)
                return;

            SoundProfile profile = GetProfile(key);
            int priority = profile.priority > PriorityLoud ? profile.priority : PriorityLoud;
            Instance.PlayInternal(clip, finalVol, RandomPitch(pitchJitter), 0f, 0f, priority);
        }

        public static void PlayAt(string key, Vector3 position, float volume = 1f, float pitchJitter = 0.06f, float rangeMult = 1f)
        {
            if (Instance == null || string.IsNullOrEmpty(key) || !Instance._clips.TryGetValue(key, out AudioClip clip))
                return;

            float baseVol = Mathf.Clamp01(volume);
            if (baseVol <= 0f)
                return;

            SoundProfile profile = GetProfile(key);
            Camera cam = Instance.GetCamera();
            PlayerController player = PlayerController.Instance;
            Vector3 origin = player != null
                ? player.transform.position
                : (cam != null ? cam.transform.position : position);

            float dx = position.x - origin.x;
            float dz = position.z - origin.z;
            float distSq = dx * dx + dz * dz;
            float maxRange = profile.maxRange * rangeMult;
            if (distSq >= maxRange * maxRange)
                return;

            float dist = Mathf.Sqrt(distSq);
            float fullRange = Mathf.Clamp(maxRange * 0.12f, 2f, 6f);
            float t = dist <= fullRange ? 0f : (dist - fullRange) / (maxRange - fullRange);
            float u = 1f - t;
            float smooth = u * u * (3f - 2f * u);
            float atten = 0.6f * smooth + 0.4f * smooth * smooth;
            float finalVol = baseVol * atten;
            if (finalVol < MinAudibleVolume)
                return;

            float pan = 0f;
            if (dist > 0.001f)
            {
                Vector3 right = cam != null ? cam.transform.right : Vector3.right;
                float rx = right.x;
                float rz = right.z;
                float rLenSq = rx * rx + rz * rz;
                if (rLenSq > 0.0001f)
                {
                    float inv = 1f / Mathf.Sqrt(rLenSq);
                    rx *= inv;
                    rz *= inv;
                }
                else
                {
                    rx = 1f;
                    rz = 0f;
                }
                float side = dx * rx + dz * rz;
                pan = Mathf.Clamp((side / (dist + PanSoftness)) * MaxPan, -MaxPan, MaxPan);
            }

            // Keep near and mid range bright; dull distant sounds progressively.
            float cutoff = 0f;
            if (t > 0.05f)
            {
                float dull = t * t;
                cutoff = HighCutoffHz * Mathf.Pow(LowCutoffHz / HighCutoffHz, dull);
            }

            Instance.PlayInternal(clip, finalVol, RandomPitch(pitchJitter), pan, cutoff, profile.priority);
        }

        private static SoundProfile GetProfile(string key)
        {
            return Profiles.TryGetValue(key, out SoundProfile profile) ? profile : DefaultProfile;
        }

        private static float RandomPitch(float pitchJitter)
        {
            float jitter = Mathf.Max(0f, pitchJitter);
            return Mathf.Max(0.1f, Random.Range(1f - jitter, 1f + jitter));
        }

        private Camera GetCamera()
        {
            if (_cachedCam == null || !_cachedCam.isActiveAndEnabled)
                _cachedCam = Camera.main;
            return _cachedCam;
        }

        private void PlayInternal(AudioClip clip, float volume, float pitch, float pan, float lowPassCutoff, int priority)
        {
            if (_pool == null)
                return;

            int idx = AcquireVoice(priority);
            if (idx < 0)
                return;

            ref Voice v = ref _pool[idx];
            v.source.Stop();
            v.source.clip = clip;
            v.source.volume = volume;
            v.source.pitch = pitch;
            v.source.panStereo = pan;

            if (lowPassCutoff > 0f)
            {
                v.lowPass.cutoffFrequency = lowPassCutoff;
                v.lowPass.enabled = true;
            }
            else
            {
                v.lowPass.enabled = false;
            }

            v.source.Play();
            v.audibleVolume = volume;
            v.priority = priority;
            v.playOrder = ++_playSeq;
            v.endsAt = Time.unscaledTime + clip.length / pitch;
        }

        private int AcquireVoice(int incomingPriority)
        {
            float now = Time.unscaledTime;
            int bestIdx = -1;
            int bestPriority = int.MaxValue;
            float bestVolume = float.MaxValue;
            int bestOrder = int.MaxValue;

            for (int i = 0; i < _pool.Length; i++)
            {
                ref Voice v = ref _pool[i];
                if (v.source == null)
                    continue;

                if (!v.source.isPlaying && now >= v.endsAt)
                    return i;

                // Higher-priority voices (e.g. explosions) cannot be cut off by smaller sounds.
                if (v.priority > incomingPriority)
                    continue;

                bool better = bestIdx < 0
                    || v.priority < bestPriority
                    || (v.priority == bestPriority && (v.audibleVolume < bestVolume - 0.02f
                        || (Mathf.Abs(v.audibleVolume - bestVolume) <= 0.02f && v.playOrder < bestOrder)));

                if (better)
                {
                    bestIdx = i;
                    bestPriority = v.priority;
                    bestVolume = v.audibleVolume;
                    bestOrder = v.playOrder;
                }
            }

            return bestIdx;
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

        /// <summary>Gunshot in three layers: the crack, the punch of the charge and the echo that rolls off.</summary>
        private AudioClip MakeShot(string name, float duration, float crack, float punch, float gain)
        {
            int count = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[count];
            float bright = 0f, echo = 0f, phase = 0f, a = Mathf.Clamp01(crack / (crack + SampleRate / (2f * Mathf.PI)));
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count, sec = i / (float)SampleRate, n = Random.Range(-1f, 1f);
                bright += a * (n - bright);
                echo += 0.08f * (n - echo);
                phase += 2f * Mathf.PI * punch * (1f + 1.6f * Mathf.Exp(-sec * 60f)) / SampleRate;
                float v = bright * 2.1f * Mathf.Exp(-sec * 55f) + Mathf.Sin(phase) * 0.95f * Mathf.Exp(-t * 5f) + echo * 1.9f * Mathf.Exp(-t * 3.6f);
                data[i] = (float)System.Math.Tanh(v * 1.4f) * gain * Mathf.Clamp01((1f - t) * 10f);
            }
            AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>A rifle bolt: two metallic clacks, back and forward.</summary>
        private AudioClip MakeClack(string name, float duration, float gain)
        {
            int count = Mathf.CeilToInt(SampleRate * duration);
            float[] data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate, v = 0f;
                for (int k = 0; k < 2; k++)
                {
                    float s = sec - k * duration * 0.55f;
                    if (s < 0f) continue;
                    v += (Mathf.Sin(s * 2f * Mathf.PI * (k == 0 ? 1650f : 1250f)) * 0.5f + Random.Range(-1f, 1f) * 0.7f) * Mathf.Exp(-s * 95f);
                }
                data[i] = v * gain;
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
