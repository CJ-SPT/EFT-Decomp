// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C48")]
public sealed class HideoutCounters
{
    [Token(Token = "0x400A542")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("fuelCounter")]
    public float FuelCounter;

    [Token(Token = "0x400A543")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("airFilterCounter")]
    public float AirFilterCounter;

    [Token(Token = "0x400A544")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("waterFilterCounter")]
    public float WaterFilterCounter;

    [Token(Token = "0x400A545")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("craftingTimeCounter")]
    public float CraftingTimeCounter;

    [Token(Token = "0x600BB5F")]
    [Address(RVA = "0x8EA330", Offset = "0x8E8D30", VA = "0x1808EA330")]
    public float GetCounter(EAreaType areaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB5F token=0x600BB5F RVA=0x8EA330");
    }

    [Token(Token = "0x600BB60")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HideoutCounters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB60 token=0x600BB60 RVA=0x6C2000");
    }
}
