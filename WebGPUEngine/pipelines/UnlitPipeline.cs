using Silk.NET.WebGPU;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using WebGPUEngine.buffers;
using WebGPUEngine.utils;

namespace WebGPUEngine.pipelines
{
    public unsafe class UnlitRenderPipeline : IDisposable
    {
        private readonly Engine engine;
        private RenderPipeline* renderPipeline;

        public UnlitRenderPipeline(Engine engine)
        {
            this.engine = engine;
        }
        public void Initialize()
        {
            ShaderModule* shaderModule = WebGPUUtil.ShaderModule.Create(engine, "..\\..\\..\\Shaders\\unlit.wgsl");

            renderPipeline = WebGPUUtil.RenderPipeline.Create(engine, shaderModule);

            engine.WGPU.ShaderModuleRelease(shaderModule); // release resources
        }

        public void Render(VertexBuffer vertexBuffer)
        {
            engine.WGPU.RenderPassEncoderSetPipeline(engine.CurrentRenderPassEncoder, renderPipeline);

            //set buffer
            engine.WGPU.RenderPassEncoderSetVertexBuffer(engine.CurrentRenderPassEncoder, 0, vertexBuffer.Buffer, 0, vertexBuffer.Size);

            engine.WGPU.RenderPassEncoderDraw(engine.CurrentRenderPassEncoder, 3, 1, 0, 0);
        }


        public void Dispose()
        {
            engine.WGPU.RenderPipelineRelease(renderPipeline);
        }
    }
}
 