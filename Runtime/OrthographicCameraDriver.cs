
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public class OrthographicCameraDriver : CameraDriver
    {
        [SerializeField]
        protected OrthographicCamera _orthographic;

        [SerializeField]
        protected Focus _focus;

        protected override bool IsOrthographic => true;

        protected override void Configure(Context context)
        {
            base.Configure(context);

            _orthographic.Restore(context);

            // A restored snapshot must not change this driver's projection mode.
            ApplyProjection(context, _orthographic.GetSettings());

            _orthographic.valid = true;
        }
        protected override void Process(Context context)
        {
            _orthographic.Process(context);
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
            _orthographic.Clear(_context);
        }
        protected override void CancelFocus()
        {
            _focus.Cancel();
        }

        public override void RestoreDefaults()
        {
            _orthographic.RestoreDefaults(_context);
            ApplyProjection(_context, _orthographic.GetSettings());
            _focus.Cancel();
            ResetInput();
        }

        public OrthographicCamera GetOrthographicCamera()
        {
            return _orthographic;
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
