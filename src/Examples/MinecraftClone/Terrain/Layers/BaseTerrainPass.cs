using Minecraft.Terrain.Block;

namespace Minecraft.Terrain.Layers;

/// <summary>
///     Generates a base terrain column for each position in a chunk.
/// </summary>
/// <remarks>Assigns grass at the surface, dirt within three blocks below it, stone beneath the dirt layer and at
/// world height zero, and air above the surface.</remarks>
public sealed class BaseTerrainPass : IChunkGenerationLayer
{
    private const int DirtDepth = 3;

    /// <summary>
    ///     Generates terrain for each column in the specified chunk.
    /// </summary>
    /// <param name="context">The context used to determine world-to-local height coordinates.</param>
    /// <param name="chunk">The chunk whose terrain columns are generated.</param>
    public void Generate(ChunkGenerationContext context, ChunkData chunk)
    {
        for (int x = 0; x < chunk.Size; x++)
        {
            for (int z = 0; z < chunk.Size; z++)
            {
                int surfaceWorldY = chunk.GetHeight(x, z);
                int surfaceLocalY = WorldYToLocalY(context, surfaceWorldY);

                GenerateColumn(chunk, x, z, surfaceLocalY);
            }
        }
    }

    private static void GenerateColumn(ChunkData chunk, int x, int z, int surfaceLocalY)
    {
        for (int localY = 0; localY < chunk.Height; localY++)
        {
            BlockId block = GetBlockForLayer(localY, surfaceLocalY);

            chunk.SetBlock(x, localY, z, block);
        }
    }

    private static BlockId GetBlockForLayer(int localY, int surfaceLocalY)
    {
        if (localY > surfaceLocalY)
            return BlockId.Air;

        if (localY == 0)
            return BlockId.Stone;

        int depthFromSurface = surfaceLocalY - localY;

        return depthFromSurface switch
        {
            0 => BlockId.Grass,

            > 0 and <= DirtDepth => BlockId.Dirt,

            _ => BlockId.Stone
        };
    }

    private static int WorldYToLocalY(ChunkGenerationContext context, int worldY) 
        => worldY - context.MinY;
}