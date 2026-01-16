using MessagePack;
using OpenTrenches.Common.Contracts.DTO;

namespace OpenTrenches.Common.Contracts;

[MessagePackObject]
[Union(0, typeof(CreateDatagram))]
[Union(1, typeof(UpdateDatagram))]
[Union(2, typeof(StreamDatagram))]
[Union(3, typeof(CommandDatagram))]
public abstract class Datagram() {}

/// <summary>
/// Marker Interface for datagrams that should use the ordered reliable channel
/// </summary>
public interface IMessageDatagram{}
/// <summary>
/// Marker Interface for datagrams that should use the ordered channel
/// </summary>
public interface IStreamedDatagram{}

/// <summary>
/// Datagram for generic streamed data
/// </summary>
[MessagePackObject]
public class StreamDatagram(AbstractStreamDTO DTO) : Datagram, IStreamedDatagram
{
    [Key(0)]
    public AbstractStreamDTO DTO { get; } = DTO;
}


/// <summary>
/// Datagram for generic messages
/// </summary>
[MessagePackObject]
public class CommandDatagram(AbstractCommandDTO DTO) : Datagram, IMessageDatagram
{
    [Key(0)]
    public AbstractCommandDTO DTO { get; } = DTO;
}


[MessagePackObject]
public class CreateDatagram(AbstractDTO Item) : Datagram, IMessageDatagram
{
    [Key(0)]
    public AbstractDTO DTO { get; } = Item;
}


[MessagePackObject]
public class UpdateDatagram(AbstractUpdateDTO Update) : Datagram, IStreamedDatagram
{
    [Key(0)]
    public AbstractUpdateDTO Update { get; } = Update;
}