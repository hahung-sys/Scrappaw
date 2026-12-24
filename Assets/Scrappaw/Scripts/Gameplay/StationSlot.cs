using Scrappaw.Data;
using Scrappaw.Inventory;
using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>Refreshes the station's visuals from the bunker inventory. Its solid stays put.</summary>
    public class StationSlot : MonoBehaviour
    {
        public StationId id;
        public GameObject blueprint;
        public GameObject[] levels = System.Array.Empty<GameObject>();
        public GameObject[] cards = System.Array.Empty<GameObject>();
        public Renderer sign;

        private static readonly int Emission = Shader.PropertyToID("_EmissionColor");
        private MaterialPropertyBlock _signProperties;
        private float _nextRefresh;
        private int _level = -1, _cards = -1;

        private void OnEnable() => Refresh();
        private void Update()
        {
            if (Time.unscaledTime >= _nextRefresh) Refresh();
        }

        private void Refresh()
        {
            _nextRefresh = Time.unscaledTime + 0.4f;
            var inventory = InventorySystem.Instance;
            Show(inventory != null ? inventory.StationLevel(id) : 0,
                inventory != null && id == StationId.Miner ? inventory.MinerCards : 0);
        }

        public void Show(int level, int cardCount)
        {
            level = Mathf.Clamp(level, 0, levels.Length);
            cardCount = level > 0 ? Mathf.Clamp(cardCount, 0, cards.Length) : 0;
            if (_level == level && _cards == cardCount) return;
            _level = level;
            _cards = cardCount;

            blueprint.SetActive(level == 0);
            for (int i = 0; i < levels.Length; i++) levels[i].SetActive(i < level);
            for (int i = 0; i < cards.Length; i++) cards[i].SetActive(i < cardCount);

            if (sign != null)
            {
                _signProperties ??= new MaterialPropertyBlock();
                sign.GetPropertyBlock(_signProperties);
                _signProperties.SetColor(Emission, sign.sharedMaterial.GetColor(Emission) * (level == 0 ? 0.35f : 1f));
                sign.SetPropertyBlock(_signProperties);
            }
        }
    }
}

