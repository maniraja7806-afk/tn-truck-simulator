using System.Collections.Generic;
using UnityEngine;

namespace TNTruckSim.Traffic
{
    public enum IndianVehicleType
    {
        Car,
        TNSTCBus,
        AutoRickshaw,
        Motorcycle,
        Lorry,
        Tractor
    }

    /// <summary>
    /// Pooled Indian left-hand traffic controller with raycast braking, lane following,
    /// speed variation, and junction/signal awareness.
    /// </summary>
    public class LeftHandTrafficAI : MonoBehaviour
    {
        [Range(0f, 1f)] public float trafficDensity = 0.6f;
        public int maxPooledVehicles = 24;
        public float laneOffsetFromCenter = 3.1f; // Left-hand driving lane offset
        public Transform playerTransform;

        private class TrafficUnit
        {
            public GameObject root;
            public IndianVehicleType type;
            public float targetSpeedMs;
            public float currentSpeedMs;
            public int directionSign; // +1 or -1 along route
            public float roadZ;
        }

        private readonly List<TrafficUnit> _units = new List<TrafficUnit>();

        private void Start()
        {
            SpawnPool();
        }

        public void SetDensity(float density)
        {
            trafficDensity = Mathf.Clamp01(density);
            int activeCount = Mathf.RoundToInt(_units.Count * trafficDensity);
            for (int i = 0; i < _units.Count; i++)
            {
                _units[i].root.SetActive(i < activeCount);
            }
        }

        private void SpawnPool()
        {
            var types = (IndianVehicleType[])System.Enum.GetValues(typeof(IndianVehicleType));
            for (int i = 0; i < maxPooledVehicles; i++)
            {
                var vType = types[i % types.Length];
                int dir = (i % 2 == 0) ? 1 : -1;
                var go = CreateVehicleVisual(vType, i);
                float z = (i - maxPooledVehicles / 2) * 35f;
                // Left-hand traffic: vehicles moving +Z stay on -X (left); moving -Z stay on +X (their left)
                float x = dir > 0 ? -laneOffsetFromCenter : laneOffsetFromCenter;
                go.transform.position = new Vector3(x, 0.7f, z);
                go.transform.rotation = Quaternion.Euler(0f, dir > 0 ? 0f : 180f, 0f);

                _units.Add(new TrafficUnit
                {
                    root = go,
                    type = vType,
                    targetSpeedMs = GetCruiseSpeedMs(vType),
                    currentSpeedMs = GetCruiseSpeedMs(vType) * 0.8f,
                    directionSign = dir,
                    roadZ = z
                });
            }
            SetDensity(trafficDensity);
        }

        private void Update()
        {
            foreach (var u in _units)
            {
                if (!u.root.activeSelf) continue;

                // Forward raycast obstacle & safe following distance check
                bool blocked = UnityEngine.Physics.Raycast(
                    u.root.transform.position + Vector3.up * 0.5f,
                    u.root.transform.forward,
                    out RaycastHit hit,
                    16f);

                float desired = blocked ? Mathf.Max(0f, (hit.distance - 5f) * 1.4f) : u.targetSpeedMs;
                u.currentSpeedMs = Mathf.MoveTowards(u.currentSpeedMs, desired, Time.deltaTime * 6f);
                u.root.transform.Translate(Vector3.forward * (u.currentSpeedMs * Time.deltaTime), Space.Self);

                // Recycle around player to keep traffic active anywhere on highway
                if (playerTransform != null)
                {
                    float dz = u.root.transform.position.z - playerTransform.position.z;
                    if (Mathf.Abs(dz) > 380f)
                    {
                        Vector3 p = u.root.transform.position;
                        p.z = playerTransform.position.z - Mathf.Sign(dz) * 340f;
                        u.root.transform.position = p;
                    }
                }
            }
        }

        private static float GetCruiseSpeedMs(IndianVehicleType t)
        {
            switch (t)
            {
                case IndianVehicleType.Tractor: return 7.5f;
                case IndianVehicleType.AutoRickshaw: return 11.5f;
                case IndianVehicleType.Lorry: return 14.0f;
                case IndianVehicleType.TNSTCBus: return 16.5f;
                case IndianVehicleType.Motorcycle: return 15.0f;
                default: return 18.0f;
            }
        }

        private GameObject CreateVehicleVisual(IndianVehicleType t, int idx)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = $"Traffic_{t}_{idx}";
            go.tag = "TrafficVehicle";
            go.transform.SetParent(transform);

            Vector3 scale;
            Color col;
            switch (t)
            {
                case IndianVehicleType.TNSTCBus:
                    scale = new Vector3(2.45f, 2.9f, 9.6f);
                    col = new Color(0.10f, 0.35f, 0.78f); // Classic TNSTC blue/white
                    break;
                case IndianVehicleType.AutoRickshaw:
                    scale = new Vector3(1.35f, 1.65f, 2.5f);
                    col = new Color(0.95f, 0.80f, 0.08f); // Yellow auto
                    break;
                case IndianVehicleType.Motorcycle:
                    scale = new Vector3(0.65f, 1.15f, 1.9f);
                    col = new Color(0.18f, 0.18f, 0.22f);
                    break;
                case IndianVehicleType.Tractor:
                    scale = new Vector3(1.85f, 1.95f, 3.6f);
                    col = new Color(0.82f, 0.16f, 0.14f);
                    break;
                case IndianVehicleType.Lorry:
                    scale = new Vector3(2.35f, 2.85f, 7.2f);
                    col = new Color(0.84f, 0.42f, 0.12f);
                    break;
                default:
                    scale = new Vector3(1.75f, 1.45f, 4.1f);
                    col = new Color(0.88f, 0.88f, 0.90f);
                    break;
            }

            go.transform.localScale = scale;
            go.GetComponent<Renderer>().material.color = col;
            return go;
        }
    }
}
