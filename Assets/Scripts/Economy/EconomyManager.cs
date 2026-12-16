using System;
using System.Collections.Generic;
using UnityEngine;

namespace TNTruckSim.Economy
{
    /// <summary>
    /// Offline INR currency, purchase validation (idempotency guard against duplicate buys),
    /// fuel/repair expenses, and career progression statistics.
    /// </summary>
    public class EconomyManager : MonoBehaviour
    {
        public static EconomyManager Instance { get; private set; }

        public int BalanceInr { get; private set; } = 150000;
        public int TotalDeliveries { get; private set; }
        public float TotalDistanceKm { get; private set; }

        private readonly HashSet<string> _ownedTruckIds = new HashSet<string> { "tn_medium_ashok" };
        private readonly HashSet<string> _ownedPartIds = new HashSet<string>();
        private readonly HashSet<string> _ownedGarageCities = new HashSet<string> { "chennai" };

        public event Action<int> OnBalanceChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void LoadState(int balance, int deliveries, float distKm, IEnumerable<string> trucks, IEnumerable<string> parts, IEnumerable<string> garages)
        {
            BalanceInr = Mathf.Max(0, balance);
            TotalDeliveries = Mathf.Max(0, deliveries);
            TotalDistanceKm = Mathf.Max(0f, distKm);
            _ownedTruckIds.Clear();
            foreach (var t in trucks) _ownedTruckIds.Add(t);
            _ownedPartIds.Clear();
            foreach (var p in parts) _ownedPartIds.Add(p);
            _ownedGarageCities.Clear();
            foreach (var g in garages) _ownedGarageCities.Add(g);
            OnBalanceChanged?.Invoke(BalanceInr);
        }

        public IReadOnlyCollection<string> OwnedTrucks => _ownedTruckIds;
        public IReadOnlyCollection<string> OwnedParts => _ownedPartIds;
        public IReadOnlyCollection<string> OwnedGarages => _ownedGarageCities;

        public void AddIncome(int amount, string reason)
        {
            if (amount <= 0) return;
            BalanceInr += amount;
            OnBalanceChanged?.Invoke(BalanceInr);
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0 || BalanceInr < amount) return false;
            BalanceInr -= amount;
            OnBalanceChanged?.Invoke(BalanceInr);
            return true;
        }

        public bool TryPurchaseTruck(string truckId, int price)
        {
            if (_ownedTruckIds.Contains(truckId)) return false; // Prevent duplicate transaction
            if (!TrySpend(price)) return false;
            _ownedTruckIds.Add(truckId);
            return true;
        }

        public bool TryPurchasePart(string partId, int price)
        {
            if (_ownedPartIds.Contains(partId)) return false;
            if (!TrySpend(price)) return false;
            _ownedPartIds.Add(partId);
            return true;
        }

        public bool TryPurchaseGarage(string cityId, int price)
        {
            if (_ownedGarageCities.Contains(cityId)) return false;
            if (!TrySpend(price)) return false;
            _ownedGarageCities.Add(cityId);
            return true;
        }

        public void RecordDelivery(float distanceKm)
        {
            TotalDeliveries++;
            TotalDistanceKm += Mathf.Max(0f, distanceKm);
        }
    }
}
