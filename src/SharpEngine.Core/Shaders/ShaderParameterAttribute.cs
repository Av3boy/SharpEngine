using SharpEngine.Core.Shaders.Rendering;
using System;

namespace SharpEngine.Core.Shaders;

/// <summary>
///     Identifies a property or field as a shader parameter.
/// </summary>
/// <remarks>Specifies the shader parameter name, data type, and update frequency.</remarks>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public sealed class ShaderParameterAttribute : Attribute
{
    /// <summary>
    ///     Gets the name associated with the shader parameter. 
    /// </summary>
    /// <remarks>
    ///     This name is used to link the property or field to the corresponding shader parameter in the shader program.
    /// </remarks>
    public string Name { get; }

    /// <summary>Gets the data type of the shader parameter.</summary>
    public ShaderParameterType Type { get; }

    /// <summary>Gets the frequency at which the shader parameter should be updated.</summary>
    public ShaderUpdateFrequency Frequency { get; }

    /// <summary>
    ///     Initializes a new instance of the <see cref="ShaderParameterAttribute"/>.
    /// </summary>
    /// <param name="name">The name of the shader parameter.</param>
    /// <param name="type">The shader parameter type.</param>
    /// <param name="frequency">The frequency at which the shader parameter is updated.</param>
    public ShaderParameterAttribute(string name, ShaderParameterType type = ShaderParameterType.Unknown, ShaderUpdateFrequency frequency = ShaderUpdateFrequency.PerObject)
    {
        Name = name;
        Type = type;
        Frequency = frequency;
    }
}