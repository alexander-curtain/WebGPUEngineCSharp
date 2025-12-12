using Silk.NET.WebGPU;
using System.Runtime.InteropServices;

namespace WebGPUEngine.utils
{
    public unsafe class ShaderModuleUtil
    {
        public ShaderModule* Create(Engine engine, string filepath)
        {
            string shaderCode = File.ReadAllText(filepath);

            ShaderModuleWGSLDescriptor wgslDescriptor = new ShaderModuleWGSLDescriptor();
            wgslDescriptor.Code = (byte*)Marshal.StringToHGlobalAnsi(shaderCode);
            wgslDescriptor.Chain.SType = SType.ShaderModuleWgslDescriptor;

            ShaderModuleDescriptor descriptor = new ShaderModuleDescriptor();
            descriptor.NextInChain = (ChainedStruct*)&wgslDescriptor;

            //Console.WriteLine("Shader Module Created: " + filepath);

            return engine.WGPU.DeviceCreateShaderModule(engine.Device, descriptor);
        }
    }
}
