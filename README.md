# TN Truck Simulator – Roads of Tamil Nadu

> A standalone, **100% offline** Windows PC 3D Indian truck-driving simulator inspired by Tamil Nadu's highways, towns, coconut palm corridors, transport hubs, and colourful commercial lorries.

---

## Screenshots (Actual Runtime Captures)

| Main Menu | Highway Driving & HUD | 3D Garage & Customizer |
| :---: | :---: | :---: |
| ![Main Menu](docs/screenshots/main_menu.png) | ![Tamil Nadu Highway Driving](docs/screenshots/driving_highway.png) | ![3D Garage Customizer](docs/screenshots/garage_customizer.png) |

---

## Overview & Highlights

- **100% Offline Gameplay**: No internet connection, remote server, online authentication, or live map tiles required. All roads, 3D meshes, WAV audio, local music playback, and JSON saves run locally.
- **Dual-Ready Architecture**:
  1. **Complete Unity 6 LTS (`6000.0.32f1`) URP C# Project** (`Assets/`, `Packages/`, `ProjectSettings/`) with modular scripts across 18 namespaces, ScriptableObjects, procedural `.obj`/`.wav` assets, and one-click Editor scene/build automation.
  2. **Immediate Playable Windows 64-bit 3D Preview** (`Build/TNTruckSimulator_Preview.exe` + `Build/Launch_TN_Truck_Simulator.bat`) compiled with Roslyn C# + hardware-accelerated OpenGL (`opengl32.dll`) + WinMM audio (`winmm.dll`) so players can drive immediately without installing Unity.

---

## Tamil Nadu Open-World Map (13 Cities, 12 Connected Routes)

All 13 Tamil Nadu hubs form one continuous, connected drivable road graph with **left-hand Indian traffic conventions**, coconut palm rows, NH yellow/white milestones, mid-route toll plazas, red/orange petrol bunks, blue service garages, and green delivery bays.

### Cities

| City | Highway | Facilities | Landmark / Region |
| --- | --- | --- | --- |
| **Chennai** (`சென்னை`) | NH-48 | Garage, Petrol Bunk, Delivery Hub | Koyambedu Transport Hub |
| **Salem** (`சேலம்`) | NH-44 | Garage, Petrol Bunk, Delivery Hub | Five Roads Junction |
| **Erode** (`ஈரோடு`) | NH-544 | Petrol Bunk, Delivery Hub | Turmeric Market & Cauvery |
| **Tiruppur** (`திருப்பூர்`) | NH-544 | Petrol Bunk, Delivery Hub | Knitwear Export Zone |
| **Coimbatore** (`கோயம்புத்தூர்`) | NH-544 | Garage, Petrol Bunk, Delivery Hub | Avinashi L&T Bypass |
| **Ooty** (`ஊட்டி`) | NH-181 | Petrol Bunk, Delivery Hub | Nilgiri Ghat Climb (+28m elevation) |
| **Karur** (`கரூர்`) | NH-44 | Petrol Bunk, Delivery Hub | Amaravathi Bridge |
| **Tiruchirappalli** (`திருச்சி`) | NH-83 | Garage, Petrol Bunk, Delivery Hub | Cauvery Central Hub |
| **Thanjavur** (`தஞ்சாவூர்`) | NH-83 | Petrol Bunk, Delivery Hub | Delta Paddy Plains |
| **Dindigul** (`திண்டுக்கல்`) | NH-44 | Petrol Bunk, Delivery Hub | Rock Fort Bypass |
| **Madurai** (`மதுரை`) | NH-44 | Garage, Petrol Bunk, Delivery Hub | Mattuthavani Ring Road |
| **Tirunelveli** (`திருநெல்வேலி`) | NH-44 | Petrol Bunk, Delivery Hub | Windmill Corridor |
| **Kanyakumari** (`கன்னியாகுமரி`) | NH-44 | Garage, Petrol Bunk, Delivery Hub | Southern Coastal Terminal |

### Connected Highway Routes

| Route | Highway | Real Distance | Terrain Profile |
| --- | --- | --- | --- |
| Chennai ↔ Salem | NH-48 / NH-79 | 340 km | Four-lane NH & Plains |
| Salem ↔ Coimbatore | NH-544 | 165 km | Industrial Highway & Toll |
| Coimbatore ↔ Tiruppur | NH-544 | 52 km | Avinashi Textile Corridor |
| Coimbatore ↔ Ooty | NH-181 | 86 km | Nilgiri Ghat Mountain Curves |
| Salem ↔ Erode | NH-544 | 66 km | Cauvery Coconut Groves |
| Erode ↔ Karur | SH-83A | 64 km | State Highway & Rural Markets |
| Trichy ↔ Thanjavur | NH-83 | 58 km | Delta Paddy Fields |
| Madurai ↔ Dindigul | NH-44 | 65 km | Southern NH-44 & Toll Plaza |
| Madurai ↔ Tirunelveli | NH-44 | 160 km | Windmill Plains |
| Tirunelveli ↔ Kanyakumari | NH-44 | 85 km | Muppandal & Coastal End |
| Karur ↔ Dindigul | NH-83 | 74 km | Central Connector |
| Salem ↔ Trichy | NH-44 | 140 km | Namakkal Lorry Corridor |

---

## Authentic Indian Truck Fleet (8 Categories)

| Truck Model | Category | Axles | Empty Mass | Max Cargo | Price (INR) |
| --- | --- | --- | --- | --- | --- |
| **TN 1616 Goods Lorry** | Medium Goods Truck | 2 | 6,800 kg | 10,500 kg | Starter (Owned) |
| **TN 2518 Heavy Cargo** | Heavy Cargo Truck | 3 | 8,400 kg | 16,500 kg | Rs. 3,20,000 |
| **TN 3718 Multi-Axle** | Multi-Axle Lorry | 4 | 10,800 kg | 25,000 kg | Rs. 6,50,000 |
| **Chennai Port Container** | Container Truck | 4 | 11,500 kg | 28,000 kg | Rs. 8,20,000 |
| **Salem Steel Flatbed** | Flatbed Truck | 3 | 9,200 kg | 22,000 kg | Rs. 5,10,000 |
| **Karur Quarry Tipper** | Tipper Truck | 3 | 9,500 kg | 18,000 kg | Rs. 4,60,000 |
| **Cauvery Tanker Lorry** | Tanker Truck | 3 | 9,800 kg | 20,000 kg | Rs. 5,90,000 |
| **Kanyakumari Express** | Long-Distance Lorry | 4 | 10,500 kg | 24,000 kg | Rs. 9,50,000 |

---

## Key Gameplay Features

- **Physics & Cargo Weight**: Heavy cargo (rice bags, turmeric, hill vegetables, steel coils, cement, timber, textiles, machinery) measurably increases total mass, altering acceleration and stopping distance. Includes automatic & manual transmissions, clutch, diesel engine braking, air-brake pressure (`bar`), fuel burn, and collision condition tracking.
- **7 Camera Modes**: Follow, Driver Cockpit (right-hand drive with animated steering wheel), Dashboard, Front Exterior, Rear Exterior, Free Mouse-Orbit, and Trailer Camera.
- **3D Garage & Real-Time Customization**: Live rotatable 3D truck preview with cabin paint colors, front bumper variants, roof light bars, wheel rim styles, and functional engine/brake/tyre upgrades that alter driving performance.
- **Left-Hand Indian Traffic AI**: Cars, TNSTC blue buses, yellow auto-rickshaws, motorcycles, tractors, and lorries obeying left-hand driving lanes.
- **Day/Night & Monsoon Weather**: Dynamic sunrise-to-night cycle, Clear Sunny, Overcast, Monsoon Rain (falling rain streaks + reduced braking grip), and Morning Fog.
- **Offline Local Music Player**: Built-in synthesized Tamil highway folk instrumental loop (`tamil_highway_folk.wav`) plus folder import for your own local `.mp3` and `.wav` music tracks.
- **Reliable Local Save System**: JSON multi-slot saving (`slot_0.json`, `autosave.json`) with automatic `.bak` backup and corruption recovery.

---

## Quick Start (Play Immediately on Windows)

1. Navigate to `Build/`.
2. Double-click **`Launch_TN_Truck_Simulator.bat`** (automatically runs `TNTruckSimulator_Preview.exe`, or seamlessly launches via Windows PowerShell + OpenGL if Windows Smart App Control blocks unsigned local executables).
3. See [HOW_TO_RUN_AND_PLAY.md](HOW_TO_RUN_AND_PLAY.md) for full gameplay instructions.

### Controls Summary

| Key | Action | Key | Action |
| --- | --- | --- | --- |
| `W` / `Up` | Accelerate | `C` | Cycle 7 Cameras |
| `S` / `Down` | Brake | `H` | Dual-Tone Indian Horn |
| `A` / `D` | Steer Left / Right | `L` | Headlights |
| `Space` | Air-Brake Handbrake | `Q` / `F` | Left / Right Indicator |
| `R` | Reverse Gear | `K` | Windshield Wipers |
| `Shift` / `Ctrl` | Manual Shift Up / Down | `M` | Tamil Nadu Network Map |
| `E` | Refuel / Repair / Deliver | `N` | Next Music Track |
| `P` / `Esc` | Pause Menu | `F1` | Toggle HUD Quick Guide |

---

## Project Architecture

```text
tn-truck-simulator/
├── Assets/
│   ├── Audio/                 # Synthesized WAV SFX, rain ambience, and folk music loop
│   ├── Editor/                # Unity 6 Scene/Asset generator & Windows 64-bit build script
│   ├── Models/                # Procedural 3D .obj truck & Tamil Nadu scenery meshes
│   └── Scripts/               # Modular Unity C# scripts (18 namespaces)
│       ├── AI/                # PedestrianController
│       ├── Audio/             # TruckAudioController
│       ├── Cargo/             # CargoDefinitionSO
│       ├── Core/              # GameManager
│       ├── Customization/     # TruckCustomizationManager
│       ├── Economy/           # EconomyManager
│       ├── Garage/            # ServiceAndFuelStation
│       ├── Input/             # InputManager
│       ├── Map/               # TamilNaduMapDatabase
│       ├── Missions/          # MissionManager
│       ├── Music/             # LocalMusicPlayer
│       ├── Optimization/      # LODAndQualityManager
│       ├── Physics/           # TruckPhysicsController
│       ├── SaveSystem/        # SaveGameManager
│       ├── Traffic/           # LeftHandTrafficAI
│       ├── UI/                # DrivingHUDController
│       ├── Vehicles/          # TruckSpecSO, TruckCameraRig, TruckLightsAndWipers
│       ├── Weather/           # DayNightWeatherController
│       └── World/             # RoadNetworkBuilder
├── Build/                     # Playable Windows 64-bit preview & launcher + Audio/
├── Packages/                  # Unity 6 URP, InputSystem, uGUI, AI Navigation manifest
├── PreviewClient/src/         # Native Windows C# + OpenGL + WinMM 3D client source
├── ProjectSettings/           # Unity 6 project, tags/layers, quality presets, build scenes
├── Tests/                     # 14-test simulation suite & Unity script compile stub
├── tools/generate_assets.py   # Zero-dependency Python generator for .obj & .wav assets
└── docs/                      # Architecture, Physics, Map Design, Build Guide, Screenshots
```

---

## Building from Source

- **Playable Windows Preview (C# + OpenGL)**: See [docs/BUILD_INSTRUCTIONS.md](docs/BUILD_INSTRUCTIONS.md) Option A (compiles with Visual Studio Roslyn `csc.exe`, zero external packages).
- **Full Unity 6 LTS Standalone (`TNTruckSimulator.exe`)**: Open in Unity 6 (`6000.0.32f1`+), run **`TN Truck Sim -> Generate All Assets & Scenes`**, then **`TN Truck Sim -> Build Windows 64-bit Demo`**.

---

## System Requirements

- **Minimum**: Windows 10/11 (64-bit), Dual-Core CPU 2.0 GHz, 4 GB RAM, OpenGL 2.1 / DirectX 11 GPU, 250 MB free disk space.
- **Recommended**: Windows 10/11 (64-bit), Quad-Core CPU 2.8 GHz+, 8 GB RAM, Dedicated GPU (GTX 1050 / RX 560 or newer), 2 GB free disk space for Unity 6 Editor builds.

---

## Known Limitations

- Unity 6 Editor was not installed in the authoring environment, so the packaged Unity binary (`TNTruckSimulator.exe` + `UnityPlayer.dll` + `TNTruckSimulator_Data/`) requires exporting inside Unity 6 using `Assets/Editor/BuildWindows64.cs`. The included `Build/TNTruckSimulator_Preview.exe` and `Build/Launch_TN_Truck_Simulator.bat` provide an immediately playable native C# + OpenGL 3D build.
- The native OpenGL preview renders low-poly geometric primitives for broad hardware compatibility; procedural `.obj` meshes are provided in `Assets/Models/` for Unity import.
- Only one original synthesized instrumental track (`tamil_highway_folk.wav`) is bundled; players can import any local MP3/WAV folder offline.

---

## Documentation & Credits

- [HOW_TO_RUN_AND_PLAY.md](HOW_TO_RUN_AND_PLAY.md) | [DEMO_CONTROLS.md](DEMO_CONTROLS.md) | [GAME_FEATURES.md](GAME_FEATURES.md)
- [DEVELOPMENT_ROADMAP.md](DEVELOPMENT_ROADMAP.md) | [ASSET_CREDITS.md](ASSET_CREDITS.md) | [CHANGELOG.md](CHANGELOG.md) | [CONTRIBUTING.md](CONTRIBUTING.md)
- [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) | [docs/VEHICLE_PHYSICS.md](docs/VEHICLE_PHYSICS.md) | [docs/MAP_DESIGN.md](docs/MAP_DESIGN.md) | [docs/BUILD_INSTRUCTIONS.md](docs/BUILD_INSTRUCTIONS.md)

## License

Released under the **MIT License** — Copyright © 2026 `maniraja7806-afk`. See [LICENSE](LICENSE).
