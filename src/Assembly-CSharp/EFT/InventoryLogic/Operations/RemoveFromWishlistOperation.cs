// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003178")]
public sealed class RemoveFromWishlistOperation : AbstractAsyncOperation<RemoveFromWishlistOperationResult>
{
    [Serializable]
    [Token(Token = "0x2003179")]
    public sealed class RemoveFromWishlistOperationCommand : BaseInventoryCommand
    {
        [Token(Token = "0x40100F8")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x40100F9")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("items")]
        public MongoID[] Items;

        [Token(Token = "0x6012CE1")]
        [Address(RVA = "0x119CE20", Offset = "0x119B820", VA = "0x18119CE20")]
        public RemoveFromWishlistOperationCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CE1 token=0x6012CE1 RVA=0x119CE20");
        }
    }

    [Token(Token = "0x40100F6")]
    [FieldOffset(Offset = "0x68")]
    private readonly MongoID _templateId;

    [Token(Token = "0x40100F7")]
    [FieldOffset(Offset = "0x80")]
    private readonly EWishlistGroup _groupType;

    [Token(Token = "0x6012CDD")]
    [Address(RVA = "0x119C9A0", Offset = "0x119B3A0", VA = "0x18119C9A0")]
    internal RemoveFromWishlistOperation(ushort id, ItemController controller, RemoveFromWishlistOperationResult removeFromWishlistResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CDD token=0x6012CDD RVA=0x119C9A0");
    }

    [Token(Token = "0x6012CDE")]
    [Address(RVA = "0x119CA90", Offset = "0x119B490", VA = "0x18119CA90", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CDE token=0x6012CDE RVA=0x119CA90");
    }

    [Token(Token = "0x6012CDF")]
    [Address(RVA = "0x119CB80", Offset = "0x119B580", VA = "0x18119CB80", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CDF token=0x6012CDF RVA=0x119CB80");
    }

    [Token(Token = "0x6012CE0")]
    [Address(RVA = "0x119CC50", Offset = "0x119B650", VA = "0x18119CC50", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CE0 token=0x6012CE0 RVA=0x119CC50");
    }
}
