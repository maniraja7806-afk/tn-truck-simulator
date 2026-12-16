using UnityEngine;

namespace TNTruckSim.AI
{
    /// <summary>
    /// Roadside pedestrian patrol kept safely along village footpaths/shops outside traffic lanes.
    /// </summary>
    public class PedestrianController : MonoBehaviour
    {
        public Vector3 patrolStart;
        public Vector3 patrolEnd;
        public float walkSpeed = 1.35f;

        private float _phase;

        private void Start()
        {
            if (patrolStart == Vector3.zero && patrolEnd == Vector3.zero)
            {
                patrolStart = transform.position;
                patrolEnd = transform.position + transform.forward * 14f;
            }
        }

        private void Update()
        {
            _phase += Time.deltaTime * walkSpeed / Mathf.Max(1f, Vector3.Distance(patrolStart, patrolEnd));
            float t = Mathf.PingPong(_phase, 1f);
            Vector3 next = Vector3.Lerp(patrolStart, patrolEnd, t);
            Vector3 dir = next - transform.position;
            if (dir.sqrMagnitude > 0.0001f)
            {
                transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
            }
            transform.position = next;
        }
    }
}
