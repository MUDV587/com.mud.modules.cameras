# Behavior

## Logic-Only Controllers

`PerspectiveCamera` and `OrthographicCamera` are serializable logic controllers. They do not self-drive; external drivers call `Configure`, `Process`, and related methods.

## Pivot Sampling

For 3D navigation, the driver samples a pivot by cursor raycast on mouse down. If the ray misses, the current working distance is kept. 2D navigation does not require ray sampling.

## Constraints

`Constraints` provides shared world constraints:

- `clampBaseElevation` - keeps the camera above a base elevation.
- `preventCollision` - prevents zoom/camera movement from penetrating colliders.

Pitch clamp is configured per module (Orbit/FlyingHammer), not globally. When clamped, pitch uses damping spring-back instead of hard snapping.

## Focus

`Focus` is a serializable inline configuration. It supports focusing to point, bounds, GameObject, or Transform, and can set orthographic size for 2D.

## Module Independence

Pan, Orbit, Zoom, and FlyingHammer can be enabled/disabled independently. In the combined `SceneCameraDriver`, 2D and 3D module states are kept separately.
