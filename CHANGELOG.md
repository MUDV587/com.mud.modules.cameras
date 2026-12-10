# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.2.0] - 2026-12-10

### Added

- `FocusTo(Bounds)` on `Focus`, `PerspectiveCameraDriver`, `OrthographicCameraDriver`, and shipped samples.
- `Focus.Cancel()` and `Focus.IsFocusing`.
- `CameraDriver.context` property and `CameraDriver._autoConfigure` (Awake configures only when enabled).
- `CameraDriver.ApplyProjection` shared projection helper.
- `Context.mousePosition` as the single per-frame mouse source for navigation modules.
- `PerspectiveCamera.Zoom.Mode` with `Proportional` and `FixedStep`, plus `proportionalStep`, `fixedStep`, and `dragSensitivity`.
- Explicit Unity Physics, Unity UI, and UGUI package dependencies.
- Static, scene-authored demo UI in the shipped samples with persistent button bindings.

### Changed

- `Setting` renamed to `Settings`; `ViewPlane` is now a top-level type instead of `OrthographicCamera.ViewPlane`.
- `Valid` renamed to `valid`.
- Module accessors renamed: `PanModule` → `pan`, `OrbitModule` → `orbit`, `ZoomModule` → `zoom`, `FlyingHammerModule` → `flyingHammer`, `ConstraintsModule` → `constraints`.
- `PerspectiveCamera.Orbit` uses `Context.mousePosition` deltas; `speed` renamed to `sensitivity`.
- `PerspectiveCamera.Zoom` uses `Input.mouseScrollDelta`; `factor` and `scrollModifier` replaced by the shared zoom mode fields; default anchor is `Cursor`.
- `OrthographicCamera.Zoom` and `PerspectiveCamera.Zoom` use the same notch-based model and scroll source.
- `ApplyPitchYaw` moved from `Context` to each camera: `PerspectiveCamera.ApplyPitchYaw(Context)` and `OrthographicCamera.ApplyPitchYaw(Context, ViewPlane)`.
- `Context.Apply(bool)` → `Context.Apply()`.
- `Context.Store(ref Settings)` → `Context.Store(Settings)`.
- `ResetRuntimeState` / `ResetModuleRuntimeState` → `Clear`.
- `CameraDriver.GetContext()` → `context` property.
- `IsFocusActive` → `IsFocusing`.
- `CameraDriver` no longer creates `Context`, `Camera`, or `Transform`. `_context.camera`, `_context.transform`, `_settings`, `_defaultSettings`, modules, and `_focus` must be assigned in the Inspector or by code.
- `Context.Restore` applies settings directly instead of repairing invalid values.
- Camera defaults are inspector-configured through `_defaultSettings`; `DefaultSetting()` and `EnsureDefault()` removed.
- Orthographic Pan uses rendered camera height, a press threshold, and always locks movement to the active ViewPlane.
- Orthographic Orbit / FlyingHammer use fixed pitch per plane (0 for XY, 90 for XZ) and shared yaw state.
- `Settings.CopyTo(null)` now throws instead of silently doing nothing.

### Fixed

- Perspective Pan measures the actual world delta under the mouse instead of a bottom-left reference point.
- Focus takes priority over Pan / Orbit / Zoom / FlyingHammer while active.
- Scroll zoom is suppressed while the pointer is over UI.
- Zero zoom deltas no longer trigger clamping, cursor correction, or pivot pushing.
- Perspective Zoom cursor anchoring uses the hit-point plane when a cursor hit exists.
- Orthographic pan and drag zoom scale by rendered camera height instead of `Screen.height`.
- Orbit / FlyingHammer use world rotation instead of local rotation.
- Focus-to-bounds framing accounts for camera FOV and aspect.
- `RestoreDefaults` synchronizes pitch/yaw and clears transient module input.
- `RestoreDefaults` re-applies the driver projection mode.
- Orthographic navigation clears stale perspective constraints.

### Removed

- Base-elevation restriction and its API: `Constraints.clampBaseElevation`, `Context.baseElevation`, and `Context.ApplyBaseElevation*`.
- `PerspectiveCamera.Zoom.factor`, `scrollModifier`, and `CalculateSignedMouseDelta`.
- `PerspectiveCamera.Zoom.speed`.
- `CameraDriver.Reconfigure()`, `ReconfigureFromCurrent()`, and the `Recapture` hook.
- `PerspectiveCamera.EnsureCaptured()`, `OrthographicCamera.EnsureCaptured()`, and `EnsureDefault()`.
- `CameraDriver._inputValid`; use `ResetInput()` instead.
- Empty module `Configure` methods and no-op base-elevation calls.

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
