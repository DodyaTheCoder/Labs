using ComputeSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace Laba7
{
    [ThreadGroupSize(DefaultThreadGroupSizes.X)]
    [GeneratedComputeShaderDescriptor]
    public readonly partial struct ClearBufferShader(ReadWriteBuffer<float> buffer1, ReadWriteBuffer<uint> buffer2) : IComputeShader
    {
        public void Execute()
        {
            buffer1[ThreadIds.X] = 0.0f;
            buffer2[ThreadIds.X] = 0;
        }
    }
}
