
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    [Serializable]
    public class Settings
    {
        public Vector3 position;
        public Vector3 rotation;

        public Vector3 pivot;
        public float distance;

        public bool orthographic;

        public float fieldOfView;
        public float orthographicSize;

        public float nearClipPlane;
        public float farClipPlane;

        public ViewPlane viewPlane = ViewPlane.XY;

        public void CopyTo(Settings target)
        {
            target.position = position;
            target.rotation = rotation;

            target.pivot = pivot;
            target.distance = distance;

            target.orthographic = orthographic;

            target.fieldOfView = fieldOfView;
            target.orthographicSize = orthographicSize;

            target.nearClipPlane = nearClipPlane;
            target.farClipPlane = farClipPlane;

            target.viewPlane = viewPlane;
        }
        public Settings Clone()
        {
            return new Settings()
            {
                position = position,
                rotation = rotation,

                pivot = pivot,
                distance = distance,

                orthographic = orthographic,

                fieldOfView = fieldOfView,
                orthographicSize = orthographicSize,

                nearClipPlane = nearClipPlane,
                farClipPlane = farClipPlane,

                viewPlane = viewPlane,
            };
        }
    }
}
