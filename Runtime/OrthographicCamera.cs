
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    [Serializable]
    public partial class OrthographicCamera
    {
        public enum ViewPlane
        {
            XY = 0,
            XZ = 1,
        }

        [SerializeField]
        protected ViewPlane _viewPlane = ViewPlane.XY;

        public ViewPlane viewPlane
        {
            get { return _viewPlane; }
            set { _viewPlane = value; }
        }

        [SerializeField]
        protected Setting _settings;

        [NonSerialized]
        public bool Valid = false;

        [NonSerialized]
        protected bool _captured = false;

        [SerializeField]
        protected Pan _pan;

        [SerializeField]
        protected Orbit _orbit;

        [SerializeField]
        protected Zoom _zoom;

        [SerializeField]
        protected FlyingHammer _flyingHammer;

        public bool HasSettings
        {
            get
            {
                return _captured;
            }
        }

        public Setting GetSettings()
        {
            return _settings;
        }
        public void SetSettings(Setting settings)
        {
            _settings = settings;
            _captured = true;
        }

        public Pan PanModule
        {
            get
            {
                return _pan;
            }
        }
        public Orbit OrbitModule
        {
            get
            {
                return _orbit;
            }
        }
        public Zoom ZoomModule
        {
            get
            {
                return _zoom;
            }
        }
        public FlyingHammer FlyingHammerModule
        {
            get
            {
                return _flyingHammer;
            }
        }

        public void Configure(Context context)
        {
            EnsureModules();
        }
        public void EnsureCaptured(Context context)
        {
            if (_captured)
            {
                return;
            }

            _settings = new Setting();

            context.Store(ref _settings);

            _captured = true;
        }
        public void EnsureDefault()
        {
            if (_captured)
            {
                return;
            }

            _settings = DefaultSetting();

            _captured = true;
        }

        public void Process(Context context)
        {
            if (!Valid)
            {
                return;
            }

            _pan.Process(context, _viewPlane);
            _orbit.Process(context, _viewPlane);
            _zoom.Process(context);
            _flyingHammer.Process(context, _viewPlane);

            context.ApplyBaseElevation();
        }

        public void Store(Context context)
        {
            if (_settings == null)
            {
                _settings = new Setting();
            }

            context.Store(ref _settings);
            _settings.viewPlane = _viewPlane;

            _captured = true;
        }
        public void Restore(Context context)
        {
            EnsureCaptured(context);

            context.Restore(_settings);
            _viewPlane = _settings.viewPlane;

            context.ApplyPitchYaw();
        }
        public void RestoreDefaults(Context context)
        {
            var defaults = DefaultSetting();
            context.Restore(defaults);

            if (_settings == null)
            {
                _settings = new Setting();
            }

            context.Store(ref _settings);
            _settings.viewPlane = defaults.viewPlane;
            _viewPlane = defaults.viewPlane;

            _captured = true;
        }

        public static Setting DefaultSetting()
        {
            return new Setting()
            {
                position = new Vector3(0.0f, 0.0f, -10.0f),
                rotation = Vector3.zero,
                pivot = Vector3.zero,
                distance = 10.0f,
                orthographic = true,
                fieldOfView = 60.0f,
                orthographicSize = 10.0f,
                nearClipPlane = -500.0f,
                farClipPlane = 500.0f,
                viewPlane = ViewPlane.XY,
            };
        }

        protected void EnsureModules()
        {
            if (_pan == null)
            {
                _pan = new Pan();
            }
            if (_orbit == null)
            {
                _orbit = new Orbit();
            }
            if (_zoom == null)
            {
                _zoom = new Zoom();
            }
            if (_flyingHammer == null)
            {
                _flyingHammer = new FlyingHammer();
            }
        }
    }
}
