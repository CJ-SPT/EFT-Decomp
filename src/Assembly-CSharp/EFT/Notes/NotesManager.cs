// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using CommonAssets.Scripts.Utilities;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.BinarySerialization;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Notes;

[Token(Token = "0x2002D42")]
public sealed class NotesManager : ILockable
{
    [Token(Token = "0x2002D43")]
    [GenerateBinarySerialization]
    public sealed class NotesDescriptor
    {
        [Token(Token = "0x400F446")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("Notes")]
        public Note[] Notes;

        [Token(Token = "0x6011812")]
        [Address(RVA = "0x105B910", Offset = "0x105A310", VA = "0x18105B910")]
        public NotesDescriptor()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011812 token=0x6011812 RVA=0x105B910");
        }

        [Token(Token = "0x6011813")]
        [Address(RVA = "0x105B9D0", Offset = "0x105A3D0", VA = "0x18105B9D0")]
        public NotesDescriptor(NotesManager notes)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011813 token=0x6011813 RVA=0x105B9D0");
        }
    }

    [Token(Token = "0x400F444")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<Note> _notes;

    [Token(Token = "0x400F445")]
    [FieldOffset(Offset = "0x18")]
    private readonly BindableState<bool> _transactionInProcess;

    [Token(Token = "0x17002B00")]
    public IReadOnlyList<Note> Notes
    {
        [Token(Token = "0x6011809")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011809 token=0x6011809 RVA=0x747140"); }
    }

    [Token(Token = "0x17002B01")]
    public IBindable<bool> TransactionInProcess
    {
        [Token(Token = "0x601180A")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601180A token=0x601180A RVA=0x765DD0"); }
    }

    [Token(Token = "0x17002B02")]
    private BindableState<bool> CommonAssets_002EScripts_002EUtilities_002EILockable_002ELocked
    {
        [Token(Token = "0x601180B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
        get
        {
            // Reimplemented token=0x0601180B nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._transactionInProcess;
        }
    }

    [Token(Token = "0x601180C")]
    [Address(RVA = "0x105AC30", Offset = "0x1059630", VA = "0x18105AC30")]
    public NotesManager(NotesDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601180C token=0x601180C RVA=0x105AC30");
    }

    [Token(Token = "0x601180D")]
    [Address(RVA = "0x105AE00", Offset = "0x1059800", VA = "0x18105AE00")]
    public OperationResult<AddNoteResult> AddNote(Note note, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601180D token=0x601180D RVA=0x105AE00");
    }

    [Token(Token = "0x601180E")]
    [Address(RVA = "0x105B160", Offset = "0x1059B60", VA = "0x18105B160")]
    public void InsertNote(int index, Note note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601180E token=0x601180E RVA=0x105B160");
    }

    [Token(Token = "0x601180F")]
    [Address(RVA = "0x105B1D0", Offset = "0x1059BD0", VA = "0x18105B1D0")]
    public OperationResult<EditNoteResult> EditNote(int index, Note note, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601180F token=0x601180F RVA=0x105B1D0");
    }

    [Token(Token = "0x6011810")]
    [Address(RVA = "0x105B5B0", Offset = "0x1059FB0", VA = "0x18105B5B0")]
    public OperationResult<DeleteNoteResult> DeleteNote(int index, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011810 token=0x6011810 RVA=0x105B5B0");
    }

    [Token(Token = "0x6011811")]
    [Address(RVA = "0x105B8B0", Offset = "0x105A2B0", VA = "0x18105B8B0")]
    public void RemoveNote(Note note)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011811 token=0x6011811 RVA=0x105B8B0");
    }
}
