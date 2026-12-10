
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    public partial class OrthographicCamera
    {
        [Serializable]
        public class Zoom
        {
            public bool enabled = true;

            public enum Mode
            {
                Proportional, // Each scroll notch scales the orthographic size by a fixed percentage.
                FixedStep,    // Each scroll notch changes the orthographic size by a fixed amount.
            }

            public enum Anchor
            {
                Pivot,  // Zoom keeps the pivot center stable.
                Cursor, // Zoom keeps the world point under the cursor stable.
            }

            public Mode mode = Mode.Proportional;
            public Anchor anchor = Anchor.Cursor;

            public float proportionalStep = 0.1f;
            public float fixedStep = 1.0f;

            public float dragSensitivity = 8.0f;

            public float minOrthographicSize = 1.0f;
            public float maxOrthographicSize = 400.0f;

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
                if (!Mathf.Approximately(scrollDelta, 0.0f) && !context.IsPointerOverUI)
                {
                    ApplyZoom(context, scrollDelta);
                }

                var leftButtonValid = context.IsMouseButtonValid(0);

                if (Input.GetMouseButtonDown(0) && leftButtonValid)
                {
                    _lastMousePosition = context.mousePosition;
                }

                var mouseButtonDown = Input.GetMouseButton(0);
                var altPressed = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);

                if (mouseButtonDown && altPressed && leftButtonValid)
                {
                    var delta = context.mousePosition - _lastMousePosition;
                    var notches = CalculateDragNotches(delta, context.camera.pixelHeight);

                    if (!Mathf.Approximately(notches, 0.0f))
                    {
                        ApplyZoom(context, notches);
                    }

                    _lastMousePosition = context.mousePosition;
                }
                else if (mouseButtonDown && leftButtonValid)
                {
                    _lastMousePosition = context.mousePosition;
                }
            }
            protected void ApplyZoom(Context context, float notches)
            {
                var mouse = context.mousePosition;
                var depth = Mathf.Max(context.camera.nearClipPlane, 0.0f);
                var zoomToCursor = anchor == Anchor.Cursor;
                var before = zoomToCursor ? context.camera.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, depth)) : Vector3.zero;

                var orthographicSize = context.camera.orthographicSize;
                switch (mode)
                {
                    case Mode.Proportional:
                        orthographicSize -= orthographicSize * proportionalStep * notches;
                        break;
                    case Mode.FixedStep:
                        orthographicSize -= fixedStep * notches;
                        break;
                }

                orthographicSize = Mathf.Clamp(orthographicSize, minOrthographicSize, maxOrthographicSize);
                context.camera.orthographicSize = orthographicSize;

                if (!zoomToCursor)
                {
                    return;
                }

                var after = context.camera.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, depth));
                var diff = before - after;
                context.transform.position += diff;
                context.pivot += diff;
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
