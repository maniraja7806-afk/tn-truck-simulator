using System;
using System.Collections.Generic;
using UnityEngine;
using TNTruckSim.Cargo;
using TNTruckSim.Economy;
using TNTruckSim.Map;
using TNTruckSim.Physics;

namespace TNTruckSim.Missions
{
    [Serializable]
    public class ActiveMission
    {
        public string missionId;
        public string cargoName;
        public CargoCategory cargoCategory;
        public string fromCityId;
        public string toCityId;
        public float distanceKm;
        public float cargoWeightKg;
        public int baseRewardInr;
        public float timeLimitSeconds;
        public float elapsedSeconds;
        public bool isLoaded;
        public bool isCompleted;
        public string instructions;
    }

    /// <summary>
    /// Manages cargo loading, delivery verification, damage/time scoring, and mission progression.
    /// </summary>
    public class MissionManager : MonoBehaviour
    {
        public static MissionManager Instance { get; private set; }

        public TruckPhysicsController playerTruck;
        public Transform cargoBedAttachPoint;
        public ActiveMission CurrentMission { get; private set; }

        private GameObject _visualCargoMesh;

        public event Action<ActiveMission> OnMissionStarted;
        public event Action<ActiveMission, int> OnMissionCompleted;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Update()
        {
            if (CurrentMission != null && CurrentMission.isLoaded && !CurrentMission.isCompleted)
            {
                CurrentMission.elapsedSeconds += Time.deltaTime;
            }
        }

        public List<ActiveMission> GenerateAvailableJobs()
        {
            var routes = TamilNaduMapDatabase.GetRoutes();
            var jobs = new List<ActiveMission>();
            var cargoTemplates = new (string name, CargoCategory cat, float kg, int pay)[]
            {
                ("Thanjavur Ponni Rice Bags", CargoCategory.RiceBags, 7200f, 16500),
                ("Erode Turmeric & Agri Produce", CargoCategory.AgriculturalProducts, 5400f, 14200),
                ("Ooty Fresh Hill Vegetables", CargoCategory.Vegetables, 3800f, 19500),
                ("Salem Steel Coils & Rods", CargoCategory.SteelMaterials, 11500f, 28000),
                ("Ariyalur Cement Bags", CargoCategory.CementBags, 10200f, 22400),
                ("Coimbatore Industrial Pumps", CargoCategory.IndustrialMachinery, 8600f, 26000),
                ("Madurai Banana & Fruit Crates", CargoCategory.Fruits, 4200f, 13800),
                ("Tiruppur Packaged Textiles", CargoCategory.PackagedGoods, 4900f, 17400)
            };

            for (int i = 0; i < routes.Count; i++)
            {
                var r = routes[i];
                var c = cargoTemplates[i % cargoTemplates.Length];
                jobs.Add(new ActiveMission
                {
                    missionId = $"job_{r.routeId}_{i}",
                    cargoName = c.name,
                    cargoCategory = c.cat,
                    fromCityId = r.fromCityId,
                    toCityId = r.toCityId,
                    distanceKm = r.realDistanceKm,
                    cargoWeightKg = c.kg,
                    baseRewardInr = c.pay + Mathf.RoundToInt(r.realDistanceKm * 65f),
                    timeLimitSeconds = r.estimatedMinutes * 90f,
                    instructions = $"Load {c.name} at {r.fromCityId.ToUpper()} hub and deliver safely to {r.toCityId.ToUpper()}."
                });
            }
            return jobs;
        }

        public void StartMission(ActiveMission mission)
        {
            CurrentMission = mission;
            CurrentMission.isLoaded = true;
            CurrentMission.isCompleted = false;
            CurrentMission.elapsedSeconds = 0f;

            if (playerTruck != null)
            {
                playerTruck.SetCargoMass(mission.cargoWeightKg);
            }
            AttachVisualCargo(mission);
            OnMissionStarted?.Invoke(mission);
        }

        public int CompleteCurrentMission()
        {
            if (CurrentMission == null || CurrentMission.isCompleted) return 0;

            CurrentMission.isCompleted = true;
            float integrity = playerTruck != null ? Mathf.Clamp01(playerTruck.BodyCondition) : 1f;
            float timeBonus = CurrentMission.elapsedSeconds <= CurrentMission.timeLimitSeconds ? 1.15f : 0.9f;
            int payout = Mathf.RoundToInt(CurrentMission.baseRewardInr * integrity * timeBonus);

            if (playerTruck != null) playerTruck.SetCargoMass(0f);
            if (_visualCargoMesh != null) Destroy(_visualCargoMesh);

            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddIncome(payout, $"Delivery: {CurrentMission.cargoName}");
                EconomyManager.Instance.RecordDelivery(CurrentMission.distanceKm);
            }

            OnMissionCompleted?.Invoke(CurrentMission, payout);
            return payout;
        }

        private void AttachVisualCargo(ActiveMission mission)
        {
            if (_visualCargoMesh != null) Destroy(_visualCargoMesh);
            if (cargoBedAttachPoint == null) return;

            _visualCargoMesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _visualCargoMesh.name = $"LoadedCargo_{mission.cargoCategory}";
            _visualCargoMesh.transform.SetParent(cargoBedAttachPoint);
            _visualCargoMesh.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            _visualCargoMesh.transform.localRotation = Quaternion.identity;
            _visualCargoMesh.transform.localScale = new Vector3(1.9f, 0.95f, 3.6f);
            Destroy(_visualCargoMesh.GetComponent<Collider>());
            _visualCargoMesh.GetComponent<Renderer>().material.color = new Color(0.78f, 0.52f, 0.22f);
        }
    }
}
