using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace TNTruckPreview
{
    public class CityInfo
    {
        public string Id;
        public string Name;
        public string TamilName;
        public string Highway;
        public float X;
        public float Z;
        public float Elevation;
        public bool HasGarage;
        public bool HasFuel;
        public string Landmark;
    }

    public class RouteInfo
    {
        public string Id;
        public string FromId;
        public string ToId;
        public float RealKm;
        public int EstMinutes;
        public string Profile;
        public string Highway;
    }

    public class TruckInfo
    {
        public string Id;
        public string Name;
        public string Category;
        public int PriceInr;
        public float EmptyKg;
        public float MaxCargoKg;
        public int Axles;
        public float MaxTorque;
        public float MaxSpeedKmh;
        public float TankLiters;
    }

    public class JobInfo
    {
        public string Id;
        public string CargoName;
        public string Category;
        public string FromId;
        public string ToId;
        public float WeightKg;
        public float DistanceKm;
        public int RewardInr;
        public float TimeLimitSec;
        public string Instructions;
    }

    public class CustomProfile
    {
        public float CabR = 0.86f, CabG = 0.22f, CabB = 0.12f;
        public float StripeR = 0.98f, StripeG = 0.78f, StripeB = 0.10f;
        public int BumperVariant = 0;
        public int RoofLightVariant = 1;
        public int RimVariant = 0;
        public string CabinBoard = "TN EXPRESS LOGISTICS";
        public int EngineLevel = 0;
        public int BrakeLevel = 0;
        public int TyreLevel = 0;
    }

    public class SaveState
    {
        public string ProfileName = "TN Driver";
        public int BalanceInr = 150000;
        public int Deliveries = 0;
        public float TotalKm = 0f;
        public string ActiveTruckId = "tn_medium_ashok";
        public string CurrentCityId = "chennai";
        public float TruckX = 2400f, TruckY = 0f, TruckZ = 2580f, TruckYaw = 180f;
        public float FuelLiters = 260f;
        public float BodyCondition = 1f;
        public float EngineCondition = 1f;
        public float TyreCondition = 1f;
        public float BrakeCondition = 1f;
        public int QualityTier = 2;
        public float TrafficDensity = 0.6f;
        public int WeatherPreset = 0;
        public float TimeOfDayHours = 9.5f;
        public bool ManualTransmission = false;
        public float MusicVolume = 0.65f;
        public List<string> OwnedTrucks = new List<string> { "tn_medium_ashok" };
        public List<string> OwnedGarages = new List<string> { "chennai" };
        public List<string> MusicPlaylist = new List<string>();
        public CustomProfile Customization = new CustomProfile();
    }

    public static class TNDatabase
    {
        public static List<CityInfo> Cities()
        {
            return new List<CityInfo>
            {
                new CityInfo { Id="chennai", Name="Chennai", TamilName="Chennai", Highway="NH-48", X=2400, Z=2600, Elevation=0, HasGarage=true, HasFuel=true, Landmark="Koyambedu Transport Hub" },
                new CityInfo { Id="salem", Name="Salem", TamilName="Salem", Highway="NH-44", X=900, Z=1500, Elevation=0, HasGarage=true, HasFuel=true, Landmark="Five Roads Junction" },
                new CityInfo { Id="erode", Name="Erode", TamilName="Erode", Highway="NH-544", X=380, Z=1150, Elevation=0, HasGarage=false, HasFuel=true, Landmark="Turmeric Market & Cauvery" },
                new CityInfo { Id="tiruppur", Name="Tiruppur", TamilName="Tiruppur", Highway="NH-544", X=100, Z=900, Elevation=0, HasGarage=false, HasFuel=true, Landmark="Knitwear Export Hub" },
                new CityInfo { Id="coimbatore", Name="Coimbatore", TamilName="Coimbatore", Highway="NH-544", X=-350, Z=820, Elevation=0, HasGarage=true, HasFuel=true, Landmark="Avinashi L&T Bypass" },
                new CityInfo { Id="ooty", Name="Ooty", TamilName="Ooty", Highway="NH-181", X=-580, Z=1280, Elevation=28, HasGarage=false, HasFuel=true, Landmark="Nilgiri Ghat Bends" },
                new CityInfo { Id="karur", Name="Karur", TamilName="Karur", Highway="NH-44", X=680, Z=700, Elevation=0, HasGarage=false, HasFuel=true, Landmark="Amaravathi Bridge" },
                new CityInfo { Id="trichy", Name="Tiruchirappalli", TamilName="Trichy", Highway="NH-83", X=1280, Z=650, Elevation=0, HasGarage=true, HasFuel=true, Landmark="Cauvery Central Hub" },
                new CityInfo { Id="thanjavur", Name="Thanjavur", TamilName="Thanjavur", Highway="NH-83", X=1820, Z=580, Elevation=0, HasGarage=false, HasFuel=true, Landmark="Delta Paddy Plains" },
                new CityInfo { Id="dindigul", Name="Dindigul", TamilName="Dindigul", Highway="NH-44", X=560, Z=120, Elevation=0, HasGarage=false, HasFuel=true, Landmark="Rock Fort Bypass" },
                new CityInfo { Id="madurai", Name="Madurai", TamilName="Madurai", Highway="NH-44", X=680, Z=-450, Elevation=0, HasGarage=true, HasFuel=true, Landmark="Mattuthavani Ring Road" },
                new CityInfo { Id="tirunelveli", Name="Tirunelveli", TamilName="Tirunelveli", Highway="NH-44", X=360, Z=-1350, Elevation=0, HasGarage=false, HasFuel=true, Landmark="Windmill Corridor" },
                new CityInfo { Id="kanyakumari", Name="Kanyakumari", TamilName="Kanyakumari", Highway="NH-44", X=220, Z=-2050, Elevation=0, HasGarage=true, HasFuel=true, Landmark="Southern Coastal Terminal" }
            };
        }

        public static List<RouteInfo> Routes()
        {
            return new List<RouteInfo>
            {
                new RouteInfo { Id="chennai_salem", FromId="chennai", ToId="salem", RealKm=340, EstMinutes=8, Profile="Four-lane NH & Plains", Highway="NH-48" },
                new RouteInfo { Id="salem_coimbatore", FromId="salem", ToId="coimbatore", RealKm=165, EstMinutes=6, Profile="Industrial Highway & Toll", Highway="NH-544" },
                new RouteInfo { Id="coimbatore_tiruppur", FromId="coimbatore", ToId="tiruppur", RealKm=52, EstMinutes=3, Profile="Textile Corridor", Highway="NH-544" },
                new RouteInfo { Id="coimbatore_ooty", FromId="coimbatore", ToId="ooty", RealKm=86, EstMinutes=5, Profile="Nilgiri Ghat Climb", Highway="NH-181" },
                new RouteInfo { Id="salem_erode", FromId="salem", ToId="erode", RealKm=66, EstMinutes=4, Profile="Cauvery Coconut Groves", Highway="NH-544" },
                new RouteInfo { Id="erode_karur", FromId="erode", ToId="karur", RealKm=64, EstMinutes=4, Profile="State Highway & Villages", Highway="SH-83A" },
                new RouteInfo { Id="trichy_thanjavur", FromId="trichy", ToId="thanjavur", RealKm=58, EstMinutes=4, Profile="Delta Paddy Fields", Highway="NH-83" },
                new RouteInfo { Id="madurai_dindigul", FromId="madurai", ToId="dindigul", RealKm=65, EstMinutes=4, Profile="NH-44 Toll Corridor", Highway="NH-44" },
                new RouteInfo { Id="madurai_tirunelveli", FromId="madurai", ToId="tirunelveli", RealKm=160, EstMinutes=6, Profile="Windmill Plains", Highway="NH-44" },
                new RouteInfo { Id="tirunelveli_kanyakumari", FromId="tirunelveli", ToId="kanyakumari", RealKm=85, EstMinutes=5, Profile="Muppandal & Coast", Highway="NH-44" },
                new RouteInfo { Id="karur_dindigul", FromId="karur", ToId="dindigul", RealKm=74, EstMinutes=4, Profile="Central Connector", Highway="NH-83" },
                new RouteInfo { Id="salem_trichy", FromId="salem", ToId="trichy", RealKm=140, EstMinutes=5, Profile="Namakkal Poultry & Lorry Hub", Highway="NH-44" }
            };
        }

        public static List<TruckInfo> Trucks()
        {
            return new List<TruckInfo>
            {
                new TruckInfo { Id="tn_medium_ashok", Name="TN 1616 Goods Lorry", Category="Medium Goods Truck", PriceInr=0, EmptyKg=6800, MaxCargoKg=10500, Axles=2, MaxTorque=1.0f, MaxSpeedKmh=92, TankLiters=260 },
                new TruckInfo { Id="tn_heavy_taurus", Name="TN 2518 Heavy Cargo", Category="Heavy Cargo Truck", PriceInr=320000, EmptyKg=8400, MaxCargoKg=16500, Axles=3, MaxTorque=1.22f, MaxSpeedKmh=96, TankLiters=320 },
                new TruckInfo { Id="tn_multiaxle_3718", Name="TN 3718 Multi-Axle", Category="Multi-Axle Lorry", PriceInr=650000, EmptyKg=10800, MaxCargoKg=25000, Axles=4, MaxTorque=1.42f, MaxSpeedKmh=98, TankLiters=400 },
                new TruckInfo { Id="tn_container_40ft", Name="Chennai Port Container", Category="Container Truck", PriceInr=820000, EmptyKg=11500, MaxCargoKg=28000, Axles=4, MaxTorque=1.48f, MaxSpeedKmh=94, TankLiters=420 },
                new TruckInfo { Id="tn_flatbed_steel", Name="Salem Steel Flatbed", Category="Flatbed Truck", PriceInr=510000, EmptyKg=9200, MaxCargoKg=22000, Axles=3, MaxTorque=1.30f, MaxSpeedKmh=95, TankLiters=350 },
                new TruckInfo { Id="tn_tipper_quarry", Name="Karur Quarry Tipper", Category="Tipper Truck", PriceInr=460000, EmptyKg=9500, MaxCargoKg=18000, Axles=3, MaxTorque=1.28f, MaxSpeedKmh=86, TankLiters=290 },
                new TruckInfo { Id="tn_tanker_fuel", Name="Cauvery Tanker Lorry", Category="Tanker Truck", PriceInr=590000, EmptyKg=9800, MaxCargoKg=20000, Axles=3, MaxTorque=1.32f, MaxSpeedKmh=90, TankLiters=380 },
                new TruckInfo { Id="tn_longhaul_express", Name="Kanyakumari Express", Category="Long-Distance Lorry", PriceInr=950000, EmptyKg=10500, MaxCargoKg=24000, Axles=4, MaxTorque=1.55f, MaxSpeedKmh=104, TankLiters=480 }
            };
        }

        public static List<JobInfo> Jobs()
        {
            var list = new List<JobInfo>();
            var routes = Routes();
            string[] names = {
                "Thanjavur Ponni Rice Bags", "Erode Turmeric & Agri Produce", "Tiruppur Knitwear Packaged Boxes",
                "Ooty Fresh Hill Vegetables", "Salem Steel Rods & Coils", "Karur Construction Aggregate",
                "Cauvery Delta Timber Logs", "Madurai Fresh Banana & Fruits", "Ariyalur Cement Bags", "Coimbatore Industrial Pumps"
            };
            string[] cats = {
                "Rice Bags", "Agricultural Products", "Packaged Goods", "Vegetables", "Steel Materials",
                "Construction Materials", "Timber", "Fruits", "Cement Bags", "Industrial Machinery"
            };
            float[] weights = { 7200, 5400, 4900, 3800, 11500, 10200, 9400, 4200, 10500, 8600 };
            int[] basePays = { 18500, 15200, 14800, 21000, 29500, 22400, 24000, 16500, 25800, 27500 };

            for (int i = 0; i < 10; i++)
            {
                var r = routes[i];
                list.Add(new JobInfo
                {
                    Id = "job_" + r.Id,
                    CargoName = names[i],
                    Category = cats[i],
                    FromId = r.FromId,
                    ToId = r.ToId,
                    WeightKg = weights[i],
                    DistanceKm = r.RealKm,
                    RewardInr = basePays[i] + (int)(r.RealKm * 75),
                    TimeLimitSec = r.EstMinutes * 75f,
                    Instructions = string.Format("Deliver {0} ({1:0.0} T) from {2} to {3}", names[i], weights[i] / 1000f, r.FromId.ToUpper(), r.ToId.ToUpper())
                });
            }
            return list;
        }
    }

    public static class SaveStorage
    {
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = 4 * 1024 * 1024 };
        public static string CustomSaveDir;

        public static string SaveDir
        {
            get
            {
                if (!string.IsNullOrEmpty(CustomSaveDir)) return CustomSaveDir;
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                if (baseDir.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows), StringComparison.OrdinalIgnoreCase))
                {
                    return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TNTruckSimulator", "Saves");
                }
                return Path.Combine(baseDir, "Saves");
            }
        }

        public static bool Save(string slot, SaveState state)
        {
            try
            {
                Directory.CreateDirectory(SaveDir);
                string path = Path.Combine(SaveDir, slot + ".json");
                string bak = path + ".bak";
                if (File.Exists(path)) File.Copy(path, bak, true);
                File.WriteAllText(path, Json.Serialize(state));
                return true;
            }
            catch { return false; }
        }

        public static SaveState Load(string slot)
        {
            string path = Path.Combine(SaveDir, slot + ".json");
            string bak = path + ".bak";
            foreach (string p in new[] { path, bak })
            {
                try
                {
                    if (File.Exists(p))
                    {
                        var st = Json.Deserialize<SaveState>(File.ReadAllText(p));
                        if (st != null) return st;
                    }
                }
                catch { }
            }
            return null;
        }
    }
}
