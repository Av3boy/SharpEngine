using Minecraft.Terrain.Block;

namespace Minecraft.Terrain.Layers;

/// <summary>
///     Generates cave openings in terrain chunks from three-dimensional cave noise.
/// </summary>
/// <remarks>Preserves the bottom layer and only replaces stone blocks that exceed the cave threshold.</remarks>
public sealed class CavePass : IChunkGenerationLayer
{
    private const float CaveThreshold = 0.68f;

    /// <summary>
    ///     Carves cave blocks throughout the specified chunk.
    /// </summary>
    /// <param name="context">The context used during chunk generation.</param>
    /// <param name="chunk">The chunk whose blocks may be carved.</param>
    public void Generate(ChunkGenerationContext context, ChunkData chunk)
    {
        for (int x = 0; x < chunk.Size; x++)
        {
            for (int y = 0; y < chunk.Height; y++)
            {
                for (int z = 0; z < chunk.Size; z++)
                {
                    TryCarveBlock(context, chunk, x, y, z);
                }
            }
        }
    }

    private static void TryCarveBlock(
        ChunkGenerationContext context,
        ChunkData chunk, int localX, int localY, int localZ)
    {
        if (localY == 0)
            return;

        BlockId block = chunk.GetBlock(localX, localY, localZ);

        if (block != BlockId.Stone)
            return;

        float worldX = context.ChunkPosition.X + localX;
        float worldY = LocalYToWorldY(context, localY);
        float worldZ = context.ChunkPosition.Z + localZ;

        float caveNoise = context.CaveNoise.Sample3D(worldX, worldY, worldZ);

        if (caveNoise <= CaveThreshold)
            return;

        chunk.SetBlock(localX, localY, localZ, BlockId.Air);
    }

    private static int LocalYToWorldY(ChunkGenerationContext context, int localY) 
        => context.MinY + localY;
}