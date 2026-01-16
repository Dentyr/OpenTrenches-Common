using Godot;
using MessagePack;

namespace OpenTrenches.Common.Contracts.DTO;

[MessagePackObject]
public class CharacterDTO(ushort ID, Vector3 Position, float Health) : AbstractDTO
{
    [Key(0)]
    public ushort ID { get; } = ID;

    [Key(1)]
    public Vector3 Position { get; } = Position;

    [Key(2)]
    public float Health { get; } = Health;
}
public enum CharacterAttribute : byte
{
    Position,
    Health,
}

public static class CharacterUpdateHelper
{
    public static Update ToPositionUpdate(Vector3 position) => new((byte)CharacterAttribute.Position, Serialization.Serialize(position));
    public static Vector3 FromPositionUpdate(byte[] position) => Serialization.Deserialize<Vector3>(position);

    public static Update ToHealthUpdate(Vector3 position) => new((byte)CharacterAttribute.Position, Serialization.Serialize(position));
    public static float FromHealthUpdate(byte[] position) => Serialization.Deserialize<float>(position);
}