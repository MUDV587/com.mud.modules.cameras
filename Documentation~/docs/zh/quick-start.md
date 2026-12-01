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

在正交 Camera 上添加 `OrthographicCameraDriver` 用于 2D 场景导航。

## 2D/3D 组合

使用 `SceneCameraDriver`（包含在 Scene Camera Demo 示例中）组合两种控制器并在运行时切换：

```csharp
sceneCameraDriver.SetOrthographicMode(true);  // 2D
sceneCameraDriver.SetOrthographicMode(false); // 3D
```

## 默认操作

| 输入 | 动作 |
|---|---|
| 左键拖拽 | 平移 |
| Alt + 右键 | 环绕 |
| 右键（WASD/QE） | 飞行漫游 |
| 滚轮 / Alt + 左键 | 缩放 |
| F | 聚焦目标 |
