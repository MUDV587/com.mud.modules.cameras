# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.1.1] - 2026-12-03

### Changed

- Updated documentation and refreshed demo screenshots for ViewPlane XY/XZ workflows.
- Demo UI components renamed to `SceneCamera2DDriverUI`, `SceneCamera3DDriverUI`, and `SceneCameraSwitchDriverUI`.

### Fixed

- Orthographic `ViewPlane` switching now persists correctly across reconfigure/restore.
- Orthographic XY mode: Orbit/FlyingHammer use Z-roll rotation; FlyingHammer movement stays on the XY plane and Q/E adjusts orthographic size.
- Demo content switches by mode: Perspective/XZ shows 3D content, XY shows 2D sprite content.

### Removed

- Removed `EnsureEventSystem()` fallback from demo UI scripts; EventSystem is expected in scene.

## [0.1.0] - 2026-11-30

### Added

- Initial package setup for `MUD.Modules.Cameras`.
- `PerspectiveCamera` and `OrthographicCamera` serializable logic controllers with Pan, Orbit, Zoom, FlyingHammer, and Focus modules.
- `CameraDriver`, `PerspectiveCameraDriver`, and `OrthographicCameraDriver` for driving camera controllers.
- Cursor-depth pivot sampling for 3D navigation with stable miss fallback.
- World constraints for perspective navigation: base-elevation clamp and zoom collision prevention.
- Independent Orbit/FlyingHammer pitch clamp settings with damping spring-back.
- Scene camera samples: combined demo, 2D example, and 3D example.