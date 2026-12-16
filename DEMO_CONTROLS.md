# Demo Controls – TN Truck Simulator

## Keyboard Controls

| Key | Action | Notes |
| --- | --- | --- |
| `W` / `Up Arrow` | Accelerate | Applies diesel engine torque |
| `S` / `Down Arrow` | Brake | Applies air-brake deceleration |
| `A` / `Left Arrow` | Steer Left | Speed-sensitive steering (also rotates 3D truck in Garage) |
| `D` / `Right Arrow` | Steer Right | Speed-sensitive steering (also rotates 3D truck in Garage) |
| `Space` | Handbrake | Toggles air-brake parking brake with release sound |
| `R` | Reverse Gear | Toggles Reverse (`R`) / Forward (`1`) below 10 km/h |
| `Left Shift` | Shift Up | Manual transmission mode only |
| `Left Ctrl` | Shift Down | Manual transmission mode only |
| `E` | Interact | Refuel at Petrol Bunk, Repair at Garage, or Unload Cargo |
| `H` | Horn | Dual-tone Indian lorry air horn |
| `L` | Headlights | Toggles front headlights |
| `Q` | Left Turn Indicator | Toggles left blinker |
| `F` | Right Turn Indicator | Toggles right blinker |
| `K` | Windshield Wipers | Toggles animated wipers (helpful in Monsoon Rain) |
| `C` | Change Camera | Cycles Follow, Cockpit, Dashboard, Front, Rear, Free Orbit, Trailer |
| `M` | Map | Opens Tamil Nadu 13-city highway network map |
| `N` | Next Music Track | Starts or skips to the next track in your offline playlist |
| `P` / `Esc` | Pause Menu | Opens Pause, Garage, Music, Save, and Main Menu options |
| `F1` | Toggle Quick Guide | Shows or hides the first-play HUD control banner |
| `Right Mouse Drag` | Orbit Camera | Rotates camera when in `FreeOrbit` mode |

## Controller Support (Unity 6 Build)

- **Left Stick**: Steering (`Horizontal`)
- **Right Trigger / Stick Up**: Accelerate (`Vertical +`)
- **Left Trigger / Stick Down**: Brake (`Vertical -`)
- Standard Unity Input axes are mapped in `Assets/Scripts/Input/InputManager.cs` and remappable via `InputManager.Rebind(...)`.
