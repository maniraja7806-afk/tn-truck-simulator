using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace TNTruckSim.Music
{
    /// <summary>
    /// Offline local music player supporting folder import (WAV/OGG/MP3), playlists,
    /// shuffle, repeat, and warning-sound auto-ducking while driving.
    /// </summary>
    public class LocalMusicPlayer : MonoBehaviour
    {
        public static LocalMusicPlayer Instance { get; private set; }

        public AudioSource musicSource;
        public List<string> playlistPaths = new List<string>();
        public int CurrentIndex { get; private set; } = -1;
        public bool IsShuffle { get; set; }
        public bool IsRepeat { get; set; } = true;
        public float UserVolume { get; set; } = 0.65f;
        public bool AutoDuckOnWarning { get; set; } = true;

        public string CurrentTrackName =>
            (CurrentIndex >= 0 && CurrentIndex < playlistPaths.Count)
                ? Path.GetFileNameWithoutExtension(playlistPaths[CurrentIndex])
                : "No Track Loaded";

        private float _duckMultiplier = 1f;
        private readonly System.Random _rng = new System.Random();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            if (musicSource == null) musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = false;
        }

        public int ImportFolder(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath)) return 0;
            int added = 0;
            string[] exts = { "*.wav", "*.ogg", "*.mp3" };
            foreach (string ext in exts)
            {
                foreach (string file in Directory.GetFiles(folderPath, ext, SearchOption.TopDirectoryOnly))
                {
                    if (!playlistPaths.Contains(file))
                    {
                        playlistPaths.Add(file);
                        added++;
                    }
                }
            }
            return added;
        }

        public void AddTrackFile(string filePath)
        {
            if (File.Exists(filePath) && !playlistPaths.Contains(filePath))
                playlistPaths.Add(filePath);
        }

        public void PlayIndex(int index)
        {
            if (playlistPaths.Count == 0) return;
            CurrentIndex = ((index % playlistPaths.Count) + playlistPaths.Count) % playlistPaths.Count;
            StartCoroutine(LoadAndPlayCoroutine(playlistPaths[CurrentIndex]));
        }

        public void TogglePlayPause()
        {
            if (musicSource == null) return;
            if (musicSource.isPlaying) musicSource.Pause();
            else if (musicSource.clip != null) musicSource.UnPause();
            else if (playlistPaths.Count > 0) PlayIndex(Mathf.Max(0, CurrentIndex));
        }

        public void NextTrack()
        {
            if (playlistPaths.Count == 0) return;
            int next = IsShuffle ? _rng.Next(playlistPaths.Count) : (CurrentIndex + 1) % playlistPaths.Count;
            PlayIndex(next);
        }

        public void PreviousTrack()
        {
            if (playlistPaths.Count == 0) return;
            PlayIndex(CurrentIndex - 1);
        }

        public void TriggerWarningDuck(float seconds = 1.8f)
        {
            if (!AutoDuckOnWarning) return;
            StopCoroutine(nameof(DuckRoutine));
            StartCoroutine(DuckRoutine(seconds));
        }

        private IEnumerator DuckRoutine(float seconds)
        {
            _duckMultiplier = 0.28f;
            yield return new WaitForSecondsRealtime(seconds);
            _duckMultiplier = 1f;
        }

        private void Update()
        {
            if (musicSource == null) return;
            musicSource.volume = UserVolume * _duckMultiplier;
            if (musicSource.clip != null && !musicSource.isPlaying && musicSource.time == 0f && playlistPaths.Count > 0)
            {
                if (IsRepeat || CurrentIndex < playlistPaths.Count - 1) NextTrack();
            }
        }

        private IEnumerator LoadAndPlayCoroutine(string filePath)
        {
            AudioType audioType = AudioType.WAV;
            string ext = Path.GetExtension(filePath).ToLowerInvariant();
            if (ext == ".mp3") audioType = AudioType.MPEG;
            else if (ext == ".ogg") audioType = AudioType.OGGVORBIS;

            string uri = "file:///" + filePath.Replace("\\", "/");
            using (UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(uri, audioType))
            {
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success)
                {
                    AudioClip clip = DownloadHandlerAudioClip.GetContent(req);
                    musicSource.clip = clip;
                    musicSource.Play();
                }
            }
        }
    }
}
