using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using TNTruckSim.Customization;
using TNTruckSim.Economy;

namespace TNTruckSim.SaveSystem
{
    [Serializable]
    public class SaveGameData
    {
        public string profileName = "TN Driver";
        public string activeTruckId = "tn_medium_ashok";
        public string activeRouteId = "chennai_salem";
        public string currentCityId = "chennai";
        public int balanceInr = 150000;
        public int totalDeliveries = 0;
        public float totalDistanceKm = 0f;
        public float fuelLiters = 260f;
        public float worldTimeHours = 9.5f;
        public int weatherMode = 0;
        public int qualityTier = 2;
        public List<string> ownedTruckIds = new List<string> { "tn_medium_ashok" };
        public List<string> ownedPartIds = new List<string>();
        public List<string> ownedGarageCities = new List<string> { "chennai" };
        public List<string> completedMissionIds = new List<string>();
        public TruckCustomizationProfile customization = new TruckCustomizationProfile();
        public long savedTimestampUtc;
    }

    /// <summary>
    /// Local JSON multi-slot save manager with automatic .bak backup and corruption fallback.
    /// </summary>
    public class SaveGameManager : MonoBehaviour
    {
        public static SaveGameManager Instance { get; private set; }

        public float autosaveIntervalSeconds = 120f;
        private float _autosaveTimer;
        public SaveGameData CurrentData { get; private set; } = new SaveGameData();

        private string SaveRoot => Path.Combine(Application.persistentDataPath, "Saves");

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Directory.CreateDirectory(SaveRoot);
        }

        private void Update()
        {
            _autosaveTimer += Time.unscaledDeltaTime;
            if (_autosaveTimer >= autosaveIntervalSeconds)
            {
                _autosaveTimer = 0f;
                SaveSlot("autosave");
            }
        }

        public string GetSlotPath(string slotName) => Path.Combine(SaveRoot, $"{slotName}.json");

        public bool SaveSlot(string slotName)
        {
            try
            {
                SyncFromLiveManagers();
                CurrentData.savedTimestampUtc = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                string path = GetSlotPath(slotName);
                string bakPath = path + ".bak";
                if (File.Exists(path)) File.Copy(path, bakPath, true);
                string json = JsonUtility.ToJson(CurrentData, true);
                File.WriteAllText(path, json);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Save failed for slot {slotName}: {ex.Message}");
                return false;
            }
        }

        public bool LoadSlot(string slotName)
        {
            string path = GetSlotPath(slotName);
            string bakPath = path + ".bak";
            if (TryReadJson(path, out var data) || TryReadJson(bakPath, out data))
            {
                CurrentData = data;
                PushToLiveManagers();
                return true;
            }
            return false;
        }

        private static bool TryReadJson(string path, out SaveGameData data)
        {
            data = null;
            if (!File.Exists(path)) return false;
            try
            {
                string raw = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(raw)) return false;
                data = JsonUtility.FromJson<SaveGameData>(raw);
                return data != null;
            }
            catch
            {
                return false;
            }
        }

        private void SyncFromLiveManagers()
        {
            if (EconomyManager.Instance != null)
            {
                CurrentData.balanceInr = EconomyManager.Instance.BalanceInr;
                CurrentData.totalDeliveries = EconomyManager.Instance.TotalDeliveries;
                CurrentData.totalDistanceKm = EconomyManager.Instance.TotalDistanceKm;
                CurrentData.ownedTruckIds = new List<string>(EconomyManager.Instance.OwnedTrucks);
                CurrentData.ownedPartIds = new List<string>(EconomyManager.Instance.OwnedParts);
                CurrentData.ownedGarageCities = new List<string>(EconomyManager.Instance.OwnedGarages);
            }
        }

        private void PushToLiveManagers()
        {
            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.LoadState(
                    CurrentData.balanceInr,
                    CurrentData.totalDeliveries,
                    CurrentData.totalDistanceKm,
                    CurrentData.ownedTruckIds,
                    CurrentData.ownedPartIds,
                    CurrentData.ownedGarageCities);
            }
        }
    }
}
