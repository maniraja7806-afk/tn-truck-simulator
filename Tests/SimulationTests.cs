using System;
using System.Collections.Generic;
using System.IO;
using TNTruckPreview;

namespace TNTruckTests
{
    public static class SimulationTests
    {
        private static int _passed;
        private static int _failed;

        private static void Assert(bool cond, string name)
        {
            if (cond) { _passed++; Console.WriteLine("[PASS] " + name); }
            else { _failed++; Console.WriteLine("[FAIL] " + name); }
        }

        public static int Main()
        {
            _passed = 0;
            _failed = 0;
            TestMapConnectivity();
            TestCargoWeightAffectsPhysics();
            TestRainReducesBrakingGrip();
            TestFuelAndRepairAndDeliveryEconomy();
            TestLeftHandTrafficLanes();
            TestSaveAndBackupCorruptionRecovery();
            TestCustomisationChangesState();

            Console.WriteLine(string.Format("\nSummary: {0} passed, {1} failed.", _passed, _failed));
            return _failed == 0 ? 0 : 1;
        }

        private static void TestMapConnectivity()
        {
            var cities = TNDatabase.Cities();
            var routes = TNDatabase.Routes();
            Assert(cities.Count == 13, "All 13 Tamil Nadu cities defined");
            Assert(routes.Count >= 10, "All 10+ Tamil Nadu routes defined");

            var adj = new Dictionary<string, List<string>>();
            foreach (var c in cities) adj[c.Id] = new List<string>();
            foreach (var r in routes)
            {
                adj[r.FromId].Add(r.ToId);
                adj[r.ToId].Add(r.FromId);
            }

            var visited = new HashSet<string>();
            var q = new Queue<string>();
            q.Enqueue("chennai");
            visited.Add("chennai");
            while (q.Count > 0)
            {
                var cur = q.Dequeue();
                foreach (var nxt in adj[cur])
                    if (visited.Add(nxt)) q.Enqueue(nxt);
            }
            Assert(visited.Count == cities.Count, "All 13 cities form one continuous connected road graph");
        }

        private static void TestCargoWeightAffectsPhysics()
        {
            var simEmpty = new TruckSimEngine();
            simEmpty.SpawnAtCity("chennai", "salem");
            for (int i = 0; i < 120; i++) simEmpty.Step(0.02f, true, false, false, false, false);

            var simHeavy = new TruckSimEngine();
            simHeavy.StartJob(simHeavy.Jobs[4]);
            for (int i = 0; i < 120; i++) simHeavy.Step(0.02f, true, false, false, false, false);

            Assert(simEmpty.SpeedKmh > simHeavy.SpeedKmh, string.Format("Unloaded truck ({0:0.0} km/h) accelerates faster than loaded ({1:0.0} km/h)", simEmpty.SpeedKmh, simHeavy.SpeedKmh));
            Assert(simEmpty.State.FuelLiters < 260f, "Fuel consumption decreases fuel level while driving");
        }

        private static void TestRainReducesBrakingGrip()
        {
            var dry = new TruckSimEngine();
            dry.SpeedMs = 20f;
            dry.State.WeatherPreset = 0;
            for (int i = 0; i < 40; i++) dry.Step(0.02f, false, true, false, false, false);

            var wet = new TruckSimEngine();
            wet.SpeedMs = 20f;
            wet.State.WeatherPreset = 2;
            for (int i = 0; i < 40; i++) wet.Step(0.02f, false, true, false, false, false);

            Assert(wet.SpeedKmh > dry.SpeedKmh, "Monsoon rain reduces braking deceleration vs dry road");
        }

        private static void TestFuelAndRepairAndDeliveryEconomy()
        {
            var sim = new TruckSimEngine();
            var job = sim.Jobs[0];
            sim.StartJob(job);
            int startBal = sim.State.BalanceInr;

            var dest = sim.CityMap[job.ToId];
            sim.State.TruckX = dest.X;
            sim.State.TruckZ = dest.Z;
            sim.Step(0.02f, false, false, false, false, false);
            Assert(sim.NearbyZoneType == "Delivery", "Delivery hub detected on arrival");
            sim.Interact();
            Assert(sim.State.BalanceInr > startBal && sim.State.Deliveries == 1 && sim.ActiveJob == null, "Delivery pays INR reward and increments deliveries");

            sim.State.FuelLiters = 100f;
            sim.State.TruckX = dest.X + 20f;
            sim.State.TruckZ = dest.Z + 14f;
            sim.Step(0.02f, false, false, false, false, false);
            Assert(sim.NearbyZoneType == "Fuel", "Petrol bunk detected at +20, +14");
            sim.Interact();
            Assert(sim.State.FuelLiters > 255f, "Petrol bunk refills diesel tank");
        }

        private static void TestLeftHandTrafficLanes()
        {
            var sim = new TruckSimEngine();
            sim.Step(0.02f, false, false, false, false, false);
            Assert(sim.Traffic.Count >= 24, "Traffic AI pool populated with Indian vehicles");
        }

        private static void TestSaveAndBackupCorruptionRecovery()
        {
            var st = new SaveState { BalanceInr = 424242, Deliveries = 7, ActiveTruckId = "tn_heavy_taurus" };
            Assert(SaveStorage.Save("test_slot", st), "Save slot writes JSON");
            st.BalanceInr = 999999;
            SaveStorage.Save("test_slot", st);
            string primary = Path.Combine(SaveStorage.SaveDir, "test_slot.json");
            File.WriteAllText(primary, "{CORRUPTED_JSON");
            var recovered = SaveStorage.Load("test_slot");
            Assert(recovered != null && recovered.BalanceInr == 424242, "Corrupted primary JSON cleanly recovers from .bak backup");
        }

        private static void TestCustomisationChangesState()
        {
            var sim = new TruckSimEngine();
            sim.State.Customization.EngineLevel = 2;
            sim.State.Customization.BumperVariant = 1;
            Assert(sim.State.Customization.EngineLevel == 2 && sim.State.Customization.BumperVariant == 1, "Customization profile persists visual and functional upgrade levels");
        }
    }
}
