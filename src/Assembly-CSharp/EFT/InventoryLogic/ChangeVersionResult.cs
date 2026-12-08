// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x200309A")]
public sealed class ChangeVersionResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FE7C")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400FE7D")]
    [FieldOffset(Offset = "0x18")]
    private readonly int _previousVersion;

    [Token(Token = "0x6012919")]
    [Address(RVA = "0xAC5950", Offset = "0xAC4350", VA = "0x180AC5950")]
    public ChangeVersionResult(Item item, int previousVersion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012919 token=0x6012919 RVA=0xAC5950");
    }

    [Token(Token = "0x601291A")]
    [Address(RVA = "0x11673C0", Offset = "0x1165DC0", VA = "0x1811673C0", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601291A token=0x601291A RVA=0x11673C0");
    }

    [Token(Token = "0x601291B")]
    [Address(RVA = "0x11674E0", Offset = "0x1165EE0", VA = "0x1811674E0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601291B token=0x601291B RVA=0x11674E0");
    }

    [Token(Token = "0x601291C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void RaiseEvents(IItemOwner itemController, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601291C token=0x601291C RVA=0x6C2000");
    }

    [Token(Token = "0x601291D")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601291D token=0x601291D RVA=0x746A10");
    }
}
