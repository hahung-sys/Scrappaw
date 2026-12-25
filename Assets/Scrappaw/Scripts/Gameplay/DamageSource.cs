using UnityEngine;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    /// <summary>What dealt the damage that is being handed out right now, for the gun challenges.</summary>
    public readonly struct DamageSource
    {
        public readonly GunDef gun;
        public readonly bool explosive;
        public readonly Vector3 from;
        /// <summary>The same for all pellets of one shot, different for the next one. 0: not a bullet.</summary>
        public readonly int shot;
        /// <summary>A hand grenade or a launcher shell: strong enough for a cracked wall.</summary>
        public readonly bool breaches;

        public DamageSource(GunDef gun, bool explosive, Vector3 from, int shot = 0, bool breaches = false)
        {
            this.breaches = breaches;
            this.gun = gun;
            this.explosive = explosive;
            this.from = from;
            this.shot = shot;
        }

        public static DamageSource Current { get; private set; }

        public static void Deal(DamageSource source, IDamageable target, float amount, int armorPen, Vector3 point, Vector3 push, float knockback, GameObject attacker)
        {
            DamageSource outer = Current; // a bullet that sets off a barrel
            Current = source;
            target.TakeDamage(amount, armorPen, point, push, knockback, attacker);
            Current = outer;
        }
    }
}
