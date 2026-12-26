using System.Collections.Generic;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// How an enemy handles a gun. Enemies are slower and worse shots than the player, so they have numbers of their own;
    /// the model in their paws and the rounds in their pockets are those of the real gun.
    /// </summary>
    public class EnemyGun
    {
        public string gunId, sound;
        public int burst = 1, pellets = 1, armorPen = 1;
        public float gap = 0.1f, damage, spread, cone, speed = 23f, range = 22f, cooldown, near = 5.5f, far = 11f;

        public GunDef Model => ArsenalCatalog.GetGun(gunId);

        private static readonly Dictionary<string, EnemyGun> All = new Dictionary<string, EnemyGun>();

        static EnemyGun()
        {
            Add(new EnemyGun { gunId = "gun_glock19", sound = "pistol", damage = 10f, spread = 7.5f, cooldown = 1.45f });
            Add(new EnemyGun { gunId = "gun_sawnoff", sound = "shotgun", damage = 4f, pellets = 5, cone = 9f, spread = 5f, cooldown = 2.1f, range = 13f, near = 3.5f, far = 7f });
            Add(new EnemyGun { gunId = "gun_uzi", sound = "smg", damage = 4.5f, burst = 3, gap = 0.09f, spread = 8.5f, cooldown = 1.5f, range = 17f, near = 4.5f, far = 8f });
            Add(new EnemyGun { gunId = "gun_ak74m", sound = "rifle", damage = 5f, burst = 3, gap = 0.12f, spread = 7f, cooldown = 1.55f, speed = 25f, range = 24f, armorPen = 2 });
            Add(new EnemyGun { gunId = "gun_mosin" }); // fired like the sniper's rifle, laser first
            Add(new EnemyGun { gunId = "gun_pkm", sound = "mg", damage = 6f, burst = 6, gap = 0.11f, spread = 5f, cooldown = 1.8f, speed = 25f, range = 24f, armorPen = 2 });
            All["colonel"] = new EnemyGun { gunId = "gun_ak74m", sound = "rifle", damage = 6f, burst = 6, gap = 0.12f, spread = 4.5f, cooldown = 1.7f, speed = 25f, range = 24f, armorPen = 2 };
            Add(new EnemyGun { gunId = "gun_m870", sound = "shotgun", damage = 9f, pellets = 6, cone = 15f, cooldown = 1.9f, range = 12f, armorPen = 2 });
        }

        private static void Add(EnemyGun g) => All[g.gunId] = g;
        public static EnemyGun Get(string gunId) => !string.IsNullOrEmpty(gunId) && All.TryGetValue(gunId, out EnemyGun g) ? g : null;
    }
}
