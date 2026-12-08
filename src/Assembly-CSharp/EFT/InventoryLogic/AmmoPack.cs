// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D44")]
public sealed class AmmoPack
{
    [Token(Token = "0x400F447")]
    [FieldOffset(Offset = "0x10")]
    private readonly LoopedQueue<Ammo> _ammoPacks;

    [Token(Token = "0x17002B03")]
    public int AmmoCount
    {
        [Token(Token = "0x6011816")]
        [Address(RVA = "0x105BEC0", Offset = "0x105A8C0", VA = "0x18105BEC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011816 token=0x6011816 RVA=0x105BEC0"); }
    }

    [Token(Token = "0x6011814")]
    [Address(RVA = "0x105BB30", Offset = "0x105A530", VA = "0x18105BB30", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011814 token=0x6011814 RVA=0x105BB30");
    }

    [Token(Token = "0x6011815")]
    [Address(RVA = "0x105BDF0", Offset = "0x105A7F0", VA = "0x18105BDF0")]
    public AmmoPack(IList<Ammo> foundAmmo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011815 token=0x6011815 RVA=0x105BDF0");
    }

    [Token(Token = "0x6011817")]
    [Address(RVA = "0x105BFB0", Offset = "0x105A9B0", VA = "0x18105BFB0")]
    public void LockItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011817 token=0x6011817 RVA=0x105BFB0");
    }

    [Token(Token = "0x6011818")]
    [Address(RVA = "0x105C1E0", Offset = "0x105ABE0", VA = "0x18105C1E0")]
    public void UnlockItems()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011818 token=0x6011818 RVA=0x105C1E0");
    }

    [Token(Token = "0x6011819")]
    [Address(RVA = "0x105C420", Offset = "0x105AE20", VA = "0x18105C420")]
    [NotNull]
    public string[] GetReloadingAmmoIds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011819 token=0x6011819 RVA=0x105C420");
    }

    [Token(Token = "0x601181A")]
    [Address(RVA = "0x105C5D0", Offset = "0x105AFD0", VA = "0x18105C5D0")]
    public OperationResult<IItemOperationResult> LoadAmmo(IDatabaseIdGenerator idGenerator, ItemController itemController, ItemAddress to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601181A token=0x601181A RVA=0x105C5D0");
    }

    [Token(Token = "0x601181B")]
    [Address(RVA = "0x105C8B0", Offset = "0x105B2B0", VA = "0x18105C8B0")]
    [CanBeNull]
    public Ammo GetAmmoToReload(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601181B token=0x601181B RVA=0x105C8B0");
    }
}
