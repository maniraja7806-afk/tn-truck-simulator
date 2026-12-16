#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TNTruckSim.Cargo;
using TNTruckSim.Core;
using TNTruckSim.Customization;
using TNTruckSim.Economy;
using TNTruckSim.Garage;
using TNTruckSim.Input;
using TNTruckSim.Missions;
using TNTruckSim.Music;
using TNTruckSim.Optimization;
using TNTruckSim.Physics;
using TNTruckSim.SaveSystem;
using TNTruckSim.Traffic;
using TNTruckSim.UI;
using TNTruckSim.Vehicles;
using TNTruckSim.Weather;
using TNTruckSim.World;

namespace TNTruckSim.Editor
{
    /// <summary>
    /// Editor menu automation to generate all 8 Indian truck ScriptableObjects, Cargo assets,
    /// and the 5 playable Unity scenes (Boot, MainMenu, Garage, TamilNaduWorld, MissionLocations).
    /// </summary>
    public static class TNProjectGenerator
    {
        [MenuItem("TN Truck Sim/Generate All Assets & Scenes")]
        public static void GenerateAll()
        {
            GenerateTruckSpecs();
            GenerateCargoAssets();
            GenerateScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[TN Truck Sim] Generated all Truck Specs, Cargo SOs, and 5 Scenes.");
        }

        private static void GenerateTruckSpecs()
        {
            Directory.CreateDirectory("Assets/ScriptableObjects/Trucks");
            CreateTruckSpec("tn_medium_ashok", "TN 1616 Goods Lorry", TruckCategory.MediumGoods, 450000, true, 6800f, 10500f, 2, 1850f);
            CreateTruckSpec("tn_heavy_taurus", "TN 2518 Heavy Cargo", TruckCategory.HeavyCargo, 780000, false, 8400f, 16500f, 3, 2400f);
            CreateTruckSpec("tn_multiaxle_3718", "TN 3718 Multi-Axle Lorry", TruckCategory.MultiAxleLorry, 1250000, false, 10800f, 25000f, 4, 2950f);
            CreateTruckSpec("tn_container_40ft", "Chennai Port Container", TruckCategory.ContainerTruck, 1450000, false, 11500f, 28000f, 4, 3100f);
            CreateTruckSpec("tn_flatbed_steel", "Salem Steel Flatbed", TruckCategory.FlatbedTruck, 980000, false, 9200f, 22000f, 3, 2650f);
            CreateTruckSpec("tn_tipper_quarry", "Karur Tipper Lorry", TruckCategory.TipperTruck, 890000, false, 9500f, 18000f, 3, 2550f);
            CreateTruckSpec("tn_tanker_fuel", "Cauvery Tanker Lorry", TruckCategory.TankerTruck, 1120000, false, 9800f, 20000f, 3, 2600f);
            CreateTruckSpec("tn_longhaul_express", "Kanyakumari Express Lorry", TruckCategory.LongDistanceLorry, 1580000, false, 10500f, 24000f, 4, 3200f);
        }

        private static void CreateTruckSpec(string id, string display, TruckCategory cat, int price, bool unlocked, float emptyKg, float capKg, int axles, float torque)
        {
            string path = $"Assets/ScriptableObjects/Trucks/{id}.asset";
            var so = AssetDatabase.LoadAssetAtPath<TruckSpecSO>(path);
            if (so == null)
            {
                so = ScriptableObject.CreateInstance<TruckSpecSO>();
                AssetDatabase.CreateAsset(so, path);
            }
            so.truckId = id;
            so.displayName = display;
            so.category = cat;
            so.purchasePrice = price;
            so.unlockedByDefault = unlocked;
            so.emptyMassKg = emptyKg;
            so.maxCargoCapacityKg = capKg;
            so.axleCount = axles;
            so.maxEngineTorqueNm = torque;
            EditorUtility.SetDirty(so);
        }

        private static void GenerateCargoAssets()
        {
            Directory.CreateDirectory("Assets/ScriptableObjects/Cargo");
            CreateCargo("rice_ponni", "Thanjavur Ponni Rice Bags", CargoCategory.RiceBags, 7200f, 16500);
            CreateCargo("agri_turmeric", "Erode Turmeric Produce", CargoCategory.AgriculturalProducts, 5400f, 14200);
            CreateCargo("ooty_veg", "Ooty Hill Vegetables", CargoCategory.Vegetables, 3800f, 19500);
            CreateCargo("salem_steel", "Salem Steel Coils", CargoCategory.SteelMaterials, 11500f, 28000);
            CreateCargo("cement_bags", "Ariyalur Cement Bags", CargoCategory.CementBags, 10200f, 22400);
        }

        private static void CreateCargo(string id, string title, CargoCategory cat, float kg, int pay)
        {
            string path = $"Assets/ScriptableObjects/Cargo/{id}.asset";
            var so = AssetDatabase.LoadAssetAtPath<CargoDefinitionSO>(path);
            if (so == null)
            {
                so = ScriptableObject.CreateInstance<CargoDefinitionSO>();
                AssetDatabase.CreateAsset(so, path);
            }
            so.cargoId = id;
            so.displayName = title;
            so.category = cat;
            so.weightKg = kg;
            so.basePayInr = pay;
            EditorUtility.SetDirty(so);
        }

        private static void GenerateScenes()
        {
            Directory.CreateDirectory("Assets/Scenes");
            CreateBootScene("Assets/Scenes/Boot.unity");
            CreateSimpleScene("Assets/Scenes/MainMenu.unity", "MainMenuRoot");
            CreateSimpleScene("Assets/Scenes/Garage.unity", "GarageRoot");
            CreateWorldScene("Assets/Scenes/TamilNaduWorld.unity");
            CreateSimpleScene("Assets/Scenes/MissionLocations.unity", "MissionLocationsRoot");
        }

        private static void CreateBootScene(string path)
        {
            Scene s = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var mgr = new GameObject("PersistentManagers");
            mgr.AddComponent<GameManager>();
            mgr.AddComponent<InputManager>();
            mgr.AddComponent<EconomyManager>();
            mgr.AddComponent<SaveGameManager>();
            mgr.AddComponent<LocalMusicPlayer>();
            EditorSceneManager.SaveScene(s, path);
        }

        private static void CreateSimpleScene(string path, string rootName)
        {
            Scene s = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject(rootName);
            EditorSceneManager.SaveScene(s, path);
        }

        private static void CreateWorldScene(string path)
        {
            Scene s = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var world = new GameObject("TamilNaduWorld");
            world.AddComponent<RoadNetworkBuilder>();

            var weather = new GameObject("WeatherAndSky").AddComponent<DayNightWeatherController>();
            weather.sunLight = Object.FindFirstObjectByType<Light>();

            var traffic = new GameObject("LeftHandTraffic").AddComponent<LeftHandTrafficAI>();
            var missionMgr = new GameObject("MissionManager").AddComponent<MissionManager>();
            var quality = new GameObject("OptimizationManager").AddComponent<LODAndQualityManager>();
            quality.trafficAI = traffic;

            // Create playable player truck
            var truckGo = new GameObject("PlayerTruck");
            truckGo.tag = "Truck";
            truckGo.transform.position = new Vector3(2400f, 1.2f, 2580f); // Starts at Chennai Koyambedu Hub
            var rb = truckGo.AddComponent<Rigidbody>();
            rb.mass = 6800f;
            var bodyCol = truckGo.AddComponent<BoxCollider>();
            bodyCol.center = new Vector3(0f, 1.5f, 0f);
            bodyCol.size = new Vector3(2.3f, 2.2f, 6.8f);

            var physics = truckGo.AddComponent<TruckPhysicsController>();
            physics.spec = AssetDatabase.LoadAssetAtPath<TruckSpecSO>("Assets/ScriptableObjects/Trucks/tn_medium_ashok.asset");
            var customizer = truckGo.AddComponent<TruckCustomizationManager>();
            customizer.physicsTarget = physics;
            var station = truckGo.AddComponent<ServiceAndFuelStation>();
            station.playerTruck = physics;

            traffic.playerTransform = truckGo.transform;
            weather.playerTruck = physics;
            missionMgr.playerTruck = physics;

            var cam = Camera.main;
            if (cam != null)
            {
                var rig = cam.gameObject.AddComponent<TruckCameraRig>();
                rig.targetTruck = truckGo.transform;
            }

            var hud = new GameObject("DrivingHUD").AddComponent<DrivingHUDController>();
            hud.truck = physics;
            hud.stationInteractor = station;

            EditorSceneManager.SaveScene(s, path);
        }
    }
}
#endif
