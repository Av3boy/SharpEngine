using System;
using System.IO;
using System.Threading;

namespace SharpEngine.Core.Scenes;

/// <summary>
///     Keeps track of the active scene and switches to another one at any time.
/// </summary>
/// <remarks>
///     While a window is showing the scene, it's switched at the start of the next frame, so that a scene never changes in the middle of one.
///     Otherwise, it's switched immediately.
/// </remarks>
public class SceneManager
{
    private Scene? _pendingScene;

    /// <summary>
    ///     Initializes a new instance of <see cref="SceneManager"/>.
    /// </summary>
    /// <param name="scene">The first active scene.</param>
    public SceneManager(Scene scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ActiveScene = scene;
    }

    /// <summary>
    ///     Gets the scene that is currently used by the windows, renderers and the game.
    /// </summary>
    public Scene ActiveScene { get; private set; }

    /// <summary>
    ///     Gets or sets whether a new scene has to wait for <see cref="ApplyPendingScene"/>.
    /// </summary>
    internal bool IsShown { get; set; }

    /// <summary>
    ///     An event executed before the given scene is replaced. It's still the active one.
    /// </summary>
    public event Action<Scene>? SceneUnloading;

    /// <summary>
    ///     An event executed when the given scene has become the active one.
    /// </summary>
    public event Action<Scene>? SceneLoaded;

    /// <summary>
    ///     Loads a scene from a file and makes it the active one.
    /// </summary>
    /// <remarks>If the file can't be loaded, the active scene doesn't change.</remarks>
    /// <param name="sceneFile">The path of the scene file.</param>
    /// <returns>The loaded scene.</returns>
    /// <exception cref="IOException">Thrown when the file can't be read.</exception>
    /// <exception cref="System.Text.Json.JsonException">Thrown when the file isn't a valid scene.</exception>
    /// <exception cref="InvalidDataException">Thrown when the file is empty.</exception>
    public Scene Load(string sceneFile)
    {
        sceneFile = Path.GetFullPath(sceneFile);

        var scene = Scene.Load(sceneFile) ?? throw new InvalidDataException($"'{sceneFile}' doesn't contain a scene.");
        Load(scene);

        return scene;
    }

    /// <summary>
    ///     Makes the given scene the active one.
    /// </summary>
    /// <remarks>If several scenes are loaded during the same frame, only the last one is used.</remarks>
    /// <param name="scene">The scene to use.</param>
    public void Load(Scene scene)
    {
        ArgumentNullException.ThrowIfNull(scene);

        Volatile.Write(ref _pendingScene, scene);

        if (!IsShown)
            ApplyPendingScene();
    }

    /// <summary>
    ///     Switches to the scene that was loaded since the last frame, if any.
    /// </summary>
    internal void ApplyPendingScene()
    {
        // Runs every frame, so avoid the interlocked operation unless there is something to do.
        if (Volatile.Read(ref _pendingScene) is null)
            return;

        var scene = Interlocked.Exchange(ref _pendingScene, null);
        if (scene is null || scene == ActiveScene)
            return;

        try
        {
            SceneUnloading?.Invoke(ActiveScene);
        }
        finally
        {
            // A failing subscriber must not keep the old scene active.
            ActiveScene = scene;
        }

        SceneLoaded?.Invoke(scene);
    }
}
