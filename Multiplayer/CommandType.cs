using System;
using MessagePack;

namespace OpenTrenches.Common.Multiplayer;

public enum CommandType : byte
{
    Create,
    Stream,
    Update,
}