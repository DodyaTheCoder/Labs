using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Laba7
{
    internal class CoinMesh : CubicMesh
    {
        public static float radis = 0.004f;
        public static float yrot = 0;
        public static float rotspeed = (float)Math.PI;

        public CoinMesh(Vector3 pos) : base(pos, new Vector3(radis,radis,0.0005f), Color.Gold) { }
    }
}

