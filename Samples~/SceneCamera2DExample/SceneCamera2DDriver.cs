
using UnityEngine;

namespace MUD.Modules.Cameras.Samples.Orthographic2D
{
    public class SceneCamera2DDriver : CameraDriver
    {
        [SerializeField]
        protected PerspectiveCamera _perspective = new PerspectiveCamera();

        [SerializeField]
        protected OrthographicCamera _orthographic = new OrthographicCamera();

        [SerializeField]
        protected Focus _focus;

        [SerializeField]
        protected bool _orthographicMode = false;

        protected bool _modeApplied = false;

        protected override bool IsOrthographic
        {
            get
            {
                return _orthographicMode;
            }
        }

        protected override void Awake()
        {
#if IOC_ENABLED
            IOC.Register(this);
#endif
            if (_perspective == null)
            {
                _perspective = new PerspectiveCamera();
            }
            if (_orthographic == null)
            {
                _orthographic = new OrthographicCamera();
            }
            if (_focus == null)
            {
                _focus = new Focus();
            }

            base.Awake();
        }
        protected void OnDestroy()
        {
#if IOC_ENABLED
            IOC.Unregister(this);
#endif
        }

        protected override void Configure(Context context)
        {
            _perspective.Configure(context);
            _orthographic.Configure(context);

            if (_orthographicMode)
            {
                _perspective.EnsureDefault();
                _orthographic.EnsureCaptured(context);
            }
            else
            {
                _perspective.EnsureCaptured(context);
                _orthographic.EnsureDefault();
            }

            _modeApplied = false;

            SetOrthographicMode(_orthographicMode);
        }

        protected override void Process(Context context)
        {
            if (_orthographicMode)
            {
                _orthographic.Process(context);
            }
            else
            {
                _perspective.Process(context);
            }
        }
        protected override void ProcessFocus(Context context)
        {
            if (_focus != null)
            {
                _focus.Process(context);
            }
        }

        public bool IsOrthographicMode
        {
            get
            {
                return _orthographicMode;
            }
        }

        public void SetOrthographicMode(bool orthographicMode)
        {
            if (_context == null)
            {
                _orthographicMode = orthographicMode;

                return;
            }

            if (_modeApplied && _orthographicMode == orthographicMode)
            {
                return;
            }

            if (_modeApplied)
            {
                if (_orthographicMode)
                {
                    _orthographic.Store(_context);
                }
                else
                {
                    _perspective.Store(_context);
                }
            }

            _orthographicMode = orthographicMode;

            if (_orthographicMode)
            {
                _orthographic.Restore(_context);

                _perspective.Valid = false;
                _orthographic.Valid = true;
            }
            else
            {
                _perspective.Restore(_context);

                _orthographic.Valid = false;
                _perspective.Valid = true;
            }

            _modeApplied = true;
        }
        public void SwitchTo(bool orthographic)
        {
            SetOrthographicMode(orthographic);
        }
        public void Toggle()
        {
            SetOrthographicMode(!_orthographicMode);
        }

        public override void RestoreDefaults()
        {
            if (_context == null)
            {
                return;
            }

            if (_orthographicMode)
            {
                _orthographic.RestoreDefaults(_context);
            }
            else
            {
                _perspective.RestoreDefaults(_context);
            }
        }

        public PerspectiveCamera GetPerspectiveCamera()
        {
            return _perspective;
        }
        public OrthographicCamera GetOrthographicCamera()
        {
            return _orthographic;
        }
        public Focus GetFocus()
        {
            return _focus;
        }

        #region Focus
        public void FocusTo(Vector3 target)
        {
            if (_focus == null)
            {
                return;
            }

            _focus.FocusTo(_context, target);
        }
        public void FocusTo(Vector3 target, float distance)
        {
            if (_focus == null)
            {
                return;
            }

            _focus.FocusTo(_context, target, distance);
        }
        public void FocusTo(GameObject target)
        {
            if (_focus == null)
            {
                return;
            }

            _focus.FocusTo(_context, target);
        }
        public void FocusTo(Transform target)
        {
            if (_focus == null)
            {
                return;
            }

            _focus.FocusTo(_context, target);
        }
        #endregion
    }
}
