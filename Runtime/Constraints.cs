
using System;

namespace MUD.Modules.Cameras
{
    [Serializable]
    public class Constraints
    {
        public bool enabled = false;

        public bool clampBaseElevation = true;

        public bool preventCollision = true;
        public float collisionPadding = 0.05f;
    }
}
