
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

        public LayerMask layerMask = Physics.AllLayers;

        [NonSerialized]
        public Vector3 pivot;

        [NonSerialized]
        public float distance;

        [NonSerialized]
        public Constraints constraints;

        [NonSerialized]
        public float yaw = 0.0f;

        [NonSerialized]
        public float pitch = 0.0f;

        [NonSerialized]
        public bool[] mouseButtonValid = new bool[3] { true, true, true };

        [NonSerialized]
        public Vector3 mousePosition;

        public bool IsMouseButtonValid(int button)
        {
            return mouseButtonValid[button];
        }

        public bool IsPointerOverUI
        {
            get
            {
                return EventSystem.current == null ? false : EventSystem.current.IsPointerOverGameObject();
            }
        }

        public void Apply()
        {
            transform.position = CalculateCameraPosition();
        }
        public void ApplyPivot()
        {
            pivot = transform.position + transform.forward * distance;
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
                var measuredDistance = Vector3.Dot(raycastHit.point - origin, direction);
                distance = measuredDistance > 0.01f ? measuredDistance : 0.01f;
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
                // Keep the pivot on the current viewing axis. Context represents an orbit
                // pivot as pivot == position + forward * distance; an off-axis hit cannot
                // satisfy that invariant while leaving the camera untouched.
                var origin = transform.position;
                var forward = transform.forward;
                var measuredDistance = Vector3.Dot(raycastHit.point - origin, forward);
                var projectedDistance = measuredDistance > 0.01f ? measuredDistance : 0.01f;

                pivot = origin + forward * projectedDistance;
                distance = projectedDistance;
                return true;
            }

            var keepDistance = distance > 0.01f ? distance : defaultDistance;
            pivot = transform.position + transform.forward * keepDistance;
            distance = keepDistance;
            return false;
        }
        public Vector3 CalculateCameraPosition()
        {
            // World-space camera placement; do not use localRotation when parents are rotated.
            return transform.rotation * Vector3.back * distance + pivot;
        }
        public void Store(Settings setting)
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
        public void Restore(Settings setting)
        {
            transform.position = setting.position;
            transform.eulerAngles = setting.rotation;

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
