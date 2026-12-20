using SharpEngine.Core.Components.Properties;
using SharpEngine.Core.Textures;
using Shader = SharpEngine.Core.Shaders.Shader;

namespace SharpEngine.Core.Entities;

/// <summary>
///     Contains extension methods for the <see cref="Material"/> class.
/// </summary>
public static class MaterialExtensions
{
    /// <summary>
    ///     Creates the default material using the debug texture and the specified shader.
    /// </summary>
    /// <param name="shader">The shader assigned to the default material.</param>
    /// <returns>The default material configured with the debug texture and specified shader.</returns>
    public static Material Default(Shader shader)
    {
        var debugTexture = TextureService.Instance.LoadTexture(Defaults.Defaults.DebugTexture);
        var material = new Material("defaultMaterial", debugTexture) { Shader = shader };
        return material;
    }
}