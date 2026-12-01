# Quick Start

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
        camera.ConstraintsModule.enabled = true;
        camera.ConstraintsModule.clampBaseElevation = true;
        camera.ConstraintsModule.preventCollision = true;
    }
}
```

## Orthographic Camera

Add `OrthographicCameraDriver` to an orthographic Camera for 2D scene navigation.

## Combined 2D/3D

Use `SceneCameraDriver` (included in the Scene Camera Demo sample) to combine both controllers and switch at runtime:

```csharp
sceneCameraDriver.SetOrthographicMode(true);  // 2D
sceneCameraDriver.SetOrthographicMode(false); // 3D
```

## Default Controls

| Input | Action |
|---|---|
| LMB drag | Pan |
| Alt + RMB | Orbit |
| RMB (WASD/QE) | FlyingHammer |
| Scroll / Alt + LMB | Zoom |
| F | Focus target |
