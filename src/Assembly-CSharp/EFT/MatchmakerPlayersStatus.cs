// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F43")]
public sealed class MatchmakerPlayersStatus
{
    [Token(Token = "0x400B6F8")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("players")]
    public GroupPlayer[] Players;

    [Token(Token = "0x400B6F9")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("maxPveCountExceeded")]
    public bool LimitedServersAvailability;

    [Token(Token = "0x600CA64")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MatchmakerPlayersStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA64 token=0x600CA64 RVA=0x6C2000");
    }
}
