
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

            public bool lockToPlane = true;

            [NonSerialized]
            protected Vector3 _lastMousePosition;

            public void Configure(Context context)
            {
            }
            public void Process(Context context, ViewPlane viewPlane)
            {
                if (!enabled)
                {
                    return;
                }

                if (Input.GetMouseButtonDown(0))
                {
                    _lastMousePosition = Input.mousePosition;
                }
                else if (Input.GetMouseButton(0))
                {
                    if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
                    {
                        _lastMousePosition = Input.mousePosition;

                        return;
                    }

                    Handle(context, viewPlane);

                    _lastMousePosition = Input.mousePosition;
                }
            }
            public void Handle(Context context, ViewPlane viewPlane)
            {
                var delta = Input.mousePosition - _lastMousePosition;

                var worldPerPixel = (context.camera.orthographicSize * 2.0f) / Mathf.Max(Screen.height, 1);

                var offset = -context.transform.right * (delta.x * worldPerPixel * speed) - context.transform.up * (delta.y * worldPerPixel * speed);
                if (lockToPlane)
                {
                    if (viewPlane == ViewPlane.XY)
                        offset.z = 0.0f;
                    else
                        offset.y = 0.0f;
                }

                context.transform.position += offset;
                context.pivot += offset;
            }
        }
    }
}
