// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030B3")]
public sealed class ApplyKeyResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FEC6")]
    [FieldOffset(Offset = "0x10")]
    public readonly KeyComponent Key;

    [Token(Token = "0x400FEC7")]
    [FieldOffset(Offset = "0x18")]
    public readonly LockableComponent Lockable;

    [Token(Token = "0x400FEC8")]
    [FieldOffset(Offset = "0x20")]
    private readonly bool _locked;

    [Token(Token = "0x400FEC9")]
    [FieldOffset(Offset = "0x28")]
    [CanBeNull]
    private readonly InventoryController _inventoryController;

    [Token(Token = "0x6012993")]
    [Address(RVA = "0x116C840", Offset = "0x116B240", VA = "0x18116C840")]
    public ApplyKeyResult(KeyComponent key, LockableComponent lockable, bool locked, [CanBeNull] InventoryController inventoryController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012993 token=0x6012993 RVA=0x116C840");
    }

    [Token(Token = "0x6012994")]
    [Address(RVA = "0x116C950", Offset = "0x116B350", VA = "0x18116C950", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012994 token=0x6012994 RVA=0x116C950");
    }

    [Token(Token = "0x6012995")]
    [Address(RVA = "0x116CA80", Offset = "0x116B480", VA = "0x18116CA80", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012995 token=0x6012995 RVA=0x116CA80");
    }

    [Token(Token = "0x6012996")]
    [Address(RVA = "0x116CAB0", Offset = "0x116B4B0", VA = "0x18116CAB0", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012996 token=0x6012996 RVA=0x116CAB0");
    }

    [Token(Token = "0x6012997")]
    [Address(RVA = "0x116CB10", Offset = "0x116B510", VA = "0x18116CB10", Slot = "7")]
    public bool CanExecute(ItemController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012997 token=0x6012997 RVA=0x116CB10");
    }
}
