using System;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Moves a melee weapon and the body holding it: ready stance, charging, wind-up, strike, follow-through.
    /// Damage is dealt when the blade passes the middle of the strike, so hits land with the picture.
    /// </summary>
    public class MeleeSwing
    {
        /// <summary>Weapon placed around the body (degrees, metres) and what the body does with it.</summary>
        public struct Pose
        {
            public float yaw, wrist;      // where around the body the grip is, and how far the blade leads or trails it
            public float pitch, roll;     // blade up (-) or down (+), edge turned
            public float radius, height;
            public float twist, lean, step;

            public static Pose Lerp(Pose a, Pose b, float t) => new Pose
            {
                yaw = Mathf.LerpUnclamped(a.yaw, b.yaw, t), wrist = Mathf.LerpUnclamped(a.wrist, b.wrist, t),
                pitch = Mathf.LerpUnclamped(a.pitch, b.pitch, t), roll = Mathf.LerpUnclamped(a.roll, b.roll, t),
                radius = Mathf.LerpUnclamped(a.radius, b.radius, t), height = Mathf.LerpUnclamped(a.height, b.height, t),
                twist = Mathf.LerpUnclamped(a.twist, b.twist, t), lean = Mathf.LerpUnclamped(a.lean, b.lean, t),
                step = Mathf.LerpUnclamped(a.step, b.step, t)
            };

            public Vector3 Position => Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, height, radius);
            public Quaternion Rotation => Quaternion.Euler(pitch, yaw + wrist, roll);
        }

        public static readonly Pose Ready = new Pose { yaw = 48f, wrist = -30f, pitch = -28f, roll = -40f, radius = 0.62f, height = 0.02f };

        /// <summary>A strike is running, up to the end of its follow-through.</summary>
        public bool Active => _time < _tRest;
        /// <summary>The blade has not come to rest yet: no shooting now.</summary>
        public bool Busy => _time < _tFollow;
        public bool Charging { get; private set; }
        public Pose Current { get; private set; } = Ready;

        private MeleeDef _def;
        private Pose _from, _cocked, _hit, _past;
        private float _time = 9f, _tCock, _tHit, _tFollow, _tRest;
        private bool _heavy, _landed, _whooshed, _glinted;
        private float _charge;
        private Action _onHit;
        private SwingTrail _trail;

        public void Charge(MeleeDef def, float full)
        {
            if (Active && _time < _tFollow) return;
            _def = def;
            _time = 9f;
            Charging = true;
            _charge = Mathf.Clamp01(full);
        }

        public void CancelCharge()
        {
            Charging = false;
            _glinted = false;
        }

        /// <summary>Drops a strike, for whoever needs the hands free.</summary>
        public void Stop()
        {
            if (!Active) return;
            _time = 9f;
            CloseTrail();
        }

        /// <summary>Starts a strike. Side 1 swings from right to left, -1 back again.</summary>
        public void Begin(MeleeDef def, bool heavy, int side, Action onHit)
        {
            CancelCharge();
            CloseTrail();
            _def = def;
            _heavy = heavy;
            _onHit = onHit;
            _from = Current;
            _time = 0f;
            _landed = _whooshed = false;
            Strike(def, heavy, side, out _cocked, out _hit, out _past);
            float beat = def.attackCooldown;
            _tCock = heavy ? 0.05f : Mathf.Clamp(beat * 0.17f, 0.045f, 0.12f);
            _tHit = _tCock + Mathf.Clamp(beat * 0.19f, 0.06f, 0.12f) * (heavy ? 1.1f : 1f);
            _tFollow = _tHit + beat * (heavy ? 0.24f : 0.12f);
            _tRest = _tFollow + beat * (heavy ? 0.5f : 0.36f);
        }

        /// <summary>Advances the pose. The body is needed to leave a trail where the blade really passed.</summary>
        public void Tick(float dt, Transform actor, Transform body)
        {
            if (Active)
            {
                float before = _time;
                _time += dt;
                if (!_whooshed && _time >= _tCock * 0.6f)
                {
                    _whooshed = true;
                    PlaySwingSfx(actor, _heavy ? "whoosh" : "swing", _heavy ? 0.8f : 0.6f, 0.12f);
                }
                if (_time > _tCock && before < _tFollow) LeaveTrail(Mathf.Max(before, _tCock), Mathf.Min(_time, _tFollow), actor, body);
                if (_time >= _tFollow) CloseTrail();
                Current = Evaluate(_time);
                if (!_landed && _time >= Mathf.Lerp(_tCock, _tHit, 0.55f))
                {
                    _landed = true;
                    Action hit = _onHit;
                    _onHit = null;
                    hit?.Invoke();
                }
                return;
            }
            CloseTrail();
            if (Charging && _def != null)
            {
                Strike(_def, true, 1, out Pose cocked, out _, out _);
                Pose aim = Pose.Lerp(Ready, cocked, Mathf.SmoothStep(0f, 1f, _charge));
                if (_charge >= 1f)
                {
                    aim.wrist += Mathf.Sin(Time.time * 47f) * 1.6f;
                    aim.pitch += Mathf.Sin(Time.time * 39f) * 1.3f;
                    if (!_glinted && body != null)
                    {
                        _glinted = true;
                        BladeAt(aim, actor, body, out _, out Vector3 tip);
                        Fx.Glint(tip, _def.isElectricStun ? Palette.ArmorBlue : Palette.FlashlightWarm);
                        PlaySwingSfx(actor, "charged", 0.5f, 0.03f);
                    }
                }
                Current = Pose.Lerp(Current, aim, 1f - Mathf.Exp(-22f * dt));
                return;
            }
            Current = Pose.Lerp(Current, Ready, 1f - Mathf.Exp(-14f * dt));
        }

        private static void PlaySwingSfx(Transform actor, string key, float volume, float pitchJitter)
        {
            bool isPlayer = PlayerController.Instance != null && actor == PlayerController.Instance.transform;
            if (isPlayer || actor == null) AudioSynth.Play(key, volume, pitchJitter);
            else AudioSynth.PlayAt(key, actor.position, volume, pitchJitter);
        }

        private Pose Evaluate(float t)
        {
            if (t < _tCock)
            {
                float k = t / _tCock;
                return Pose.Lerp(_from, _cocked, 1f - (1f - k) * (1f - k));
            }
            if (t < _tHit)
            {
                float k = (t - _tCock) / (_tHit - _tCock);
                return Pose.Lerp(_cocked, _hit, k * k * (3f - 2f * k));
            }
            if (t < _tFollow)
            {
                float k = (t - _tHit) / (_tFollow - _tHit);
                return Pose.Lerp(_hit, _past, 1f - (1f - k) * (1f - k));
            }
            return Pose.Lerp(_past, Ready, Mathf.SmoothStep(0f, 1f, (t - _tFollow) / (_tRest - _tFollow)));
        }

        // ---------------------------------------------------------------- how each weapon moves
        private static void Strike(MeleeDef def, bool heavy, int side, out Pose cocked, out Pose hit, out Pose past)
        {
            float s = side, half = def.arcAngle * 0.5f;
            switch (def.pattern)
            {
                case MeleePattern.Thrust when !def.isElectricStun || heavy:
                    cocked = new Pose { yaw = 62f, wrist = -60f, pitch = -4f, roll = -90f, radius = heavy ? 0.30f : 0.40f, height = 0.06f, twist = heavy ? 34f : 20f, lean = -5f, step = heavy ? -0.16f : -0.06f };
                    hit = new Pose { yaw = 6f * s, wrist = -6f * s, pitch = 2f, roll = -90f, radius = heavy ? 1.10f : 0.98f, height = 0.10f, twist = heavy ? -22f : -14f, lean = 10f, step = heavy ? 0.42f : 0.24f };
                    past = hit;
                    past.radius -= 0.10f;
                    break;

                case MeleePattern.HeavySlam when heavy:
                    cocked = new Pose { yaw = 14f, wrist = -10f, pitch = -132f, roll = 0f, radius = 0.20f, height = 0.86f, twist = 12f, lean = -16f, step = -0.10f };
                    hit = new Pose { yaw = 0f, wrist = 0f, pitch = 27f, roll = 0f, radius = 0.88f, height = 0.02f, twist = -6f, lean = 24f, step = 0.26f };
                    past = hit;
                    past.pitch += 6f;
                    past.height -= 0.05f;
                    break;

                case MeleePattern.HeavySlam: // a slanted chop from the shoulder
                    cocked = new Pose { yaw = half * s, wrist = 34f * s, pitch = -58f, roll = -42f * s, radius = 0.50f, height = 0.52f, twist = 22f * s, lean = -8f, step = -0.05f };
                    hit = new Pose { yaw = -half * 0.75f * s, wrist = -26f * s, pitch = 22f, roll = -58f * s, radius = 0.82f, height = -0.02f, twist = -22f * s, lean = 13f, step = 0.16f };
                    past = hit;
                    past.yaw -= 12f * s;
                    break;

                case MeleePattern.IaiDash when heavy: // drawn from the left hip
                    cocked = new Pose { yaw = -72f, wrist = -128f, pitch = 8f, roll = 90f, radius = 0.42f, height = -0.06f, twist = -34f, lean = 14f, step = -0.10f };
                    hit = new Pose { yaw = half, wrist = 36f, pitch = -4f, roll = 90f, radius = 0.84f, height = 0.16f, twist = 34f, lean = 9f, step = 0.22f };
                    past = hit;
                    past.yaw += 16f;
                    past.wrist += 18f;
                    break;

                default: // level sweep
                    float extra = heavy ? 26f : 8f, turn = heavy ? 46f : 26f;
                    cocked = new Pose { yaw = (half + extra) * s, wrist = 44f * s, pitch = -10f, roll = -90f * s, radius = 0.58f, height = 0.20f, twist = turn * s, lean = -4f, step = -0.05f };
                    hit = new Pose { yaw = -half * s, wrist = -34f * s, pitch = 5f, roll = -90f * s, radius = 0.80f, height = 0.06f, twist = -turn * s, lean = 9f, step = heavy ? 0.24f : 0.12f };
                    past = hit;
                    past.yaw -= (heavy ? 30f : 12f) * s;
                    past.wrist -= 16f * s;
                    break;
            }
        }

        // ---------------------------------------------------------------- trail
        private void LeaveTrail(float from, float to, Transform actor, Transform body)
        {
            if (body == null || actor == null) return;
            if (_trail == null)
            {
                Color c = _def.isElectricStun ? Palette.ArmorBlue : _heavy ? Palette.UiAccent : Color.Lerp(_def.bladeColor, Palette.HeroCream, 0.65f);
                c.a = _heavy ? 0.95f : 0.75f;
                _trail = SwingTrail.Begin(c, _heavy ? 0.24f : 0.17f);
            }
            int n = Mathf.Clamp(Mathf.CeilToInt((to - from) / 0.004f), 1, 24);
            for (int i = 1; i <= n; i++)
            {
                float t = Mathf.Lerp(from, to, i / (float)n);
                BladeAt(Evaluate(t), actor, body, out Vector3 root, out Vector3 tip);
                _trail.Add(root, tip, Time.time - (to - t));
            }
        }

        private void BladeAt(Pose p, Transform actor, Transform body, out Vector3 root, out Vector3 tip)
        {
            Matrix4x4 m = actor.localToWorldMatrix * Matrix4x4.TRS(body.localPosition, BodyRotation(p), body.localScale)
                * Matrix4x4.TRS(p.Position, p.Rotation, Vector3.one);
            root = m.MultiplyPoint3x4(new Vector3(0f, 0f, _def.heldLength * 0.3f));
            tip = m.MultiplyPoint3x4(new Vector3(0f, 0f, _def.heldLength));
        }

        public static Quaternion BodyRotation(Pose p) => Quaternion.Euler(p.lean, p.twist, 0f);

        private void CloseTrail()
        {
            if (_trail != null) _trail.End();
            _trail = null;
        }
    }
}
