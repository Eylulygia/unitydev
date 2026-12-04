# 3D Facial Sculpting Prototype · Unity

Prototype of an interactive **3D face-editing tool** for previewing aesthetic procedures. The user deforms a face mesh in real time with brush tools (for example lifting or flattening the nose), resets it to the original, and saves snapshots for before/after comparison.

This was the early technical prototype behind **Aesthetich**, a 3D medical simulation startup idea accepted to a Technopark pre-incubation program.

![Snapshot](Snapshot_2025-11-24_18-36-17.png)

## Features

- **Real-time mesh deformation:** vertices within the brush radius are moved by brush strength and falloff
- **Brush modes:** `Free`, `NoseLift`, `NoseFlatten`
- **Region limit:** the nose brushes only affect vertices inside a defined nose zone
- **Non-destructive editing:** works on a runtime copy of the mesh; the original vertices are kept for reset
- **Collider update:** the mesh collider is refreshed after each edit so raycasting stays accurate
- **Snapshots:** saves screenshots for before/after comparison

## Scripts

| Script | Role |
|---|---|
| `SculptManager.cs` | Brush logic, vertex deformation, nose-zone limiting, reset |
| `InputManager.cs` | Mouse input and raycasting onto the mesh |
| `SnapshotManager.cs` | Screenshot capture |

## Tech

Unity (URP) · C# · Unity Input System

## Run

Open the project folder in Unity Hub, load `Assets/Scenes/SampleScene.unity` and press **Play**.
