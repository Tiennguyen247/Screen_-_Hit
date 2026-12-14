# Screen Shake & Hit-Stop Simulator (Unity 2D)

A lightweight Unity 6 (URP 2D) simulator demonstrating two foundational **game-feel** techniques using built-in Unity APIs and zero external packages:

1. **Screen Shake (`ScreenShakeController`)** — Fading 2D camera offset around a locked local reference position with zero drift on repeated hits.
2. **Hit-Stop (`HitStopController`)** — Real-time `Time.timeScale` pause/slow-motion using `WaitForSecondsRealtime` that safely handles overlaps and restores the previous time scale (including non-`1.0` baselines).

## Tech Stack
- **Engine:** Unity 6 (URP 2D)
- **Language:** C# (`MonoBehaviour`, Coroutines, `UnityEngine.InputSystem`)
- **Packages:** Built-in Unity + Input System Package (no Cinemachine or third-party assets)

## Project Structure
```text
Assets/
├── Scenes/
│   └── MainScene.unity
└── Scripts/
    ├── Core/
    │   ├── SimulationController.cs   # Input & event routing
    │   └── SimulationDebugUI.cs      # Optional IMGUI test panel
    ├── Effects/
    │   ├── ScreenShakeController.cs  # Drift-free camera shake
    │   └── HitStopController.cs      # Unscaled-time hit-stop
    └── Gameplay/
        └── CombatTarget.cs           # Hit flash, counters, and reset