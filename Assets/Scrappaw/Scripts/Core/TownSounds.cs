using UnityEngine;

namespace Scrappaw.Core
{
    /// <summary>Procedural sounds of the town and of the vestibule below it.</summary>
    public static class TownSounds
    {
        private const int SampleRate = 22050;
        private const float TwoPi = 2f * Mathf.PI;

        /// <summary>Keys of the camera's beeps, each higher than the one before.</summary>
        public static readonly string[] Beeps = { "camera1", "camera2", "camera3", "camera4" };

        /// <summary>One wail of the alarm: 1.5 s up and down, hoarse as from an old horn, with the echo of tiled rooms.</summary>
        public static AudioClip Siren()
        {
            int count = Mathf.RoundToInt(SampleRate * 1.5f);
            var data = new float[count];
            float phase = 0f, low = 0f;
            for (int i = 0; i < count; i++)
            {
                float u = i / (float)count, swell = 0.5f - 0.5f * Mathf.Cos(TwoPi * u);
                phase += TwoPi * Mathf.Lerp(430f, 860f, swell) / SampleRate;
                float horn = (float)System.Math.Tanh((Mathf.Sin(phase) + 0.45f * Mathf.Sin(phase * 2f + 0.6f) + 0.22f * Mathf.Sin(phase * 3f)) * 2.1f);
                low += 0.42f * (horn - low);
                data[i] = low * (0.45f + 0.55f * swell) * Mathf.Clamp01(u * 40f) * Mathf.Clamp01((1f - u) * 14f) * 0.42f;
            }
            foreach (var (delay, gain) in new[] { (0.11f, 0.28f), (0.23f, 0.16f) })
            {
                int late = Mathf.RoundToInt(delay * SampleRate);
                for (int i = count - 1; i >= late; i--) data[i] += data[i - late] * gain;
            }
            for (int i = 0; i < count; i++) data[i] = Mathf.Clamp(data[i] * Mathf.Clamp01((count - i) / 400f), -1f, 1f);
            return Make("siren", data);
        }

        /// <summary>Two short pips. Step 0 is the lowest.</summary>
        public static AudioClip Beep(int step)
        {
            int count = Mathf.RoundToInt(SampleRate * 0.13f);
            var data = new float[count];
            float pitch = 980f * Mathf.Pow(1.19f, step);
            for (int i = 0; i < count; i++)
            {
                float sec = i / (float)SampleRate, at = Mathf.Repeat(sec, 0.065f) / 0.045f;
                float env = at < 1f ? Mathf.Clamp01(at * 12f) * Mathf.Clamp01((1f - at) * 5f) : 0f;
                data[i] = (Mathf.Sin(TwoPi * pitch * sec) + 0.25f * Mathf.Sin(TwoPi * pitch * 3f * sec)) * env * 0.24f;
            }
            return Make(Beeps[step], data);
        }

        private static AudioClip Make(string name, float[] data)
        {
            AudioClip clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
