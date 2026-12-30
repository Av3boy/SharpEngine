using Minecraft.Terrain.Block;
using SharpEngine.Core.Components.Properties;
using SharpEngine.Core.Entities.Lights;
using SharpEngine.Core.Numerics;
using SharpEngine.Core.Numerics.Noise;
using SharpEngine.Core.Scenes;

using System;
using System.Collections.Generic;
using System.Linq;

namespace Minecraft.Terrain;

/// <summary>
///     Generates a five-by-five grid of terrain chunks and adds the resulting blocks and scene lighting.
/// </summary>
public sealed class TerrainGenerator_New
{
    private readonly INoiseGenerator _terrainNoise = new PerlinNoiseGenerator(seed: 1234)
    {
        Scale = 32f,
        Octaves = 5,
        Persistence = 0.45f,
        Lacunarity = 2f
    };

    private readonly INoiseGenerator _caveNoise = new PerlinNoiseGenerator(seed: 5678)
    {
        Scale = 18f,
        Octaves = 3,
        Persistence = 0.5f,
        Lacunarity = 2f
    };

    // TODO: Make these settings tweakable
    private readonly INoiseGenerator _oreNoise = new PerlinNoiseGenerator(seed: 1234)
    {
        Scale = 32f,
        Octaves = 5,
        Persistence = 0.45f,
        Lacunarity = 2f
    };

    // TODO: Make these settings tweakable
    private readonly INoiseGenerator _foliageNoise = new PerlinNoiseGenerator(seed: 5678)
    {
        Scale = 18f,
        Octaves = 3,
        Persistence = 0.5f,
        Lacunarity = 2f
    };

    private readonly IReadOnlyList<IChunkGenerationLayer> _layers;

    private readonly Scene _scene;

    private readonly SceneNode _lightsNode;
    private readonly SceneNode _blocksNode;

    internal TerrainGenerator_New(Scene scene, SceneNode blocksNode, IEnumerable<IChunkGenerationLayer>? layers = null)
    {
        _scene = scene;
        _lightsNode = _scene.Root.AddChild<Transform, Vector3>("Lights");
        _blocksNode = blocksNode;
        _layers = layers?.ToArray() ?? [];
    }

    internal void InitializeWorld()
    {
        InitializeLights();
        InitializeChunks();
    }

    private void InitializeLights()
    {
        _ = _lightsNode.AddChild(new DirectionalLight());

        _ = _lightsNode.AddChild(
            new PointLight(new Vector3(0.7f, 0.2f, 2.0f), 0),
            new PointLight(new Vector3(2.3f, -3.3f, -4.0f), 1),
            new PointLight(new Vector3(-4.0f, 2.0f, -12.0f), 2),
            new PointLight(new Vector3(0.0f, 0.0f, -3.0f), 3)
        );

        _ = _lightsNode.AddChild(new SpotLight()
        {
            Ambient = new Vector3(0.0f, 0.0f, 0.0f),
            Diffuse = new Vector3(1.0f, 1.0f, 1.0f),
            Specular = new Vector3(1.0f, 1.0f, 1.0f),
        });
    }

    private void InitializeChunks()
    {
        const int chunkSize = 16;
        const int numChunks = 5;

        for (int chunkZ = 0; chunkZ < numChunks; chunkZ++)
        {
            for (int chunkX = 0; chunkX < numChunks; chunkX++)
            {
                var chunkPos = new Vector3(chunkX * chunkSize, 0, chunkZ * chunkSize);

                var context = new ChunkGenerationContext
                {
                    Seed = 1234,
                    ChunkPosition = chunkPos,
                    ChunkSize = chunkSize,
                    MinY = -16,
                    MaxY = 16,
                    WaterLevel = 0,

                    TerrainNoise = _terrainNoise,
                    CaveNoise = _caveNoise,
                    OreNoise = _oreNoise,
                    FoliageNoise = _foliageNoise
                };

                ChunkData chunk = GenerateChunk(context);

                CreateBlocksFromChunkData(chunk, chunkPos);
            }
        }
    }

    private ChunkData GenerateChunk(ChunkGenerationContext context)
    {
        int height = context.MaxY - context.MinY + 1;
        var chunk = new ChunkData(context.ChunkSize, height);

        foreach (IChunkGenerationLayer layer in _layers)
        {
            layer.Generate(context, chunk);
        }

        return chunk;
    }

    private void CreateBlocksFromChunkData(ChunkData chunk, Vector3 chunkPos)
    {
        for (int x = 0; x < chunk.Size; x++)
        {
            for (int y = 0; y < chunk.Height; y++)
            {
                for (int z = 0; z < chunk.Size; z++)
                {
                    BlockId block = chunk.GetBlock(x, y, z);

                    if (block == BlockId.Air)
                        continue;

                    var blockPos = chunkPos + new Vector3(x, y, z);
                    var blockObject = BlockFactory.CreateBlock(block, blockPos, $"Block_{blockPos.X}_{blockPos.Y}_{blockPos.Z}");

                    _ =_blocksNode.AddChild(blockObject);
                }
            }
        }
    }
}