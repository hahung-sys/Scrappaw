using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    public enum StrikeLook { Shell, Crackers, Rocks, Bundle }

    /// <summary>
    /// Something that comes down where it was drawn on the ground a moment before: shells, firecrackers, rocks out of the
    /// floor. The mark never moves, so whoever leaves it in time is not hurt.
    /// </summary>
    public class GroundStrike : MonoBehaviour
    {
        /// <summary>Strikes that belong together hurt only once.</summary>
        public class Volley { public bool hit; }

        private StrikeLook _look;
        private float _left, _radius, _length, _damage;
        private Vector3 _dir;
        private GameObject _owner;
        private Volley _volley;
        private Transform _falling;
        private Vector3 _from;
        private float _time;

        /// <summary>A round one.</summary>
        public static GroundStrike Circle(StrikeLook look, Vector3 at, float radius, float delay, float damage, GameObject owner, Volley volley = null, Vector3? thrownFrom = null)
        {
            GroundStrike s = Make(look, at, delay, damage, owner, volley);
            s._radius = radius;
            DangerTelegraphFx.SpawnCircle(at, radius, delay);
            if (look == StrikeLook.Shell) s.Fall(at + new Vector3(3f, 26f, 5f), Palette.PropMetalDark, new Vector3(0.3f, 0.45f, 0.3f));
            else if (thrownFrom != null) s.Fall(thrownFrom.Value, Palette.PropGasRed, new Vector3(0.42f, 0.24f, 0.42f));
            return s;
        }

        /// <summary>A crack in the floor that runs away from a point.</summary>
        public static GroundStrike Line(StrikeLook look, Vector3 from, Vector3 dir, float length, float halfWidth, float delay, float damage, GameObject owner, Volley volley = null)
        {
            GroundStrike s = Make(look, from, delay, damage, owner, volley);
            s._radius = halfWidth;
            s._length = length;
            s._dir = dir.normalized;
            DangerTelegraphFx.SpawnCone(from, s._dir, length, Mathf.Atan2(halfWidth, length) * Mathf.Rad2Deg * 1.25f, delay);
            return s;
        }

        private static GroundStrike Make(StrikeLook look, Vector3 at, float delay, float damage, GameObject owner, Volley volley)
        {
            var go = new GameObject("GroundStrike");
            go.transform.position = new Vector3(at.x, RaidMaps.Here.GroundBelow(at), at.z);
            go.AddComponent<RaidSpawned>();
            var s = go.AddComponent<GroundStrike>();
            s._look = look;
            s._left = s._time = delay;
            s._damage = damage;
            s._owner = owner;
            s._volley = volley ?? new Volley();
            return s;
        }

        private void Fall(Vector3 from, Color color, Vector3 size)
        {
            _from = from;
            _falling = CatModelBuilder.MakePart(PrimitiveType.Capsule, "Falling", transform, Palette.MakeToyMaterial(color, 0.35f, 0.3f), Vector3.zero, size, Quaternion.identity).transform;
            _falling.position = from;
        }

        private void Update()
        {
            _left -= Time.deltaTime;
            if (_falling != null)
            {
                float t = Mathf.Clamp01(1f - _left / _time);
                if (_look == StrikeLook.Shell) t = Mathf.Clamp01((t - 0.55f) / 0.45f); // in sight only at the end
                Vector3 p = Vector3.Lerp(_from, transform.position, t);
                if (_look != StrikeLook.Shell) p.y += Mathf.Sin(t * Mathf.PI) * 2.6f;
                _falling.position = p;
                _falling.Rotate(_look == StrikeLook.Shell ? Vector3.zero : new Vector3(520f, 0f, 260f) * Time.deltaTime);
            }
            if (_left > 0f) return;
            Land();
            Destroy(gameObject);
        }

        private void Land()
        {
            Vector3 at = transform.position;
            switch (_look)
            {
                case StrikeLook.Shell: case StrikeLook.Bundle: Blast.Explosive(at, _radius, false); break;
                case StrikeLook.Crackers: Crackers(at, _radius); break;
                case StrikeLook.Rocks: Rocks(at); break;
            }
            PlayerController cat = PlayerController.Instance;
            if (cat == null || !cat.IsAlive || _volley.hit || (GameManager.Instance != null && GameManager.Instance.InBunker)) return;
            Vector3 p = cat.transform.position;
            if (Mathf.Abs(cat.FloorY - at.y) > PlayerController.MeleeHeight) return;
            Vector3 to = p - at;
            to.y = 0f;
            Vector3 push = to.sqrMagnitude > 0.01f ? to.normalized : Vector3.forward;
            if (_length > 0f)
            {
                float along = Vector3.Dot(to, _dir);
                if (along < 0f || along > _length) return;
                Vector3 side = to - _dir * along;
                if (side.magnitude > _radius) return;
                push = side.sqrMagnitude > 0.01f ? side.normalized : _dir;
            }
            else if (to.magnitude > _radius) return;
            // Behind a wall one is safe from what bursts on the other side
            if (Physics.Linecast(at + Vector3.up * 0.9f, p + Vector3.up * 0.9f, out RaycastHit wall, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && wall.collider.GetComponentInParent<PlayerController>() == null && wall.collider.GetComponentInParent<EnemyAI>() == null) return;
            _volley.hit = true;
            cat.TakeDamage(_damage, 2, p, push, 5f, _owner != null ? _owner : gameObject);
            Fx.Impact(p + Vector3.up, push, Palette.DangerCoral, false);
        }

        private static void Crackers(Vector3 at, float radius)
        {
            Vector3 ground = Blast.Ground(at), core = ground + Vector3.up * 0.4f;
            AudioSynth.PlayAt("bang", at, 0.5f, 0.2f);
            Blast.Shake(at, 0.12f, 0.1f);
            FlashLight.Spawn(core + Vector3.up, Palette.LanternAmber, radius * 3f, 22f, 0.16f);
            Fx.Glow(core, Palette.FlashlightWarm, radius * 1.4f, 0.1f);
            Fx.Ring(ground, Fx.Faded(Palette.FlashlightWarm, 0.6f), radius, 0.2f);
            Fx.Sparks(core, Palette.LanternAmber, 14, 9f);
            Fx.Bits(core, Palette.PropGasRed, 14, 5f, 0.1f); // the red paper
            Fx.Dust(ground, 4, 2.6f, 0.9f, Fx.Faded(Palette.SmokeGray, 0.5f));
            Fx.Scorch(ground, radius * 0.45f, 9f, 0.5f);
        }

        private void Rocks(Vector3 at)
        {
            AudioSynth.PlayAt("slam", at, 0.7f, 0.1f);
            Blast.Shake(at + _dir * (_length * 0.5f), 0.22f, 0.16f);
            for (float d = 1.2f; d < _length; d += 1.1f)
            {
                Vector3 g = Blast.Ground(at + _dir * d);
                Fx.Chunks(g, 4, 4.4f, 0.24f);
                Fx.Dust(g, 3, 2.2f, 0.9f, Fx.Faded(Palette.FloorTile, 0.55f));
                Fx.Scorch(g, 0.6f, 6f, 0.45f);
            }
        }
    }
}
