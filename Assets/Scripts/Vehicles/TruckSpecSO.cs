using UnityEngine;

namespace TNTruckSim.Vehicles
{
    public enum TruckCategory
    {
        MediumGoods,
        HeavyCargo,
        MultiAxleLorry,
        ContainerTruck,
        FlatbedTruck,
        TipperTruck,
        TankerTruck,
        LongDistanceLorry
    }

    /// <summary>
    /// ScriptableObject defining authentic Indian truck physics, capacity, and economy specs.
    /// </summary>
    [CreateAssetMenu(fileName = "TruckSpec", menuName = "TN Truck Sim/Truck Spec")]
    public class TruckSpecSO : ScriptableObject
    {
        [Header("Identity")]
        public string truckId = "tn_medium_ashok";
        public string displayName = "TN 1616 Goods Lorry";
        public string tamilName = "தமிழ்நாடு சரக்கு லாரி";
        public TruckCategory category = TruckCategory.MediumGoods;
        public int purchasePrice = 450000;
        public bool unlockedByDefault = true;

        [Header("Mass & Dimensions")]
        public float emptyMassKg = 6800f;
        public float maxCargoCapacityKg = 10500f;
        public int axleCount = 2;
        public Vector3 centerOfMassOffset = new Vector3(0f, -0.45f, 0.25f);

        [Header("Engine & Drivetrain")]
        public float maxEngineTorqueNm = 1850f;
        public float idleRpm = 650f;
        public float maxRpm = 2400f;
        public float redlineRpm = 2250f;
        public float[] forwardGearRatios = new float[] { 6.2f, 3.8f, 2.5f, 1.72f, 1.24f, 0.92f };
        public float reverseGearRatio = -5.4f;
        public float finalDriveRatio = 4.3f;
        public float maxSpeedKmh = 95f;

        [Header("Brakes, Steering & Fuel")]
        public float maxBrakeTorqueNm = 5200f;
        public float handbrakeTorqueNm = 7500f;
        public float engineBrakeStrength = 850f;
        public float maxSteerAngleDeg = 34f;
        public float minSteerAngleAtHighSpeedDeg = 14f;
        public float fuelTankCapacityLiters = 260f;
        public float baseFuelBurnLitersPer100Km = 24f;
    }
}
