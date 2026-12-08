// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x200250A")]
public class HideoutCustomizationOffersCollection
{
    [Token(Token = "0x400D0F3")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("globals")]
    public HideoutCustomizationGlobalOffer[] GlobalOffers;

    [Token(Token = "0x400D0F4")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("slots")]
    public HideoutCustomizationSlotOffer[] SlotsOffers;

    [Token(Token = "0x400D0F5")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private List<HideoutCustomizationOffer> AllOffers__BackingField;

    [Token(Token = "0x170021A6")]
    public List<HideoutCustomizationOffer> AllOffers
    {
        [Token(Token = "0x600E8D8")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E8D8 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AllOffers__BackingField;
        }
        [Token(Token = "0x600E8D9")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8D9 token=0x600E8D9 RVA=0x710A20"); }
    }

    [Token(Token = "0x600E8DA")]
    [Address(RVA = "0xD01B10", Offset = "0xD00510", VA = "0x180D01B10")]
    [OnDeserialized]
    private void OnDeserializing(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8DA token=0x600E8DA RVA=0xD01B10");
    }

    [Token(Token = "0x600E8DB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HideoutCustomizationOffersCollection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E8DB token=0x600E8DB RVA=0x6C2000");
    }
}
