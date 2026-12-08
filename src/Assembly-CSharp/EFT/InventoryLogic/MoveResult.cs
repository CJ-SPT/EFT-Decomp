// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x200309C")]
public sealed class MoveResult
    : ISyncOperationResult,
        ISyncOperation,
        IRollable,
        IOperationResult,
        IToEmptyAddressResult,
        IItemOperationResult,
        IPossibleDestroyResult
{
    [Token(Token = "0x400FE87")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly Item Item__BackingField;

    [Token(Token = "0x400FE88")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly ItemAddress From__BackingField;

    [Token(Token = "0x400FE89")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly ItemAddress To__BackingField;

    [Token(Token = "0x400FE8A")]
    [FieldOffset(Offset = "0x28")]
    private readonly ItemController _itemController;

    [Token(Token = "0x400FE8B")]
    [FieldOffset(Offset = "0x30")]
    private readonly IDestroyResult _destroyResult;

    [Token(Token = "0x400FE8C")]
    [FieldOffset(Offset = "0x38")]
    private readonly RemoveResult _removeResult;

    [Token(Token = "0x400FE8D")]
    [FieldOffset(Offset = "0x40")]
    private readonly AddResult _addResult;

    [Token(Token = "0x400FE8E")]
    [FieldOffset(Offset = "0x48")]
    [CanBeNull]
    private readonly List<SetPinLockResult> _setPinLockResults;

    [Token(Token = "0x400FE8F")]
    [FieldOffset(Offset = "0x50")]
    [CanBeNull]
    private readonly List<UnbindResult> _unbindResults;

    [Token(Token = "0x400FE90")]
    [FieldOffset(Offset = "0x58")]
    [CanBeNull]
    private readonly List<SetTagResult> _setTagResults;

    [Token(Token = "0x17002FB7")]
    public Item Item
    {
        [Token(Token = "0x6012927")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012927 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item__BackingField;
        }
    }

    [Token(Token = "0x17002FB8")]
    public ItemAddress From
    {
        [Token(Token = "0x6012928")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012928 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x17002FB9")]
    public ItemAddress To
    {
        [Token(Token = "0x6012929")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012929 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.To__BackingField;
        }
    }

    [Token(Token = "0x17002FBA")]
    public bool ItemsDestroyRequired
    {
        [Token(Token = "0x601292A")]
        [Address(RVA = "0x1167D80", Offset = "0x1166780", VA = "0x181167D80", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601292A token=0x601292A RVA=0x1167D80"); }
    }

    [Token(Token = "0x17002FBB")]
    public bool DestroysMainItem
    {
        [Token(Token = "0x601292B")]
        [Address(RVA = "0x1167DD0", Offset = "0x11667D0", VA = "0x181167DD0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601292B token=0x601292B RVA=0x1167DD0"); }
    }

    [Token(Token = "0x17002FBC")]
    public IEnumerable<ItemsCount> ItemsToDestroy
    {
        [Token(Token = "0x601292C")]
        [Address(RVA = "0x1167E20", Offset = "0x1166820", VA = "0x181167E20", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601292C token=0x601292C RVA=0x1167E20"); }
    }

    [Token(Token = "0x17002FBD")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EResultItem
    {
        [Token(Token = "0x601292D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "10")]
        get
        {
            // Reimplemented token=0x0601292D nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item__BackingField;
        }
    }

    [Token(Token = "0x17002FBE")]
    private ItemAddress EFT_002EInventoryLogic_002EIPossibleDestroyResult_002EFrom
    {
        [Token(Token = "0x601292E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "12")]
        get
        {
            // Reimplemented token=0x0601292E nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x17002FBF")]
    private ItemAddress EFT_002EInventoryLogic_002EIPossibleDestroyResult_002ETo
    {
        [Token(Token = "0x601292F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "13")]
        get
        {
            // Reimplemented token=0x0601292F nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.To__BackingField;
        }
    }

    [Token(Token = "0x6012930")]
    [Address(RVA = "0x1167E70", Offset = "0x1166870", VA = "0x181167E70")]
    public MoveResult(
        Item item,
        ItemAddress from,
        ItemAddress to,
        ItemController itemController,
        IDestroyResult destroyResult,
        RemoveResult removeResult,
        AddResult addResult,
        [CanBeNull] List<SetPinLockResult> setPinLockResults,
        [CanBeNull] List<UnbindResult> unbindResults,
        [CanBeNull] List<SetTagResult> setTagResults
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012930 token=0x6012930 RVA=0x1167E70");
    }

    [Token(Token = "0x6012931")]
    [Address(RVA = "0x11681C0", Offset = "0x1166BC0", VA = "0x1811681C0", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012931 token=0x6012931 RVA=0x11681C0");
    }

    [Token(Token = "0x6012932")]
    [Address(RVA = "0x1168310", Offset = "0x1166D10", VA = "0x181168310", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012932 token=0x6012932 RVA=0x1168310");
    }

    [Token(Token = "0x6012933")]
    [Address(RVA = "0x1168820", Offset = "0x1167220", VA = "0x181168820", Slot = "6")]
    public void RaiseEvents(IItemOwner itemController, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012933 token=0x6012933 RVA=0x1168820");
    }

    [Token(Token = "0x6012934")]
    [Address(RVA = "0x1168D80", Offset = "0x1167780", VA = "0x181168D80", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012934 token=0x6012934 RVA=0x1168D80");
    }
}
