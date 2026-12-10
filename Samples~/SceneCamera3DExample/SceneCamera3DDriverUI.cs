
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MUD.Modules.Cameras.Samples.Perspective3D
{
    public class SceneCamera3DDriverUI : MonoBehaviour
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

        [SerializeField] SceneCamera3DDriver _driver;
        [SerializeField] Transform _focusTarget3D;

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
                _driver.FocusTo(_focusTarget3D);
            }
        }

        void RefreshAll()
        {
            _titleText.text = "3D Perspective";
            _descText.text = "Perspective 3D scene camera navigation.\n\nControls:\n- LMB Drag: Pan\n- Alt + RMB: Orbit\n- RMB: FlyingHammer (WASD/QE)\n- Scroll / Alt+LMB: Zoom\n- F: Focus target";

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
            var p = _driver.GetPerspectiveCamera();

            switch (target)
            {
                case "persp.pan": return p.pan.enabled ? 1 : 0;
                case "persp.orbit": return p.orbit.enabled ? 1 : 0;
                case "persp.zoom": return p.zoom.enabled ? 1 : 0;
                case "persp.fly": return p.flyingHammer.enabled ? 1 : 0;
                case "persp.pitchClamp": return p.orbit.clampPitch ? 1 : 0;
                case "persp.zoomMode": return (int)p.zoom.mode;
                case "persp.anchor": return (int)p.zoom.anchor;
                case "persp.constraints": return p.constraints.enabled ? 1 : 0;
                case "persp.collision": return p.constraints.preventCollision ? 1 : 0;
            }

            return 0;
        }

        string GetValueText(string target)
        {
            var p = _driver.GetPerspectiveCamera();

            switch (target)
            {
                case "persp.orbitSpeed": return p.orbit.sensitivity.ToString("0.##");
                case "persp.zoomStep": return p.zoom.proportionalStep.ToString("0.###");
                case "persp.flySpeed": return p.flyingHammer.moveSpeed.ToString("0.##");
            }

            return string.Empty;
        }

        public void OnToggle(string target)
        {
            var p = _driver.GetPerspectiveCamera();

            switch (target)
            {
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
                case "persp.zoomMode.prop": p.zoom.mode = PerspectiveCamera.Zoom.Mode.Proportional; break;
                case "persp.zoomMode.fixed": p.zoom.mode = PerspectiveCamera.Zoom.Mode.FixedStep; break;
                case "persp.anchor.pivot": p.zoom.anchor = PerspectiveCamera.Zoom.Anchor.Pivot; break;
                case "persp.anchor.cursor": p.zoom.anchor = PerspectiveCamera.Zoom.Anchor.Cursor; break;
                case "persp.constraints.off": p.constraints.enabled = false; break;
                case "persp.constraints.on": p.constraints.enabled = true; break;
                case "persp.collision.off": p.constraints.preventCollision = false; break;
                case "persp.collision.on": p.constraints.preventCollision = true; break;
                case "reset": _driver.RestoreDefaults(); break;
            }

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
            var p = _driver.GetPerspectiveCamera();

            switch (target)
            {
                case "persp.orbitSpeed": p.orbit.sensitivity = Mathf.Clamp(p.orbit.sensitivity + direction * 0.5f, 0.5f, 20f); break;
                case "persp.zoomStep": p.zoom.proportionalStep = Mathf.Clamp(p.zoom.proportionalStep + direction * 0.01f, 0.01f, 0.5f); break;
                case "persp.flySpeed": p.flyingHammer.moveSpeed = Mathf.Clamp(p.flyingHammer.moveSpeed + direction * 0.5f, 0.5f, 30f); break;
            }

            RefreshControls();
        }

        void RefreshStats()
        {
            var cam = _driver.GetComponent<Camera>();
            var stats = $"Mode: 3D Perspective\nFOV: {cam.fieldOfView:F0}  Dist: {_driver.context.distance:F2}";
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
