
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public class PerspectiveCameraDriver : CameraDriver
    {
        [SerializeField]
        protected PerspectiveCamera _perspective;

        [SerializeField]
        protected Focus _focus;

        protected override bool IsOrthographic => false;

        protected override void Configure(Context context)
        {
            base.Configure(context);

            _perspective.Configure(context);
            _perspective.Restore(context);

            // A restored snapshot must not change this driver's projection mode.
            ApplyProjection(context, _perspective.GetSettings());

            _perspective.valid = true;
        }
        protected override void Process(Context context)
        {
            _perspective.Process(context);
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
            _perspective.Clear(_context);
        }
        protected override void CancelFocus()
        {
            _focus.Cancel();
        }

        public override void RestoreDefaults()
        {
            _perspective.RestoreDefaults(_context);
            ApplyProjection(_context, _perspective.GetSettings());
            _focus.Cancel();
            ResetInput();
        }

        public PerspectiveCamera GetPerspectiveCamera()
        {
            return _perspective;
        }

        #region Focus
        public void FocusTo(Vector3 target)
        {
            _focus.FocusTo(_context, target);
        }
        public void FocusTo(Vector3 target, float distance)
        {
            _focus.FocusTo(_context, target, distance);
        }
        public void FocusTo(GameObject target)
        {
            _focus.FocusTo(_context, target);
        }
        public void FocusTo(Bounds target)
        {
            _focus.FocusTo(_context, target);
        }
        public void FocusTo(Transform target)
        {
            _focus.FocusTo(_context, target);
        }
        #endregion
    }
}
