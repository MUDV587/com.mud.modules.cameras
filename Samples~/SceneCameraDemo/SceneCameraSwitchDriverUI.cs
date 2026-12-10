
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MUD.Modules.Cameras.Samples
{
    public class SceneCameraSwitchDriverUI : MonoBehaviour
    {
        public enum DemoMode { Perspective3D, Orthographic2D, Switch2D3D }

        [Serializable]
        public struct ToggleVisual
        {
            public string target;
            public Button off;
            public Button on;
        }

        [Serializable]
        public struct ValueVisual
        {
            public string target;
            public TextMeshProUGUI value;
        }

        [SerializeField] DemoMode _mode = DemoMode.Perspective3D;
        [SerializeField] SceneCameraSwitchDriver _driver;
        [SerializeField] Transform _focusTarget3D;
        [SerializeField] Transform _focusTarget2D;
        [SerializeField] GameObject _content3D;
        [SerializeField] GameObject _content2D;

        [SerializeField] TextMeshProUGUI _titleText;
        [SerializeField] TextMeshProUGUI _descText;
        [SerializeField] TextMeshProUGUI _statsText;
        [SerializeField] GameObject _modeRow;
        [SerializeField] GameObject _orthoGroup;
        [SerializeField] GameObject _perspGroup;
        [SerializeField] ToggleVisual[] _toggleVisuals;
        [SerializeField] ValueVisual[] _valueVisuals;

        // Radix Slate + Grass (light technical doc)
        static readonly Color Slate3 = new Color(0.945f, 0.953f, 0.961f, 1f);
        static readonly Color Slate6 = new Color(0.875f, 0.890f, 0.902f, 1f);
        static readonly Color Slate12 = new Color(0.067f, 0.094f, 0.110f, 1f);
        static readonly Color Grass9 = new Color(0.275f, 0.655f, 0.345f, 1f);
        static readonly Color White = Color.white;

        string _lastStats;

        void OnEnable()
        {
            ApplyMode();
            SyncContent();
            RefreshAll();
        }

        void Update()
        {
            HandleHotkeys();
            RefreshStats();
        }

        void HandleHotkeys()
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                var target = Use3DContent() ? _focusTarget3D : _focusTarget2D;
                if (target == null) target = Use3DContent() ? _focusTarget2D : _focusTarget3D;
                _driver.FocusTo(target);
            }

            if (_mode == DemoMode.Switch2D3D && Input.GetKeyDown(KeyCode.Tab))
            {
                _driver.Toggle();
                SyncContent();
                RefreshAll();
            }
        }

        bool IsOrthographicActive()
        {
            return _mode == DemoMode.Orthographic2D ||
                (_mode == DemoMode.Switch2D3D && _driver.IsOrthographicMode);
        }

        bool Use3DContent()
        {
            if (!IsOrthographicActive()) return true;
            var o = _driver.GetOrthographicCamera();
            return o.viewPlane == ViewPlane.XZ;
        }

        void ApplyMode()
        {
            if (_mode == DemoMode.Perspective3D) _driver.SetOrthographicMode(false);
            else if (_mode == DemoMode.Orthographic2D) _driver.SetOrthographicMode(true);
        }

        void SyncContent()
        {
            bool use3D = Use3DContent();
            if (_content3D != null) _content3D.SetActive(use3D);
            if (_content2D != null) _content2D.SetActive(!use3D);
        }

        void RefreshAll()
        {
            if (_titleText != null) _titleText.text = ModeTitle();
            if (_descText != null) _descText.text = ModeDescription();

            RefreshControls();
            RefreshStats();
        }

        void RefreshControls()
        {
            if (_modeRow != null) _modeRow.SetActive(_mode == DemoMode.Switch2D3D);

            bool ortho = IsOrthographicActive();
            if (_orthoGroup != null) _orthoGroup.SetActive(ortho);
            if (_perspGroup != null) _perspGroup.SetActive(!ortho);

            if (_toggleVisuals != null)
            {
                foreach (var visual in _toggleVisuals)
                {
                    int state = GetToggleState(visual.target);
                    SetSelected(visual.off, state == 0);
                    SetSelected(visual.on, state == 1);
                }
            }

            if (_valueVisuals != null)
            {
                foreach (var visual in _valueVisuals)
                {
                    if (visual.value != null) visual.value.text = GetValueText(visual.target);
                }
            }
        }

        int GetToggleState(string target)
        {
            var o = _driver.GetOrthographicCamera();
            var p = _driver.GetPerspectiveCamera();

            switch (target)
            {
                case "mode": return _driver.IsOrthographicMode ? 1 : 0;
                case "plane": return o.viewPlane == ViewPlane.XY ? 0 : 1;
                case "ortho.pan": return o.pan.enabled ? 1 : 0;
                case "ortho.orbit": return o.orbit.enabled ? 1 : 0;
                case "ortho.zoom": return o.zoom.enabled ? 1 : 0;
                case "ortho.fly": return o.flyingHammer.enabled ? 1 : 0;
                case "ortho.zoomMode": return (int)o.zoom.mode;
                case "ortho.anchor": return (int)o.zoom.anchor;
                case "persp.pan": return p.pan.enabled ? 1 : 0;
                case "persp.orbit": return p.orbit.enabled ? 1 : 0;
                case "persp.zoom": return p.zoom.enabled ? 1 : 0;
                case "persp.fly": return p.flyingHammer.enabled ? 1 : 0;
                case "persp.pitchClamp": return p.orbit.clampPitch ? 1 : 0;
                case "persp.anchor": return (int)p.zoom.anchor;
                case "persp.zoomMode": return (int)p.zoom.mode;
                case "persp.constraints": return p.constraints.enabled ? 1 : 0;
                case "persp.collision": return p.constraints.preventCollision ? 1 : 0;
            }

            return 0;
        }

        string GetValueText(string target)
        {
            var o = _driver.GetOrthographicCamera();
            var p = _driver.GetPerspectiveCamera();

            switch (target)
            {
                case "ortho.panSpeed": return o.pan.speed.ToString("0.##");
                case "ortho.zoomStep": return o.zoom.fixedStep.ToString("0.##");
                case "ortho.flySpeed": return o.flyingHammer.moveSpeed.ToString("0.##");
                case "ortho.flyZoom": return o.flyingHammer.zoomStep.ToString("0.##");
                case "persp.orbitSpeed": return p.orbit.sensitivity.ToString("0.##");
                case "persp.zoomStep": return p.zoom.proportionalStep.ToString("0.###");
                case "persp.flySpeed": return p.flyingHammer.moveSpeed.ToString("0.##");
            }

            return string.Empty;
        }

        public void OnToggle(string target)
        {
            var o = _driver.GetOrthographicCamera();
            var p = _driver.GetPerspectiveCamera();

            switch (target)
            {
                case "mode.3d": _driver.SetOrthographicMode(false); break;
                case "mode.2d": _driver.SetOrthographicMode(true); break;
                case "plane.xy": SetPlane(ViewPlane.XY); break;
                case "plane.xz": SetPlane(ViewPlane.XZ); break;
                case "ortho.pan.off": o.pan.enabled = false; break;
                case "ortho.pan.on": o.pan.enabled = true; break;
                case "ortho.orbit.off": o.orbit.enabled = false; break;
                case "ortho.orbit.on": o.orbit.enabled = true; break;
                case "ortho.zoom.off": o.zoom.enabled = false; break;
                case "ortho.zoom.on": o.zoom.enabled = true; break;
                case "ortho.fly.off": o.flyingHammer.enabled = false; break;
                case "ortho.fly.on": o.flyingHammer.enabled = true; break;
                case "ortho.zoomMode.prop": o.zoom.mode = OrthographicCamera.Zoom.Mode.Proportional; break;
                case "ortho.zoomMode.fixed": o.zoom.mode = OrthographicCamera.Zoom.Mode.FixedStep; break;
                case "ortho.anchor.pivot": o.zoom.anchor = OrthographicCamera.Zoom.Anchor.Pivot; break;
                case "ortho.anchor.cursor": o.zoom.anchor = OrthographicCamera.Zoom.Anchor.Cursor; break;
                case "persp.pan.off": p.pan.enabled = false; break;
                case "persp.pan.on": p.pan.enabled = true; break;
                case "persp.orbit.off": p.orbit.enabled = false; break;
                case "persp.orbit.on": p.orbit.enabled = true; break;
                case "persp.zoom.off": p.zoom.enabled = false; break;
                case "persp.zoom.on": p.zoom.enabled = true; break;
                case "persp.fly.off": p.flyingHammer.enabled = false; break;
                case "persp.fly.on": p.flyingHammer.enabled = true; break;
                case "persp.pitchClamp.off": p.orbit.clampPitch = false; break;
                case "persp.pitchClamp.on": p.orbit.clampPitch = true; break;
                case "persp.anchor.pivot": p.zoom.anchor = PerspectiveCamera.Zoom.Anchor.Pivot; break;
                case "persp.anchor.cursor": p.zoom.anchor = PerspectiveCamera.Zoom.Anchor.Cursor; break;
                case "persp.zoomMode.prop": p.zoom.mode = PerspectiveCamera.Zoom.Mode.Proportional; break;
                case "persp.zoomMode.fixed": p.zoom.mode = PerspectiveCamera.Zoom.Mode.FixedStep; break;
                case "persp.constraints.off": p.constraints.enabled = false; break;
                case "persp.constraints.on": p.constraints.enabled = true; break;
                case "persp.collision.off": p.constraints.preventCollision = false; break;
                case "persp.collision.on": p.constraints.preventCollision = true; break;
                case "reset": _driver.RestoreDefaults(); break;
            }

            SyncContent();
            RefreshAll();
        }

        public void OnStepUp(string target)
        {
            Step(target, 1.0f);
        }

        public void OnStepDown(string target)
        {
            Step(target, -1.0f);
        }

        void Step(string target, float direction)
        {
            var o = _driver.GetOrthographicCamera();
            var p = _driver.GetPerspectiveCamera();

            switch (target)
            {
                case "ortho.panSpeed": o.pan.speed = Mathf.Clamp(o.pan.speed + direction * 0.1f, 0.1f, 5f); break;
                case "ortho.zoomStep": o.zoom.fixedStep = Mathf.Clamp(o.zoom.fixedStep + direction * 0.5f, 0.1f, 20f); break;
                case "ortho.flySpeed": o.flyingHammer.moveSpeed = Mathf.Clamp(o.flyingHammer.moveSpeed + direction * 0.5f, 0.5f, 30f); break;
                case "ortho.flyZoom": o.flyingHammer.zoomStep = Mathf.Clamp(o.flyingHammer.zoomStep + direction, 1f, 50f); break;
                case "persp.orbitSpeed": p.orbit.sensitivity = Mathf.Clamp(p.orbit.sensitivity + direction * 0.5f, 0.5f, 20f); break;
                case "persp.zoomStep": p.zoom.proportionalStep = Mathf.Clamp(p.zoom.proportionalStep + direction * 0.01f, 0.01f, 0.5f); break;
                case "persp.flySpeed": p.flyingHammer.moveSpeed = Mathf.Clamp(p.flyingHammer.moveSpeed + direction * 0.5f, 0.5f, 30f); break;
            }

            RefreshControls();
        }

        void SetPlane(ViewPlane plane)
        {
            var ctx = _driver.context;
            if (plane == ViewPlane.XY)
            {
                ctx.transform.position = new Vector3(0f, 0f, -10f);
                ctx.transform.rotation = Quaternion.identity;
                ctx.pitch = 0f;
                ctx.yaw = 0f;
                ctx.pivot = Vector3.zero;
                ctx.distance = 10f;
            }
            else
            {
                ctx.transform.position = new Vector3(0f, 10f, 0f);
                ctx.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                ctx.pitch = 90f;
                ctx.yaw = 0f;
                ctx.pivot = Vector3.zero;
                ctx.distance = 10f;
            }

            ctx.camera.orthographic = true;
            ctx.camera.orthographicSize = 5f;

            _driver.GetOrthographicCamera().viewPlane = plane;
            _driver.ReconfigureFromCurrent();
        }

        void RefreshStats()
        {
            if (_statsText == null) return;
            bool ortho = IsOrthographicActive();
            var cam = _driver.GetComponent<Camera>();
            string mode = ortho ? "2D Orthographic" : "3D Perspective";
            string camInfo = ortho ? $"OrthoSize: {cam.orthographicSize:F2}" : $"FOV: {cam.fieldOfView:F0}  Dist: {GetDistance():F2}";
            var stats = $"Mode: {mode}\n{camInfo}";
            if (_lastStats == stats) return;
            _lastStats = stats;
            _statsText.text = stats;
        }

        float GetDistance()
        {
            return _driver.context.distance;
        }

        static void SetSelected(Button button, bool selected)
        {
            if (button == null) return;
            var image = button.GetComponent<Image>();
            if (image != null) image.color = selected ? Grass9 : Slate3;
            var outline = button.GetComponent<Outline>();
            if (outline != null) outline.effectColor = selected ? Grass9 : Slate6;
            var text = button.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null) text.color = selected ? White : Slate12;
        }

        string ModeTitle()
        {
            switch (_mode)
            {
                case DemoMode.Perspective3D: return "3D Perspective";
                case DemoMode.Orthographic2D: return "2D Orthographic";
                case DemoMode.Switch2D3D: return "2D/3D Switch";
                default: return "Scene Camera";
            }
        }

        string ModeDescription()
        {
            switch (_mode)
            {
                case DemoMode.Perspective3D:
                    return "Perspective 3D scene camera navigation.\n\nControls:\n- LMB Drag: Pan\n- Alt + RMB: Orbit\n- RMB: FlyingHammer (WASD/QE)\n- Scroll / Alt+LMB: Zoom\n- F: Focus target";
                case DemoMode.Orthographic2D:
                    return "Orthographic 2D scene camera navigation.\n\nControls:\n- LMB Drag: Pan\n- Alt + RMB: Orbit\n- RMB: FlyingHammer (WASD move, Q/E zoom)\n- Scroll / Alt+LMB: Zoom\n- F: Focus target";
                case DemoMode.Switch2D3D:
                    return "Switch between 2D/3D on one camera. Module states are kept independently per mode.\n\nControls:\n- Tab: Switch 2D/3D\n- LMB Drag: Pan\n- Alt + RMB: Orbit\n- RMB: FlyingHammer\n- Scroll / Alt+LMB: Zoom\n- F: Focus";
                default:
                    return string.Empty;
            }
        }
    }
}
