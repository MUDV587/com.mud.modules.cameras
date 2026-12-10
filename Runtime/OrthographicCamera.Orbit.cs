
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

            public void Clear(Context context)
            {
                _lastMousePosition = context.mousePosition;
            }
            public void Process(Context context, ViewPlane viewPlane)
            {
                if (!enabled)
                {
                    _lastMousePosition = context.mousePosition;
                    return;
                }

                var rightButtonValid = context.IsMouseButtonValid(1);

                if (Input.GetMouseButtonDown(1) && rightButtonValid)
                {
                    _lastMousePosition = context.mousePosition;
                }

                var mouseButtonDown = Input.GetMouseButton(1);
                var altPressed = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);

                if (mouseButtonDown && altPressed && rightButtonValid)
                {
                    Handle(context, viewPlane);

                    _lastMousePosition = context.mousePosition;
                }
                else if (mouseButtonDown && rightButtonValid)
                {
                    _lastMousePosition = context.mousePosition;
                }
            }
            public void Handle(Context context, ViewPlane viewPlane)
            {
                var delta = context.mousePosition - _lastMousePosition;
                if (viewPlane == ViewPlane.XY)
                {
                    context.pitch = 0.0f;
                    context.yaw -= delta.x * sensitivity;
                    context.transform.rotation = Quaternion.Euler(0.0f, 0.0f, context.yaw);
                }
                else
                {
                    context.pitch = 90.0f;
                    context.yaw += delta.x * sensitivity;
                    context.transform.rotation = Quaternion.Euler(90.0f, context.yaw, 0.0f);
                }

                context.Apply();
            }
        }
    }
}
