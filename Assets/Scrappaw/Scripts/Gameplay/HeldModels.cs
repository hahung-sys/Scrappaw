using System.Collections.Generic;
using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Melee weapons and grenades as they look in the hand: the same models as their icons, baked into prefabs by
    /// "SCRAPPAW/Bake Held Weapon Models". Weapons point along +Z from the grip with their edge down.
    /// </summary>
    public static class HeldModels
    {
        private static readonly Dictionary<string, GameObject> Loaded = new Dictionary<string, GameObject>();

        public static GameObject Spawn(string id, Transform parent)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (!Loaded.TryGetValue(id, out GameObject prefab) || prefab == null)
                Loaded[id] = prefab = Resources.Load<GameObject>("HeldModels/" + id);
            if (prefab == null) return null;
            GameObject go = Object.Instantiate(prefab, parent, false);
            go.name = id;
            return go;
        }
    }
}
