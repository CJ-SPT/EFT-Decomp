// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030B9")]
public sealed class UnbindResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FED7")]
    [FieldOffset(Offset = "0x10")]
    private readonly InventoryController _controller;

    [Token(Token = "0x400FED8")]
    [FieldOffset(Offset = "0x18")]
    public readonly Item Item;

    [Token(Token = "0x400FED9")]
    [FieldOffset(Offset = "0x20")]
    public readonly EBoundItem Index;

    [Token(Token = "0x60129AF")]
    [Address(RVA = "0x116E180", Offset = "0x116CB80", VA = "0x18116E180")]
    public static OperationResult<UnbindResult> Run(InventoryController controller, Item item, EBoundItem index, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129AF token=0x60129AF RVA=0x116E180");
    }

    [Token(Token = "0x60129B0")]
    [Address(RVA = "0x116E500", Offset = "0x116CF00", VA = "0x18116E500")]
    private UnbindResult(InventoryController controller, Item item, EBoundItem index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129B0 token=0x60129B0 RVA=0x116E500");
    }

    [Token(Token = "0x60129B1")]
    [Address(RVA = "0x116E5C0", Offset = "0x116CFC0", VA = "0x18116E5C0", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129B1 token=0x60129B1 RVA=0x116E5C0");
    }

    [Token(Token = "0x60129B2")]
    [Address(RVA = "0x116E6E0", Offset = "0x116D0E0", VA = "0x18116E6E0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129B2 token=0x60129B2 RVA=0x116E6E0");
    }

    [Token(Token = "0x60129B3")]
    [Address(RVA = "0x116E930", Offset = "0x116D330", VA = "0x18116E930", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129B3 token=0x60129B3 RVA=0x116E930");
    }

    [Token(Token = "0x60129B4")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129B4 token=0x60129B4 RVA=0x746A10");
    }
}
