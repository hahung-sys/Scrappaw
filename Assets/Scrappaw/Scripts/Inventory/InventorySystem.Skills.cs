using System.Collections.Generic;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Inventory
{
    /// <summary>The four skills of the training station.</summary>
    public partial class InventorySystem
    {
        private readonly Dictionary<SkillId, int> _skills = new Dictionary<SkillId, int>();

        public int SkillLevel(SkillId id) => _skills.TryGetValue(id, out int level) ? level : 0;

        /// <summary>What the next level costs, null at the top.</summary>
        public StationUpgrade NextSkill(SkillId id) => At(StationCatalog.Get(id).steps, SkillLevel(id));

        /// <summary>0 without the skill, up to 0.45.</summary>
        public float SkillEffect(SkillId id) => SkillLevel(id) > 0 ? StationCatalog.Get(id).effect[SkillLevel(id) - 1] : 0f;

        /// <summary>The same for callers that may run before the inventory exists.</summary>
        public static float Skill(SkillId id) => Instance != null ? Instance.SkillEffect(id) : 0f;

        public int SkillLevelsDone { get { int n = 0; foreach (var level in _skills.Values) n += level; return n; } }

        public bool UpgradeSkill(SkillId id)
        {
            if (!RequireBunker() || StationLevel(StationId.Skills) == 0 || !Pay(NextSkill(id))) return false;
            _skills[id] = SkillLevel(id) + 1;
            SkillDef def = StationCatalog.Get(id);
            GameManager.Instance?.PushToast($"{def.name} lên cấp {SkillLevel(id)}/{def.steps.Length}: {def.shortEffect} {SkillEffect(id) * 100f:0}%!");
            return true;
        }
    }
}
