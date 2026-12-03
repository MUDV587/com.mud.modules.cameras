# 快速开始

## 透视相机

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
    }
}
```

## 正交相机

在正交 Camera 上添加 `OrthographicCameraDriver` 用于 2D 场景导航。将 `viewPlane` 设置为 `XY`（纯 2D）或 `XZ`（俯视）。

## 2D/3D 组合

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