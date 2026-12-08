// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200313F")]
public sealed class BindItemOperation : AbstractAsyncOperation<BindResult>
{
    [Serializable]
    [Token(Token = "0x2003140")]
    public sealed class BindCommand : CommandWithOwner
    {
        [Token(Token = "0x4010065")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010066")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x4010067")]
        [FieldOffset(Offset = "0x28")]
        [JsonProperty("index")]
        public EBoundItem Index;

        [Token(Token = "0x6012C16")]
        [Address(RVA = "0x118E410", Offset = "0x118CE10", VA = "0x18118E410")]
        public BindCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C16 token=0x6012C16 RVA=0x118E410");
        }
    }

    [Token(Token = "0x4010063")]
    [FieldOffset(Offset = "0x68")]
    private readonly Item _item;

    [Token(Token = "0x4010064")]
    [FieldOffset(Offset = "0x70")]
    private readonly EBoundItem _index;

    [Token(Token = "0x6012C12")]
    [Address(RVA = "0x118DF30", Offset = "0x118C930", VA = "0x18118DF30")]
    public BindItemOperation(ushort id, ItemController controller, BindResult bindResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C12 token=0x6012C12 RVA=0x118DF30");
    }

    [Token(Token = "0x6012C13")]
    [Address(RVA = "0x118E010", Offset = "0x118CA10", VA = "0x18118E010", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C13 token=0x6012C13 RVA=0x118E010");
    }

    [Token(Token = "0x6012C14")]
    [Address(RVA = "0x118E100", Offset = "0x118CB00", VA = "0x18118E100", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C14 token=0x6012C14 RVA=0x118E100");
    }

    [Token(Token = "0x6012C15")]
    [Address(RVA = "0x118E1D0", Offset = "0x118CBD0", VA = "0x18118E1D0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C15 token=0x6012C15 RVA=0x118E1D0");
    }
}
