// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030B0")]
public class InternalSplitResult : IItemOperationResult, IOperationResult, IRollable
{
    [Token(Token = "0x400FEAC")]
    [FieldOffset(Offset = "0x10")]
    protected readonly Item SourceItem;

    [Token(Token = "0x400FEAD")]
    [FieldOffset(Offset = "0x18")]
    protected readonly IDatabaseIdGenerator IDGenerator;

    [Token(Token = "0x400FEAE")]
    [FieldOffset(Offset = "0x20")]
    protected readonly ItemController ItemController;

    [Token(Token = "0x400FEAF")]
    [FieldOffset(Offset = "0x28")]
    private bool _executed;

    [Token(Token = "0x400FEB0")]
    [FieldOffset(Offset = "0x29")]
    private bool _finalized;

    [Token(Token = "0x400FEB1")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly Item ResultItem__BackingField;

    [Token(Token = "0x400FEB2")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly ItemAddress From__BackingField;

    [Token(Token = "0x17002FCB")]
    public int Count
    {
        [Token(Token = "0x6012975")]
        [Address(RVA = "0x116AF70", Offset = "0x1169970", VA = "0x18116AF70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012975 token=0x6012975 RVA=0x116AF70"); }
    }

    [Token(Token = "0x17002FCC")]
    public virtual Item Item
    {
        [Token(Token = "0x6012976")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "10")]
        get
        {
            // Reimplemented token=0x06012976 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SourceItem;
        }
    }

    [Token(Token = "0x17002FCD")]
    public Item ResultItem
    {
        [Token(Token = "0x6012977")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012977 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ResultItem__BackingField;
        }
    }

    [Token(Token = "0x17002FCE")]
    public ItemAddress From
    {
        [Token(Token = "0x6012978")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012978 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x6012979")]
    [Address(RVA = "0x116AF90", Offset = "0x1169990", VA = "0x18116AF90")]
    protected InternalSplitResult(InternalSplitResult result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012979 token=0x6012979 RVA=0x116AF90");
    }

    [Token(Token = "0x601297A")]
    [Address(RVA = "0x116AFF0", Offset = "0x11699F0", VA = "0x18116AFF0")]
    public InternalSplitResult(Item sourceItem, Item cloneItem, ItemController itemController, IDatabaseIdGenerator idGenerator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601297A token=0x601297A RVA=0x116AFF0");
    }

    [Token(Token = "0x601297B")]
    [Address(RVA = "0x116B1C0", Offset = "0x1169BC0", VA = "0x18116B1C0", Slot = "11")]
    public virtual OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601297B token=0x601297B RVA=0x116B1C0");
    }

    [Token(Token = "0x601297C")]
    [Address(RVA = "0x116B3D0", Offset = "0x1169DD0", VA = "0x18116B3D0", Slot = "12")]
    public virtual void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601297C token=0x601297C RVA=0x116B3D0");
    }

    [Token(Token = "0x601297D")]
    [Address(RVA = "0x116B5B0", Offset = "0x1169FB0", VA = "0x18116B5B0", Slot = "13")]
    public virtual void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601297D token=0x601297D RVA=0x116B5B0");
    }

    [Token(Token = "0x601297E")]
    [Address(RVA = "0x116B780", Offset = "0x116A180", VA = "0x18116B780", Slot = "14")]
    public virtual bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601297E token=0x601297E RVA=0x116B780");
    }
}
