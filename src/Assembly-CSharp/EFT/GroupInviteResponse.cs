// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x2001F47")]
public class GroupInviteResponse
{
    [Token(Token = "0x400B716")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("requestId")]
    public string requestId;

    [Token(Token = "0x400B717")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("invitedMember")]
    public GroupPlayer groupPlayer;

    [Token(Token = "0x600CA70")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GroupInviteResponse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA70 token=0x600CA70 RVA=0x6C2000");
    }
}
