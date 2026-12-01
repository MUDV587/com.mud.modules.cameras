
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public class PerspectiveCameraDriver : CameraDriver
    {
        [SerializeField]
        protected PerspectiveCamera _perspective = new PerspectiveCamera();

        [SerializeField]
        protected Focus _focus;

        protected override bool IsOrthographic
        {
            get
            {
                return false;
            }
        }

        protected override void Awake()
        {
            if (_perspective == null)
            {
                _perspective = new PerspectiveCamera();
            }
            if (_focus == null)
            {
                _focus = new Focus();
            }

            base.Awake();
        }

        protected override void Configure(Context context)
        {
            _perspective.Configure(context);
            _perspective.EnsureCaptured(context);
            _perspective.Restore(context);

            _perspective.Valid = true;
        }
        protected override void Process(Context context)
        {
            _perspective.Process(context);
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

            _perspective.RestoreDefaults(_context);
        }

        public PerspectiveCamera GetPerspectiveCamera()
        {
            return _perspective;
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
