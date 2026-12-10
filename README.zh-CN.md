# MUD Cameras

[English](./README.md) | **简体中文**

Unity 场景相机导航包，提供透视/正交控制器、驱动器、聚焦与约束导航模式。

## 功能

- **双相机模式** - `PerspectiveCamera` 与 `OrthographicCamera` 逻辑控制器，由外部 `CameraDriver` 驱动。
- **模块化导航** - Pan、Orbit、Zoom、FlyingHammer、Focus 模块，每个模块可独立开关。
- **2D/3D 切换** - 同一相机可组合两种控制器并在运行时切换（见 `SceneCameraSwitchDriver` 示例）。
- **正交 ViewPlane** - `XY` 纯 2D（Z-roll 环绕/飞行、锁 Z 平移）与 `XZ` 俯视（yaw 环绕/飞行、锁 Y 平移）；FlyingHammer 下 Q/E 调整正交尺寸。
- **3D Pivot 采样** - 鼠标按下时进行光标射线采样；未命中时保持当前工作距离。
- **约束** - 可选碰撞防穿透；Orbit/FlyingHammer 各自独立的俯仰角限制与阻尼回弹。
- **Focus 聚焦** - 平滑聚焦到点、Bounds、renderer/collider 包围盒、GameObject 或 Transform；支持正交尺寸聚焦。

## 预览

![Scene Camera Demo](Documentation~/docs/images/demo-scene-camera.png)

## 环境要求

- Unity **2022.3 LTS** 或更高版本。

## 环境要求

- Unity **2022.3 LTS** 或更高版本。
- 启用 **Legacy Input Manager**（Active Input Handling = Input Manager (Old) 或 Both）。包内读取 `UnityEngine.Input` 的鼠标按键、`KeyCode.Q/E`、`Input.mouseScrollDelta` 以及 `Horizontal` / `Vertical` 轴。
- Unity Physics、Unity UI / EventSystems 与 UGUI（已声明为 package 依赖）。
- 示例额外需要 TextMeshPro。

## 安装

### Package Manager（Git URL）

1. 打开 **Window > Package Manager**。
2. 点击 **+**。
3. 选择 **Add package from git URL...**。
4. 输入：

```text
https://github.com/MUDV587/com.mud.modules.cameras.git#v0.2.0
```

### manifest.json

在 `Packages/manifest.json` 中添加：

```json
"com.mud.modules.cameras": "https://github.com/MUDV587/com.mud.modules.cameras.git#v0.2.0"
```

## 快速开始

### Inspector 配置

`CameraDriver` 不会在运行时创建引用。请在 Inspector 中赋值：

- `_context.camera` - 同一 GameObject 上的 `Camera`
- `_context.transform` - 该相机的 `Transform`
- `_context.layerMask` - pivot 采样与碰撞使用的层
- 控制器的 `_settings` - 当前相机快照
- 控制器的 `_defaultSettings` - Reset 使用的快照
- 控制器模块（`_pan`、`_orbit`、`_zoom`、`_flyingHammer`，透视还有 `_constraints`）
- `_focus`

保留 `_autoConfigure` 会在 `Awake` 自动配置；取消勾选则由你手动调用 `Configure`。缺少引用会直接抛 `NullReferenceException`，不会静默创建。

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
        camera.constraints.enabled = true;
        camera.constraints.preventCollision = true;
    }
}
```

### 正交相机

在正交 Camera 上添加 `OrthographicCameraDriver`。将 `viewPlane` 设置为 `ViewPlane.XY`（纯 2D）或 `XZ`（俯视导航）。

### 2D/3D 组合

使用 `SceneCameraSwitchDriver`（包含在 Scene Camera Demo 示例中）组合两种控制器并在运行时切换：

```csharp
sceneCameraSwitchDriver.SetOrthographicMode(true);  // 2D
sceneCameraSwitchDriver.SetOrthographicMode(false); // 3D
```

## 默认操作

| 输入 | 动作 |
|---|---|
| 左键拖拽 | 平移 |
| Alt + 右键 | 环绕（XZ: yaw，XY: Z-roll） |
| 右键（WASD/QE） | 飞行漫游（XY: 屏幕移动 + Z-roll + Q/E 正交缩放；XZ: yaw + 移动 + Q/E 正交缩放） |
| 滚轮 / Alt + 左键 | 缩放 |
| F | 聚焦目标 |
| Tab | 切换 2D/3D（Switch Demo） |

## 示例

从 Package Manager 导入示例：

- **Scene Camera 3D Example** - 3D 透视相机示例，左侧参数面板（`SceneCamera3DDriver`、`SceneCamera3DDriverUI`）。
- **Scene Camera 2D Example** - 2D 正交相机示例，支持 ViewPlane XY/XZ 与左侧参数面板（`SceneCamera2DDriver`、`SceneCamera2DDriverUI`）。
- **Scene Camera Demo** - 2D/3D 组合示例，支持运行时切换、ViewPlane 与左侧参数面板（`SceneCameraSwitchDriver`、`SceneCameraSwitchDriverUI`）。

## 许可证

[MIT](./LICENSE)