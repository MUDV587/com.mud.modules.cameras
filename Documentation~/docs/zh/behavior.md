# 行为说明

## 纯逻辑控制器

`PerspectiveCamera` 与 `OrthographicCamera` 是可序列化的逻辑控制器，不自行驱动；由外部驱动器调用 `Configure`、`Process` 等方法。

## 正交 ViewPlane

`OrthographicCamera` 支持 `ViewPlane.XY` 与 `ViewPlane.XZ`：

- **XY**：纯 2D 正视图。Pan 锁 Z，Orbit/FlyingHammer 鼠标旋转为 Z-roll，FlyingHammer WASD 在屏幕平面移动，Q/E 调整正交尺寸。
- **XZ**：俯视图。Pan 锁 Y，Orbit/FlyingHammer 鼠标旋转为 yaw。

## Pivot 采样

3D 导航中，驱动器在鼠标按下时通过光标射线采样 pivot。若射线未命中，则保持当前工作距离。2D 导航不需要射线采样。

## 约束

`Constraints` 为 `PerspectiveCamera` 提供世界约束：

- `preventCollision` - 防止缩放/相机移动穿透碰撞体。

`OrthographicCamera` 会清空 `Context.constraints`，没有 Constraints 模块。

俯仰角限制在模块级配置（Orbit/FlyingHammer），不是全局配置。启用限制时使用阻尼回弹，而非硬夹紧。

## Focus

`Focus` 是可序列化内联配置，支持聚焦到点、Bounds、renderer/collider 包围盒、GameObject 或 Transform，并可为 2D 设置正交尺寸。

## 模块独立性

Pan、Orbit、Zoom、FlyingHammer 可独立启用/禁用。在组合 `SceneCameraSwitchDriver` 中，2D 与 3D 模块状态分别保存。