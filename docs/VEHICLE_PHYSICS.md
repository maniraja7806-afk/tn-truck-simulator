# Vehicle Physics Design

## Mass & Cargo Load Coupling
- Total simulated truck mass is `emptyMassKg + cargoWeightKg`.
- In Unity (`TruckPhysicsController.cs`), `Rigidbody.mass` and `Rigidbody.centerOfMass` shift upward and rearward proportionally to loaded cargo capacity.
- In the standalone preview (`TruckSimEngine.cs`), acceleration and braking deceleration scale by `7500 / (emptyKg + cargoKg)`, making an 11.5-ton steel haul noticeably heavier to accelerate and stop than an empty 6.8-ton lorry.

## Drivetrain, Gears & Air Brakes
- **Transmission**: Supports Automatic (RPM-threshold shifting) and Manual (`Left Shift` / `Left Ctrl` with clutch gate `V`).
- **Engine Braking**: Diesel compression drag engages when off-throttle above idle cruising speeds.
- **Air Brake Pressure**: Service braking depletes air reservoir pressure (`8.5 bar` nominal), which recharges automatically while driving/idling.
- **Speed-Dependent Steering**: Maximum steering angle tapers smoothly from `32–34 deg` at parking speed down to `14 deg` at highway speed (`95+ km/h`).
- **Monsoon Rain Grip**: Rain lowers effective tyre friction stiffness (`0.78x` in preview, `1 - roadWetnessFactor * 0.28` in Unity) requiring earlier braking.
