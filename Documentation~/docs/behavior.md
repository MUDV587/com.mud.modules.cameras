# Behavior

## Logic-Only Controllers

`PerspectiveCamera` and `OrthographicCamera` are serializable logic controllers. They do not self-drive; external drivers call `Configure`, `Process`, and related methods.

## Orthographic ViewPlane

`OrthographicCamera` supports `ViewPlane.XY` and `ViewPlane.XZ`:

- **XY**: pure 2D front view. Pan locks Z, Orbit/FlyingHammer mouse rotation applies Z-roll, FlyingHammer WASD moves on screen plane and Q/E changes orthographic size.
- **XZ**: top-down view. Pan locks Y, Orbit/FlyingHammer mouse rotation applies yaw.

## Pivot Sampling

For 3D navigation, the driver samples a pivot by cursor raycast on mouse down. If the ray misses, the current working distance is kept. 2D navigation does not require ray sampling.

## Constraints

`Constraints` provides shared world constraints for `PerspectiveCamera`:

- `preventCollision` - prevents zoom/camera movement from penetrating colliders.

`OrthographicCamera` clears `Context.constraints`; it has no Constraints module.

Pitch clamp is configured per module (Orbit/FlyingHammer), not globally. When clamped, pitch uses damping spring-back instead of hard snapping.

## Focus

`Focus` is a serializable inline configuration. It supports focusing to point, `Bounds`, renderer/collider bounds, GameObject, or Transform, and can set orthographic size for 2D.

## Module Independence

Pan, Orbit, Zoom, and FlyingHammer can be enabled/disabled independently. In the combined `SceneCameraSwitchDriver`, 2D and 3D module states are kept separately.