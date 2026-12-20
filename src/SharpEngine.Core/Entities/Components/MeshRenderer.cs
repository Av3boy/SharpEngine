using SharpEngine.Core.Components.Properties;
using SharpEngine.Core.Components.Properties.Meshes;
using SharpEngine.Core.Entities.Interfaces;

using System;

namespace SharpEngine.Core.Entities.Components;

/// <summary>
///     Represents a data container for representing a mesh with a material.
/// </summary>
public class MeshRenderer : IComponent
{
    /// <summary>
    ///     Initializes a new instance of <see cref="MeshRenderer"/>.
    /// </summary>
    /// <param name="model">The model to render.</param>
    /// <param name="material">The material applied to the model.</param>
    public MeshRenderer(Model model, Material material)
    {
        Model = model;
        Material = material;
    }

    /// <summary>Gets the model to be rendered.</summary>
    public Model Model { get; }

    /// <summary>Gets the mesh to be rendered.</summary>
    [Obsolete("The Model property is obsolete. Use the Mesh property instead.")]
    public Mesh Mesh { get; } = null!;

    /// <summary>Gets the material to render the mesh.</summary>
    public Material Material { get; }
}