// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.Notes;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030C3")]
public sealed class EditNoteResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FEFC")]
    [FieldOffset(Offset = "0x10")]
    public readonly NotesManager NotesManager;

    [Token(Token = "0x400FEFD")]
    [FieldOffset(Offset = "0x18")]
    public readonly int Index;

    [Token(Token = "0x400FEFE")]
    [FieldOffset(Offset = "0x20")]
    public readonly Note Note;

    [Token(Token = "0x400FEFF")]
    [FieldOffset(Offset = "0x28")]
    private readonly Note _changedNote;

    [Token(Token = "0x400FF00")]
    [FieldOffset(Offset = "0x30")]
    private readonly string _oldText;

    [Token(Token = "0x60129DF")]
    [Address(RVA = "0x1171280", Offset = "0x116FC80", VA = "0x181171280")]
    public EditNoteResult(NotesManager notesManager, int index, Note note, Note changedNote, string oldText)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129DF token=0x60129DF RVA=0x1171280");
    }

    [Token(Token = "0x60129E0")]
    [Address(RVA = "0x11713E0", Offset = "0x116FDE0", VA = "0x1811713E0", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129E0 token=0x60129E0 RVA=0x11713E0");
    }

    [Token(Token = "0x60129E1")]
    [Address(RVA = "0x1171510", Offset = "0x116FF10", VA = "0x181171510", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129E1 token=0x60129E1 RVA=0x1171510");
    }

    [Token(Token = "0x60129E2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129E2 token=0x60129E2 RVA=0x6C2000");
    }

    [Token(Token = "0x60129E3")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129E3 token=0x60129E3 RVA=0x746A10");
    }
}
