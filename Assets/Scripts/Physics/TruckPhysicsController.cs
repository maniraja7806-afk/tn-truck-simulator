using System;
using UnityEngine;
using TNTruckSim.Core;
using TNTruckSim.Input;

namespace TNTruckSim.Physics
{
    [Serializable]
    public class AxleSetup
    {
        public WheelCollider leftWheel;
        public WheelCollider rightWheel;
        public Transform leftVisual;
        public Transform rightVisual;
        public bool isSteerable;
        public bool isDriven;
        public bool hasHandbrake = true;
    }

    /// <summary>
    /// Realistic heavy-truck Rigidbody + WheelCollider drivetrain with cargo load response,
    /// manual/automatic shifting, clutch simulation, air-brake pressure, and wet-road grip.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TruckPhysicsController : MonoBehaviour
    {
        [Header("Specs & Axles")]
        public Vehicles.TruckSpecSO spec;
        public AxleSetup[] axles;
        public Transform steeringWheelTransform;

        [Header("Live Telemetry")]
        public float SpeedKmh { get; private set; }
        public float EngineRpm { get; private set; }
        public int CurrentGear { get; private set; } = 1; // 0=Neutral, -1=Reverse, 1..N=Forward
        public float FuelLiters { get; set; } = 260f;
        public float EngineTemperatureC { get; private set; } = 78f;
        public float AirBrakePressureBar { get; private set; } = 8.5f;
        public float CargoMassKg { get; private set; }
        public bool HandbrakeEngaged { get; private set; }
        public bool HeadlightsOn { get; private set; }
        public bool LeftIndicatorOn { get; private set; }
        public bool RightIndicatorOn { get; private set; }
        public bool WipersOn { get; private set; }

        [Header("Condition & Upgrades (1.0 = stock)")]
        public float engineUpgradeMultiplier = 1f;
        public float brakeUpgradeMultiplier = 1f;
        public float tyreGripMultiplier = 1f;
        public float roadWetnessFactor = 0f; // 0 = dry, 1 = heavy rain
        public float EngineCondition { get; set; } = 1f;
        public float TyreCondition { get; set; } = 1f;
        public float BrakeCondition { get; set; } = 1f;
        public float BodyCondition { get; set; } = 1f;

        private Rigidbody _rb;
        private float _smoothedSteer;

        public event Action OnAirBrakeReleased;
        public event Action<float> OnCollisionImpact;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            ApplyMassAndCenter();
            if (spec != null) FuelLiters = spec.fuelTankCapacityLiters;
        }

        public void SetCargoMass(float kg)
        {
            CargoMassKg = Mathf.Max(0f, kg);
            ApplyMassAndCenter();
        }

        private void ApplyMassAndCenter()
        {
            if (_rb == null || spec == null) return;
            _rb.mass = spec.emptyMassKg + CargoMassKg;
            // Loaded trucks shift center of mass slightly backward and higher
            float loadRatio = spec.maxCargoCapacityKg > 0 ? Mathf.Clamp01(CargoMassKg / spec.maxCargoCapacityKg) : 0f;
            _rb.centerOfMass = spec.centerOfMassOffset + new Vector3(0f, loadRatio * 0.25f, -loadRatio * 0.35f);
        }

        private void Update()
        {
            var input = InputManager.Instance;
            if (input == null) return;

            if (input.GetDown(GameAction.Handbrake))
            {
                HandbrakeEngaged = !HandbrakeEngaged;
                OnAirBrakeReleased?.Invoke();
            }
            if (input.GetDown(GameAction.Headlights)) HeadlightsOn = !HeadlightsOn;
            if (input.GetDown(GameAction.Wipers)) WipersOn = !WipersOn;
            if (input.GetDown(GameAction.LeftIndicator))
            {
                LeftIndicatorOn = !LeftIndicatorOn;
                if (LeftIndicatorOn) RightIndicatorOn = false;
            }
            if (input.GetDown(GameAction.RightIndicator))
            {
                RightIndicatorOn = !RightIndicatorOn;
                if (RightIndicatorOn) LeftIndicatorOn = false;
            }

            HandleTransmissionInput(input);
        }

        private void HandleTransmissionInput(InputManager input)
        {
            if (spec == null) return;
            var mode = GameManager.Instance != null ? GameManager.Instance.Transmission : TransmissionMode.Automatic;

            if (input.GetDown(GameAction.ReverseGear))
            {
                if (SpeedKmh < 8f) CurrentGear = (CurrentGear == -1) ? 1 : -1;
            }

            if (mode == TransmissionMode.Manual)
            {
                bool clutchReady = input.ClutchInput > 0.5f || SpeedKmh < 3f;
                if (clutchReady && input.GetDown(GameAction.ShiftUp))
                {
                    CurrentGear = Mathf.Clamp(CurrentGear + 1, -1, spec.forwardGearRatios.Length);
                }
                else if (clutchReady && input.GetDown(GameAction.ShiftDown))
                {
                    CurrentGear = Mathf.Clamp(CurrentGear - 1, -1, spec.forwardGearRatios.Length);
                }
            }
        }

        private void FixedUpdate()
        {
            if (spec == null || axles == null || axles.Length == 0) return;

            var input = InputManager.Instance;
            float throttle = input != null ? input.ThrottleInput : 0f;
            float brake = input != null ? input.BrakeInput : 0f;
            float steer = input != null ? input.SteerInput : 0f;

            Vector3 localVel = transform.InverseTransformDirection(_rb.linearVelocity);
            float forwardSpeedMs = localVel.z;
            SpeedKmh = Mathf.Abs(forwardSpeedMs) * 3.6f;

            // Automatic shifting
            var mode = GameManager.Instance != null ? GameManager.Instance.Transmission : TransmissionMode.Automatic;
            if (mode == TransmissionMode.Automatic && CurrentGear >= 1)
            {
                if (EngineRpm > spec.redlineRpm * 0.92f && CurrentGear < spec.forwardGearRatios.Length)
                    CurrentGear++;
                else if (EngineRpm < spec.idleRpm + 260f && CurrentGear > 1 && SpeedKmh > 2f)
                    CurrentGear--;
            }

            // Fuel check
            bool hasFuel = FuelLiters > 0.01f;
            if (!hasFuel) throttle = 0f;

            // Compute RPM and motor torque
            float gearRatio = CurrentGear == -1
                ? spec.reverseGearRatio
                : (CurrentGear >= 1 && CurrentGear <= spec.forwardGearRatios.Length
                    ? spec.forwardGearRatios[CurrentGear - 1]
                    : 0f);

            float wheelRpm = Mathf.Abs(forwardSpeedMs) / (2f * Mathf.PI * 0.52f) * 60f;
            float targetRpm = spec.idleRpm + wheelRpm * Mathf.Abs(gearRatio) * spec.finalDriveRatio * 0.12f + throttle * 450f;
            EngineRpm = Mathf.Lerp(EngineRpm, Mathf.Clamp(targetRpm, spec.idleRpm, spec.maxRpm), Time.fixedDeltaTime * 6f);

            // Torque curve peaks around mid-range diesel RPM
            float rpmNorm = Mathf.InverseLerp(spec.idleRpm, spec.maxRpm, EngineRpm);
            float torqueCurve = Mathf.Clamp01(0.65f + 0.55f * Mathf.Sin(rpmNorm * Mathf.PI));
            float engineHealth = Mathf.Lerp(0.45f, 1f, EngineCondition);
            float speedLimiter = SpeedKmh >= spec.maxSpeedKmh ? 0f : 1f;

            float motorTorque = throttle * spec.maxEngineTorqueNm * engineUpgradeMultiplier * engineHealth *
                                torqueCurve * gearRatio * spec.finalDriveRatio * 0.14f * speedLimiter;

            if (HandbrakeEngaged || CurrentGear == 0) motorTorque = 0f;

            // Air brake pressure & braking torque
            if (brake > 0.1f && SpeedKmh > 2f)
            {
                AirBrakePressureBar = Mathf.Max(3.5f, AirBrakePressureBar - brake * 0.45f * Time.fixedDeltaTime);
            }
            else
            {
                AirBrakePressureBar = Mathf.Min(8.5f, AirBrakePressureBar + 0.65f * Time.fixedDeltaTime);
            }

            float brakeTorque = brake * spec.maxBrakeTorqueNm * brakeUpgradeMultiplier * Mathf.Lerp(0.5f, 1f, BrakeCondition);
            if (throttle < 0.05f && SpeedKmh > 12f)
            {
                // Diesel engine braking on downhills
                brakeTorque += spec.engineBrakeStrength * 0.15f;
            }

            // Speed-dependent steering + wet road grip
            float speedFactor = Mathf.Clamp01(SpeedKmh / spec.maxSpeedKmh);
            float maxSteer = Mathf.Lerp(spec.maxSteerAngleDeg, spec.minSteerAngleAtHighSpeedDeg, speedFactor);
            _smoothedSteer = Mathf.Lerp(_smoothedSteer, steer * maxSteer, Time.fixedDeltaTime * 7f);

            if (steeringWheelTransform != null)
            {
                steeringWheelTransform.localRotation = Quaternion.Euler(0f, 0f, -_smoothedSteer * 12f);
            }

            float grip = Mathf.Clamp(tyreGripMultiplier * Mathf.Lerp(0.65f, 1f, TyreCondition) * (1f - roadWetnessFactor * 0.28f), 0.45f, 1.35f);

            int drivenAxles = 0;
            foreach (var a in axles) if (a.isDriven) drivenAxles++;
            float perWheelMotor = drivenAxles > 0 ? motorTorque / (drivenAxles * 2f) : 0f;

            foreach (var axle in axles)
            {
                ApplyWheel(axle.leftWheel, axle.leftVisual, axle, perWheelMotor, brakeTorque, grip);
                ApplyWheel(axle.rightWheel, axle.rightVisual, axle, perWheelMotor, brakeTorque, grip);
            }

            // Fuel & Engine Temp simulation
            if (hasFuel)
            {
                float loadFuelFactor = 1f + (CargoMassKg / Mathf.Max(1f, spec.maxCargoCapacityKg)) * 0.45f;
                float kmThisStep = (SpeedKmh / 3600f) * Time.fixedDeltaTime;
                float idleBurn = 0.00045f * Time.fixedDeltaTime;
                FuelLiters = Mathf.Max(0f, FuelLiters - (kmThisStep * (spec.baseFuelBurnLitersPer100Km / 100f) * loadFuelFactor + idleBurn));
            }

            float targetTemp = 78f + throttle * 16f + (1f - EngineCondition) * 18f;
            EngineTemperatureC = Mathf.Lerp(EngineTemperatureC, targetTemp, Time.fixedDeltaTime * 0.2f);
        }

        private void ApplyWheel(WheelCollider wc, Transform visual, AxleSetup axle, float motor, float brake, float grip)
        {
            if (wc == null) return;
            wc.steerAngle = axle.isSteerable ? _smoothedSteer : 0f;
            wc.motorTorque = axle.isDriven ? motor : 0f;
            float hb = (HandbrakeEngaged && axle.hasHandbrake) ? spec.handbrakeTorqueNm : 0f;
            wc.brakeTorque = Mathf.Max(brake, hb);

            var fFriction = wc.forwardFriction;
            fFriction.stiffness = grip;
            wc.forwardFriction = fFriction;

            var sFriction = wc.sidewaysFriction;
            sFriction.stiffness = grip;
            wc.sidewaysFriction = sFriction;

            if (visual != null)
            {
                wc.GetWorldPose(out Vector3 pos, out Quaternion rot);
                visual.position = pos;
                visual.rotation = rot;
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            float impact = collision.relativeVelocity.magnitude;
            if (impact < 2.2f) return;

            float dmg = Mathf.Clamp01((impact - 2f) / 35f) * 0.22f;
            BodyCondition = Mathf.Max(0.1f, BodyCondition - dmg);
            EngineCondition = Mathf.Max(0.2f, EngineCondition - dmg * 0.45f);
            BrakeCondition = Mathf.Max(0.25f, BrakeCondition - dmg * 0.25f);
            OnCollisionImpact?.Invoke(impact);
        }
    }
}
