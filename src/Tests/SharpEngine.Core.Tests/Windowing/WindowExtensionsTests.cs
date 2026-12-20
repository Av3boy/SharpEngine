using Moq;
using SharpEngine.Core.Interfaces;
using SharpEngine.Core.Windowing;
using Silk.NET.Core.Contexts;
using SilkWindowing = Silk.NET.Windowing;
using Xunit;
using SharpEngine.Core.Entities.Views.Settings;
using SharpEngine.Core.Scenes;

namespace SharpEngine.Core.Tests.Windowing;

// TODO: The two tests are failing here because the shared group key is set correctly by the initialization logic,
// but the scenarios are not mocked correctly.
public class WindowExtensionsTests
{
    private Window _window = null!;

    public WindowExtensionsTests()
    {
        var sceneMock = new Mock<Scene>();
        _window = new Mock<Window>(sceneMock.Object, new DefaultViewSettings()
        {
            WindowOptions = new Silk.NET.Windowing.WindowOptions()
            {
                SharedContext = new Mock<IGLContext>().Object,
                //GLContext = new Mock<IGLContext>().Object
            }
        }).Object;

        _window.CurrentWindow = new Mock<SilkWindowing.IWindow>().Object;

        // TODO: This needs to be set up correctly in the mock.
        // _window.GLContext = new Mock<IGLContext>().Object;

        // TODO: Mock the initialize logic to populate the shared context and GL context correctly.
        _window.Initialize();
    }

    [Fact]
    public void GetShareGroupKey_ReturnsSharedContext_WhenAvailable()
    {
        // Act
        // SetupWindowMock(null);
        var key = _window.GetShareGroupKey();

        // Assert
        Assert.NotNull(_window.SharedContext);
        Assert.Equal(_window.SharedContext, key);
    }

    [Fact]
    public void GetShareGroupKey_ReturnsGLContext_WhenSharedContextNotAvailable()
    {
        // Act
        // SetupWindowMock(null);
        var key = _window.GetShareGroupKey();

        // Assert
        Assert.Null(_window.SharedContext);

        Assert.NotNull(_window.GLContext);
        Assert.Equal(_window.GLContext, key);
    }

    [Fact]
    public void GetShareGroupKey_Returns_windowObject_WhenAvailable()
    {
        // Act
        // SetupWindowMock(null);
        var key = _window.GetShareGroupKey();

        // Assert
        Assert.Null(_window.SharedContext);
        Assert.Null(_window.GLContext);

        Assert.Equal(_window, key);
    }

    // public static object GetShareGroupKey(this _window _window)
    //     => (object?)_window.SharedContext ?? (object?)_window.GLContext ?? _window;
}
