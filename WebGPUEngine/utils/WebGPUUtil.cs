using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace WebGPUEngine.utils
{
    public unsafe class WebGPUUtil
    {
        public static BufferUtil Buffer { get; } = new BufferUtil();
        public static ShaderModuleUtil ShaderModule { get; } = new ShaderModuleUtil();
        public static RenderPipelineUtil RenderPipeline { get; } = new RenderPipelineUtil();

    }
}
