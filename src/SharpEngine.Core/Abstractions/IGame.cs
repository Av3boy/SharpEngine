using SharpEngine.Core.Entities.Views;
using SharpEngine.Core.Entities.Views.Settings;
using SharpEngine.Core.Enums;
using SharpEngine.Core.Interfaces;
using SharpEngine.Core.Numerics;
using SharpEngine.Core.Scenes;
using SharpEngine.Core.Windowing;

using Silk.NET.Input;
using System;

namespace SharpEngine.Core.Abstractions;

/// <summary>
///     Contains definitions the Game class must implement.
///     To consider: move into a abstract class so that the game doesn't necessarily have to implement all methods.
/// </summary>
public abstract class Game
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Game" />.
    /// </summary>
    /// <remarks>
    ///     Sets up a default scene and camera.
    /// </remarks>
    public Game()
    {
        SceneManager = new SceneManager(new Scene());
        Camera = new(new Vector3(0), new DefaultViewSettings());
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Game" />.
    /// </summary>
    /// <remarks>
    ///     Sets up a default camera.
    /// </remarks>
    public Game(Scene scene)
    {
        SceneManager = new SceneManager(scene);
        Camera = new(new Vector3(0), new DefaultViewSettings());
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Game" />.
    /// </summary>
    public Game(Scene scene, CameraView camera)
        : this(new SceneManager(scene), camera) { }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Game" /> that uses an existing scene manager.
    /// </summary>
    /// <param name="sceneManager">Contains the scene of the game.</param>
    /// <param name="camera">The camera of the game.</param>
    public Game(SceneManager sceneManager, CameraView camera)
    {
        SceneManager = sceneManager;
        Camera = camera;
    }

    /// <summary>
    ///     Gets or sets the core settings of the game.
    /// </summary>
    public ISettings CoreSettings { get; init; } = new DefaultSettings();

    /// <summary>
    ///     Gets or sets the camera of the game.
    /// </summary>
    public CameraView Camera { get; set; } = CameraView.CreateDefault();

    /// <summary>
    ///     Gets the manager that loads other scenes while the game is running.
    /// </summary>
    public SceneManager SceneManager { get; }

    /// <summary>
    ///     Gets or sets the scene loaded in the game.
    /// </summary>
    public Scene Scene { get => SceneManager.ActiveScene; init => SceneManager.Load(value); }

    /// <summary>
    ///     Gets the main window.
    /// </summary>
    public Window Window
    {
        get => field ?? throw new InvalidOperationException("The game window has not been assigned yet.");
        set;
    }
    /// <summary>
    ///     Executed when a mouse button is pressed.
    /// </summary>
    public virtual void HandleMouseDown(IMouse mouse, MouseButton button) { }

    /// <summary>
    ///     A method executed when the mouse state is changed
    /// </summary>
    /// <param name="mouse">The state of the mouse on the current frame.</param>
    public virtual void HandleMouse(IMouse mouse) { }

    /// <summary>
    ///     Gets or sets the event executed when the mouse wheel is scrolled.
    /// </summary>
    /// <param name="direction">The direction the wheel was scrolled.</param>
    /// <param name="scrollWheel">Contains information about the scroll wheel changes during the current frame.</param>
    public virtual void HandleMouseWheel(MouseWheelScrollDirection direction, ScrollWheel scrollWheel) { }

    /// <summary>
    ///     Executed when a key is pressed.
    /// </summary>
    /// <param name="input">The state of the keyboard on the current frame.</param>
    /// <param name="deltaTime">The time since the last frame.</param>
    public virtual void HandleKeyboard(IKeyboard input, double deltaTime) { }

    /// <summary>
    ///     Executed when the game is first loaded.
    /// </summary>
    public virtual void Initialize() { }

    /// <summary>
    ///    Executed each frame.
    /// </summary>
    /// <param name="deltaTime">The time since the last frame.</param>
    /// <param name="input">The input context for the current frame.</param>
    public virtual void Update(double deltaTime, IInputContext input) { }

    /// <summary>
    ///     Executes after a frame has been rendered.
    /// </summary>
    /// <param name="frame">The rendered frame.</param>
    public virtual void OnAfterRender(Frame frame) { }
}
