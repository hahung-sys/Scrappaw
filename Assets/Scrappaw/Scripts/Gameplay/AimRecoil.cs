using UnityEngine;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// How far recoil has pushed the aim off the mouse. The first shot goes where the mouse points; the longer the
    /// trigger is held, the more the gun weaves in its own way and trembles. It settles soon after the last shot.
    /// </summary>
    public class AimRecoil
    {
        private const float MaxYaw = 5f;

        /// <summary>Degrees the aim is turned away from the mouse.</summary>
        public float Yaw { get; private set; }
        /// <summary>Metres the crosshair is pushed away from the player.</summary>
        public float Climb { get; private set; }
        /// <summary>0 = rested, 1 = long burst.</summary>
        public float Heat { get; private set; }

        private float _drift, _sinceShot = 9f, _mult = 1f;
        private int _shots;

        public void Reset()
        {
            Yaw = Climb = Heat = _drift = 0f;
            _shots = 0;
            _sinceShot = 9f;
        }

        public void Shot(GunDef gun, float mult)
        {
            if (_sinceShot > 0.45f) _shots = 0;
            _shots++;
            _sinceShot = 0f;
            _mult = mult;
            // Slow single shots keep a kick of their own, fast guns build theirs up over about eight rounds
            float weave = Mathf.Sin(_shots * 0.62f) + gun.recoilBias;
            float grip = gun.RapidFire ? Heat : 0.8f;
            _drift += (gun.recoilPull * 1.5f * weave * grip + Random.Range(-gun.recoilSide, gun.recoilSide) * (0.6f + 0.9f * Heat)) * mult;
            _drift = Mathf.Clamp(_drift, -MaxYaw, MaxYaw);
            Climb = Mathf.Min(1.5f, Climb + gun.recoilKick * mult * 0.34f);
            Heat = Mathf.Min(1f, Heat + 0.125f);
        }

        public void Tick(GunDef gun, float dt, bool focusing)
        {
            _sinceShot += dt;
            bool firing = _sinceShot < (gun.burst > 1 ? gun.burstPause + 0.05f : gun.autoFire ? Mathf.Max(0.16f, 80f / gun.rpm) : 0.16f);
            float speed = gun.recoilRecovery * (focusing ? 1.25f : 1f) * (firing ? 0.42f : 1f);
            float keep = Mathf.Exp(-speed * dt);
            _drift *= keep;
            Climb *= Mathf.Exp(-9f * dt);
            if (!firing) Heat = Mathf.MoveTowards(Heat, 0f, 3.2f * dt);
            float tremble = (Mathf.PerlinNoise(Time.time * 10f, 3.7f) - 0.5f) * 3.2f * gun.recoilTremble * Heat * _mult;
            Yaw = Mathf.Clamp(_drift + tremble, -MaxYaw, MaxYaw);
        }
    }
}
