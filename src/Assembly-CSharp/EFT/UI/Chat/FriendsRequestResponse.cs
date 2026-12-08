// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.UI.Chat;

[Token(Token = "0x2003F4A")]
public class FriendsRequestResponse
{
    [Token(Token = "0x401481A")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("requestId")]
    public string RequestId;

    [Token(Token = "0x401481B")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("retryAfter")]
    public int RetryAfter;

    [Token(Token = "0x401481C")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("status")]
    public EBackendErrorCode Error;

    [Token(Token = "0x601823F")]
    [Address(RVA = "0xF167D0", Offset = "0xF151D0", VA = "0x180F167D0")]
    public FriendsRequestResponse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601823F token=0x601823F RVA=0xF167D0");
    }
}
