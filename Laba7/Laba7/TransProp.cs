using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Laba7
{
    internal class TransProp
    {
        public Vector3 Location;
        public Quaternion rotation;

        public TransProp() {
            Location = new Vector3(0, 0, 0);
            rotation = new();
        }
    }
}
