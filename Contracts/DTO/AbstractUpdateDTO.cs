using MessagePack;
using OpenTrenches.Common.Contracts.DTO;

namespace OpenTrenches.Common.Contracts.DTO;

[MessagePackObject]
[Union(0, typeof(CharacterUpdateDTO))]
public abstract class AbstractUpdateDTO(byte[] Payload)
{
    [Key(1)]
    public byte[] Payload { get; } = Payload;

    [IgnoreMember]
    public virtual bool Streamed => false;
}


public abstract class AbstractUpdateDTO<TAtt>(TAtt Attribute, byte[] Payload) : AbstractUpdateDTO(Payload) where TAtt : struct, Enum
{
    [Key(0)]
    public TAtt Attribute { get; } = Attribute;
}