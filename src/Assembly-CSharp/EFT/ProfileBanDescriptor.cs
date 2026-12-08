// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C70")]
[GenerateBinarySerialization]
public sealed class ProfileBanDescriptor
{
    [Token(Token = "0x400A64E")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("banType")]
    public EBanType Type;

    [Token(Token = "0x400A64F")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("dateTime")]
    public long ExpirationTime;

    [Token(Token = "0x600BC5B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ProfileBanDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC5B token=0x600BC5B RVA=0x6C2000");
    }

    [Token(Token = "0x600BC5C")]
    [Address(RVA = "0x8FAD70", Offset = "0x8F9770", VA = "0x1808FAD70")]
    public ProfileBanDescriptor(ProfileBan ban)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC5C token=0x600BC5C RVA=0x8FAD70");
    }
}
