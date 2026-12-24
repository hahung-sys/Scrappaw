using UnityEngine;

namespace Scrappaw.Gameplay
{
    /// <summary>
    /// Rùa Mini "Mai Két" — follows the player faithfully, ignores weight,
    /// and protects items stored inside on death (just like Duckov's dog companion!).
    /// </summary>
    public class TurtleCompanion : MonoBehaviour
    {
        public Transform target;
        public float followDistance = 2.0f;
        public float moveSpeed = 5.4f;

        private float _floor;

        private void Start()
        {
            _floor = RaidMaps.Here.Top(transform.position.x, transform.position.z);
            if (transform.childCount == 0)
                CatModelBuilder.BuildTurtle(transform);
        }

        private void Update()
        {
            if (target == null) return;
            Vector3 desired = target.position - target.forward * 1.4f + target.right * -1.35f;
            desired.y = 0f;
            Vector3 diff = desired - transform.position;
            diff.y = 0f;
            float dist = diff.magnitude;

            if (dist > followDistance * 0.6f)
            {
                float speed = dist > 7f ? moveSpeed * 1.9f : moveSpeed;
                transform.position += diff.normalized * Mathf.Min(dist, speed * Time.deltaTime);
                if (diff.sqrMagnitude > 0.01f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(diff), 8f * Time.deltaTime);
            }

            // Cute tiny waddle bob
            float bob = dist > 0.6f ? Mathf.Abs(Mathf.Sin(Time.time * 10f)) * 0.07f : Mathf.Sin(Time.time * 2.5f) * 0.02f;
            Vector3 p = transform.position;
            _floor = Mathf.MoveTowards(_floor, RaidMaps.Here.Top(p.x, p.z), 7f * Time.deltaTime); // hops up and down ledges
            p.y = _floor + bob;
            transform.position = p;
        }
    }
}
