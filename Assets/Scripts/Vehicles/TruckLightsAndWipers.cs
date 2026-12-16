using UnityEngine;
using TNTruckSim.Physics;

namespace TNTruckSim.Vehicles
{
    /// <summary>
    /// Drives truck headlights, turn indicators, brake lights, and animated windshield wipers.
    /// </summary>
    public class TruckLightsAndWipers : MonoBehaviour
    {
        public TruckPhysicsController truck;
        public Light[] headLights;
        public Renderer leftIndicatorRenderer;
        public Renderer rightIndicatorRenderer;
        public Renderer[] brakeLightRenderers;
        public Transform leftWiper;
        public Transform rightWiper;

        private float _blinkTimer;
        private float _wiperPhase;

        private void Update()
        {
            if (truck == null) return;

            // Headlights
            if (headLights != null)
            {
                foreach (var hl in headLights)
                {
                    if (hl != null) hl.enabled = truck.HeadlightsOn;
                }
            }

            // Indicators (1.8 Hz blink)
            _blinkTimer += Time.deltaTime * 3.6f;
            bool blinkOn = Mathf.Sin(_blinkTimer * Mathf.PI) > 0f;

            SetEmissive(leftIndicatorRenderer, truck.LeftIndicatorOn && blinkOn ? Color.yellow * 2f : Color.black);
            SetEmissive(rightIndicatorRenderer, truck.RightIndicatorOn && blinkOn ? Color.yellow * 2f : Color.black);

            // Brake lights
            bool braking = Input.InputManager.Instance != null && Input.InputManager.Instance.BrakeInput > 0.1f;
            if (brakeLightRenderers != null)
            {
                foreach (var r in brakeLightRenderers)
                {
                    SetEmissive(r, (braking || truck.HandbrakeEngaged) ? Color.red * 2.2f : Color.red * 0.25f);
                }
            }

            // Wipers
            if (truck.WipersOn)
            {
                _wiperPhase += Time.deltaTime * 4.5f;
                float angle = Mathf.Sin(_wiperPhase) * 35f;
                if (leftWiper != null) leftWiper.localRotation = Quaternion.Euler(0f, 0f, angle);
                if (rightWiper != null) rightWiper.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
        }

        private static void SetEmissive(Renderer rend, Color c)
        {
            if (rend == null || rend.material == null) return;
            rend.material.SetColor("_EmissionColor", c);
        }
    }
}
