# MUD Cameras

**English** | [简体中文](./README.zh-CN.md)

Scene camera navigation for Unity with perspective/orthographic controllers, drivers, focus, and constrained navigation modes.

## Features

- **Dual Camera Modes** - `PerspectiveCamera` and `OrthographicCamera` logic controllers, driven externally by `CameraDriver`.
- **Modular Navigation** - Pan, Orbit, Zoom, FlyingHammer, and Focus modules with per-module enable switches.
- **2D/3D Switching** - Combine both controllers on one camera and switch at runtime (see `SceneCameraDriver` sample).
- **3D Pivot Sampling** - Cursor raycast pivot sampling on mouse down; misses keep the current working distance.
- **Constraints** - Optional base-elevation clamp and zoom collision prevention, plus independent Orbit/FlyingHammer pitch clamp with damping spring-back.
- **Focus** - Smooth focus to point, bounds, GameObject, or Transform; supports orthographic size focus.

## Preview

### 3D Scene Camera

![3D Scene Camera](Documentation~/docs/images/demo-3d.png)

### 2D Scene Camera

![2D Scene Camera](Documentation~/docs/images/demo-2d.png)

### Scene Camera Demo

![Scene Camera Demo](Documentation~/docs/images/demo-scene-camera.png)

## Requirements

- Unity **2022.3 LTS** or newer.

## Installation

### Package Manager (Git URL)

1. Open **Window > Package Manager**.
2. Click **+**.
3. Choose **Add package from git URL...**.
4. Enter:

```text
https://github.com/MUDV587/com.mud.modules.cameras.git#v0.1.0
```

### manifest.json

Add this entry to `Packages/manifest.json`:

```json
"com.mud.modules.cameras": "https://github.com/MUDV587/com.mud.modules.cameras.git#v0.1.0"
```

## Quick Start

### Perspective Camera

Add `PerspectiveCameraDriver` to a Camera:

```csharp
using MUD.Modules.Cameras;
using UnityEngine;

public sealed class CameraExample : MonoBehaviour
{
    [SerializeField] private PerspectiveCameraDriver driver;

    private void Awake()
    {
        if (driver == null)
        {
            driver = GetComponent<PerspectiveCameraDriver>();
        }

        var camera = driver.GetPerspectiveCamera();
        camera.ConstraintsModule.enabled = true;
        camera.ConstraintsModule.clampBaseElevation = true;
        camera.ConstraintsModule.preventCollision = true;

        camera.OrbitModule.clampPitch = true;
        camera.OrbitModule.minPitch = 0f;
        camera.OrbitModule.maxPitch = 90f;
    }
}
```

### Orthographic Camera

Add `OrthographicCameraDriver` to an orthographic Camera for 2D scene navigation.

### Combined 2D/3D

Import the **Scene Camera Demo** sample for a combined 2D/3D driver with runtime mode switching.

## Behavior Notes

- **Logic-only controllers**: `PerspectiveCamera` and `OrthographicCamera` do not self-drive; external drivers call them.
- **3D pivot sampling**: On mouse down, a cursor ray samples a pivot; if it misses, the current working distance is kept.
- **Pitch clamp**: Orbit and FlyingHammer each have independent pitch clamp settings. When clamped, they use damping spring-back instead of hard snapping.
- **Constraints**: World constraints (base elevation, collision prevention) are shared through `Constraints`; pitch clamp is per-module.
- **Focus**: `Focus` is a serializable inline configuration, not a ScriptableObject asset.

## Samples

Import samples from Package Manager:

- **Scene Camera Demo** - Combined 2D/3D scene camera driver with runtime mode switching and UI controls.
- **Scene Camera 2D Example** - Orthographic 2D scene camera example.
- **Scene Camera 3D Example** - Perspective 3D scene camera example.

## Documentation

- **Changelog**: [CHANGELOG.md](./CHANGELOG.md)

## License

MIT. See [LICENSE](./LICENSE).
