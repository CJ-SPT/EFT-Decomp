// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200319F")]
public sealed class TransferExfiltrationPaymentOperation : AbstractAsyncOperation<TransferExfiltrationPaymentOperationResult>
{
    [Token(Token = "0x4010189")]
    [FieldOffset(Offset = "0x68")]
    private readonly TransferExfiltrationPaymentOperationResult _result;

    [Token(Token = "0x6012D8C")]
    [Address(RVA = "0x11A99C0", Offset = "0x11A83C0", VA = "0x1811A99C0")]
    public TransferExfiltrationPaymentOperation(
        ushort id,
        ItemController inventoryController,
        TransferExfiltrationPaymentOperationResult simulatedResult
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D8C token=0x6012D8C RVA=0x11A99C0");
    }

    [Token(Token = "0x6012D8D")]
    [Address(RVA = "0x11A9A90", Offset = "0x11A8490", VA = "0x1811A9A90", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D8D token=0x6012D8D RVA=0x11A9A90");
    }

    [Token(Token = "0x6012D8E")]
    [Address(RVA = "0x11A9B80", Offset = "0x11A8580", VA = "0x1811A9B80", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D8E token=0x6012D8E RVA=0x11A9B80");
    }

    [Token(Token = "0x6012D8F")]
    [Address(RVA = "0x11A9BB0", Offset = "0x11A85B0", VA = "0x1811A9BB0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D8F token=0x6012D8F RVA=0x11A9BB0");
    }
}
