
using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MUD.Modules.Cameras
{
    [Serializable]
    public class Context
    {
        public Camera camera;
        public Transform transform;

        public float defaultDistance = 10.0f;

        public LayerMask layerMask;

        [NonSerialized]
        public Vector3 pivot;

        [NonSerialized]
        public float distance;

        public float baseElevation = 0.0f;

        [NonSerialized]
        public Constraints constraints;

        [NonSerialized]
        public float yaw = 0.0f;

        [NonSerialized]
        public float pitch = 0.0f;

        public bool IsPointerOverUI
        {
            get
            {
                return EventSystem.current == null ? false : EventSystem.current.IsPointerOverGameObject();
            }
        }

        public void Apply(bool applyBaseElevation)
        {
            transform.position = CalculateCameraPosition(applyBaseElevation);
            if (applyBaseElevation)
            {
                ApplyBaseElevationConstraint();
            }
        }
        public void ApplyPivot()
        {
            pivot = transform.position + transform.forward * distance;
        }
        public void ApplyBaseElevation()
        {
            ApplyBaseElevationConstraint();
        }
        public bool IsBaseElevationConstraintEnabled()
        {
            // Perspective-only: 2D orthographic has different elevation semantics and is not constrained here.
            return constraints != null && constraints.enabled && constraints.clampBaseElevation && !camera.orthographic;
        }
        public void ApplyBaseElevationConstraint()
        {
            if (!IsBaseElevationConstraintEnabled())
            {
                return;
            }

            if (transform.position.y >= baseElevation)
            {
                return;
            }

            var forward = transform.forward;
            if (forward.y > 0.0001f)
            {
                var maxDistance = (pivot.y - baseElevation) / forward.y;
                if (maxDistance > 0.01f)
                {
                    distance = Mathf.Min(distance, maxDistance);
                    distance = Mathf.Max(distance, 0.01f);
                    transform.position = pivot - forward * distance;
                    if (transform.position.y >= baseElevation - 0.0001f)
                    {
                        return;
                    }
                }
            }

            var position = transform.position;
            position.y = baseElevation;
            transform.position = position;
            distance = Mathf.Max(Vector3.Dot(pivot - transform.position, forward), 0.01f);
        }
        public void ApplyPitchYaw()
        {
            var eulerAngles = transform.eulerAngles;
            var p = eulerAngles.x;
            var y = eulerAngles.y;

            if (eulerAngles.z > 90.0f && eulerAngles.z < 270.0f)
            {
                p = 180.0f - p;
                y += 180.0f;
            }

            if (p > 180.0f)
            {
                p -= 360.0f;
            }

            if (y > 180.0f)
            {
                y -= 360.0f;
            }
            else if (y < -180.0f)
            {
                y += 360.0f;
            }

            pitch = p;
            yaw = y;
        }
        public void SamplePivot()
        {
            var origin = transform.position;
            var direction = transform.forward;

            var ray = new Ray(origin, direction);
            RaycastHit raycastHit;

            if (Physics.Raycast(ray, out raycastHit, Mathf.Infinity, layerMask, QueryTriggerInteraction.Ignore))
            {
                pivot = raycastHit.point;
                distance = Mathf.Max(Vector3.Dot(raycastHit.point - origin, direction), 0.01f);
            }
            else
            {
                var keepDistance = distance > 0.01f ? distance : defaultDistance;
                pivot = origin + direction * keepDistance;
                distance = keepDistance;
            }
        }

        public bool SamplePivot(Vector3 screenPosition)
        {
            var ray = camera.ScreenPointToRay(screenPosition);
            RaycastHit raycastHit;

            if (Physics.Raycast(ray, out raycastHit, Mathf.Infinity, layerMask, QueryTriggerInteraction.Ignore))
            {
                pivot = raycastHit.point;
                distance = Mathf.Max(Vector3.Dot(raycastHit.point - transform.position, transform.forward), 0.01f);
                return true;
            }

            var keepDistance = distance > 0.01f ? distance : defaultDistance;
            pivot = transform.position + transform.forward * keepDistance;
            distance = keepDistance;
            return false;
        }
        public Vector3 CalculateCameraPosition(bool applyBaseElevation)
        {
            return transform.localRotation * Vector3.back * distance + pivot;
        }
        public void Store(ref Setting setting)
        {
            setting.position = transform.position;
            setting.rotation = transform.eulerAngles;

            setting.pivot = pivot;
            setting.distance = distance;

            setting.orthographic = camera.orthographic;

            setting.fieldOfView = camera.fieldOfView;
            setting.orthographicSize = camera.orthographicSize;

            setting.nearClipPlane = camera.nearClipPlane;
            setting.farClipPlane = camera.farClipPlane;
        }
        public void Restore(Setting setting)
        {
            camera.transform.position = setting.position;
            camera.transform.eulerAngles = setting.rotation;

            pivot = setting.pivot;
            distance = setting.distance;

            camera.orthographic = setting.orthographic;

            camera.fieldOfView = setting.fieldOfView;
            camera.orthographicSize = setting.orthographicSize;

            camera.nearClipPlane = setting.nearClipPlane;
            camera.farClipPlane = setting.farClipPlane;
        }
    }
}
