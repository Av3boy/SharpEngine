using SharpEngine.Core.Entities.Views;
using SharpEngine.Core.Entities.Views.Settings;
using SharpEngine.Core.Renderers;
using SharpEngine.Core.Scenes;
using SharpEngine.Telemetry;
using SharpEngine.IO.Extensions;
using SharpEngine.Core.Abstractions;
using Vector3 = SharpEngine.Core.Numerics.Vector3;

using Microsoft.Extensions.Logging;

using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.OpenGL.Extensions.ImGui;
using Silk.NET.Windowing;

using System;
using System.Collections.Generic;
using System.Numerics;

namespace SharpEngine.Core.Windowing;

/// <summary>
///     Represents the game window.
/// </summary>
public class Window : SilkWindow
{
    private bool _initialized;
    private Game? _game;
    private readonly ILogger<Window> _logger;
    
    private IEnumerable<RendererBase> _renderers = [];
    private ImGuiController? _imGuiController;

    /// <summary>Gets the input manager for the window.</summary>
    public InputManager InputManager { get; private set; }

    /// <summary>Gets the shader manager for the window.</summary>
    public ShaderManager ShaderManager { get; private set; }
    
    /// <summary>Gets the renderer manager for the window.</summary>
    public RendererManager RendererManager { get; private set; }

    /// <summary>
    ///     Gets or sets the view for the window.
    /// </summary>
    public readonly CameraView Camera;

    /// <summary>
    ///     The scene that is currently being rendered.
    /// </summary>
    protected Scene Scene => SceneManager.ActiveScene;

    /// <summary>
    ///     Gets the manager that switches the scene shown in the window. Several windows can share the same one.
    /// </summary>
    public SceneManager SceneManager { get; }

    // The scene the renderers use. Compared for each window, as only one of the windows sharing a scene manager switches the scene.
    private Scene? _renderedScene;

    private GL? _gl;
    private static GL? _sharedGl;

    /// <summary>
    ///     Gets the shared OpenGL instance used for resource creation when windows share an OpenGL context.
    /// </summary>
    /// <remarks>
    ///     This is primarily for backward compatibility with code that assumed a single global GL instance.
    ///     For multi-window support, prefer using <see cref="GetGL"/> and ensuring the correct context is current.
    /// </remarks>
    public static GL SharedGL
        => _sharedGl ?? throw new InvalidOperationException("No OpenGL context has been created yet.");

    /// <summary>
    ///     Gets the current OpenGL context.
    /// </summary>
    /// <returns>The OpenGL context for this window.</returns>
    public GL GetGL() => _gl ?? throw new InvalidOperationException($"No OpenGL context could be found for window '{Title}'.");

    /// <summary>
    ///     Initializes a new instance of <see cref="Window"/> that runs a game.
    /// </summary>
    /// <param name="game">The game to run. Its scene is rendered from its camera.</param>
    public Window(Game game)
        : this(game.SceneManager, game.Camera.Settings, game.Camera)
    {
        AttachGame(game);
    }

    /// <summary>
    ///     Initializes a new instance of <see cref="Window"/>.
    /// </summary>
    /// <param name="scene">The scene to be rendered.</param>
    /// <param name="settings">The settings for the window.</param>
    public Window(Scene scene, IViewSettings settings)
        : this(scene, settings, logger: null, renderers: null) { }

    /// <summary>
    ///     Initializes a new instance of <see cref="Window"/>.
    /// </summary>
    /// <param name="camera">The camera the window should render from.</param>
    /// <param name="scene">Contains the game scene.</param>
    /// <param name="settings">The settings for the window.</param>
    public Window(CameraView camera, Scene scene, IViewSettings settings)
        : this(camera, scene, settings, logger: null, renderers: null) { }

    /// <summary>
    ///     Initializes a new instance of <see cref="Window"/>.
    /// </summary>
    /// <param name="camera">The camera the window should render from.</param>
    /// <param name="scene">Contains the game scene.</param>
    /// <param name="settings">The settings for the window.</param>
    /// <param name="logger">The logger for the window. When <see langword="null"/>, a default logger will be used.</param>
    /// <param name="renderers">The renderers for the window.</param>
    public Window(CameraView camera, Scene scene, IViewSettings settings, ILogger<Window>? logger = null, IEnumerable<RendererBase>? renderers = null)
        : this(new SceneManager(scene), settings, camera, logger, renderers) { }

    /// <summary>
    ///     Initializes a new instance of <see cref="Window"/>.
    /// </summary>
    /// <remarks>
    ///     The new window is initialized without a dedicated camera.
    /// </remarks>
    /// <param name="scene">Contains the game scene.</param>
    /// <param name="settings">The settings for the window.</param>
    /// <param name="camera">The camera the window should render from. When <see langword="null"/>, a default camera will be used.</param>
    /// <param name="logger">The logger for the window. When <see langword="null"/>, a default logger will be used.</param>
    /// <param name="renderers">The renderers for the window.</param>
    public Window(Scene scene, IViewSettings settings, CameraView? camera = null, ILogger<Window>? logger = null, IEnumerable<RendererBase>? renderers = null)
        : this(new SceneManager(scene), settings, camera, logger, renderers) { }

    /// <summary>
    ///     Initializes a new instance of <see cref="Window"/> that always shows the active scene.
    /// </summary>
    /// <param name="sceneManager">Contains the scene to show.</param>
    /// <param name="settings">The settings for the window.</param>
    /// <param name="camera">The camera the window should render from. When <see langword="null"/>, a default camera will be used.</param>
    /// <param name="logger">The logger for the window. When <see langword="null"/>, a default logger will be used.</param>
    /// <param name="renderers">The renderers for the window.</param>
    public Window(SceneManager sceneManager, IViewSettings settings, CameraView? camera = null, ILogger<Window>? logger = null, IEnumerable<RendererBase>? renderers = null)
    {
        SceneManager = sceneManager;
        Settings = settings;
        Camera = camera ?? new(Vector3.One, settings);
        _logger = logger ?? LoggingExtensions.CreateLogger<Window>();

        // TODO:
        // Should the developer need to call for a window initialization?
        // Meaning should should we move this project loading part to a separate function?

        InputManager = new InputManager();
        ShaderManager = new ShaderManager(LoggingExtensions.CreateLogger<ShaderManager>());
        RendererManager = new RendererManager(settings, renderers);

        // NOTE: Window initialization is intentionally not performed automatically here.
        // Call InitializeWindow() explicitly when ready to create the underlying native window and load resources.
    }

    /// <summary>
    ///     Makes the window execute the callbacks of a game.
    /// </summary>
    /// <remarks>Attaching the same game again does nothing.</remarks>
    /// <param name="game">The game to run in the window.</param>
    /// <exception cref="InvalidOperationException">Thrown when the window is already running another game.</exception>
    public void AttachGame(Game game)
    {
        ArgumentNullException.ThrowIfNull(game);

        if (_game == game)
            return;

        if (_game is not null)
            throw new InvalidOperationException("The window is already running another game.");

        _game = game;
        game.Window = this;

        OnLoaded += game.Initialize;
        OnAfterRender += game.OnAfterRender;

        InputManager.OnHandleMouse += game.HandleMouse;
        InputManager.OnUpdate += game.Update;
        InputManager.OnHandleKeyboard += game.HandleKeyboard;
        InputManager.OnButtonMouseDown += game.HandleMouseDown;
        InputManager.HandleMouseWheel += game.HandleMouseWheel;
    }

    /// <inheritdoc />
    public override void Initialize()
    {
        if (IsInitialized)
            throw new WindowAlreadyInitializedException(Title);

        CurrentWindow = CreateWindow(Settings.WindowOptions);
        CurrentWindow.Update += deltaTime => OnUpdateFrame(new Frame(deltaTime));
        CurrentWindow.Render += deltaTime => RenderFrame(new Frame(deltaTime));
        CurrentWindow.Resize += OnResize;
        CurrentWindow.Load += OnLoad;
        CurrentWindow.Closing += OnClosing;

        // Ensure the underlying native window is created and initialized.
        // SilkWindow.Initialize calls CurrentWindow.Initialize(); call it here to
        // complete the initialization sequence (create GL context, input, etc.).
        base.Initialize();
    }

    /// <inheritdoc />
    public override void Run(Action onFrame)
    {
        if (!IsInitialized)
            throw new WindowNotInitializedException(this);

        try
        {
            base.Run(onFrame);
            Run();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error running window: {Message}", ex.Message);
        }
    }

    /// <inheritdoc />
    public override void OnLoad()
    {
        if (!IsInitialized)
            throw new WindowNotInitializedException(this);

        try
        {
            SetGL();

            var context = CurrentWindow!.CreateInput();
            InputManager.Set(context);

            CurrentWindow!.MakeCurrent();

            SetWindowIcon(PathExtensions.GetAssemblyPath(IconPath));

            GetGL().ClearColor(BackgroundColor.X, BackgroundColor.Y, BackgroundColor.Z, BackgroundColor.W);

            SceneManager.IsShown = true;
            _renderers = RendererManager.CreateRenderers(Camera, Scene);
            _renderedScene = Scene;

            foreach (var renderer in _renderers)
            {
                renderer.SetScene(Scene);
                renderer.AttachWindow(this);
                renderer.Initialize();
            }

            _imGuiController = new ImGuiController(GetGL(), CurrentWindow, InputManager.Context);

            _initialized = true;
        }
        catch (Exception ex)
        {
            // Nothing can be shown without the resources, so let the caller of Initialize decide what to do.
            _logger.LogError(ex, "Error loading window: {Message}", ex.Message);
            throw;
        }

        base.OnLoad();
    }

    private void SetGL()
    {
        var context = CurrentWindow.CreateOpenGL();
        _gl = context;

        // Capture the first created GL as the shared GL.
        // This enables resource caches to work across windows
        // when those windows are created with a shared OpenGL context.
        _sharedGl ??= context;
    }

    /// <summary>
    ///    Renders the current view and all specified renderers.
    /// </summary>
    /// <param name="frame">Contains information about the previous frame.</param>
    protected void RenderFrame(Frame frame)
    {
        if (!IsInitialized)
            throw new WindowNotInitializedException(this);

        if (!_initialized)
            return;

        try
        {
            UpdateScene();

            // TODO: Figure out a better place for this check so we are able to reduce the time a frame takes to execute
            // Scene.Root.Children.Iterate(node => node.OnInitialized(_gl));

            PreRender(frame);

            _imGuiController?.Update((float)frame.FrameTime);

            GetGL().Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            ToggleWireFrame(Settings.UseWireFrame);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during pre-rendering.");
        }

        try
        {
            ShaderManager.UseShaders();
            RendererManager.Run();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during rendering.");
        }

        try
        {
            AfterRender(frame);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during post render.");
        }

        try
        {
            _imGuiController?.Render();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while rendering ImGui interface.");
        }
    }

    private void UpdateScene()
    {
        SceneManager.ApplyPendingScene();

        if (_renderedScene == Scene)
            return;

        _renderedScene = Scene;
        foreach (var renderer in _renderers)
            renderer.SetScene(Scene);
    }

    /// <summary>
    ///     Toggles the renderer between wireframe and fill mode.
    /// </summary>
    /// <param name="useWireFrame">Determines whether objects should be rendered in wireframe.</param>
    private void ToggleWireFrame(bool useWireFrame)
        => GetGL().PolygonMode(GLEnum.FrontAndBack, useWireFrame ? PolygonMode.Line : PolygonMode.Fill);

    /// <summary>
    ///     Called when a window frame is rendered.
    /// </summary>
    /// <param name="frame">The frame information.</param>
    protected void OnUpdateFrame(Frame frame)
    {
        // Loading has failed if the window is updated before this. Waiting for it here would never end.
        if (!_initialized)
            return;

        if (Settings.PrintFrameRate)
            _logger.LogInformation("FPS: {FrameRate}", frame.FrameRate);

        InputManager.Update(frame);
    }

    /// <summary>
    ///     Called when the window is resized.
    /// </summary>
    /// <param name="size">The new size of the window.</param>
    protected virtual void OnResize(Vector2D<int> size)
    {
        GetGL().Viewport(size);

        if (size != Vector2D<int>.Zero)
            Camera.AspectRatio = (float)size.X / size.Y;
    }

    /// <summary>
    ///     Sets the current scene. While the window is running, it's switched at the start of the next frame.
    /// </summary>
    /// <param name="scene">The contents of the new scene.</param>
    protected virtual void SetScene(Scene scene)
        => SceneManager.Load(scene);

    /// <inheritdoc cref="Matrix4x4.CreateOrthographicOffCenter" />
    public Matrix4x4 CreateOrthographicOffCenter()
        => Matrix4x4.CreateOrthographicOffCenter(Left, Right, Bottom, Top, -1, 1);
}
