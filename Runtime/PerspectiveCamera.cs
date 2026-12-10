
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    [Serializable]
    public partial class PerspectiveCamera
    {
        [SerializeField]
        protected Settings _defaultSettings;

        [SerializeField]
        protected Settings _settings;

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

        [SerializeField]
        protected Constraints _constraints;
        public Constraints constraints => _constraints;

        public bool HasSettings => _settings != null;

        public Settings GetSettings()
        {
            return _settings;
        }
        public void SetSettings(Settings settings)
        {
            _settings = settings;
        }

        public void Configure(Context context)
        {
            context.constraints = _constraints;
        }

        public void Process(Context context)
        {
            if (!valid)
            {
                return;
            }

            context.constraints = _constraints;

            _pan.Process(context);
            _orbit.Process(context);
            _zoom.Process(context);
            _flyingHammer.Process(context);
        }

        public void Store(Context context)
        {
            context.Store(_settings);
        }
        public void Restore(Context context)
        {
            context.Restore(_settings);
            ApplyPitchYaw(context);
        }
        public void RestoreDefaults(Context context)
        {
            context.Restore(_defaultSettings);
            ApplyPitchYaw(context);

            context.Store(_settings);

            Clear(context);
        }

        public static void ApplyPitchYaw(Context context)
        {
            var eulerAngles = context.transform.eulerAngles;
            if (eulerAngles.z > 90.0f && eulerAngles.z < 270.0f)
            {
                eulerAngles.x = 180.0f - eulerAngles.x;
                eulerAngles.y += 180.0f;
            }

            context.pitch = Mathf.DeltaAngle(0.0f, eulerAngles.x);
            context.yaw = Mathf.DeltaAngle(0.0f, eulerAngles.y);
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
