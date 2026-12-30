using SharpEngine.IO;

using System;
using System.Collections.Generic;
using SharpEngine.Core.Numerics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using SharpEngine.Core.Components.Properties;

namespace SharpEngine.Core.Scenes;

/// <summary>
///     Represents a scene in the game.
/// </summary>
public class Scene : SaveableFile<Scene>, IJsonOnDeserialized
{
    /// <summary>The file extension by which saved scenes are associated with.</summary>
    public const string SceneFileExtension = "sharpscene";

    /// <summary>The newest scene file format this version is able to read.</summary>
    public const int CurrentFormatVersion = 1;

    /// <summary>The file used by scenes that haven't been given a save location.</summary>
    private static readonly string DefaultSceneFile = Path.Combine(AppContext.BaseDirectory, $"NewScene.{SceneFileExtension}");

    /// <summary>
    ///     Initializes a new instance of <see cref="Scene"/>.
    /// </summary>
    [Obsolete("Scenes should always be initialized on disc for persistence. Use Scene(string sceneFile) instead.")]
    public Scene() : this(DefaultSceneFile) { }

    /// <summary>
    ///     Initializes a new instance of <see cref="Scene"/>.
    /// </summary>
    /// <remarks>
    ///     This does not access the contents of the file. The file doesn't have to exist. It's created or overwritten when the scene is saved.
    /// </remarks>
    /// <param name="sceneFile">The path to the scene file.</param>
    public Scene(string sceneFile)
    {
        SetFileFullPath(sceneFile);

        // Ensure root and its current subtree know which scene they belong to
        Root.SetSceneRecursive(this);
    }

    /// <summary>
    ///     Gets or sets the version of the file format. Files without a version use the first one.
    /// </summary>
    [JsonPropertyOrder(-2)]
    public int FormatVersion { get; set; } = CurrentFormatVersion;

    /// <summary>
    ///     Gets or sets whether this is the scene of the project that opens first.
    /// </summary>
    [JsonPropertyOrder(-1)]
    public bool IsPrimary { get; set; }

    /// <summary>
    ///     Gets or sets the root node of the scene.
    /// </summary>
    public SceneNode Root
    {
        get;
        set
        {
            field = value;
            field.SetSceneRecursive(this);
        }
    } = new EmptyNode<Transform, Vector3>("Root");

    /// <summary>Gets or sets the nodes in the scene.</summary>
    private List<SceneNode> Nodes { get; set; } = new List<SceneNode>();

    /// <summary>Gets or sets the UI elements in the scene.</summary>
    public List<SceneNode> UIElements { get; set; } = new List<SceneNode>();

    /// <summary>Gets or sets the active element in the scene.</summary>
    /// <remarks>Editor only.</remarks>
    [JsonIgnore]
    public SceneNode? ActiveElement { get; set; }

    /// <summary>
    ///     Revision counter incremented when the scene structure changes.
    /// </summary>
    [JsonIgnore]
    public int Revision { get; private set; }

    /// <summary>
    ///     Event fired when scene structure changes (nodes added/removed).
    /// </summary>
    public event Action? SceneChanged;

    /// <inheritdoc />
    void IJsonOnDeserialized.OnDeserialized()
    {
        if (FormatVersion > CurrentFormatVersion)
            throw new JsonException($"The scene uses file format {FormatVersion}, but this version only supports formats up to {CurrentFormatVersion}. Update SharpEngine to open it.");
    }

    internal void IncrementRevision()
    {
        Revision++;
        SceneChanged?.Invoke();
    }
}