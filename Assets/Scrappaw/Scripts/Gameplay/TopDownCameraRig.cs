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

        /// <summary>On high ground the camera pulls back a little: a wider view is what the climb is for.</summary>
        private const float HighGround = 1.1f, HighPullBack = 1.11f;
        private float _pull = 1f;
        private Vector3 Offset => offset * _pull;
        private static float PullAt(Vector3 p) => !RaidMaps.Here.Flat && p.y > HighGround ? HighPullBack : 1f;

        private Vector3 _vel;
        private float _shakeAmp;
        private float _shakeTime;
        private Vector3 _recoilKickOffset;
        private Vector3 _steady; // where the camera would be without kick and shake

        /// <summary>How far kick and shake have moved the camera this frame. Aiming leaves it out.</summary>
        public Vector3 Jolt { get; private set; }

        /// <summary>1 = the low view of the bunker behind the title, 0 = the view from above, between = gliding.</summary>
        public float TitleView { get; private set; }
        private const float TitleGlide = 0.8f, TitleFov = 40f;
        private static readonly Vector3 TitleEye = new Vector3(1f, 4.5f, -83f), TitleLookAt = new Vector3(-2f, 1f, -73f); // higher than the walls: no sky
        private bool _title;
        private float _fov;
        private Vector2 _sway;

        private const float LimitGlide = 0.9f;
        private Camera _cam;
        private Bounds? _limits;
        private Vector3 _fromMin, _fromMax;
        private float _limitBlend = 1f;

        private void Awake()
        {
            Instance = this;
            _cam = GetComponent<Camera>();
            _fov = _cam.fieldOfView;
            _steady = transform.position;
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
        public void LimitView(Bounds? area, bool snap = true)
        {
            // A glide starts from where the limits are now, also halfway through another one
            bool glide = CurrentLimits(out Vector3 min, out Vector3 max) && area.HasValue && !snap;
            if (glide) { _fromMin = min; _fromMax = max; }
            _limitBlend = glide ? 0f : 1f;
            _limits = area;
            if (snap && target != null) SnapTo(target.position);
        }

        public void ShowTitle(bool glide)
        {
            _title = true;
            if (!glide) TitleView = 1f;
        }

        public void LeaveTitle() => _title = false;

        /// <summary>Lays the title view over the usual one. It drifts slowly and leans a little towards the mouse.</summary>
        private void BlendTitle()
        {
            if (!_title && TitleView <= 0f) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), t = Time.unscaledTime;
            TitleView = Mathf.MoveTowards(TitleView, _title ? 1f : 0f, dt / TitleGlide);
            Vector2 lean = Vector2.zero;
            if (Mouse.current != null)
            {
                Vector2 m = Mouse.current.position.ReadValue();
                lean = new Vector2(Mathf.Clamp01(m.x / Screen.width) - 0.5f, Mathf.Clamp01(m.y / Screen.height) - 0.5f);
            }
            _sway = Vector2.Lerp(_sway, lean, 1f - Mathf.Exp(-3f * dt));
            Vector3 eye = TitleEye + new Vector3(Mathf.Sin(t * 0.21f) * 0.22f + _sway.x * 0.7f, Mathf.Sin(t * 0.16f) * 0.1f + _sway.y * 0.35f, 0f);
            float k = Mathf.SmoothStep(0f, 1f, TitleView);
            transform.SetPositionAndRotation(Vector3.Lerp(transform.position, eye, k), Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(TitleLookAt - eye), k));
            _cam.fieldOfView = Mathf.Lerp(_fov, TitleFov, k);
        }

        private bool CurrentLimits(out Vector3 min, out Vector3 max)
        {
            if (!_limits.HasValue)
            {
                min = max = Vector3.zero;
                return false;
            }
            Bounds b = _limits.Value;
            if (_limitBlend >= 1f)
            {
                min = b.min;
                max = b.max;
                return true;
            }
            float k = Mathf.SmoothStep(0f, 1f, _limitBlend);
            min = Vector3.Lerp(_fromMin, b.min, k);
            max = Vector3.Lerp(_fromMax, b.max, k);
            return true;
        }

        private Vector3 Focus(Vector3 p)
        {
            if (!CurrentLimits(out Vector3 min, out Vector3 max)) return p;
            return new Vector3(Mathf.Clamp(p.x, min.x, max.x), Mathf.Clamp(p.y, min.y, max.y), Mathf.Clamp(p.z, min.z, max.z));
        }

        public void SnapTo(Vector3 targetPosition)
        {
            _limitBlend = 1f;
            _pull = PullAt(targetPosition);
            _steady = Focus(targetPosition) + Offset;
            Jolt = Vector3.zero;
            _vel = Vector3.zero;
            _recoilKickOffset = Vector3.zero;
            if (TitleView <= 0f) transform.position = _steady;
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

            if (_limitBlend < 1f)
                _limitBlend = Mathf.MoveTowards(_limitBlend, 1f, Time.deltaTime / LimitGlide);
            _pull = Mathf.MoveTowards(_pull, PullAt(target.position), 0.16f * Time.deltaTime);
            Vector3 desired = Focus(target.position) + Offset + lookAhead;
            // Kick and shake are added on top, never fed back: otherwise a burst drags the camera away, further the higher the frame rate
            _steady = Vector3.SmoothDamp(_steady, desired, ref _vel, followSmooth);
            Vector3 jolt = _recoilKickOffset;

            if (_shakeTime > 0f)
            {
                _shakeTime -= Time.unscaledDeltaTime;
                jolt += Random.insideUnitSphere * _shakeAmp;
                if (_shakeTime <= 0f) _shakeAmp = 0f;
            }

            Jolt = jolt;
            transform.position = _steady + jolt;
            transform.rotation = Quaternion.Euler(52f, 0f, 0f);
            BlendTitle();
        }
    }
}
