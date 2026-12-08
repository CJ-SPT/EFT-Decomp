// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003146")]
public sealed class ChangeWishlistItemCategoryOperation : AbstractAsyncOperation<ChangeWishlistItemCategoryOperationResult>
{
    [Serializable]
    [Token(Token = "0x2003147")]
    public sealed class ChangeWishlistGroupCommand : BaseInventoryCommand
    {
        [Token(Token = "0x4010075")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010076")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("item")]
        public MongoID Item;

        [Token(Token = "0x4010077")]
        [FieldOffset(Offset = "0x30")]
        [JsonProperty("category")]
        public int Category;

        [Token(Token = "0x6012C23")]
        [Address(RVA = "0x1190610", Offset = "0x118F010", VA = "0x181190610")]
        public ChangeWishlistGroupCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C23 token=0x6012C23 RVA=0x1190610");
        }
    }

    [Token(Token = "0x4010073")]
    [FieldOffset(Offset = "0x68")]
    private readonly MongoID _templateId;

    [Token(Token = "0x4010074")]
    [FieldOffset(Offset = "0x80")]
    private readonly EWishlistGroup _groupType;

    [Token(Token = "0x6012C1F")]
    [Address(RVA = "0x1190230", Offset = "0x118EC30", VA = "0x181190230")]
    internal ChangeWishlistItemCategoryOperation(
        ushort id,
        ItemController controller,
        ChangeWishlistItemCategoryOperationResult changeCategoryResult
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C1F token=0x6012C1F RVA=0x1190230");
    }

    [Token(Token = "0x6012C20")]
    [Address(RVA = "0x1190320", Offset = "0x118ED20", VA = "0x181190320", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C20 token=0x6012C20 RVA=0x1190320");
    }

    [Token(Token = "0x6012C21")]
    [Address(RVA = "0x1190410", Offset = "0x118EE10", VA = "0x181190410", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C21 token=0x6012C21 RVA=0x1190410");
    }

    [Token(Token = "0x6012C22")]
    [Address(RVA = "0x11904E0", Offset = "0x118EEE0", VA = "0x1811904E0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C22 token=0x6012C22 RVA=0x11904E0");
    }
}
