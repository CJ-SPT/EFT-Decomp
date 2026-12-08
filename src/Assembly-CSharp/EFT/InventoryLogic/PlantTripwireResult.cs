// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003098")]
public sealed class PlantTripwireResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FE75")]
    [FieldOffset(Offset = "0x10")]
    public readonly ThrowWeap Tripwire;

    [Token(Token = "0x400FE76")]
    [FieldOffset(Offset = "0x18")]
    [CanBeNull]
    public readonly PlantingKit PlantingKit;

    [Token(Token = "0x400FE77")]
    [FieldOffset(Offset = "0x20")]
    private readonly CombinedOperationResult _discardResult;

    [Token(Token = "0x601290C")]
    [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
    public PlantTripwireResult(ThrowWeap tripwire, [CanBeNull] PlantingKit plantingKit, CombinedOperationResult discardResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601290C token=0x601290C RVA=0x8E6B80");
    }

    [Token(Token = "0x601290D")]
    [Address(RVA = "0x1166640", Offset = "0x1165040", VA = "0x181166640", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601290D token=0x601290D RVA=0x1166640");
    }

    [Token(Token = "0x601290E")]
    [Address(RVA = "0x1166690", Offset = "0x1165090", VA = "0x181166690", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601290E token=0x601290E RVA=0x1166690");
    }

    [Token(Token = "0x601290F")]
    [Address(RVA = "0x11667D0", Offset = "0x11651D0", VA = "0x1811667D0", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601290F token=0x601290F RVA=0x11667D0");
    }

    [Token(Token = "0x6012910")]
    [Address(RVA = "0x1166910", Offset = "0x1165310", VA = "0x181166910", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012910 token=0x6012910 RVA=0x1166910");
    }
}
