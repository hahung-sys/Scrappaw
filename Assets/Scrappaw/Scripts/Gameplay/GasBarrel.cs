using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.Gameplay
{
    public class GasBarrel : MonoBehaviour, IDamageable
    {
        public float hp = 35f;
        private float _fullHp;
        private bool _exploded;
        public bool IsAlive => !_exploded;

        private void Awake() => _fullHp = hp;

        /// <summary>A new raid finds every barrel back in its place.</summary>
        public void ResetForRaid()
        {
            if (!_exploded) { if (_fullHp > 0f) hp = _fullHp; return; }
            _exploded = false;
            hp = _fullHp;
            gameObject.SetActive(true);
        }

        public void TakeDamage(float amount, int armorPen, Vector3 hitPoint, Vector3 pushDir, float knockback, GameObject attacker)
        {
            if (_exploded) return;
            hp -= amount;
            if (hp <= 0f)
            {
                _exploded = true;
                Blast.Explosive(transform.position, 5.5f, true);
                NoiseSystem.Emit(transform.position, 32f, attacker, true);
                foreach (var col in Physics.OverlapSphere(transform.position, 5.5f))
                {
                    if (col.gameObject == gameObject) continue;
                    var d = col.GetComponentInParent<IDamageable>();
                    if (d != null && d.IsAlive)
                        DamageSource.Deal(new DamageSource(null, true, transform.position), d, 110f, 3, col.transform.position, (col.transform.position - transform.position).normalized, 9f, attacker);
                }
                gameObject.SetActive(false);
            }
        }
    }
}
