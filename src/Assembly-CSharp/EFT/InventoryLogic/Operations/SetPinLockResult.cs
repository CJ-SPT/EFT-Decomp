// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200318C")]
public sealed class SetPinLockResult : ISyncOperation, IRollable, IItemOperationResult, IOperationResult
{
    [Token(Token = "0x4010139")]
    [FieldOffset(Offset = "0x10")]
    public readonly Item Item;

    [Token(Token = "0x401013A")]
    [FieldOffset(Offset = "0x18")]
    public readonly EItemPinLockState State;

    [Token(Token = "0x401013B")]
    [FieldOffset(Offset = "0x20")]
    private readonly InventoryController _controller;

    [Token(Token = "0x401013C")]
    [FieldOffset(Offset = "0x28")]
    private readonly EItemPinLockState _oldState;

    [Token(Token = "0x401013D")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly ItemAddress From__BackingField;

    [Token(Token = "0x1700306F")]
    public ItemAddress From
    {
        [Token(Token = "0x6012D32")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012D32 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x17003070")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EItem
    {
        [Token(Token = "0x6012D33")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "6")]
        get
        {
            // Reimplemented token=0x06012D33 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item;
        }
    }

    [Token(Token = "0x17003071")]
    private Item EFT_002EInventoryLogic_002EIItemOperationResult_002EResultItem
    {
        [Token(Token = "0x6012D34")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "7")]
        get
        {
            // Reimplemented token=0x06012D34 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item;
        }
    }

    [Token(Token = "0x6012D35")]
    [Address(RVA = "0x11A2BD0", Offset = "0x11A15D0", VA = "0x1811A2BD0")]
    internal SetPinLockResult(InventoryController controller, Item item, EItemPinLockState state, EItemPinLockState oldState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D35 token=0x6012D35 RVA=0x11A2BD0");
    }

    [Token(Token = "0x6012D36")]
    [Address(RVA = "0x11A2D00", Offset = "0x11A1700", VA = "0x1811A2D00", Slot = "10")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D36 token=0x6012D36 RVA=0x11A2D00");
    }

    [Token(Token = "0x6012D37")]
    [Address(RVA = "0x11A2D40", Offset = "0x11A1740", VA = "0x1811A2D40", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D37 token=0x6012D37 RVA=0x11A2D40");
    }

    [Token(Token = "0x6012D38")]
    [Address(RVA = "0x11A2E90", Offset = "0x11A1890", VA = "0x1811A2E90", Slot = "9")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D38 token=0x6012D38 RVA=0x11A2E90");
    }

    [Token(Token = "0x6012D39")]
    [Address(RVA = "0x11A2EC0", Offset = "0x11A18C0", VA = "0x1811A2EC0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D39 token=0x6012D39 RVA=0x11A2EC0");
    }
}
