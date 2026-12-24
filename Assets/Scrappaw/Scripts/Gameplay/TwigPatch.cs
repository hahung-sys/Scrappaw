using System.Collections.Generic;
using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>Dry branches on the ground. They crack under a running cat; a crouching one sets its paws between them.</summary>
    public class TwigPatch : MonoBehaviour
    {
        public const float NoiseRadius = 11f;
        private static readonly List<TwigPatch> All = new List<TwigPatch>();

        public Vector2 half = new Vector2(1.5f, 1.2f);

        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        public static bool Under(Vector3 p)
        {
            foreach (TwigPatch t in All)
            {
                Vector3 d = t.transform.InverseTransformPoint(p);
                if (Mathf.Abs(d.x) < t.half.x && Mathf.Abs(d.z) < t.half.y && Mathf.Abs(d.y) < 0.8f) return true;
            }
            return false;
        }
    }
}
