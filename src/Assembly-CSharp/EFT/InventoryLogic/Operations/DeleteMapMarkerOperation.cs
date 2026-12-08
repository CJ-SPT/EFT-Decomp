// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200314D")]
public sealed class DeleteMapMarkerOperation : AbstractAsyncOperation<DeleteMapMarkerResult>
{
    [Serializable]
    [Token(Token = "0x200314E")]
    public sealed class DeleteMapMarkerCommand : CommandWithOwner
    {
        [Token(Token = "0x401008A")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x401008B")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x401008C")]
        [FieldOffset(Offset = "0x28")]
        [JsonProperty("X")]
        public int X;

        [Token(Token = "0x401008D")]
        [FieldOffset(Offset = "0x2C")]
        [JsonProperty("Y")]
        public int Y;

        [Token(Token = "0x6012C3B")]
        [Address(RVA = "0x1192000", Offset = "0x1190A00", VA = "0x181192000")]
        public DeleteMapMarkerCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C3B token=0x6012C3B RVA=0x1192000");
        }
    }

    [Token(Token = "0x4010087")]
    [FieldOffset(Offset = "0x68")]
    private readonly int _x;

    [Token(Token = "0x4010088")]
    [FieldOffset(Offset = "0x6C")]
    private readonly int _y;

    [Token(Token = "0x4010089")]
    [FieldOffset(Offset = "0x70")]
    private readonly MapComponent _map;

    [Token(Token = "0x6012C37")]
    [Address(RVA = "0x1191AD0", Offset = "0x11904D0", VA = "0x181191AD0")]
    internal DeleteMapMarkerOperation(ushort id, ItemController controller, DeleteMapMarkerResult deleteMarkerResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C37 token=0x6012C37 RVA=0x1191AD0");
    }

    [Token(Token = "0x6012C38")]
    [Address(RVA = "0x1191BB0", Offset = "0x11905B0", VA = "0x181191BB0", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C38 token=0x6012C38 RVA=0x1191BB0");
    }

    [Token(Token = "0x6012C39")]
    [Address(RVA = "0x1191CA0", Offset = "0x11906A0", VA = "0x181191CA0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C39 token=0x6012C39 RVA=0x1191CA0");
    }

    [Token(Token = "0x6012C3A")]
    [Address(RVA = "0x1191D80", Offset = "0x1190780", VA = "0x181191D80", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C3A token=0x6012C3A RVA=0x1191D80");
    }
}
