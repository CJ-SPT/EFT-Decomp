// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F42")]
public sealed class GroupInvite
{
    [Token(Token = "0x400B6F2")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("_id")]
    public string Id;

    [Token(Token = "0x400B6F3")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("requestId")]
    public string RequestId;

    [Token(Token = "0x400B6F4")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("from")]
    public string From;

    [Token(Token = "0x400B6F5")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("to")]
    public string To;

    [Token(Token = "0x400B6F6")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("profile")]
    public GroupPlayer FromProfile;

    [Token(Token = "0x400B6F7")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("members")]
    public GroupPlayer[] Members;

    [Token(Token = "0x600CA63")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GroupInvite()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA63 token=0x600CA63 RVA=0x6C2000");
    }
}
