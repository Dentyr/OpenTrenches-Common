using Godot;
using MessagePack;

namespace OpenTrenches.Common.Contracts.DTO;

[MessagePackObject]
public class CharacterDTO : IDTO
{
    [Key(0)]
    public Vector3 Position { get; set; } = new (0, 10, 0);

    [Key(1)]
    public float Health { get; } = 10f;
}
public enum CharacterAttribute
{
    Position,
    Health,
}