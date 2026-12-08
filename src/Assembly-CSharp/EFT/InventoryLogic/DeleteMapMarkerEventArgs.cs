// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FF2")]
public sealed class DeleteMapMarkerEventArgs : ItemEventArgs
{
    [Token(Token = "0x400FBA5")]
    [FieldOffset(Offset = "0x40")]
    public readonly MapComponent Map;

    [Token(Token = "0x400FBA6")]
    [FieldOffset(Offset = "0x48")]
    public readonly int X;

    [Token(Token = "0x400FBA7")]
    [FieldOffset(Offset = "0x4C")]
    public readonly int Y;

    [Token(Token = "0x60124E1")]
    [Address(RVA = "0x11155C0", Offset = "0x1113FC0", VA = "0x1811155C0")]
    public DeleteMapMarkerEventArgs(MapComponent map, int x, int y, CommandStatus status, IItemOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124E1 token=0x60124E1 RVA=0x11155C0");
    }
}
