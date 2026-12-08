// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003151")]
public sealed class EditMapMarkerOperation : AbstractAsyncOperation<EditMapMarkerResult>
{
    [Serializable]
    [Token(Token = "0x2003152")]
    public sealed class EditMapMarkerCommand : CommandWithOwner
    {
        [Token(Token = "0x4010095")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010096")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x4010097")]
        [FieldOffset(Offset = "0x28")]
        [JsonProperty("X")]
        public int X;

        [Token(Token = "0x4010098")]
        [FieldOffset(Offset = "0x2C")]
        [JsonProperty("Y")]
        public int Y;

        [Token(Token = "0x4010099")]
        [FieldOffset(Offset = "0x30")]
        [JsonProperty("mapMarker")]
        public MapMarker MapMarker;

        [Token(Token = "0x6012C45")]
        [Address(RVA = "0x1192AB0", Offset = "0x11914B0", VA = "0x181192AB0")]
        public EditMapMarkerCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C45 token=0x6012C45 RVA=0x1192AB0");
        }
    }

    [Token(Token = "0x4010091")]
    [FieldOffset(Offset = "0x68")]
    private readonly int _x;

    [Token(Token = "0x4010092")]
    [FieldOffset(Offset = "0x6C")]
    private readonly int _y;

    [Token(Token = "0x4010093")]
    [FieldOffset(Offset = "0x70")]
    private readonly MapComponent _map;

    [Token(Token = "0x4010094")]
    [FieldOffset(Offset = "0x78")]
    private readonly MapMarker _marker;

    [Token(Token = "0x6012C41")]
    [Address(RVA = "0x1192470", Offset = "0x1190E70", VA = "0x181192470")]
    internal EditMapMarkerOperation(ushort id, ItemController controller, EditMapMarkerResult editMarkerResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C41 token=0x6012C41 RVA=0x1192470");
    }

    [Token(Token = "0x6012C42")]
    [Address(RVA = "0x11925B0", Offset = "0x1190FB0", VA = "0x1811925B0", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C42 token=0x6012C42 RVA=0x11925B0");
    }

    [Token(Token = "0x6012C43")]
    [Address(RVA = "0x11926A0", Offset = "0x11910A0", VA = "0x1811926A0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C43 token=0x6012C43 RVA=0x11926A0");
    }

    [Token(Token = "0x6012C44")]
    [Address(RVA = "0x11927E0", Offset = "0x11911E0", VA = "0x1811927E0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C44 token=0x6012C44 RVA=0x11927E0");
    }
}
