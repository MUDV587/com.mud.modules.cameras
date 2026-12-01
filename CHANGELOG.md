# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.1.0] - 2026-11-30

### Added

- Initial package setup for `MUD.Modules.Cameras`.
- `PerspectiveCamera` and `OrthographicCamera` serializable logic controllers with Pan, Orbit, Zoom, FlyingHammer, and Focus modules.
- `CameraDriver`, `PerspectiveCameraDriver`, and `OrthographicCameraDriver` for driving camera controllers.
- Cursor-depth pivot sampling for 3D navigation with stable miss fallback.
- World constraints for perspective navigation: base-elevation clamp and zoom collision prevention.
- Independent Orbit/FlyingHammer pitch clamp settings with damping spring-back.
- Scene camera samples: combined demo, 2D example, and 3D example.
