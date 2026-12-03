
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public partial class OrthographicCamera
    {
        [Serializable]
        public class Orbit
        {
            public bool enabled = true;

            public float sensitivity = 0.2f;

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

                if (Input.GetMouseButtonDown(1))
                {
                    _lastMousePosition = Input.mousePosition;
                }

                if (Input.GetMouseButton(1) && (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)))
                {
                    Handle(context, viewPlane);

                    _lastMousePosition = Input.mousePosition;
                }
            }
            public void Handle(Context context, ViewPlane viewPlane)
            {
                var delta = Input.mousePosition - _lastMousePosition;

                if (viewPlane == ViewPlane.XY)
                {
                    context.transform.Rotate(0f, 0f, -delta.x * sensitivity, Space.Self);
                    context.ApplyPivot();
                    return;
                }

                context.yaw += delta.x * sensitivity;
                context.transform.localRotation = Quaternion.Euler(context.pitch, context.yaw, 0.0f);
                context.Apply(true);
            }
        }
    }
}
