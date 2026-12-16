using UnityEngine;

namespace TNTruckSim.Cargo
{
    public enum CargoCategory
    {
        AgriculturalProducts,
        RiceBags,
        Vegetables,
        Fruits,
        CementBags,
        SteelMaterials,
        ConstructionMaterials,
        Timber,
        IndustrialMachinery,
        PackagedGoods,
        GeneralCommercial
    }

    [CreateAssetMenu(fileName = "CargoDefinition", menuName = "TN Truck Sim/Cargo Definition")]
    public class CargoDefinitionSO : ScriptableObject
    {
        public string cargoId;
        public string displayName;
        public CargoCategory category;
        public float weightKg = 4500f;
        public int basePayInr = 18000;
        public float payPerKmInr = 120f;
        public float fragilityMultiplier = 1.0f;
        public Color cratePreviewColor = new Color(0.8f, 0.55f, 0.2f);
    }
}
