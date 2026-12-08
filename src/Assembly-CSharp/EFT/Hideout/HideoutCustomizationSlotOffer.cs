// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x2002509")]
public sealed class HideoutCustomizationSlotOffer : HideoutCustomizationOffer
{
    [Token(Token = "0x400D0F1")]
    [FieldOffset(Offset = "0x68")]
    [JsonProperty("slotId")]
    public string SlotId;

    [Token(Token = "0x400D0F2")]
    [FieldOffset(Offset = "0x70")]
    [JsonProperty("areaTypeId")]
    public EAreaType AreaType;

    [Token(Token = "0x600E8D7")]
    [Address(RVA = "0xD01B00", Offset = "0xD00500", VA = "0x180D01B00")]
    public HideoutCustomizationSlotOffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8D7 token=0x600E8D7 RVA=0xD01B00");
    }
}
