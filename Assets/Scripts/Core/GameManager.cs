using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TNTruckSim.Core
{
    public enum GameModeType
    {
        Career,
        FreeDrive,
        CargoMission,
        ParkingChallenge,
        TimeChallenge
    }

    public enum TransmissionMode
    {
        Automatic,
        Manual
    }

    /// <summary>
    /// Persistent game session coordinator managing mode transitions, offline state, and global services.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Session State")]
        public GameModeType ActiveMode = GameModeType.Career;
        public TransmissionMode Transmission = TransmissionMode.Automatic;
        public string SelectedTruckId = "tn_medium_ashok";
        public string SelectedRouteId = "chennai_salem";
        public string ActiveSaveSlot = "slot_0";
        public bool IsPaused { get; private set; }

        public event Action<bool> OnPauseChanged;
        public event Action<GameModeType> OnGameModeChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.runInBackground = true;
        }

        public void SetGameMode(GameModeType mode)
        {
            ActiveMode = mode;
            OnGameModeChanged?.Invoke(mode);
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            OnPauseChanged?.Invoke(paused);
        }

        public void TogglePause() => SetPaused(!IsPaused);

        public void LoadScene(string sceneName)
        {
            SetPaused(false);
            SceneManager.LoadScene(sceneName);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
