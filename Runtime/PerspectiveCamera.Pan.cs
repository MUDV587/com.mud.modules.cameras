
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
            protected float _thershold = 0.1f;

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

                if (Input.GetMouseButtonDown(0))
                {
                    _timeout = Time.realtimeSinceStartup + _thershold;

                    _lastMousePosition = Input.mousePosition;
                }
                else if (Input.GetMouseButtonUp(0))
                {
                    _timeout = 0;
                }
                else if (Input.GetMouseButton(0))
                {
                    if (Time.realtimeSinceStartup < _timeout)
                    {
                        return;
                    }

                    if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
                    {
                        return;
                    }

                    Handle(context);

                    _lastMousePosition = Input.mousePosition;
                }
            }
            public void Handle(Context context)
            {
                var delta = Input.mousePosition - _lastMousePosition;

                var effectiveDistance = Mathf.Max(context.distance, minEffectiveDistance);
                delta.x = ScreenToWorldDistance(context, delta.x, effectiveDistance);
                delta.y = ScreenToWorldDistance(context, delta.y, effectiveDistance);

                var offset = -context.transform.right * delta.x - context.transform.up * delta.y;

                context.transform.position += offset;
                context.pivot += offset;

                var constraints = context.constraints;
                if (constraints != null && constraints.enabled && constraints.clampBaseElevation)
                {
                    var minY = Mathf.Min(context.transform.position.y, context.pivot.y);
                    if (minY < context.baseElevation)
                    {
                        var lift = context.baseElevation - minY;
                        context.transform.position += Vector3.up * lift;
                        context.pivot += Vector3.up * lift;
                    }
                }
            }
            protected float ScreenToWorldDistance(Context context, float screenDistance, float distanceFromCamera)
            {
                var start = context.camera.ScreenToWorldPoint(Vector3.forward * distanceFromCamera);
                var end = context.camera.ScreenToWorldPoint(new Vector3(screenDistance, 0.0f, distanceFromCamera));
                return CopySign(Vector3.Distance(start, end), screenDistance);
            }
            protected float CopySign(float x, float y)
            {
                if (x < 0.0f && y < 0.0f || x > 0.0f && y > 0.0f || x == 0.0f || y == 0.0f)
                {
                    return x;
                }
                else
                {
                    return -x;
                }
            }
        }
    }
}
