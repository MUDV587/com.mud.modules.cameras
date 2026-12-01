using MUD.Modules.Cameras;
using UnityEngine;
using UnityEngine.UI;

public class OrthographicCameraHotkeys : MonoBehaviour
{
    [SerializeField] protected OrthographicCameraDriver _driver;
    [SerializeField] protected Text _statusText;
    public Transform target;

    const string OnColor = "#5F9E72";
    const string OffColor = "#D97C7C";
    const string KeyColor = "#6E8B7B";
    const string NameColor = "#2F3E35";

    void Update()
    {
        if (_driver == null) return;
        var cam = _driver.GetOrthographicCamera();
        if (cam == null) return;

        if (Input.GetKeyDown(KeyCode.F)) _driver.FocusTo(target);
        if (Input.GetKeyDown(KeyCode.Alpha1)) cam.PanModule.enabled = !cam.PanModule.enabled;
        if (Input.GetKeyDown(KeyCode.Alpha2)) cam.OrbitModule.enabled = !cam.OrbitModule.enabled;
        if (Input.GetKeyDown(KeyCode.Alpha3)) cam.ZoomModule.enabled = !cam.ZoomModule.enabled;
        if (Input.GetKeyDown(KeyCode.Alpha4)) cam.FlyingHammerModule.enabled = !cam.FlyingHammerModule.enabled;

        RefreshStatus();
    }

    static string Line(bool on, string key, string name)
    {
        var color = on ? OnColor : OffColor;
        var state = on ? "On" : "Off";
        return $"<color={color}>●</color> <color={KeyColor}>[{key}]</color> <color={NameColor}>{name}</color>  <color={color}>{state}</color>";
    }

    public void RefreshStatus()
    {
        if (_statusText == null || _driver == null) return;
        var cam = _driver.GetOrthographicCamera();
        if (cam == null) return;
        _statusText.supportRichText = true;
        _statusText.text =
            "<b><color=#2F3E35>Camera Modules</color></b>\n<color=#8A9A90>Toggle with hotkeys</color>\n\n" +
            Line(cam.PanModule.enabled, "1", "Pan") + "\n" +
            Line(cam.OrbitModule.enabled, "2", "Orbit") + "\n" +
            Line(cam.ZoomModule.enabled, "3", "Zoom") + "\n" +
            Line(cam.FlyingHammerModule.enabled, "4", "FlyingHammer");
    }
}