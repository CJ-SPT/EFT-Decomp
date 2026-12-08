// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002EEF")]
public class Meds : Item
{
    [Token(Token = "0x400F8D6")]
    [FieldOffset(Offset = "0x78")]
    [JsonProperty("HealthEffects")]
    [Component]
    public readonly HealthEffectsComponent HealthEffectsComponent;

    [Token(Token = "0x400F8D7")]
    [FieldOffset(Offset = "0x80")]
    [JsonProperty("MedKit")]
    [Component]
    public readonly MedKitComponent MedKitComponent;

    [Token(Token = "0x17002D97")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x6012063")]
        [Address(RVA = "0x10E6B90", Offset = "0x10E5590", VA = "0x1810E6B90", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012063 token=0x6012063 RVA=0x10E6B90"); }
    }

    [Token(Token = "0x6012061")]
    [Address(RVA = "0x10E7180", Offset = "0x10E5B80", VA = "0x1810E7180")]
    public Meds(string id, MedsTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012061 token=0x6012061 RVA=0x10E7180");
    }

    [Token(Token = "0x6012062")]
    [Address(RVA = "0x10E7380", Offset = "0x10E5D80", VA = "0x1810E7380", Slot = "26")]
    public override bool Compare(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012062 token=0x6012062 RVA=0x10E7380");
    }
}
