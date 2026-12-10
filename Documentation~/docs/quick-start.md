# Quick Start

## Inspector Setup

`CameraDriver` does not create references at runtime. In the Inspector assign:

- `_context.camera` - the `Camera` on the same GameObject.
- `_context.transform` - that camera's `Transform`.
- `_context.layerMask` - layers used by pivot sampling and collision.
- Controller `_settings` - the current camera snapshot.
- Controller `_defaultSettings` - the snapshot used by Reset.
- The controller modules (`_pan`, `_orbit`, `_zoom`, `_flyingHammer`, and Perspective `_constraints`).
- `_focus`.

Leave `_autoConfigure` enabled to configure in `Awake`, or disable it and call `Configure` yourself. Missing references throw a `NullReferenceException` instead of being created silently.

## Perspective Camera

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
        camera.constraints.enabled = true;
        camera.constraints.preventCollision = true;
    }
}
```

## Orthographic Camera

Add `OrthographicCameraDriver` to an orthographic Camera for 2D scene navigation. Set `viewPlane` to `XY` (pure 2D) or `XZ` (top-down).

## Combined 2D/3D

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