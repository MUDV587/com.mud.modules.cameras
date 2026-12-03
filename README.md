# MUD Cameras

**English** | [简体中文](./README.zh-CN.md)

Scene camera navigation for Unity with perspective/orthographic controllers, drivers, focus, and constrained navigation modes.

## Features

- **Dual Camera Modes** - `PerspectiveCamera` and `OrthographicCamera` logic controllers, driven externally by `CameraDriver`.
- **Modular Navigation** - Pan, Orbit, Zoom, FlyingHammer, and Focus modules with per-module enable switches.
- **2D/3D Switching** - Combine both controllers on one camera and switch at runtime (see `SceneCameraSwitchDriver` sample).
- **Orthographic ViewPlane** - `XY` pure 2D (Z-roll orbit/fly, Z-locked pan) and `XZ` top-down (yaw orbit/fly, Y-locked pan); Q/E zooms orthographic size in FlyingHammer.
- **3D Pivot Sampling** - Cursor raycast pivot sampling on mouse down; misses keep the current working distance.
- **Constraints** - Optional base-elevation clamp and zoom collision prevention, plus independent Orbit/FlyingHammer pitch clamp with damping spring-back.
- **Focus** - Smooth focus to point, bounds, GameObject, or Transform; supports orthographic size focus.

## Preview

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
https://github.com/MUDV587/com.mud.modules.cameras.git#v0.1.1
```

### manifest.json

Add to `Packages/manifest.json`:

```json
"com.mud.modules.cameras": "https://github.com/MUDV587/com.mud.modules.cameras.git#v0.1.1"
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
    }
}
```

### Orthographic Camera

Add `OrthographicCameraDriver` to an orthographic Camera. Set `viewPlane` to `OrthographicCamera.ViewPlane.XY` for pure 2D or `XZ` for top-down navigation.

### Combined 2D/3D

Use `SceneCameraSwitchDriver` (included in the Scene Camera Demo sample) to combine both controllers and switch at runtime:

```csharp
sceneCameraSwitchDriver.SetOrthographicMode(true);  // 2D
sceneCameraSwitchDriver.SetOrthographicMode(false); // 3D
```

## Default Controls

| Input | Action |
|---|---|
| LMB drag | Pan |
| Alt + RMB | Orbit (XZ: yaw, XY: Z-roll) |
| RMB (WASD/QE) | FlyingHammer (XY: screen move + Z-roll + Q/E ortho zoom; XZ: yaw + move + Q/E ortho zoom) |
| Scroll / Alt + LMB | Zoom |
| F | Focus target |
| Tab | Toggle 2D/3D (Switch Demo) |

## Samples

Import samples from Package Manager:

- **Scene Camera 3D Example** - Perspective 3D scene camera demo with left parameter panel (`SceneCamera3DDriver`, `SceneCamera3DDriverUI`).
- **Scene Camera 2D Example** - Orthographic 2D scene camera demo with ViewPlane XY/XZ and left parameter panel (`SceneCamera2DDriver`, `SceneCamera2DDriverUI`).
- **Scene Camera Demo** - Combined 2D/3D demo with runtime mode switching, ViewPlane, and left parameter panel (`SceneCameraSwitchDriver`, `SceneCameraSwitchDriverUI`).

## License

[MIT](./LICENSE)