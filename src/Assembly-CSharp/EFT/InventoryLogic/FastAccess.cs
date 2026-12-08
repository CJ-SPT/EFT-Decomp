// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E25")]
public sealed class FastAccess
{
    [Token(Token = "0x400F690")]
    [FieldOffset(Offset = "0x10")]
    public readonly Dictionary<EBoundItem, Slot> BoundCells;

    [Token(Token = "0x400F691")]
    [FieldOffset(Offset = "0x18")]
    public readonly Dictionary<EBoundItem, Item> BoundItems;

    [Token(Token = "0x6011C1F")]
    [Address(RVA = "0x10959B0", Offset = "0x10943B0", VA = "0x1810959B0")]
    public FastAccess(InventoryEquipment equipment, Dictionary<EBoundItem, MongoID> boundItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C1F token=0x6011C1F RVA=0x10959B0");
    }

    [Token(Token = "0x6011C20")]
    [Address(RVA = "0x1096050", Offset = "0x1094A50", VA = "0x181096050")]
    [CanBeNull]
    public Item GetBoundItem(EBoundItem boundItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011C20 token=0x6011C20 RVA=0x1096050");
    }
}
