using System;
using System.Collections.Generic;

namespace TNTruckPreview
{
    public class TrafficCar
    {
        public string Kind;
        public int RouteIdx;
        public float T;
        public int Dir;
        public float SpeedMs;
        public float X, Y, Z, YawDeg;
    }

    public enum CamMode
    {
        Follow = 0,
        DriverCockpit = 1,
        Dashboard = 2,
        FrontExterior = 3,
        RearExterior = 4,
        FreeOrbit = 5,
        Trailer = 6
    }

    /// <summary>
    /// Core real-time truck driving physics, cargo load response, left-hand traffic AI,
    /// petrol bunk & service interactions, weather, and mission state.
    /// </summary>
    public class TruckSimEngine
    {
        public SaveState State = new SaveState();
        public List<CityInfo> Cities = TNDatabase.Cities();
        public List<RouteInfo> Routes = TNDatabase.Routes();
        public List<TruckInfo> Trucks = TNDatabase.Trucks();
        public List<JobInfo> Jobs = TNDatabase.Jobs();
        public Dictionary<string, CityInfo> CityMap = new Dictionary<string, CityInfo>();

        public float SpeedMs;
        public float SpeedKmh { get { return Math.Abs(SpeedMs) * 3.6f; } }
        public float SteerAngleDeg;
        public float WheelSpinDeg;
        public float EngineRpm = 650f;
        public int Gear = 1;
        public bool Handbrake = false;
        public bool Headlights = false;
        public bool LeftBlinker = false;
        public bool RightBlinker = false;
        public bool Wipers = false;
        public float AirBrakeBar = 8.5f;
        public float EngineTempC = 78f;
        public float SuspensionPitchDeg;
        public float SuspensionRollDeg;
        public CamMode CameraMode = CamMode.Follow;
        public float FreeYawDeg = 25f;
        public float FreePitchDeg = 18f;

        public string GameMode = "Career";
        public JobInfo ActiveJob;
        public float JobElapsedSec;
        public string StatusToast = "";
        public float ToastTimer = 0f;
        public string NearbyZonePrompt = "";
        public string NearbyZoneType = "";

        public List<TrafficCar> Traffic = new List<TrafficCar>();
        public float BlinkPhase;
        public float WiperPhase;
        public float RainPhase;

        public Action<string> OnPlaySfx;

        public TruckSimEngine()
        {
            foreach (var c in Cities) CityMap[c.Id] = c;
            InitTraffic();
        }

        public TruckInfo CurrentTruck
        {
            get
            {
                var found = Trucks.Find(t => t.Id == State.ActiveTruckId);
                return found ?? Trucks[0];
            }
        }

        public void ShowToast(string msg, float sec = 3.5f)
        {
            StatusToast = msg;
            ToastTimer = sec;
        }

        public void SpawnAtCity(string cityId, string towardsCityId = null)
        {
            CityInfo c;
            if (!CityMap.TryGetValue(cityId, out c)) return;
            State.CurrentCityId = cityId;
            State.TruckX = c.X;
            State.TruckY = c.Elevation;
            State.TruckZ = c.Z;
            CityInfo d;
            if (!string.IsNullOrEmpty(towardsCityId) && CityMap.TryGetValue(towardsCityId, out d))
            {
                float dx = d.X - c.X;
                float dz = d.Z - c.Z;
                State.TruckYaw = (float)(Math.Atan2(dx, dz) * 180.0 / Math.PI);
                float rad = State.TruckYaw * (float)Math.PI / 180f;
                float rightX = (float)Math.Cos(rad);
                float rightZ = -(float)Math.Sin(rad);
                State.TruckX -= rightX * 3.0f;
                State.TruckZ -= rightZ * 3.0f;
            }
            SpeedMs = 0f;
            Gear = 1;
            Handbrake = false;
        }

        public void StartJob(JobInfo job, string mode = "Career")
        {
            GameMode = mode;
            ActiveJob = job;
            JobElapsedSec = 0f;
            SpawnAtCity(job.FromId, job.ToId);
            ShowToast(string.Format("Loaded: {0} ({1:0.0} T). Drive to {2}!", job.CargoName, job.WeightKg / 1000f, CityMap[job.ToId].Name), 5f);
        }

        public void StartParkingChallenge()
        {
            GameMode = "Parking";
            ActiveJob = new JobInfo
            {
                Id = "parking_chennai",
                CargoName = "Precision Bay Parking",
                Category = "Challenge",
                FromId = "chennai",
                ToId = "chennai",
                WeightKg = 6000,
                DistanceKm = 0.2f,
                RewardInr = 8500,
                TimeLimitSec = 120f,
                Instructions = "Reverse or drive into the Green Chennai Bay and press [E]!"
            };
            JobElapsedSec = 0f;
            var c = CityMap["chennai"];
            State.TruckX = c.X - 18f;
            State.TruckZ = c.Z - 42f;
            State.TruckY = c.Elevation;
            State.TruckYaw = 0f;
            SpeedMs = 0f;
            ShowToast("Parking Challenge: Park inside Chennai Green Delivery Bay & press [E]!", 5f);
        }

        private void InitTraffic()
        {
            Traffic.Clear();
            string[] kinds = { "Car", "TNSTCBus", "Auto", "Bike", "Lorry", "Tractor" };
            var rng = new Random(2026);
            for (int i = 0; i < 36; i++)
            {
                int rIdx = i % Routes.Count;
                Traffic.Add(new TrafficCar
                {
                    Kind = kinds[i % kinds.Length],
                    RouteIdx = rIdx,
                    T = (float)rng.NextDouble(),
                    Dir = (i % 2 == 0) ? 1 : -1,
                    SpeedMs = 9f + (i % 5) * 2.2f
                });
            }
        }

        public void Step(float dt, bool throttle, bool brake, bool left, bool right, bool clutch)
        {
            if (dt > 0.05f) dt = 0.05f;
            if (ToastTimer > 0f) ToastTimer -= dt;
            BlinkPhase += dt * 3.5f;
            if (Wipers) WiperPhase += dt * 4.5f;
            RainPhase += dt;

            State.TimeOfDayHours = (State.TimeOfDayHours + dt * (24f / 1440f)) % 24f;

            var truck = CurrentTruck;
            float cargoKg = ActiveJob != null ? ActiveJob.WeightKg : 0f;
            float totalMass = truck.EmptyKg + cargoKg;
            float massFactor = 7500f / Math.Max(3000f, totalMass);

            float engineBoost = 1f + State.Customization.EngineLevel * 0.15f;
            float brakeBoost = 1f + State.Customization.BrakeLevel * 0.18f;
            float tyreBoost = 1f + State.Customization.TyreLevel * 0.12f;
            float wetPenalty = State.WeatherPreset == 2 ? 0.78f : 1.0f;

            bool hasFuel = State.FuelLiters > 0.05f;
            float accelInput = (throttle && hasFuel && !Handbrake && Gear != 0) ? 1f : 0f;
            float brakeInput = brake ? 1f : 0f;

            if (!State.ManualTransmission && Gear >= 1)
            {
                if (EngineRpm > 2050f && Gear < 6) Gear++;
                else if (EngineRpm < 950f && Gear > 1 && SpeedKmh > 4f) Gear--;
            }

            float[] gearMult = { 0f, 1.35f, 1.08f, 0.85f, 0.68f, 0.54f, 0.42f };
            float gFactor = Gear == -1 ? -1.1f : (Gear >= 1 && Gear <= 6 ? gearMult[Gear] : 0f);

            float maxSpeedMs = truck.MaxSpeedKmh / 3.6f;
            float driveAccel = accelInput * 4.8f * truck.MaxTorque * engineBoost * massFactor * gFactor * (0.4f + 0.6f * State.EngineCondition);

            if (Gear > 0 && SpeedMs >= maxSpeedMs) driveAccel = 0f;
            if (Gear == -1 && SpeedMs <= -7.5f) driveAccel = 0f;

            float drag = -SpeedMs * 0.085f;
            float engineBrake = (!throttle && Math.Abs(SpeedMs) > 1.5f) ? -Math.Sign(SpeedMs) * 0.9f : 0f;
            float serviceBrake = brakeInput > 0f
                ? -Math.Sign(Math.Abs(SpeedMs) > 0.1f ? SpeedMs : 1f) * 9.2f * brakeBoost * massFactor * wetPenalty * tyreBoost * State.BrakeCondition
                : 0f;
            float hbBrake = Handbrake ? -Math.Sign(SpeedMs) * 14f : 0f;

            float prevSpeed = SpeedMs;
            SpeedMs += (driveAccel + drag + engineBrake + serviceBrake + hbBrake) * dt;
            if (brakeInput > 0f && Math.Abs(prevSpeed) > 0.01f && Math.Sign(SpeedMs) != Math.Sign(prevSpeed))
                SpeedMs = 0f;
            if (Handbrake && Math.Abs(SpeedMs) < 0.8f) SpeedMs = 0f;

            float targetPitch = (driveAccel + serviceBrake) * 0.35f;
            SuspensionPitchDeg += (targetPitch - SuspensionPitchDeg) * Math.Min(1f, dt * 6f);

            float targetSteer = ((right ? 1f : 0f) - (left ? 1f : 0f)) * (32f - 18f * Math.Min(1f, SpeedKmh / 95f));
            SteerAngleDeg += (targetSteer - SteerAngleDeg) * Math.Min(1f, dt * 6.5f);
            SuspensionRollDeg += (-SteerAngleDeg * (SpeedKmh / 95f) * 0.12f - SuspensionRollDeg) * Math.Min(1f, dt * 5f);

            if (Math.Abs(SpeedMs) > 0.15f)
            {
                float wheelbase = 4.5f;
                float yawRateRad = (SpeedMs / wheelbase) * (float)Math.Tan(SteerAngleDeg * Math.PI / 180.0);
                State.TruckYaw = (State.TruckYaw + (float)(yawRateRad * 180.0 / Math.PI) * dt) % 360f;
            }

            float yawRad = State.TruckYaw * (float)Math.PI / 180f;
            State.TruckX += (float)Math.Sin(yawRad) * SpeedMs * dt;
            State.TruckZ += (float)Math.Cos(yawRad) * SpeedMs * dt;
            State.TruckY = ComputeTerrainElevation(State.TruckX, State.TruckZ);
            WheelSpinDeg = (WheelSpinDeg + (SpeedMs / 0.52f) * (180f / (float)Math.PI) * dt) % 360f;

            float targetRpm = 650f + Math.Min(1750f, SpeedKmh * (Gear == -1 ? 45f : (38f - Gear * 3.8f)) + (throttle ? 320f : 0f));
            EngineRpm += (targetRpm - EngineRpm) * Math.Min(1f, dt * 7f);
            AirBrakeBar = brake ? Math.Max(3.8f, AirBrakeBar - dt * 0.4f) : Math.Min(8.5f, AirBrakeBar + dt * 0.65f);
            EngineTempC += ((78f + (throttle ? 14f : 0f)) - EngineTempC) * dt * 0.25f;

            if (hasFuel)
            {
                float kmStep = (Math.Abs(SpeedMs) / 1000f) * dt;
                float loadFuel = 1f + (cargoKg / Math.Max(1f, truck.MaxCargoKg)) * 0.4f;
                State.FuelLiters = Math.Max(0f, State.FuelLiters - (kmStep * 0.28f * loadFuel + 0.0004f * dt));
                State.TotalKm += kmStep;
            }

            if (ActiveJob != null) JobElapsedSec += dt;

            UpdateTrafficAndCollisions(dt);
            UpdateNearbyZones();
        }

        public float ComputeTerrainElevation(float x, float z)
        {
            float dx = x - (-580f);
            float dz = z - 1280f;
            float dist = (float)Math.Sqrt(dx * dx + dz * dz);
            if (dist < 420f)
            {
                float t = 1f - dist / 420f;
                return 28f * t * t * (3f - 2f * t);
            }
            return 0f;
        }

        private void UpdateTrafficAndCollisions(float dt)
        {
            int activeLimit = Math.Max(2, (int)(Traffic.Count * State.TrafficDensity));
            for (int i = 0; i < Traffic.Count; i++)
            {
                if (i >= activeLimit) continue;
                var car = Traffic[i];
                var r = Routes[car.RouteIdx];
                var a = CityMap[r.FromId];
                var b = CityMap[r.ToId];
                float dx = b.X - a.X;
                float dz = b.Z - a.Z;
                float len = Math.Max(1f, (float)Math.Sqrt(dx * dx + dz * dz));

                car.T += car.Dir * (car.SpeedMs / len) * dt;
                if (car.T > 1f) { car.T = 1f; car.Dir = -1; }
                if (car.T < 0f) { car.T = 0f; car.Dir = 1; }

                float nx = dx / len, nz = dz / len;
                float rightX = nz, rightZ = -nx;
                float laneOff = car.Dir > 0 ? -3.1f : 3.1f;

                car.X = a.X + dx * car.T + rightX * laneOff;
                car.Z = a.Z + dz * car.T + rightZ * laneOff;
                car.Y = ComputeTerrainElevation(car.X, car.Z);
                car.YawDeg = (float)(Math.Atan2(nx * car.Dir, nz * car.Dir) * 180.0 / Math.PI);

                float cdx = car.X - State.TruckX;
                float cdz = car.Z - State.TruckZ;
                if (cdx * cdx + cdz * cdz < 12.5f && Math.Abs(SpeedMs) > 2.0f)
                {
                    float impact = Math.Abs(SpeedMs);
                    SpeedMs = -SpeedMs * 0.25f;
                    float dmg = Math.Min(0.18f, impact * 0.008f);
                    State.BodyCondition = Math.Max(0.15f, State.BodyCondition - dmg);
                    State.EngineCondition = Math.Max(0.25f, State.EngineCondition - dmg * 0.4f);
                    State.TyreCondition = Math.Max(0.25f, State.TyreCondition - dmg * 0.3f);
                    if (OnPlaySfx != null) OnPlaySfx("collision");
                    ShowToast("Collision! Truck condition reduced. Visit a Blue Service Garage to repair.", 3f);
                }
            }
        }

        private void UpdateNearbyZones()
        {
            NearbyZonePrompt = "";
            NearbyZoneType = "";
            foreach (var c in Cities)
            {
                if (ActiveJob != null && c.Id == ActiveJob.ToId)
                {
                    float d2 = (State.TruckX - c.X) * (State.TruckX - c.X) + (State.TruckZ - c.Z) * (State.TruckZ - c.Z);
                    if (d2 < 144f)
                    {
                        NearbyZoneType = "Delivery";
                        NearbyZonePrompt = string.Format("[E] Unload {0} at {1} Hub", ActiveJob.CargoName, c.Name);
                        return;
                    }
                }
                if (c.HasFuel)
                {
                    float fx = c.X + 20f, fz = c.Z + 14f;
                    float d2 = (State.TruckX - fx) * (State.TruckX - fx) + (State.TruckZ - fz) * (State.TruckZ - fz);
                    if (d2 < 100f)
                    {
                        NearbyZoneType = "Fuel";
                        NearbyZonePrompt = string.Format("[E] Refuel Diesel at {0} Petrol Bunk (Rs. 96/L)", c.Name);
                        return;
                    }
                }
                if (c.HasGarage)
                {
                    float gx = c.X - 20f, gz = c.Z - 14f;
                    float d2 = (State.TruckX - gx) * (State.TruckX - gx) + (State.TruckZ - gz) * (State.TruckZ - gz);
                    if (d2 < 100f)
                    {
                        NearbyZoneType = "Garage";
                        NearbyZonePrompt = string.Format("[E] Repair Truck at {0} Service Station", c.Name);
                        return;
                    }
                }
            }
        }

        public void Interact()
        {
            if (NearbyZoneType == "Fuel")
            {
                float need = CurrentTruck.TankLiters - State.FuelLiters;
                if (need < 1f) { ShowToast("Diesel tank is already full!"); return; }
                int cost = (int)Math.Round(need * 96f);
                if (State.BalanceInr >= cost)
                {
                    State.BalanceInr -= cost;
                    State.FuelLiters = CurrentTruck.TankLiters;
                    ShowToast(string.Format("Refueled {0:0} L for Rs. {1:N0}!", need, cost));
                }
                else ShowToast(string.Format("Need Rs. {0:N0} to refuel!", cost));
            }
            else if (NearbyZoneType == "Garage")
            {
                float avgDmg = 1f - (State.BodyCondition + State.EngineCondition + State.TyreCondition + State.BrakeCondition) * 0.25f;
                int cost = Math.Max(400, (int)(avgDmg * 12000));
                if (State.BalanceInr >= cost)
                {
                    State.BalanceInr -= cost;
                    State.BodyCondition = 1f;
                    State.EngineCondition = 1f;
                    State.TyreCondition = 1f;
                    State.BrakeCondition = 1f;
                    ShowToast(string.Format("Truck fully serviced & repaired for Rs. {0:N0}!", cost));
                }
                else ShowToast(string.Format("Need Rs. {0:N0} for service repair!", cost));
            }
            else if (NearbyZoneType == "Delivery" && ActiveJob != null)
            {
                float timeBonus = JobElapsedSec <= ActiveJob.TimeLimitSec ? 1.15f : 0.9f;
                int payout = (int)Math.Round(ActiveJob.RewardInr * State.BodyCondition * timeBonus);
                State.BalanceInr += payout;
                State.Deliveries++;
                string cargo = ActiveJob.CargoName;
                ActiveJob = null;
                SaveStorage.Save("autosave", State);
                ShowToast(string.Format("Delivered {0}! Earned Rs. {1:N0} (Autosaved)", cargo, payout), 5f);
            }
        }
    }
}
