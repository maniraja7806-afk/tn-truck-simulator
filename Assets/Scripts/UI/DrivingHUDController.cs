using UnityEngine;
using TNTruckSim.Core;
using TNTruckSim.Economy;
using TNTruckSim.Garage;
using TNTruckSim.Input;
using TNTruckSim.Missions;
using TNTruckSim.Music;
using TNTruckSim.Physics;
using TNTruckSim.SaveSystem;

namespace TNTruckSim.UI
{
    /// <summary>
    /// Crisp, unobtrusive driving HUD, pause menu, map overlay, music mini-player, and first-play tutorial.
    /// </summary>
    public class DrivingHUDController : MonoBehaviour
    {
        public TruckPhysicsController truck;
        public ServiceAndFuelStation stationInteractor;
        public bool showMapOverlay;
        public bool showFirstPlayTutorial = true;

        private void Update()
        {
            if (InputManager.Instance == null) return;
            if (InputManager.Instance.GetDown(GameAction.Pause) && GameManager.Instance != null)
                GameManager.Instance.TogglePause();
            if (InputManager.Instance.GetDown(GameAction.Map))
                showMapOverlay = !showMapOverlay;
        }

        private void OnGUI()
        {
            if (truck == null) return;

            // Top-Left Mission & Economy Card
            GUILayout.BeginArea(new Rect(16, 16, 360, 145), GUI.skin.box);
            int balance = EconomyManager.Instance != null ? EconomyManager.Instance.BalanceInr : 150000;
            GUILayout.Label($"<b>TN TRUCK SIMULATOR</b>   |   Balance: Rs. {balance:N0}");
            if (MissionManager.Instance != null && MissionManager.Instance.CurrentMission != null && !MissionManager.Instance.CurrentMission.isCompleted)
            {
                var m = MissionManager.Instance.CurrentMission;
                GUILayout.Label($"Cargo: {m.cargoName} ({m.cargoWeightKg / 1000f:0.0} T)");
                GUILayout.Label($"Route: {m.fromCityId.ToUpper()} -> {m.toCityId.ToUpper()} ({m.distanceKm:0} km)");
                GUILayout.Label($"Reward: Rs. {m.baseRewardInr:N0}");
            }
            else
            {
                GUILayout.Label("Free Drive / Ready for Cargo Pickup");
            }
            GUILayout.EndArea();

            // Bottom-Right Telemetry Cluster
            GUILayout.BeginArea(new Rect(Screen.width - 280, Screen.height - 175, 264, 159), GUI.skin.box);
            string gearStr = truck.CurrentGear == -1 ? "R" : (truck.CurrentGear == 0 ? "N" : truck.CurrentGear.ToString());
            GUILayout.Label($"<b>{truck.SpeedKmh:0} km/h</b>   |   Gear: <b>{gearStr}</b>");
            GUILayout.Label($"RPM: {truck.EngineRpm:0}   |   Temp: {truck.EngineTemperatureC:0} C");
            GUILayout.Label($"Fuel: {truck.FuelLiters:0.0} L   |   Air Brake: {truck.AirBrakePressureBar:0.0} bar");
            GUILayout.Label($"Condition: Body {(truck.BodyCondition * 100f):0}% | Tyre {(truck.TyreCondition * 100f):0}%");
            GUILayout.Label($"Lights: {(truck.HeadlightsOn ? "ON" : "OFF")}  Handbrake: {(truck.HandbrakeEngaged ? "ON" : "OFF")}");
            GUILayout.EndArea();

            // Bottom-Left Mini Music Player
            if (LocalMusicPlayer.Instance != null)
            {
                GUILayout.BeginArea(new Rect(16, Screen.height - 96, 300, 80), GUI.skin.box);
                GUILayout.Label($"Music: {LocalMusicPlayer.Instance.CurrentTrackName}");
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Prev")) LocalMusicPlayer.Instance.PreviousTrack();
                if (GUILayout.Button("Play/Pause")) LocalMusicPlayer.Instance.TogglePlayPause();
                if (GUILayout.Button("Next")) LocalMusicPlayer.Instance.NextTrack();
                GUILayout.EndHorizontal();
                GUILayout.EndArea();
            }

            // Interaction Prompt
            if (stationInteractor != null && !string.IsNullOrEmpty(stationInteractor.ActivePrompt))
            {
                GUI.Box(new Rect(Screen.width * 0.5f - 170, Screen.height - 120, 340, 32), stationInteractor.ActivePrompt);
            }

            // First-Play Tutorial Banner
            if (showFirstPlayTutorial)
            {
                GUILayout.BeginArea(new Rect(Screen.width * 0.5f - 220, 16, 440, 96), GUI.skin.box);
                GUILayout.Label("<b>First Drive Quick Guide</b>: W/S Accelerate/Brake | A/D Steer | Space Handbrake | R Reverse | C Camera | H Horn | L Lights | M Map");
                if (GUILayout.Button("Dismiss Guide")) showFirstPlayTutorial = false;
                GUILayout.EndArea();
            }

            // Pause Overlay
            if (GameManager.Instance != null && GameManager.Instance.IsPaused)
            {
                GUILayout.BeginArea(new Rect(Screen.width * 0.5f - 140, Screen.height * 0.5f - 110, 280, 220), GUI.skin.box);
                GUILayout.Label("<b>PAUSED - TN TRUCK SIMULATOR</b>");
                if (GUILayout.Button("Resume Driving")) GameManager.Instance.SetPaused(false);
                if (GUILayout.Button("Save Progress")) SaveGameManager.Instance?.SaveSlot("slot_0");
                if (GUILayout.Button("Open Garage")) GameManager.Instance.LoadScene("Garage");
                if (GUILayout.Button("Main Menu")) GameManager.Instance.LoadScene("MainMenu");
                GUILayout.EndArea();
            }
        }
    }
}
