using UnityEngine;
using TNTruckSim.Input;

namespace TNTruckSim.Vehicles
{
    public enum CameraViewMode
    {
        Follow = 0,
        DriverCockpit = 1,
        Dashboard = 2,
        FrontExterior = 3,
        RearExterior = 4,
        Free = 5,
        Trailer = 6
    }

    /// <summary>
    /// Multi-mode truck camera rig supporting cockpit, dashboard, exterior, follow, trailer, and free orbit views.
    /// </summary>
    public class TruckCameraRig : MonoBehaviour
    {
        public Transform targetTruck;
        public CameraViewMode currentMode = CameraViewMode.Follow;

        [Header("Offsets (Local to Truck)")]
        public Vector3 cockpitOffset = new Vector3(0.45f, 2.02f, 1.95f); // Right-hand drive Indian truck!
        public Vector3 dashboardOffset = new Vector3(0.45f, 1.82f, 2.25f);
        public Vector3 frontExteriorOffset = new Vector3(0f, 1.45f, 3.65f);
        public Vector3 rearExteriorOffset = new Vector3(0f, 2.15f, -4.4f);
        public Vector3 followOffset = new Vector3(0f, 4.2f, -10.5f);
        public Vector3 trailerOffset = new Vector3(2.8f, 3.8f, -12.0f);

        [Header("Smoothing & Free Orbit")]
        public float positionLerpSpeed = 8f;
        public float rotationLerpSpeed = 7f;
        public float freeOrbitDistance = 11f;

        private float _freeYaw = 25f;
        private float _freePitch = 18f;

        private void Update()
        {
            if (InputManager.Instance != null &&
                (InputManager.Instance.GetDown(GameAction.ChangeCamera) ||
                 InputManager.Instance.GetDown(GameAction.NextCamera)))
            {
                int next = ((int)currentMode + 1) % 7;
                currentMode = (CameraViewMode)next;
            }

            if (currentMode == CameraViewMode.Free && UnityEngine.Input.GetMouseButton(1))
            {
                _freeYaw += UnityEngine.Input.GetAxis("Mouse X") * 3.5f;
                _freePitch = Mathf.Clamp(_freePitch - UnityEngine.Input.GetAxis("Mouse Y") * 2.5f, 5f, 70f);
            }
        }

        private void LateUpdate()
        {
            if (targetTruck == null) return;

            Vector3 desiredPos;
            Quaternion desiredRot;

            switch (currentMode)
            {
                case CameraViewMode.DriverCockpit:
                    transform.position = targetTruck.TransformPoint(cockpitOffset);
                    transform.rotation = targetTruck.rotation;
                    return;

                case CameraViewMode.Dashboard:
                    transform.position = targetTruck.TransformPoint(dashboardOffset);
                    transform.rotation = targetTruck.rotation * Quaternion.Euler(8f, 0f, 0f);
                    return;

                case CameraViewMode.FrontExterior:
                    desiredPos = targetTruck.TransformPoint(frontExteriorOffset);
                    desiredRot = targetTruck.rotation * Quaternion.Euler(4f, 180f, 0f);
                    break;

                case CameraViewMode.RearExterior:
                    desiredPos = targetTruck.TransformPoint(rearExteriorOffset);
                    desiredRot = targetTruck.rotation * Quaternion.Euler(6f, 0f, 0f);
                    break;

                case CameraViewMode.Free:
                    Quaternion orbit = Quaternion.Euler(_freePitch, targetTruck.eulerAngles.y + _freeYaw, 0f);
                    desiredPos = targetTruck.position + Vector3.up * 1.8f + orbit * (Vector3.back * freeOrbitDistance);
                    desiredRot = Quaternion.LookRotation(targetTruck.position + Vector3.up * 1.5f - desiredPos);
                    break;

                case CameraViewMode.Trailer:
                    desiredPos = targetTruck.TransformPoint(trailerOffset);
                    desiredRot = Quaternion.LookRotation(targetTruck.position + Vector3.up * 1.4f - desiredPos);
                    break;

                default: // Follow
                    desiredPos = targetTruck.TransformPoint(followOffset);
                    desiredRot = Quaternion.LookRotation(targetTruck.TransformPoint(new Vector3(0f, 1.8f, 4f)) - desiredPos);
                    break;
            }

            transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * positionLerpSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * rotationLerpSpeed);
        }
    }
}
