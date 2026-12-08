// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003096")]
public sealed class AddResult : ISyncOperation, IRollable, IToEmptyAddressResult, IItemOperationResult, IOperationResult
{
    [Token(Token = "0x400FE69")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400FE6A")]
    [FieldOffset(Offset = "0x18")]
    private readonly ItemAddress _from;

    [Token(Token = "0x400FE6B")]
    [FieldOffset(Offset = "0x20")]
    private readonly ItemAddress _to;

    [Token(Token = "0x400FE6C")]
    [FieldOffset(Offset = "0x28")]
    private readonly ItemController _itemController;

    [Token(Token = "0x400FE6D")]
    [FieldOffset(Offset = "0x30")]
    [CanBeNull]
    private readonly ChangeVersionResult _changeVersionResult;

    [Token(Token = "0x400FE6E")]
    [FieldOffset(Offset = "0x38")]
    private readonly ResizeResult _resizeResult;

    [Token(Token = "0x400FE6F")]
    [FieldOffset(Offset = "0x40")]
    private readonly ContainerAddResult _containerAddResult;

    [Token(Token = "0x400FE70")]
    [FieldOffset(Offset = "0x48")]
    private bool _executed;

    [Token(Token = "0x400FE71")]
    [FieldOffset(Offset = "0x49")]
    private bool _finalized;

    [Token(Token = "0x17002FA5")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EItem
    {
        [Token(Token = "0x60128F7")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "7")]
        get
        {
            // Reimplemented token=0x060128F7 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x17002FA6")]
    private ItemAddress EFT_002EInventoryLogic_002EIToEmptyAddressResult_002ETo
    {
        [Token(Token = "0x60128F8")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x060128F8 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._to;
        }
    }

    [Token(Token = "0x17002FA7")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EResultItem
    {
        [Token(Token = "0x60128F9")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "8")]
        get
        {
            // Reimplemented token=0x060128F9 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x17002FA8")]
    private ItemAddress EFT_002EInventoryLogic_002EIItemOperationResult_002EFrom
    {
        [Token(Token = "0x60128FA")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
        get
        {
            // Reimplemented token=0x060128FA nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x60128FB")]
    [Address(RVA = "0x1165900", Offset = "0x1164300", VA = "0x181165900")]
    public AddResult(
        Item item,
        ItemAddress to,
        ItemController itemController,
        ResizeResult resizeResult,
        ContainerAddResult containerAddResult,
        [CanBeNull] ChangeVersionResult changeVersionResult,
        bool executed
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128FB token=0x60128FB RVA=0x1165900");
    }

    [Token(Token = "0x60128FC")]
    [Address(RVA = "0x1165BC0", Offset = "0x11645C0", VA = "0x181165BC0", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128FC token=0x60128FC RVA=0x1165BC0");
    }

    [Token(Token = "0x60128FD")]
    [Address(RVA = "0x1165EC0", Offset = "0x11648C0", VA = "0x181165EC0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128FD token=0x60128FD RVA=0x1165EC0");
    }

    [Token(Token = "0x60128FE")]
    [Address(RVA = "0x1165FF0", Offset = "0x11649F0", VA = "0x181165FF0", Slot = "10")]
    public void RaiseEvents(IItemOwner itemController, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128FE token=0x60128FE RVA=0x1165FF0");
    }

    [Token(Token = "0x60128FF")]
    [Address(RVA = "0x11661D0", Offset = "0x1164BD0", VA = "0x1811661D0", Slot = "11")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060128FF token=0x60128FF RVA=0x11661D0");
    }
}
