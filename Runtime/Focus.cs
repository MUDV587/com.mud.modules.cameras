
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    [Serializable]
    public partial class Focus
    {
        protected const int IgnoreBoundsRenderingLayer = 1 << 9;

        public bool enabled = true;

        // Duration in seconds; larger values focus more slowly.
        public float duration = 0.05f;
        public float defaultDistance = 10.0f;

        protected bool _focusing;
        protected float _progress;

        protected Vector3 _targetPosition;
        protected Vector3 _lastPosition;

        protected float _targetOrthographicSize;
        protected float _lastOrthographicSize;

        public void Cancel()
        {
            _focusing = false;
            _progress = 0.0f;
        }
        public bool IsFocusing
        {
            get { return _focusing; }
        }
        public void Process(Context context)
        {
            if (!enabled)
            {
                Cancel();
                return;
            }

            if (!_focusing)
            {
                return;
            }

            _progress += Time.deltaTime;
            var durationSeconds = Mathf.Max(duration, 0.0001f);
            var t = Mathf.Clamp01(_progress / durationSeconds);
            context.transform.position = Vector3.Lerp(_lastPosition, _targetPosition, t);

            if (context.camera.orthographic)
            {
                context.camera.orthographicSize = Mathf.Lerp(_lastOrthographicSize, _targetOrthographicSize, t);
            }

            if (t >= 1.0f)
            {
                context.transform.position = _targetPosition;
                if (context.camera.orthographic)
                {
                    context.camera.orthographicSize = _targetOrthographicSize;
                }
                else
                {
                    context.distance = Mathf.Max(Vector3.Dot(context.pivot - context.transform.position, context.transform.forward), 0.01f);
                }

                _focusing = false;
            }
        }
        public void FocusTo(Context context, Vector3 target)
        {
            FocusToInternal(context, target, defaultDistance);
        }
        public void FocusTo(Context context, Vector3 target, float distance)
        {
            FocusToInternal(context, target, distance);
        }
        public void FocusTo(Context context, GameObject target)
        {
            if (target == null)
            {
                return;
            }

            FocusToInternal(context, target.transform);
        }
        public void FocusTo(Context context, Transform target)
        {
            FocusToInternal(context, target);
        }
        public void FocusTo(Context context, Bounds target)
        {
            FocusToInternal(context, target);
        }
        protected void FocusToInternal(Context context, Transform target)
        {
            if (!enabled || target == null)
            {
                return;
            }

            FocusToInternal(context, CalculateBounds(target));
        }
        protected void FocusToInternal(Context context, Bounds bounds)
        {
            if (!enabled)
            {
                return;
            }

            var center = bounds.center;

            if (context.camera.orthographic)
            {
                var size = CalculateOrthographicSize(context.camera, bounds);
                FocusToOrthographicInternal(context, center, size);
            }
            else
            {
                var distance = CalculateMinDistanceToBounds(context.camera, bounds);
                distance += distance / 3.0f;
                distance += 1.0f;
                FocusToInternal(context, center, distance);
            }
        }
        protected void FocusToInternal(Context context, Vector3 target, float distance)
        {
            if (!enabled)
            {
                return;
            }

            if (context.camera.orthographic)
            {
                var size = distance > 0.0f ? distance : context.camera.orthographicSize;
                FocusToOrthographicInternal(context, target, size);
                return;
            }

            context.pivot = target;
            context.distance = Mathf.Max(distance, 0.01f);

            var constraints = context.constraints;
            if (constraints != null && constraints.enabled && constraints.preventCollision)
            {
                var direction = -context.transform.forward;
                if (direction.sqrMagnitude > 0.0001f)
                {
                    var ray = new Ray(context.pivot, direction.normalized);
                    if (Physics.Raycast(ray, out var hit, context.distance + constraints.collisionPadding, context.layerMask, QueryTriggerInteraction.Ignore))
                    {
                        context.distance = Mathf.Max(hit.distance - constraints.collisionPadding, 0.01f);
                    }
                }
            }

            _lastPosition = context.transform.position;
            _lastOrthographicSize = context.camera.orthographicSize;
            _targetOrthographicSize = context.camera.orthographicSize;
            _targetPosition = context.CalculateCameraPosition();
            _progress = 0.0f;
            _focusing = true;
        }
        protected void FocusToOrthographicInternal(Context context, Vector3 target, float orthographicSize)
        {
            if (!enabled)
            {
                return;
            }

            context.pivot = target;
            context.distance = Mathf.Max(context.distance, defaultDistance);

            _lastPosition = context.transform.position;
            _lastOrthographicSize = context.camera.orthographicSize;
            _targetOrthographicSize = Mathf.Max(orthographicSize, 0.01f);

            var forward = context.transform.forward;
            if (forward.sqrMagnitude < 0.0001f)
            {
                forward = Vector3.forward;
            }

            _targetPosition = target - forward.normalized * context.distance;
            _progress = 0.0f;
            _focusing = true;
        }
        protected virtual Bounds CalculateBounds(Transform transform)
        {
            var bounds = new Bounds();
            var hasBounds = false;

            var renderers = transform.GetComponentsInChildren<Renderer>();
            foreach (var renderer in renderers)
            {
                if (!renderer.enabled || renderer is ParticleSystemRenderer)
                {
                    continue;
                }

                if ((renderer.renderingLayerMask & IgnoreBoundsRenderingLayer) != 0)
                {
                    continue;
                }

                if (!hasBounds)
                {
                    bounds = renderer.bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }

            var colliders = transform.GetComponentsInChildren<Collider>();
            foreach (var collider in colliders)
            {
                if (!collider.enabled)
                {
                    continue;
                }

                if (!hasBounds)
                {
                    bounds = collider.bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(collider.bounds);
                }
            }

            if (!hasBounds)
            {
                return new Bounds(transform.position, Vector3.zero);
            }

            return bounds;
        }
        protected float CalculateMinDistanceToBounds(Camera camera, Bounds bounds)
        {
            var forward = camera.transform.forward;
            var right = camera.transform.right;
            var up = camera.transform.up;
            var halfVerticalTan = Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            var aspect = camera.aspect > 0.01f ? camera.aspect : 1.0f;
            var halfHorizontalTan = halfVerticalTan * aspect;

            if (halfVerticalTan < 0.0001f || halfHorizontalTan < 0.0001f)
            {
                return bounds.extents.magnitude;
            }

            var min = bounds.min;
            var max = bounds.max;
            var center = bounds.center;
            var minDistance = 0.0f;

            for (int i = 0; i < 8; i++)
            {
                var corner = new Vector3(
                    (i & 1) == 0 ? min.x : max.x,
                    (i & 2) == 0 ? min.y : max.y,
                    (i & 4) == 0 ? min.z : max.z);
                var offset = corner - center;
                var depthOffset = Vector3.Dot(offset, forward);
                var horizontalOffset = Mathf.Abs(Vector3.Dot(offset, right));
                var verticalOffset = Mathf.Abs(Vector3.Dot(offset, up));

                var requiredByHorizontal = horizontalOffset / halfHorizontalTan - depthOffset;
                var requiredByVertical = verticalOffset / halfVerticalTan - depthOffset;
                minDistance = Mathf.Max(minDistance, Mathf.Max(requiredByHorizontal, requiredByVertical));
            }

            return Mathf.Max(minDistance, 0.0f);
        }
        protected float CalculateOrthographicSize(Camera camera, Bounds bounds)
        {
            var aspect = camera.aspect > 0.01f ? camera.aspect : 1.0f;
            var right = camera.transform.right;
            var up = camera.transform.up;
            var min = bounds.min;
            var max = bounds.max;
            var center = bounds.center;
            var halfWidth = 0.0f;
            var halfHeight = 0.0f;

            for (int i = 0; i < 8; i++)
            {
                var corner = new Vector3(
                    (i & 1) == 0 ? min.x : max.x,
                    (i & 2) == 0 ? min.y : max.y,
                    (i & 4) == 0 ? min.z : max.z);
                var offset = corner - center;
                halfWidth = Mathf.Max(halfWidth, Mathf.Abs(Vector3.Dot(offset, right)));
                halfHeight = Mathf.Max(halfHeight, Mathf.Abs(Vector3.Dot(offset, up)));
            }

            var size = Mathf.Max(
                Mathf.Max(halfHeight, halfWidth / aspect),
                0.5f);

            return size * 1.2f;
        }
    }
}
