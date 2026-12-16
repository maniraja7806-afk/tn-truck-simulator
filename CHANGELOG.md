# Changelog

## [0.1.0] – 2026-12-16
### Added
- Complete Unity 6 LTS (`6000.0.32f1`) URP modular C# project under `Assets/Scripts/`.
- Procedural offline 3D `.obj` truck & Tamil Nadu scenery assets and synthesized `.wav` sound/music assets (`tools/generate_assets.py`).
- Automated Unity Editor generators (`TNProjectGenerator.cs` and `BuildWindows64.cs`) for ScriptableObjects, 5 Unity scenes, and Windows 64-bit packaging.
- Standalone native Windows 64-bit C# + OpenGL 3D playable preview (`Build/TNTruckSimulator_Preview.exe` and `Build/Launch_TN_Truck_Simulator.bat`) with real-time driving, 7 camera modes, 13 Tamil Nadu cities, 10+ cargo jobs, 3D garage customizer, left-hand traffic AI, petrol bunks, service garages, offline MP3/WAV music player, and `.json`/`.bak` save system.
- Automated 14-test simulation verification suite (`Tests/SimulationTests.cs`).
