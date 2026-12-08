// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003168")]
public sealed class PurchaseTraderServiceOperation : AbstractAsyncOperation<PurchaseTraderServiceOperationResult>
{
    [Token(Token = "0x40100D7")]
    [FieldOffset(Offset = "0x68")]
    private readonly PurchaseTraderServiceOperationResult _result;

    [Token(Token = "0x6012CA8")]
    [Address(RVA = "0x1198DE0", Offset = "0x11977E0", VA = "0x181198DE0")]
    public PurchaseTraderServiceOperation(
        ushort id,
        ItemController inventoryController,
        PurchaseTraderServiceOperationResult simulatedResult
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CA8 token=0x6012CA8 RVA=0x1198DE0");
    }

    [Token(Token = "0x6012CA9")]
    [Address(RVA = "0x1198EB0", Offset = "0x11978B0", VA = "0x181198EB0", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CA9 token=0x6012CA9 RVA=0x1198EB0");
    }

    [Token(Token = "0x6012CAA")]
    [Address(RVA = "0x1198FA0", Offset = "0x11979A0", VA = "0x181198FA0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CAA token=0x6012CAA RVA=0x1198FA0");
    }

    [Token(Token = "0x6012CAB")]
    [Address(RVA = "0x1199070", Offset = "0x1197A70", VA = "0x181199070", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CAB token=0x6012CAB RVA=0x1199070");
    }
}
