
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public partial class PerspectiveCamera
    {
        [Serializable]
        public class Zoom
        {
            protected const string INPUT_MOUSE_SCROLLWHEEL = "Mouse ScrollWheel";

            public enum Anchor
            {
                Pivot,  // Zoom keeps the pivot center stable.
                Cursor, // Zoom keeps the world point under the cursor stable.
            }

            public bool enabled = true;
            public Anchor anchor = Anchor.Pivot;

            public float speed = 0.05f;
            public float factor = 0.01f;

            public float scrollModifier = 100.0f;

            public float minDistance = 1.0f;
            public float maxDistance = 400.0f;

            public float comfortDistance = 2.0f;
            public bool pushPivot = true;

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

                if (Input.GetAxis(INPUT_MOUSE_SCROLLWHEEL) != 0.0f)
                {
                    Handle(context);
                }

                if (Input.GetMouseButtonDown(0))
                {
                    _lastMousePosition = Input.mousePosition;
                }

                if (Input.GetMouseButton(0) && (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)))
                {
                    Handle(context);

                    _lastMousePosition = Input.mousePosition;
                }
            }
            public void Handle(Context context)
            {
                var delta = Input.GetAxis(INPUT_MOUSE_SCROLLWHEEL);
                if (Mathf.Approximately(delta, 0.0f))
                {
                    delta = CalculateSignedMouseDelta(Input.mousePosition, _lastMousePosition);
                }

                var zoomToCursor = anchor == Anchor.Cursor;
                var mouse = Input.mousePosition;
                var distanceBefore = Mathf.Max(context.distance, 0.01f);
                var before = zoomToCursor ? context.camera.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, distanceBefore)) : Vector3.zero;

                var distance = context.distance;
                distance -= delta * (distance * factor) * scrollModifier;
                distance = Mathf.Clamp(distance, minDistance, maxDistance);

                var constraints = context.constraints;
                if (constraints != null && constraints.enabled && constraints.preventCollision && distance < distanceBefore)
                {
                    var moveDistance = distanceBefore - distance;
                    var forward = context.transform.forward;
                    if (forward.sqrMagnitude > 0.0001f)
                    {
                        var ray = new Ray(context.transform.position, forward.normalized);
                        if (Physics.Raycast(ray, out var hit, moveDistance + constraints.collisionPadding, context.layerMask, QueryTriggerInteraction.Ignore))
                        {
                            var allowedMove = Mathf.Max(hit.distance - constraints.collisionPadding, 0.0f);
                            distance = Mathf.Max(distanceBefore - allowedMove, minDistance);
                        }
                    }
                }

                if (constraints != null && constraints.enabled && constraints.clampBaseElevation)
                {
                    var forward = context.transform.forward;
                    if (forward.y > 0.0001f)
                    {
                        var maxDistanceByGround = (context.pivot.y - context.baseElevation) / forward.y;
                        if (maxDistanceByGround > 0.01f)
                        {
                            distance = Mathf.Min(distance, maxDistanceByGround);
                        }
                    }
                }

                distance = Mathf.Clamp(distance, minDistance, maxDistance);
                context.distance = distance;

                context.Apply(false);

                if (zoomToCursor)
                {
                    var after = context.camera.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, context.distance));
                    var diff = before - after;
                    context.transform.position += diff;
                    context.pivot += diff;
                }

                if (pushPivot)
                {
                    var comfort = Mathf.Clamp(comfortDistance, 0.01f, maxDistance);
                    if (context.distance < comfort)
                    {
                        var forward = context.transform.forward;
                        if (forward.sqrMagnitude > 0.0001f)
                        {
                            context.pivot = context.transform.position + forward.normalized * comfort;
                            context.distance = comfort;
                        }
                    }
                }

                if (constraints != null && constraints.enabled && constraints.clampBaseElevation)
                {
                    context.ApplyBaseElevationConstraint();
                }
            }
            protected float CalculateSignedMouseDelta(Vector2 lhs, Vector2 rhs)
            {
                var delta = Vector2.Distance(lhs, rhs);
                var scale = 1.0f / Mathf.Min(Screen.width, Screen.height);

                // If horizontal movement is greater than vertical movement, use the X axis for sign.
                if (Mathf.Abs(lhs.x - rhs.x) > Mathf.Abs(lhs.y - rhs.y))
                {
                    return delta * scale * ((lhs.x - rhs.x) > 0.0f ? 1.0f : -1.0f);
                }
                else
                {
                    return delta * scale * ((lhs.y - rhs.y) > 0.0f ? 1.0f : -1.0f);
                }
            }
        }
    }
}
