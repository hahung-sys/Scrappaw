using UnityEngine;

namespace Scrappaw.Core
{
    /// <summary>How loud the player wants the game. Belongs to the computer, not to a save.</summary>
    public static class SoundSettings
    {
        private const string MasterKey = "scrappaw_volume", AmbientKey = "scrappaw_volume_ambient";

        /// <summary>Radio, rain, woods and dripping water, on top of the master volume.</summary>
        public static float Ambient { get; private set; } = 1f;
        public static float Master => AudioListener.volume;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Load()
        {
            AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterKey, 1f));
            Ambient = Mathf.Clamp01(PlayerPrefs.GetFloat(AmbientKey, 1f));
        }

        public static void SetMaster(float volume)
        {
            AudioListener.volume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(MasterKey, AudioListener.volume);
        }

        public static void SetAmbient(float volume)
        {
            Ambient = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(AmbientKey, Ambient);
        }
    }
}
