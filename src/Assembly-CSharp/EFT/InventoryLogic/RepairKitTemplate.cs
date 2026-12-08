// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F26")]
public class RepairKitTemplate : SpecItemTemplate
{
    [Token(Token = "0x400F92B")]
    [FieldOffset(Offset = "0x150")]
    [JsonProperty("MaxRepairResource")]
    public int MaxRepairResource;

    [Token(Token = "0x400F92C")]
    [FieldOffset(Offset = "0x158")]
    [JsonProperty("TargetItemFilter")]
    public MongoID[] TargetItemFilter;

    [Token(Token = "0x400F92D")]
    [FieldOffset(Offset = "0x160")]
    [JsonProperty("RepairQuality")]
    public float RepairQuality;

    [Token(Token = "0x400F92E")]
    [FieldOffset(Offset = "0x168")]
    [JsonProperty("RepairStrategyTypes")]
    public ERepairStrategyType[] RepairStrategyTypes;

    [Token(Token = "0x601211D")]
    [Address(RVA = "0x10B9FC0", Offset = "0x10B89C0", VA = "0x1810B9FC0")]
    public RepairKitTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601211D token=0x601211D RVA=0x10B9FC0");
    }
}
