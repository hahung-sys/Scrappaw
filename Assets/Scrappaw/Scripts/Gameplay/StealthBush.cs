using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    /// <summary>A thicket of ferns: whoever crouches in it is hard to make out. Pushing through it upright only shakes the leaves.</summary>
    public class StealthBush : MonoBehaviour
    {
        /// <summary>What is left of an enemy's sight, and how near it always sees the cat, whatever else hides it.</summary>
        public const float SightLeft = 0.42f, AlwaysSeen = 3f;

        private static readonly List<StealthBush> All = new List<StealthBush>();

        public Vector2 half = new Vector2(1.6f, 1.4f);
        private bool _hiding;
        private float _shake, _nextRustle;
        private Vector3 _lastPos;
        private Quaternion _rest;

        private void Awake() => _rest = transform.rotation;
        private void OnEnable() => All.Add(this);
        private void OnDisable() => All.Remove(this);

        private bool Contains(Vector3 p)
        {
            Vector3 d = Quaternion.Inverse(_rest) * (p - transform.position);
            return Mathf.Abs(d.y) < 0.8f && d.x * d.x / (half.x * half.x) + d.z * d.z / (half.y * half.y) < 1f;
        }

        public static bool Hides(PlayerController p)
        {
            if (!p.isCrouching) return false;
            foreach (StealthBush b in All)
                if (b.Contains(p.transform.position)) return true;
            return false;
        }

        private void Update()
        {
            var p = PlayerController.Instance;
            if (p == null) return;
            Vector3 at = p.transform.position;
            bool inside = (at - transform.position).sqrMagnitude < 9f && Contains(at);
            if (inside && p.isCrouching && !_hiding) FloatingCombatText.Spawn(at, "ẨN NẤP", Palette.ExtractGreen, 0.9f);
            _hiding = inside && p.isCrouching;
            _nextRustle -= Time.deltaTime;
            if (inside && !p.isCrouching && (at - _lastPos).sqrMagnitude > 0.0004f)
            {
                _shake = 1f;
                if (_nextRustle <= 0f)
                {
                    _nextRustle = 0.42f;
                    AudioSynth.PlayAt("rustle", at, 0.35f, 0.15f);
                }
            }
            _lastPos = at;
            if (_shake <= 0f) return;
            _shake = Mathf.Max(0f, _shake - Time.deltaTime * 1.6f);
            transform.rotation = _rest * Quaternion.Euler(Mathf.Sin(Time.time * 19f) * 2.6f * _shake, 0f, Mathf.Cos(Time.time * 23f) * 2.6f * _shake);
        }
    }
}
