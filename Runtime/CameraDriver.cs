
using UnityEngine;

namespace MUD.Modules.Cameras
{
    [RequireComponent(typeof(Camera))]
    public abstract class CameraDriver : MonoBehaviour
    {
        [SerializeField]
        protected Context _context;
        public Context context
        {
            get { return _context; }
        }

        [SerializeField]
        protected bool _autoConfigure = true;

        private bool _mouseInsideRect;
        protected abstract bool IsOrthographic
        {
            get;
        }

        protected virtual void Configure(Context context)
        {
            CancelFocus();
        }
        protected void ApplyProjection(Context context, Settings settings)
        {
            context.camera.orthographic = IsOrthographic;
            settings.orthographic = IsOrthographic;
        }
        protected abstract void Process(Context context);

        protected virtual void ProcessFocus(Context context)
        {
        }

        public abstract void RestoreDefaults();

        protected virtual void Awake()
        {
            if (_autoConfigure)
            {
                Configure(_context);
            }
        }

        protected virtual void LateUpdate()
        {
            _context.mousePosition = Input.mousePosition;

            ProcessFocus(_context);
            var isFocusing = IsFocusing();

            var cameraRect = _context.camera.pixelRect;
            var mouseButtonValid = _context.mouseButtonValid;

            if (!cameraRect.Contains(_context.mousePosition))
            {
                _mouseInsideRect = false;

                for (int button = 0; button < 3; button++)
                {
                    mouseButtonValid[button] = false;
                }

                return;
            }

            if (!_mouseInsideRect)
            {
                _mouseInsideRect = true;
                ResetInputState();
            }

            var anyButtonHeld = false;
            var anyButtonValid = false;
            var validDownButton = -1;

            for (int button = 0; button < 3; button++)
            {
                var buttonDown = Input.GetMouseButtonDown(button);
                var buttonHeld = Input.GetMouseButton(button);

                anyButtonHeld |= buttonHeld;

                if (buttonDown)
                {
                    mouseButtonValid[button] = !_context.IsPointerOverUI;

                    if (mouseButtonValid[button] && validDownButton < 0)
                    {
                        validDownButton = button;
                    }
                }

                if (buttonHeld && mouseButtonValid[button])
                {
                    anyButtonValid = true;
                }
            }

            var inputValid = !anyButtonHeld || anyButtonValid;

            if (validDownButton >= 0 && !IsOrthographic && !isFocusing)
            {
                _context.SamplePivot(_context.mousePosition);
            }

            if (!inputValid || isFocusing)
            {
                return;
            }

            Process(_context);
        }
        protected virtual bool IsFocusing()
        {
            return false;
        }
        protected virtual void ResetInputState()
        {
        }
        protected void ResetInput()
        {
            var mouseButtonValid = _context.mouseButtonValid;
            for (int button = 0; button < mouseButtonValid.Length; button++)
            {
                mouseButtonValid[button] = true;
            }

            ResetInputState();
        }
        protected virtual void CancelFocus()
        {
        }
    }
}
