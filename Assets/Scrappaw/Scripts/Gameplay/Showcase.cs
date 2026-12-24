using Scrappaw.Inventory;
using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>Trophy case and gun rack: each place shows its thing once it is found or unlocked, and a stand-in before.</summary>
    public class Showcase : MonoBehaviour
    {
        public string[] ids = System.Array.Empty<string>();
        public GameObject[] things = System.Array.Empty<GameObject>();
        public GameObject[] standIns = System.Array.Empty<GameObject>();

        private float _nextRefresh;

        private void OnEnable() => Refresh();
        private void Update()
        {
            if (Time.unscaledTime >= _nextRefresh) Refresh();
        }

        private void Refresh()
        {
            _nextRefresh = Time.unscaledTime + 0.4f;
            var inv = InventorySystem.Instance;
            for (int i = 0; i < ids.Length; i++) Show(i, inv != null && (inv.HasTrophy(ids[i]) || inv.unlockedWeapons.Contains(ids[i])));
        }

        public void Show(int i, bool have)
        {
            if (things[i].activeSelf != have) things[i].SetActive(have);
            if (standIns[i].activeSelf == have) standIns[i].SetActive(!have);
        }
    }
}
