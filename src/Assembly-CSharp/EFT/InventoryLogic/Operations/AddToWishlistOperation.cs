// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003138")]
public sealed class AddToWishlistOperation : AbstractAsyncOperation<AddToWishlistOperationResult>
{
    [Serializable]
    [Token(Token = "0x2003139")]
    public sealed class AddToWishlistCommand : BaseInventoryCommand
    {
        [Token(Token = "0x4010051")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010052")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("items")]
        public Dictionary<MongoID, int> Items;

        [Token(Token = "0x6012C02")]
        [Address(RVA = "0x118CAE0", Offset = "0x118B4E0", VA = "0x18118CAE0")]
        public AddToWishlistCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C02 token=0x6012C02 RVA=0x118CAE0");
        }
    }

    [Token(Token = "0x401004F")]
    [FieldOffset(Offset = "0x68")]
    private readonly MongoID _templateId;

    [Token(Token = "0x4010050")]
    [FieldOffset(Offset = "0x80")]
    private readonly EWishlistGroup _groupType;

    [Token(Token = "0x6012BFE")]
    [Address(RVA = "0x118C640", Offset = "0x118B040", VA = "0x18118C640")]
    internal AddToWishlistOperation(ushort id, ItemController controller, AddToWishlistOperationResult addToWishlistResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BFE token=0x6012BFE RVA=0x118C640");
    }

    [Token(Token = "0x6012BFF")]
    [Address(RVA = "0x118C730", Offset = "0x118B130", VA = "0x18118C730", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BFF token=0x6012BFF RVA=0x118C730");
    }

    [Token(Token = "0x6012C00")]
    [Address(RVA = "0x118C820", Offset = "0x118B220", VA = "0x18118C820", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C00 token=0x6012C00 RVA=0x118C820");
    }

    [Token(Token = "0x6012C01")]
    [Address(RVA = "0x118C8F0", Offset = "0x118B2F0", VA = "0x18118C8F0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C01 token=0x6012C01 RVA=0x118C8F0");
    }
}
