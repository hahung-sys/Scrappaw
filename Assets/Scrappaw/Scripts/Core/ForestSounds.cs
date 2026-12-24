using UnityEngine;

namespace Scrappaw.Core
{
    /// <summary>
    /// Procedural forest sound effects and seamless 8-second ambience loops computed from fixed seeds.
    /// </summary>
    public static class ForestSounds
    {
        private const int SampleRate = 22050;
        private const float TwoPi = 2f * Mathf.PI;

        /// <summary>Dry branch snapping under a paw: 0.16 s with three sharp wood cracks.</summary>
        public static AudioClip Twig()
        {
            int count = Mathf.RoundToInt(SampleRate * 0.16f);
            float[] data = new float[count];
            var rng = new System.Random(101);

            float[] times = { 0.006f, 0.038f, 0.084f };
            float[] gains = { 0.58f, 1.00f, 0.66f };
            float[] freqs = { 1380f, 980f, 1620f };
            float[] decays = { 175f, 120f, 160f };

            float lp = 0f, hpPrev = 0f;
            float aHi = Alpha(3200f), aLo = Alpha(650f);

            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate;
                float n = NextSigned(rng);
                lp += aHi * (n - lp);
                hpPrev += aLo * (lp - hpPrev);
                float bp = lp - hpPrev;

                float v = 0f;
                for (int c = 0; c < times.Length; c++)
                {
                    float s = sec - times[c];
                    if (s < 0f) continue;

                    float snapEnv = Mathf.Exp(-s * decays[c]);
                    float crack = bp * 2.1f * Mathf.Exp(-s * (decays[c] * 1.35f));
                    float wood = (Mathf.Sin(TwoPi * freqs[c] * s) * 0.55f
                                + Mathf.Sin(TwoPi * (freqs[c] * 1.73f) * s) * 0.30f)
                                * Mathf.Exp(-s * (decays[c] * 0.85f));
                    float click = (s < 0.0025f ? (1f - s / 0.0025f) * n * 0.8f : 0f);
                    v += (crack + wood + click) * snapEnv * gains[c];
                }

                // Subtle dry splinter rustle after the main snap.
                float tailEnv = Mathf.Exp(-sec * 24f) * Mathf.Clamp01(sec * 80f);
                v += bp * 0.16f * tailEnv;

                data[i] = Tanh(v * 1.25f);
            }

            return FinishOneShot("twig", data, 0.68f, 0.001f, 0.022f);
        }

        /// <summary>Paw stepping into shallow water: 0.28 s, soft and bubbly.</summary>
        public static AudioClip Splash()
        {
            int count = Mathf.RoundToInt(SampleRate * 0.28f);
            float[] data = new float[count];
            var rng = new System.Random(202);

            float lpWash = 0f, lpCut = 0f, lpThud = 0f;
            float aWash = Alpha(1950f), aCut = Alpha(340f), aThud = Alpha(260f);

            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate;
                float t = i / (float)count;
                float n = NextSigned(rng);

                lpWash += aWash * (n - lpWash);
                lpCut += aCut * (lpWash - lpCut);
                float waterWash = lpWash - lpCut;

                lpThud += aThud * (n - lpThud);

                float attack = Mathf.Clamp01(sec / 0.018f);
                float washEnv = attack * Mathf.Exp(-sec * 11.5f) * (1f - t * 0.4f);
                float thudEnv = attack * Mathf.Exp(-sec * 26f);
                float thud = Mathf.Sin(TwoPi * Mathf.Lerp(185f, 95f, Mathf.Clamp01(sec / 0.07f)) * sec) * 0.32f;

                data[i] = waterWash * washEnv * 1.15f + (lpThud * 0.9f + thud) * thudEnv * 0.65f;
            }

            // Rising-pitch water bubbles scattered through the splash.
            const int bubbleCount = 13;
            for (int b = 0; b < bubbleCount; b++)
            {
                float startSec = 0.012f + b * 0.014f + Range(rng, 0f, 0.016f);
                float durSec = Range(rng, 0.020f, 0.038f);
                float fStart = Range(rng, 440f, 1280f);
                float fEnd = fStart * Range(rng, 1.35f, 1.75f);
                float gain = Range(rng, 0.14f, 0.28f) * Mathf.Exp(-startSec * 4.5f);

                int startIdx = Mathf.RoundToInt(startSec * SampleRate);
                int len = Mathf.RoundToInt(durSec * SampleRate);
                float phase = 0f;

                for (int j = 0; j < len; j++)
                {
                    int idx = startIdx + j;
                    if (idx >= count) break;
                    float u = j / (float)len;
                    float freq = Mathf.Lerp(fStart, fEnd, u * u);
                    phase += TwoPi * freq / SampleRate;
                    float env = Mathf.Sin(Mathf.PI * u) * Mathf.Exp(-u * 2.2f);
                    data[idx] += Mathf.Sin(phase) * env * gain;
                }
            }

            return FinishOneShot("splash", data, 0.62f, 0.004f, 0.035f);
        }

        /// <summary>Hammer striking a nail into wood: 0.22 s, solid knock plus short metallic ring.</summary>
        public static AudioClip Hammer()
        {
            int count = Mathf.RoundToInt(SampleRate * 0.22f);
            float[] data = new float[count];
            var rng = new System.Random(303);

            float lpWood = 0f, lpClick = 0f;
            float aWood = Alpha(820f), aClick = Alpha(4800f);
            float knockPhase = 0f;

            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate;
                float n = NextSigned(rng);

                lpWood += aWood * (n - lpWood);
                lpClick += aClick * (n - lpClick);

                float knockFreq = 250f + 160f * Mathf.Exp(-sec * 90f);
                knockPhase += TwoPi * knockFreq / SampleRate;

                float click = lpClick * Mathf.Exp(-sec * 220f) * 0.95f;
                float woodBody = (Mathf.Sin(knockPhase) * 0.85f
                                + Mathf.Sin(TwoPi * 545f * sec) * 0.35f
                                + lpWood * 0.75f) * Mathf.Exp(-sec * 38f);

                // Short bright metallic nail ring.
                float ring = Mathf.Sin(TwoPi * 2190f * sec) * Mathf.Exp(-sec * 25f) * 0.44f
                           + Mathf.Sin(TwoPi * 3420f * sec) * Mathf.Exp(-sec * 31f) * 0.30f
                           + Mathf.Sin(TwoPi * 4910f * sec) * Mathf.Exp(-sec * 40f) * 0.18f;

                data[i] = Tanh((click + woodBody + ring) * 1.15f);
            }

            return FinishOneShot("hammer", data, 0.72f, 0.0008f, 0.032f);
        }

        /// <summary>Steel trap snapping shut: 0.35 s, hard metallic double clack with ringing.</summary>
        public static AudioClip TrapSnap()
        {
            int count = Mathf.RoundToInt(SampleRate * 0.35f);
            float[] data = new float[count];
            var rng = new System.Random(404);

            float lpMetal = 0f, lpLow = 0f;
            float aMetal = Alpha(5400f), aLow = Alpha(420f);

            float[] ringFreqs = { 1140f, 1865f, 2730f, 3890f, 5180f };
            float[] ringDecays = { 11.5f, 14.5f, 19.0f, 25.0f, 34.0f };
            float[] ringAmps = { 0.34f, 0.38f, 0.28f, 0.20f, 0.13f };

            const float clack1At = 0.004f;
            const float clack2At = 0.048f;

            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate;
                float n = NextSigned(rng);

                lpMetal += aMetal * (n - lpMetal);
                lpLow += aLow * (n - lpLow);
                float hiMetal = lpMetal - lpLow;

                float v = 0f;

                // First clack: latch release and spring strike.
                float s1 = sec - clack1At;
                if (s1 >= 0f)
                {
                    float impact1 = (hiMetal * 1.5f + Mathf.Sin(TwoPi * 310f * s1) * 0.45f) * Mathf.Exp(-s1 * 135f);
                    float ping1 = (Mathf.Sin(TwoPi * 1640f * s1) * 0.4f + Mathf.Sin(TwoPi * 2980f * s1) * 0.25f)
                                * Mathf.Exp(-s1 * 42f);
                    v += (impact1 + ping1) * 0.68f;
                }

                // Second clack: heavy steel jaws slamming shut with ringing.
                float s2 = sec - clack2At;
                if (s2 >= 0f)
                {
                    float slam = hiMetal * 2.1f * Mathf.Exp(-s2 * 95f)
                               + (lpLow * 1.4f + Mathf.Sin(TwoPi * (175f + 90f * Mathf.Exp(-s2 * 70f)) * s2) * 0.85f)
                                 * Mathf.Exp(-s2 * 45f);

                    float ring = 0f;
                    for (int r = 0; r < ringFreqs.Length; r++)
                        ring += Mathf.Sin(TwoPi * ringFreqs[r] * s2) * Mathf.Exp(-s2 * ringDecays[r]) * ringAmps[r];

                    float shimmer = 0.88f + 0.12f * Mathf.Sin(TwoPi * 29f * s2);
                    v += slam + ring * shimmer;
                }

                data[i] = Tanh(v * 1.35f);
            }

            return FinishOneShot("trap_snap", data, 0.76f, 0.001f, 0.045f);
        }

        /// <summary>Radio tower transmitting: 1.4 s, friendly warbling data tones over a warm hum.</summary>
        public static AudioClip Signal()
        {
            int count = Mathf.RoundToInt(SampleRate * 1.4f);
            float[] data = new float[count];
            var rng = new System.Random(505);

            // Friendly pentatonic carrier pitches for data symbols.
            float[] palette = { 523.25f, 587.33f, 659.25f, 783.99f, 880.00f, 1046.50f };
            const int symbolCount = 15;
            float[] symFreq = new float[symbolCount];
            float[] symRate = new float[symbolCount];
            float[] symDepth = new float[symbolCount];
            for (int k = 0; k < symbolCount; k++)
            {
                symFreq[k] = palette[rng.Next(palette.Length)];
                symRate[k] = Range(rng, 16f, 26f);
                symDepth[k] = Range(rng, 10f, 24f);
            }

            float lpAir = 0f;
            float aAir = Alpha(1100f);
            float dataPhase = 0f;
            float humPhase = 0f;

            const float startTone = 0.08f;
            const float endTone = 1.28f;
            float symDur = (endTone - startTone) / symbolCount;

            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate;
                float n = NextSigned(rng);
                lpAir += aAir * (n - lpAir);

                // Warm transmission hum and gentle radio air.
                float bedEnv = Mathf.Clamp01(sec / 0.09f) * Mathf.Clamp01((1.4f - sec) / 0.14f);
                float humBreath = 0.88f + 0.12f * Mathf.Sin(TwoPi * 3.5f * sec);
                humPhase += TwoPi * 110f / SampleRate;
                float hum = (Mathf.Sin(humPhase) * 0.24f + Mathf.Sin(humPhase * 2f) * 0.09f) * humBreath;
                float air = lpAir * 0.05f;

                // Warbling smooth data tones.
                float tone = 0f;
                if (sec >= startTone && sec < endTone)
                {
                    float rel = sec - startTone;
                    int idx = Mathf.Min((int)(rel / symDur), symbolCount - 1);
                    float localU = (rel - idx * symDur) / symDur;

                    float nextFreq = symFreq[Mathf.Min(idx + 1, symbolCount - 1)];
                    float baseFreq = localU > 0.82f
                        ? Mathf.Lerp(symFreq[idx], nextFreq, (localU - 0.82f) / 0.18f)
                        : symFreq[idx];

                    float warble = Mathf.Sin(TwoPi * symRate[idx] * sec) * symDepth[idx];
                    dataPhase += TwoPi * (baseFreq + warble) / SampleRate;

                    float symEnv = Mathf.Sin(Mathf.PI * Mathf.Clamp01(localU));
                    symEnv = Mathf.Sqrt(symEnv);
                    tone = (Mathf.Sin(dataPhase) * 0.62f + Mathf.Sin(dataPhase * 2f) * 0.08f) * symEnv;
                }

                data[i] = (hum + air + tone) * bedEnv;
            }

            return FinishOneShot("signal", data, 0.62f, 0.015f, 0.10f);
        }

        /// <summary>Wild beast attack growl: 0.5 s, low and rough with rising pitch.</summary>
        public static AudioClip Growl()
        {
            int count = Mathf.RoundToInt(SampleRate * 0.5f);
            float[] data = new float[count];
            var rng = new System.Random(606);

            float phase = 0f, raspPhase = 0f;
            float lpBreath = 0f, hpBreath = 0f, lpFormant = 0f, hpFormant = 0f;
            float aBreathHi = Alpha(1150f), aBreathLo = Alpha(260f);
            float aFormHi = Alpha(680f), aFormLo = Alpha(160f);

            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate;
                float t = i / (float)count;
                float n = NextSigned(rng);

                // Rising menacing pitch with slight organic pitch jitter.
                float wobble = Mathf.Sin(TwoPi * 13f * sec) * 4.5f;
                float f0 = Mathf.Lerp(76f, 168f, t * t * 0.65f + t * 0.35f) + wobble;
                phase += TwoPi * f0 / SampleRate;

                float raspRate = Mathf.Lerp(26f, 38f, t);
                raspPhase += TwoPi * raspRate / SampleRate;
                float rattle = 0.62f + 0.38f * Mathf.Sin(raspPhase);

                // Rough glottal wave through soft waveshaping and chest formant.
                float rawVoice = Mathf.Sin(phase) * 0.90f
                               + Mathf.Sin(phase * 2f + 0.3f) * 0.62f
                               + Mathf.Sin(phase * 3f + 0.8f) * 0.44f
                               + Mathf.Sin(phase * 4f + 1.1f) * 0.24f;
                float roughVoice = Tanh(rawVoice * 1.85f) * rattle;

                lpFormant += aFormHi * (roughVoice - lpFormant);
                hpFormant += aFormLo * (lpFormant - hpFormant);
                float chest = roughVoice * 0.45f + (lpFormant - hpFormant) * 1.15f;

                lpBreath += aBreathHi * (n - lpBreath);
                hpBreath += aBreathLo * (lpBreath - hpBreath);
                float breath = (lpBreath - hpBreath) * (0.45f + 0.55f * rattle);

                float attack = Mathf.Clamp01(sec / 0.065f);
                float release = Mathf.Clamp01((0.5f - sec) / 0.095f);
                float env = attack * attack * release * (0.78f + 0.22f * Mathf.Sin(Mathf.PI * t));

                data[i] = Tanh((chest + breath * 0.65f) * env * 1.2f);
            }

            return FinishOneShot("growl", data, 0.74f, 0.008f, 0.045f);
        }

        /// <summary>Wild beast calling the pack: 0.3 s, hoarse bark.</summary>
        public static AudioClip Bark()
        {
            int count = Mathf.RoundToInt(SampleRate * 0.3f);
            float[] data = new float[count];
            var rng = new System.Random(707);

            float phase = 0f, raspPhase = 0f;
            float lpNoise = 0f, hpNoise = 0f;
            float aHi = Alpha(1750f), aLo = Alpha(420f);

            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate;
                float t = i / (float)count;
                float n = NextSigned(rng);

                // Quick upward pitch kick into a falling hoarse yelp.
                float f0 = t < 0.22f
                    ? Mathf.Lerp(145f, 295f, t / 0.22f)
                    : Mathf.Lerp(295f, 128f, Mathf.Pow((t - 0.22f) / 0.78f, 0.85f));
                phase += TwoPi * f0 / SampleRate;
                raspPhase += TwoPi * 36f / SampleRate;

                float rasp = 0.68f + 0.32f * Mathf.Sin(raspPhase);
                float glottal = Mathf.Sin(phase) * 0.85f
                              + Mathf.Sin(phase * 2f + 0.5f) * 0.58f
                              + Mathf.Sin(phase * 3f + 1.0f) * 0.42f
                              + Mathf.Sin(phase * 5f) * 0.18f;
                float voice = Tanh(glottal * 1.75f) * rasp;

                lpNoise += aHi * (n - lpNoise);
                hpNoise += aLo * (lpNoise - hpNoise);
                float hoarseAir = (lpNoise - hpNoise) * (0.65f + 0.35f * rasp);

                float attack = Mathf.Clamp01(sec / 0.014f);
                float decay = Mathf.Exp(-Mathf.Max(0f, sec - 0.045f) * 10.5f);
                float env = attack * decay;

                data[i] = Tanh((voice * 0.82f + hoarseAir * 0.95f) * env * 1.25f);
            }

            return FinishOneShot("bark", data, 0.72f, 0.003f, 0.035f);
        }

        /// <summary>Daytime forest ambience: 8 s seamless loop of soft wind in leaves and distant birds.</summary>
        public static AudioClip DayWoods()
        {
            const int length = SampleRate * 8;
            var rng = new System.Random(808);

            float[] noise = new float[length];
            for (int i = 0; i < length; i++) noise[i] = NextSigned(rng);

            float[] data = new float[length];
            float lpLow = 0f, lpLeaf = 0f, lpCut = 0f;
            float aLow = Alpha(230f), aLeaf = Alpha(2600f), aCut = Alpha(820f);

            // Two passes warm up every filter state so the end wraps cleanly into sample 0.
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < length; i++)
                {
                    float n = noise[i];
                    lpLow += aLow * (n - lpLow);
                    lpLeaf += aLeaf * (n - lpLeaf);
                    lpCut += aCut * (lpLeaf - lpCut);
                    float leaves = lpLeaf - lpCut;

                    // Exact integer cycles over the 8-second loop keep wind swells seamless.
                    float u = i / (float)length;
                    float breeze = 0.60f + 0.24f * Mathf.Sin(TwoPi * 1f * u + 0.4f)
                                         + 0.12f * Mathf.Sin(TwoPi * 2f * u + 2.1f)
                                         + 0.06f * Mathf.Sin(TwoPi * 3f * u + 1.0f);
                    float rustle = 0.52f + 0.30f * Mathf.Sin(TwoPi * 2f * u + 0.9f)
                                         + 0.18f * Mathf.Sin(TwoPi * 5f * u + 3.4f);

                    data[i] = lpLow * 0.72f * breeze + leaves * 0.44f * rustle;
                }
            }

            // A few distant birds at irregular times, wrapped modulo length.
            float[] birdTimes = { 0.85f, 2.55f, 4.18f, 6.20f, 7.52f };
            int[] birdNotes = { 2, 3, 2, 3, 2 };

            for (int b = 0; b < birdTimes.Length; b++)
            {
                float cursorSec = birdTimes[b];
                float baseFreq = Range(rng, 2250f, 3450f);
                float birdGain = Range(rng, 0.10f, 0.16f);

                for (int k = 0; k < birdNotes[b]; k++)
                {
                    float dur = Range(rng, 0.065f, 0.105f);
                    float f0 = baseFreq * Range(rng, 0.90f, 1.12f);
                    float f1 = f0 * (k % 2 == 0 ? Range(rng, 1.12f, 1.28f) : Range(rng, 0.78f, 0.90f));
                    int startIdx = Mathf.RoundToInt(cursorSec * SampleRate);
                    int noteLen = Mathf.RoundToInt(dur * SampleRate);
                    int echoOffset = Mathf.RoundToInt(0.055f * SampleRate);

                    float phase = 0f;
                    for (int j = 0; j < noteLen; j++)
                    {
                        float u = j / (float)noteLen;
                        float freq = Mathf.Lerp(f0, f1, Mathf.Sin(Mathf.PI * 0.5f * u));
                        phase += TwoPi * freq / SampleRate;
                        float env = Mathf.Sin(Mathf.PI * u);
                        env *= env;
                        float s = (Mathf.Sin(phase) * 0.90f + Mathf.Sin(phase * 2f) * 0.10f) * env * birdGain;

                        data[(startIdx + j) % length] += s;
                        data[(startIdx + echoOffset + j) % length] += s * 0.24f;
                    }

                    cursorSec += dur + Range(rng, 0.045f, 0.095f);
                }
            }

            return FinishLoop("day_woods", data, 0.35f);
        }

        /// <summary>Nighttime forest ambience: 8 s seamless loop of two cricket layers and one far owl.</summary>
        public static AudioClip NightWoods()
        {
            const int length = SampleRate * 8;
            var rng = new System.Random(909);

            float[] noise = new float[length];
            for (int i = 0; i < length; i++) noise[i] = NextSigned(rng);

            float[] data = new float[length];
            float lpNight = 0f;
            float aNight = Alpha(190f);

            // Warm up quiet night air bed across two passes for a seamless wrap.
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < length; i++)
                {
                    lpNight += aNight * (noise[i] - lpNight);
                    float swell = 0.78f + 0.22f * Mathf.Sin(TwoPi * i / (float)length);
                    data[i] = lpNight * 0.10f * swell;
                }
            }

            // Cricket layer 1: closer rhythmic trills around ~4.1 kHz.
            const int nearChirps = 11;
            for (int c = 0; c < nearChirps; c++)
            {
                float startSec = (c + Range(rng, -0.08f, 0.08f)) * (8f / nearChirps);
                if (startSec < 0f) startSec += 8f;
                int pulses = 3 + (c % 2);
                float carrier = 4110f + Range(rng, -40f, 40f);
                float gain = Range(rng, 0.16f, 0.22f);
                AddCricketChirp(data, length, startSec, pulses, 0.022f, 0.036f, carrier, 34f, gain);
            }

            // Cricket layer 2: farther softer chorus around ~5.0 kHz.
            const int farChirps = 19;
            for (int c = 0; c < farChirps; c++)
            {
                float startSec = (c + 0.35f + Range(rng, -0.10f, 0.10f)) * (8f / farChirps);
                if (startSec < 0f) startSec += 8f;
                int pulses = 3;
                float carrier = 4960f + Range(rng, -55f, 55f);
                float gain = Range(rng, 0.07f, 0.11f);
                AddCricketChirp(data, length, startSec, pulses, 0.017f, 0.028f, carrier, 46f, gain);
            }

            // Distant owl calling once ("hoo... hoo-hoooo").
            float[] hootStarts = { 3.15f, 3.58f, 3.84f };
            float[] hootDurs = { 0.22f, 0.16f, 0.56f };
            float[] hootF0 = { 368f, 354f, 362f };
            float[] hootF1 = { 332f, 326f, 298f };
            float[] hootGains = { 0.15f, 0.12f, 0.18f };
            int owlEcho = Mathf.RoundToInt(0.075f * SampleRate);

            for (int h = 0; h < hootStarts.Length; h++)
            {
                int startIdx = Mathf.RoundToInt(hootStarts[h] * SampleRate);
                int len = Mathf.RoundToInt(hootDurs[h] * SampleRate);
                float phase = 0f;

                for (int j = 0; j < len; j++)
                {
                    float u = j / (float)len;
                    float freq = Mathf.Lerp(hootF0[h], hootF1[h], u * u);
                    phase += TwoPi * freq / SampleRate;
                    float env = Mathf.Pow(Mathf.Sin(Mathf.PI * u), 1.3f);
                    float s = (Mathf.Sin(phase) * 0.92f + Mathf.Sin(phase * 2f) * 0.08f) * env * hootGains[h];

                    data[(startIdx + j) % length] += s;
                    data[(startIdx + owlEcho + j) % length] += s * 0.24f;
                }
            }

            return FinishLoop("night_woods", data, 0.35f);
        }

        private static void AddCricketChirp(
            float[] data, int length, float startSec, int pulses,
            float pulseDur, float strideSec, float carrierHz, float beatHz, float gain)
        {
            int pulseLen = Mathf.RoundToInt(pulseDur * SampleRate);
            for (int p = 0; p < pulses; p++)
            {
                int startIdx = Mathf.RoundToInt((startSec + p * strideSec) * SampleRate);
                float pulseScale = p == 0 ? 0.85f : (p == pulses - 1 ? 0.78f : 1f);

                for (int j = 0; j < pulseLen; j++)
                {
                    float u = j / (float)pulseLen;
                    float sec = j / (float)SampleRate;
                    float env = Mathf.Sin(Mathf.PI * u);
                    env *= env;
                    float tone = Mathf.Sin(TwoPi * carrierHz * sec) * 0.65f
                               + Mathf.Sin(TwoPi * (carrierHz + beatHz) * sec) * 0.35f;
                    data[(startIdx + j) % length] += tone * env * gain * pulseScale;
                }
            }
        }

        private static AudioClip FinishOneShot(string name, float[] data, float targetPeak, float fadeInSec, float fadeOutSec)
        {
            int n = data.Length;

            int fadeIn = Mathf.Min(Mathf.RoundToInt(fadeInSec * SampleRate), n / 4);
            for (int i = 0; i < fadeIn; i++)
            {
                float u = i / (float)fadeIn;
                data[i] *= u * u;
            }

            int silence = Mathf.Min(Mathf.RoundToInt(0.002f * SampleRate), n / 8);
            int fadeOut = Mathf.Min(Mathf.RoundToInt(fadeOutSec * SampleRate), n - silence);
            int fadeStart = n - silence - fadeOut;

            for (int i = 0; i < fadeOut; i++)
            {
                float u = (i + 1f) / (fadeOut + 1f);
                data[fadeStart + i] *= 0.5f * (1f + Mathf.Cos(Mathf.PI * u));
            }
            for (int i = n - silence; i < n; i++)
                data[i] = 0f;

            Normalize(data, targetPeak);
            AudioClip clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip FinishLoop(string name, float[] data, float targetPeak)
        {
            int n = data.Length;
            double sum = 0.0;
            for (int i = 0; i < n; i++) sum += data[i];
            float mean = (float)(sum / n);
            for (int i = 0; i < n; i++) data[i] -= mean;

            Normalize(data, targetPeak);
            AudioClip clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static void Normalize(float[] data, float targetPeak)
        {
            float peak = 0f;
            for (int i = 0; i < data.Length; i++)
            {
                float a = Mathf.Abs(data[i]);
                if (a > peak) peak = a;
            }
            if (peak <= 1e-6f) return;

            float scale = targetPeak / peak;
            for (int i = 0; i < data.Length; i++)
                data[i] *= scale;
        }

        private static float Alpha(float cutoffHz)
        {
            float rc = 1f / (TwoPi * cutoffHz);
            float dt = 1f / SampleRate;
            return dt / (rc + dt);
        }

        private static float NextSigned(System.Random rng) => (float)rng.NextDouble() * 2f - 1f;

        private static float Range(System.Random rng, float min, float max) => min + (float)rng.NextDouble() * (max - min);

        private static float Tanh(float x) => (float)System.Math.Tanh(x);
    }
}
