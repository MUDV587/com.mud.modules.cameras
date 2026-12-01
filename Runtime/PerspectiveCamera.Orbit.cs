
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public partial class PerspectiveCamera
    {
        [Serializable]
        public class Orbit
        {
            protected const string INPUT_MOUSE_X = "Mouse X";
            protected const string INPUT_MOUSE_Y = "Mouse Y";

            public bool enabled = true;

            public float speed = 7.0f;
            public bool clampPitch = false;
            public float minPitch = -89.0f;
            public float maxPitch = 89.0f;
            public float springStiffness = 12.0f;
            public float maxOvershoot = 5.0f;

            public void Configure(Context context)
            {
            }
            public void Process(Context context)
            {
                if (!enabled)
                {
                    return;
                }

                if (Input.GetMouseButtonDown(1) && (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)))
                {
                    context.ApplyPitchYaw();
                }

                if (Input.GetMouseButton(1) && (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)))
                {
                    Handle(context);
                }
            }
            public void Handle(Context context)
            {
                context.yaw += Input.GetAxis(INPUT_MOUSE_X) * speed;

                var nextPitch = context.pitch - Input.GetAxis(INPUT_MOUSE_Y) * speed;
                context.pitch = clampPitch ? ApplySpringPitchLimit(nextPitch, minPitch, maxPitch, springStiffness, maxOvershoot) : nextPitch;

                context.transform.localRotation = Quaternion.Euler(context.pitch, context.yaw, 0.0f);

                context.Apply(true);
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
