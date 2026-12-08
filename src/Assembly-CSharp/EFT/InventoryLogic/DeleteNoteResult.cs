// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.Notes;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030C4")]
public sealed class DeleteNoteResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FF01")]
    [FieldOffset(Offset = "0x10")]
    public readonly NotesManager NotesManager;

    [Token(Token = "0x400FF02")]
    [FieldOffset(Offset = "0x18")]
    public readonly int Index;

    [Token(Token = "0x400FF03")]
    [FieldOffset(Offset = "0x20")]
    private readonly Note _deletedNote;

    [Token(Token = "0x60129E4")]
    [Address(RVA = "0xBD4260", Offset = "0xBD2C60", VA = "0x180BD4260")]
    public DeleteNoteResult(NotesManager notesManager, int index, Note deletedNote)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129E4 token=0x60129E4 RVA=0xBD4260");
    }

    [Token(Token = "0x60129E5")]
    [Address(RVA = "0x1171580", Offset = "0x116FF80", VA = "0x181171580", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129E5 token=0x60129E5 RVA=0x1171580");
    }

    [Token(Token = "0x60129E6")]
    [Address(RVA = "0x11716A0", Offset = "0x11700A0", VA = "0x1811716A0", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129E6 token=0x60129E6 RVA=0x11716A0");
    }

    [Token(Token = "0x60129E7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129E7 token=0x60129E7 RVA=0x6C2000");
    }

    [Token(Token = "0x60129E8")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129E8 token=0x60129E8 RVA=0x746A10");
    }
}
