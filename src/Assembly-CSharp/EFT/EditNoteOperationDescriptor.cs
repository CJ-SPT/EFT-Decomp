// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic.Operations;
using EFT.Notes;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001A96")]
public sealed class EditNoteOperationDescriptor : InventoryOperationDescriptor
{
    [Token(Token = "0x4009BD5")]
    [FieldOffset(Offset = "0x30")]
    public int Index;

    [Token(Token = "0x4009BD6")]
    [FieldOffset(Offset = "0x38")]
    public Note Note;

    [Token(Token = "0x600AEA2")]
    [Address(RVA = "0x7F4530", Offset = "0x7F2F30", VA = "0x1807F4530", Slot = "6")]
    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEA2 token=0x600AEA2 RVA=0x7F4530");
    }

    [Token(Token = "0x600AEA3")]
    [Address(RVA = "0x7F4720", Offset = "0x7F3120", VA = "0x1807F4720", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEA3 token=0x600AEA3 RVA=0x7F4720");
    }

    [Token(Token = "0x600AEA4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public EditNoteOperationDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEA4 token=0x600AEA4 RVA=0x6C2000");
    }
}
