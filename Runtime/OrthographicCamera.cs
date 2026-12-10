
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    [Serializable]
    public partial class OrthographicCamera
    {
        [SerializeField]
        protected Settings _defaultSettings;

        [SerializeField]
        protected Settings _settings;

        public ViewPlane viewPlane
        {
            get => _settings.viewPlane;
            set => _settings.viewPlane = value;
        }

        [NonSerialized]
        public bool valid = false;

        [SerializeField]
        protected Pan _pan;
        public Pan pan => _pan;

        [SerializeField]
        protected Orbit _orbit;
        public Orbit orbit => _orbit;

        [SerializeField]
        protected Zoom _zoom;
        public Zoom zoom => _zoom;

        [SerializeField]
        protected FlyingHammer _flyingHammer;
        public FlyingHammer flyingHammer => _flyingHammer;

        public bool HasSettings => _settings != null;

        public Settings GetSettings()
        {
            return _settings;
        }
        public void SetSettings(Settings settings)
        {
            _settings = settings;
        }

        public void Process(Context context)
        {
            if (!valid)
            {
                return;
            }

            // Orthographic navigation has no Constraints module; do not inherit a stale one.
            context.constraints = null;

            var plane = viewPlane;
            _pan.Process(context, plane);
            _orbit.Process(context, plane);
            _zoom.Process(context);
            _flyingHammer.Process(context, plane);
        }

        public void Store(Context context)
        {
            context.Store(_settings);
        }
        public void Restore(Context context)
        {
            context.Restore(_settings);
            ApplyPitchYaw(context, viewPlane);
        }
        public void RestoreDefaults(Context context)
        {
            _settings.viewPlane = _defaultSettings.viewPlane;
            context.Restore(_defaultSettings);
            ApplyPitchYaw(context, viewPlane);

            context.Store(_settings);

            Clear(context);
        }

        public static void ApplyPitchYaw(Context context, ViewPlane viewPlane)
        {
            var eulerAngles = context.transform.eulerAngles;
            if (viewPlane == ViewPlane.XY)
            {
                context.pitch = 0.0f;
                context.yaw = Mathf.DeltaAngle(0.0f, eulerAngles.z);
            }
            else
            {
                context.pitch = 90.0f;
                context.yaw = Mathf.DeltaAngle(0.0f, eulerAngles.y);
            }
        }
        public void Clear(Context context)
        {
            _pan.Clear(context);
            _orbit.Clear(context);
            _zoom.Clear(context);
            _flyingHammer.Clear(context);
        }
    }
}
