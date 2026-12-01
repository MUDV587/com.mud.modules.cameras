# MUD Cameras

[English](./README.md) | **简体中文**

Unity 场景相机导航包，提供透视/正交控制器、驱动器、聚焦与约束导航模式。

## 功能

- **双相机模式** - `PerspectiveCamera` 与 `OrthographicCamera` 逻辑控制器，由外部 `CameraDriver` 驱动。
- **模块化导航** - Pan、Orbit、Zoom、FlyingHammer、Focus 模块，每个模块可独立开关。
- **2D/3D 切换** - 同一相机可组合两种控制器并在运行时切换（见 `SceneCameraDriver` 示例）。
- **3D Pivot 采样** - 鼠标按下时进行光标射线采样；未命中时保持当前工作距离。
- **约束** - 可选基准高度限制与缩放碰撞防穿透；Orbit/FlyingHammer 各自独立的俯仰角限制与阻尼回弹。
- **Focus 聚焦** - 平滑聚焦到点、包围盒、GameObject 或 Transform；支持正交尺寸聚焦。

## 预览

### 3D Scene Camera

![3D Scene Camera](Documentation~/docs/images/demo-3d.png)

### 2D Scene Camera

![2D Scene Camera](Documentation~/docs/images/demo-2d.png)

### Scene Camera Demo

![Scene Camera Demo](Documentation~/docs/images/demo-scene-camera.png)

## 环境要求

- Unity **2022.3 LTS** 或更高版本。

## 安装

### Package Manager（Git URL）

1. 打开 **Window > Package Manager**。
2. 点击 **+**。
3. 选择 **Add package from git URL...**。
4. 输入：

```text
https://github.com/MUDV587/com.mud.modules.cameras.git#v0.1.0
```

### manifest.json

在 `Packages/manifest.json` 中添加：

```json
"com.mud.modules.cameras": "https://github.com/MUDV587/com.mud.modules.cameras.git#v0.1.0"
```

## 快速开始

### 透视相机

在 Camera 上添加 `PerspectiveCameraDriver`：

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

        camera.OrbitModule.clampPitch = true;
        camera.OrbitModule.minPitch = 0f;
        camera.OrbitModule.maxPitch = 90f;
    }
}
```

### 正交相机

在正交 Camera 上添加 `OrthographicCameraDriver` 用于 2D 场景导航。

### 2D/3D 组合

导入 **Scene Camera Demo** 示例，使用支持运行时模式切换的组合驱动。

## 行为说明

- **纯逻辑控制器**：`PerspectiveCamera` 和 `OrthographicCamera` 不自行驱动；由外部驱动器调用。
- **3D Pivot 采样**：鼠标按下时用光标射线采样 pivot；未命中则保持当前工作距离。
- **俯仰角限制**：Orbit 和 FlyingHammer 各自拥有独立的俯仰角限制配置。启用限制时使用阻尼回弹，而非硬夹紧。
- **约束**：世界约束（基准高度、防碰撞）通过 `Constraints` 共享；俯仰角限制为模块级配置。
- **Focus**：`Focus` 是可序列化内联配置，不是 ScriptableObject 资产。

## 示例

在 Package Manager 中导入示例：

- **Scene Camera Demo** - 2D/3D 组合场景相机驱动，支持运行时模式切换与 UI 控制。
- **Scene Camera 2D Example** - 正交 2D 场景相机示例。
- **Scene Camera 3D Example** - 透视 3D 场景相机示例。

## 文档

- **变更日志**: [CHANGELOG.md](./CHANGELOG.md)

## 许可证

MIT。见 [LICENSE](./LICENSE)。
