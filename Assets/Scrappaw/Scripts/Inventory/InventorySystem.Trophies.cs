using System.Collections.Generic;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;

namespace Scrappaw.Inventory
{
    /// <summary>What is noted down for good: finds for the trophy case, and signal relays that have been switched on.</summary>
    public partial class InventorySystem
    {
        private readonly HashSet<string> _trophies = new HashSet<string>(), _relays = new HashSet<string>(), _places = new HashSet<string>();

        /// <summary>Goes up with every new trophy or relay, so that the things in the world know when to look again.</summary>
        public int Discoveries { get; private set; }

        public bool HasTrophy(string itemId) => _trophies.Contains(itemId);
        public int TrophyCount => _trophies.Count;

        /// <summary>The case keeps the find even when the thing itself is sold later.</summary>
        private void NoteTrophy(ItemDef def)
        {
            if (!TrophyCatalog.Has(def.id) || !_trophies.Add(def.id)) return;
            Discoveries++;
            GameManager.Instance?.QueueToast($"★ Tủ Cúp có món mới ({TrophyCount}/{TrophyCatalog.All.Length}): {def.displayName}!", def.id);
            SaveSystem.Save();
        }

        public int RelaysOn => _relays.Count;
        public bool RelayActive(string relayId) => relayId != null && _relays.Contains(relayId);

        /// <summary>For good, and written down at once: a death right after it takes nothing back.</summary>
        public void ActivateRelay(RelayDef relay)
        {
            if (relay == null || !_relays.Add(relay.id)) return;
            Discoveries++;
            SaveSystem.Save();
        }

        public bool HasFound(string placeId) => placeId != null && _places.Contains(placeId);

        /// <summary>Loose ground, a cracked wall or a letter, for the big map. False: known already.</summary>
        public bool NotePlace(string placeId)
        {
            if (string.IsNullOrEmpty(placeId) || !_places.Add(placeId)) return false;
            SaveSystem.Save();
            return true;
        }

        // ---------------------------------------------------------------- saving
        private void SaveDiscoveries(SaveData d)
        {
            d.trophies.AddRange(_trophies);
            d.trophies.Sort();
            d.beacons.AddRange(_relays);
            d.beacons.Sort();
            d.foundPlaces.AddRange(_places);
            d.foundPlaces.Sort();
        }

        /// <summary>Unknown ids are left out. Finds that are still in the bags of an older save count too.</summary>
        private void RestoreDiscoveries(SaveData d)
        {
            _trophies.Clear();
            _relays.Clear();
            _places.Clear();
            foreach (string id in d.trophies ?? new List<string>())
                if (TrophyCatalog.Has(id)) _trophies.Add(id);
            foreach (var bag in new[] { backpack, turtleSafe, bunkerStash })
                foreach (ItemStack s in bag)
                    if (TrophyCatalog.Has(s.def.id)) _trophies.Add(s.def.id);
            foreach (string id in d.beacons ?? new List<string>())
                if (RaidMaps.Relay(id) != null) _relays.Add(id);
            foreach (string id in d.foundPlaces ?? new List<string>()) _places.Add(id);
            Discoveries++;
        }
    }
}
