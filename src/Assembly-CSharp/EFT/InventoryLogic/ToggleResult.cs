// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030B6")]
public sealed class ToggleResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FED0")]
    [FieldOffset(Offset = "0x10")]
    public readonly TogglableComponent Togglable;

    [Token(Token = "0x400FED1")]
    [FieldOffset(Offset = "0x18")]
    private readonly bool _newValue;

    [Token(Token = "0x60129A2")]
    [Address(RVA = "0x9624E0", Offset = "0x960EE0", VA = "0x1809624E0")]
    public ToggleResult(TogglableComponent togglable, bool newValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129A2 token=0x60129A2 RVA=0x9624E0");
    }

    [Token(Token = "0x60129A3")]
    [Address(RVA = "0x116D1F0", Offset = "0x116BBF0", VA = "0x18116D1F0", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129A3 token=0x60129A3 RVA=0x116D1F0");
    }

    [Token(Token = "0x60129A4")]
    [Address(RVA = "0x116D320", Offset = "0x116BD20", VA = "0x18116D320", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129A4 token=0x60129A4 RVA=0x116D320");
    }

    [Token(Token = "0x60129A5")]
    [Address(RVA = "0x116D360", Offset = "0x116BD60", VA = "0x18116D360", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129A5 token=0x60129A5 RVA=0x116D360");
    }

    [Token(Token = "0x60129A6")]
    [Address(RVA = "0x1167380", Offset = "0x1165D80", VA = "0x181167380", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129A6 token=0x60129A6 RVA=0x1167380");
    }
}
