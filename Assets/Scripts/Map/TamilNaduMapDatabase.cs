using System;
using System.Collections.Generic;
using UnityEngine;

namespace TNTruckSim.Map
{
    [Serializable]
    public class CityNode
    {
        public string id;
        public string name;
        public string tamilName;
        public string highwayCode;
        public Vector2 worldXZ; // Scaled 1 unit = 1m in Unity world (compact playable Tamil Nadu scale)
        public bool hasGarage;
        public bool hasFuelStation;
        public string landmarkDescription;
    }

    [Serializable]
    public class RouteDefinition
    {
        public string routeId;
        public string fromCityId;
        public string toCityId;
        public float realDistanceKm;
        public float scaledWorldMeters;
        public int estimatedMinutes;
        public string terrainProfile;
        public bool unlockedByDefault;
        public string highwayLabel;
    }

    /// <summary>
    /// Offline Tamil Nadu map graph with all 13 major cities and 10 inter-city highway routes.
    /// </summary>
    public static class TamilNaduMapDatabase
    {
        public static List<CityNode> GetCities() => new List<CityNode>
        {
            new CityNode { id="chennai", name="Chennai", tamilName="சென்னை", highwayCode="NH-48", worldXZ=new Vector2(2400f, 2600f), hasGarage=true, hasFuelStation=true, landmarkDescription="Koyambedu Transport Hub & Outer Ring" },
            new CityNode { id="salem", name="Salem", tamilName="சேலம்", highwayCode="NH-44", worldXZ=new Vector2(900f, 1500f), hasGarage=true, hasFuelStation=true, landmarkDescription="Steel City & Five Roads Junction" },
            new CityNode { id="erode", name="Erode", tamilName="ஈரோடு", highwayCode="NH-544", worldXZ=new Vector2(380f, 1150f), hasGarage=false, hasFuelStation=true, landmarkDescription="Turmeric Market & Cauvery Bridge" },
            new CityNode { id="tiruppur", name="Tiruppur", tamilName="திருப்பூர்", highwayCode="NH-544", worldXZ=new Vector2(100f, 900f), hasGarage=false, hasFuelStation=true, landmarkDescription="Knitwear Export Industrial Zone" },
            new CityNode { id="coimbatore", name="Coimbatore", tamilName="கோயம்புத்தூர்", highwayCode="NH-544", worldXZ=new Vector2(-350f, 820f), hasGarage=true, hasFuelStation=true, landmarkDescription="L&T Bypass & Avinashi Highway" },
            new CityNode { id="ooty", name="Ooty", tamilName="ஊட்டி", highwayCode="NH-181", worldXZ=new Vector2(-580f, 1280f), hasGarage=false, hasFuelStation=true, landmarkDescription="Nilgiri Ghat Hairpin Bends" },
            new CityNode { id="karur", name="Karur", tamilName="கரூர்", highwayCode="NH-44", worldXZ=new Vector2(680f, 700f), hasGarage=false, hasFuelStation=true, landmarkDescription="Amaravathi Bridge & Bus Body Builders" },
            new CityNode { id="trichy", name="Tiruchirappalli", tamilName="திருச்சிராப்பள்ளி", highwayCode="NH-83", worldXZ=new Vector2(1280f, 650f), hasGarage=true, hasFuelStation=true, landmarkDescription="Cauvery River Bridge & Central Hub" },
            new CityNode { id="thanjavur", name="Thanjavur", tamilName="தஞ்சாவூர்", highwayCode="NH-83", worldXZ=new Vector2(1820f, 580f), hasGarage=false, hasFuelStation=true, landmarkDescription="Cauvery Delta Paddy Plains" },
            new CityNode { id="dindigul", name="Dindigul", tamilName="திண்டுக்கல்", highwayCode="NH-44", worldXZ=new Vector2(560f, 120f), hasGarage=false, hasFuelStation=true, landmarkDescription="Rock Fort & Lock City Bypass" },
            new CityNode { id="madurai", name="Madurai", tamilName="மதுரை", highwayCode="NH-44", worldXZ=new Vector2(680f, -450f), hasGarage=true, hasFuelStation=true, landmarkDescription="Mattuthavani Ring Road & Vaigai Bridge" },
            new CityNode { id="tirunelveli", name="Tirunelveli", tamilName="திருநெல்வேலி", highwayCode="NH-44", worldXZ=new Vector2(360f, -1350f), hasGarage=false, hasFuelStation=true, landmarkDescription="Thamirabarani Bridge & Windmill Plains" },
            new CityNode { id="kanyakumari", name="Kanyakumari", tamilName="கன்னியாகுமரி", highwayCode="NH-44", worldXZ=new Vector2(220f, -2050f), hasGarage=true, hasFuelStation=true, landmarkDescription="Southern Tip Coastal Terminal" }
        };

        public static List<RouteDefinition> GetRoutes() => new List<RouteDefinition>
        {
            new RouteDefinition { routeId="chennai_salem", fromCityId="chennai", toCityId="salem", realDistanceKm=340f, scaledWorldMeters=1860f, estimatedMinutes=8, terrainProfile="Four-lane NH & Villupuram Plains", unlockedByDefault=true, highwayLabel="NH-48 / NH-79" },
            new RouteDefinition { routeId="salem_coimbatore", fromCityId="salem", toCityId="coimbatore", realDistanceKm=165f, scaledWorldMeters=1420f, estimatedMinutes=6, terrainProfile="Industrial Highway & Toll Plazas", unlockedByDefault=true, highwayLabel="NH-544" },
            new RouteDefinition { routeId="coimbatore_tiruppur", fromCityId="coimbatore", toCityId="tiruppur", realDistanceKm=52f, scaledWorldMeters=460f, estimatedMinutes=3, terrainProfile="Avinashi Textile Corridor", unlockedByDefault=true, highwayLabel="NH-544" },
            new RouteDefinition { routeId="coimbatore_ooty", fromCityId="coimbatore", toCityId="ooty", realDistanceKm=86f, scaledWorldMeters=520f, estimatedMinutes=5, terrainProfile="Mettupalayam Mountain Ghat Curves", unlockedByDefault=false, highwayLabel="NH-181" },
            new RouteDefinition { routeId="salem_erode", fromCityId="salem", toCityId="erode", realDistanceKm=66f, scaledWorldMeters=630f, estimatedMinutes=4, terrainProfile="Cauvery Valley & Coconut Groves", unlockedByDefault=true, highwayLabel="NH-544" },
            new RouteDefinition { routeId="erode_karur", fromCityId="erode", toCityId="karur", realDistanceKm=64f, scaledWorldMeters=540f, estimatedMinutes=4, terrainProfile="State Highway & Rural Markets", unlockedByDefault=false, highwayLabel="SH-83A" },
            new RouteDefinition { routeId="trichy_thanjavur", fromCityId="trichy", toCityId="thanjavur", realDistanceKm=58f, scaledWorldMeters=545f, estimatedMinutes=4, terrainProfile="Delta Paddy Fields & Canal Bridges", unlockedByDefault=false, highwayLabel="NH-83" },
            new RouteDefinition { routeId="madurai_dindigul", fromCityId="madurai", toCityId="dindigul", realDistanceKm=65f, scaledWorldMeters=580f, estimatedMinutes=4, terrainProfile="Southern NH-44 & Toll Plaza", unlockedByDefault=false, highwayLabel="NH-44" },
            new RouteDefinition { routeId="madurai_tirunelveli", fromCityId="madurai", toCityId="tirunelveli", realDistanceKm=160f, scaledWorldMeters=955f, estimatedMinutes=6, terrainProfile="Dry Plains & Windmill Corridor", unlockedByDefault=false, highwayLabel="NH-44" },
            new RouteDefinition { routeId="tirunelveli_kanyakumari", fromCityId="tirunelveli", toCityId="kanyakumari", realDistanceKm=85f, scaledWorldMeters=715f, estimatedMinutes=5, terrainProfile="Muppandal Windmills & Coastal End", unlockedByDefault=false, highwayLabel="NH-44" }
        };
    }
}
