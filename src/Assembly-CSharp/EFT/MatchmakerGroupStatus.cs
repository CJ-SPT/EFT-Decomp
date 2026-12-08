// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F44")]
public sealed class MatchmakerGroupStatus<TRaidSettings>
    where TRaidSettings : IRaidSettings<TRaidSettings>
{
    [Token(Token = "0x400B6FA")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("squad")]
    public GroupPlayer[] Players;

    [Token(Token = "0x400B6FB")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("raidSettings")]
    public TRaidSettings RaidSettings;

    [Token(Token = "0x600CA65")]
    public MatchmakerGroupStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA65 token=0x600CA65 RVA=unavailable");
    }
}
