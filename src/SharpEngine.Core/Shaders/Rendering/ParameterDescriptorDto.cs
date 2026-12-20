using System;

namespace SharpEngine.Core.Shaders.Rendering;

/// <summary>
///     Represents a data structure that describes a shader parameter for internal usage.
/// </summary>
public sealed class ParameterDescriptorDto
{
    /// <summary>Gets the name of the shader parameter.</summary>
    public string Name { get; }

    /// <summary>Gets the type of the shader parameter.</summary>
    public ShaderParameterType Type { get; }

    /// <summary>Gets the frequency at which the shader parameter should be updated.</summary>
    /// <remarks>Defaults to <see cref="ShaderUpdateFrequency.PerFrame"/>.</remarks>
    public ShaderUpdateFrequency Frequency { get; }

    /// <summary>
    ///     Initializes a new parameter descriptor.
    /// </summary>
    /// <param name="name">The name of the shader parameter.</param>
    /// <param name="type">The shader parameter type.</param>
    /// <param name="updateFrequency">The frequency at which the shader parameter is updated.</param>
    /// <exception cref="ArgumentNullException">name is null.</exception>
    public ParameterDescriptorDto(string name, ShaderParameterType type, ShaderUpdateFrequency updateFrequency = ShaderUpdateFrequency.PerFrame)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Type = type;
        Frequency = updateFrequency;
    }
}
