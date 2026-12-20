using Minecraft.Terrain.Block;

namespace Minecraft.Terrain;

/// <summary>
///     Contains data for a chunk, including the blocks and height map.
/// </summary>
public sealed class ChunkData
{
    private readonly BlockId[,,] _blocks;
    private readonly int[,] _heightMap;

    /// <summary>
    ///     Initializes a new instance of <see cref="ChunkData"/> with the specified size and height.
    /// </summary>
    /// <param name="size">The size of the chunk.</param>
    /// <param name="height">The height of the chunk.</param>
    public ChunkData(int size, int height)
    {
        Size = size;
        Height = height;

        _blocks = new BlockId[size, height, size];
        _heightMap = new int[size, size];
    }

    /// <summary>Gets the size of the chunk.</summary>
    public int Size { get; }

    /// <summary>Gets the height of the chunk.</summary>
    public int Height { get; }

    /// <summary>
    ///     Gets the block identifier at the specified coordinates.
    /// </summary>
    /// <param name="x">The block's X-coordinate.</param>
    /// <param name="y">The block's Y-coordinate.</param>
    /// <param name="z">The block's Z-coordinate.</param>
    /// <returns>The block identifier at the specified coordinates.</returns>
    public BlockId GetBlock(int x, int y, int z)
        => _blocks[x, y, z];

    /// <summary>
    ///     Sets the block at the specified coordinates.
    /// </summary>
    /// <param name="x">The zero-based X-coordinate.</param>
    /// <param name="y">The zero-based Y-coordinate.</param>
    /// <param name="z">The zero-based Z-coordinate.</param>
    /// <param name="block">The block to place at the specified coordinates.</param>
    public void SetBlock(int x, int y, int z, BlockId block)
        => _blocks[x, y, z] = block;

    /// <summary>
    ///     Gets the height at the specified coordinates.
    /// </summary>
    /// <param name="x">The x-coordinate.</param>
    /// <param name="z">The z-coordinate.</param>
    /// <returns>The height at the specified coordinates.</returns>
    public int GetHeight(int x, int z) 
        => _heightMap[x, z];

    /// <summary>
    ///     Sets the height at the specified map coordinates.
    /// </summary>
    /// <param name="x">The x-coordinate of the height map.</param>
    /// <param name="z">The z-coordinate of the height map.</param>
    /// <param name="height">The height to assign at the specified coordinates.</param>
    public void SetHeight(int x, int z, int height) 
        => _heightMap[x, z] = height;
}