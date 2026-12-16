# Build Instructions

## Option A: Build Standalone Windows 64-bit Preview (No Unity Required)
Requires Visual Studio BuildTools (Roslyn `csc.exe`) or .NET Framework 4.8 on Windows:

```powershell
$csc = 'C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe'
& $csc /nologo /platform:x64 /target:winexe /optimize+ `
  /out:"Build\TNTruckSimulator_Preview.exe" `
  /reference:System.dll,System.Drawing.dll,System.Windows.Forms.dll,System.Web.Extensions.dll `
  PreviewClient\src\*.cs
```

Run via `Build\TNTruckSimulator_Preview.exe` or `Build\Launch_TN_Truck_Simulator.bat` (Smart App Control safe).

## Option B: Build Full Unity 6 LTS Standalone (`TNTruckSimulator.exe`)
1. Install **Unity Hub** and **Unity 6 LTS (`6000.0.32f1` or newer)** with **Windows Build Support (IL2CPP or Mono)**.
2. Open the project folder `tn-truck-simulator` in Unity Hub.
3. In the Unity menu bar, click **`TN Truck Sim -> Generate All Assets & Scenes`** to generate all 8 `TruckSpecSO` assets, 5 `CargoDefinitionSO` assets, and the 5 scenes (`Boot`, `MainMenu`, `Garage`, `TamilNaduWorld`, `MissionLocations`).
4. Click **`TN Truck Sim -> Build Windows 64-bit Demo`** (or run CLI: `Unity.exe -batchmode -quit -projectPath . -executeMethod TNTruckSim.Editor.BuildWindows64.Build`).
5. Output appears in `Build\TNTruckSimulator.exe` alongside `TNTruckSimulator_Data\` and `UnityPlayer.dll`.
