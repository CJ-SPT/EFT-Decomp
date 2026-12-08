// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030AF")]
public sealed class SplitResult
    : InternalSplitResult,
        ISyncOperationResult,
        ISyncOperation,
        IRollable,
        IOperationResult,
        IToEmptyAddressResult,
        IItemOperationResult
{
    [Token(Token = "0x400FEA9")]
    [FieldOffset(Offset = "0x40")]
    private readonly AddResult _addResult;

    [Token(Token = "0x400FEAA")]
    [FieldOffset(Offset = "0x48")]
    private readonly IDestroyResult _destroyResult;

    [Token(Token = "0x400FEAB")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly ItemAddress To__BackingField;

    [Token(Token = "0x17002FCA")]
    public ItemAddress To
    {
        [Token(Token = "0x601296E")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601296E nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.To__BackingField;
        }
    }

    [Token(Token = "0x601296F")]
    [Address(RVA = "0x116A8E0", Offset = "0x11692E0", VA = "0x18116A8E0")]
    public SplitResult(InternalSplitResult result, ItemAddress to, AddResult addResult, IDestroyResult destroyResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601296F token=0x601296F RVA=0x116A8E0");
    }

    [Token(Token = "0x6012970")]
    [Address(RVA = "0x116AA60", Offset = "0x1169460", VA = "0x18116AA60", Slot = "11")]
    public override OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012970 token=0x6012970 RVA=0x116AA60");
    }

    [Token(Token = "0x6012971")]
    [Address(RVA = "0x116AC00", Offset = "0x1169600", VA = "0x18116AC00")]
    public void ExecuteWithNewCount(ItemController itemController, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012971 token=0x6012971 RVA=0x116AC00");
    }

    [Token(Token = "0x6012972")]
    [Address(RVA = "0x116ADA0", Offset = "0x11697A0", VA = "0x18116ADA0", Slot = "12")]
    public override void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012972 token=0x6012972 RVA=0x116ADA0");
    }

    [Token(Token = "0x6012973")]
    [Address(RVA = "0x116AE10", Offset = "0x1169810", VA = "0x18116AE10", Slot = "13")]
    public override void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012973 token=0x6012973 RVA=0x116AE10");
    }

    [Token(Token = "0x6012974")]
    [Address(RVA = "0x1165300", Offset = "0x1163D00", VA = "0x181165300", Slot = "14")]
    public override bool CanExecute(ItemController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012974 token=0x6012974 RVA=0x1165300");
    }
}
