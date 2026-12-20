using SharpEngine.Core.Attributes;
using SharpEngine.Core.Components.Properties.Meshes;
using SharpEngine.Core.Entities.Interfaces;
using SharpEngine.Core.Entities.Properties;
using SharpEngine.Core.Entities.Views;
using SharpEngine.Core.Interfaces;
using SharpEngine.Core.Numerics;
using SharpEngine.Core.Scenes;
using SharpEngine.Core.Shaders;
using SharpEngine.Core.Windowing;
using Shader = SharpEngine.Core.Shaders.Shader;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SharpEngine.Core.Entities.Components;
using SharpEngine.Core.Components.Properties;

namespace SharpEngine.Core.Entities;

/// <summary>
///     Represents a game object in the scene.
/// </summary>
public class GameObject : EmptyNode<Transform, Vector3>, IRenderable
{

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    // TODO: Remove these two.
    protected record struct TempShaderDataContainer(string ShaderVertPath, string ShaderFragPath, string ShaderName);
    protected readonly TempShaderDataContainer _tempShaderData;
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

    private readonly MeshRenderer _renderer;

    /// <summary>
    ///     Gets or sets the shader of the game object.
    /// </summary>
    public Shader? Shader { get; set; }

    /// <summary>
    ///     Gets or sets the mesh of the game object.
    /// </summary>
    public Model? Model { get; set; }

    /// <summary>
    ///    Gets or sets the transform of the game object.
    /// </summary>
    public override Transform Transform
    {
        get => _transform;
        set
        {
            _transform = value;
            BoundingBox = BoundingBox.CalculateBoundingBox(_transform);
        }
    }

    private Transform _transform = new();

    /// <summary>
    ///     Gets the bounding box of the game object.
    /// </summary>
    [Inspector(DisplayInInspector = false)]
    public BoundingBox BoundingBox { get; set; } = new BoundingBox(System.Numerics.Vector3.Zero, System.Numerics.Vector3.Zero);

    /// <summary>
    ///     Initializes a new instance of the <see cref="GameObject"/>.
    /// </summary>
    public GameObject() : this(model: null!) { }

    /// <summary>
    ///     Initializes a new instance of the <see cref="GameObject"/> class with a model.
    /// </summary>
    /// <param name="model">The model.</param>
    public GameObject(Model model) : this(model, shader: null!)
    {
        // Shader = ShaderService.Instance.LoadShader(Window.SharedGL, _shaderVertPath, _shaderFragPath, _shaderName);
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="GameObject"/> with specified textures and shaders.
    /// </summary>
    /// <param name="model">The model of the game object.</param>
    /// <param name="shader">The shader to be used by the game object.</param>
    public GameObject(Model model, Shader shader) : base(string.Empty)
    {
        Model = model;
        Shader = shader;

        var material = MaterialExtensions.Default(shader);
        _renderer = new MeshRenderer(model, material);
        Components.Add(_renderer);

        if (shader is not null)
            _tempShaderData = new TempShaderDataContainer(shader.VertPath, shader.FragPath, shader.Name);
        else
            _tempShaderData = new TempShaderDataContainer(Defaults.Defaults.VertexShader, Defaults.Defaults.FragmentShader, "lighting");
    }

    /// <summary>
    ///     Sets shader uniforms for model, view, and projection matrices.
    /// </summary>
    /// <param name="camera">The camera view used to retrieve view and projection matrices.</param>
    protected virtual void SetShaderUniforms(CameraView camera)
    {
        if (Shader is null)
            throw new NullReferenceException(nameof(Shader));

        // TODO: There must be a better way to set the shader uniforms. This is just a temporary solution.

#pragma warning disable IDE0058 // Expression value is never used
        Shader.SetMatrix4(ShaderAttributes.Model, Transform.ModelMatrix);

        // TODO: One of these could be calculated once and "reloaded" if it changes.
        Shader.SetMatrix4(ShaderAttributes.View, camera.GetViewMatrix(), true);
        Shader.SetMatrix4(ShaderAttributes.Projection, camera.GetProjectionMatrix(), true);

#pragma warning restore IDE0058 // Expression value is never used
    }

    /// <inheritdoc />
    public override Task Render(CameraView camera, Window window)
    {
        // TODO: This needs to removed later once fixed.
        if (Model is null || Model.Meshes is null || Model.Meshes.Count == 0)
            return Task.CompletedTask;

        if (Shader is null)
            Shader = ShaderService.Instance.LoadShader(window, _tempShaderData.ShaderVertPath, _tempShaderData.ShaderFragPath, _tempShaderData.ShaderName);

        foreach (var mesh in Model.Meshes)
        {
            mesh.Bind();

            foreach (var texture in mesh.Textures)
                texture.Use();

            Shader.Use();
            SetShaderUniforms(camera);

            foreach (var material in mesh.Materials)
                material.SetUniformValues(Shader);

            mesh.Draw();
        }

        return Task.CompletedTask;
    }
}
