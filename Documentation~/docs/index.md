# MUD Cameras

`MUD.Modules.Cameras` is a scene camera navigation package for Unity with perspective/orthographic controllers, drivers, focus, and constrained navigation modes.

![Scene Camera Demo](images/demo-scene-camera.png)

## Highlights

- Perspective and orthographic logic controllers driven by external drivers
- Modular navigation: Pan, Orbit, Zoom, FlyingHammer, Focus
- Orthographic ViewPlane: XY (pure 2D, Z-roll) and XZ (top-down, yaw)
- Runtime 2D/3D mode switching on one camera
- Cursor-ray pivot sampling with stable miss fallback
- World constraints (perspective collision) and per-module pitch clamp with damping spring-back
- Three demo samples with left parameter panels

## Package

- **Name**: `com.mud.modules.cameras`
- **Unity**: 2022.3 LTS+
- **License**: MIT