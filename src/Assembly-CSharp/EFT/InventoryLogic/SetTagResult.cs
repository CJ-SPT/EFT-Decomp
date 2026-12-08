// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030C8")]
public sealed class SetTagResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FF0F")]
    [FieldOffset(Offset = "0x10")]
    public readonly TagComponent Tag;

    [Token(Token = "0x400FF10")]
    [FieldOffset(Offset = "0x18")]
    public readonly string Name;

    [Token(Token = "0x400FF11")]
    [FieldOffset(Offset = "0x20")]
    public readonly int Color;

    [Token(Token = "0x400FF12")]
    [FieldOffset(Offset = "0x28")]
    private readonly string _oldName;

    [Token(Token = "0x400FF13")]
    [FieldOffset(Offset = "0x30")]
    private readonly int _oldColor;

    [Token(Token = "0x60129F8")]
    [Address(RVA = "0x11723E0", Offset = "0x1170DE0", VA = "0x1811723E0")]
    internal SetTagResult(TagComponent tag, string name, int color, string oldName, int oldColor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129F8 token=0x60129F8 RVA=0x11723E0");
    }

    [Token(Token = "0x60129F9")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129F9 token=0x60129F9 RVA=0x746A10");
    }

    [Token(Token = "0x60129FA")]
    [Address(RVA = "0x1172510", Offset = "0x1170F10", VA = "0x181172510", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129FA token=0x60129FA RVA=0x1172510");
    }

    [Token(Token = "0x60129FB")]
    [Address(RVA = "0x1172640", Offset = "0x1171040", VA = "0x181172640", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129FB token=0x60129FB RVA=0x1172640");
    }

    [Token(Token = "0x60129FC")]
    [Address(RVA = "0x1172680", Offset = "0x1171080", VA = "0x181172680", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129FC token=0x60129FC RVA=0x1172680");
    }
}
