using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    public interface IDamageable
    {
        void TakeDamage(float amount, int armorPen, Vector3 hitPoint, Vector3 pushDir, float knockback, GameObject attacker);
        bool IsAlive { get; }
    }

    /// <summary>
    /// Lightweight floating combat text queue rendered cleanly on HUD.
    /// </summary>
    public static class FloatingCombatText
    {
        public struct Entry
        {
            public Vector3 worldPos;
            public string text;
            public Color color;
            public float life;
            public float maxLife;
        }

        public static readonly List<Entry> Entries = new List<Entry>();

        public static void Spawn(Vector3 pos, string text, Color color, float duration = 0.75f)
        {
            if (Entries.Count > 36) Entries.RemoveAt(0);
            Entries.Add(new Entry
            {
                worldPos = pos + new Vector3(Random.Range(-0.35f, 0.35f), 1.6f, Random.Range(-0.2f, 0.2f)),
                text = text,
                color = color,
                life = duration,
                maxLife = duration
            });
        }

        public static void Tick(float dt)
        {
            for (int i = Entries.Count - 1; i >= 0; i--)
            {
                var e = Entries[i];
                e.life -= dt;
                e.worldPos.y += 1.35f * dt;
                if (e.life <= 0f) Entries.RemoveAt(i);
                else Entries[i] = e;
            }
        }
    }

    public class SmokeCloud : MonoBehaviour
    {
        public static readonly List<SmokeCloud> ActiveClouds = new List<SmokeCloud>();
        public float radius = 5f;
        private float _life;

        public void Init(float r, float duration, Color color)
        {
            radius = r;
            _life = duration;
            ActiveClouds.Add(this);

            Material mat = Palette.MakeToyMaterial(new Color(color.r, color.g, color.b, 0.85f), 0.1f, 0f);
            for (int i = 0; i < 6; i++)
            {
                var puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(puff.GetComponent<Collider>());
                puff.transform.SetParent(transform, false);
                Vector2 rnd = Random.insideUnitCircle * (r * 0.48f);
                puff.transform.localPosition = new Vector3(rnd.x, Random.Range(0.7f, 1.8f), rnd.y);
                float s = Random.Range(r * 0.55f, r * 0.9f);
                puff.transform.localScale = new Vector3(s, s * 0.72f, s);
                puff.GetComponent<Renderer>().sharedMaterial = mat;
            }
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            transform.Rotate(Vector3.up, 6f * Time.deltaTime);
            if (_life <= 0f)
            {
                ActiveClouds.Remove(this);
                Destroy(gameObject);
            }
        }

        private void OnDestroy() => ActiveClouds.Remove(this);

        public static bool BlocksLine(Vector3 a, Vector3 b)
        {
            Vector2 pA = new Vector2(a.x, a.z);
            Vector2 pB = new Vector2(b.x, b.z);
            Vector2 ab = pB - pA;
            float lenSq = ab.sqrMagnitude;
            if (lenSq < 0.001f) return false;

            foreach (var c in ActiveClouds)
            {
                if (c == null) continue;
                Vector2 pC = new Vector2(c.transform.position.x, c.transform.position.z);
                float t = Mathf.Clamp01(Vector2.Dot(pC - pA, ab) / lenSq);
                Vector2 closest = pA + ab * t;
                if ((pC - closest).sqrMagnitude < c.radius * c.radius * 0.7f)
                    return true;
            }
            return false;
        }
    }

    public class FireZone : MonoBehaviour
    {
        private float _radius;
        private float _life;
        private float _dps;
        private float _tick;
        private GameObject _owner;

        public static void Spawn(Vector3 pos, float radius, float duration, float dps, GameObject owner)
        {
            var go = new GameObject("MolotovFireZone");
            go.transform.position = new Vector3(pos.x, 0.05f, pos.z);
            var fz = go.AddComponent<FireZone>();
            fz._radius = radius;
            fz._life = duration;
            fz._dps = dps;
            fz._owner = owner;

            var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(disc.GetComponent<Collider>());
            disc.transform.SetParent(go.transform, false);
            disc.transform.localScale = new Vector3(radius * 1.9f, 0.05f, radius * 1.9f);
            disc.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(Palette.DangerCoral, 0.25f, 0f, Palette.LanternAmber * 1.5f);
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            _tick -= Time.deltaTime;
            if (_tick <= 0f)
            {
                _tick = 0.5f;
                HitSpark.Spawn(transform.position + new Vector3(Random.Range(-_radius * 0.5f, _radius * 0.5f), 0.2f, Random.Range(-_radius * 0.5f, _radius * 0.5f)), Palette.LanternAmber, 3);
                foreach (var col in Physics.OverlapSphere(transform.position, _radius))
                {
                    var d = col.GetComponentInParent<IDamageable>();
                    if (d != null && d.IsAlive)
                        d.TakeDamage(_dps * 0.5f, 2, col.transform.position, Vector3.zero, 0f, _owner);
                }
            }
            if (_life <= 0f) Destroy(gameObject);
        }
    }

    public class DecoyPopper : MonoBehaviour
    {
        private float _life = 2.6f;
        private float _popTimer;
        private float _noiseRadius;
        private GameObject _owner;

        public static void Spawn(Vector3 pos, float noiseRadius, GameObject owner)
        {
            var go = new GameObject("FirecrackerDecoy");
            go.transform.position = pos;
            var d = go.AddComponent<DecoyPopper>();
            d._noiseRadius = noiseRadius;
            d._owner = owner;
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            _popTimer -= Time.deltaTime;
            if (_popTimer <= 0f)
            {
                _popTimer = 0.55f;
                AudioSynth.Play("pistol", 0.45f, 0.25f);
                HitSpark.Spawn(transform.position + Vector3.up * 0.2f, Palette.LanternAmber, 5);
                NoiseSystem.Emit(transform.position, _noiseRadius, _owner, true);
            }
            if (_life <= 0f) Destroy(gameObject);
        }
    }

    public class DangerTelegraphFx : MonoBehaviour
    {
        private float _life;

        public static void SpawnCone(Vector3 origin, Vector3 forward, float range, float halfAngleDeg, float duration)
        {
            var go = new GameObject("BossTelegraphCone");
            go.transform.position = new Vector3(origin.x, 0.09f, origin.z);
            go.transform.rotation = Quaternion.LookRotation(forward);
            var fx = go.AddComponent<DangerTelegraphFx>();
            fx._life = duration;

            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = false;
            lr.loop = true;
            int arcPts = 12;
            lr.positionCount = arcPts + 1;
            lr.startWidth = 0.14f;
            lr.endWidth = 0.14f;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            Color c = Palette.DangerCoral;
            c.a = 0.8f;
            lr.startColor = c;
            lr.endColor = c;

            lr.SetPosition(0, Vector3.zero);
            for (int i = 0; i < arcPts; i++)
            {
                float t = i / (float)(arcPts - 1);
                float a = Mathf.Lerp(-halfAngleDeg, halfAngleDeg, t) * Mathf.Deg2Rad;
                lr.SetPosition(i + 1, new Vector3(Mathf.Sin(a) * range, 0f, Mathf.Cos(a) * range));
            }
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f) Destroy(gameObject);
        }
    }

    public class Projectile : MonoBehaviour
    {
        private Vector3 _velocity;
        private float _damage;
        private int _armorPen;
        private float _life;
        private float _knockback;
        private GameObject _owner;
        private bool _fromPlayer;
        private bool _isEmp;

        public static void Spawn(Vector3 origin, Vector3 dir, float speed, float range, float damage, int armorPen, float knockback, GameObject owner, bool fromPlayer, Color tracerColor, bool isEmp = false)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "Bullet";
            Destroy(go.GetComponent<Collider>());
            go.transform.position = origin;
            go.transform.rotation = Quaternion.LookRotation(dir) * Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = new Vector3(0.09f, 0.36f, 0.09f);
            go.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(tracerColor, 0.2f, 0f, tracerColor * 2.1f);

            var p = go.AddComponent<Projectile>();
            p._velocity = dir.normalized * speed;
            p._damage = damage;
            p._armorPen = armorPen;
            p._knockback = knockback;
            p._life = range / speed;
            p._owner = owner;
            p._fromPlayer = fromPlayer;
            p._isEmp = isEmp;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            Vector3 step = _velocity * dt;
            float dist = step.magnitude;

            if (Physics.Raycast(transform.position, _velocity.normalized, out RaycastHit hit, dist + 0.1f))
            {
                if (hit.collider.gameObject != _owner && !hit.collider.isTrigger)
                {
                    var dmg = hit.collider.GetComponentInParent<IDamageable>();
                    if (dmg != null && dmg.IsAlive)
                    {
                        bool ownerIsEnemy = EnemyAI.IsEnemyObject(_owner);
                        var hitEnemy = hit.collider.GetComponentInParent<EnemyAI>();
                        if (!(ownerIsEnemy && hitEnemy != null))
                        {
                            float finalDmg = _damage;
                            if (_isEmp && hitEnemy != null)
                            {
                                hitEnemy.ApplyEmpShock(2.2f);
                                if (hitEnemy.IsRobotic) finalDmg *= 2.4f;
                            }
                            dmg.TakeDamage(finalDmg, _armorPen, hit.point, _velocity.normalized, _knockback, _owner);
                            HitSpark.Spawn(hit.point, _isEmp ? Palette.ArmorBlue : (_fromPlayer ? Palette.LanternAmber : Palette.DangerCoral), 5);
                            if (_fromPlayer) AudioSynth.Play("hit", 0.5f, 0.1f);
                            Destroy(gameObject);
                            return;
                        }
                    }
                    else
                    {
                        HitSpark.Spawn(hit.point, Palette.HeroCream, 4);
                        Destroy(gameObject);
                        return;
                    }
                }
            }

            transform.position += step;
            _life -= dt;
            if (_life <= 0f) Destroy(gameObject);
        }
    }

    public class ThrownGrenade : MonoBehaviour
    {
        private ThrowableDef _def;
        private Vector3 _velocity;
        private float _fuse;
        private GameObject _owner;

        public static void Spawn(ThrowableDef def, Vector3 start, Vector3 target, GameObject owner)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Grenade_" + def.id;
            Destroy(go.GetComponent<Collider>());
            go.transform.position = start;
            go.transform.localScale = Vector3.one * 0.34f;
            go.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(def.tint, 0.35f, 0.2f);

            var g = go.AddComponent<ThrownGrenade>();
            g._def = def;
            g._fuse = def.fuseTime;
            g._owner = owner;

            Vector3 flat = new Vector3(target.x - start.x, 0f, target.z - start.z);
            float time = Mathf.Clamp(flat.magnitude / 12f, 0.45f, 1.15f);
            float vx = flat.x / time;
            float vz = flat.z / time;
            float vy = (0.2f - start.y + 0.5f * 18f * time * time) / time;
            g._velocity = new Vector3(vx, vy, vz);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _velocity.y -= 18f * dt;
            Vector3 next = transform.position + _velocity * dt;

            if (next.y < 0.18f)
            {
                next.y = 0.18f;
                if (_def.type == ThrowableType.Molotov) { transform.position = next; Detonate(); return; }
                _velocity.y = -_velocity.y * 0.38f;
                _velocity.x *= 0.62f;
                _velocity.z *= 0.62f;
            }
            if (Physics.Raycast(transform.position, new Vector3(_velocity.x, 0f, _velocity.z).normalized, out RaycastHit hit, 0.45f))
            {
                if (!hit.collider.isTrigger && hit.collider.gameObject != _owner)
                {
                    Vector3 flat = Vector3.Reflect(new Vector3(_velocity.x, 0f, _velocity.z), hit.normal) * 0.55f;
                    _velocity.x = flat.x;
                    _velocity.z = flat.z;
                }
            }

            transform.position = next;
            transform.Rotate(Vector3.right * 360f * dt + Vector3.forward * 180f * dt);

            _fuse -= dt;
            if (_fuse <= 0f) Detonate();
        }

        private void Detonate()
        {
            Vector3 pos = transform.position;
            NoiseSystem.Emit(pos, _def.noiseRadius, _owner, true);

            switch (_def.type)
            {
                case ThrowableType.Frag:
                    AudioSynth.Play("boom", 0.9f);
                    TopDownCameraRig.Shake(0.45f, 0.25f);
                    HitSpark.Spawn(pos, Palette.LanternAmber, 18);
                    HitSpark.Spawn(pos, Palette.DangerCoral, 12);
                    foreach (var col in Physics.OverlapSphere(pos, _def.radius))
                    {
                        var dmg = col.GetComponentInParent<IDamageable>();
                        if (dmg != null && dmg.IsAlive)
                        {
                            float d = Vector3.Distance(pos, col.transform.position);
                            float falloff = Mathf.Clamp01(1f - (d / (_def.radius + 1f)));
                            Vector3 push = (col.transform.position - pos).normalized;
                            dmg.TakeDamage(_def.damage * (0.4f + 0.6f * falloff), 3, col.transform.position, push, 7f, _owner);
                        }
                    }
                    break;

                case ThrowableType.Smoke:
                    AudioSynth.Play("smoke", 0.7f);
                    var cloudGo = new GameObject("SmokeCloud");
                    cloudGo.transform.position = new Vector3(pos.x, 0f, pos.z);
                    cloudGo.AddComponent<SmokeCloud>().Init(_def.radius, _def.duration, Palette.SmokeGray);
                    break;

                case ThrowableType.Flash:
                    AudioSynth.Play("flash", 0.75f);
                    TopDownCameraRig.Shake(0.22f, 0.14f);
                    HitSpark.Spawn(pos, Palette.FlashlightWarm, 16);
                    foreach (var col in Physics.OverlapSphere(pos, _def.radius))
                    {
                        var ai = col.GetComponentInParent<EnemyAI>();
                        if (ai != null) ai.ApplyStun(_def.duration);
                    }
                    break;

                case ThrowableType.Molotov:
                    AudioSynth.Play("boom", 0.65f);
                    HitSpark.Spawn(pos, Palette.LanternAmber, 14);
                    FireZone.Spawn(pos, _def.radius, _def.duration, _def.damage, _owner);
                    break;

                case ThrowableType.Decoy:
                    DecoyPopper.Spawn(pos, _def.noiseRadius, _owner);
                    break;

                case ThrowableType.Emp:
                    AudioSynth.Play("flash", 0.85f);
                    HitSpark.Spawn(pos, Palette.ArmorBlue, 18);
                    foreach (var col in Physics.OverlapSphere(pos, _def.radius))
                    {
                        var ai = col.GetComponentInParent<EnemyAI>();
                        if (ai != null)
                        {
                            ai.ApplyEmpShock(_def.duration);
                            float empDmg = ai.IsRobotic ? _def.damage * 3.0f : _def.damage;
                            ai.TakeDamage(empDmg, 4, ai.transform.position, Vector3.zero, 0f, _owner);
                        }
                    }
                    break;

                case ThrowableType.Catnip:
                    AudioSynth.Play("catnip", 0.75f);
                    var nipGo = new GameObject("CatnipCloud");
                    nipGo.transform.position = new Vector3(pos.x, 0f, pos.z);
                    nipGo.AddComponent<SmokeCloud>().Init(_def.radius * 0.75f, _def.duration, Palette.CatnipPurple);
                    foreach (var col in Physics.OverlapSphere(pos, _def.radius))
                    {
                        var ai = col.GetComponentInParent<EnemyAI>();
                        if (ai != null) ai.ApplyCatnip(_def.duration);
                    }
                    break;
            }

            Destroy(gameObject);
        }
    }

    public class SlashArcFx : MonoBehaviour
    {
        private float _life = 0.18f;
        private float _maxLife = 0.18f;

        public static void Spawn(Vector3 origin, Vector3 forward, float reach, float arcAngle, Color color)
        {
            var go = new GameObject("SlashArc");
            go.transform.position = new Vector3(origin.x, 0.9f, origin.z);
            go.transform.rotation = Quaternion.LookRotation(forward);
            go.AddComponent<SlashArcFx>();

            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = false;
            int segs = 14;
            lr.positionCount = segs;
            lr.startWidth = 0.42f;
            lr.endWidth = 0.10f;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = color;
            lr.endColor = new Color(color.r, color.g, color.b, 0.25f);

            float half = arcAngle * 0.5f * Mathf.Deg2Rad;
            for (int i = 0; i < segs; i++)
            {
                float t = (float)i / (segs - 1);
                float a = Mathf.Lerp(-half, half, t);
                lr.SetPosition(i, new Vector3(Mathf.Sin(a) * reach * 0.9f, 0f, Mathf.Cos(a) * reach * 0.9f));
            }
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                Destroy(gameObject);
                return;
            }
            float s = 1f + (1f - _life / _maxLife) * 0.18f;
            transform.localScale = Vector3.one * s;
        }
    }

    public class HitSpark : MonoBehaviour
    {
        private Vector3 _vel;
        private float _life;

        public static void Spawn(Vector3 pos, Color color, int count)
        {
            Material mat = Palette.MakeToyMaterial(color, 0.2f, 0f, color * 1.4f);
            for (int i = 0; i < count; i++)
            {
                var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(p.GetComponent<Collider>());
                p.transform.position = pos;
                p.transform.localScale = Vector3.one * Random.Range(0.08f, 0.18f);
                p.GetComponent<Renderer>().sharedMaterial = mat;
                var sp = p.AddComponent<HitSpark>();
                sp._vel = new Vector3(Random.Range(-5f, 5f), Random.Range(2.5f, 6.5f), Random.Range(-5f, 5f));
                sp._life = Random.Range(0.18f, 0.36f);
            }
        }

        private void Update()
        {
            _vel.y -= 16f * Time.deltaTime;
            transform.position += _vel * Time.deltaTime;
            transform.localScale *= 0.92f;
            _life -= Time.deltaTime;
            if (_life <= 0f) Destroy(gameObject);
        }
    }

    public class GasBarrel : MonoBehaviour, IDamageable
    {
        public float hp = 35f;
        private bool _exploded;
        public bool IsAlive => !_exploded;

        public void TakeDamage(float amount, int armorPen, Vector3 hitPoint, Vector3 pushDir, float knockback, GameObject attacker)
        {
            if (_exploded) return;
            hp -= amount;
            if (hp <= 0f)
            {
                _exploded = true;
                AudioSynth.Play("boom", 1f);
                TopDownCameraRig.Shake(0.55f, 0.30f);
                HitSpark.Spawn(transform.position, Palette.LanternAmber, 22);
                HitSpark.Spawn(transform.position, Palette.DangerCoral, 16);
                NoiseSystem.Emit(transform.position, 32f, attacker, true);
                foreach (var col in Physics.OverlapSphere(transform.position, 5.5f))
                {
                    if (col.gameObject == gameObject) continue;
                    var d = col.GetComponentInParent<IDamageable>();
                    if (d != null && d.IsAlive)
                        d.TakeDamage(110f, 3, col.transform.position, (col.transform.position - transform.position).normalized, 9f, attacker);
                }
                Destroy(gameObject);
            }
        }
    }
}
