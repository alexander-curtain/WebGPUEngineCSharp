    using WebGPUEngine;
using WebGPUEngine.buffers;
using WebGPUEngine.pipelines;

Engine engine = new Engine();

UnlitRenderPipeline unlitRenderPipeline = new UnlitRenderPipeline(engine);
VertexBuffer vertexBuffer = new VertexBuffer(engine);

engine.OnInitialize += () =>
{
    unlitRenderPipeline.Initialize();
    vertexBuffer.Initialise(new float[]
    {
        -0.5f, -0.5f, 0.0f,     1, 0, 0, 1, // v1
         0.5f, -0.5f, 0.0f,     0, 1, 0, 1, // v2
         0.0f,  0.5f, 0.0f,     0, 0, 1, 1  // v3
    });
};
engine.OnRender += () =>
{
    unlitRenderPipeline.Render(vertexBuffer);
};
engine.OnDispose += () =>
{
    vertexBuffer.Dispose();
};

engine.Initialize();
engine.Dispose();