using ComputeSharp;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Laba7
{
    [GeneratedComputeShaderDescriptor]
    [ThreadGroupSize(DefaultThreadGroupSizes.XY)]
    internal readonly partial struct RastShader(ReadWriteTexture2D<float> zBuff, ReadWriteTexture2D<uint> pixelBuff, Float2 p1, Float2 p2, Float2 p3, float z1, float z2, float z3, uint col, int ScreenW, int ScreenH) : IComputeShader
    {

        private Float3 BaryAllen(float x, float y, Float2 a, Float2 b, Float2 c) {
            float d = (b.X - c.X)*(a.Y - c.Y) - (b.Y-c.Y)*(a.X-c.X);

            float w1 = ((b.X - c.X)*(y - c.Y) - (b.Y-c.Y)*(x-c.X))/d;
            float w2 = ((c.X - a.X)*(y - a.Y) - (c.Y-a.Y)*(x-a.X))/d;
            float w3 = 1 - w1 - w2;

            return new Float3(w1, w2, w3);
        }

        public void Execute() {
            if (ThreadIds.X >= ScreenW || ThreadIds.Y >= ScreenH) return;

            float iz1 = 1.0f / z1;
            float iz2 = 1.0f / z2;
            float iz3 = 1.0f / z3;

            int x = ThreadIds.X;
            int y = ThreadIds.Y;

            float px = x + 0.5f; float py = y + 0.5f;

            Float3 Flash = BaryAllen(px, py, p1, p2, p3);

            if (Flash.X >= 0 && Flash.Y >= 0 && Flash.Z >= 0)
            {
                float InterpInvZ = Flash.X * iz1 + Flash.Y * iz2 + Flash.Z * iz3;

                if (InterpInvZ > zBuff[ThreadIds.XY])
                {

                    pixelBuff[x, y] = col;

                    zBuff[x, y] = InterpInvZ;
                }
            }
        }
    }
}
