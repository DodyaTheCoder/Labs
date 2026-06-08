using ComputeSharp;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Laba7
{
    [GeneratedComputeShaderDescriptor]
    [ThreadGroupSize(DefaultThreadGroupSizes.XY)]
    internal readonly partial struct RastShader : IComputeShader
    {
        public readonly ReadWriteTexture2D<float> zBuff;
        public readonly ReadWriteTexture2D<uint> pixelBuff;

        public readonly Float2 p1, p2, p3;
        public readonly float iz1, iz2, iz3;
        public readonly uint col;

        public readonly int ScreenW;
        public readonly int ScreenH;

        public static Float3 BaryAllen(float x, float y, Float2 a, Float2 b, Float2 c) {
            float d = (b.X - c.X)*(a.Y - c.Y) - (b.Y-c.Y)*(a.X-c.X);

            float w1 = ((b.X - c.X)*(y - c.Y) - (b.Y-c.Y)*(x-c.X))/d;
            float w2 = ((c.X - a.X)*(y - a.Y) - (c.Y-a.Y)*(x-a.X))/d;
            float w3 = 1 - w1 - w2;

            return new Float3(w1, w2, w3);
        }

        public void Execute() {
            int x = ThreadIds.X;
            int y = ThreadIds.Y;

            float px = x + 0.5f; float py = y + 0.5f;

            Float3 Flash = BaryAllen(px, py, p1, p2, p3);

            if (Flash.X >= 0 && Flash.Y >= 0 && Flash.Z >= 0)
            {
                float InterpInvZ = Flash.X * iz1 + Flash.Y * iz2 + Flash.Z * iz3;

                if (InterpInvZ > zBuff[ThreadIds.XY])
                {

                    pixelBuff[ThreadIds.XY] = col;

                    zBuff[ThreadIds.XY] = InterpInvZ;
                }
            }
        }
    }
}
