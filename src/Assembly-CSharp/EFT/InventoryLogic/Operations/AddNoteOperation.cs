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

[Token(Token = "0x2003136")]
public sealed class AddNoteOperation : AbstractAsyncOperation<AddNoteResult>
{
    [Serializable]
    [Token(Token = "0x2003137")]
    public sealed class AddNoteCommand : CommandWithOwner
    {
        [Token(Token = "0x401004D")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x401004E")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("note")]
        public Note Note;

        [Token(Token = "0x6012BFD")]
        [Address(RVA = "0x118C5B0", Offset = "0x118AFB0", VA = "0x18118C5B0")]
        public AddNoteCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BFD token=0x6012BFD RVA=0x118C5B0");
        }
    }

    [Token(Token = "0x401004C")]
    [FieldOffset(Offset = "0x68")]
    private readonly Note _note;

    [Token(Token = "0x6012BF9")]
    [Address(RVA = "0x118C170", Offset = "0x118AB70", VA = "0x18118C170")]
    internal AddNoteOperation(ushort id, ItemController controller, AddNoteResult addNoteResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BF9 token=0x6012BF9 RVA=0x118C170");
    }

    [Token(Token = "0x6012BFA")]
    [Address(RVA = "0x118C240", Offset = "0x118AC40", VA = "0x18118C240", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BFA token=0x6012BFA RVA=0x118C240");
    }

    [Token(Token = "0x6012BFB")]
    [Address(RVA = "0x118C330", Offset = "0x118AD30", VA = "0x18118C330", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BFB token=0x6012BFB RVA=0x118C330");
    }

    [Token(Token = "0x6012BFC")]
    [Address(RVA = "0x118C3F0", Offset = "0x118ADF0", VA = "0x18118C3F0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BFC token=0x6012BFC RVA=0x118C3F0");
    }
}
