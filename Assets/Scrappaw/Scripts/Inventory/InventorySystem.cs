using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;

namespace Scrappaw.Inventory
{
    [System.Serializable]
    public class QuestState
    {
        public string id;
        public string npcName;
        public string title;
        public string description;
        public int progress;
        public int target;
        public int rewardCash;
        public bool completed;
        public string after;    // stays hidden until this quest is done
        public string[] itemIds = System.Array.Empty<string>(); // items the quest is about, shown as pictures
    }

    public partial class InventorySystem : MonoBehaviour
    {
        public static InventorySystem Instance { get; private set; }

        public const int MaxGymLevel = 4;
        public const int MaxBackpackLevel = 2;

        [Header("Capacities & Economy")]
        public int backpackCapacity = 16;
        public int turtleCapacity = 2;
        public float maxCarryWeight = 18f;
        public int cash = 450;

        [Header("Bunker Levels")]
        public int workbenchLevel = 1;
        public int kitchenLevel = 1;
        public int gymLevel = 0;
        public int backpackLevel = 0;

        [Header("Storages & Unlocks")]
        public List<ItemStack> backpack = new List<ItemStack>();
        public List<ItemStack> turtleSafe = new List<ItemStack>();
        public List<ItemStack> bunkerStash = new List<ItemStack>();
        public HashSet<string> registeredKeys = new HashSet<string>();
        public HashSet<string> unlockedAttachments = new HashSet<string>();
        public HashSet<string> unlockedWeapons = new HashSet<string>();
        public HashSet<string> unlockedArmors = new HashSet<string>();

        [Header("Quests")]
        public List<QuestState> quests = new List<QuestState>();

        /// <summary>Challenges and parts of the special guns.</summary>
        public GunUnlocks gunUnlocks;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            gunUnlocks = new GunUnlocks(this);
            SeedUnlocks();
            SeedStartingItems();
            SeedQuests();
        }

        private void SeedUnlocks()
        {
            foreach (var a in ArsenalCatalog.Attachments)
                if (a.unlockedByDefault) unlockedAttachments.Add(a.id);

            foreach (var g in ArsenalCatalog.Guns)
                if (g.price == 0) unlockedWeapons.Add(g.id);

            foreach (var m in ArsenalCatalog.Melees)
                if (m.price == 0) unlockedWeapons.Add(m.id);

            unlockedArmors.Add("arm_0");
            unlockedArmors.Add("arm_1");
        }

        private void SeedStartingItems()
        {
            backpack.Add(new ItemStack(ItemCatalog.Get("bandage"), 2, true));
            backpack.Add(new ItemStack(ItemCatalog.Get("fish_can"), 2, true));
            backpack.Add(new ItemStack(ItemCatalog.Get("energy_drink"), 1, true));
            backpack.Add(new ItemStack(ItemCatalog.Get("rounds_pistol"), 90));
            bunkerStash.Add(new ItemStack(ItemCatalog.Get("wood"), 3));
            bunkerStash.Add(new ItemStack(ItemCatalog.Get("screw"), 3));
            bunkerStash.Add(new ItemStack(ItemCatalog.Get("tape"), 2));
            bunkerStash.Add(new ItemStack(ItemCatalog.Get("warm_milk"), 2));
            SortStash();
        }

        private void SeedQuests()
        {
            quests.Clear();
            quests.Add(new QuestState { id = "q1_kills", npcName = "Sói (Vũ khí)", title = "1. Dọn dẹp vòng ngoài", description = "Hạ 3 kẻ địch", target = 3, rewardCash = 240 });
            quests.Add(new QuestState { id = "q2_bench", npcName = "Tí (Kỹ thuật)", title = "2. Gia cố Bàn Chế Tạo", description = "Gom 5 món vật liệu", itemIds = new[] { "wood", "screw", "tape" }, target = 5, rewardCash = 260 });
            quests.Add(new QuestState { id = "q3_food", npcName = "Bơ (Bếp)", title = "3. Nhu yếu phẩm dã chiến", description = "Mang về 3 món đồ ăn", itemIds = new[] { "fish_can", "warm_milk", "mre_pack" }, target = 3, rewardCash = 220 });
            quests.Add(new QuestState { id = "q4_melee", npcName = "Sói (Vũ khí)", title = "4. Cận chiến êm ái", description = "Hạ 2 địch bằng Vũ khí cận chiến", target = 2, rewardCash = 350 });
            quests.Add(new QuestState { id = "q5_smoke", npcName = "Sói (Vũ khí)", title = "5. Che mắt bằng Khói M18", description = "Ném 1 quả lựu đạn khói", itemIds = new[] { "thr_smoke" }, target = 1, rewardCash = 180 });
            quests.Add(new QuestState { id = "q6_crowbar", npcName = "Tí (Kỹ thuật)", title = "6. Tuyến thoát ngầm", description = "Cạy nắp cống E2 ở Hẻm Chợ Cũ và rút lui qua đó", itemIds = new[] { "melee_crowbar", "melee_axe" }, target = 1, rewardCash = 420 });
            quests.Add(new QuestState { id = "q7_battery", npcName = "Tạ (Gym)", title = "7. Nguồn điện hạng nặng", description = "Mang 1 bình về Căn cứ (nên cất vào Rùa Mai Két!)", itemIds = new[] { "car_battery" }, target = 1, rewardCash = 500 });
            quests.Add(new QuestState { id = "q8_boss", npcName = "Sói (Vũ khí)", title = "8. Trùm Kho Sau Chợ", description = "Hạ Đại Ca Sẹo tại Kho Hàng Sau Chợ, Hẻm Chợ Cũ", target = 1, rewardCash = 1000 });
            quests.Add(new QuestState { id = "q9_power", npcName = "Tí (Kỹ thuật)", title = "9. Thắp sáng Bãi Container", description = "Khởi động Máy Phát ở Trạm Biến Áp, Hẻm Chợ Cũ, bằng 1 trong", itemIds = new[] { "fuse", "fuel_can", "car_battery" }, target = 1, rewardCash = 380 });
            quests.Add(new QuestState { id = "q10_vault", npcName = "Sói (Vũ khí)", title = "10. Phá cửa Phòng Két", description = "Mở Cửa Phòng Két VIP trong Kho Sau Chợ, Hẻm Chợ Cũ", itemIds = new[] { "key_backroom", "melee_axe" }, target = 1, rewardCash = 450 });
            quests.Add(new QuestState { id = "q11_airdrop", npcName = "Tạ (Gym)", title = "11. Quà từ trên trời", description = "Lục Thùng Tiếp Tế Quân Sự được thả dù giữa trận", target = 1, rewardCash = 400 });
            // The forest: offered once the first boss is beaten
            const string first = "q8_boss";
            quests.Add(new QuestState { id = "q12_lakehouse", after = first, npcName = "Bơ (Bếp)", title = "12. Bữa cá của Ông Câu", description = "Lấy đồ ăn trong Tủ Nhà Sàn bên hồ, Rừng Cấm", itemIds = new[] { "fish_can" }, target = 1, rewardCash = 300 });
            quests.Add(new QuestState { id = "q13_bridge", after = first, npcName = "Tí (Kỹ thuật)", title = "13. Nối lại nhịp cầu", description = "Sửa 1 cây cầu gỗ gãy ở Rừng Cấm", itemIds = new[] { "wood" }, target = 1, rewardCash = 320 });
            quests.Add(new QuestState { id = "q14_tower", after = first, npcName = "Tí (Kỹ thuật)", title = "14. Bắt sóng", description = "Bật Tháp Viễn Thông ở Rừng Cấm bằng 1 trong", itemIds = new[] { "fuse", "car_battery" }, target = 1, rewardCash = 400 });
            quests.Add(new QuestState { id = "q15_sawvault", after = first, npcName = "Sói (Vũ khí)", title = "15. Két quân nhu", description = "Mở Phòng Két ở Xưởng Cưa Hoang, Rừng Cấm", itemIds = new[] { "key_sawmill" }, target = 1, rewardCash = 500 });
            quests.Add(new QuestState { id = "q16_hunter", after = first, npcName = "Sói (Vũ khí)", title = "16. Thợ săn bị săn", description = "Hạ Thợ Săn Chột ở Xưởng Cưa Hoang, Rừng Cấm", target = 1, rewardCash = 1200 });
            quests.Add(new QuestState { id = "q17_wall", after = first, npcName = "Sói (Vũ khí)", title = "17. Sau lớp gạch nứt", description = "Phá 1 tường nứt ở Hẻm Chợ Cũ. Lấy lựu đạn từ hộp M67 sau quầy lễ tân Nhà Trọ", itemIds = new[] { "thr_frag", "gun_m32" }, target = 1, rewardCash = 450 });
            quests.Add(new QuestState { id = "q18_dig", after = first, npcName = "Tí (Kỹ thuật)", title = "18. Của giấu dưới đất", description = "Đào 2 chỗ giấu đồ ở Hẻm Chợ Cũ", itemIds = new[] { "melee_crowbar", "melee_axe" }, target = 2, rewardCash = 360 });
            quests.Add(new QuestState { id = "q19_canal", after = first, npcName = "Tí (Kỹ thuật)", title = "19. Nối nhịp qua kênh", description = "Sửa 1 trong 2 cây cầu sang Hầm Kho Ngầm ở Hẻm Chợ Cũ", itemIds = new[] { "wood", "metal_pipe" }, target = 1, rewardCash = 420 });
            quests.Add(new QuestState { id = "q20_smith", after = first, npcName = "Sói (Vũ khí)", title = "20. Búa ở Bãi Phế Liệu", description = "Hạ Lão Thợ Rèn trên gò Bãi Phế Liệu, Hẻm Chợ Cũ", target = 1, rewardCash = 1200 });
            quests.Add(new QuestState { id = "q21_drain", after = first, npcName = "Tí (Kỹ thuật)", title = "21. Đường về qua kênh", description = "Rút lui qua cửa cống E5 ở Hẻm Chợ Cũ", target = 1, rewardCash = 500 });
            // The town: offered once the hunter is beaten, which also opens the way there
            const string town = "q16_hunter";
            quests.Add(new QuestState { id = "q22_redx", after = town, npcName = "Bơ (Bếp)", title = "22. Sau cánh cửa dấu X", description = "Mở Nhà Dấu X Đỏ ở Khu Nhà Ống, Bến Sắt. Chìa ở Trạm Gác phía bắc", itemIds = new[] { "key_redx" }, target = 1, rewardCash = 600 });
            quests.Add(new QuestState { id = "q23_colonel", after = town, npcName = "Sói (Vũ khí)", title = "23. Người giữ chìa", description = "Hạ Đại Tá Sắt ở Nhà Máy Điện, Bến Sắt. Hắn giữ", itemIds = new[] { "key_vestibule" }, target = 1, rewardCash = 1300 });
            quests.Add(new QuestState { id = "q24_vestibule", after = town, npcName = "Tí (Kỹ thuật)", title = "24. Tiền Sảnh K-09", description = "Xuống hầm trong Chợ Ngầm, Bến Sắt, rồi rút lui qua G5", itemIds = new[] { "key_vestibule" }, target = 1, rewardCash = 900 });
        }

        /// <summary>Quests that have been offered; the others are not shown and do not count yet.</summary>
        public bool IsOffered(QuestState q) => string.IsNullOrEmpty(q.after) || q.completed || quests.Exists(o => o.id == q.after && o.completed);
        public List<QuestState> OfferedQuests => quests.FindAll(IsOffered);

        public float EffectiveMaxWeight
        {
            get
            {
                float bonus = (PlayerController.Instance != null && PlayerController.Instance.activeMeal != null)
                    ? PlayerController.Instance.activeMeal.bonusCarryWeight : 0f;
                return maxCarryWeight + bonus + CharmPower(CharmId.Turtle);
            }
        }

        public float CurrentWeight
        {
            get
            {
                float w = 0f;
                foreach (var s in backpack) w += s.TotalWeight;
                return w;
            }
        }

        public float GetWeightSpeedMultiplier()
        {
            float ratio = CurrentWeight / Mathf.Max(1f, EffectiveMaxWeight);
            if (ratio <= 0.72f) return 1f;
            if (ratio <= 1.0f) return Mathf.Lerp(1f, 0.80f, (ratio - 0.72f) / 0.28f);
            return 0.60f;
        }

        public bool IsQuestWantedItem(ItemDef def)
        {
            if (def == null) return false;
            if (!string.IsNullOrEmpty(def.gunPartOf)) return true;
            if (string.IsNullOrEmpty(def.questTag)) return false;
            foreach (var q in quests)
            {
                if (q.completed) continue;
                if (def.questTag == "workbench" && q.id == "q2_bench") return true;
                if (def.questTag == "kitchen"   && q.id == "q3_food") return true;
                if (def.questTag == "gym"       && q.id == "q7_battery") return true;
                if (def.questTag == "boss"      && q.id == "q8_boss") return true;
            }
            return false;
        }

        /// <summary>Everything picked up since the last deploy, for the in-raid backpack screen.</summary>
        public readonly List<ItemStack> raidFinds = new List<ItemStack>();
        public int RaidFindCount { get { int n = 0; foreach (var s in raidFinds) n += (s.count + s.def.bundle - 1) / s.def.bundle; return n; } }
        public int RaidFindValue { get { int v = 0; foreach (var s in raidFinds) v += s.TotalValue; return v; } }
        public void ClearRaidFinds()
        {
            raidFinds.Clear();
            _roundsLeft.Clear();
        }

        // Rounds still inside guns that were put away in the streets, by gun id
        private readonly Dictionary<string, int> _roundsLeft = new Dictionary<string, int>();

        /// <summary>A save from before rounds were items gets a first supply for both guns.</summary>
        public void IssueStarterAmmo(PlayerController p)
        {
            foreach (var gun in new[] { p.primaryGun, p.secondaryGun })
            {
                ItemDef rounds = ItemCatalog.Get(gun.AmmoId);
                if (CountTotal(rounds.id) == 0) Give(rounds, Mathf.Min(rounds.maxStack, rounds.bundle * 3));
            }
        }

        /// <summary>Into the bags, or into the stash when they are full.</summary>
        private void Give(ItemDef item, int count)
        {
            if (!TryAddItem(item, count)) AddToStashMerged(new ItemStack(item, count));
        }

        public void BuyAmmo(ItemDef rounds)
        {
            if (!RequireBunker() || rounds == null || !rounds.IsAmmo) return;
            if (cash < rounds.BundlePrice) { GameManager.Instance?.PushToast($"Thiếu Xu! Cần {rounds.BundlePrice} Xu để mua", rounds.id); return; }
            if (rounds.scarce)
            {
                if (ScarceLeft(rounds) <= 0) { GameManager.Instance?.PushToast("Hết hàng! Sói chỉ kiếm thêm được sau mỗi trận:", rounds.id); return; }
                _scarceBought.TryGetValue(rounds.id, out int bought);
                _scarceBought[rounds.id] = bought + 1;
            }
            cash -= rounds.BundlePrice;
            Give(rounds, rounds.bundle);
            AudioSynth.Play("reload", 0.6f);
        }

        // Rounds for the heaviest guns: the shop only has a few bundles between two raids
        private const int ScarceStock = 2;
        private readonly Dictionary<string, int> _scarceBought = new Dictionary<string, int>();

        public int ScarceLeft(ItemDef rounds) => ScarceStock - (_scarceBought.TryGetValue(rounds.id, out int n) ? n : 0);

        /// <summary>A new raid: the shop has bundles again, and scarce rounds from the free practice in the bunker are gone.</summary>
        public void RestockScarceAmmo()
        {
            _scarceBought.Clear();
            foreach (var gun in ArsenalCatalog.Guns) if (IsScarce(gun)) _roundsLeft.Remove(gun.id);
        }

        public List<SavedStack> SaveScarceBought()
        {
            var list = new List<SavedStack>();
            foreach (var pair in _scarceBought) list.Add(new SavedStack { id = pair.Key, count = pair.Value });
            return list;
        }

        public void RestoreScarceBought(List<SavedStack> saved)
        {
            _scarceBought.Clear();
            foreach (var s in saved) _scarceBought[s.id] = s.count;
        }

        /// <summary>Scarce rounds are never handed out for free, so what is left in the guns goes back into the bags.</summary>
        public void UnloadScarceRounds()
        {
            var p = PlayerController.Instance;
            if (p == null) return;
            Unload(p.primaryGun, p.primaryAmmo);
            Unload(p.secondaryGun, p.secondaryAmmo);
            if (IsScarce(p.primaryGun)) p.primaryAmmo = 0;
            if (IsScarce(p.secondaryGun)) p.secondaryAmmo = 0;
            foreach (var pair in _roundsLeft) Unload(ArsenalCatalog.GetGun(pair.Key), pair.Value);
            _roundsLeft.Clear();
        }

        private static bool IsScarce(GunDef gun) => gun != null && ItemCatalog.Get(gun.AmmoId).scarce;

        private void Unload(GunDef gun, int count)
        {
            if (IsScarce(gun) && count > 0) Give(ItemCatalog.Get(gun.AmmoId), count);
        }

        public bool TryAddItem(ItemDef def, int count = 1)
        {
            if (!AddToBags(def, count)) return false;
            NoteTrophy(def);
            if (GameManager.Instance != null && GameManager.Instance.IsRaidActive)
            {
                var found = raidFinds.Find(s => s.def.id == def.id);
                if (found != null) found.count += count;
                else raidFinds.Add(new ItemStack(def, count));
                LootFeed.Add(def, count);
            }
            return true;
        }

        private bool AddToBags(ItemDef def, int count)
        {
            if (def == null) return false;

            // Instant field weapon / attachment unlock when found in Weapon Crates!
            if (!string.IsNullOrEmpty(def.unlocksGunId))
            {
                if (!unlockedWeapons.Contains(def.unlocksGunId))
                {
                    unlockedWeapons.Add(def.unlocksGunId);
                    AudioSynth.Play("rare", 0.85f);
                    GameManager.Instance?.PushToast("★ NHẶT ĐƯỢC SÚNG MỚI! Giữ [E] để cầm luôn, hoặc đổi ở tab Độ Súng", def.unlocksGunId);
                }
                else
                {
                    cash += def.value;
                    GameManager.Instance?.PushToast($"Đã có súng này → Quy đổi +{def.value} Xu!", def.unlocksGunId);
                }
                PlayerController.Instance?.OfferGun(def.unlocksGunId);
                return true;
            }

            if (!string.IsNullOrEmpty(def.unlocksAttachmentId))
            {
                if (!unlockedAttachments.Contains(def.unlocksAttachmentId))
                {
                    unlockedAttachments.Add(def.unlocksAttachmentId);
                    AudioSynth.Play("rare", 0.85f);
                    GameManager.Instance?.PushToast("★ MỞ KHÓA PHỤ KIỆN! (Gắn ở tab Độ Súng)", def.unlocksAttachmentId);
                }
                else
                {
                    cash += def.value;
                    GameManager.Instance?.PushToast($"Phụ kiện trùng → Quy đổi +{def.value} Xu!", def.unlocksAttachmentId);
                }
                return true;
            }

            // All or nothing: a pickup that only half fits stays where it is
            int room = Space(backpack, backpackCapacity, def) + Space(turtleSafe, turtleCapacity, def);
            if (room < count) return false;
            count = FillStacks(backpack, def, count);
            count = FillStacks(turtleSafe, def, count);
            count = AddStacks(backpack, backpackCapacity, def, count);
            AddStacks(turtleSafe, turtleCapacity, def, count);
            return true;
        }

        private static int Space(List<ItemStack> bag, int capacity, ItemDef def)
        {
            int space = Mathf.Max(0, capacity - bag.Count) * def.maxStack;
            foreach (var s in bag) if (s.def.id == def.id) space += Mathf.Max(0, def.maxStack - s.count);
            return space;
        }

        /// <summary>Tops up stacks of the same item. Returns how many are left over.</summary>
        private static int FillStacks(List<ItemStack> bag, ItemDef def, int count)
        {
            foreach (var s in bag)
            {
                if (count <= 0) break;
                if (s.def.id != def.id || s.count >= def.maxStack) continue;
                int add = Mathf.Min(count, def.maxStack - s.count);
                s.count += add;
                count -= add;
            }
            return count;
        }

        private static int AddStacks(List<ItemStack> bag, int capacity, ItemDef def, int count)
        {
            while (count > 0 && bag.Count < capacity)
            {
                int add = Mathf.Min(count, def.maxStack);
                bag.Add(new ItemStack(def, add));
                count -= add;
            }
            return count;
        }

        public bool FitsInTurtle(ItemStack stack) => turtleSafe.Count < turtleCapacity || Space(turtleSafe, turtleCapacity, stack.def) >= stack.count;

        /// <summary>Moves a whole stack, into a free slot or on top of stacks of the same item.</summary>
        private static bool MoveStack(List<ItemStack> from, int index, List<ItemStack> to, int capacity)
        {
            if (index < 0 || index >= from.Count) return false;
            ItemStack stack = from[index];
            if (to.Count < capacity) to.Add(stack);
            else if (Space(to, capacity, stack.def) >= stack.count) FillStacks(to, stack.def, stack.count);
            else return false;
            from.RemoveAt(index);
            AudioSynth.Play("loot", 0.5f);
            return true;
        }

        public void ToggleLockSlot(int index)
        {
            if (index < 0 || index >= backpack.Count) return;
            backpack[index].locked = !backpack[index].locked;
            AudioSynth.Play("reload", 0.35f, 0.15f);
        }

        public void MoveBackpackToTurtle(int index)
        {
            if (!MoveStack(backpack, index, turtleSafe, turtleCapacity)) GameManager.Instance?.PushToast("Rùa Mai Két đã đầy!");
        }

        public void MoveTurtleToBackpack(int index)
        {
            if (!MoveStack(turtleSafe, index, backpack, backpackCapacity)) GameManager.Instance?.PushToast("Ba lô đã đầy!");
        }

        /// <summary>Trading, crafting, cooking and training only exist in the bunker, never mid-raid.</summary>
        private static bool RequireBunker()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.InBunker) return true;
            gm.PushToast("Chỉ mua bán & chế tạo được trong Căn cứ!");
            return false;
        }

        /// <summary>Home from a raid: everything stays in the backpack for the next one, only keys are noted down for good.</summary>
        public void SortRaidLoot()
        {
            RegisterAllKeysInInventory();
            EvaluateCollectionQuests();
        }

        /// <summary>The "store everything" button: empties the whole backpack, locked slots included.</summary>
        public void DepositEverythingToStash()
        {
            if (!RequireBunker()) return;
            int stacks = backpack.Count;
            for (int i = stacks - 1; i >= 0; i--)
            {
                ItemStack stack = backpack[i];
                backpack.RemoveAt(i);
                stack.locked = false; // locks only mean something inside the backpack
                AddToStashMerged(stack);
            }
            SortRaidLoot();
            AudioSynth.Play("loot", 0.6f);
            GameManager.Instance?.PushToast(stacks > 0 ? $"Đã cất toàn bộ Ba lô ({stacks} ô) vào Kho." : "Ba lô đang trống.");
        }

        /// <summary>Stores one backpack stack.</summary>
        public void DepositStack(int index)
        {
            if (!RequireBunker() || index < 0 || index >= backpack.Count) return;
            ItemStack stack = backpack[index];
            backpack.RemoveAt(index);
            stack.locked = false;
            AddToStashMerged(stack);
            RegisterAllKeysInInventory();
            EvaluateCollectionQuests();
            AudioSynth.Play("loot", 0.5f);
        }

        private void AddToStashMerged(ItemStack stack)
        {
            foreach (var s in bunkerStash)
            {
                if (s.def.id == stack.def.id && s.count < stack.def.maxStack)
                {
                    int add = Mathf.Min(stack.count, stack.def.maxStack - s.count);
                    s.count += add;
                    stack.count -= add;
                    if (stack.count <= 0) return;
                }
            }
            if (stack.count <= 0) return;
            bunkerStash.Add(stack);
            SortStash();
        }

        /// <summary>Moves up to <paramref name="amount"/> of a stash stack into the backpack; what does not fit stays.</summary>
        public void WithdrawFromStash(int index, int amount)
        {
            if (!RequireBunker() || index < 0 || index >= bunkerStash.Count) return;
            ItemStack source = bunkerStash[index];
            int wanted = Mathf.Min(amount, source.count);
            int left = wanted;

            foreach (var s in backpack)
            {
                if (left <= 0) break;
                if (s.def.id != source.def.id || s.count >= s.def.maxStack) continue;
                int add = Mathf.Min(left, s.def.maxStack - s.count);
                s.count += add;
                left -= add;
            }
            if (left > 0 && backpack.Count < backpackCapacity)
            {
                backpack.Add(new ItemStack(source.def, left));
                left = 0;
            }

            int moved = wanted - left;
            if (moved == 0)
            {
                GameManager.Instance?.PushToast("Ba lô đã đầy, không lấy thêm được!");
                return;
            }
            source.count -= moved;
            if (source.count <= 0) bunkerStash.RemoveAt(index);
            AudioSynth.Play("loot", 0.5f);
        }

        public bool ConsumeItemFromAnyStorage(string itemId, int amount)
        {
            if (CountTotal(itemId) < amount) return false;
            int rem = amount;
            foreach (var list in new[] { bunkerStash, backpack, turtleSafe })
            {
                for (int i = list.Count - 1; i >= 0 && rem > 0; i--)
                {
                    if (list[i].def.id == itemId)
                    {
                        int take = Mathf.Min(rem, list[i].count);
                        list[i].count -= take;
                        rem -= take;
                        if (list[i].count <= 0) list.RemoveAt(i);
                    }
                }
            }
            return true;
        }

        public void CraftMedkitFromScrap()
        {
            if (!RequireBunker()) return;
            if (StationLevel(StationId.Medic) > 0) { GameManager.Instance?.PushToast("Đã chuyển sang Trạm Y Tế:", "medkit"); return; }
            if (!ConsumeItemFromAnyStorage("cloth", 1) && !ConsumeItemFromAnyStorage("tape", 1))
            {
                GameManager.Instance?.PushToast("Trong Kho/Ba lô phải có 1 trong 2 món:", "cloth", "tape");
                return;
            }
            Give(ItemCatalog.Get("medkit"), 1);
            AudioSynth.Play("heal", 0.7f);
            GameManager.Instance?.PushToast("Chế tạo thành công +1", "medkit");
        }

        public void CraftSuppressorFromScrap()
        {
            if (!RequireBunker()) return;
            if (unlockedAttachments.Contains("muz_supp"))
            {
                GameManager.Instance?.PushToast("Bạn đã có món này rồi!", "muz_supp");
                return;
            }
            if ((CountTotal("screw") + CountTotal("metal_pipe")) >= 2 && CountTotal("tape") >= 1)
            {
                for (int i = 0; i < 2; i++)
                    if (!ConsumeItemFromAnyStorage("screw", 1)) ConsumeItemFromAnyStorage("metal_pipe", 1);
                ConsumeItemFromAnyStorage("tape", 1);
                unlockedAttachments.Add("muz_supp");
                AudioSynth.Play("rare", 0.8f);
                GameManager.Instance?.PushToast("Chế tạo thành công! (lắp ở tab Độ Súng)", "muz_supp");
            }
            else
            {
                GameManager.Instance?.PushToast("Cần 2 ốc hoặc ống thép + 1 băng keo:", "screw", "metal_pipe", "tape");
            }
        }

        public bool HasIngredients(MealBuffDef meal)
            => CountTotal(meal.ingredientId) >= meal.ingredientCount && (meal.extraId == null || CountTotal(meal.extraId) > 0);

        public void CookMeal(MealBuffDef meal)
        {
            if (!RequireBunker()) return;
            if (meal == null || PlayerController.Instance == null) return;
            if (kitchenLevel < meal.kitchenLevel) { GameManager.Instance?.PushToast($"Cần Bếp cấp {meal.kitchenLevel} để nấu", meal.id); return; }
            if (!HasIngredients(meal))
            {
                if (meal.extraId == null) GameManager.Instance?.PushToast($"Thiếu nguyên liệu: cần {meal.ingredientCount}x", meal.ingredientId);
                else GameManager.Instance?.PushToast("Thiếu nguyên liệu, cần cả hai món:", meal.ingredientId, meal.extraId);
                return;
            }
            ConsumeItemFromAnyStorage(meal.ingredientId, meal.ingredientCount);
            if (meal.extraId != null) ConsumeItemFromAnyStorage(meal.extraId, 1);
            PlayerController.Instance.ApplyMealBuff(meal);
            AudioSynth.Play("heal", 0.75f);
            GameManager.Instance?.PushToast($"Ngon tuyệt! {meal.description}", meal.id);
        }

        public bool BuyOrEquipAttachment(AttachmentDef att, GunModState targetMods)
        {
            if (att == null || targetMods == null) return false;
            if (!unlockedAttachments.Contains(att.id))
            {
                if (!RequireBunker()) return false;
                if (cash < att.price)
                {
                    GameManager.Instance?.PushToast($"Thiếu Xu! Cần {att.price} Xu để mua", att.id);
                    return false;
                }
                cash -= att.price;
                unlockedAttachments.Add(att.id);
                AudioSynth.Play("rare", 0.7f);
            }
            else
            {
                AudioSynth.Play("reload", 0.55f);
            }
            targetMods.SetSlot(att);
            PlayerController.Instance?.UpdateWeaponVisual();
            return true;
        }

        public void BuyOrEquipGun(GunDef gun, bool asPrimary)
        {
            var p = PlayerController.Instance;
            if (p == null || gun == null) return;
            if (!unlockedWeapons.Contains(gun.id))
            {
                if (!RequireBunker()) return;
                if (!gunUnlocks.Ready(gun.id)) { GameManager.Instance?.PushToast("Chưa đủ điều kiện mở khóa:", gun.id); return; }
                if (cash < gun.price) { GameManager.Instance?.PushToast($"Thiếu Xu! Cần {gun.price} Xu để mua", gun.id); return; }
                cash -= gun.price;
                unlockedWeapons.Add(gun.id);
                AudioSynth.Play("rare", 0.75f);
                int gift = GunUnlockCatalog.For(gun.id)?.freeRounds ?? 0;
                if (gift > 0) Give(ItemCatalog.Get(gun.AmmoId), gift);
            }
            // Out in the streets a gun comes up as it was put away, empty the first time: changing guns must not beat reloading
            int mag = p.EffectiveMagSize(gun, asPrimary ? p.primaryMods : p.secondaryMods);
            if (GameManager.Instance != null && !GameManager.Instance.InBunker)
            {
                GunDef old = asPrimary ? p.primaryGun : p.secondaryGun;
                if (old == gun) return;
                if (old != null) _roundsLeft[old.id] = asPrimary ? p.primaryAmmo : p.secondaryAmmo;
                _roundsLeft.TryGetValue(gun.id, out int left);
                _roundsLeft.Remove(gun.id);
                mag = Mathf.Min(left, mag);
                ItemDef rounds = ItemCatalog.Get(gun.AmmoId); // a smaller magazine in this slot: the rest stays with the cat
                if (left > mag && !AddToBags(rounds, left - mag)) GroundPickup.Drop(rounds, left - mag, 0, p.transform.position);
            }
            if (asPrimary)
            {
                p.primaryGun = gun;
                p.primaryAmmo = mag;
                p.SwitchSlot(ActiveSlotType.PrimaryGun);
            }
            else
            {
                p.secondaryGun = gun;
                p.secondaryAmmo = mag;
                p.SwitchSlot(ActiveSlotType.SecondaryGun);
            }
        }

        public void BuyOrEquipMelee(MeleeDef melee)
        {
            if (!RequireBunker()) return;
            var p = PlayerController.Instance;
            if (p == null || melee == null) return;
            if (!unlockedWeapons.Contains(melee.id))
            {
                if (cash < melee.price) { GameManager.Instance?.PushToast($"Thiếu Xu! Cần {melee.price} Xu để mua", melee.id); return; }
                cash -= melee.price;
                unlockedWeapons.Add(melee.id);
                AudioSynth.Play("rare", 0.75f);
            }
            p.equippedMelee = melee;
            p.SwitchSlot(ActiveSlotType.Melee);
        }

        public void BuyOrEquipArmor(ArmorDef armor)
        {
            if (!RequireBunker()) return;
            var p = PlayerController.Instance;
            if (p == null || armor == null) return;
            if (!unlockedArmors.Contains(armor.id))
            {
                if (cash < armor.price) { GameManager.Instance?.PushToast($"Thiếu Xu! Cần {armor.price} Xu để mua", armor.id); return; }
                cash -= armor.price;
                unlockedArmors.Add(armor.id);
                AudioSynth.Play("rare", 0.75f);
            }
            p.EquipArmor(armor);
            GameManager.Instance?.PushToast($"Đã mặc giáp cấp {armor.armorTier} ({armor.maxArmorPoints:0} điểm)", armor.id);
        }

        public void RegisterAllKeysInInventory()
        {
            foreach (var list in new[] { backpack, turtleSafe, bunkerStash })
            {
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    if (list[i].def.isKey && !string.IsNullOrEmpty(list[i].def.keyDoorId))
                    {
                        registeredKeys.Add(list[i].def.keyDoorId);
                        GameManager.Instance?.PushToast("Đã quét lưu chìa vĩnh viễn!", list[i].def.id);
                        list.RemoveAt(i);
                    }
                }
            }
        }

        public bool IsKeyRegistered(string doorId) => registeredKeys.Contains(doorId);

        /// <summary>Key works if it was scanned in the bunker OR is physically carried this raid.</summary>
        public bool HasKeyFor(string doorId)
        {
            if (string.IsNullOrEmpty(doorId)) return false;
            if (registeredKeys.Contains(doorId)) return true;
            foreach (var s in backpack) if (s.def.isKey && s.def.keyDoorId == doorId) return true;
            foreach (var s in turtleSafe) if (s.def.isKey && s.def.keyDoorId == doorId) return true;
            return false;
        }

        /// <summary>Count only what the player physically carries (backpack + turtle), not the bunker stash.</summary>
        public int CountInRaidBags(string itemId)
        {
            int c = 0;
            foreach (var s in backpack) if (s.def.id == itemId) c += s.count;
            foreach (var s in turtleSafe) if (s.def.id == itemId) c += s.count;
            return c;
        }

        public bool ConsumeFromRaidBags(string itemId, int amount)
        {
            if (CountInRaidBags(itemId) < amount) return false;
            int rem = amount;
            foreach (var list in new[] { backpack, turtleSafe })
            {
                for (int i = list.Count - 1; i >= 0 && rem > 0; i--)
                {
                    if (list[i].def.id != itemId) continue;
                    int take = Mathf.Min(rem, list[i].count);
                    list[i].count -= take;
                    rem -= take;
                    if (list[i].count <= 0) list.RemoveAt(i);
                }
            }
            return true;
        }

        /// <summary>Slot that [H] would use now; when nothing is needed, the one shown as ready. -1 without medicine or food.</summary>
        public int NextHealingSlot()
        {
            int best = BestHealingSlot(PlayerController.Instance);
            for (int i = backpack.Count - 1; i >= 0 && best < 0; i--)
                if (backpack[i].def.healAmount > 0f) best = i;
            return best;
        }

        /// <summary>The item that helps most and wastes least, or -1 when the cat needs none of them.</summary>
        private int BestHealingSlot(PlayerController p)
        {
            if (p == null) return -1;
            float hurt = p.maxHp - p.hp;
            float tired = p.stamina < p.maxStamina * 0.7f ? p.maxStamina - p.stamina : 0f;
            int best = -1;
            float bestScore = float.MinValue;
            for (int i = backpack.Count - 1; i >= 0; i--)
            {
                ItemDef def = backpack[i].def;
                float full = HealAmount(def), heal = Mathf.Min(full, hurt), rest = Mathf.Min(def.staminaRestore, tired), calm = Mathf.Min(def.spookRestore, p.spooked);
                if (heal < 1f && rest < 1f && calm < 5f) continue;
                float score = heal + (rest + calm) * 0.35f - (full - heal) * 0.5f;
                if (score > bestScore) { bestScore = score; best = i; }
            }
            return best;
        }

        public bool UseBestHealingItem(PlayerController p)
        {
            int i = BestHealingSlot(p);
            if (i < 0) return false;
            ItemDef def = backpack[i].def;
            p.hp = Mathf.Min(p.maxHp, p.hp + HealAmount(def));
            p.stamina = Mathf.Min(p.maxStamina, p.stamina + def.staminaRestore);
            p.spooked = Mathf.Max(0f, p.spooked - def.spookRestore);
            if (--backpack[i].count <= 0) backpack.RemoveAt(i);
            GameManager.Instance?.PushToast("Đã dùng", def.id);
            return true;
        }

        public void OnPlayerDeathApplyLoss(bool keepWeapons)
        {
            if (!keepWeapons)
            {
                for (int i = backpack.Count - 1; i >= 0; i--)
                    if (!backpack[i].locked) backpack.RemoveAt(i);
            }
            GameManager.Instance?.PushToast($"Đồ trong Rùa Mai Két ({turtleSafe.Count} ô) đã được bảo toàn!");
        }

        public void CraftGrenadeRefill()
        {
            if (!RequireBunker()) return;
            if (cash < GrenadeRefillCost) { GameManager.Instance?.PushToast($"Cần {GrenadeRefillCost} Xu để nạp đầy đồ ném."); return; }
            cash -= GrenadeRefillCost;
            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.throwCounts[0] = 3;
                PlayerController.Instance.throwCounts[1] = 3;
                PlayerController.Instance.throwCounts[2] = 3;
            }
            AudioSynth.Play("reload", 0.65f);
            GameManager.Instance?.PushToast("Đã nạp đầy cả 3 ô Đồ Ném!");
        }

        private void ApplyBackpackLevel()
        {
            backpackLevel++;
            backpackCapacity += 7;
            maxCarryWeight += 4f;
        }

        private void ApplyGymLevel()
        {
            gymLevel++;
            maxCarryWeight += 5f;
            turtleCapacity = Mathf.Min(6, turtleCapacity + 1);
            var p = PlayerController.Instance;
            if (p == null) return;
            p.maxHp += 20f;
            p.hp = p.maxHp;
            p.maxStamina += 22f;
        }

        /// <summary>Re-applies saved upgrades on a fresh scene, so rebalanced bonuses also reach old saves.</summary>
        public void RestoreUpgrades(int gym, int pack, int workbench, int kitchen)
        {
            workbenchLevel = Mathf.Clamp(workbench, 1, MaxWorkbenchLevel);
            kitchenLevel = Mathf.Clamp(kitchen, 1, MaxKitchenLevel);
            while (gymLevel < Mathf.Min(gym, MaxGymLevel)) ApplyGymLevel();
            while (backpackLevel < Mathf.Min(pack, MaxBackpackLevel)) ApplyBackpackLevel();
        }

        public void AddQuestProgress(string questId, int amount = 1)
        {
            if ((questId == "q17_wall" || questId == "q18_dig" || questId == "q19_canal" || questId == "q20_smith" || questId == "q21_drain")
                && RaidMaps.Here.id != RaidMapId.HemChoCu) return;
            foreach (var q in quests)
            {
                if (q.id == questId && !q.completed && IsOffered(q))
                {
                    q.progress = Mathf.Min(q.target, q.progress + amount);
                    if (q.progress >= q.target)
                    {
                        q.completed = true;
                        cash += q.rewardCash;
                        AudioSynth.Play("rare", 0.8f);
                        GameManager.Instance?.PushToast($"★ Hoàn thành: {q.title} (+{q.rewardCash} Xu)");
                        foreach (RaidMapDef map in RaidMaps.All)
                            if (map.unlockQuest == q.id) GameManager.Instance?.QueueToast($"★ Đã mở {map.number}: {map.name}! Chọn ở Bảng Xuất Kích.");
                    }
                    break;
                }
            }
        }

        public void EvaluateCollectionQuests()
        {
            int benchCount = CountTotal("wood") + CountTotal("screw") + CountTotal("tape");
            int foodCount = CountTotal("fish_can") + CountTotal("warm_milk") + CountTotal("mre_pack");
            int batteryCount = CountTotal("car_battery");

            SetQuestFloor("q2_bench", benchCount);
            SetQuestFloor("q3_food", foodCount);
            SetQuestFloor("q7_battery", batteryCount);
        }

        private void SetQuestFloor(string id, int value)
        {
            foreach (var q in quests)
            {
                if (q.id == id && !q.completed && value > q.progress)
                    AddQuestProgress(id, value - q.progress);
            }
        }

        public int CountTotal(string itemId)
        {
            int c = 0;
            foreach (var s in backpack) if (s.def.id == itemId) c += s.count;
            foreach (var s in turtleSafe) if (s.def.id == itemId) c += s.count;
            foreach (var s in bunkerStash) if (s.def.id == itemId) c += s.count;
            return c;
        }
    }
}
