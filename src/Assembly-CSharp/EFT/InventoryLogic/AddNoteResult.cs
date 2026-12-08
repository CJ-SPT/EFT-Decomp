// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.Notes;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030C2")]
public sealed class AddNoteResult : ISyncOperation, IRollable, IOperationResult
{
    [Token(Token = "0x400FEFA")]
    [FieldOffset(Offset = "0x10")]
    public readonly NotesManager NotesManager;

    [Token(Token = "0x400FEFB")]
    [FieldOffset(Offset = "0x18")]
    public readonly Note Note;

    [Token(Token = "0x60129DA")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public AddNoteResult(NotesManager notesManager, Note note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129DA token=0x60129DA RVA=0x6FF8D0");
    }

    [Token(Token = "0x60129DB")]
    [Address(RVA = "0x1171100", Offset = "0x116FB00", VA = "0x181171100", Slot = "4")]
    public OperationResult Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129DB token=0x60129DB RVA=0x1171100");
    }

    [Token(Token = "0x60129DC")]
    [Address(RVA = "0x1171220", Offset = "0x116FC20", VA = "0x181171220", Slot = "5")]
    public void RollBack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129DC token=0x60129DC RVA=0x1171220");
    }

    [Token(Token = "0x60129DD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129DD token=0x60129DD RVA=0x6C2000");
    }

    [Token(Token = "0x60129DE")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "7")]
    public bool CanExecute(ItemController itemController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060129DE token=0x60129DE RVA=0x746A10");
    }
}
