
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public partial class PerspectiveCamera
    {
        [Serializable]
        public class Pan
        {
            public bool enabled = true;

            public float minEffectiveDistance = 0.1f;

            [NonSerialized]
            protected float _timeout = 0.0f;
            [NonSerialized]
            protected float _threshold = 0.1f;

            [NonSerialized]
            protected Vector3 _lastMousePosition;

            public void Clear(Context context)
            {
                _timeout = 0.0f;
                _lastMousePosition = context.mousePosition;
            }
            public void Process(Context context)
            {
                if (!enabled)
                {
                    return;
                }

                var leftButtonValid = context.IsMouseButtonValid(0);

                if (Input.GetMouseButtonDown(0) && leftButtonValid)
                {
                    _timeout = Time.realtimeSinceStartup + _threshold;

                    _lastMousePosition = context.mousePosition;
                }
                else if (Input.GetMouseButtonUp(0))
                {
                    _timeout = 0;
                }
                else if (Input.GetMouseButton(0) && leftButtonValid)
                {
                    var mousePosition = context.mousePosition;

                    if (Time.realtimeSinceStartup < _timeout)
                    {
                        _lastMousePosition = mousePosition;
                        return;
                    }

                    if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
                    {
                        _lastMousePosition = mousePosition;
                        return;
                    }

                    Handle(context);

                    _lastMousePosition = mousePosition;
                }
            }
            public void Handle(Context context)
            {
                var mousePosition = context.mousePosition;
                var lastMousePosition = _lastMousePosition;
                var effectiveDistance = Mathf.Max(context.distance, minEffectiveDistance);

                var lastScreenPosition = new Vector3(lastMousePosition.x, lastMousePosition.y, effectiveDistance);
                var currentScreenPosition = new Vector3(mousePosition.x, mousePosition.y, effectiveDistance);
                var lastWorldPosition = context.camera.ScreenToWorldPoint(lastScreenPosition);
                var currentWorldPosition = context.camera.ScreenToWorldPoint(currentScreenPosition);
                var offset = lastWorldPosition - currentWorldPosition;

                context.transform.position += offset;
                context.pivot += offset;
            }
        }
    }
}
