// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x200366C")]
public sealed class TemporaryGrid : IDisposable
{
    [Token(Token = "0x40116C3")]
    [FieldOffset(Offset = "0x10")]
    public readonly Grid Grid;

    [Token(Token = "0x40116C4")]
    [FieldOffset(Offset = "0x18")]
    private readonly HashSet<IItemOwner> _owners;

    [Token(Token = "0x6014D98")]
    [Address(RVA = "0x1422FB0", Offset = "0x14219B0", VA = "0x181422FB0")]
    public TemporaryGrid(IEnumerable<Item> items, int width, int height, bool isFlexible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D98 token=0x6014D98 RVA=0x1422FB0");
    }

    [Token(Token = "0x6014D99")]
    [Address(RVA = "0x1423600", Offset = "0x1422000", VA = "0x181423600")]
    private void OnItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D99 token=0x6014D99 RVA=0x1423600");
    }

    [Token(Token = "0x6014D9A")]
    [Address(RVA = "0x14237A0", Offset = "0x14221A0", VA = "0x1814237A0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D9A token=0x6014D9A RVA=0x14237A0");
    }
}
