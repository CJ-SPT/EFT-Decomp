// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FEE")]
public sealed class RefreshItemEventArgs : EventArgs
{
    [Token(Token = "0x400FB9B")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x400FB9C")]
    [FieldOffset(Offset = "0x18")]
    public readonly IContainer Container;

    [Token(Token = "0x400FB9D")]
    [FieldOffset(Offset = "0x20")]
    public readonly bool RefreshIcon;

    [Token(Token = "0x400FB9E")]
    [FieldOffset(Offset = "0x21")]
    public readonly bool CheckMagazine;

    [Token(Token = "0x60124DC")]
    [Address(RVA = "0x1115270", Offset = "0x1113C70", VA = "0x181115270")]
    public RefreshItemEventArgs(Item item, IContainer container, bool refreshIcon, bool checkMagazine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124DC token=0x60124DC RVA=0x1115270");
    }
}
