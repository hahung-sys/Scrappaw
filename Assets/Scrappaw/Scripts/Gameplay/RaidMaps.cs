using UnityEngine.SceneManagement;

namespace Scrappaw.Gameplay
{
    /// <summary>All raid maps, and the one that is loaded.</summary>
    public static class RaidMaps
    {
        public static readonly RaidMapDef[] All = { HemChoCuLayout.Map, RungCamLayout.Map };

        private static RaidMapDef _here;
        private static int _scene;

        public static RaidMapDef Home => All[0];
        public static RaidMapDef Get(RaidMapId id) => All[(int)id];

        public static RaidMapDef Here
        {
            get
            {
                Scene scene = SceneManager.GetActiveScene();
                if (_here != null && _scene == scene.handle) return _here;
                _scene = scene.handle;
                _here = System.Array.Find(All, m => m.sceneName == scene.name) ?? Home;
                return _here;
            }
        }
    }
}
