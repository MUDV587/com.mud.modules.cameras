
using UnityEngine;

namespace MUD.Modules.Cameras
{
    [RequireComponent(typeof(Camera))]
    public abstract class CameraDriver : MonoBehaviour
    {
        [SerializeField]
        protected Context _context;

        protected bool _inputValid = true;
        protected Rect _screen;

        protected abstract bool IsOrthographic
        {
            get;
        }

        protected virtual void Configure(Context context)
        {
        }
        protected abstract void Process(Context context);

        protected virtual void ProcessFocus(Context context)
        {
        }

        public abstract void RestoreDefaults();

        public Context GetContext()
        {
            return _context;
        }

        protected virtual void Awake()
        {
            EnsureContext();

            _context.camera.orthographic = IsOrthographic;

            _screen = new Rect(0.0f, 0.0f, Screen.width, Screen.height);

            Configure(_context);
        }

        protected virtual void LateUpdate()
        {
            ProcessFocus(_context);

            _screen.width = Screen.width;
            _screen.height = Screen.height;

            if (!_screen.Contains(Input.mousePosition))
            {
                Input.ResetInputAxes();

                if (!Input.GetMouseButton(0) &&
                    !Input.GetMouseButton(1) &&
                    !Input.GetMouseButton(2))
                {
                    _inputValid = true;
                }

                return;
            }

            if (Input.GetMouseButtonUp(0) ||
                Input.GetMouseButtonUp(1) ||
                Input.GetMouseButtonUp(2))
            {
                _inputValid = true;
            }
            else if (Input.GetMouseButtonDown(0) ||
                Input.GetMouseButtonDown(1) ||
                Input.GetMouseButtonDown(2))
            {
                _inputValid = !_context.IsPointerOverUI;

                if (_inputValid && !IsOrthographic)
                {
                    _context.SamplePivot(Input.mousePosition);
                }
            }

            if (!_inputValid)
            {
                return;
            }

            Process(_context);
        }

        public void Reconfigure()
        {
            EnsureContext();

            _context.camera.orthographic = IsOrthographic;

            Configure(_context);
        }

        protected void EnsureContext()
        {
            if (_context == null)
            {
                _context = new Context();
            }
            if (_context.camera == null)
            {
                _context.camera = GetComponent<Camera>();
            }
            if (_context.transform == null)
            {
                _context.transform = transform;
            }
            if (_context.distance <= 0.0f)
            {
                _context.SamplePivot();
            }
        }
    }
}
