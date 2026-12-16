# Architecture Overview

## Project Structure
- `Assets/Scripts/Core/`: `GameManager` (modes, pause state, scene routing).
- `Assets/Scripts/Input/`: `InputManager` (remappable keyboard & controller axes).
- `Assets/Scripts/Vehicles/` & `Physics/`: `TruckSpecSO` ScriptableObjects, `TruckPhysicsController` (`WheelCollider` + `Rigidbody` drivetrain, cargo mass, wet grip, air brakes), `TruckCameraRig` (7 views), `TruckLightsAndWipers`.
- `Assets/Scripts/Map/` & `World/`: `TamilNaduMapDatabase` (13 cities, 10+ routes) & `RoadNetworkBuilder` (continuous highways, left-hand dividers, palms, toll plazas, hubs).
- `Assets/Scripts/Traffic/` & `AI/`: `LeftHandTrafficAI` (pooled Indian traffic) & `PedestrianController` (roadside footpaths).
- `Assets/Scripts/Cargo/`, `Missions/`, `Economy/`, `Garage/`, `Customization/`: Career jobs, 3D visual cargo attachment, INR transactions with duplicate-purchase prevention, petrol bunks, repair stations, and live 3D truck customizer.
- `Assets/Scripts/Audio/`, `Music/`, `Weather/`, `SaveSystem/`, `UI/`, `Optimization/`: RPM audio, offline folder-import music player, sunrise-to-night weather, `.json`/`.bak` saves, driving HUD, and Low..Ultra LOD/quality tiers.
- `PreviewClient/src/`: Standalone Windows C# + OpenGL (`opengl32.dll`) + WinMM (`winmm.dll`) runtime matching the exact same Tamil Nadu map, truck catalog, physics model, customizer, and JSON save schema.
