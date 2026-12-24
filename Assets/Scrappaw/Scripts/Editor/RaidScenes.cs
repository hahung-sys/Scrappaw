#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using Scrappaw.Gameplay;

namespace Scrappaw.Editor
{
    public static class RaidScenes
    {
        public static string PathOf(RaidMapDef map) => $"Assets/Scrappaw/Scenes/{map.sceneName}.unity";

        /// <summary>Puts every raid map that has been built into the build settings. The home scene comes first: the game starts there.</summary>
        public static void Register()
        {
            var list = new List<EditorBuildSettingsScene>();
            foreach (RaidMapDef map in RaidMaps.All)
                if (File.Exists(PathOf(map))) list.Add(new EditorBuildSettingsScene(PathOf(map), true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
#endif
