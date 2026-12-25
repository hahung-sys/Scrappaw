using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Air one cannot breathe. A cat without a mask loses life in it, whatever armour it wears; at the edge it is warned.
    /// </summary>
    public class ToxicZone : MonoBehaviour
    {
        public const float PerSecond = 15f; // before the difficulty
        public const float Grace = 0.7f;    // one breath
        private const float Edge = 2.6f;

        private static readonly List<ToxicZone> All = new List<ToxicZone>();

        public Vector2 size = Vector2.one; // x, z
        private float _hiss;

        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        private bool Reaches(Vector3 p, float margin)
        {
            Vector3 d = p - transform.position;
            return Mathf.Abs(d.x) < size.x * 0.5f + margin && Mathf.Abs(d.z) < size.y * 0.5f + margin && Mathf.Abs(d.y) < 3f;
        }

        public static bool At(Vector3 p) => Any(p, 0f);
        public static bool Near(Vector3 p) => Any(p, Edge);

        private static bool Any(Vector3 p, float margin)
        {
            for (int i = 0; i < All.Count; i++)
                if (All[i].Reaches(p, margin)) return true;
            return false;
        }

        private void Update()
        {
            _hiss -= Time.deltaTime;
            var p = PlayerController.Instance;
            if (_hiss > 0f || p == null || !Reaches(p.transform.position, 9f)) return;
            _hiss = Random.Range(2.6f, 4.4f);
            AudioSynth.PlayAt("hiss", transform.position, 0.45f, 0.12f);
        }
    }
}
