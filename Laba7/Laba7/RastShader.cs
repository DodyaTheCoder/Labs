using ComputeSharp;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Laba7
{
    [GeneratedComputeShaderDescriptor]
    [ThreadGroupSize(DefaultThreadGroupSizes.XY)]
    internal readonly partial struct RastShader(ReadWriteBuffer<float> zBuff, ReadWriteBuffer<uint> pixelBuff, Float2 p1, Float2 p2, Float2 p3, float z1, float z2, float z3, uint col, int ScreenW, int ScreenH) : IComputeShader
    {
        private readonly Float4 bounds = new(
            Math.Max(0, (int)Math.Floor(Math.Min(p1.X, Math.Min(p2.X, p3.X)))),
            Math.Min(ScreenW-1, (int)Math.Ceiling(Math.Max(p1.X, Math.Max(p2.X, p3.X)))),
            Math.Max(0, (int)Math.Floor(Math.Min(p1.Y, Math.Min(p2.Y, p3.Y)))),
            Math.Min(ScreenH-1, (int)Math.Ceiling(Math.Max(p1.Y, Math.Max(p2.Y, p3.Y))))
            );


        private Float3 BaryAllen(float x, float y, Float2 a, Float2 b, Float2 c) {
            float d = (b.X - c.X)*(a.Y - c.Y) - (b.Y-c.Y)*(a.X-c.X);

            float w1 = ((b.X - c.X)*(y - c.Y) - (b.Y-c.Y)*(x-c.X))/d;
            float w2 = ((c.X - a.X)*(y - a.Y) - (c.Y-a.Y)*(x-a.X))/d;
            float w3 = 1 - w1 - w2;

            return new Float3(w1, w2, w3);
        }

        public void Execute() {
            if (ThreadIds.X >= ScreenW || ThreadIds.Y >= ScreenH || ThreadIds.X < bounds[0] || ThreadIds.X > bounds[1] || ThreadIds.Y < bounds[2] || ThreadIds.Y > bounds[3]) return;

            int x = ThreadIds.X;
            int y = ThreadIds.Y;

            float iz1 = 1.0f / z1;
            float iz2 = 1.0f / z2;
            float iz3 = 1.0f / z3;


            float px = x + 0.5f; float py = y + 0.5f;

            Float3 Flash = BaryAllen(px, py, p1, p2, p3);

            if (Flash.X >= 0 && Flash.Y >= 0 && Flash.Z >= 0)
            {
                float InterpInvZ = Flash.X * iz1 + Flash.Y * iz2 + Flash.Z * iz3;

                if (InterpInvZ > zBuff[x + y*ScreenW])
                {

                    pixelBuff[x + y*ScreenW] = col;

                    zBuff[x + y*ScreenW] = InterpInvZ;
                }
            }
        }
    }
}
