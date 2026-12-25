using UnityEngine;

namespace Scrappaw.Core
{
    /// <summary>
    /// Additional procedural forest, weather, boss, and cellar sounds computed from fixed seeds.
    /// </summary>
    public static class ForestSounds2
    {
        private const int SampleRate = 22050;
        private const float TwoPi = 2f * Mathf.PI;

        /// <summary>Startled flock of crows: 1.5 s with frantic wingbeats and 5 overlapping hoarse caws.</summary>
        public static AudioClip Crows()
        {
            int count = Mathf.RoundToInt(SampleRate * 1.5f);
            float[] data = new float[count];
            var rng = new System.Random(1101);

            // Dense wingbeats at the start as the flock bursts upward.
            float[] flapTimes = { 0.015f, 0.058f, 0.104f, 0.154f, 0.212f, 0.278f, 0.354f, 0.446f, 0.560f };
            float aFlapHi = Alpha(920f), aFlapLo = Alpha(170f), aThump = Alpha(210f);

            for (int f = 0; f < flapTimes.Length; f++)
            {
                float dur = Range(rng, 0.068f, 0.095f);
                float gain = Mathf.Lerp(0.82f, 0.26f, f / (float)(flapTimes.Length - 1)) * Range(rng, 0.85f, 1.15f);
                int startIdx = Mathf.RoundToInt(flapTimes[f] * SampleRate);
                int len = Mathf.RoundToInt(dur * SampleRate);
                float lpHi = 0f, lpLo = 0f, lpTh = 0f;

                for (int j = 0; j < len; j++)
                {
                    int idx = startIdx + j;
                    if (idx >= count) break;

                    float u = j / (float)len;
                    float n = NextSigned(rng);
                    lpHi += aFlapHi * (n - lpHi);
                    lpLo += aFlapLo * (lpHi - lpLo);
                    lpTh += aThump * (n - lpTh);

                    float env = Mathf.Sin(Mathf.PI * u);
                    env *= env;
                    float puff = (lpHi - lpLo) * 1.35f + lpTh * 1.15f;
                    data[idx] += puff * env * gain;
                }
            }

            // Five overlapping hoarse crow caws with varied pitch and rasp.
            float[] cawTimes = { 0.09f, 0.25f, 0.47f, 0.71f, 1.00f };
            float[] cawDurs = { 0.26f, 0.30f, 0.25f, 0.32f, 0.29f };
            float[] cawPitch = { 340f, 395f, 315f, 368f, 325f };
            float[] cawGains = { 0.92f, 0.84f, 0.95f, 0.78f, 0.64f };

            float aFormHi = Alpha(2350f), aFormLo = Alpha(860f);
            float aAirHi = Alpha(2900f), aAirLo = Alpha(1050f);

            for (int c = 0; c < cawTimes.Length; c++)
            {
                int startIdx = Mathf.RoundToInt(cawTimes[c] * SampleRate);
                int len = Mathf.RoundToInt(cawDurs[c] * SampleRate);
                float phase = 0f, raspPhase = 0f;
                float lpForm = 0f, hpForm = 0f, lpAir = 0f, hpAir = 0f;
                float fBase = cawPitch[c];
                float raspHz = Range(rng, 46f, 62f);

                for (int j = 0; j < len; j++)
                {
                    int idx = startIdx + j;
                    if (idx >= count) break;

                    float u = j / (float)len;
                    float n = NextSigned(rng);

                    // Slight sharp upward onset followed by a harsh drooping tail.
                    float pitchCurve = u < 0.18f
                        ? Mathf.Lerp(0.88f, 1.14f, u / 0.18f)
                        : Mathf.Lerp(1.14f, 0.82f, (u - 0.18f) / 0.82f);
                    float f0 = fBase * pitchCurve + Mathf.Sin(TwoPi * 19f * u) * 7f;
                    phase += TwoPi * f0 / SampleRate;
                    raspPhase += TwoPi * raspHz / SampleRate;

                    float rattle = 0.56f + 0.44f * Mathf.Sin(raspPhase);
                    float glottal = Mathf.Sin(phase) * 0.78f
                                  + Mathf.Sin(phase * 2f + 0.4f) * 0.66f
                                  + Mathf.Sin(phase * 3f + 0.9f) * 0.58f
                                  + Mathf.Sin(phase * 4f + 1.3f) * 0.44f
                                  + Mathf.Sin(phase * 5f + 0.2f) * 0.30f
                                  + Mathf.Sin(phase * 6f + 0.7f) * 0.18f;
                    float harsh = Tanh(glottal * 2.1f) * rattle;

                    lpForm += aFormHi * (harsh - lpForm);
                    hpForm += aFormLo * (lpForm - hpForm);
                    float nasal = (lpForm - hpForm) * 1.45f + harsh * 0.32f;

                    lpAir += aAirHi * (n - lpAir);
                    hpAir += aAirLo * (lpAir - hpAir);
                    float raspAir = (lpAir - hpAir) * (0.45f + 0.55f * rattle);

                    float attack = Mathf.Clamp01(u / 0.10f);
                    float release = Mathf.Clamp01((1f - u) / 0.24f);
                    float env = attack * release * (0.82f + 0.18f * Mathf.Sin(Mathf.PI * u));

                    data[idx] += Tanh((nasal + raspAir * 0.65f) * 1.15f) * env * cawGains[c];
                }
            }

            for (int i = 0; i < count; i++)
                data[i] = Tanh(data[i] * 1.1f);

            return FinishOneShot("crows", data, 0.68f, 0.004f, 0.075f);
        }

        /// <summary>String of tin cans rattling: 1.0 s with 9 hollow metallic clanks thinning out.</summary>
        public static AudioClip Cans()
        {
            int count = Mathf.RoundToInt(SampleRate * 1.0f);
            float[] data = new float[count];
            var rng = new System.Random(1202);

            float[] hitTimes = { 0.008f, 0.044f, 0.088f, 0.146f, 0.218f, 0.308f, 0.422f, 0.568f, 0.755f };
            float[] hitFreqs = { 940f, 1340f, 760f, 1180f, 845f, 1460f, 705f, 1110f, 880f };
            float[] hitGains = { 0.96f, 0.88f, 1.00f, 0.82f, 0.78f, 0.66f, 0.62f, 0.48f, 0.36f };

            // Inharmonic hollow tin-cylinder modal ratios.
            float[] modeRatios = { 1.00f, 1.57f, 2.29f, 3.16f, 4.38f };
            float[] modeAmps = { 0.46f, 0.38f, 0.30f, 0.21f, 0.13f };
            float[] modeDecays = { 14.5f, 19.0f, 26.5f, 36.0f, 48.0f };

            float aHi = Alpha(6200f), aLo = Alpha(1100f);

            for (int h = 0; h < hitTimes.Length; h++)
            {
                int startIdx = Mathf.RoundToInt(hitTimes[h] * SampleRate);
                float baseHz = hitFreqs[h];
                float beatHz = Range(rng, 22f, 39f);
                float gain = hitGains[h];
                float lpHi = 0f, lpLo = 0f;

                int ringLen = Mathf.Min(count - startIdx, Mathf.RoundToInt(0.32f * SampleRate));
                for (int j = 0; j < ringLen; j++)
                {
                    int idx = startIdx + j;
                    float s = j / (float)SampleRate;
                    float n = NextSigned(rng);

                    lpHi += aHi * (n - lpHi);
                    lpLo += aLo * (lpHi - lpLo);
                    float clink = (lpHi - lpLo) * 1.9f * Mathf.Exp(-s * 165f);

                    float shell = 0f;
                    for (int m = 0; m < modeRatios.Length; m++)
                    {
                        float freq = baseHz * modeRatios[m];
                        if (freq > SampleRate * 0.45f) continue;
                        shell += Mathf.Sin(TwoPi * freq * s) * Mathf.Exp(-s * modeDecays[m]) * modeAmps[m];
                    }

                    // Slight metallic shimmer as the empty can wobbles on the cord.
                    float shimmer = 0.86f + 0.14f * Mathf.Sin(TwoPi * beatHz * s);
                    float hollowKnock = Mathf.Sin(TwoPi * (baseHz * 0.48f) * s) * Mathf.Exp(-s * 42f) * 0.34f;

                    data[idx] += (clink + shell * shimmer + hollowKnock) * gain;
                }
            }

            // Light metallic wire rattle underneath the opening cascade.
            float lpWireHi = 0f, lpWireLo = 0f;
            float aWHi = Alpha(5200f), aWLo = Alpha(2100f);
            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate;
                float n = NextSigned(rng);
                lpWireHi += aWHi * (n - lpWireHi);
                lpWireLo += aWLo * (lpWireHi - lpWireLo);
                float wireEnv = Mathf.Exp(-sec * 5.2f) * Mathf.Clamp01(sec / 0.02f);
                float v = data[i] + (lpWireHi - lpWireLo) * 0.14f * wireEnv;
                data[i] = Tanh(v * 1.25f);
            }

            return FinishOneShot("cans", data, 0.66f, 0.0015f, 0.06f);
        }

        /// <summary>Thunderclap: 2.8 s, sharp tearing crack followed by a long deep rolling rumble.</summary>
        public static AudioClip Thunder()
        {
            int count = Mathf.RoundToInt(SampleRate * 2.8f);
            float[] data = new float[count];
            var rng = new System.Random(1303);

            float[] crackTimes = { 0.012f, 0.048f, 0.096f, 0.165f, 0.255f };
            float[] crackGains = { 1.00f, 0.72f, 0.56f, 0.42f, 0.28f };
            float[] crackDecays = { 46f, 38f, 34f, 28f, 24f };

            float[] rollTimes = { 0.03f, 0.44f, 0.96f, 1.56f };
            float[] rollGains = { 1.00f, 0.78f, 0.54f, 0.34f };
            float[] rollDecays = { 2.1f, 1.9f, 1.8f, 1.6f };

            float lpCrackHi = 0f, lpCrackLo = 0f;
            float lpMid1 = 0f, lpMid2 = 0f;
            float lpSub1 = 0f, lpSub2 = 0f;
            float lpMod = 0f;

            float aCrackHi = Alpha(3400f), aCrackLo = Alpha(460f);
            float aMid = Alpha(175f), aSub = Alpha(68f), aMod = Alpha(5.5f);

            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate;
                float n = NextSigned(rng);
                float nMod = NextSigned(rng);

                lpCrackHi += aCrackHi * (n - lpCrackHi);
                lpCrackLo += aCrackLo * (lpCrackHi - lpCrackLo);
                float crackNoise = lpCrackHi - lpCrackLo;

                lpMid1 += aMid * (n - lpMid1);
                lpMid2 += aMid * (lpMid1 - lpMid2);

                lpSub1 += aSub * (n - lpSub1);
                lpSub2 += aSub * (lpSub1 - lpSub2);

                lpMod += aMod * (nMod - lpMod);
                float turbulence = 0.78f + 0.55f * Mathf.Clamp(lpMod * 2.2f, -0.45f, 0.45f);

                // Jagged tearing crack at the front.
                float crackEnv = 0f;
                for (int c = 0; c < crackTimes.Length; c++)
                {
                    float s = sec - crackTimes[c];
                    if (s >= 0f) crackEnv += Mathf.Exp(-s * crackDecays[c]) * crackGains[c];
                }
                float snapPunch = sec >= 0.012f
                    ? Mathf.Sin(TwoPi * Mathf.Lerp(115f, 44f, Mathf.Clamp01((sec - 0.012f) / 0.14f)) * (sec - 0.012f))
                      * Mathf.Exp(-(sec - 0.012f) * 14f) * 0.55f
                    : 0f;
                float crack = crackNoise * crackEnv * 1.85f + snapPunch;

                // Deep rolling bass thunder with secondary distant swells.
                float rollEnv = 0f;
                for (int r = 0; r < rollTimes.Length; r++)
                {
                    float s = sec - rollTimes[r];
                    if (s < 0f) continue;
                    float attack = Mathf.Clamp01(s / 0.11f);
                    rollEnv += attack * Mathf.Exp(-s * rollDecays[r]) * rollGains[r];
                }

                float rumble = (lpSub2 * 3.8f + lpMid2 * 2.1f) * rollEnv * turbulence;
                data[i] = Tanh((crack + rumble) * 1.15f);
            }

            return FinishOneShot("thunder", data, 0.78f, 0.003f, 0.24f);
        }

        /// <summary>Soft gas or steam hiss: 0.9 s of gentle filtered air escaping.</summary>
        public static AudioClip Hiss()
        {
            int count = Mathf.RoundToInt(SampleRate * 0.9f);
            float[] data = new float[count];
            var rng = new System.Random(1404);

            float lpAir = 0f, hpAir = 0f;
            float lpTop = 0f, hpTop = 0f;
            float lpBody = 0f, hpBody = 0f;
            float lpFlutter = 0f;

            float aAirHi = Alpha(5800f), aAirLo = Alpha(1450f);
            float aTopHi = Alpha(8600f), aTopLo = Alpha(4200f);
            float aBodyHi = Alpha(1350f), aBodyLo = Alpha(520f);
            float aFlutter = Alpha(14f);

            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate;
                float n = NextSigned(rng);
                float nF = NextSigned(rng);

                lpAir += aAirHi * (n - lpAir);
                hpAir += aAirLo * (lpAir - hpAir);
                float midHiss = lpAir - hpAir;

                lpTop += aTopHi * (n - lpTop);
                hpTop += aTopLo * (lpTop - hpTop);
                float topSibilance = lpTop - hpTop;

                lpBody += aBodyHi * (n - lpBody);
                hpBody += aBodyLo * (lpBody - hpBody);
                float softBody = lpBody - hpBody;

                lpFlutter += aFlutter * (nF - lpFlutter);
                float flutter = 0.90f + 0.10f * Mathf.Sin(TwoPi * 7.5f * sec) + lpFlutter * 0.45f;

                float attack = Mathf.Clamp01(sec / 0.045f);
                float pressure = Mathf.Exp(-sec * 1.75f);
                float tail = Mathf.Clamp01((0.9f - sec) / 0.16f);
                float env = attack * pressure * tail * flutter;

                data[i] = (midHiss * 0.95f + topSibilance * 0.42f + softBody * 0.36f) * env;
            }

            return FinishOneShot("hiss", data, 0.56f, 0.015f, 0.11f);
        }

        /// <summary>Boss lightning discharge: 0.5 s, 0.12 s rising electric whine into a crackling blast.</summary>
        public static AudioClip Zap2()
        {
            int count = Mathf.RoundToInt(SampleRate * 0.5f);
            float[] data = new float[count];
            var rng = new System.Random(1505);

            const float blastAt = 0.12f;

            // Scattered high-voltage arc crackles after the main discharge.
            float[] sparkTimes = { 0.120f, 0.146f, 0.175f, 0.212f, 0.256f, 0.305f, 0.362f, 0.422f };
            float[] sparkDurs = { 0.036f, 0.022f, 0.026f, 0.020f, 0.024f, 0.018f, 0.020f, 0.016f };
            float[] sparkGains = { 1.15f, 0.85f, 0.92f, 0.72f, 0.78f, 0.58f, 0.46f, 0.34f };
            float[] sparkFreqs = { 2150f, 3420f, 1890f, 2960f, 2480f, 3780f, 2100f, 3150f };

            float whinePhase = 0f, buzzPhase = 0f;
            float lpStatic = 0f, hpStatic = 0f;
            float aStatHi = Alpha(7400f), aStatLo = Alpha(1700f);

            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate;
                float n = NextSigned(rng);

                lpStatic += aStatHi * (n - lpStatic);
                hpStatic += aStatLo * (lpStatic - hpStatic);
                float crispNoise = lpStatic - hpStatic;

                float v = 0f;

                // Phase 1: 0.00-0.12 s rising high-voltage charge whine.
                if (sec < blastAt)
                {
                    float u = sec / blastAt;
                    float whineHz = 420f * Mathf.Pow(5.8f, u * u * 0.65f + u * 0.35f);
                    whinePhase += TwoPi * whineHz / SampleRate;
                    buzzPhase += TwoPi * 115f / SampleRate;

                    float buzzMod = 0.78f + 0.22f * Mathf.Sin(buzzPhase);
                    float whine = (Mathf.Sin(whinePhase) * 0.72f
                                 + Mathf.Sin(whinePhase * 2f) * 0.34f
                                 + Mathf.Sin(whinePhase * 3f) * 0.16f) * buzzMod;
                    float chargeEnv = Mathf.Clamp01(u / 0.12f) * (0.32f + 0.68f * u * u);
                    float fizz = crispNoise * 0.42f * u * u;
                    v += (whine * 0.78f + fizz) * chargeEnv;
                }
                else
                {
                    // Phase 2: electric blast thump and sputtering 120 Hz arc hum.
                    float s = sec - blastAt;
                    buzzPhase += TwoPi * 120f / SampleRate;
                    float thumpFreq = 165f * Mathf.Exp(-s * 18f) + 52f;
                    float thump = Mathf.Sin(TwoPi * thumpFreq * s) * Mathf.Exp(-s * 24f) * 0.85f;

                    float arcSaw = Mathf.Sin(buzzPhase) * 0.55f
                                 + Mathf.Sin(buzzPhase * 2f) * 0.42f
                                 + Mathf.Sin(buzzPhase * 3f) * 0.32f
                                 + Mathf.Sin(buzzPhase * 5f) * 0.22f;
                    float arcBuzz = Tanh(arcSaw * 2.2f) * Mathf.Exp(-s * 7.8f) * 0.52f;
                    float tailStatic = crispNoise * Mathf.Exp(-s * 9.5f) * 0.72f;

                    v += thump + arcBuzz + tailStatic;
                }

                data[i] = v;
            }

            // Sharp crackling spark bursts across the discharge tail.
            float aSpkHi = Alpha(8200f), aSpkLo = Alpha(2300f);
            for (int k = 0; k < sparkTimes.Length; k++)
            {
                int startIdx = Mathf.RoundToInt(sparkTimes[k] * SampleRate);
                int len = Mathf.RoundToInt(sparkDurs[k] * SampleRate);
                float lpHi = 0f, lpLo = 0f;
                float zingHz = sparkFreqs[k];

                for (int j = 0; j < len; j++)
                {
                    int idx = startIdx + j;
                    if (idx >= count) break;

                    float u = j / (float)len;
                    float s = j / (float)SampleRate;
                    float n = NextSigned(rng);
                    lpHi += aSpkHi * (n - lpHi);
                    lpLo += aSpkLo * (lpHi - lpLo);

                    float env = Mathf.Clamp01(u / 0.08f) * Mathf.Exp(-u * 4.2f);
                    float snap = (lpHi - lpLo) * 2.1f;
                    float zing = (Mathf.Sin(TwoPi * zingHz * s) * 0.55f
                                + Mathf.Sin(TwoPi * (zingHz * 1.47f) * s) * 0.35f);
                    data[idx] += (snap + zing) * env * sparkGains[k];
                }
            }

            for (int i = 0; i < count; i++)
                data[i] = Tanh(data[i] * 1.35f);

            return FinishOneShot("foxzap", data, 0.76f, 0.002f, 0.042f);
        }

        /// <summary>Storm wind through forest: 8 s seamless loop with roaring gusts and whipping leaves, no rain.</summary>
        public static AudioClip StormWind()
        {
            const int length = SampleRate * 8;
            var rng = new System.Random(1606);

            float[] noise = new float[length];
            for (int i = 0; i < length; i++) noise[i] = NextSigned(rng);

            float[] data = new float[length];
            float lpDeep1 = 0f, lpDeep2 = 0f;
            float lpMidHi = 0f, lpMidLo = 0f;
            float lpLeafHi = 0f, lpLeafLo = 0f;

            float aDeep = Alpha(210f);
            float aMidHi = Alpha(760f), aMidLo = Alpha(230f);
            float aLeafHi = Alpha(2700f), aLeafLo = Alpha(980f);

            // Two passes warm up all filter states so sample length - 1 wraps cleanly into sample 0.
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < length; i++)
                {
                    float n = noise[i];

                    lpDeep1 += aDeep * (n - lpDeep1);
                    lpDeep2 += aDeep * (lpDeep1 - lpDeep2);

                    lpMidHi += aMidHi * (n - lpMidHi);
                    lpMidLo += aMidLo * (lpMidHi - lpMidLo);
                    float midRoar = lpMidHi - lpMidLo;

                    lpLeafHi += aLeafHi * (n - lpLeafHi);
                    lpLeafLo += aLeafLo * (lpLeafHi - lpLeafLo);
                    float leafBand = lpLeafHi - lpLeafLo;

                    // Exact integer cycles over the 8-second loop keep gust surges seamless.
                    float u = i / (float)length;
                    float gustWave = 0.56f + 0.28f * Mathf.Sin(TwoPi * 1f * u + 0.35f)
                                           + 0.16f * Mathf.Sin(TwoPi * 2f * u + 2.25f)
                                           + 0.09f * Mathf.Sin(TwoPi * 3f * u + 0.90f);
                    float gust = Mathf.Clamp01(gustWave);
                    float surge = 0.34f + 0.66f * gust * gust;

                    // Analytic integer-cycle wind moan rising and dipping with the gusts.
                    float howlPhase = TwoPi * (2120f * u + 9.0f * Mathf.Sin(TwoPi * 1f * u + 0.35f)
                                             + 3.5f * Mathf.Sin(TwoPi * 2f * u + 2.25f));
                    float howl = (Mathf.Sin(howlPhase) * 0.075f + Mathf.Sin(howlPhase * 1.5f) * 0.030f)
                               * gust * gust;

                    // Whipping foliage tied tightly to gust peaks (avoiding steady rain-like hiss).
                    float whipFlutter = 0.55f + 0.27f * Mathf.Sin(TwoPi * 7f * u + 1.1f)
                                              + 0.18f * Mathf.Sin(TwoPi * 13f * u + 2.8f);
                    float leafEnv = gust * gust * gust * whipFlutter;

                    data[i] = lpDeep2 * 1.85f * surge + midRoar * 0.88f * surge + leafBand * 0.56f * leafEnv + howl;
                }
            }

            // Distinct discrete foliage-whip gusts wrapped modulo length.
            float[] whipTimes = { 0.65f, 1.82f, 3.15f, 4.48f, 5.90f, 7.12f };
            float aWHi = Alpha(2950f), aWLo = Alpha(820f);

            for (int w = 0; w < whipTimes.Length; w++)
            {
                float dur = Range(rng, 0.34f, 0.58f);
                float gain = Range(rng, 0.24f, 0.42f);
                int startIdx = Mathf.RoundToInt(whipTimes[w] * SampleRate);
                int len = Mathf.RoundToInt(dur * SampleRate);
                float lpHi = 0f, lpLo = 0f;

                for (int j = 0; j < len; j++)
                {
                    float u = j / (float)len;
                    float n = NextSigned(rng);
                    lpHi += aWHi * (n - lpHi);
                    lpLo += aWLo * (lpHi - lpLo);

                    float env = Mathf.Sin(Mathf.PI * u);
                    env *= env;
                    float lash = 0.72f + 0.28f * Mathf.Sin(TwoPi * 6f * u);
                    data[(startIdx + j) % length] += (lpHi - lpLo) * env * lash * gain;
                }
            }

            return FinishLoop("stormwind", data, 0.36f);
        }

        /// <summary>Underground cellar ambience: 8 s seamless loop with low fan hum and 6 echoing water drips.</summary>
        public static AudioClip CellarHum()
        {
            const int length = SampleRate * 8;
            var rng = new System.Random(1707);

            float[] noise = new float[length];
            for (int i = 0; i < length; i++) noise[i] = NextSigned(rng);

            float[] data = new float[length];
            float lpAir1 = 0f, lpAir2 = 0f, lpFanHi = 0f, lpFanLo = 0f;
            float aAir = Alpha(145f);
            float aFanHi = Alpha(390f), aFanLo = Alpha(150f);

            // Two passes warm up filter states; tonal harmonics use exact integer cycles over 8 s.
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < length; i++)
                {
                    float n = noise[i];
                    lpAir1 += aAir * (n - lpAir1);
                    lpAir2 += aAir * (lpAir1 - lpAir2);

                    lpFanHi += aFanHi * (n - lpFanHi);
                    lpFanLo += aFanLo * (lpFanHi - lpFanLo);
                    float fanAir = lpFanHi - lpFanLo;

                    float u = i / (float)length;
                    // 55 Hz base motor hum (440 exact cycles in 8 s) with subtle 11 Hz blade throb (88 cycles).
                    float blade = 0.90f + 0.10f * Mathf.Sin(TwoPi * 88f * u);
                    float swell = 0.92f + 0.08f * Mathf.Sin(TwoPi * 1f * u + 0.6f);
                    float hum = (Mathf.Sin(TwoPi * 440f * u) * 0.42f
                               + Mathf.Sin(TwoPi * 880f * u + 0.4f) * 0.18f
                               + Mathf.Sin(TwoPi * 1320f * u + 1.1f) * 0.07f
                               + Mathf.Sin(TwoPi * 1760f * u + 0.2f) * 0.03f) * blade * swell;

                    data[i] = hum + lpAir2 * 0.65f * swell + fanAir * 0.16f * blade;
                }
            }

            // Six echoing water drips scattered through the damp cellar, wrapped modulo length.
            float[] dripTimes = { 0.72f, 2.08f, 3.62f, 4.94f, 6.22f, 7.36f };
            float[] echoDelays = { 0.068f, 0.152f, 0.258f, 0.390f };
            float[] echoGains = { 0.42f, 0.24f, 0.13f, 0.06f };

            for (int d = 0; d < dripTimes.Length; d++)
            {
                float fStart = Range(rng, 880f, 1340f);
                float fEnd = fStart * Range(rng, 1.48f, 1.78f);
                float dur = Range(rng, 0.026f, 0.042f);
                float gain = Range(rng, 0.26f, 0.38f);
                int startIdx = Mathf.RoundToInt(dripTimes[d] * SampleRate);
                int len = Mathf.RoundToInt(dur * SampleRate);

                float phase = 0f;
                for (int j = 0; j < len; j++)
                {
                    float u = j / (float)len;
                    float freq = Mathf.Lerp(fStart, fEnd, u * u);
                    phase += TwoPi * freq / SampleRate;

                    float env = Mathf.Sin(Mathf.PI * u) * Mathf.Exp(-u * 1.9f);
                    float dry = (Mathf.Sin(phase) * 0.92f + Mathf.Sin(phase * 2f) * 0.08f) * env * gain;
                    float wet = Mathf.Sin(phase) * env * gain;

                    data[(startIdx + j) % length] += dry;
                    for (int e = 0; e < echoDelays.Length; e++)
                    {
                        int echoIdx = startIdx + Mathf.RoundToInt(echoDelays[e] * SampleRate) + j;
                        data[echoIdx % length] += wet * echoGains[e];
                    }
                }
            }

            return FinishLoop("cellarhum", data, 0.35f);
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
