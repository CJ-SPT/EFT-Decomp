// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FE9")]
public sealed class UnloadMagazineEventArgs : ItemEventArgs, ISingleEventArgs
{
    [Token(Token = "0x400FB92")]
    [FieldOffset(Offset = "0x40")]
    public readonly Item TargetItem;

    [Token(Token = "0x400FB93")]
    [FieldOffset(Offset = "0x48")]
    public readonly Magazine FromItem;

    [Token(Token = "0x400FB94")]
    [FieldOffset(Offset = "0x50")]
    public readonly float UnloadTime;

    [Token(Token = "0x400FB95")]
    [FieldOffset(Offset = "0x54")]
    public readonly int UnloadCount;

    [Token(Token = "0x400FB96")]
    [FieldOffset(Offset = "0x58")]
    public readonly int StartCount;

    [Token(Token = "0x60124D5")]
    [Address(RVA = "0x11150B0", Offset = "0x1113AB0", VA = "0x1811150B0")]
    public UnloadMagazineEventArgs(
        Item item,
        Item targetItem,
        Magazine fromItem,
        int startCount,
        int unloadCount,
        float unloadTime,
        CommandStatus status,
        IItemOwner owner
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124D5 token=0x60124D5 RVA=0x11150B0");
    }
}
