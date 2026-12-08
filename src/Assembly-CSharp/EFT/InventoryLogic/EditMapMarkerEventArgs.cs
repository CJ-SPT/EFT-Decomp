// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FF1")]
public sealed class EditMapMarkerEventArgs : ItemEventArgs
{
    [Token(Token = "0x400FBA1")]
    [FieldOffset(Offset = "0x40")]
    public readonly int X;

    [Token(Token = "0x400FBA2")]
    [FieldOffset(Offset = "0x44")]
    public readonly int Y;

    [Token(Token = "0x400FBA3")]
    [FieldOffset(Offset = "0x48")]
    public readonly MapComponent Map;

    [Token(Token = "0x400FBA4")]
    [FieldOffset(Offset = "0x50")]
    public readonly MapMarker MapMarker;

    [Token(Token = "0x60124E0")]
    [Address(RVA = "0x11154A0", Offset = "0x1113EA0", VA = "0x1811154A0")]
    public EditMapMarkerEventArgs(MapComponent map, int x, int y, MapMarker mapMarker, CommandStatus status, IItemOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124E0 token=0x60124E0 RVA=0x11154A0");
    }
}
