using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;

namespace Scrappaw.Inventory
{
    /// <summary>
    /// How far the player has come with the special guns: challenge counters and the parts brought home.
    /// Counters of one-raid challenges are only written down when the raid ends with an extraction.
    /// </summary>
    public class GunUnlocks
    {
        private const float ContainerPartChance = 0.35f;

        private readonly InventorySystem _inv;
        private readonly Dictionary<string, int> _settled = new Dictionary<string, int>();
        private readonly Dictionary<string, int> _thisRaid = new Dictionary<string, int>();
        public readonly HashSet<string> parts = new HashSet<string>();

        public GunUnlocks(InventorySystem inv) => _inv = inv;

        // ---------------------------------------------------------------- questions
        public int Settled(string goalId) => _settled.TryGetValue(goalId, out int n) ? n : 0;
        public bool Done(GunGoal goal) => Settled(goal.id) >= goal.target;

        /// <summary>What to show: during a raid the running count of one-raid challenges, too.</summary>
        public int Progress(GunGoal goal)
        {
            _thisRaid.TryGetValue(goal.id, out int now);
            return Mathf.Min(goal.target, Mathf.Max(Settled(goal.id), now));
        }

        public int StepsDone(GunUnlock unlock)
        {
            int n = 0;
            foreach (var goal in unlock.goals) if (Done(goal)) n++;
            foreach (var part in unlock.partIds) if (parts.Contains(part)) n++;
            return n;
        }

        /// <summary>Every condition met; only the price is left. Always true for ordinary guns.</summary>
        public bool Ready(string gunId)
        {
            GunUnlock unlock = GunUnlockCatalog.For(gunId);
            return unlock == null || StepsDone(unlock) == unlock.StepCount;
        }

        /// <summary>"17/25" for a single challenge, "2/4" steps for the others.</summary>
        public string ShortProgress(GunUnlock unlock)
            => unlock.StepCount == 1 ? $"{Progress(unlock.goals[0])}/{unlock.goals[0].target}" : $"{StepsDone(unlock)}/{unlock.StepCount}";

        public float Share(GunUnlock unlock)
        {
            float sum = 0f;
            foreach (var goal in unlock.goals) sum += Progress(goal) / (float)goal.target;
            foreach (var part in unlock.partIds) if (parts.Contains(part)) sum += 1f;
            return sum / unlock.StepCount;
        }

        // ---------------------------------------------------------------- counting
        public void BeginRaid() => _thisRaid.Clear();

        /// <param name="silent">It never got to react to the player.</param>
        public void OnPlayerKill(EnemyAI enemy, DamageSource source, bool silent)
        {
            Vector3 at = enemy.transform.position;
            if (source.gun != null && !source.explosive)
            {
                if (source.gun.category == WeaponCategory.Pistol) Count(GoalKind.PistolKill, at);
                if (source.gun.category == WeaponCategory.Shotgun) Count(GoalKind.ShotgunKill, at);
                Vector3 way = at - source.from;
                way.y = 0f;
                if (way.magnitude >= GunUnlockCatalog.FarDistance) Count(GoalKind.FarKill, at);
            }
            if (source.explosive) Count(GoalKind.BlastKill, at);
            if (silent) Count(GoalKind.SilentKill, at);
            if (enemy.archetype == EnemyArchetype.BossScar) Count(GoalKind.BossKill, at);
        }

        public void Count(GoalKind kind, Vector3 at)
        {
            foreach (var unlock in GunUnlockCatalog.All)
            {
                if (_inv.unlockedWeapons.Contains(unlock.gunId)) continue;
                foreach (var goal in unlock.goals)
                {
                    if (goal.kind != kind || Done(goal)) continue;
                    var book = goal.oneRaid ? _thisRaid : _settled;
                    book.TryGetValue(goal.id, out int n);
                    if (n >= goal.target) continue;
                    book[goal.id] = ++n;
                    FloatingCombatText.Spawn(at + Vector3.up * 0.9f, $"{n}/{goal.target}", Palette.UiAccent, 1.4f, unlock.gunId);
                    if (n < goal.target) continue;
                    if (goal.oneRaid) GameManager.Instance?.QueueToast("Đủ số địch cho thử thách! Giờ hãy rút lui an toàn để mở khóa:", unlock.gunId);
                    else Announce(unlock);
                }
            }
        }

        /// <summary>The player got out alive: one-raid challenges that were met now count for good.</summary>
        public void OnExtracted()
        {
            foreach (var unlock in GunUnlockCatalog.All)
                foreach (var goal in unlock.goals)
                {
                    if (!goal.oneRaid || Done(goal) || !_thisRaid.TryGetValue(goal.id, out int n) || n < goal.target) continue;
                    _settled[goal.id] = n;
                    Announce(unlock);
                }
            _thisRaid.Clear();
        }

        private void Announce(GunUnlock unlock)
        {
            if (!Ready(unlock.gunId))
                GameManager.Instance?.QueueToast($"★ Xong một điều kiện ({StepsDone(unlock)}/{unlock.StepCount}) của:", unlock.gunId);
            else if (unlock.stars > 1)
                GameManager.Instance?.QueueToast("★ ĐỦ ĐIỀU KIỆN! Tới bàn chế tạo của Tí để ráp:", unlock.gunId);
            else
                GameManager.Instance?.QueueToast("★ MỞ KHÓA! Mua được ở Cửa hàng:", unlock.gunId);
        }

        // ---------------------------------------------------------------- parts
        private bool Missing(string partId)
        {
            ItemDef def = ItemCatalog.Get(partId);
            return !parts.Contains(partId) && !_inv.unlockedWeapons.Contains(def.gunPartOf) && _inv.CountTotal(partId) == 0;
        }

        private string AnyMissing(string gunId)
        {
            var open = new List<string>();
            foreach (string part in GunUnlockCatalog.For(gunId).partIds) if (Missing(part)) open.Add(part);
            return open.Count > 0 ? open[Random.Range(0, open.Count)] : null;
        }

        /// <summary>The part hidden in this crate, or null. Nothing turns up twice.</summary>
        public ItemDef PartIn(LootCrate crate)
        {
            string id = null;
            if (!string.IsNullOrEmpty(crate.partOfGun)) id = AnyMissing(crate.partOfGun);
            else if (crate.guaranteedItemId == "boss_badge") id = "part_m82_scope";
            else if (crate.lootPool == "airdrop") id = "part_m82_receiver";
            else if (crate.requiredKeyId == "backroom_vip") id = "part_m82_barrel";
            else if (crate.requiredKeyId == "tech_room") id = "blueprint_m32";
            else if (crate.GetComponent<RaidSpawned>() == null && RaidMaps.Here.GetZoneAt(crate.transform.position).id == "container" && Random.value < ContainerPartChance)
                id = AnyMissing("gun_pkm");
            return id != null && Missing(id) ? ItemCatalog.Get(id) : null;
        }

        /// <summary>Home: parts leave the bags and are noted down for good.</summary>
        public void StoreParts()
        {
            var touched = new List<GunUnlock>();
            foreach (var unlock in GunUnlockCatalog.All)
                foreach (string id in unlock.partIds)
                {
                    int have = _inv.CountTotal(id);
                    if (have == 0) continue;
                    _inv.ConsumeItemFromAnyStorage(id, have);
                    if (parts.Add(id) && !touched.Contains(unlock)) touched.Add(unlock);
                }
            foreach (var unlock in touched) Announce(unlock);
        }

        // ---------------------------------------------------------------- saving
        public List<SavedStack> SaveGoals()
        {
            var list = new List<SavedStack>();
            foreach (var unlock in GunUnlockCatalog.All)
                foreach (var goal in unlock.goals)
                    if (Settled(goal.id) > 0) list.Add(new SavedStack { id = goal.id, count = Settled(goal.id) });
            return list;
        }

        public void Restore(List<SavedStack> goals, List<string> savedParts)
        {
            foreach (var unlock in GunUnlockCatalog.All)
            {
                foreach (var goal in unlock.goals)
                {
                    SavedStack saved = goals.Find(g => g.id == goal.id);
                    if (saved != null) _settled[goal.id] = Mathf.Clamp(saved.count, 0, goal.target);
                }
                foreach (string part in unlock.partIds)
                    if (savedParts.Contains(part)) parts.Add(part);
            }
            // Deeds from before the challenges existed are not forgotten
            if (Settled("boss_kills") == 0 && _inv.quests.Exists(q => q.id == "q8_boss" && q.completed)) _settled["boss_kills"] = 1;
            if (Settled("generator") == 0 && _inv.quests.Exists(q => q.id == "q9_power" && q.completed)) _settled["generator"] = 1;
        }
    }
}
