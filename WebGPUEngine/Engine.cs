using Silk.NET.Windowing;
using Silk.NET.WebGPU;
using Silk.NET.Maths;
using System.Runtime.InteropServices;

namespace WebGPUEngine
{
    public unsafe partial class Engine : IDisposable
    {
        private IWindow window;

        private Instance* instance;
        private Surface* surface;
        private Adapter* adapter;


        private CommandEncoder* currentCommandEncoder;

        private SurfaceTexture surfaceTexture;
        private TextureView* surfaceTextureView;

        public event Action OnInitialize;
        public event Action OnRender;
        public event Action OnDispose;
        public WebGPU WGPU { get; private set; }

        public Device* Device { get; private set; }
        public Queue* Queue { get; private set; }

        public TextureFormat PreferredTextureFormat => TextureFormat.Bgra8Unorm;

        public RenderPassEncoder* CurrentRenderPassEncoder { get; private set; }


        private void OnLoad()
        {
        }

        private void OnUpdate(double dt)
        {
        }

        private void Window_OnRender(double dt)
        {
            BeforeRender();

            OnRender?.Invoke();

            AfterRender();
        }

        private void BeforeRender()
        {
            // - QUEUE
            Queue = WGPU.DeviceGetQueue(Device);

            // - COMMAND ENCODER
            currentCommandEncoder = WGPU.DeviceCreateCommandEncoder(Device, null);

            // - SURFACE TEXTURE
            WGPU.SurfaceGetCurrentTexture(surface, ref surfaceTexture);
            surfaceTextureView = WGPU.TextureCreateView(surfaceTexture.Texture, null);

            // - RENDER PASS ENCODER
            RenderPassColorAttachment* colorAttachments = stackalloc RenderPassColorAttachment[1];
            colorAttachments[0].View = surfaceTextureView;
            colorAttachments[0].LoadOp = LoadOp.Clear;
            colorAttachments[0].ClearValue = new Color(0.1, 0.9, 0.9, 1.0);
            colorAttachments[0].StoreOp = StoreOp.Store;

            RenderPassDescriptor renderPassDescriptor = new RenderPassDescriptor();
            renderPassDescriptor.ColorAttachments = colorAttachments;
            renderPassDescriptor.ColorAttachmentCount = 1;

            CurrentRenderPassEncoder = WGPU.CommandEncoderBeginRenderPass(currentCommandEncoder, renderPassDescriptor);
        }

        private void AfterRender()
        {
            // - END RENDER PASS
            WGPU.RenderPassEncoderEnd(CurrentRenderPassEncoder);

            // - FINISH WITH COMMAND ENCODER
            CommandBuffer* commandBuffer = WGPU.CommandEncoderFinish(currentCommandEncoder, null);

            // - PUT ENCODED COMMAND TO QUEUE
            WGPU.QueueSubmit(Queue, 1, &commandBuffer);

            // - PRESENT SURFACE
            WGPU.SurfacePresent(surface);

            // DISPOSE OF RESOURCES
            WGPU.TextureViewRelease(surfaceTextureView);
            WGPU.TextureRelease(surfaceTexture.Texture);
            WGPU.RenderPassEncoderRelease(CurrentRenderPassEncoder);
            WGPU.CommandBufferRelease(commandBuffer);
            WGPU.CommandEncoderRelease(currentCommandEncoder);
        }

        public void Dispose()
        {
            OnDispose?.Invoke();

            WGPU.DeviceDestroy(Device);
            Console.WriteLine("WGPU Device Destroyed.");
            WGPU.SurfaceRelease(surface);
            Console.WriteLine("WGPU Surface Released.");
            WGPU.AdapterRelease(adapter);
            Console.WriteLine("WGPU Adapter Released.");
            WGPU.InstanceRelease(instance);
            Console.WriteLine("WGPU Instance Released.");

        }

    }
}
