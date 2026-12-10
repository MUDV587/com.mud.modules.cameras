
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public partial class OrthographicCamera
    {
        [Serializable]
        public class FlyingHammer
        {
            public bool enabled = false;

            public float sensitivity = 0.2f;
            public float moveSpeed = 7.0f;
            public float zoomStep = 8.0f;
            public float zoomSmooth = 12.0f;
            public float minOrthographicSize = 1.0f;
            public float maxOrthographicSize = 400.0f;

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

                var altPressed = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
                var rightButtonValid = context.IsMouseButtonValid(1);

                if (Input.GetMouseButtonDown(1) && !altPressed && rightButtonValid)
                {
                    ApplyPitchYaw(context, viewPlane);
                    _lastMousePosition = context.mousePosition;
                }

                if (Input.GetMouseButton(1) && !altPressed && rightButtonValid)
                {
                    Handle(context, viewPlane);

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

                var speed = moveSpeed * Time.deltaTime;
                var forward = Input.GetAxis("Vertical");
                var right = Input.GetAxis("Horizontal");
                var up = 0.0f;
                if (Input.GetKey(KeyCode.E))
                {
                    up += 1.0f;
                }
                if (Input.GetKey(KeyCode.Q))
                {
                    up -= 1.0f;
                }

                var move = context.transform.up * forward * speed + context.transform.right * right * speed;
                if (viewPlane == ViewPlane.XY)
                {
                    move.z = 0.0f;
                }
                else
                {
                    move.y = 0.0f;
                }
                context.transform.position += move;

                if (!Mathf.Approximately(up, 0.0f))
                {
                    var size = context.camera.orthographicSize;
                    var target = Mathf.Clamp(size - up * zoomStep * Time.deltaTime, minOrthographicSize, maxOrthographicSize);
                    var t = 1.0f - Mathf.Exp(-Mathf.Max(zoomSmooth, 0.0f) * Mathf.Max(Time.deltaTime, 0.0f));
                    context.camera.orthographicSize = Mathf.Lerp(size, target, t);
                }

                context.ApplyPivot();
            }
        }
    }
}
