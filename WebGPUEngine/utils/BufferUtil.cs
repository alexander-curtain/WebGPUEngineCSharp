using Silk.NET.WebGPU;
using System;
using System.Collections.Generic;
using System.Text;

using WGPUBuffer = Silk.NET.WebGPU.Buffer;

namespace WebGPUEngine.utils
{
    public unsafe class BufferUtil
    {
        public WGPUBuffer* Create(Engine engine, float[] data)
        {
            BufferDescriptor descriptor = new BufferDescriptor();
            descriptor.MappedAtCreation = false;
            uint size = (uint)data.Length * sizeof(float);
            descriptor.Size = size;
            descriptor.Usage = BufferUsage.Vertex | BufferUsage.CopyDst;

            WGPUBuffer* buffer = engine.WGPU.DeviceCreateBuffer(engine.Device, descriptor);

            fixed(float* dataPtr = data)
            {
                engine.WGPU.QueueWriteBuffer(engine.Queue, buffer, 0, dataPtr, size);
            }

            return buffer;
        }
    }
}
