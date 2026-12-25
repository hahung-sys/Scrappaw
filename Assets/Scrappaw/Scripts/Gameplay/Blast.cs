using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>What each kind of explosion looks and sounds like. Damage is dealt elsewhere.</summary>
    public static class Blast
    {
        /// <summary>The floor under a point; explosions leave their marks on it.</summary>
        public static Vector3 Ground(Vector3 p)
        {
            float floor = RaidMaps.Here.GroundBelow(p);
            return Physics.Raycast(new Vector3(p.x, Mathf.Max(p.y, floor) + 0.6f, p.z), Vector3.down, out RaycastHit hit, 2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && hit.point.y < floor + 0.5f
                ? hit.point : new Vector3(p.x, floor, p.z);
        }

        /// <summary>Shakes the camera less the further away it happens.</summary>
        public static void Shake(Vector3 pos, float strength, float time)
        {
            var p = PlayerController.Instance;
            float d = p != null ? Vector3.Distance(p.transform.position, pos) : 0f;
            float k = Mathf.Clamp01(1.25f - d / 24f);
            if (k > 0.02f) TopDownCameraRig.Shake(strength * k, time);
        }

        /// <summary>Middle of the burst that is dealing damage right now.</summary>
        public static Vector3 At { get; private set; }

        /// <summary>Damage around a burst, less towards the edge. It does not spare whoever fired it.</summary>
        public static void Hurt(Vector3 pos, float radius, float damage, int armorPen, float knockback, GameObject owner, DamageSource source)
        {
            At = pos;
            var done = new HashSet<IDamageable>();
            foreach (var col in Physics.OverlapSphere(pos, radius))
            {
                var target = col.GetComponentInParent<IDamageable>();
                if (target == null || !target.IsAlive || !done.Add(target)) continue;
                float falloff = Mathf.Clamp01(1f - Vector3.Distance(pos, col.transform.position) / (radius + 1f));
                Vector3 push = (col.transform.position - pos).normalized;
                DamageSource.Deal(source, target, damage * (0.4f + 0.6f * falloff), armorPen, col.transform.position, push, knockback, owner);
            }
        }

        /// <summary>Fragmentation grenade or gas barrel.</summary>
        public static void Explosive(Vector3 pos, float radius, bool barrel)
        {
            Vector3 ground = Ground(pos), core = ground + Vector3.up * 0.7f;
            float k = radius / 4.6f;
            AudioSynth.PlayAt("boom", pos, 1f, 0.08f);
            Shake(pos, barrel ? 0.55f : 0.42f, barrel ? 0.34f : 0.26f);
            FlashLight.Spawn(core + Vector3.up * 1.2f, Palette.LanternAmber, radius * 3.2f, barrel ? 60f : 42f, barrel ? 0.5f : 0.34f);

            Fx.Glow(core, Palette.FlashlightWarm, radius * 2.1f, 0.12f);
            Fx.Glow(core, Palette.HeroGinger, radius * 2.8f, 0.24f);
            Fx.Ring(ground, Palette.FlashlightWarm, radius, 0.34f);
            Fx.Scorch(ground, radius * 0.62f, 16f);

            int flames = barrel ? 34 : 24;
            for (int i = 0; i < flames; i++)
            {
                Vector3 d = Random.insideUnitSphere;
                d.y = Mathf.Abs(d.y) * 0.8f;
                Fx.Flame(core + d * 0.5f * k, d * Random.Range(4f, 9f) * k + Vector3.up * (barrel ? 1.6f : 0.6f), Random.Range(1.4f, 3f) * k, Random.Range(0.3f, 0.75f) * (barrel ? 1.3f : 1f));
            }
            Color soot = Fx.Faded(Color.Lerp(Palette.WallTrim, Palette.SmokeGray, 0.22f), 0.6f);
            for (int i = 0; i < (barrel ? 16 : 10); i++)
            {
                Vector2 d = Random.insideUnitCircle;
                Fx.Smoke(core + new Vector3(d.x, Random.Range(0f, 0.8f), d.y) * k, new Vector3(d.x * 2.4f, Random.Range(1.2f, 3f), d.y * 2.4f), soot, Random.Range(1.8f, 3f) * k, Random.Range(1.4f, barrel ? 3.4f : 2.6f));
            }
            Fx.Dust(ground, 18, 8.5f * k, 1.35f * k, Fx.Faded(Palette.FloorTile, 0.5f));
            Fx.Sparks(core, Palette.LanternAmber, barrel ? 40 : 28, 15f);
            Fx.Chunks(ground, barrel ? 18 : 12, 6.5f, 0.26f);
            if (barrel) Fx.Bits(core, Palette.PropGasRed, 14, 9f, 0.3f);
        }

        public static void Flashbang(Vector3 pos, float radius)
        {
            Vector3 ground = Ground(pos), core = ground + Vector3.up * 0.8f;
            AudioSynth.PlayAt("bang", pos, 0.9f, 0.05f);
            Shake(pos, 0.22f, 0.14f);
            FlashLight.Spawn(core + Vector3.up * 1.5f, Color.white, radius * 3f, 70f, 0.42f);
            Fx.Glow(core, Color.white, radius * 1.5f, 0.17f);
            Fx.Glow(core, Palette.FlashlightWarm, radius * 0.8f, 0.42f);
            Fx.Ring(ground, Fx.Faded(Color.white, 0.6f), radius, 0.3f);
            Fx.Sparks(core, Color.white, 34, 16f);
            Fx.Dust(ground, 9, 5f, 1.2f, Fx.Faded(Palette.SmokeGray, 0.45f));
            Fx.Scorch(ground, 0.7f, 8f, 0.55f);
        }

        public static void FireBottle(Vector3 pos, float radius)
        {
            Vector3 ground = Ground(pos);
            AudioSynth.PlayAt("glass", pos, 0.8f, 0.1f);
            AudioSynth.PlayAt("whoomp", pos, 0.9f, 0.08f);
            Shake(pos, 0.18f, 0.16f);
            FlashLight.Spawn(ground + Vector3.up * 1.6f, Palette.HeroGinger, radius * 3f, 30f, 0.4f);
            Fx.Glow(ground + Vector3.up * 0.5f, Palette.HeroGinger, radius * 1.6f, 0.2f);
            Fx.Bits(ground + Vector3.up * 0.3f, Palette.TileAged, 16, 6f, 0.13f);
            for (int i = 0; i < 22; i++)
            {
                Vector2 d = Random.insideUnitCircle;
                Fx.Flame(ground + new Vector3(d.x * 0.6f, 0.35f, d.y * 0.6f), new Vector3(d.x * 11f, Random.Range(0.6f, 2.4f), d.y * 11f), Random.Range(1f, 1.9f), Random.Range(0.35f, 0.7f));
            }
        }

        public static void Pulse(Vector3 pos, float radius)
        {
            Vector3 ground = Ground(pos), core = ground + Vector3.up * 0.7f;
            AudioSynth.PlayAt("zap", pos, 0.9f, 0.06f);
            Shake(pos, 0.16f, 0.16f);
            FlashLight.Spawn(core + Vector3.up * 1.2f, Palette.ArmorBlue, radius * 2.6f, 45f, 0.45f);
            Fx.Glow(core, Palette.ArmorBlue, radius * 1.5f, 0.28f);
            Fx.Glow(core, Color.white, radius * 0.5f, 0.12f);
            Fx.Ring(ground, Palette.ArmorBlue, radius, 0.42f);
            Fx.Ring(ground + Vector3.up * 0.4f, Fx.Faded(Color.white, 0.7f), radius * 0.7f, 0.6f);
            Fx.GroundGlow(ground, Fx.Faded(Palette.ArmorBlue, 0.7f), radius * 0.9f, 0.7f);
            Fx.Sparks(core, Palette.ArmorBlue, 26, 11f);
            for (int i = 0; i < 7; i++)
            {
                float a = (i + Random.value * 0.6f) / 7f * Mathf.PI * 2f, r = radius * Random.Range(0.55f, 1f);
                LightningArc.Spawn(core, ground + new Vector3(Mathf.Cos(a) * r, 0.1f, Mathf.Sin(a) * r), Palette.ArmorBlue, Random.Range(0.25f, 0.5f));
            }
        }

        public static void GasRelease(Vector3 pos, float radius, Color color)
        {
            Vector3 ground = Ground(pos);
            Fx.Glow(ground + Vector3.up * 0.5f, color, 2.4f, 0.16f);
            Fx.Ring(ground, Fx.Faded(color, 0.6f), radius * 0.7f, 0.5f);
            Fx.Sparks(ground + Vector3.up * 0.3f, color, 6, 5f);
        }

        /// <summary>A heavy weapon hitting the ground.</summary>
        public static void Slam(Vector3 pos)
        {
            Vector3 ground = Ground(pos);
            AudioSynth.PlayAt("slam", pos, 0.8f, 0.08f);
            Shake(pos, 0.2f, 0.12f);
            Fx.Ring(ground, Fx.Faded(Palette.HeroCream, 0.7f), 1.5f, 0.26f);
            Fx.Scorch(ground, 0.75f, 5f, 0.5f);
            Fx.Dust(ground, 9, 3.6f, 0.9f, Fx.Faded(Palette.FloorTile, 0.55f));
            Fx.Chunks(ground, 6, 3.6f, 0.16f);
            Fx.Sparks(ground + Vector3.up * 0.1f, Palette.LanternAmber, 8, 7f);
        }
    }
}
