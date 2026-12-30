using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using SharpEngine.Core.Renderers;
using SharpEngine.Core.Scenes;
using SharpEngine.Core.Windowing;
using SharpEngine.Core.Handlers;
using SharpEngine.Core.Abstractions;

namespace SharpEngine.Core.DependencyInjection;

/// <summary>
///     Provides window-related dependency injection registrations.
/// </summary>
public static class WindowServiceCollectionExtensions
{
    /// <summary>
    ///     Registers a window factory and an optional configuration callback.
    /// </summary>
    /// <remarks>
    ///     When creating multiple windows the last one created will act as the default window.
    ///     To specify a different default window, try tweaking the <paramref name="isDefaultWindow"/> parameter.
    /// </remarks>
    /// <param name="handler">The window handler registration builder where this window should be addded to.</param>
    /// <param name="factory">Creates the window instance.</param>
    /// <param name="configure">Configures the created window.</param>
    /// <param name="name">The optional registration name.</param>
    /// <param name="isDefaultWindow">Whether this registration should be used as the default app window.</param>
    /// <returns>The service collection.</returns>
    public static HandlerRegistrationBuilder<WindowHandler> AddWindow(
        this HandlerRegistrationBuilder<WindowHandler> handler,
        Func<IServiceProvider, Window>? factory = null,
        Action<IServiceProvider, Window>? configure = null,
        string? name = null,
        bool isDefaultWindow = true)
    {
        ArgumentNullException.ThrowIfNull(handler);

        factory ??= (sp) => CreateWindow(sp, name);

        configure ??= ConfigureWindow;

        return handler.Configure((serviceProvider, windowHandler, engine) =>
        {
            var window = factory(serviceProvider);
            configure(serviceProvider, window);

            windowHandler.AddWindow(window, isDefaultWindow);
        });
    }

    private static void ConfigureWindow(IServiceProvider serviceProvider, Window window)
    {
        var game = serviceProvider.GetRequiredService<Game>();

        window.OnLoaded += game.Initialize;
        window.InputManager.OnHandleMouse += game.HandleMouse;
        window.InputManager.OnUpdate += game.Update;
        window.InputManager.OnHandleKeyboard += game.HandleKeyboard;
        window.InputManager.OnButtonMouseDown += game.HandleMouseDown;
        window.InputManager.HandleMouseWheel += game.HandleMouseWheel;
        window.OnAfterRender += game.OnAfterRender;

        game.Window = window;
    }

    private static Window CreateWindow(IServiceProvider serviceProvider, string? name)
    {
        var game = serviceProvider.GetRequiredService<Game>();
        var scene = serviceProvider.GetRequiredService<Scene>();
        var windowLogger = serviceProvider.GetRequiredService<ILogger<Window>>();
        var renderers = serviceProvider.GetServices<RendererBase>();

        // The game may have been created with another scene. The registered one is shown, so the game has to use it as well.
        game.SceneManager.Load(scene);

        var window = new Window(game.SceneManager, game.Camera.Settings, game.Camera, windowLogger, renderers);

        if (!string.IsNullOrWhiteSpace(name))
            window.Title = name;

        return window;
    }
}
