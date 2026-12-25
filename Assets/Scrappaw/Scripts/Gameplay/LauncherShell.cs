using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    /// <summary>40 mm grenade: flies in a flat arc to the aimed spot and bursts on whatever it touches first.</summary>
    public class LauncherShell : MonoBehaviour
    {
        private const float Speed = 27f, Gravity = 18f;

        private GunDef _gun;
        private float _damage, _puff;
        private Vector3 _velocity, _from;
        private GameObject _owner;

        public static void Fire(GunDef gun, Vector3 start, Vector3 target, float damage, GameObject owner)
        {
            var go = new GameObject("LauncherShell");
            go.AddComponent<RaidSpawned>();
            go.transform.position = start;
            if (HeldModels.Spawn(gun.AmmoId, go.transform) == null)
            {
                var ball = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                Destroy(ball.GetComponent<Collider>());
                ball.transform.SetParent(go.transform, false);
                ball.transform.localScale = Vector3.one * 0.18f;
                ball.GetComponent<Renderer>().sharedMaterial = Palette.MakeToyMaterial(Palette.BossGold, 0.5f, 0.5f);
            }
            var trail = go.AddComponent<TrailRenderer>();
            trail.sharedMaterial = Fx.Ribbon;
            trail.time = 0.25f;
            trail.startWidth = 0.16f;
            trail.endWidth = 0f;
            trail.startColor = Fx.Faded(Palette.SmokeGray, 0.5f);
            trail.endColor = Fx.Faded(Palette.SmokeGray, 0f);
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var shell = go.AddComponent<LauncherShell>();
            shell._gun = gun;
            shell._damage = damage;
            shell._owner = owner;
            shell._from = start;
            Vector3 flat = new Vector3(target.x - start.x, 0f, target.z - start.z);
            float climb = target.y - RaidMaps.Here.GroundBelow(start);
            float time = Mathf.Max(0.12f, flat.magnitude / Speed) + Mathf.Clamp(climb * 0.2f, 0f, 0.35f); // lobbed over the edge of higher ground
            shell._velocity = flat / time + Vector3.up * ((target.y + 0.1f - start.y + 0.5f * Gravity * time * time) / time);
            go.transform.rotation = Quaternion.FromToRotation(Vector3.up, shell._velocity);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _velocity.y -= Gravity * dt;
            Vector3 step = _velocity * dt;
            RaycastHit first = default;
            foreach (RaycastHit hit in Physics.RaycastAll(transform.position, step.normalized, step.magnitude + 0.1f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                if (!(_owner != null && hit.collider.transform.IsChildOf(_owner.transform)) && (first.collider == null || hit.distance < first.distance)) first = hit;
            if (first.collider != null)
            {
                transform.position = first.point - step.normalized * 0.1f;
                Burst();
                return;
            }
            transform.position += step;
            transform.rotation = Quaternion.FromToRotation(Vector3.up, _velocity);
            _puff -= dt;
            if (_puff <= 0f)
            {
                _puff = 0.03f;
                Fx.Smoke(transform.position, Vector3.up * 0.3f, Fx.Faded(Palette.SmokeGray, 0.25f), 0.35f, 0.45f);
            }
            if (transform.position.y < RaidMaps.Here.GroundBelow(transform.position, 0.25f) + 0.1f) Burst();
        }

        private void Burst()
        {
            Vector3 pos = new Vector3(transform.position.x, Mathf.Max(RaidMaps.Here.GroundBelow(transform.position, 0.25f) + 0.18f, transform.position.y), transform.position.z);
            NoiseSystem.Emit(pos, 36f, _owner, true);
            Blast.Explosive(pos, _gun.blastRadius, false);
            Blast.Hurt(pos, _gun.blastRadius, _damage, 3, 7f, _owner, new DamageSource(_gun, true, _from, breaches: true));
            Destroy(gameObject);
        }
    }
}
