using Godot;
using MessagePack;

namespace OpenTrenches.Common.Contracts.DTO;

[MessagePackObject]
public class WorldChunkDTO(byte[][] Gridmap) : AbstractDTO
{
    [Key(0)]
    public byte[][] Gridmap { get; } = Gridmap;
}
public enum GridTerrain : byte
{
    Dirt,
    Trenchground,
}
public enum GridTilettribute : byte
{
    Terrain,
    Health,

    BuildTarget,
    BuildProgress
}



[MessagePackObject]
public class WorldGridAttributeUpdateDTO(GridTilettribute Attribute, ushort Chunk, byte X, byte Y, byte[] Payload) : AbstractUpdateDTO
{
    public static WorldGridAttributeUpdateDTO CreateTerrain(ushort Chunk, byte X, byte Y, GridTerrain Target) => new(GridTilettribute.Terrain, Chunk, X, Y, Serialization.Serialize(Target));
    public static WorldGridAttributeUpdateDTO CreateHealth(ushort Chunk, byte X, byte Y, float Target) => new(GridTilettribute.Health, Chunk, X, Y, Serialization.Serialize(Target));
    public static WorldGridAttributeUpdateDTO CreateBuildTarget(ushort Chunk, byte X, byte Y, GridTerrain Target) => new(GridTilettribute.BuildTarget, Chunk, X, Y, Serialization.Serialize(Target));
    public static WorldGridAttributeUpdateDTO CreateBuildProgress(ushort Chunk, byte X, byte Y, float Target) => new(GridTilettribute.BuildProgress, Chunk, X, Y, Serialization.Serialize(Target));
    
    [Key(0)]
    public GridTilettribute Attribute { get; } = Attribute;
    [Key(1)]
    public ushort Chunk { get; } = Chunk;
    [Key(2)]
    public byte X { get; } = X;
    [Key(3)]
    public byte Y { get; } = Y;
    [Key(4)]
    public byte[] Payload { get; } = Payload;

}
