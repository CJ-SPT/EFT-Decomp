// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200314F")]
public sealed class DeleteNoteOperation : AbstractAsyncOperation<DeleteNoteResult>
{
    [Serializable]
    [Token(Token = "0x2003150")]
    public sealed class DeleteNoteCommand : CommandWithOwner
    {
        [Token(Token = "0x401008F")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010090")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("index")]
        public int Index;

        [Token(Token = "0x6012C40")]
        [Address(RVA = "0x11923E0", Offset = "0x1190DE0", VA = "0x1811923E0")]
        public DeleteNoteCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C40 token=0x6012C40 RVA=0x11923E0");
        }
    }

    [Token(Token = "0x401008E")]
    [FieldOffset(Offset = "0x68")]
    private readonly int _index;

    [Token(Token = "0x6012C3C")]
    [Address(RVA = "0x1192090", Offset = "0x1190A90", VA = "0x181192090")]
    internal DeleteNoteOperation(ushort id, ItemController controller, DeleteNoteResult deleteNoteResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C3C token=0x6012C3C RVA=0x1192090");
    }

    [Token(Token = "0x6012C3D")]
    [Address(RVA = "0x1192120", Offset = "0x1190B20", VA = "0x181192120", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C3D token=0x6012C3D RVA=0x1192120");
    }

    [Token(Token = "0x6012C3E")]
    [Address(RVA = "0x1192210", Offset = "0x1190C10", VA = "0x181192210", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C3E token=0x6012C3E RVA=0x1192210");
    }

    [Token(Token = "0x6012C3F")]
    [Address(RVA = "0x1192280", Offset = "0x1190C80", VA = "0x181192280", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C3F token=0x6012C3F RVA=0x1192280");
    }
}
