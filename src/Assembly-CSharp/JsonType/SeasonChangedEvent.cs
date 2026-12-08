// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace JsonType;

[Token(Token = "0x2001429")]
public sealed class SeasonChangedEvent
{
    [Token(Token = "0x4007AAE")]
    [FieldOffset(Offset = "0x10")]
    public int Id;

    [Token(Token = "0x4007AAF")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("season")]
    public ESeason Season;

    [Token(Token = "0x60082F3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SeasonChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082F3 token=0x60082F3 RVA=0x6C2000");
    }
}
