// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FED")]
public sealed class UnbindItemEventArgs : ItemEventArgs
{
    [Token(Token = "0x400FB99")]
    [FieldOffset(Offset = "0x40")]
    public new readonly Item Item;

    [Token(Token = "0x400FB9A")]
    [FieldOffset(Offset = "0x48")]
    public readonly EBoundItem Index;

    [Token(Token = "0x60124DB")]
    [Address(RVA = "0x11151D0", Offset = "0x1113BD0", VA = "0x1811151D0")]
    public UnbindItemEventArgs(Item item, EBoundItem index, CommandStatus status, IItemOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124DB token=0x60124DB RVA=0x11151D0");
    }
}
