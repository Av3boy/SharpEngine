namespace SharpEngine.Core.Shaders.Rendering;

/// <summary>
///     Describes the frequency at which a shader parameter should be updated during rendering.
/// </summary>
public enum ShaderUpdateFrequency
{
    /// <summary>The shader is set only once.</summary>
    /// <remarks>Use this type when the shader parameter does not change over time.</remarks>
    Static,

    /// <summary>The shader is set once per object.</summary>
    /// <remarks>Use this type when individual objects have different values for the shader parameter.</remarks>
    PerObject,

    /// <summary>The shader is updated every frame.</summary>
    /// <remarks>Use this type when the shader parameter changes every frame.</remarks>
    PerFrame
}
