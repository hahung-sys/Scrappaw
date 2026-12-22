using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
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
