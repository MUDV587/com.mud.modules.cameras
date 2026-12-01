
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    [Serializable]
    public partial class Focus
    {
        protected readonly static int rs_IgnoreBounds = 1 << 9;

        public bool enabled = true;

        public float speed = 0.05f;
        public float defaultDistance = 10.0f;

        protected bool _focusing;
        protected float _progress;

        protected Vector3 _targetPosition;
        protected Vector3 _lastPosition;

        protected float _targetOrthographicSize;
        protected float _lastOrthographicSize;

        public void Configure(Context context)
        {
        }
        public void Process(Context context)
        {
            if (!enabled || !_focusing)
            {
                return;
            }

            _progress += Time.deltaTime;
            var duration = Mathf.Max(speed, 0.0001f);
            var t = Mathf.Clamp01(_progress / duration);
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
                    context.ApplyBaseElevationConstraint();
                }

                _focusing = false;
            }
        }
        public void Handle(Context context)
        {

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
            FocusToInternal(context, target.transform);
        }
        public void FocusTo(Context context, Transform target)
        {
            FocusToInternal(context, target);
        }
        protected void FocusToInternal(Context context, Transform target)
        {
            var bounds = CalculateBounds(target);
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
            if (constraints != null && constraints.enabled)
            {
                if (constraints.preventCollision)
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

                if (constraints.clampBaseElevation)
                {
                    var forward = context.transform.forward;
                    if (forward.y > 0.0001f)
                    {
                        var maxDistanceByGround = (context.pivot.y - context.baseElevation) / forward.y;
                        if (maxDistanceByGround > 0.01f)
                        {
                            context.distance = Mathf.Min(context.distance, maxDistanceByGround);
                        }
                    }
                }
            }

            _lastPosition = context.transform.position;
            _lastOrthographicSize = context.camera.orthographicSize;
            _targetOrthographicSize = context.camera.orthographicSize;
            _targetPosition = context.CalculateCameraPosition(false);
            if (constraints != null && constraints.enabled && constraints.clampBaseElevation && _targetPosition.y < context.baseElevation)
            {
                _targetPosition.y = context.baseElevation;
            }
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
            context.camera.orthographicSize = context.camera.orthographicSize;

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
            var renderers = transform.GetComponentsInChildren<Renderer>();
            if (renderers == null || renderers.Length == 0)
            {
                return new Bounds(transform.position, Vector3.zero);
            }

            Bounds bounds = new Bounds(transform.position, Vector3.zero);
            foreach (var renderer in renderers)
            {
                if (!renderer.enabled)
                {
                    continue;
                }

                if (renderer is ParticleSystemRenderer)
                {
                    continue;
                }

                if ((renderer.renderingLayerMask & rs_IgnoreBounds) != 0)
                {
                    continue;
                }

                bounds.Encapsulate(renderer.bounds);
            }

            var colliders = transform.GetComponentsInChildren<Collider>();
            if (colliders.Length == 0 || colliders.Length == 0)
            {
                return bounds;
            }

            foreach (var collider in colliders)
            {
                if (!collider.enabled)
                {
                    continue;
                }

                bounds.Encapsulate(collider.bounds);
            }

            return bounds;
        }
        protected float CalculateMinDistanceToBounds(Camera camera, Bounds bounds)
        {
            var frustumHeight = Mathf.Max(Mathf.Max(bounds.size.x, bounds.size.y), bounds.size.z);
            var distance = frustumHeight * 0.5f / Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);

            return distance;
        }
        protected float CalculateOrthographicSize(Camera camera, Bounds bounds)
        {
            var aspect = camera.aspect > 0.01f ? camera.aspect : 1.0f;
            var sizeY = bounds.extents.y;
            var sizeX = bounds.extents.x / aspect;
            var sizeZ = bounds.extents.z;
            var size = Mathf.Max(sizeY, sizeX, sizeZ, 0.5f);

            return size * 1.2f;
        }
    }
}
