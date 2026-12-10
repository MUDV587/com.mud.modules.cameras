# MUD Cameras

`MUD.Modules.Cameras` 是 Unity 场景相机导航包，提供透视/正交控制器、驱动器、聚焦与约束导航模式。

![Scene Camera Demo](../images/demo-scene-camera.png)

## 特性

- 透视与正交逻辑控制器，由外部驱动器驱动
- 模块化导航：Pan、Orbit、Zoom、FlyingHammer、Focus
- 正交 ViewPlane：XY（纯 2D，Z-roll）与 XZ（俯视，yaw）
- 同一相机运行时 2D/3D 模式切换
- 光标射线 Pivot 采样，未命中保持当前工作距离
- 透视碰撞约束与模块级俯仰角限制（阻尼回弹）
- 三个 Demo 示例，均带左侧参数面板

## 包信息

- **名称**: `com.mud.modules.cameras`
- **Unity**: 2022.3 LTS+
- **许可证**: MIT