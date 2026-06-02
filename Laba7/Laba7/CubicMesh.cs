using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Laba7
{
    internal class CubicMesh
    {
        public (Vector3, Vector3, Vector3, Vector3, Vector3)[] Walls = new (Vector3, Vector3, Vector3, Vector3, Vector3)[6];
        public Vector3 loc;
        public Color col;

       public CubicMesh(Vector3 pos, Vector3 diag, Color col)
       {
            this.col = col;
            loc = pos;

            Walls[0] = (
                new(pos.X+diag.X,pos.Y+diag.Y,pos.Z+diag.Z), 
                new(pos.X-diag.X,pos.Y+diag.Y,pos.Z+diag.Z),
                new(pos.X-diag.X,pos.Y-diag.Y,pos.Z+diag.Z),
                new(pos.X+diag.X,pos.Y-diag.Y,pos.Z+diag.Z),
                pos + new Vector3(0,0,diag.Z));

            Walls[1] = (
                new(pos.X + diag.X, pos.Y + diag.Y, pos.Z - diag.Z),
                new(pos.X - diag.X, pos.Y + diag.Y, pos.Z - diag.Z),
                new(pos.X - diag.X, pos.Y - diag.Y, pos.Z - diag.Z),
                new(pos.X + diag.X, pos.Y - diag.Y, pos.Z - diag.Z),
                pos + new Vector3(0, 0, -diag.Z));

            Walls[2] = (
                new(pos.X + diag.X, pos.Y + diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y + diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y + diag.Y, pos.Z - diag.Z),
                new(pos.X + diag.X, pos.Y + diag.Y, pos.Z - diag.Z),
                pos + new Vector3(0, diag.Y, 0));

            Walls[3] = (
                new(pos.X + diag.X, pos.Y - diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y - diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y - diag.Y, pos.Z - diag.Z),
                new(pos.X + diag.X, pos.Y - diag.Y, pos.Z - diag.Z),
                pos + new Vector3(0, -diag.Y, 0));

            Walls[4] = (
                new(pos.X + diag.X, pos.Y + diag.Y, pos.Z + diag.Z),
                new(pos.X + diag.X, pos.Y - diag.Y, pos.Z + diag.Z),
                new(pos.X + diag.X, pos.Y - diag.Y, pos.Z - diag.Z),
                new(pos.X + diag.X, pos.Y + diag.Y, pos.Z - diag.Z),
                pos + new Vector3(diag.X, 0, 0));

            Walls[5] = (
                new(pos.X - diag.X, pos.Y + diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y - diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y - diag.Y, pos.Z - diag.Z),
                new(pos.X - diag.X, pos.Y + diag.Y, pos.Z - diag.Z),
                pos + new Vector3(-diag.X, 0, 0));
        }
    }
}
