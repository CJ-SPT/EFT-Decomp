// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Token(Token = "0x2002592")]
public sealed class ProductionData
{
    [Token(Token = "0x400D389")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Progress")]
    public float Progress;

    [Token(Token = "0x400D38A")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("StartTimestamp", NullValueHandling = NullValueHandling.Ignore)]
    public int StartTimestamp;

    [Token(Token = "0x400D38B")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("ProductionTime")]
    public int ProductionTime;

    [Token(Token = "0x400D38C")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("inProgress")]
    public bool InProgress;

    [Token(Token = "0x400D38D")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("RecipeId")]
    public string RecipeId;

    [Token(Token = "0x400D38E")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("Products")]
    public FlatItem[] Products;

    [Token(Token = "0x400D38F")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("Interrupted")]
    public bool Interrupted;

    [Token(Token = "0x400D390")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("Code")]
    public string Code;

    [Token(Token = "0x400D391")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("Decoded")]
    public bool Decoded;

    [Token(Token = "0x400D392")]
    [FieldOffset(Offset = "0x41")]
    [JsonProperty("AvailableForFinish")]
    public bool AvailableForFinish;

    [Token(Token = "0x600EC7D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ProductionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EC7D token=0x600EC7D RVA=0x6C2000");
    }
}
