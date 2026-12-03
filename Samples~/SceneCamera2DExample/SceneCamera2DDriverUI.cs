using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using MUD.Modules.Cameras;

namespace MUD.Modules.Cameras.Samples.Orthographic2D
{
    [ExecuteAlways]
    public class SceneCamera2DDriverUI : MonoBehaviour
    {
        public enum DemoMode { Perspective3D, Orthographic2D, Switch2D3D }

        [SerializeField] DemoMode _mode = DemoMode.Perspective3D;
        [SerializeField] SceneCamera2DDriver _driver;
        [SerializeField] Transform _focusTarget3D;
        [SerializeField] Transform _focusTarget2D;

        TextMeshProUGUI _titleText;
        TextMeshProUGUI _descText;
        TextMeshProUGUI _statsText;
        RectTransform _controlsContent;
        GameObject _uiRoot;
        GameObject _content3D;
        GameObject _content2D;
        bool _cameraInitialized;

        // Radix Slate + Grass (light technical doc)
        static readonly Color Slate1 = new Color(0.984f, 0.988f, 0.992f, 1f);
        static readonly Color Slate2 = new Color(0.973f, 0.976f, 0.980f, 1f);
        static readonly Color Slate3 = new Color(0.945f, 0.953f, 0.961f, 1f);
        static readonly Color Slate4 = new Color(0.925f, 0.933f, 0.941f, 1f);
        static readonly Color Slate6 = new Color(0.875f, 0.890f, 0.902f, 1f);
        static readonly Color Slate11 = new Color(0.408f, 0.439f, 0.463f, 1f);
        static readonly Color Slate12 = new Color(0.067f, 0.094f, 0.110f, 1f);
        static readonly Color Grass3 = new Color(0.914f, 0.965f, 0.914f, 1f);
        static readonly Color Grass9 = new Color(0.275f, 0.655f, 0.345f, 1f);
        static readonly Color Grass11 = new Color(0.165f, 0.494f, 0.231f, 1f);
        static readonly Color White = Color.white;

                void OnEnable()
        {
            if (!gameObject.scene.isLoaded) return;
            EnsureDriver();
            EnsureContent();
            EnsureUI();
            ApplyMode();
            SyncContent();
            RefreshAll();
        }

        void OnDisable()
        {
            if (_uiRoot != null) { DestroyObj(_uiRoot); _uiRoot = null; }
        }

        void Start()
        {
            EnsureDriver();
            EnsureContent();
            EnsureUI();
            ApplyMode();
            SyncContent();
            RefreshAll();
        }

        void Update()
        {
            if (_driver == null) return;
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
                BuildControls();
            }
        }

                bool IsOrthographicActive() { return _mode == DemoMode.Orthographic2D || (_mode == DemoMode.Switch2D3D && _driver != null && _driver.IsOrthographicMode); }
        bool Use3DContent()
        {
            if (!IsOrthographicActive()) return true;
            var o = _driver != null ? _driver.GetOrthographicCamera() : null;
            return o != null && o.viewPlane == OrthographicCamera.ViewPlane.XZ;
        }

        bool DriverReady()
        {
            if (_driver == null) return false;
            var ctx = _driver.GetContext();
            return ctx != null && ctx.transform != null && ctx.camera != null;
        }

        void ApplyViewPlane(OrthographicCamera.ViewPlane plane)
        {
            if (!DriverReady()) return;
            var ctx = _driver.GetContext();
            if (plane == OrthographicCamera.ViewPlane.XY)
            {
                ctx.transform.position = new Vector3(0f, 0f, -10f);
                ctx.transform.rotation = Quaternion.identity;
                ctx.pitch = 0f; ctx.yaw = 0f;
                ctx.pivot = Vector3.zero;
                ctx.distance = 10f;
            }
            else
            {
                ctx.transform.position = new Vector3(0f, 10f, 0f);
                ctx.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                ctx.pitch = 90f; ctx.yaw = 0f;
                ctx.pivot = Vector3.zero;
                ctx.distance = 10f;
            }
            ctx.camera.orthographic = true;
            ctx.camera.orthographicSize = 5f;
            var o = _driver.GetOrthographicCamera();
            if (o != null) { o.viewPlane = plane; o.Store(ctx); }
        }

        void ApplyMode()
        {
            if (!DriverReady()) return;
            if (_mode == DemoMode.Perspective3D) _driver.SetOrthographicMode(false);
            else if (_mode == DemoMode.Orthographic2D) _driver.SetOrthographicMode(true);

            if (!_cameraInitialized)
            {
                _cameraInitialized = true;
                if (IsOrthographicActive())
                {
                    var ctx = _driver.GetContext();
                    ctx.transform.position = new Vector3(0f, 0f, -10f);
                    ctx.transform.rotation = Quaternion.identity;
                    ctx.pivot = Vector3.zero;
                    ctx.distance = 10f;
                    ctx.camera.orthographicSize = 5f;
                    _driver.Reconfigure();
                }
            }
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
            BuildControls();
            RefreshStats();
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
                default: return "";
            }
        }

        void EnsureDriver()
        {
            if (_driver != null) return;
            _driver = GetComponent<SceneCamera2DDriver>();
            if (_driver == null) _driver = FindObjectOfType<SceneCamera2DDriver>();
        }

                                void EnsureContent()
        {
            if (_content3D == null) _content3D = FindSceneObject("DemoContent3D");
            if (_content2D == null) _content2D = FindSceneObject("DemoContent2D");
            if (_focusTarget3D == null && _content3D != null)
            {
                var t = _content3D.transform.Find("Cube 1");
                if (t != null) _focusTarget3D = t;
            }
            if (_focusTarget2D == null && _content2D != null)
            {
                var t = _content2D.transform.Find("Sprite 2");
                if (t != null) _focusTarget2D = t;
            }
        }

        static GameObject FindSceneObject(string name)
        {
            var all = Resources.FindObjectsOfTypeAll<GameObject>();
            for (int i = 0; i < all.Length; i++)
            {
                var go = all[i];
                if (go != null && go.name == name && go.scene.IsValid()) return go;
            }
            return null;
        }

        static void DestroyAllNamed(string name)
        {
            var all = Resources.FindObjectsOfTypeAll<GameObject>();
            for (int i = 0; i < all.Length; i++)
            {
                var go = all[i];
                if (go == null || go.name != name) continue;
                if (!go.scene.IsValid()) continue;
                DestroyObj(go);
            }
        }


                        void EnsureUI()
        {
            DestroyAllNamed("SceneCameraDemoUI");
            _uiRoot = null;

            var canvasGO = new GameObject("SceneCameraDemoUI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _uiRoot = canvasGO;
            var canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasGO.GetComponent<RectTransform>();
            root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one; root.offsetMin = Vector2.zero; root.offsetMax = Vector2.zero;

            // Root HLG: left panel + middle (flex)
            var hlg = canvasGO.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(12, 12, 12, 12);
            hlg.spacing = 12;
            hlg.childAlignment = TextAnchor.UpperLeft;
            hlg.childControlWidth = true; hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = true;

            // Left panel
            var left = CreatePanel(root, "LeftPanel", Slate2);
            var leftLE = left.gameObject.AddComponent<LayoutElement>();
            leftLE.preferredWidth = 340; leftLE.flexibleWidth = 0; leftLE.flexibleHeight = 1;
            var leftVLG = left.gameObject.AddComponent<VerticalLayoutGroup>();
            leftVLG.padding = new RectOffset(14, 14, 14, 14); leftVLG.spacing = 8;
            leftVLG.childControlWidth = true; leftVLG.childControlHeight = true;
            leftVLG.childForceExpandWidth = true; leftVLG.childForceExpandHeight = false;

            _titleText = CreateText(left, "Title", ModeTitle(), 22, FontStyles.Bold, Slate12, TextAlignmentOptions.TopLeft);
            _titleText.gameObject.AddComponent<LayoutElement>().preferredHeight = 34;

            _descText = CreateText(left, "Desc", ModeDescription(), 14, FontStyles.Normal, Slate11, TextAlignmentOptions.TopLeft);
            _descText.enableWordWrapping = true;
            _descText.overflowMode = TextOverflowModes.Overflow;
            var descLE = _descText.gameObject.AddComponent<LayoutElement>();
            descLE.minHeight = 100; descLE.preferredHeight = 180; descLE.flexibleHeight = 0;

            var ctrlTitle = CreateText(left, "CtrlTitle", "Parameters", 15, FontStyles.Bold, Slate12, TextAlignmentOptions.Left);
            var ctrlTitleLE = ctrlTitle.gameObject.AddComponent<LayoutElement>();
            ctrlTitleLE.preferredHeight = 26; ctrlTitleLE.minHeight = 26;

            var ctrlScroll = CreateScroll(left, "CtrlScroll");
            var ctrlLE = ctrlScroll.scroll.gameObject.AddComponent<LayoutElement>();
            ctrlLE.flexibleHeight = 1; ctrlLE.minHeight = 180;
            ctrlScroll.scroll.gameObject.AddComponent<RectMask2D>();
            _controlsContent = ctrlScroll.content;

            _statsText = CreateText(left, "Stats", "", 12, FontStyles.Normal, Grass11, TextAlignmentOptions.TopLeft);
            _statsText.enableWordWrapping = true;
            var statsLE = _statsText.gameObject.AddComponent<LayoutElement>();
            statsLE.preferredHeight = 80; statsLE.minHeight = 60;

            // Middle spacer (transparent, shows scene)
            var middle = new GameObject("Middle", typeof(RectTransform), typeof(LayoutElement));
            middle.transform.SetParent(root, false);
            var midLE = middle.GetComponent<LayoutElement>();
            midLE.flexibleWidth = 1; midLE.flexibleHeight = 1;
        }

        void BuildControls()
        {
            if (_controlsContent == null || _driver == null) return;
            foreach (Transform c in _controlsContent) DestroyObj(c.gameObject);
            bool ortho = IsOrthographicActive();

            if (_mode == DemoMode.Switch2D3D)
                CreateEnumControl("Mode", new[] { "3D", "2D" }, () => _driver.IsOrthographicMode ? 1 : 0, v => { _driver.SetOrthographicMode(v == 1); SyncContent(); BuildControls(); });

            if (ortho)
            {
                var o = _driver.GetOrthographicCamera();
                if (o == null) return;
                CreateEnumControl("ViewPlane", new[] { "XY", "XZ" }, () => (int)o.viewPlane, v => { o.viewPlane = (OrthographicCamera.ViewPlane)v; ApplyViewPlane(o.viewPlane); SyncContent(); BuildControls(); });
                CreateEnumControl("Pan", new[] { "Off", "On" }, () => o.PanModule.enabled ? 1 : 0, v => { o.PanModule.enabled = v == 1; BuildControls(); });
                CreateEnumControl("Orbit", new[] { "Off", "On" }, () => o.OrbitModule.enabled ? 1 : 0, v => { o.OrbitModule.enabled = v == 1; BuildControls(); });
                CreateEnumControl("Zoom", new[] { "Off", "On" }, () => o.ZoomModule.enabled ? 1 : 0, v => { o.ZoomModule.enabled = v == 1; BuildControls(); });
                CreateEnumControl("Fly", new[] { "Off", "On" }, () => o.FlyingHammerModule.enabled ? 1 : 0, v => { o.FlyingHammerModule.enabled = v == 1; BuildControls(); });
                CreateFloatControl("PanSpeed", () => o.PanModule.speed, v => o.PanModule.speed = Mathf.Clamp(v, 0.1f, 5f), 0.1f);
                CreateFloatControl("ZoomStep", () => o.ZoomModule.fixedStep, v => o.ZoomModule.fixedStep = Mathf.Clamp(v, 0.1f, 20f), 0.5f);
                CreateEnumControl("ZoomMode", new[] { "Prop", "Fixed" }, () => (int)o.ZoomModule.mode, v => { o.ZoomModule.mode = (OrthographicCamera.Zoom.Mode)v; BuildControls(); });
                CreateEnumControl("Anchor", new[] { "Pivot", "Cursor" }, () => (int)o.ZoomModule.anchor, v => { o.ZoomModule.anchor = (OrthographicCamera.Zoom.Anchor)v; BuildControls(); });
                CreateFloatControl("FlySpeed", () => o.FlyingHammerModule.moveSpeed, v => o.FlyingHammerModule.moveSpeed = Mathf.Clamp(v, 0.5f, 30f), 0.5f);
                CreateFloatControl("FlyZoom", () => o.FlyingHammerModule.zoomStep, v => o.FlyingHammerModule.zoomStep = Mathf.Clamp(v, 1f, 50f), 1f);
            }
            else
            {
                var p = _driver.GetPerspectiveCamera();
                if (p == null) return;
                CreateEnumControl("Pan", new[] { "Off", "On" }, () => p.PanModule.enabled ? 1 : 0, v => { p.PanModule.enabled = v == 1; BuildControls(); });
                CreateEnumControl("Orbit", new[] { "Off", "On" }, () => p.OrbitModule.enabled ? 1 : 0, v => { p.OrbitModule.enabled = v == 1; BuildControls(); });
                CreateEnumControl("Zoom", new[] { "Off", "On" }, () => p.ZoomModule.enabled ? 1 : 0, v => { p.ZoomModule.enabled = v == 1; BuildControls(); });
                CreateEnumControl("Fly", new[] { "Off", "On" }, () => p.FlyingHammerModule.enabled ? 1 : 0, v => { p.FlyingHammerModule.enabled = v == 1; BuildControls(); });
                CreateFloatControl("OrbitSpd", () => p.OrbitModule.speed, v => p.OrbitModule.speed = Mathf.Clamp(v, 0.5f, 20f), 0.5f);
                CreateEnumControl("PitchClamp", new[] { "Off", "On" }, () => p.OrbitModule.clampPitch ? 1 : 0, v => { p.OrbitModule.clampPitch = v == 1; BuildControls(); });
                CreateFloatControl("ZoomSpd", () => p.ZoomModule.speed, v => p.ZoomModule.speed = Mathf.Clamp(v, 0.01f, 0.5f), 0.01f);
                CreateEnumControl("Anchor", new[] { "Pivot", "Cursor" }, () => (int)p.ZoomModule.anchor, v => { p.ZoomModule.anchor = (PerspectiveCamera.Zoom.Anchor)v; BuildControls(); });
                CreateFloatControl("FlySpeed", () => p.FlyingHammerModule.moveSpeed, v => p.FlyingHammerModule.moveSpeed = Mathf.Clamp(v, 0.5f, 30f), 0.5f);
                CreateEnumControl("Constraints", new[] { "Off", "On" }, () => p.ConstraintsModule.enabled ? 1 : 0, v => { p.ConstraintsModule.enabled = v == 1; BuildControls(); });
                CreateEnumControl("BaseElev", new[] { "Off", "On" }, () => p.ConstraintsModule.clampBaseElevation ? 1 : 0, v => { p.ConstraintsModule.clampBaseElevation = v == 1; BuildControls(); });
                CreateEnumControl("Collision", new[] { "Off", "On" }, () => p.ConstraintsModule.preventCollision ? 1 : 0, v => { p.ConstraintsModule.preventCollision = v == 1; BuildControls(); });
            }
            CreateEnumControl("Reset", new[] { "Reset" }, () => 0, v => { _driver.RestoreDefaults(); BuildControls(); });
        }

        void RefreshStats()
        {
            if (_statsText == null || _driver == null) return;
            bool ortho = IsOrthographicActive();
            var cam = _driver.GetComponent<Camera>();
            string mode = ortho ? "2D Orthographic" : "3D Perspective";
            string camInfo = cam == null ? "" : (ortho ? $"OrthoSize: {cam.orthographicSize:F2}" : $"FOV: {cam.fieldOfView:F0}  Dist: {GetDistance():F2}");
            _statsText.text = $"Mode: {mode}\\n{camInfo}";
        }
        float GetDistance() { var ctx = _driver?.GetContext(); return ctx == null ? 0f : ctx.distance; }

        // --- UI helpers ---
        void CreateFloatControl(string label, Func<float> get, Action<float> set, float step = 0.5f)
        {
            var row = CreateRow(label);
            CreateSmallButton(row, "-", () => { set(get() - step); BuildControls(); });
            CreateValueLabel(row, get().ToString("0.##"));
            CreateSmallButton(row, "+", () => { set(get() + step); BuildControls(); });
        }
        void CreateEnumControl(string label, string[] options, Func<int> get, Action<int> set)
        {
            var row = CreateRow(label);
            for (int i = 0; i < options.Length; i++)
            {
                int idx = i; bool sel = get() == idx;
                var btn = CreateSmallButton(row, options[i], () => set(idx));
                var img = btn.GetComponent<Image>();
                if (img != null) img.color = sel ? Grass9 : Slate3;
                var outline = btn.GetComponent<Outline>();
                if (outline != null) outline.effectColor = sel ? Grass9 : Slate6;
                var txt = btn.GetComponentInChildren<TextMeshProUGUI>();
                if (txt != null) txt.color = sel ? White : Slate12;
            }
        }
        RectTransform CreateRow(string label)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(LayoutElement), typeof(HorizontalLayoutGroup));
            go.transform.SetParent(_controlsContent, false);
            go.GetComponent<LayoutElement>().preferredHeight = 30;
            var hlg = go.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 4; hlg.childControlWidth = true; hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = true;
            hlg.padding = new RectOffset(2, 2, 2, 2);
            var lbl = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
            lbl.transform.SetParent(go.transform, false);
            lbl.GetComponent<LayoutElement>().preferredWidth = 72;
            var t = lbl.GetComponent<TextMeshProUGUI>();
            ApplyTmp(t); t.text = label; t.fontSize = 12; t.color = Slate11; t.alignment = TextAlignmentOptions.MidlineLeft;
            return go.GetComponent<RectTransform>();
        }
        Button CreateSmallButton(RectTransform parent, string text, Action onClick)
        {
            var go = new GameObject(text, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredWidth = Mathf.Max(34, text.Length * 10 + 12);
            go.GetComponent<LayoutElement>().preferredHeight = 26;
            var img = go.GetComponent<Image>(); img.color = Slate3;
            AddBorder(go, Slate6);
            var btn = go.GetComponent<Button>(); btn.targetGraphic = img;
            var colors = btn.colors; colors.normalColor = Slate3; colors.highlightedColor = Slate4; colors.selectedColor = Grass9; colors.pressedColor = Grass9; colors.fadeDuration = 0.05f; colors.colorMultiplier = 1f; btn.colors = colors;
            btn.onClick.AddListener(() => onClick());
            var txtGO = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGO.transform.SetParent(go.transform, false);
            var rt = txtGO.GetComponent<RectTransform>(); rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var txt = txtGO.GetComponent<TextMeshProUGUI>();
            ApplyTmp(txt); txt.text = text; txt.fontSize = 12; txt.color = Slate12; txt.alignment = TextAlignmentOptions.Center; txt.enableWordWrapping = false;
            return btn;
        }
        void CreateValueLabel(RectTransform parent, string value)
        {
            var go = new GameObject("Value", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().preferredWidth = 44;
            go.GetComponent<LayoutElement>().preferredHeight = 26;
            var t = go.GetComponent<TextMeshProUGUI>();
            ApplyTmp(t); t.text = value; t.fontSize = 13; t.color = Slate12; t.alignment = TextAlignmentOptions.Center;
        }
        static RectTransform CreatePanel(RectTransform parent, string name, Color color, bool border = true)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            if (border) AddBorder(go, Slate6);
            return go.GetComponent<RectTransform>();
        }
        static TextMeshProUGUI CreateText(RectTransform parent, string name, string text, float size, FontStyles style, Color color, TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<TextMeshProUGUI>();
            ApplyTmp(t); t.text = text; t.fontSize = size; t.fontStyle = style; t.color = color; t.alignment = align;
            t.enableWordWrapping = true;
            t.overflowMode = TextOverflowModes.Overflow;
            return t;
        }
        static void AddBorder(GameObject go, Color c)
        {
            var o = go.GetComponent<Outline>();
            if (o == null) o = go.AddComponent<Outline>();
            o.effectColor = c; o.effectDistance = new Vector2(1, -1); o.useGraphicAlpha = false;
        }
        static TMP_FontAsset _font;
        static void ApplyTmp(TextMeshProUGUI t)
        {
            if (_font == null) _font = TMP_Settings.defaultFontAsset;
            if (_font == null) _font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (_font != null) t.font = _font;
        }
        static (ScrollRect scroll, RectTransform content) CreateScroll(RectTransform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = new Color(0, 0, 0, 0);
            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
            viewport.transform.SetParent(go.transform, false);
            var vrt = viewport.GetComponent<RectTransform>();
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one; vrt.offsetMin = Vector2.zero; vrt.offsetMax = Vector2.zero;
            viewport.GetComponent<Image>().color = Color.white;
            var content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0, 1); crt.anchorMax = new Vector2(1, 1); crt.pivot = new Vector2(0.5f, 1); crt.offsetMin = Vector2.zero; crt.offsetMax = Vector2.zero;
            var vlg = content.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 4; vlg.childControlHeight = true; vlg.childControlWidth = true; vlg.childForceExpandHeight = false; vlg.childForceExpandWidth = true;
            vlg.padding = new RectOffset(4, 4, 4, 4);
            var csf = content.GetComponent<ContentSizeFitter>(); csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var sr = go.GetComponent<ScrollRect>();
            sr.viewport = vrt; sr.content = crt; sr.horizontal = false; sr.vertical = true;
            return (sr, crt);
        }
        static void DestroyObj(GameObject go)
        {
            if (go == null) return;
            if (Application.isPlaying) Destroy(go); else DestroyImmediate(go);
        }
    }
}
