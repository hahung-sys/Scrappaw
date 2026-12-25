using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.Core
{
    [Serializable]
    public class SavedStack
    {
        public string id;
        public int count;
        public bool locked;
    }

    [Serializable]
    public class SavedQuest
    {
        public string id;
        public int progress;
        public bool completed;
    }

    /// <summary>Everything that survives between sessions. Definitions are stored by id only.</summary>
    [Serializable]
    public class SaveData
    {
        public int version;
        public bool inRaid; // still true on load = the last raid was cut off (crash / killed process)
        public bool inBunker; // false = raid ended but the cat is not home yet: keys and quest items still have to be noted down
        public int difficulty;
        public int raidMood; // 0 in older saves: dusk
        public int raidMap;  // 0 in older saves: Hẻm Chợ Cũ
        public int cash;
        public int gymLevel;
        public int backpackLevel;
        public int workbenchLevel = 1; // kept by saves from before these two could be upgraded
        public int kitchenLevel = 1;
        public bool ammoIssued; // false in saves from before rounds were items

        public List<SavedStack> backpack = new List<SavedStack>();
        public List<SavedStack> turtleSafe = new List<SavedStack>();
        public List<SavedStack> bunkerStash = new List<SavedStack>();

        public List<string> keys = new List<string>();
        public List<string> attachments = new List<string>();
        public List<string> weapons = new List<string>();
        public List<string> armors = new List<string>();
        public List<SavedQuest> quests = new List<SavedQuest>();
        public List<SavedStack> gunGoals = new List<SavedStack>(); // challenges of the special guns
        public List<string> gunParts = new List<string>();
        public List<SavedStack> scarceBought = new List<SavedStack>(); // since the last raid

        public string primaryGun;
        public string secondaryGun;
        public string melee;
        public string armor;
        public string meal;       // food buff still running, with the seconds it has left
        public float mealSeconds;
        public List<string> primaryMods = new List<string>();
        public List<string> secondaryMods = new List<string>();
        public List<string> throwSlots = new List<string>();
        public List<int> throwCounts = new List<int>();

        // The bunker wings; older saves have none of this
        public List<SavedStack> stations = new List<SavedStack>();    // id and level, only what is built
        public int minerCards;
        public int minerCoins;
        public List<SavedStack> marketStock = new List<SavedStack>(); // how many are left; what is sold out stays at 0
        public List<SavedStack> skills = new List<SavedStack>();      // id and level
        public List<SavedStack> charms = new List<SavedStack>();      // kind with tier, and how many; the worn ones included
        public List<string> charmsWorn = new List<string>();
        public List<string> beacons = new List<string>();             // signal relays that are on
        public List<string> trophies = new List<string>();            // items that have been found
        public List<string> foundPlaces = new List<string>();         // small secrets of the maps that have been seen
    }

    /// <summary>
    /// Single-slot JSON save in persistentDataPath, with the previous save kept as a backup.
    /// GameManager decides when to save; this class only converts, reads and writes.
    /// </summary>
    public static class SaveSystem
    {
        public const int CurrentVersion = 1;
        private const float MealStep = 15f; // coarse, so that a running buff does not rewrite the file every autosave
        private const string FileName = "scrappaw_save.json";

        /// <summary>Set before the scene loads to keep automated tests away from the real save.</summary>
        public static string DirectoryOverride;

        /// <summary>True until the very first game has been begun: looking at the title must not create a save.</summary>
        public static bool Paused;

        public static DateTime? LastSavedAt { get; private set; }

        private static string _lastJson;
        private static bool _writeBlocked; // an existing save could not be read or set aside: never overwrite it

        private static string SavePath => Path.Combine(DirectoryOverride ?? Application.persistentDataPath, FileName);
        private static string BackupPath => SavePath + ".bak";
        private static string TempPath => SavePath + ".tmp";
        private static string UnreadablePath => SavePath + ".unreadable";
        private static string BeforeWingsPath => SavePath + ".pre1b";

        /// <summary>Writes the current progress. Does nothing when it is identical to the last write.</summary>
        public static bool Save()
        {
            if (_writeBlocked || Paused) return false;
            SaveData data = Capture();
            if (data == null) return false;

            string json = JsonUtility.ToJson(data, true);
            if (json == _lastJson) return true;

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SavePath));
                File.WriteAllText(TempPath, json);
                if (File.Exists(SavePath))
                {
                    File.Copy(SavePath, BackupPath, true);
                    File.Delete(SavePath);
                }
                File.Move(TempPath, SavePath);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"[SCRAPPAW] Save failed: {e.Message}");
                GameManager.Instance?.PushToast("Không lưu được game! Kiểm tra dung lượng / quyền ghi ổ đĩa.");
                return false;
            }

            _lastJson = json;
            LastSavedAt = DateTime.Now;
            return true;
        }

        public static bool TryLoad(out SaveData data)
        {
            _lastJson = null;
            _writeBlocked = false;
            LastSavedAt = null;
            return TryRead(SavePath, out data) || TryRead(BackupPath, out data);
        }

        /// <summary>Erases all progress, including the backup.</summary>
        public static bool DeleteAll()
        {
            try
            {
                foreach (var path in new[] { BackupPath, TempPath, SavePath })
                    if (File.Exists(path)) File.Delete(path);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"[SCRAPPAW] Could not delete save: {e.Message}");
                return false;
            }
            return true;
        }

        private static bool TryRead(string path, out SaveData data)
        {
            data = null;
            if (!File.Exists(path)) return false;
            try
            {
                string json = File.ReadAllText(path);
                try { data = JsonUtility.FromJson<SaveData>(json); }
                catch (ArgumentException) { data = null; }

                if (data != null && data.version >= 1 && data.version <= CurrentVersion)
                {
                    if (!json.Contains("\"stations\"")) KeepOldSave(path);
                    return true;
                }

                // Damaged, or written by a newer build: set it aside instead of overwriting it.
                data = null;
                Debug.LogWarning($"[SCRAPPAW] Unreadable save moved to {UnreadablePath}");
                File.Copy(path, UnreadablePath, true);
                File.Delete(path);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                data = null;
                _writeBlocked = true;
                Debug.LogWarning($"[SCRAPPAW] Could not read save, saving is off for this session: {e.Message}");
            }
            return false;
        }

        /// <summary>One copy of the last save from before the bunker wings; the usual backup is gone within seconds.</summary>
        private static void KeepOldSave(string path)
        {
            if (File.Exists(BeforeWingsPath)) return;
            try { File.Copy(path, BeforeWingsPath); }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"[SCRAPPAW] Could not set the old save aside: {e.Message}");
            }
        }

        // ---------------------------------------------------------------- game state -> data
        /// <summary>The same data for a change of scene, with the exact time left of a meal.</summary>
        public static SaveData Snapshot()
        {
            SaveData d = Capture();
            if (d != null) d.mealSeconds = PlayerController.Instance.mealTimer;
            return d;
        }

        private static SaveData Capture()
        {
            var gm = GameManager.Instance;
            var inv = InventorySystem.Instance;
            var p = PlayerController.Instance;
            if (gm == null || inv == null || p == null) return null;

            var d = new SaveData
            {
                version = CurrentVersion,
                inRaid = gm.IsRaidActive,
                inBunker = gm.InBunker,
                difficulty = (int)gm.difficulty,
                raidMood = (int)gm.raidMood,
                raidMap = (int)gm.raidMap,
                cash = inv.cash,
                gymLevel = inv.gymLevel,
                backpackLevel = inv.backpackLevel,
                workbenchLevel = inv.workbenchLevel,
                kitchenLevel = inv.kitchenLevel,
                ammoIssued = true,
                backpack = ToSaved(inv.backpack),
                turtleSafe = ToSaved(inv.turtleSafe),
                bunkerStash = ToSaved(inv.bunkerStash),
                keys = new List<string>(inv.registeredKeys),
                attachments = new List<string>(inv.unlockedAttachments),
                weapons = new List<string>(inv.unlockedWeapons),
                armors = new List<string>(inv.unlockedArmors),
                primaryGun = p.primaryGun?.id,
                secondaryGun = p.secondaryGun?.id,
                melee = p.equippedMelee?.id,
                armor = p.equippedArmor?.id,
                meal = p.activeMeal?.id,
                mealSeconds = p.activeMeal != null ? Mathf.Ceil(p.mealTimer / MealStep) * MealStep : 0f,
                primaryMods = ToSaved(p.primaryMods),
                secondaryMods = ToSaved(p.secondaryMods),
                throwCounts = new List<int>(p.throwCounts),
                gunGoals = inv.gunUnlocks.SaveGoals(),
                gunParts = new List<string>(inv.gunUnlocks.parts),
                scarceBought = inv.SaveScarceBought()
            };
            foreach (var q in inv.quests)
                d.quests.Add(new SavedQuest { id = q.id, progress = q.progress, completed = q.completed });
            foreach (var t in p.throwSlots)
                d.throwSlots.Add(t != null ? t.id : "");
            inv.SaveStations(d);
            return d;
        }

        private static List<SavedStack> ToSaved(List<ItemStack> stacks)
        {
            var list = new List<SavedStack>();
            foreach (var s in stacks)
                if (s.def != null) list.Add(new SavedStack { id = s.def.id, count = s.count, locked = s.locked });
            return list;
        }

        private static List<string> ToSaved(GunModState mods)
        {
            var list = new List<string>();
            foreach (AttachmentSlot slot in Enum.GetValues(typeof(AttachmentSlot)))
            {
                AttachmentDef a = mods.GetSlot(slot);
                if (a != null) list.Add(a.id);
            }
            return list;
        }

        // ---------------------------------------------------------------- data -> game state
        /// <summary>
        /// Applies a save on top of a freshly loaded scene. Ids that no longer exist in the catalogs are
        /// skipped, and new default unlocks / quests from later versions are kept.
        /// </summary>
        public static void Apply(SaveData d)
        {
            var gm = GameManager.Instance;
            var inv = InventorySystem.Instance;
            var p = PlayerController.Instance;
            if (d == null || gm == null || inv == null || p == null) return;

            if (Enum.IsDefined(typeof(GameDifficulty), d.difficulty)) gm.difficulty = (GameDifficulty)d.difficulty;
            if (Enum.IsDefined(typeof(RaidMood), d.raidMood)) gm.raidMood = (RaidMood)d.raidMood;
            if (Enum.IsDefined(typeof(RaidMapId), d.raidMap)) gm.raidMap = (RaidMapId)d.raidMap;

            inv.cash = Mathf.Max(0, d.cash);
            inv.RestoreUpgrades(d.gymLevel, d.backpackLevel, d.workbenchLevel, d.kitchenLevel);
            Restore(inv.backpack, d.backpack);
            Restore(inv.turtleSafe, d.turtleSafe);
            Restore(inv.bunkerStash, d.bunkerStash);
            inv.SortStash();
            inv.registeredKeys.UnionWith(d.keys);
            inv.unlockedAttachments.UnionWith(d.attachments);
            inv.unlockedWeapons.UnionWith(d.weapons);
            inv.unlockedArmors.UnionWith(d.armors);

            foreach (var saved in d.quests)
            {
                var q = inv.quests.Find(x => x.id == saved.id);
                if (q == null) continue;
                q.progress = Mathf.Clamp(saved.progress, 0, q.target);
                q.completed = saved.completed;
            }

            inv.gunUnlocks.Restore(d.gunGoals, d.gunParts);
            inv.RestoreScarceBought(d.scarceBought);
            inv.RestoreStations(d);

            p.primaryGun = ArsenalCatalog.Guns.Find(g => g.id == d.primaryGun) ?? p.primaryGun;
            p.secondaryGun = ArsenalCatalog.Guns.Find(g => g.id == d.secondaryGun) ?? p.secondaryGun;
            p.equippedMelee = ArsenalCatalog.Melees.Find(m => m.id == d.melee) ?? p.equippedMelee;
            Restore(p.primaryMods, d.primaryMods);
            Restore(p.secondaryMods, d.secondaryMods);
            p.primaryAmmo = p.EffectiveMagSize(p.primaryGun, p.primaryMods);
            p.secondaryAmmo = p.EffectiveMagSize(p.secondaryGun, p.secondaryMods);

            for (int i = 0; i < p.throwSlots.Length; i++)
            {
                if (i < d.throwSlots.Count)
                    p.throwSlots[i] = ArsenalCatalog.Throwables.Find(t => t.id == d.throwSlots[i]) ?? p.throwSlots[i];
                if (i < d.throwCounts.Count)
                    p.throwCounts[i] = Mathf.Max(0, d.throwCounts[i]);
            }

            MealBuffDef meal = ItemCatalog.Meals.Find(m => m.id == d.meal);
            p.activeMeal = d.mealSeconds > 0f ? meal : null;
            p.mealTimer = p.activeMeal != null ? Mathf.Min(d.mealSeconds, inv.MealDuration(meal)) : 0f;

            p.EquipArmor(ItemCatalog.Armors.Find(a => a.id == d.armor) ?? p.equippedArmor);
            if (!d.ammoIssued) inv.IssueStarterAmmo(p);
        }

        private static void Restore(List<ItemStack> target, List<SavedStack> saved)
        {
            target.Clear();
            foreach (var s in saved)
            {
                ItemDef def = string.IsNullOrEmpty(s.id) ? null : ItemCatalog.Get(s.id);
                if (def != null && s.count > 0) target.Add(new ItemStack(def, s.count, s.locked));
            }
        }

        private static void Restore(GunModState mods, List<string> ids)
        {
            foreach (var id in ids)
                mods.SetSlot(ArsenalCatalog.Attachments.Find(a => a.id == id)); // SetSlot ignores null
        }
    }
}
