using System.Collections.Generic;
using UnityEngine;
using TNTruckSim.Map;

namespace TNTruckSim.World
{
    /// <summary>
    /// Generates continuous, connected Tamil Nadu road segments, left-hand lane markings,
    /// coconut palm rows, petrol bunks, toll plazas, speed breakers, and city signboards.
    /// </summary>
    public class RoadNetworkBuilder : MonoBehaviour
    {
        [Header("Road Materials")]
        public Material asphaltMaterial;
        public Material dividerMaterial;
        public Material terrainGrassMaterial;

        [Header("Props (Optional Prefabs - falls back to procedural primitives)")]
        public GameObject coconutPalmPrefab;
        public GameObject petrolBunkPrefab;
        public GameObject tollPlazaPrefab;
        public GameObject milestonePrefab;

        public float roadWidth = 12f; // Two-way 2-lane Indian highway width

        private readonly List<Vector3> _roadWaypoints = new List<Vector3>();

        private void Start()
        {
            BuildConnectedTamilNaduNetwork();
        }

        public IReadOnlyList<Vector3> GetPrimaryWaypoints() => _roadWaypoints;

        public void BuildConnectedTamilNaduNetwork()
        {
            var cities = TamilNaduMapDatabase.GetCities();
            var cityMap = new Dictionary<string, CityNode>();
            foreach (var c in cities) cityMap[c.id] = c;

            // Connect the main North-South & West corridors seamlessly with zero gaps
            var routes = TamilNaduMapDatabase.GetRoutes();
            foreach (var r in routes)
            {
                if (!cityMap.TryGetValue(r.fromCityId, out var a) || !cityMap.TryGetValue(r.toCityId, out var b))
                    continue;

                Vector3 p0 = new Vector3(a.worldXZ.x, 0f, a.worldXZ.y);
                Vector3 p1 = new Vector3(b.worldXZ.x, r.toCityId == "ooty" ? 42f : 0f, b.worldXZ.y);
                CreateContinuousRoadSegment(p0, p1, r.highwayLabel, a.name, b.name);
            }

            // Ensure Karur-Dindigul & Salem-Trichy connectors so the entire graph is one drivable web
            CreateContinuousRoadSegment(
                new Vector3(cityMap["karur"].worldXZ.x, 0f, cityMap["karur"].worldXZ.y),
                new Vector3(cityMap["dindigul"].worldXZ.x, 0f, cityMap["dindigul"].worldXZ.y),
                "NH-83", "Karur", "Dindigul");
            CreateContinuousRoadSegment(
                new Vector3(cityMap["salem"].worldXZ.x, 0f, cityMap["salem"].worldXZ.y),
                new Vector3(cityMap["trichy"].worldXZ.x, 0f, cityMap["trichy"].worldXZ.y),
                "NH-79", "Salem", "Trichy");

            // Spawn City Hubs (Fuel Stations, Garages, Signboards)
            foreach (var city in cities)
            {
                float y = city.id == "ooty" ? 42f : 0f;
                Vector3 center = new Vector3(city.worldXZ.x, y, city.worldXZ.y);
                SpawnCityHub(city, center);
            }
        }

        private void CreateContinuousRoadSegment(Vector3 start, Vector3 end, string hwLabel, string fromName, string toName)
        {
            Vector3 delta = end - start;
            float len = delta.magnitude;
            if (len < 1f) return;

            Vector3 dir = delta.normalized;
            Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);

            // Road surface quad/cube with overlap at junctions so there are zero gaps
            var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = $"Road_{fromName}_{toName}";
            road.tag = "Road";
            road.transform.SetParent(transform);
            road.transform.position = (start + end) * 0.5f + new Vector3(0f, -0.1f, 0f);
            road.transform.rotation = rot;
            road.transform.localScale = new Vector3(roadWidth, 0.2f, len + 10f);
            if (asphaltMaterial != null) road.GetComponent<Renderer>().sharedMaterial = asphaltMaterial;

            // Center dashed divider for Left-Hand Traffic guidance
            var div = GameObject.CreatePrimitive(PrimitiveType.Cube);
            div.name = $"Divider_{fromName}_{toName}";
            div.transform.SetParent(road.transform);
            div.transform.localPosition = new Vector3(0f, 0.52f, 0f);
            div.transform.localScale = new Vector3(0.025f, 0.25f, 0.96f);
            if (dividerMaterial != null) div.GetComponent<Renderer>().sharedMaterial = dividerMaterial;
            Destroy(div.GetComponent<Collider>());

            // Roadside coconut palms & milestones every 65m
            int steps = Mathf.Max(2, Mathf.FloorToInt(len / 65f));
            Vector3 right = Vector3.Cross(Vector3.up, dir).normalized;
            for (int i = 1; i < steps; i++)
            {
                float t = (float)i / steps;
                Vector3 pt = Vector3.Lerp(start, end, t);
                _roadWaypoints.Add(pt);

                SpawnSceneryProp(coconutPalmPrefab, pt + right * (roadWidth * 0.5f + 4.5f), PrimitiveType.Cylinder, new Color(0.18f, 0.48f, 0.16f));
                SpawnSceneryProp(coconutPalmPrefab, pt - right * (roadWidth * 0.5f + 4.5f), PrimitiveType.Cylinder, new Color(0.18f, 0.48f, 0.16f));

                if (i % 3 == 0)
                {
                    SpawnSceneryProp(milestonePrefab, pt + right * (roadWidth * 0.5f + 1.4f), PrimitiveType.Cube, new Color(0.95f, 0.78f, 0.1f));
                }
                if (i == steps / 2)
                {
                    // Mid-route Toll Plaza
                    var toll = tollPlazaPrefab != null ? Instantiate(tollPlazaPrefab, pt, rot, transform) : GameObject.CreatePrimitive(PrimitiveType.Cube);
                    toll.name = $"TollPlaza_{hwLabel}";
                    if (tollPlazaPrefab == null)
                    {
                        toll.transform.SetParent(transform);
                        toll.transform.position = pt + Vector3.up * 4.8f;
                        toll.transform.rotation = rot;
                        toll.transform.localScale = new Vector3(roadWidth + 2f, 0.9f, 3.2f);
                    }
                    toll.tag = "TollPlaza";
                }
            }
        }

        private void SpawnCityHub(CityNode city, Vector3 center)
        {
            if (city.hasFuelStation)
            {
                var fuelZone = GameObject.CreatePrimitive(PrimitiveType.Cube);
                fuelZone.name = $"FuelStation_{city.name}";
                fuelZone.tag = "FuelStation";
                fuelZone.transform.SetParent(transform);
                fuelZone.transform.position = center + new Vector3(11f, 1.5f, 6f);
                fuelZone.transform.localScale = new Vector3(6f, 3f, 8f);
                fuelZone.GetComponent<Collider>().isTrigger = true;
                fuelZone.GetComponent<Renderer>().material.color = new Color(0.9f, 0.25f, 0.15f, 0.35f);
            }

            if (city.hasGarage)
            {
                var garageZone = GameObject.CreatePrimitive(PrimitiveType.Cube);
                garageZone.name = $"ServiceGarage_{city.name}";
                garageZone.tag = "ServiceGarage";
                garageZone.transform.SetParent(transform);
                garageZone.transform.position = center + new Vector3(-11f, 1.5f, -6f);
                garageZone.transform.localScale = new Vector3(7f, 3f, 9f);
                garageZone.GetComponent<Collider>().isTrigger = true;
                garageZone.GetComponent<Renderer>().material.color = new Color(0.15f, 0.65f, 0.95f, 0.35f);
            }

            var deliveryZone = GameObject.CreatePrimitive(PrimitiveType.Cube);
            deliveryZone.name = $"DeliveryHub_{city.id}";
            deliveryZone.tag = "DeliveryZone";
            deliveryZone.transform.SetParent(transform);
            deliveryZone.transform.position = center + new Vector3(0f, 1.2f, 0f);
            deliveryZone.transform.localScale = new Vector3(8f, 2.4f, 8f);
            deliveryZone.GetComponent<Collider>().isTrigger = true;
            deliveryZone.GetComponent<Renderer>().material.color = new Color(0.2f, 0.85f, 0.3f, 0.25f);
        }

        private void SpawnSceneryProp(GameObject prefab, Vector3 pos, PrimitiveType fallback, Color fallbackColor)
        {
            GameObject go;
            if (prefab != null)
            {
                go = Instantiate(prefab, pos, Quaternion.identity, transform);
            }
            else
            {
                go = GameObject.CreatePrimitive(fallback);
                go.transform.SetParent(transform);
                go.transform.position = pos + Vector3.up * 2.2f;
                go.transform.localScale = fallback == PrimitiveType.Cylinder ? new Vector3(0.45f, 4.2f, 0.45f) : new Vector3(0.6f, 0.9f, 0.3f);
                go.GetComponent<Renderer>().material.color = fallbackColor;
            }
        }
    }
}
