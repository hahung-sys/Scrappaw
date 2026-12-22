using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>Turns a prop (fan, pump wheel) or swings it back and forth (punching bag).</summary>
    public class Spinner : MonoBehaviour
    {
        public Vector3 axis = Vector3.forward;
        public float degreesPerSecond = 120f;
        [Tooltip("Above 0: swing by this many degrees instead of turning all the way round.")]
        public float swingAngle;
        public float swingSpeed = 1.6f;

        private Quaternion _rest;

        private void Awake() => _rest = transform.localRotation;

        private void Update()
        {
            float angle = swingAngle > 0f ? Mathf.Sin(Time.time * swingSpeed) * swingAngle : Time.time * degreesPerSecond % 360f;
            transform.localRotation = _rest * Quaternion.AngleAxis(angle, axis);
        }
    }
}
