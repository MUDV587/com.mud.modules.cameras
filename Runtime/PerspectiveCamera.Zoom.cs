
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public partial class PerspectiveCamera
    {
        [Serializable]
        public class Zoom
        {
            public enum Anchor
            {
                Pivot,  // Zoom keeps the pivot center stable.
                Cursor, // Zoom keeps the world point under the cursor stable.
            }

            public enum Mode
            {
                Proportional, // Each scroll notch scales the distance by a fixed percentage.
                FixedStep,    // Each scroll notch changes the distance by a fixed amount.
            }

            public bool enabled = true;
            public Anchor anchor = Anchor.Cursor;

            public Mode mode = Mode.Proportional;

            public float proportionalStep = 0.1f;
            public float fixedStep = 1.0f;

            public float dragSensitivity = 8.0f;

            public float minDistance = 1.0f;
            public float maxDistance = 400.0f;

            public float comfortDistance = 2.0f;
            public bool pushPivot = true;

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

                var scrollDelta = Input.mouseScrollDelta.y;
                var mouseButtonDownThisFrame = Input.GetMouseButtonDown(0);
                var mouseButtonHeld = Input.GetMouseButton(0);
                var altPressed = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
                var pointerOverUI = context.IsPointerOverUI;
                var mousePosition = context.mousePosition;
                var leftButtonValid = context.IsMouseButtonValid(0);

                if (!Mathf.Approximately(scrollDelta, 0.0f) && !pointerOverUI)
                {
                    ApplyZoom(context, scrollDelta);
                }

                if (mouseButtonDownThisFrame && leftButtonValid)
                {
                    _lastMousePosition = mousePosition;
                }

                if (mouseButtonHeld && altPressed && leftButtonValid)
                {
                    var notches = CalculateDragNotches(mousePosition - _lastMousePosition, context.camera.pixelHeight);
                    ApplyZoom(context, notches);

                    _lastMousePosition = mousePosition;
                }
                else if (mouseButtonHeld && leftButtonValid)
                {
                    _lastMousePosition = mousePosition;
                }
            }
            protected void ApplyZoom(Context context, float delta)
            {
                var zoomDelta = Mathf.Clamp(delta, -0.5f, 0.5f);
                if (Mathf.Approximately(zoomDelta, 0.0f))
                {
                    return;
                }

                var zoomToCursor = anchor == Anchor.Cursor;
                var mouse = context.mousePosition;
                var distanceBefore = Mathf.Max(context.distance, 0.01f);

                var cursorHit = new RaycastHit();
                var hasCursorHit = zoomToCursor &&
                    Physics.Raycast(context.camera.ScreenPointToRay(mouse), out cursorHit, Mathf.Infinity, context.layerMask, QueryTriggerInteraction.Ignore);
                var anchorPoint = zoomToCursor
                    ? (hasCursorHit ? cursorHit.point : context.camera.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, distanceBefore)))
                    : Vector3.zero;

                var distance = context.distance;
                switch (mode)
                {
                    case Mode.Proportional:
                        distance -= distance * proportionalStep * zoomDelta;
                        break;
                    case Mode.FixedStep:
                        distance -= fixedStep * zoomDelta;
                        break;
                }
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

                distance = Mathf.Clamp(distance, minDistance, maxDistance);
                context.distance = distance;

                context.Apply();

                if (zoomToCursor)
                {
                    var after = context.camera.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, context.distance));
                    if (hasCursorHit)
                    {
                        var plane = new Plane(context.transform.forward, anchorPoint);
                        var ray = context.camera.ScreenPointToRay(mouse);
                        if (plane.Raycast(ray, out var enter))
                        {
                            after = ray.GetPoint(enter);
                        }
                    }

                    var diff = anchorPoint - after;
                    context.transform.position += diff;
                    context.pivot += diff;
                }

                if (pushPivot && !zoomToCursor)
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

            }
            protected float CalculateDragNotches(Vector3 delta, int renderedHeight)
            {
                var pixels = Mathf.Abs(delta.x) > Mathf.Abs(delta.y) ? delta.x : delta.y;
                var normalized = pixels / Mathf.Max(renderedHeight, 1);

                return normalized * dragSensitivity;
            }
        }
    }
}
