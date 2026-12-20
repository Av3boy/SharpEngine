namespace SharpEngine.Core.Shaders.Rendering;

/// <summary>
///     Specifies the data type of a shader parameter.
/// </summary>
public enum ShaderParameterType
{
    /// <summary>A 32-bit signed integer.</summary>
    Int,

    /// <summary>The data is a 32-bit floating point value.</summary>
    Float,

    /// <summary>Represents a two-dimensional vector.</summary>
    Vec2,

    /// <summary>Represents a three-dimensional vector.</summary>
    Vec3,

    /// <summary>Represents a four-dimensional vector.</summary>
    Vec4,

    /// <summary>Represents a 4x4 matrix.</summary>
    Mat4,

    /// <summary>Represents a texture.</summary>
    Texture,

    /// <summary>Represents an unknown data type.</summary>
    Unknown
}
