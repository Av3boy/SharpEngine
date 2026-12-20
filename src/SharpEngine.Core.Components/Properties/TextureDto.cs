using Texture = SharpEngine.Core.Components.Properties.Textures.Texture;

namespace SharpEngine.Core.Components.Properties;

/// <summary>
///     Represents a texture and the file path associated with it.
/// </summary>
public record TextureDto
{
    /// <summary>
    ///     Initializes a texture data transfer object with a file path and an optional texture.
    /// </summary>
    /// <param name="path">The file path associated with the texture.</param>
    /// <param name="texture">The texture to associate with the path, or <see langword="null"/> if no texture is provided.</param>
    public TextureDto(string path, Texture? texture = null)
    {
        Path = path;
        Texture = texture;
    }

    /// <summary>Gets or sets the file path associated with the texture.</summary>
    public string Path { get; set; }

    /// <summary>Gets or sets the texture associated with the file path.</summary>
    public Texture? Texture { get; set; }
}
