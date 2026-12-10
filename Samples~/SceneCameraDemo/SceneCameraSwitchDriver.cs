
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public class SceneCameraSwitchDriver : CameraDriver
    {
        [SerializeField]
        protected PerspectiveCamera _perspective;

        [SerializeField]
        protected OrthographicCamera _orthographic;

        [SerializeField]
        protected Focus _focus;

        [SerializeField]
        protected bool _orthographicMode = false;

        protected bool _modeApplied = false;

        protected override bool IsOrthographic => _orthographicMode;

        protected override void Configure(Context context)
        {
            base.Configure(context);

            _modeApplied = false;

            SetOrthographicMode(_orthographicMode);
            ApplyProjectionMode();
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
            _focus.Process(context);
        }
        protected override bool IsFocusing()
        {
            return _focus.enabled && _focus.IsFocusing;
        }
        protected override void ResetInputState()
        {
            if (_orthographicMode)
            {
                _orthographic.Clear(_context);
            }
            else
            {
                _perspective.Clear(_context);
            }
        }
        protected override void CancelFocus()
        {
            _focus.Cancel();
        }

        public bool IsOrthographicMode => _orthographicMode;

        public void SetOrthographicMode(bool orthographicMode)
        {
            if (_modeApplied && _orthographicMode == orthographicMode)
            {
                ApplyProjectionMode();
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

                _perspective.valid = false;
                _orthographic.valid = true;
            }
            else
            {
                _perspective.Restore(_context);

                _orthographic.valid = false;
                _perspective.valid = true;
            }

            _modeApplied = true;
            ApplyProjectionMode();
        }
        protected void ApplyProjectionMode()
        {
            _context.camera.orthographic = _orthographicMode;

            _perspective.GetSettings().orthographic = false;
            _orthographic.GetSettings().orthographic = true;
        }
        public void ReconfigureFromCurrent()
        {
            if (_orthographicMode)
            {
                _orthographic.Store(_context);
            }
            else
            {
                _perspective.Store(_context);
            }

            Configure(_context);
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
            if (_orthographicMode)
            {
                _orthographic.RestoreDefaults(_context);
            }
            else
            {
                _perspective.RestoreDefaults(_context);
            }

            ApplyProjectionMode();
            _focus.Cancel();
            ResetInput();
        }

        public PerspectiveCamera GetPerspectiveCamera() => _perspective;
        public OrthographicCamera GetOrthographicCamera() => _orthographic;

        #region Focus
        public void FocusTo(Vector3 target) => _focus.FocusTo(_context, target);
        public void FocusTo(Vector3 target, float distance) => _focus.FocusTo(_context, target, distance);
        public void FocusTo(GameObject target) => _focus.FocusTo(_context, target);
        public void FocusTo(Bounds target) => _focus.FocusTo(_context, target);
        public void FocusTo(Transform target) => _focus.FocusTo(_context, target);
        #endregion
    }
}
