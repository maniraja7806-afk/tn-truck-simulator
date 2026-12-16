using UnityEngine;
using TNTruckSim.Traffic;

namespace TNTruckSim.Optimization
{
    public enum GraphicsQualityPreset
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Ultra = 3
    }

    /// <summary>
    /// Applies performance presets (Low..Ultra), VSync, FPS cap, shadow distance, and traffic density.
    /// </summary>
    public class LODAndQualityManager : MonoBehaviour
    {
        public LeftHandTrafficAI trafficAI;

        public void ApplySettings(GraphicsQualityPreset preset, bool vsync, int targetFps, float renderScale, float trafficDensity)
        {
            QualitySettings.SetQualityLevel((int)preset, true);
            QualitySettings.vSyncCount = vsync ? 1 : 0;
            Application.targetFrameRate = targetFps > 0 ? targetFps : -1;

            switch (preset)
            {
                case GraphicsQualityPreset.Low:
                    QualitySettings.shadowDistance = 40f;
                    QualitySettings.lodBias = 0.7f;
                    break;
                case GraphicsQualityPreset.Medium:
                    QualitySettings.shadowDistance = 80f;
                    QualitySettings.lodBias = 1.0f;
                    break;
                case GraphicsQualityPreset.High:
                    QualitySettings.shadowDistance = 150f;
                    QualitySettings.lodBias = 1.4f;
                    break;
                case GraphicsQualityPreset.Ultra:
                    QualitySettings.shadowDistance = 240f;
                    QualitySettings.lodBias = 1.8f;
                    break;
            }

            if (trafficAI != null)
                trafficAI.SetDensity(trafficDensity);
        }
    }
}
