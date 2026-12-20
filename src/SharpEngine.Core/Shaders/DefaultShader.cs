using Silk.NET.OpenGL;

namespace SharpEngine.Core.Shaders;

/// <summary>
///     Represents a shader program used for rendering objects in the engine without a custom shader assigned.
/// </summary>
public class DefaultShader : Shader
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="DefaultShader"/> class with the specified OpenGL context.
    /// </summary>
    /// <param name="gl">The OpenGL context where the shader will be used.</param>
    public DefaultShader(GL gl) : base(gl, Defaults.Defaults.VertexShader, Defaults.Defaults.FragmentShader, "default") { }

    // public override bool SetAttributes() => true;
}
