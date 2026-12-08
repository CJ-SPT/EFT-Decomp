// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FE8")]
public sealed class LoadMagazineEventArgs : ItemEventArgs, ISingleEventArgs
{
    [Token(Token = "0x400FB8F")]
    [FieldOffset(Offset = "0x40")]
    public readonly Item TargetItem;

    [Token(Token = "0x400FB90")]
    [FieldOffset(Offset = "0x48")]
    public readonly float LoadTime;

    [Token(Token = "0x400FB91")]
    [FieldOffset(Offset = "0x4C")]
    public readonly int LoadCount;

    [Token(Token = "0x60124D4")]
    [Address(RVA = "0x1115000", Offset = "0x1113A00", VA = "0x181115000")]
    public LoadMagazineEventArgs(Item item, Item targetItem, int loadCount, float loadTime, CommandStatus status, IItemOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060124D4 token=0x60124D4 RVA=0x1115000");
    }
}
