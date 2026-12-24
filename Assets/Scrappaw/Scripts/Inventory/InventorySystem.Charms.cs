using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;

namespace Scrappaw.Inventory
{
    /// <summary>Charms from the altar: owned for good, two of them worn. Their strength is always worked out from what is worn.</summary>
    public partial class InventorySystem
    {
        private readonly Dictionary<string, int> _charms = new Dictionary<string, int>(); // the worn ones included
        private readonly List<Charm> _worn = new List<Charm>();
        private readonly List<Charm> _offerings = new List<Charm>();
        private float _charmHp; // what the maximum health holds from a charm right now

        public IReadOnlyList<Charm> WornCharms => _worn;
        /// <summary>What the last offering brought, in the order it was rolled.</summary>
        public IReadOnlyList<Charm> LastOffering => _offerings;
        public int Feathers => CountTotal(CharmCatalog.FeatherId);

        public int CharmCount(Charm charm) => _charms.TryGetValue(charm.Key, out int n) ? n : 0;
        public bool IsWorn(Charm charm) => _worn.Exists(w => w.Key == charm.Key);
        /// <summary>How many of them are not worn: only those can be taken apart.</summary>
        public int LooseCharms(Charm charm) => CharmCount(charm) - (IsWorn(charm) ? 1 : 0);

        /// <summary>Every charm that is owned, kind by kind, the strongest tier first.</summary>
        public List<Charm> OwnedCharms()
        {
            var list = new List<Charm>();
            foreach (CharmDef def in CharmCatalog.All)
                for (int tier = CharmCatalog.Tiers; tier > 0; tier--)
                    if (CharmCount(new Charm(def, tier)) > 0) list.Add(new Charm(def, tier));
            return list;
        }

        /// <summary>Strength of the worn charm of a kind, 0 without one. Safe to call before the inventory exists.</summary>
        public static float CharmPower(CharmId id) => CharmTier(id) is int tier && tier > 0 ? CharmCatalog.Get(id).power[tier - 1] : 0f;

        public static int CharmTier(CharmId id)
        {
            if (Instance == null) return 0;
            foreach (Charm worn in Instance._worn)
                if (worn.def.id == id) return worn.tier;
            return 0;
        }

        /// <summary>Gives feathers to the altar for one or ten charms, each of them rolled on its own.</summary>
        public bool Offer(int times)
        {
            if (times <= 0 || !RequireBunker()) return false;
            int cost = CharmCatalog.OfferCost * times;
            if (!ConsumeItemFromAnyStorage(CharmCatalog.FeatherId, cost))
            {
                GameManager.Instance?.PushToast($"Chưa đủ Lông Vũ Mờ Ảo ({Feathers}/{cost})!", CharmCatalog.FeatherId);
                return false;
            }
            _offerings.Clear();
            for (int i = 0; i < times; i++)
            {
                Charm charm = CharmCatalog.Roll();
                _offerings.Add(charm);
                _charms[charm.Key] = CharmCount(charm) + 1;
            }
            SaveSystem.Save(); // closing the game does not undo a bad roll
            AudioSynth.Play("rare", 0.8f);
            GameManager.Instance?.PushToast(times == 1
                ? $"★ Nhận được Bùa {_offerings[0].def.name} ({_offerings[0].TierName})!"
                : $"★ Nhận được {times} Bùa Hộ Mệnh!", times == 1 ? new[] { _offerings[0].Key } : new string[0]);
            return true;
        }

        /// <summary>Puts a charm on. It takes the place of a worn one of the same kind, whatever their tiers.</summary>
        public bool WearCharm(Charm charm)
        {
            if (IsWorn(charm) || CharmCount(charm) == 0 || !CharmsMayChange()) return false;
            int same = _worn.FindIndex(w => w.def.id == charm.def.id);
            if (same < 0 && _worn.Count >= CharmCatalog.MostWorn)
            {
                GameManager.Instance?.PushToast($"Chỉ đeo được {CharmCatalog.MostWorn} bùa! Tháo bớt một bùa trước.");
                return false;
            }
            if (same >= 0) _worn[same] = charm;
            else _worn.Add(charm);
            RefreshCharmHealth();
            AudioSynth.Play("reload", 0.6f);
            GameManager.Instance?.PushToast($"Đã đeo Bùa {charm.def.name}: {charm.def.EffectText(charm.tier)}!", charm.Key);
            return true;
        }

        public bool TakeOffCharm(Charm charm)
        {
            if (!IsWorn(charm) || !CharmsMayChange()) return false;
            _worn.RemoveAll(w => w.Key == charm.Key);
            RefreshCharmHealth();
            AudioSynth.Play("loot", 0.5f);
            return true;
        }

        private static bool CharmsMayChange()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.InBunker) return true;
            gm.PushToast("Chỉ đổi bùa được trong Căn cứ!");
            return false;
        }

        /// <summary>Tí takes charms apart that are not worn, for feathers.</summary>
        public bool SalvageCharm(Charm charm, int count)
        {
            if (count <= 0 || !RequireBunker()) return false;
            if (LooseCharms(charm) < count)
            {
                if (IsWorn(charm)) GameManager.Instance?.PushToast("Không tháo được bùa đang đeo.", charm.Key);
                return false;
            }
            int left = CharmCount(charm) - count, feathers = CharmCatalog.FeathersBack[charm.tier - 1] * count;
            if (left > 0) _charms[charm.Key] = left;
            else _charms.Remove(charm.Key);
            Stash(ItemCatalog.Get(CharmCatalog.FeatherId), feathers);
            AudioSynth.Play("reload", 0.65f);
            GameManager.Instance?.PushToast($"Đã tháo bùa, nhận {feathers} Lông Vũ về Kho:", CharmCatalog.FeatherId);
            return true;
        }

        /// <summary>Swaps the old share of the maximum health for the new one, so nothing ever adds up. A hurt cat is not healed by it.</summary>
        private void RefreshCharmHealth()
        {
            var p = PlayerController.Instance;
            if (p == null) return;
            float more = CharmPower(CharmId.Steel) - _charmHp;
            bool unhurt = p.hp >= p.maxHp;
            _charmHp += more;
            p.maxHp += more;
            p.hp = unhurt ? p.maxHp : Mathf.Min(p.hp, p.maxHp);
        }

        // ---------------------------------------------------------------- saving
        private const int MostOfOne = 9999; // more than that in a save is damage

        private void SaveCharms(SaveData d)
        {
            foreach (Charm charm in OwnedCharms()) d.charms.Add(new SavedStack { id = charm.Key, count = CharmCount(charm) });
            foreach (Charm charm in _worn) d.charmsWorn.Add(charm.Key);
        }

        /// <summary>Unknown charms are left out. Worn are at most two owned ones, each of another kind.</summary>
        private void RestoreCharms(SaveData d)
        {
            _charms.Clear();
            _worn.Clear();
            _offerings.Clear();
            foreach (SavedStack saved in d.charms ?? new List<SavedStack>())
                if (saved.count > 0 && CharmCatalog.TryParse(saved.id, out Charm charm)) _charms[charm.Key] = CharmCount(charm) + Mathf.Min(saved.count, MostOfOne - CharmCount(charm));
            foreach (string key in d.charmsWorn ?? new List<string>())
                if (_worn.Count < CharmCatalog.MostWorn && CharmCatalog.TryParse(key, out Charm charm) && CharmCount(charm) > 0
                    && !_worn.Exists(w => w.def.id == charm.def.id)) _worn.Add(charm);
            RefreshCharmHealth();
        }
    }
}
