using MessagePack;

namespace OpenTrenches.Common.Contracts.DTO;


[MessagePackObject]
[Union(0, typeof(CharacterDTO))]
public abstract class AbstractDTO {}