
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MUD.Modules.Cameras.Samples.Orthographic2D
{
    public class SceneCamera2DDriverUI : MonoBehaviour
    {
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

        [SerializeField] SceneCamera2DDriver _driver;
        [SerializeField] Transform _focusTarget3D;
        [SerializeField] Transform _focusTarget2D;
        [SerializeField] GameObject _content3D;
        [SerializeField] GameObject _content2D;

        [SerializeField] TextMeshProUGUI _titleText;
        [SerializeField] TextMeshProUGUI _descText;
        [SerializeField] TextMeshProUGUI _statsText;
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
            if (!Input.GetKeyDown(KeyCode.F))
            {
                return;
            }

            var target = Use3DContent() ? _focusTarget3D : _focusTarget2D;
            if (target == null)
            {
                target = Use3DContent() ? _focusTarget2D : _focusTarget3D;
            }

            _driver.FocusTo(target);
        }

        bool Use3DContent()
        {
            return _driver.GetOrthographicCamera().viewPlane == ViewPlane.XZ;
        }

        void SyncContent()
        {
            bool use3D = Use3DContent();
            _content3D.SetActive(use3D);
            _content2D.SetActive(!use3D);
        }

        void RefreshAll()
        {
            _titleText.text = "2D Orthographic";
            _descText.text = "Orthographic 2D scene camera navigation.\n\nControls:\n- LMB Drag: Pan\n- Alt + RMB: Orbit\n- RMB: FlyingHammer (WASD move, Q/E zoom)\n- Scroll / Alt+LMB: Zoom\n- F: Focus target";

            RefreshControls();
            RefreshStats();
        }

        void RefreshControls()
        {
            foreach (var visual in _toggleVisuals)
            {
                int state = GetToggleState(visual.target);
                SetSelected(visual.off, state == 0);
                SetSelected(visual.on, state == 1);
            }

            foreach (var visual in _valueVisuals)
            {
                visual.value.text = GetValueText(visual.target);
            }
        }

        int GetToggleState(string target)
        {
            var o = _driver.GetOrthographicCamera();

            switch (target)
            {
                case "plane": return o.viewPlane == ViewPlane.XY ? 0 : 1;
                case "ortho.pan": return o.pan.enabled ? 1 : 0;
                case "ortho.orbit": return o.orbit.enabled ? 1 : 0;
                case "ortho.zoom": return o.zoom.enabled ? 1 : 0;
                case "ortho.fly": return o.flyingHammer.enabled ? 1 : 0;
                case "ortho.zoomMode": return (int)o.zoom.mode;
                case "ortho.anchor": return (int)o.zoom.anchor;
            }

            return 0;
        }

        string GetValueText(string target)
        {
            var o = _driver.GetOrthographicCamera();

            switch (target)
            {
                case "ortho.panSpeed": return o.pan.speed.ToString("0.##");
                case "ortho.zoomStep": return o.zoom.fixedStep.ToString("0.##");
                case "ortho.flySpeed": return o.flyingHammer.moveSpeed.ToString("0.##");
                case "ortho.flyZoom": return o.flyingHammer.zoomStep.ToString("0.##");
            }

            return string.Empty;
        }

        public void OnToggle(string target)
        {
            var o = _driver.GetOrthographicCamera();

            switch (target)
            {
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

            switch (target)
            {
                case "ortho.panSpeed": o.pan.speed = Mathf.Clamp(o.pan.speed + direction * 0.1f, 0.1f, 5f); break;
                case "ortho.zoomStep": o.zoom.fixedStep = Mathf.Clamp(o.zoom.fixedStep + direction * 0.5f, 0.1f, 20f); break;
                case "ortho.flySpeed": o.flyingHammer.moveSpeed = Mathf.Clamp(o.flyingHammer.moveSpeed + direction * 0.5f, 0.5f, 30f); break;
                case "ortho.flyZoom": o.flyingHammer.zoomStep = Mathf.Clamp(o.flyingHammer.zoomStep + direction, 1f, 50f); break;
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
            var cam = _driver.GetComponent<Camera>();
            var stats = $"Mode: 2D Orthographic\nOrthoSize: {cam.orthographicSize:F2}";
            if (_lastStats == stats)
            {
                return;
            }

            _lastStats = stats;
            _statsText.text = stats;
        }

        static void SetSelected(Button button, bool selected)
        {
            if (button == null)
            {
                return;
            }

            var image = button.GetComponent<Image>();
            if (image != null)
            {
                image.color = selected ? Grass9 : Slate3;
            }

            var outline = button.GetComponent<Outline>();
            if (outline != null)
            {
                outline.effectColor = selected ? Grass9 : Slate6;
            }

            var text = button.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                text.color = selected ? White : Slate12;
            }
        }
    }
}
