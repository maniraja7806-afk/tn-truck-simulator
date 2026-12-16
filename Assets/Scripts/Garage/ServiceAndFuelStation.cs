using UnityEngine;
using TNTruckSim.Economy;
using TNTruckSim.Input;
using TNTruckSim.Missions;
using TNTruckSim.Physics;

namespace TNTruckSim.Garage
{
    /// <summary>
    /// Handles player trigger interactions at Petrol Bunks, Service Garages, and Delivery Zones.
    /// </summary>
    public class ServiceAndFuelStation : MonoBehaviour
    {
        public TruckPhysicsController playerTruck;
        public float fuelPricePerLiterInr = 96f;
        public int fullRepairBaseCostInr = 12000;

        public string ActivePrompt { get; private set; } = string.Empty;
        private string _activeZoneTag = string.Empty;
        private string _activeZoneName = string.Empty;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("FuelStation") || other.CompareTag("ServiceGarage") || other.CompareTag("DeliveryZone"))
            {
                _activeZoneTag = other.tag;
                _activeZoneName = other.name;
                UpdatePrompt();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.name == _activeZoneName)
            {
                _activeZoneTag = string.Empty;
                _activeZoneName = string.Empty;
                ActivePrompt = string.Empty;
            }
        }

        private void Update()
        {
            if (string.IsNullOrEmpty(_activeZoneTag) || InputManager.Instance == null) return;
            UpdatePrompt();

            if (InputManager.Instance.GetDown(GameAction.Interact))
            {
                ExecuteInteraction();
            }
        }

        private void UpdatePrompt()
        {
            if (_activeZoneTag == "FuelStation")
                ActivePrompt = "[E] Refuel Diesel Tank (Rs. 96/L)";
            else if (_activeZoneTag == "ServiceGarage")
                ActivePrompt = "[E] Repair Truck & Tyres";
            else if (_activeZoneTag == "DeliveryZone")
                ActivePrompt = "[E] Unload / Complete Cargo Delivery";
        }

        private void ExecuteInteraction()
        {
            if (playerTruck == null || EconomyManager.Instance == null) return;

            if (_activeZoneTag == "FuelStation" && playerTruck.spec != null)
            {
                float needed = playerTruck.spec.fuelTankCapacityLiters - playerTruck.FuelLiters;
                if (needed < 1f) return;
                int cost = Mathf.RoundToInt(needed * fuelPricePerLiterInr);
                if (EconomyManager.Instance.TrySpend(cost))
                {
                    playerTruck.FuelLiters = playerTruck.spec.fuelTankCapacityLiters;
                }
            }
            else if (_activeZoneTag == "ServiceGarage")
            {
                float avgDmg = 1f - ((playerTruck.BodyCondition + playerTruck.EngineCondition + playerTruck.BrakeCondition + playerTruck.TyreCondition) * 0.25f);
                int cost = Mathf.Max(500, Mathf.RoundToInt(avgDmg * fullRepairBaseCostInr));
                if (EconomyManager.Instance.TrySpend(cost))
                {
                    playerTruck.BodyCondition = 1f;
                    playerTruck.EngineCondition = 1f;
                    playerTruck.BrakeCondition = 1f;
                    playerTruck.TyreCondition = 1f;
                }
            }
            else if (_activeZoneTag == "DeliveryZone" && MissionManager.Instance != null)
            {
                MissionManager.Instance.CompleteCurrentMission();
            }
        }
    }
}
