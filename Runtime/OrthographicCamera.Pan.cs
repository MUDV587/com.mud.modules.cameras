
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public partial class OrthographicCamera
    {
        [Serializable]
        public class Pan
        {
            public bool enabled = true;

            public float speed = 1.0f;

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
            public void Process(Context context, ViewPlane viewPlane)
            {
                if (!enabled)
                {
                    _lastMousePosition = context.mousePosition;
                    return;
                }

                var mousePosition = context.mousePosition;
                var leftButtonValid = context.IsMouseButtonValid(0);

                if (Input.GetMouseButtonDown(0) && leftButtonValid)
                {
                    _timeout = Time.realtimeSinceStartup + _threshold;

                    _lastMousePosition = mousePosition;
                }
                else if (Input.GetMouseButtonUp(0))
                {
                    _timeout = 0;
                }
                else if (Input.GetMouseButton(0) && leftButtonValid)
                {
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

                    Handle(context, viewPlane);

                    _lastMousePosition = mousePosition;
                }
            }
            public void Handle(Context context, ViewPlane viewPlane)
            {
                var delta = context.mousePosition - _lastMousePosition;

                var worldPerPixel = (context.camera.orthographicSize * 2.0f) / Mathf.Max(context.camera.pixelHeight, 1);

                var offset = -context.transform.right * (delta.x * worldPerPixel * speed) - context.transform.up * (delta.y * worldPerPixel * speed);
                if (viewPlane == ViewPlane.XY)
                {
                    offset.z = 0.0f;
                }
                else
                {
                    offset.y = 0.0f;
                }

                context.transform.position += offset;
                context.pivot += offset;
            }
        }
    }
}
