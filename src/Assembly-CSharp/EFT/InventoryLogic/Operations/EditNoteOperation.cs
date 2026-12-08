// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Notes;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003153")]
public sealed class EditNoteOperation : AbstractAsyncOperation<EditNoteResult>
{
    [Serializable]
    [Token(Token = "0x2003154")]
    public sealed class EditNoteCommand : CommandWithOwner
    {
        [Token(Token = "0x401009C")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x401009D")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("index")]
        public int Index;

        [Token(Token = "0x401009E")]
        [FieldOffset(Offset = "0x28")]
        [JsonProperty("note")]
        public Note Note;

        [Token(Token = "0x6012C4A")]
        [Address(RVA = "0x1192F90", Offset = "0x1191990", VA = "0x181192F90")]
        public EditNoteCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C4A token=0x6012C4A RVA=0x1192F90");
        }
    }

    [Token(Token = "0x401009A")]
    [FieldOffset(Offset = "0x68")]
    private readonly int _index;

    [Token(Token = "0x401009B")]
    [FieldOffset(Offset = "0x70")]
    private readonly Note _note;

    [Token(Token = "0x6012C46")]
    [Address(RVA = "0x1192B40", Offset = "0x1191540", VA = "0x181192B40")]
    internal EditNoteOperation(ushort id, ItemController controller, EditNoteResult editNoteResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C46 token=0x6012C46 RVA=0x1192B40");
    }

    [Token(Token = "0x6012C47")]
    [Address(RVA = "0x1192C20", Offset = "0x1191620", VA = "0x181192C20", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C47 token=0x6012C47 RVA=0x1192C20");
    }

    [Token(Token = "0x6012C48")]
    [Address(RVA = "0x1192D10", Offset = "0x1191710", VA = "0x181192D10", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C48 token=0x6012C48 RVA=0x1192D10");
    }

    [Token(Token = "0x6012C49")]
    [Address(RVA = "0x1192DD0", Offset = "0x11917D0", VA = "0x181192DD0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C49 token=0x6012C49 RVA=0x1192DD0");
    }
}
