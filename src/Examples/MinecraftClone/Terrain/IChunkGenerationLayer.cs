namespace Minecraft.Terrain;

/// <summary>
///     Generates terrain data for a chunk.
/// </summary>
public interface IChunkGenerationLayer
{
    /// <summary>
    ///     Generates terrain data for a chunk.
    /// </summary>
    /// <param name="context">The context used to generate the chunk.</param>
    /// <param name="chunk">The chunk data to populate.</param>
    void Generate(ChunkGenerationContext context, ChunkData chunk);
}