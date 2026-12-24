using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>The living-room radio. [E] switches the music off or on; it gets quieter with distance.</summary>
    public class BunkerRadio : MapInteractable
    {
        private const float MaxVolume = 0.16f;
        private static bool _on = true; // stays as the player left it until the game closes

        private AudioSource _source;
        private float _level;

        private void Start()
        {
            _source = gameObject.AddComponent<AudioSource>();
            _source.clip = MakeTune();
            _source.loop = true;
            _source.spatialBlend = 0f; // the listener hangs far above on the camera, so distance is handled here
            _source.volume = 0f;
            _source.Play();
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            var p = PlayerController.Instance;
            float target = 0f;
            if (_on && gm != null && gm.InBunker && p != null)
                target = MaxVolume * Mathf.Clamp01(1.15f - Vector3.Distance(p.transform.position, transform.position) / 20f);
            _level = Mathf.MoveTowards(_level, target, Time.unscaledDeltaTime * 0.25f);
            _source.volume = _level * SoundSettings.Ambient;
        }

        public override string GetPrompt(PlayerController p) => _on ? "[E] Tắt radio" : "[E] Bật radio";
        public override bool CanInteract(PlayerController p) => true;

        public override void Interact(PlayerController p)
        {
            _on = !_on;
            AudioSynth.Play("reload", 0.3f, 0.1f);
        }

        /// <summary>A slow four-chord loop with soft plucks, about 14 seconds. Notes ring across the loop point.</summary>
        private static AudioClip MakeTune()
        {
            const int rate = 22050, beats = 16;
            const float beat = 0.86f;
            int length = Mathf.RoundToInt(rate * beat * beats);
            var data = new float[length];
            int[][] chords = { new[] { 45, 60, 64, 67 }, new[] { 41, 57, 60, 64 }, new[] { 48, 55, 64, 67 }, new[] { 43, 59, 62, 67 } };
            int[] melody = { 76, -1, 74, 72, -1, 69, -1, 72, 67, -1, 72, 74, 71, -1, 67, -1 };

            for (int bar = 0; bar < 4; bar++)
                for (int n = 0; n < 4; n++)
                    AddNote(data, rate, (bar * 4 + n * 0.12f) * beat, chords[bar][n], 3.3f, n == 0 ? 0.20f : 0.10f, 0.9f);
            for (int i = 0; i < beats; i++)
                if (melody[i] > 0) AddNote(data, rate, (i + (i % 2) * 0.08f) * beat, melody[i], 1.6f, 0.13f, 2.6f);

            // Small speaker: no deep bass, a little hiss
            var rng = new System.Random(5);
            float low = 0f, soft = 0f;
            for (int pass = 0; pass < 2; pass++) // the first pass only warms up the filters, so the loop has no click
                for (int i = 0; i < length; i++)
                {
                    low += (data[i] - low) * 0.035f;
                    soft += (data[i] - low - soft) * 0.45f;
                    if (pass == 1) data[i] = soft + ((float)rng.NextDouble() - 0.5f) * 0.006f;
                }
            var clip = AudioClip.Create("bunker_radio", length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static void AddNote(float[] data, int rate, float start, int midi, float seconds, float gain, float decay)
        {
            float freq = 440f * Mathf.Pow(2f, (midi - 69) / 12f);
            int from = Mathf.RoundToInt(start * rate), count = Mathf.RoundToInt(seconds * rate);
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / rate;
                float env = Mathf.Min(1f, t * 90f) * Mathf.Exp(-t * decay) * Mathf.Clamp01((seconds - t) * 6f);
                float w = 2f * Mathf.PI * freq * t;
                data[(from + i) % data.Length] += (Mathf.Sin(w) + 0.35f * Mathf.Sin(w * 2f) + 0.12f * Mathf.Sin(w * 3f)) * env * gain;
            }
        }
    }
}
