# How to Run and Play – TN Truck Simulator

## 1. Minimum PC Requirements
- **OS**: Windows 10 or Windows 11 (64-bit)
- **Processor**: Intel Core i3 / AMD Ryzen 3 (2.0 GHz dual-core)
- **Memory**: 4 GB RAM
- **Graphics**: Integrated or dedicated GPU supporting OpenGL 2.1 / DirectX 11
- **Storage**: 250 MB free space (2 GB if opening the Unity 6 project)
- **Internet**: Not required (100% offline)

## 2. Recommended PC Requirements
- **OS**: Windows 11 (64-bit)
- **Processor**: Intel Core i5 / AMD Ryzen 5 (2.8 GHz+)
- **Memory**: 8 GB RAM
- **Graphics**: NVIDIA GTX 1050 / AMD Radeon RX 560 or newer

## 3. How to Extract the Game
If distributed as a `.zip` archive, right-click the archive and select **Extract All...** into any writable folder (for example `D:\Games\tn-truck-simulator`), keeping the `Build\`, `PreviewClient\`, and `Audio\` directories together.

## 4. Where the Game Executable Is Located
- **Direct 64-bit Executable**: `Build\TNTruckSimulator_Preview.exe`
- **Universal Windows Launcher (Smart App Control safe)**: `Build\Launch_TN_Truck_Simulator.bat`
- **Bundled Offline Audio**: `Build\Audio\`

## 5. How to Launch the Game
1. Open the `Build\` folder inside the project directory.
2. Double-click **`Launch_TN_Truck_Simulator.bat`** (automatically runs `TNTruckSimulator_Preview.exe`, or seamlessly launches via Windows PowerShell + OpenGL if Windows Smart App Control blocks unsigned local EXEs).
3. Wait 1–2 seconds for the 3D window **TN TRUCK SIMULATOR - Roads of Tamil Nadu** to appear.

## 6. How to Start a New Game
- From the **Main Menu**, click **New Career / Cargo Missions** to pick a Tamil Nadu route and load cargo, or click **Free Drive (Explore Tamil Nadu)** to drive immediately.
- Click **Continue Saved Game** on future launches to resume your last saved balance, truck, and customization.

## 7. How to Select a Truck
1. Click **Truck Garage & 3D Customization** on the Main Menu (or press `P` while driving and choose **Open Garage & Customize**).
2. Select any owned truck (starts with **TN 1616 Goods Lorry**) or purchase heavier 3-axle / 4-axle trucks using your earned INR balance.

## 8. How to Drive
- Hold **`W`** (or Up Arrow) to accelerate and **`S`** (or Down Arrow) to brake.
- Press **`A`** / **`D`** (or Left / Right Arrow) to steer. Keep to the **left lane** for authentic Tamil Nadu left-hand traffic!
- Press **`R`** at low speed to toggle **Reverse Gear**, and **`Space`** to toggle the **Air-Brake Handbrake**.
- Watch the bottom-right telemetry HUD for Speed, Gear, RPM, Fuel, Air-Brake pressure, and Condition.

## 9. How to Change Camera
- Press **`C`** while driving to cycle through all 7 camera views:
  1. Follow Camera
  2. Driver Cockpit Camera (Right-hand drive with rotating steering wheel)
  3. Dashboard Camera
  4. Front Exterior Camera
  5. Rear Exterior Camera
  6. Free Orbit Camera (hold Right Mouse Button and drag to look around)
  7. Trailer Camera

## 10. How to Refuel
1. Drive into any city hub and pull up near the **Red/Orange Petrol Bunk canopy** (`+20, +14` offset from city center).
2. When `[E] Refuel Diesel at <City> Petrol Bunk (Rs. 96/L)` appears at the bottom, press **`E`** to fill the tank.

## 11. How to Open the Garage
- From the Main Menu click **Truck Garage & 3D Customization**, or press **`P`** while driving and select **Open Garage & Customize**.
- To repair truck damage while on the road, drive beside any **Blue Service Station** at major cities (Chennai, Salem, Coimbatore, Trichy, Madurai, Kanyakumari) and press **`E`**.

## 12. How to Customize the Truck
1. Inside the Garage, drag with the mouse (or press `A`/`D`) to rotate the 3D truck preview.
2. Click cabin paint buttons (**TN Red**, **Peacock**, **Turmeric**, **Green**), **Cycle Front Bumper**, **Cycle Roof Lights**, **Cycle Wheel Rims**, or **Engine Lv. Upgrade**.
3. Every choice immediately updates the 3D truck model. Click **Save & Drive!** to persist and return to the highway.

## 13. How to Play Local Music
1. Press **`N`** while driving to immediately start or skip the built-in original Tamil highway folk instrumental track.
2. Or press **`P`** -> **Music Player**, click **Import Music Folder (MP3/WAV)**, choose any local folder on your PC containing `.mp3` or `.wav` files, and toggle **Play / Pause**, **Next Track**, **Shuffle**, or **Repeat**. Music keeps playing while you drive.

## 14. How to Save Progress
- Progress autosaves when exiting or completing deliveries to `Build\Saves\autosave.json` (with `.bak` backup).
- To manually save anytime while driving, press **`P`** and click **Save Progress (Slot 0)** (`Build\Saves\slot_0.json`).

## 15. How to Change Graphics Settings
- From the Main Menu click **Settings (Graphics / Traffic / Weather)**.
- Cycle **Graphics Preset** (`Low`, `Medium`, `High`, `Ultra`), **Transmission** (`Automatic` / `Manual`), **Weather Preset** (`Clear Sunny`, `Overcast`, `Monsoon Rain`, `Morning Fog`), **Traffic Density**, and **Time of Day**, then click **Save Settings & Back**.

## 16. Troubleshooting
- **Windows Smart App Control blocks `TNTruckSimulator_Preview.exe`**: Launch via **`Build\Launch_TN_Truck_Simulator.bat`**, which runs the exact same C# + OpenGL simulator cleanly through Windows PowerShell.
- **No sound when playing MP3s**: Ensure Windows Media / WinMM codecs are enabled and the file is standard `.mp3` or `.wav`. Built-in `.wav` audio is inside `Build\Audio\`.
- **Truck won't move**: Check that **Handbrake (`HB: ON`)** is released by pressing **`Space`**, and confirm **Fuel** is above `0.0 L`.
