// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E72")]
public class CompoundItemTemplate : ItemTemplate
{
    [Token(Token = "0x400F74B")]
    [FieldOffset(Offset = "0x148")]
    public Grid[] Grids;

    [Token(Token = "0x400F74C")]
    [FieldOffset(Offset = "0x150")]
    public Slot[] Slots;

    [Token(Token = "0x400F74D")]
    [FieldOffset(Offset = "0x158")]
    public bool CanPutIntoDuringTheRaid;

    [Token(Token = "0x400F74E")]
    [FieldOffset(Offset = "0x160")]
    public EquipmentSlot[] CantRemoveFromSlotsDuringRaid;

    [Token(Token = "0x400F74F")]
    [FieldOffset(Offset = "0x168")]
    public bool ForbidMissingVitalParts;

    [Token(Token = "0x400F750")]
    [FieldOffset(Offset = "0x169")]
    public bool ForbidNonEmptyContainers;

    [Token(Token = "0x6011D51")]
    [Address(RVA = "0x10BB020", Offset = "0x10B9A20", VA = "0x1810BB020")]
    public CompoundItemTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011D51 token=0x6011D51 RVA=0x10BB020");
    }
}
