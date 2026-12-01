using MUD.Modules.Cameras;
using UnityEngine;
using UnityEngine.UI;

public class UISceneCamera : MonoBehaviour
{
    [SerializeField]
    protected SceneCameraDriver _sceneCamera;

    public Transform target;

    [SerializeField]
    protected Text _statusText;

    const string OnColor = "#5F9E72";
    const string OffColor = "#D97C7C";
    const string KeyColor = "#6E8B7B";
    const string NameColor = "#2F3E35";

    public void Update()
    {
        if (_sceneCamera == null)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            _sceneCamera.FocusTo(target);
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            _sceneCamera.Toggle();
        }

        if (Input.GetKeyDown(KeyCode.Alpha1)) TogglePan();
        if (Input.GetKeyDown(KeyCode.Alpha2)) ToggleOrbit();
        if (Input.GetKeyDown(KeyCode.Alpha3)) ToggleZoom();
        if (Input.GetKeyDown(KeyCode.Alpha4)) ToggleFlyingHammer();

        RefreshStatus();
    }

    void TogglePan()
    {
        var p = GetPerspective(); var o = GetOrthographic();
        if (_sceneCamera.IsOrthographicMode) { if (o != null) o.PanModule.enabled = !o.PanModule.enabled; }
        else { if (p != null) p.PanModule.enabled = !p.PanModule.enabled; }
    }
    void ToggleOrbit()
    {
        var p = GetPerspective(); var o = GetOrthographic();
        if (_sceneCamera.IsOrthographicMode) { if (o != null) o.OrbitModule.enabled = !o.OrbitModule.enabled; }
        else { if (p != null) p.OrbitModule.enabled = !p.OrbitModule.enabled; }
    }
    void ToggleZoom()
    {
        var p = GetPerspective(); var o = GetOrthographic();
        if (_sceneCamera.IsOrthographicMode) { if (o != null) o.ZoomModule.enabled = !o.ZoomModule.enabled; }
        else { if (p != null) p.ZoomModule.enabled = !p.ZoomModule.enabled; }
    }
    void ToggleFlyingHammer()
    {
        var p = GetPerspective(); var o = GetOrthographic();
        if (_sceneCamera.IsOrthographicMode) { if (o != null) o.FlyingHammerModule.enabled = !o.FlyingHammerModule.enabled; }
        else { if (p != null) p.FlyingHammerModule.enabled = !p.FlyingHammerModule.enabled; }
    }

    PerspectiveCamera GetPerspective() { return _sceneCamera != null ? _sceneCamera.GetPerspectiveCamera() : null; }
    OrthographicCamera GetOrthographic() { return _sceneCamera != null ? _sceneCamera.GetOrthographicCamera() : null; }

    static string Line(bool on, string key, string name)
    {
        var color = on ? OnColor : OffColor;
        var state = on ? "On" : "Off";
        return $"<color={color}>●</color> <color={KeyColor}>[{key}]</color> <color={NameColor}>{name}</color>  <color={color}>{state}</color>";
    }

    public void RefreshStatus()
    {
        if (_statusText == null || _sceneCamera == null) return;
        _statusText.supportRichText = true;

        if (_sceneCamera.IsOrthographicMode)
        {
            var o = GetOrthographic();
            if (o == null) return;
            _statusText.text =
                "<b><color=#2F3E35>Mode: 2D</color></b>\n<color=#8A9A90>Current camera modules</color>\n\n" +
                Line(o.PanModule.enabled, "1", "Pan") + "\n" +
                Line(o.OrbitModule.enabled, "2", "Orbit") + "\n" +
                Line(o.ZoomModule.enabled, "3", "Zoom") + "\n" +
                Line(o.FlyingHammerModule.enabled, "4", "FlyingHammer");
        }
        else
        {
            var p = GetPerspective();
            if (p == null) return;
            _statusText.text =
                "<b><color=#2F3E35>Mode: 3D</color></b>\n<color=#8A9A90>Current camera modules</color>\n\n" +
                Line(p.PanModule.enabled, "1", "Pan") + "\n" +
                Line(p.OrbitModule.enabled, "2", "Orbit") + "\n" +
                Line(p.ZoomModule.enabled, "3", "Zoom") + "\n" +
                Line(p.FlyingHammerModule.enabled, "4", "FlyingHammer");
        }
    }
}