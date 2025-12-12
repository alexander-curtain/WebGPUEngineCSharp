

using WebGPUEngine.utils;
using WGPUBuffer = Silk.NET.WebGPU.Buffer;

namespace WebGPUEngine.buffers
{
    public unsafe class VertexBuffer : IDisposable
    {
        private readonly Engine engine;

        public VertexBuffer(Engine engine) { this.engine = engine; }

        public WGPUBuffer* Buffer { get; private set; }
        public uint Size {get; private set; }

        public void Initialise(float[] data)
        {
            Size = (uint)data.Length * sizeof(float);
            this.Buffer = WebGPUUtil.Buffer.Create(engine, data);
        }

        public void Dispose()
        {
            engine.WGPU.BufferDestroy(this.Buffer);
        }
    }
}
