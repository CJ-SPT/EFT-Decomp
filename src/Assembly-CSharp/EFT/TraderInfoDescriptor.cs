// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C7B")]
[GenerateBinarySerialization]
public sealed class TraderInfoDescriptor
{
    [Token(Token = "0x400A687")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("unlocked")]
    public bool Unlocked;

    [Token(Token = "0x400A688")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("loyaltyLevel")]
    public int LoyaltyLevel;

    [Token(Token = "0x400A689")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("salesSum")]
    public long SalesSum;

    [Token(Token = "0x400A68A")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("standing")]
    public double Standing;

    [Token(Token = "0x400A68B")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("nextResupply")]
    public int NextResupply;

    [Token(Token = "0x400A68C")]
    [FieldOffset(Offset = "0x2C")]
    [JsonProperty("disabled")]
    public bool Disabled;

    [Token(Token = "0x400A68D")]
    [FieldOffset(Offset = "0x2D")]
    [JsonProperty("dialogueAvailable")]
    public bool DialogAvailable;

    [Token(Token = "0x600BC6F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TraderInfoDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC6F token=0x600BC6F RVA=0x6C2000");
    }

    [Token(Token = "0x600BC70")]
    [Address(RVA = "0x8FD580", Offset = "0x8FBF80", VA = "0x1808FD580")]
    public TraderInfoDescriptor(Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC70 token=0x600BC70 RVA=0x8FD580");
    }
}
