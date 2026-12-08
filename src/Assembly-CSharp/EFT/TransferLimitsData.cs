// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x2002024")]
public sealed class TransferLimitsData
{
    [Token(Token = "0x400BABF")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("nextResetTime")]
    public int nextResetTime;

    [Token(Token = "0x400BAC0")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("remainingLimit")]
    public int remainingLimit;

    [Token(Token = "0x400BAC1")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("totalLimit")]
    public int totalLimit;

    [Token(Token = "0x400BAC2")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("resetInterval")]
    public int resetInterval;

    [Token(Token = "0x600CF9F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TransferLimitsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF9F token=0x600CF9F RVA=0x6C2000");
    }
}
