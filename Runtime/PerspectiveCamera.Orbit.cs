
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public partial class PerspectiveCamera
    {
        [Serializable]
        public class Orbit
        {
            public bool enabled = true;

            public float sensitivity = 0.2f;
            public bool clampPitch = false;
            public float minPitch = -89.0f;
            public float maxPitch = 89.0f;
            public float springStiffness = 12.0f;
            public float maxOvershoot = 5.0f;

            [NonSerialized]
            protected Vector3 _lastMousePosition;

            public void Clear(Context context)
            {
                _lastMousePosition = context.mousePosition;
            }
            public void Process(Context context)
            {
                if (!enabled)
                {
                    _lastMousePosition = context.mousePosition;
                    return;
                }

                var altPressed = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
                var rightButtonValid = context.IsMouseButtonValid(1);

                if (Input.GetMouseButtonDown(1) && altPressed && rightButtonValid)
                {
                    ApplyPitchYaw(context);
                    _lastMousePosition = context.mousePosition;
                }

                if (Input.GetMouseButton(1) && altPressed && rightButtonValid)
                {
                    Handle(context);

                    _lastMousePosition = context.mousePosition;
                }
            }
            public void Handle(Context context)
            {
                var delta = context.mousePosition - _lastMousePosition;

                context.yaw += delta.x * sensitivity;

                var nextPitch = context.pitch - delta.y * sensitivity;
                context.pitch = clampPitch ? ApplySpringPitchLimit(nextPitch, minPitch, maxPitch, springStiffness, maxOvershoot) : nextPitch;

                context.transform.rotation = Quaternion.Euler(context.pitch, context.yaw, 0.0f);

                context.Apply();
            }

            protected static float ApplySpringPitchLimit(float nextPitch, float min, float max, float stiffness, float maxOvershoot)
            {
                if (min > max)
                {
                    var temp = min;
                    min = max;
                    max = temp;
                }

                var clamped = Mathf.Clamp(nextPitch, min, max);
                if (Mathf.Approximately(nextPitch, clamped))
                {
                    return clamped;
                }

                var dt = Time.deltaTime;
                var t = 1.0f - Mathf.Exp(-Mathf.Max(stiffness, 0.0f) * Mathf.Max(dt, 0.0f));
                var springPitch = Mathf.Lerp(nextPitch, clamped, t);

                var overshootLimit = Mathf.Max(maxOvershoot, 0.0f);
                if (springPitch < min - overshootLimit)
                {
                    springPitch = min - overshootLimit;
                }
                else if (springPitch > max + overshootLimit)
                {
                    springPitch = max + overshootLimit;
                }

                return springPitch;
            }
        }
    }
}
