using System.Collections.Generic;

namespace Scrappaw.Data
{
    /// <summary>What has to happen for a challenge to move on by one.</summary>
    public enum GoalKind { PistolKill, ShotgunKill, SilentKill, FarKill, BossKill, BlastKill, StartGenerator }

    [System.Serializable]
    public class GunGoal
    {
        public string id;
        public GoalKind kind;
        public string text;
        public int target;
        public bool oneRaid; // counted within one raid and only settled by getting out alive
    }

    /// <summary>What it takes before a special gun can be had. One star is bought afterwards, two stars are assembled.</summary>
    [System.Serializable]
    public class GunUnlock
    {
        public string gunId;
        public int stars;
        public GunGoal[] goals;
        public string[] partIds = System.Array.Empty<string>();
        public int freeRounds; // come with the gun, so that it can be tried out

        public int StepCount => goals.Length + partIds.Length;
    }

    public static class GunUnlockCatalog
    {
        /// <summary>From here on a kill counts as a long shot: about as far as a scoped rifle shows on screen.</summary>
        public const float FarDistance = 22f;

        public static readonly GunUnlock[] All =
        {
            new GunUnlock
            {
                gunId = "gun_glock18", stars = 1,
                goals = new[] { new GunGoal { id = "pistol_kills", kind = GoalKind.PistolKill, target = 25, text = "Hạ địch bằng súng ngắn" } }
            },
            new GunUnlock
            {
                gunId = "gun_aa12", stars = 1,
                goals = new[] { new GunGoal { id = "shotgun_raid", kind = GoalKind.ShotgunKill, target = 3, oneRaid = true, text = "Hạ bằng súng hoa cải trong 1 trận rồi rút lui an toàn" } }
            },
            new GunUnlock
            {
                gunId = "gun_asval", stars = 1,
                goals = new[] { new GunGoal { id = "silent_raid", kind = GoalKind.SilentKill, target = 5, oneRaid = true, text = "Hạ địch khi chúng chưa kịp phát hiện, trong 1 trận rồi rút lui" } }
            },
            new GunUnlock
            {
                gunId = "gun_m82", stars = 2, freeRounds = 10,
                goals = new[] { new GunGoal { id = "far_kills", kind = GoalKind.FarKill, target = 10, text = $"Hạ địch từ xa {FarDistance:0} m trở lên" } },
                partIds = new[] { "part_m82_barrel", "part_m82_receiver", "part_m82_scope" }
            },
            new GunUnlock
            {
                gunId = "gun_pkm", stars = 2,
                goals = new[] { new GunGoal { id = "boss_kills", kind = GoalKind.BossKill, target = 3, text = "Hạ Đại Ca Sẹo" } },
                partIds = new[] { "part_pkm_barrel", "part_pkm_receiver", "part_pkm_box" }
            },
            new GunUnlock
            {
                gunId = "gun_m32", stars = 2, freeRounds = 6,
                goals = new[]
                {
                    new GunGoal { id = "blast_kills", kind = GoalKind.BlastKill, target = 10, text = "Hạ địch bằng lựu đạn, bom xăng hoặc bình gas" },
                    new GunGoal { id = "generator", kind = GoalKind.StartGenerator, target = 1, text = "Khởi động Máy Phát ở Trạm Biến Áp hoặc Tháp Viễn Thông" }
                },
                partIds = new[] { "blueprint_m32" }
            }
        };

        private static Dictionary<string, GunUnlock> _byGun;

        /// <summary>Null for the ordinary guns, which only cost money.</summary>
        public static GunUnlock For(string gunId)
        {
            if (_byGun == null)
            {
                _byGun = new Dictionary<string, GunUnlock>();
                foreach (var u in All) _byGun[u.gunId] = u;
            }
            return gunId != null && _byGun.TryGetValue(gunId, out GunUnlock unlock) ? unlock : null;
        }

        public static int Stars(string gunId) => For(gunId)?.stars ?? 0;
    }
}
