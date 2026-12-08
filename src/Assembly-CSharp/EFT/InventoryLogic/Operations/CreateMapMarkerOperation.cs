// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200314B")]
public sealed class CreateMapMarkerOperation : AbstractAsyncOperation<CreateMapMarkerResult>
{
    [Serializable]
    [Token(Token = "0x200314C")]
    public sealed class CreateMapMarkerCommand : CommandWithOwner
    {
        [Token(Token = "0x4010084")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010085")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x4010086")]
        [FieldOffset(Offset = "0x28")]
        [JsonProperty("mapMarker")]
        public MapMarker MapMarker;

        [Token(Token = "0x6012C36")]
        [Address(RVA = "0x1191A40", Offset = "0x1190440", VA = "0x181191A40")]
        public CreateMapMarkerCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C36 token=0x6012C36 RVA=0x1191A40");
        }
    }

    [Token(Token = "0x4010082")]
    [FieldOffset(Offset = "0x68")]
    private readonly MapComponent _map;

    [Token(Token = "0x4010083")]
    [FieldOffset(Offset = "0x70")]
    private readonly MapMarker _marker;

    [Token(Token = "0x6012C32")]
    [Address(RVA = "0x1191410", Offset = "0x118FE10", VA = "0x181191410")]
    internal CreateMapMarkerOperation(ushort id, ItemController controller, CreateMapMarkerResult createMapMarkerResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C32 token=0x6012C32 RVA=0x1191410");
    }

    [Token(Token = "0x6012C33")]
    [Address(RVA = "0x1191550", Offset = "0x118FF50", VA = "0x181191550", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C33 token=0x6012C33 RVA=0x1191550");
    }

    [Token(Token = "0x6012C34")]
    [Address(RVA = "0x1191640", Offset = "0x1190040", VA = "0x181191640", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C34 token=0x6012C34 RVA=0x1191640");
    }

    [Token(Token = "0x6012C35")]
    [Address(RVA = "0x1191770", Offset = "0x1190170", VA = "0x181191770", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C35 token=0x6012C35 RVA=0x1191770");
    }
}
