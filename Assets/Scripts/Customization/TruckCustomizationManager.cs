using System;
using UnityEngine;
using TNTruckSim.Physics;

namespace TNTruckSim.Customization
{
    [Serializable]
    public class TruckCustomizationProfile
    {
        public string truckId = "tn_medium_ashok";
        public Color primaryCabColor = new Color(0.86f, 0.22f, 0.12f);  // Classic Tamil Nadu vermilion red
        public Color secondaryStripeColor = new Color(0.98f, 0.78f, 0.10f); // Golden yellow
        public string liveryStyle = "TN Classic Stripes";
        public int bumperVariant = 0;      // 0=Standard, 1=Heavy Bullbar, 2=Chrome Guard
        public int roofLightVariant = 0;   // 0=None, 1=Twin Spotlights, 2=4-Lamp Carrier Bar
        public int rimVariant = 0;         // 0=Yellow Steel, 1=Chrome Alloy, 2=Matte Black
        public string cabinNameBoard = "OM MURUGA TRANSPORT";
        public int engineUpgradeLevel = 0; // 0..2
        public int brakeUpgradeLevel = 0;  // 0..2
        public int tyreUpgradeLevel = 0;   // 0..2
    }

    /// <summary>
    /// Applies visual 3D mesh/color customizations and functional drivetrain/brake/tyre upgrades
    /// directly onto the active truck prefab.
    /// </summary>
    public class TruckCustomizationManager : MonoBehaviour
    {
        [Header("3D Target Visual Slots")]
        public Renderer[] primaryPaintRenderers;
        public Renderer[] secondaryAccentRenderers;
        public Renderer[] wheelRimRenderers;
        public GameObject[] frontBumperVariants;
        public GameObject[] roofLightVariants;
        public TextMesh cabinNameBoardText;
        public TruckPhysicsController physicsTarget;

        public TruckCustomizationProfile ActiveProfile { get; private set; } = new TruckCustomizationProfile();

        public void ApplyProfile(TruckCustomizationProfile profile)
        {
            if (profile == null) return;
            ActiveProfile = profile;

            SetColor(primaryPaintRenderers, profile.primaryCabColor);
            SetColor(secondaryAccentRenderers, profile.secondaryStripeColor);

            Color rimColor = profile.rimVariant == 1
                ? new Color(0.85f, 0.87f, 0.90f)
                : (profile.rimVariant == 2 ? new Color(0.18f, 0.18f, 0.20f) : new Color(0.95f, 0.76f, 0.12f));
            SetColor(wheelRimRenderers, rimColor);

            ToggleVariant(frontBumperVariants, profile.bumperVariant);
            ToggleVariant(roofLightVariants, profile.roofLightVariant);

            if (cabinNameBoardText != null)
                cabinNameBoardText.text = string.IsNullOrEmpty(profile.cabinNameBoard) ? "TAMIL NADU LOGISTICS" : profile.cabinNameBoard;

            if (physicsTarget != null)
            {
                physicsTarget.engineUpgradeMultiplier = 1f + profile.engineUpgradeLevel * 0.15f;
                physicsTarget.brakeUpgradeMultiplier = 1f + profile.brakeUpgradeLevel * 0.18f;
                physicsTarget.tyreGripMultiplier = 1f + profile.tyreUpgradeLevel * 0.12f;
            }
        }

        private static void SetColor(Renderer[] renderers, Color c)
        {
            if (renderers == null) return;
            foreach (var r in renderers)
            {
                if (r != null && r.material != null) r.material.color = c;
            }
        }

        private static void ToggleVariant(GameObject[] variants, int activeIndex)
        {
            if (variants == null) return;
            for (int i = 0; i < variants.Length; i++)
            {
                if (variants[i] != null) variants[i].SetActive(i == activeIndex);
            }
        }
    }
}
