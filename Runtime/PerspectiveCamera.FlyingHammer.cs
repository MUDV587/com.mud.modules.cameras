
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public partial class PerspectiveCamera
    {
        [Serializable]
        public class FlyingHammer
        {
            public bool enabled = true;

            public float sensitivity = 0.2f;
            public float moveSpeed = 7.0f;

            public bool clampPitch = false;
            public float minPitch = -89.0f;
            public float maxPitch = 89.0f;
            public float springStiffness = 12.0f;
            public float maxOvershoot = 5.0f;

            [NonSerialized]
            protected Vector3 _lastMousePosition;

            public void Configure(Context context)
            {
            }
            public void Process(Context context)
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
                    Handle(context);

                    _lastMousePosition = Input.mousePosition;
                }
            }
            public void Handle(Context context)
            {
                var delta = Input.mousePosition - _lastMousePosition;

                context.yaw += delta.x * sensitivity;
                var nextPitch = context.pitch - delta.y * sensitivity;
                context.pitch = clampPitch ? ApplySpringPitchLimit(nextPitch, minPitch, maxPitch, springStiffness, maxOvershoot) : nextPitch;

                context.transform.localRotation = Quaternion.Euler(context.pitch, context.yaw, 0.0f);

                var constraints = context.constraints;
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

                var move = context.transform.forward * forward * speed
                         + context.transform.right * right * speed
                         + Vector3.up * up * speed;

                if (constraints != null && constraints.enabled && constraints.preventCollision)
                {
                    var moveDistance = move.magnitude;
                    if (moveDistance > 0.0001f)
                    {
                        var direction = move / moveDistance;
                        var ray = new Ray(context.transform.position, direction);
                        if (Physics.Raycast(ray, out var hit, moveDistance + constraints.collisionPadding, context.layerMask, QueryTriggerInteraction.Ignore))
                        {
                            var allowed = Mathf.Max(hit.distance - constraints.collisionPadding, 0.0f);
                            move = direction * allowed;
                        }
                    }
                }

                context.transform.position += move;

                if (constraints != null && constraints.enabled && constraints.clampBaseElevation)
                {
                    var position = context.transform.position;
                    position.y = Mathf.Max(position.y, context.baseElevation);
                    context.transform.position = position;
                }

                context.ApplyPivot();
                if (constraints != null && constraints.enabled && constraints.clampBaseElevation)
                {
                    context.ApplyBaseElevationConstraint();
                }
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
