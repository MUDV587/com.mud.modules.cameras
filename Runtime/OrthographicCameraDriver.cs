
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public class OrthographicCameraDriver : CameraDriver
    {
        [SerializeField]
        protected OrthographicCamera _orthographic = new OrthographicCamera();

        [SerializeField]
        protected Focus _focus;

        protected override bool IsOrthographic
        {
            get
            {
                return true;
            }
        }

        protected override void Awake()
        {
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

        protected override void Configure(Context context)
        {
            _orthographic.Configure(context);
            _orthographic.EnsureCaptured(context);
            _orthographic.Restore(context);

            _orthographic.Valid = true;
        }
        protected override void Process(Context context)
        {
            _orthographic.Process(context);
        }
        protected override void ProcessFocus(Context context)
        {
            if (_focus != null)
            {
                _focus.Process(context);
            }
        }

        public override void RestoreDefaults()
        {
            if (_context == null)
            {
                return;
            }

            _orthographic.RestoreDefaults(_context);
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
