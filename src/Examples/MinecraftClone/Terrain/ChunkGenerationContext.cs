using SharpEngine.Core.Numerics;
using SharpEngine.Core.Numerics.Noise;

namespace Minecraft.Terrain;

/// <summary>
///     Provides the settings and noise generators used to generate a chunk.
/// </summary>
/// <remarks>Contains the seed, position, vertical bounds, water level, and noise sources required to generate
/// terrain, caves, ores, and foliage for a chunk.</remarks>
public sealed class ChunkGenerationContext
{
    /// <summary>Gets or sets the seed used for random chunk generation.</summary>
    public required int Seed { get; init; }

    /// <summary>Gets or sets the position of the chunk.</summary>
    public required Vector3 ChunkPosition { get; init; }

    /// <summary>Gets or sets the size of the chunk.</summary>
    public required int ChunkSize { get; init; }

    /// <summary>Gets or sets the minimum Y coordinate of the chunk.</summary>
    public required int MinY { get; init; }

    /// <summary>Gets or sets the maximum Y coordinate of the chunk.</summary>
    public required int MaxY { get; init; }

    /// <summary>Gets or sets the water level of the chunk.</summary>
    public required int WaterLevel { get; init; }

    /// <summary>Gets or sets the noise generator used for terrain generation.</summary>
    public required INoiseGenerator TerrainNoise { get; init; }

    /// <summary>Gets or sets the noise generator used for cave generation.</summary>
    public required INoiseGenerator CaveNoise { get; init; }

    /// <summary>Gets or sets the noise generator used for ore generation.</summary>
    public required INoiseGenerator OreNoise { get; init; }

    /// <summary>Gets or sets the noise generator used for foliage generation.</summary>
    public required INoiseGenerator FoliageNoise { get; init; }
}