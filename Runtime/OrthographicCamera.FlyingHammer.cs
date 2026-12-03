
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

            public void Configure(Context context)
            {
            }
            public void Process(Context context, ViewPlane viewPlane)
            {
                if (!enabled)
                {
                    return;
                }

                if (Input.GetMouseButtonDown(1) && !Input.GetKey(KeyCode.LeftAlt) && !Input.GetKey(KeyCode.RightAlt))
                {
                    context.ApplyPitchYaw();
                    _lastMousePosition = Input.mousePosition;
                }

                if (Input.GetMouseButton(1) && !Input.GetKey(KeyCode.LeftAlt) && !Input.GetKey(KeyCode.RightAlt))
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
                }
                else
                {
                    context.yaw += delta.x * sensitivity;
                    context.transform.localRotation = Quaternion.Euler(context.pitch, context.yaw, 0.0f);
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
                context.transform.position += move;
                context.pivot += move;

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
