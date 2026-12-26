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
            public string iconId; // item picture shown in front of the text
            public Color color;
            public float life;
            public float maxLife;
        }

        public static readonly List<Entry> Entries = new List<Entry>();

        public static void Spawn(Vector3 pos, string text, Color color, float duration = 0.75f, string iconId = null)
        {
            if (Entries.Count > 36) Entries.RemoveAt(0);
            Entries.Add(new Entry
            {
                worldPos = pos + new Vector3(Random.Range(-0.35f, 0.35f), 1.6f, Random.Range(-0.2f, 0.2f)),
                text = text,
                iconId = iconId,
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
        public bool sparkles; // sleeping gas glitters
        private float _life, _duration, _due;
        private Color _color;

        public void Init(float r, float duration, Color color)
        {
            radius = r;
            _life = duration;
            ActiveClouds.Add(this);

            _duration = duration;
            _color = Color.Lerp(color, Palette.HeroCream, 0.22f);
        }

        /// <summary>Smoke keeps pouring out of the can and thins out shortly before it stops hiding anyone.</summary>
        private void Update()
        {
            _life -= Time.deltaTime;
            if (_life <= 0f)
            {
                ActiveClouds.Remove(this);
                Destroy(gameObject);
                return;
            }
            if (_life < 1.3f) return;
            float age = _duration - _life, spread = Mathf.SmoothStep(0.15f, 1f, age / 0.9f);
            _due += Time.deltaTime * (age < 1f ? 46f : 21f) * Mathf.Clamp(radius / 5f, 0.6f, 1.2f);
            while (_due >= 1f)
            {
                _due -= 1f;
                Vector2 d = Random.insideUnitCircle * (radius * 0.72f * spread);
                Vector3 at = transform.position + new Vector3(d.x, Random.Range(0.5f, 1.5f), d.y);
                float shade = Random.Range(0.84f, 1f);
                Fx.Smoke(at, new Vector3(d.x, 0.5f, d.y) * 0.35f, new Color(_color.r * shade, _color.g * shade, _color.b * shade, 0.62f), Random.Range(0.55f, 0.85f) * radius * Mathf.Lerp(0.55f, 1f, spread), Random.Range(1.9f, 2.9f));
                if (sparkles && Random.value < 0.5f) Fx.Glow(at + Vector3.up * 0.8f, Color.Lerp(_color, Color.white, 0.4f), 0.34f, 0.7f);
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
                float over = Mathf.Lerp(a.y, b.y, t) - c.transform.position.y; // from a hill one looks over it
                if (over > -2f && over < 2.4f && (pC - closest).sqrMagnitude < c.radius * c.radius * 0.7f)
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
        private float _tick, _age, _due;
        private Vector3 _ground;
        private Light _light;
        private GameObject _owner;

        public static void Spawn(Vector3 pos, float radius, float duration, float dps, GameObject owner)
        {
            var go = new GameObject("MolotovFireZone");
            var fz = go.AddComponent<FireZone>();
            fz._radius = radius;
            fz._life = duration;
            fz._dps = dps;
            fz._owner = owner;

            fz._ground = Blast.Ground(pos);
            fz._light = go.AddComponent<Light>();
            fz._light.type = LightType.Point;
            fz._light.color = Palette.HeroGinger;
            fz._light.range = radius * 2.6f;
            go.transform.position = new Vector3(pos.x, RaidMaps.Here.GroundBelow(pos) + 1.4f, pos.z);
            Fx.Scorch(fz._ground, radius * 0.95f, duration + 9f);
        }

        private void Update()
        {
            _life -= Time.deltaTime;
            _age += Time.deltaTime;
            _tick -= Time.deltaTime;
            Burn();
            if (_tick <= 0f)
            {
                _tick = 0.5f;
                AudioSynth.PlayAt("burn", _ground, 0.35f, 0.15f);
                foreach (var col in Physics.OverlapSphere(_ground, _radius))
                {
                    var d = col.GetComponentInParent<IDamageable>();
                    if (d != null && d.IsAlive && (RaidMaps.Here.Flat || Mathf.Abs(col.transform.position.y - _ground.y) < 1.1f)) // flames do not climb a cliff
                        DamageSource.Deal(new DamageSource(null, true, _ground), d, _dps * 0.5f, 2, col.transform.position, Vector3.zero, 0f, _owner);
                }
            }
            if (_life <= 0f) Destroy(gameObject);
        }

        private void Burn()
        {
            float spread = Mathf.Clamp01(_age / 0.4f), fade = Mathf.Clamp01(_life / 1.1f), reach = _radius * 0.92f * spread;
            _light.intensity = (15f + 7f * Mathf.PerlinNoise(Time.time * 9f, 2f)) * spread * fade;
            _due += Time.deltaTime * 32f * _radius * fade;
            while (_due >= 1f)
            {
                _due -= 1f;
                Vector2 d = Random.insideUnitCircle * reach;
                float tall = 1f - 0.45f * d.magnitude / _radius; // the middle burns highest
                Vector3 at = _ground + new Vector3(d.x, 0.3f * tall, d.y);
                Fx.Tongue(_ground + new Vector3(d.x, 0f, d.y), Random.Range(1.2f, 2.5f) * tall, Random.Range(0.35f, 0.7f));
                float luck = Random.value;
                if (luck < 0.05f) Fx.Smoke(at + Vector3.up * 1.4f, new Vector3(0.3f, 1.6f, 0.2f), Fx.Faded(Palette.ShadowSlate, 0.34f), 1.7f, 1.5f);
                else if (luck < 0.11f) Fx.Sparks(at + Vector3.up * 0.4f, Palette.LanternAmber, 1, 4f);
                else if (luck < 0.36f && luck > 0.26f) Fx.Flame(at, Vector3.up * 0.9f, Random.Range(1.1f, 1.8f) * tall, Random.Range(0.4f, 0.7f));
                else if (luck < 0.26f) Fx.GroundGlow(_ground + new Vector3(d.x, 0f, d.y), Fx.Faded(Palette.HeroGinger, 0.7f * fade), 1.7f, 0.7f);
            }
        }
    }

    /// <summary>String of firecrackers that jumps about as it goes off.</summary>
    public class DecoyPopper : MonoBehaviour
    {
        private float _life = 2.6f;
        private float _popTimer;
        private float _noiseRadius;
        private float _height, _rise, _spin;
        private Vector3 _ground, _slide;
        private GameObject _owner;

        public static void Spawn(Vector3 pos, float noiseRadius, GameObject owner, string modelId = null)
        {
            var go = new GameObject("FirecrackerDecoy");
            go.transform.position = pos;
            var d = go.AddComponent<DecoyPopper>();
            d._noiseRadius = noiseRadius;
            d._owner = owner;
            d._ground = Blast.Ground(pos);
            HeldModels.Spawn(modelId, go.transform);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _life -= dt;
            _popTimer -= dt;
            _rise -= 16f * dt;
            _height = Mathf.Max(0f, _height + _rise * dt);
            if (_height <= 0f) _slide = Vector3.zero;
            _ground += _slide * dt;
            if (!RaidMaps.Here.Flat) _ground.y = RaidMaps.Here.GroundBelow(_ground, 0.4f);
            transform.position = _ground + Vector3.up * (0.2f + _height);
            transform.Rotate(new Vector3(0.6f, 1f, 0.3f), _height > 0f ? _spin * dt : 0f, Space.World);
            if (_popTimer <= 0f)
            {
                _popTimer = 0.55f;
                Vector3 at = transform.position + Vector3.up * 0.2f;
                AudioSynth.PlayAt("pistol", at, 0.45f, 0.25f);
                Fx.Glow(at, Palette.LanternAmber, 1.7f, 0.1f);
                Fx.Sparks(at, Palette.LanternAmber, 9, 8f);
                Fx.Bits(at, Palette.PropGasRed, 7, 5f);
                Fx.Smoke(at, Vector3.up * 0.8f, Fx.Faded(Palette.SmokeGray, 0.45f), 1f, 1f);
                FlashLight.Spawn(at + Vector3.up * 0.6f, Palette.LanternAmber, 6f, 12f, 0.12f);
                NoiseSystem.Emit(_ground, _noiseRadius, _owner, true);
                _rise = Random.Range(3.2f, 4.6f);
                _spin = Random.Range(500f, 900f);
                Vector2 d = Random.insideUnitCircle * 1.1f;
                _slide = new Vector3(d.x, 0f, d.y);
                if (Physics.Raycast(_ground + Vector3.up * 0.4f, _slide.normalized, 0.9f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) _slide = -_slide;
            }
            if (_life <= 0f) Destroy(gameObject);
        }
    }

    public class DangerTelegraphFx : MonoBehaviour
    {
        private float _life;
        private static LineRenderer _last;

        public static void SpawnCone(Vector3 origin, Vector3 forward, float range, float halfAngleDeg, float duration)
        {
            var go = new GameObject("BossTelegraphCone");
            go.transform.position = new Vector3(origin.x, RaidMaps.Here.GroundBelow(origin) + 0.09f, origin.z);
            go.transform.rotation = Quaternion.LookRotation(forward);
            var fx = go.AddComponent<DangerTelegraphFx>();
            fx._life = duration;

            var lr = _last = go.AddComponent<LineRenderer>();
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

        /// <summary>Ring where something is about to come down.</summary>
        public static void SpawnCircle(Vector3 middle, float radius, float duration)
        {
            const int points = 32;
            SpawnCone(middle, Vector3.forward, radius, 180f, duration);
            LineRenderer lr = _last;
            lr.positionCount = points;
            for (int i = 0; i < points; i++)
            {
                float a = i / (float)points * Mathf.PI * 2f;
                lr.SetPosition(i, new Vector3(Mathf.Sin(a) * radius, 0f, Mathf.Cos(a) * radius));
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
        private GunDef _gun;                 // null for enemies
        private Vector3 _from;
        private int _shot;
        private int _enemiesLeft, _coverLeft; // how much the round can still go through
        private List<IDamageable> _passed;

        private const float MaxCover = 0.75f; // metres a heavy round punches through

        private static readonly Dictionary<Color, Material> Tracers = new Dictionary<Color, Material>();

        private static Material Tracer(Color color)
        {
            if (!Tracers.TryGetValue(color, out Material m) || m == null)
                Tracers[color] = m = Palette.MakeToyMaterial(color, 0.2f, 0f, color * 2.1f);
            return m;
        }

        public static void Spawn(Vector3 origin, Vector3 dir, float speed, float range, float damage, int armorPen, float knockback, GameObject owner, bool fromPlayer, Color tracerColor, bool isEmp = false, GunDef gun = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "Bullet";
            Destroy(go.GetComponent<Collider>());
            go.transform.position = origin;
            go.transform.rotation = Quaternion.LookRotation(dir) * Quaternion.Euler(90f, 0f, 0f);
            bool heavy = gun != null && gun.piercesCover;
            go.transform.localScale = heavy ? new Vector3(0.14f, 0.8f, 0.14f) : new Vector3(0.09f, 0.36f, 0.09f);
            go.GetComponent<Renderer>().sharedMaterial = Tracer(tracerColor);

            var p = go.AddComponent<Projectile>();
            p._shot = Time.frameCount; // a gun fires at most once a frame, all pellets together
            p._velocity = dir.normalized * speed;
            p._damage = damage;
            p._armorPen = armorPen;
            p._knockback = knockback;
            p._life = range / speed;
            p._owner = owner;
            p._fromPlayer = fromPlayer;
            p._isEmp = isEmp;
            p._gun = gun;
            p._from = origin;
            if (gun != null && gun.pierce > 0)
            {
                p._enemiesLeft = gun.pierce;
                p._coverLeft = gun.piercesCover ? 2 : 0;
                p._passed = new List<IDamageable>();
            }
        }

        /// <summary>The nearest thing ahead, looking past everyone a heavy round already went through.</summary>
        private bool NextHit(float distance, out RaycastHit hit)
        {
            Vector3 dir = _velocity.normalized;
            if (_passed == null || _passed.Count == 0)
                return Physics.Raycast(transform.position, dir, out hit, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            hit = default;
            foreach (RaycastHit h in Physics.RaycastAll(transform.position, dir, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider != null && h.distance >= hit.distance) continue;
                var target = h.collider.GetComponentInParent<IDamageable>();
                if (target == null || !_passed.Contains(target)) hit = h;
            }
            return hit.collider != null;
        }

        /// <summary>Goes on behind thin cover, weaker. False when it is too thick.</summary>
        private bool PunchThrough(RaycastHit hit)
        {
            if (_coverLeft <= 0) return false;
            Vector3 dir = _velocity.normalized;
            if (!hit.collider.Raycast(new Ray(hit.point + dir * MaxCover, -dir), out RaycastHit far, MaxCover)) return false;
            _coverLeft--;
            _damage *= 0.65f;
            Fx.SparkFan(far.point, dir, Palette.LanternAmber, 7, 8f);
            Fx.Dust(far.point, 2, 1.6f, 0.6f, Fx.Faded(Palette.SmokeGray, 0.4f));
            transform.position = far.point + dir * 0.02f;
            return true;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            Vector3 step = _velocity * dt;
            float dist = step.magnitude;

            if (NextHit(dist + 0.1f, out RaycastHit hit))
            {
                if (hit.collider.gameObject != _owner)
                {
                    var dmg = hit.collider.GetComponentInParent<IDamageable>();
                    if (dmg != null && dmg.IsAlive)
                    {
                        bool ownerIsEnemy = EnemyAI.IsEnemyObject(_owner);
                        var hitEnemy = hit.collider.GetComponentInParent<EnemyAI>();
                        if (!(ownerIsEnemy && hitEnemy != null) || hitEnemy.IsFoe(_owner.GetComponentInParent<EnemyAI>()))
                        {
                            float finalDmg = _damage;
                            if (_isEmp && hitEnemy != null)
                            {
                                hitEnemy.ApplyEmpShock(2.2f);
                                if (hitEnemy.IsRobotic) finalDmg *= 2.4f;
                            }
                            DamageSource.Deal(new DamageSource(_gun, false, _from, _shot), dmg, finalDmg, _armorPen, hit.point, _velocity.normalized, _knockback, _owner);
                            HitSpark.Spawn(hit.point, _isEmp ? Palette.ArmorBlue : (_fromPlayer ? Palette.LanternAmber : Palette.DangerCoral), 5);
                            if (_fromPlayer) AudioSynth.Play("hit", 0.5f, 0.1f);
                            if (_enemiesLeft-- > 0)
                            {
                                _passed.Add(dmg);
                                _damage *= 0.75f;
                                transform.position = hit.point + _velocity.normalized * 0.05f; // the rest of the way next frame
                                return;
                            }
                            Destroy(gameObject);
                            return;
                        }
                    }
                    else
                    {
                        Fx.SparkFan(hit.point, hit.normal, Palette.LanternAmber, 4, 6f);
                        Fx.Dust(hit.point - Vector3.up * 0.1f, 1, 0.8f, 0.6f, Fx.Faded(Palette.SmokeGray, 0.4f));
                        if (PunchThrough(hit)) return;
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
        private float _fuse, _puff;
        private bool _landed;
        private GameObject _owner;

        public static void Spawn(ThrowableDef def, Vector3 start, Vector3 target, GameObject owner)
        {
            var go = new GameObject("Grenade_" + def.id);
            go.transform.position = start;
            if (HeldModels.Spawn(def.id, go.transform) == null)
            {
                var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(ball.GetComponent<Collider>());
                ball.transform.SetParent(go.transform, false);
                ball.transform.localScale = Vector3.one * 0.34f;
                ball.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(def.tint, 0.35f, 0.2f);
            }
            var trail = go.AddComponent<TrailRenderer>();
            trail.sharedMaterial = Fx.Ribbon;
            trail.time = 0.22f;
            trail.startWidth = 0.2f;
            trail.endWidth = 0f;
            trail.startColor = Fx.Faded(Color.Lerp(def.tint, Palette.HeroCream, 0.5f), 0.55f);
            trail.endColor = Fx.Faded(def.tint, 0f);
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Fx.Bits(start, Palette.SmokeGray, 1, 3f, 0.11f); // the lever flies off

            var g = go.AddComponent<ThrownGrenade>();
            g._def = def;
            g._fuse = def.fuseTime;
            g._owner = owner;

            Vector3 flat = new Vector3(target.x - start.x, 0f, target.z - start.z);
            float time = Mathf.Clamp(flat.magnitude / 12f, 0.45f, 1.15f);
            float vx = flat.x / time;
            float vz = flat.z / time;
            float vy = (RaidMaps.Here.Top(target.x, target.z) + 0.2f - start.y + 0.5f * 18f * time * time) / time;
            g._velocity = new Vector3(vx, vy, vz);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _velocity.y -= 18f * dt;
            Vector3 next = transform.position + _velocity * dt;

            float floor = RaidMaps.Here.GroundBelow(next, 0.25f);
            if (next.y < floor + 0.18f)
            {
                next.y = floor + 0.18f;
                if (_def.type == ThrowableType.Molotov) { transform.position = next; Detonate(); return; }
                if (_velocity.y < -2f)
                {
                    AudioSynth.PlayAt("clink", next, 0.45f, 0.15f);
                    Fx.Dust(new Vector3(next.x, floor, next.z), 3, 1.6f, 0.5f, Fx.Faded(Palette.FloorTile, 0.4f));
                }
                _landed = true;
                _velocity.y = -_velocity.y * 0.38f;
                _velocity.x *= 0.62f;
                _velocity.z *= 0.62f;
            }
            if (Physics.Raycast(transform.position, new Vector3(_velocity.x, 0f, _velocity.z).normalized, out RaycastHit hit, 0.45f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.gameObject != _owner)
                {
                    Vector3 flat = Vector3.Reflect(new Vector3(_velocity.x, 0f, _velocity.z), hit.normal) * 0.55f;
                    _velocity.x = flat.x;
                    _velocity.z = flat.z;
                }
            }

            transform.position = next;
            float roll = Mathf.Clamp01(new Vector2(_velocity.x, _velocity.z).magnitude / 5f);
            transform.Rotate((Vector3.right * 420f + Vector3.forward * 210f) * (roll * dt));

            _fuse -= dt;
            Smoulder(dt);
            if (_fuse <= 0f) Detonate();
        }

        /// <summary>What can be seen before it goes off: a burning rag, a hissing can, the reach of a live grenade.</summary>
        private void Smoulder(float dt)
        {
            _puff -= dt;
            if (_puff > 0f) return;
            Vector3 top = transform.position + transform.up * 0.28f;
            switch (_def.type)
            {
                case ThrowableType.Molotov:
                    _puff = 0.022f;
                    Fx.Flame(top, _velocity * 0.12f + Vector3.up * 0.6f, 0.52f, 0.3f);
                    break;
                case ThrowableType.Smoke:
                case ThrowableType.Catnip:
                    _puff = 0.05f;
                    Fx.Smoke(top, Vector3.up * 0.7f, Fx.Faded(_def.type == ThrowableType.Smoke ? Palette.SmokeGray : Palette.CatnipPurple, 0.4f), 0.6f, 0.7f);
                    break;
                case ThrowableType.Decoy:
                    _puff = 0.05f;
                    Fx.Sparks(top, Palette.LanternAmber, 1, 2.5f);
                    break;
                default:
                    if (!_landed) return;
                    _puff = Mathf.Lerp(0.12f, 0.42f, _fuse / 1.2f); // quicker and quicker
                    Color c = _def.type == ThrowableType.Emp ? Palette.ArmorBlue : _def.type == ThrowableType.Flash ? Palette.FlashlightWarm : Palette.DangerCoral;
                    Fx.Glow(transform.position + Vector3.up * 0.2f, c, 0.8f, 0.12f);
                    Fx.Ring(new Vector3(transform.position.x, RaidMaps.Here.GroundBelow(transform.position), transform.position.z), Fx.Faded(c, 0.4f), _def.radius, 0.4f);
                    break;
            }
        }

        private void Detonate()
        {
            Vector3 pos = transform.position;
            NoiseSystem.Emit(pos, _def.noiseRadius, _owner, true);

            switch (_def.type)
            {
                case ThrowableType.Frag:
                    Blast.Explosive(pos, _def.radius, false);
                    Blast.Hurt(pos, _def.radius, _def.damage, 3, 7f, _owner, new DamageSource(null, true, pos, breaches: true));
                    break;

                case ThrowableType.Smoke:
                    AudioSynth.PlayAt("smoke", pos, 0.7f);
                    var cloudGo = new GameObject("SmokeCloud");
                    cloudGo.transform.position = new Vector3(pos.x, RaidMaps.Here.GroundBelow(pos), pos.z);
                    cloudGo.AddComponent<SmokeCloud>().Init(_def.radius, _def.duration, Palette.SmokeGray);
                    LeaveCan(cloudGo.transform);
                    Blast.GasRelease(pos, _def.radius, Palette.SmokeGray);
                    break;

                case ThrowableType.Flash:
                    Blast.Flashbang(pos, _def.radius);
                    foreach (var col in Physics.OverlapSphere(pos, _def.radius))
                    {
                        var ai = col.GetComponentInParent<EnemyAI>();
                        if (ai != null) ai.ApplyStun(_def.duration);
                    }
                    break;

                case ThrowableType.Molotov:
                    Blast.FireBottle(pos, _def.radius);
                    FireZone.Spawn(pos, _def.radius, _def.duration, _def.damage, _owner);
                    break;

                case ThrowableType.Decoy:
                    DecoyPopper.Spawn(pos, _def.noiseRadius, _owner, _def.id);
                    break;

                case ThrowableType.Emp:
                    Blast.Pulse(pos, _def.radius);
                    SecurityCamera.Shock(pos, _def.radius, _owner);
                    foreach (var col in Physics.OverlapSphere(pos, _def.radius))
                    {
                        var ai = col.GetComponentInParent<EnemyAI>();
                        if (ai != null)
                        {
                            LightningArc.Spawn(pos + Vector3.up * 0.7f, ai.transform.position + Vector3.up, Palette.ArmorBlue, 0.55f, 0.16f);
                            ai.ApplyEmpShock(_def.duration);
                            float empDmg = ai.IsRobotic ? _def.damage * 3.0f : _def.damage;
                            ai.TakeDamage(empDmg, 4, ai.transform.position, Vector3.zero, 0f, _owner);
                        }
                    }
                    break;

                case ThrowableType.Catnip:
                    AudioSynth.PlayAt("catnip", pos, 0.75f);
                    var nipGo = new GameObject("CatnipCloud");
                    nipGo.transform.position = new Vector3(pos.x, RaidMaps.Here.GroundBelow(pos), pos.z);
                    var nip = nipGo.AddComponent<SmokeCloud>();
                    nip.Init(_def.radius * 0.75f, _def.duration, Palette.CatnipPurple);
                    nip.sparkles = true;
                    LeaveCan(nipGo.transform);
                    Blast.GasRelease(pos, _def.radius, Palette.CatnipPurple);
                    foreach (var col in Physics.OverlapSphere(pos, _def.radius))
                    {
                        var ai = col.GetComponentInParent<EnemyAI>();
                        if (ai != null) ai.ApplyCatnip(_def.duration);
                    }
                    break;
            }

            Destroy(gameObject);
        }

        /// <summary>The empty can stays where it landed for as long as it smokes.</summary>
        private void LeaveCan(Transform cloud)
        {
            Transform can = transform.childCount > 0 ? transform.GetChild(0) : null;
            if (can == null) return;
            can.SetParent(cloud, true);
            can.rotation = Quaternion.Euler(0f, can.eulerAngles.y, 86f);
            can.position = cloud.position + Vector3.up * 0.16f;
        }
    }

    public static class SlashArcFx
    {
        public static void Spawn(Vector3 origin, Vector3 forward, float reach, float arcAngle, Color color)
            => SwingTrail.Sweep(new Vector3(origin.x, RaidMaps.Here.GroundBelow(origin) + 0.9f, origin.z), forward, reach, arcAngle, color);
    }

    public static class HitSpark
    {
        public static void Spawn(Vector3 pos, Color color, int count) => Fx.Sparks(pos, color, count);
    }
}
