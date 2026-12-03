
using System;
using UnityEngine;

namespace MUD.Modules.Cameras
{
    [Serializable]
    public class Setting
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

        public OrthographicCamera.ViewPlane viewPlane = OrthographicCamera.ViewPlane.XY;

        public void Copy(Setting setting)
        {
            setting.position = position;
            setting.rotation = rotation;

            setting.pivot = pivot;
            setting.distance = distance;

            setting.orthographic = orthographic;    

            setting.fieldOfView = fieldOfView;
            setting.orthographicSize = orthographicSize;

            setting.nearClipPlane = nearClipPlane;
            setting.farClipPlane = farClipPlane;

            setting.viewPlane = viewPlane;
        }
        public Setting Clone()
        {
            return new Setting()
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
