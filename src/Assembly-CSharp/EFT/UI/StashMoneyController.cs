// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003AB3")]
public class StashMoneyController : IDisposable, IAddHandler, IItemRelatedView, IRemoveHandler, IRefreshHandler
{
    [Serializable]
    [Token(Token = "0x2003AB4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012F28")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012F29")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Item, bool> _003C_003E9__6_0;

        [Token(Token = "0x4012F2A")]
        [FieldOffset(Offset = "0x10")]
        public static Func<IContainer, IEnumerable<Item>> _003C_003E9__10_0;

        [Token(Token = "0x601667A")]
        [Address(RVA = "0x16503B0", Offset = "0x164EDB0", VA = "0x1816503B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601667A token=0x601667A RVA=0x16503B0");
        }

        [Token(Token = "0x601667B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601667B token=0x601667B RVA=0x6C2000");
        }

        [Token(Token = "0x601667C")]
        [Address(RVA = "0x1650450", Offset = "0x164EE50", VA = "0x181650450")]
        internal bool _003CContainsMoney_003Eb__6_0(Item containedItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601667C token=0x601667C RVA=0x1650450");
        }

        [Token(Token = "0x601667D")]
        [Address(RVA = "0x16504D0", Offset = "0x164EED0", VA = "0x1816504D0")]
        internal IEnumerable<Item> _003CUpdateMoney_003Eb__10_0(IContainer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601667D token=0x601667D RVA=0x16504D0");
        }
    }

    [Token(Token = "0x4012F24")]
    [FieldOffset(Offset = "0x10")]
    private readonly DisplayMoneyPanel _moneyCountPanel;

    [Token(Token = "0x4012F25")]
    [FieldOffset(Offset = "0x18")]
    private readonly InventoryController _inventoryController;

    [Token(Token = "0x4012F26")]
    [FieldOffset(Offset = "0x20")]
    private readonly Stash _stash;

    [Token(Token = "0x4012F27")]
    [FieldOffset(Offset = "0x28")]
    private readonly Stash _sortingTable;

    [Token(Token = "0x6016672")]
    [Address(RVA = "0x164F990", Offset = "0x164E390", VA = "0x18164F990")]
    public StashMoneyController(DisplayMoneyPanel moneyCountPanel, Stash stash, InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016672 token=0x6016672 RVA=0x164F990");
    }

    [Token(Token = "0x6016673")]
    [Address(RVA = "0x164FB40", Offset = "0x164E540", VA = "0x18164FB40", Slot = "7")]
    private void EFT_002EIRefreshHandler_002EOnRefreshItem(RefreshItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016673 token=0x6016673 RVA=0x164FB40");
    }

    [Token(Token = "0x6016674")]
    [Address(RVA = "0x164FBD0", Offset = "0x164E5D0", VA = "0x18164FBD0")]
    private bool ContainsMoney(ContainerCollection container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016674 token=0x6016674 RVA=0x164FBD0");
    }

    [Token(Token = "0x6016675")]
    [Address(RVA = "0x164FD60", Offset = "0x164E760", VA = "0x18164FD60")]
    private bool IsInStash(ItemAddress address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016675 token=0x6016675 RVA=0x164FD60");
    }

    [Token(Token = "0x6016676")]
    [Address(RVA = "0x164FF20", Offset = "0x164E920", VA = "0x18164FF20", Slot = "5")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016676 token=0x6016676 RVA=0x164FF20");
    }

    [Token(Token = "0x6016677")]
    [Address(RVA = "0x1650030", Offset = "0x164EA30", VA = "0x181650030", Slot = "6")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016677 token=0x6016677 RVA=0x1650030");
    }

    [Token(Token = "0x6016678")]
    [Address(RVA = "0x1650140", Offset = "0x164EB40", VA = "0x181650140")]
    private void UpdateMoney()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016678 token=0x6016678 RVA=0x1650140");
    }

    [Token(Token = "0x6016679")]
    [Address(RVA = "0x1650340", Offset = "0x164ED40", VA = "0x181650340", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016679 token=0x6016679 RVA=0x1650340");
    }
}
