using UnityEngine.SceneManagement;

namespace Scrappaw.Gameplay
{
    /// <summary>All raid maps, and the one that is loaded.</summary>
    public static class RaidMaps
    {
        public static readonly RaidMapDef[] All = { HemChoCuLayout.Map, RungCamLayout.Map, BenSatLayout.Map };

        private static RaidMapDef _here;
        private static int _scene;

        public static RaidMapDef Home => All[0];
        public static RaidMapDef Get(RaidMapId id) => All[(int)id];

        /// <summary>Null for an id that no map has.</summary>
        public static RelayDef Relay(string id) => MapOf(id)?.Relay(id);

        public static int RelayCount { get { int n = 0; foreach (RaidMapDef map in All) n += map.relays.Length; return n; } }

        /// <summary>The map a signal relay stands on.</summary>
        public static RaidMapDef MapOf(string relayId) => System.Array.Find(All, m => m.Relay(relayId) != null);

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
