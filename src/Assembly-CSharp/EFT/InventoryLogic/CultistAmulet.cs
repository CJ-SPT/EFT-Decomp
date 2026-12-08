// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E79")]
public class CultistAmulet : Item
{
    [Token(Token = "0x400F76E")]
    [FieldOffset(Offset = "0x78")]
    [JsonProperty("CultistAmulet")]
    [Component]
    public readonly CultistAmuletComponent CultistAmuletComponent;

    [Token(Token = "0x400F76F")]
    [FieldOffset(Offset = "0x80")]
    private CultistAmuletTemplate _template;

    [Token(Token = "0x6011D8C")]
    [Address(RVA = "0x10BFD10", Offset = "0x10BE710", VA = "0x1810BFD10")]
    public CultistAmulet(string id, CultistAmuletTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D8C token=0x6011D8C RVA=0x10BFD10");
    }

    [Token(Token = "0x6011D8D")]
    [Address(RVA = "0x10BFFF0", Offset = "0x10BE9F0", VA = "0x1810BFFF0")]
    public bool TryExpendCharge()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D8D token=0x6011D8D RVA=0x10BFFF0");
    }
}
