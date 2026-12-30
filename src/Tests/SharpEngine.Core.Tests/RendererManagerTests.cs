using FluentAssertions;
using SharpEngine.Core.Entities.Views;
using SharpEngine.Core.Interfaces;
using SharpEngine.Core.Renderers;
using SharpEngine.Core.Scenes;
using Xunit;

namespace SharpEngine.Core.Tests;

public class RendererManagerTests
{
    [Fact]
    public void Run_WithoutRegisteredRenderers_RunsTheCreatedOnes()
    {
        // The other renderers need OpenGL.
        var manager = new RendererManager(new DefaultSettings { RendererFlags = RenderFlags.Text });
        var camera = CameraView.CreateDefault();

        var renderers = manager.CreateRenderers(camera, new Scene());
        manager.Run();

        renderers.OfType<Renderer>().Should().ContainSingle();
        renderers.OfType<TestRenderer>().Should().ContainSingle().Which.Frames.Should().Be(1);
        manager.CreateRenderers(camera, new Scene()).Should().BeSameAs(renderers);
    }

    private sealed class TestRenderer(CameraView camera, ISettings settings, Scene scene) : RendererBase(settings)
    {
        public int Frames { get; private set; }
        public CameraView Camera { get; } = camera;
        public Scene Scene { get; } = scene;

        public override RenderFlags RenderFlag => RenderFlags.Text;

        public override Task Render()
        {
            Frames++;
            return Task.CompletedTask;
        }
    }
}
