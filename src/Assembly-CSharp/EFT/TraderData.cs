// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x2002020")]
public sealed class TraderData
{
    [Token(Token = "0x400BAAF")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("salesSum")]
    private long? _salesSum;

    [Token(Token = "0x400BAB0")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("standing")]
    private double? _standing;

    [Token(Token = "0x400BAB1")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("loyalty")]
    private float? _loyaltyLevel;

    [Token(Token = "0x400BAB2")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("unlocked")]
    private bool? _unlocked;

    [Token(Token = "0x400BAB3")]
    [FieldOffset(Offset = "0x3A")]
    [JsonProperty("disabled")]
    private bool? _disabled;

    [Token(Token = "0x400BAB4")]
    [FieldOffset(Offset = "0x3C")]
    [JsonProperty("dialogueAvailable")]
    private bool? _dialogueAvailable;

    [Token(Token = "0x600CF9A")]
    [Address(RVA = "0xB07940", Offset = "0xB06340", VA = "0x180B07940")]
    public void Apply(Profile.TraderInfo traderInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF9A token=0x600CF9A RVA=0xB07940");
    }

    [Token(Token = "0x600CF9B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TraderData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF9B token=0x600CF9B RVA=0x6C2000");
    }
}
