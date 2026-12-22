using UnityEngine;
using UnityEngine.InputSystem;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Smooth damped top-down camera rig with Focus-Aim look-ahead,
    /// directional recoil pushback spring, and micro screen shake.
    /// </summary>
    public class TopDownCameraRig : MonoBehaviour
    {
        public static TopDownCameraRig Instance { get; private set; }

        public Transform target;
        public Vector3 offset = new Vector3(0f, 17f, -12.5f);
        public float followSmooth = 0.14f;
        public float lookAheadStrength = 3.2f;
        public float aimMultiplier = 1f;

        private Vector3 _vel;
        private float _shakeAmp;
        private float _shakeTime;
        private Vector3 _recoilKickOffset;
        private Camera _cam;
        private Bounds? _limits;

        private void Awake()
        {
            Instance = this;
            _cam = GetComponent<Camera>();
        }

        public static void Shake(float amplitude, float duration)
        {
            if (Instance == null) return;
            Instance._shakeAmp = Mathf.Max(Instance._shakeAmp, amplitude);
            Instance._shakeTime = Mathf.Max(Instance._shakeTime, duration);
        }

        /// <summary>
        /// Subtle directional camera kick opposite the firing direction, capped comfortably.
        /// </summary>
        public static void Kick(Vector3 shotForward, float strength)
        {
            if (Instance == null) return;
            Vector3 push = new Vector3(-shotForward.x, 0f, -shotForward.z).normalized * (strength * 0.22f);
            Instance._recoilKickOffset = Vector3.ClampMagnitude(Instance._recoilKickOffset + push, 0.55f);
        }

        /// <summary>Keeps the point the camera follows inside an area; null follows the player everywhere.</summary>
        public void LimitView(Bounds? area)
        {
            _limits = area;
            if (target != null) SnapTo(target.position);
        }

        private Vector3 Focus(Vector3 p) => _limits.HasValue ? _limits.Value.ClosestPoint(p) : p;

        public void SnapTo(Vector3 targetPosition)
        {
            transform.position = Focus(targetPosition) + offset;
            _vel = Vector3.zero;
            _recoilKickOffset = Vector3.zero;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            _recoilKickOffset = Vector3.Lerp(_recoilKickOffset, Vector3.zero, 11f * Time.unscaledDeltaTime);

            Vector3 lookAhead = Vector3.zero;
            if (Mouse.current != null && _cam != null)
            {
                Vector2 m = Mouse.current.position.ReadValue();
                Vector2 norm = new Vector2((m.x / Screen.width) - 0.5f, (m.y / Screen.height) - 0.5f);
                bool focusing = Mouse.current.rightButton.isPressed;
                float mult = focusing ? 1.85f * aimMultiplier : 0.65f;
                lookAhead = new Vector3(norm.x * lookAheadStrength * mult, 0f, norm.y * lookAheadStrength * mult);
            }

            Vector3 desired = Focus(target.position) + offset + lookAhead;
            Vector3 smoothed = Vector3.SmoothDamp(transform.position, desired, ref _vel, followSmooth) + _recoilKickOffset;

            if (_shakeTime > 0f)
            {
                _shakeTime -= Time.unscaledDeltaTime;
                smoothed += Random.insideUnitSphere * _shakeAmp;
                if (_shakeTime <= 0f) _shakeAmp = 0f;
            }

            transform.position = smoothed;
            transform.rotation = Quaternion.Euler(52f, 0f, 0f);
        }
    }
}
