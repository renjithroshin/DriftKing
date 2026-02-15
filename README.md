Drift King — Unity Prototype

Overview
- Engine: Unity (recommended 2020.3+ or later)
- Target: PC (Windows/macOS/Linux)
- Scope: Small single-player prototype with core drifting mechanics

Quick start
1. Open Unity and create a new 3D project.
2. Copy the `Assets/Scripts` folder from this repo into your Unity project's `Assets` folder.
3. In Unity create a plane (`GameObject -> 3D Object -> Plane`) as the track ground.
4. Create a car `GameObject` (e.g., a cube) and add a `Rigidbody` and a `BoxCollider`.
5. Attach `VehicleController` to the car and tweak public fields (acceleration, maxSpeed, etc.).
6. Add a Main Camera and place it behind the car; optionally attach a simple follow script.
7. Play and use `W/S` (or `Vertical`) to accelerate/brake, `A/D` (or `Horizontal`) to steer, hold `Left Shift` to drift.

Files added
- `Assets/Scripts/VehicleController.cs` — arcade-style vehicle controller with drifting support
- `Assets/Scripts/DriftController.cs` — computes drift intensity and score hooks
- `Assets/Scripts/SimpleAI.cs` — placeholder AI for future opponents

Notes
- These scripts are lightweight and require a `Rigidbody` on the car GameObject.
- To iterate on feel, tweak `acceleration`, `maxSpeed`, `steering`, `driftFactor`, and `gripFactor`.
- If you want, I can add a sample Unity scene, input mappings, or placeholder art next.