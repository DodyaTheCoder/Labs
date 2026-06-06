using System.Numerics;

namespace Laba7
{
    internal class CubicMesh
    {
        public (Vector3, Vector3, Vector3, Vector3)[] Walls = new (Vector3, Vector3, Vector3, Vector3)[6];
        public Vector3 loc;
        public Color col;
        public Vector3 fatness;
        public Vector3 Afatness;

        public CubicMesh(Vector3 pos, Vector3 diag, Color col)
        {
            this.col = col;
            loc = pos;
            fatness = diag;
            Afatness = new Vector3(1/diag.X, 1/diag.Y, 1/diag.Z);

            Walls[0] = (
                new(pos.X + diag.X, pos.Y + diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y + diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y - diag.Y, pos.Z + diag.Z),
                new(pos.X + diag.X, pos.Y - diag.Y, pos.Z + diag.Z));

            Walls[1] = (
                new(pos.X + diag.X, pos.Y + diag.Y, pos.Z - diag.Z),
                new(pos.X - diag.X, pos.Y + diag.Y, pos.Z - diag.Z),
                new(pos.X - diag.X, pos.Y - diag.Y, pos.Z - diag.Z),
                new(pos.X + diag.X, pos.Y - diag.Y, pos.Z - diag.Z));

            Walls[2] = (
                new(pos.X + diag.X, pos.Y + diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y + diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y + diag.Y, pos.Z - diag.Z),
                new(pos.X + diag.X, pos.Y + diag.Y, pos.Z - diag.Z));

            Walls[3] = (
                new(pos.X + diag.X, pos.Y - diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y - diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y - diag.Y, pos.Z - diag.Z),
                new(pos.X + diag.X, pos.Y - diag.Y, pos.Z - diag.Z));

            Walls[4] = (
                new(pos.X + diag.X, pos.Y + diag.Y, pos.Z + diag.Z),
                new(pos.X + diag.X, pos.Y - diag.Y, pos.Z + diag.Z),
                new(pos.X + diag.X, pos.Y - diag.Y, pos.Z - diag.Z),
                new(pos.X + diag.X, pos.Y + diag.Y, pos.Z - diag.Z));

            Walls[5] = (
                new(pos.X - diag.X, pos.Y + diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y - diag.Y, pos.Z + diag.Z),
                new(pos.X - diag.X, pos.Y - diag.Y, pos.Z - diag.Z),
                new(pos.X - diag.X, pos.Y + diag.Y, pos.Z - diag.Z));
        }
    }
}
