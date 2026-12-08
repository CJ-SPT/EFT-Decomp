// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030B5")]
public sealed class RecodeResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FECD")]
    [FieldOffset(Offset = "0x10")]
    public readonly RecodableComponent Recodable;

    [Token(Token = "0x400FECE")]
    [FieldOffset(Offset = "0x18")]
    public readonly bool NewValue;

    [Token(Token = "0x400FECF")]
    [FieldOffset(Offset = "0x20")]
    private readonly string _profileId;

    [Token(Token = "0x601299D")]
    [Address(RVA = "0x116CC00", Offset = "0x116B600", VA = "0x18116CC00")]
    public RecodeResult(RecodableComponent recodable, bool newValue, string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601299D token=0x601299D RVA=0x116CC00");
    }

    [Token(Token = "0x601299E")]
    [Address(RVA = "0x116CF70", Offset = "0x116B970", VA = "0x18116CF70", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601299E token=0x601299E RVA=0x116CF70");
    }

    [Token(Token = "0x601299F")]
    [Address(RVA = "0x116D0D0", Offset = "0x116BAD0", VA = "0x18116D0D0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601299F token=0x601299F RVA=0x116D0D0");
    }

    [Token(Token = "0x60129A0")]
    [Address(RVA = "0x116D130", Offset = "0x116BB30", VA = "0x18116D130", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129A0 token=0x60129A0 RVA=0x116D130");
    }

    [Token(Token = "0x60129A1")]
    [Address(RVA = "0x1167380", Offset = "0x1165D80", VA = "0x181167380", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129A1 token=0x60129A1 RVA=0x1167380");
    }
}
