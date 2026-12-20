namespace Minecraft.Terrain.Block;

// TODO: We should not handle the type of the block like this.
// Instead we should consider something like just relying on the block's class definition and
// abstracting the properties of the block to things that define it's behaviour

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
public enum BlockId : ushort
{
    Air = 0,

    Grass = 1,
    Dirt = 2,
    Stone = 3,

    Water = 10,

    CoalOre = 20,
    IronOre = 21,
    CopperOre = 22,

    Wood = 50,

    TallGrass = 100,
    Flower = 101,
    Log = 102,
    Leaves = 103
}
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
