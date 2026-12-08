// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031CC")]
public sealed class SplitToNowhereOperation : AbstractOperation
{
    [Token(Token = "0x4010209")]
    [FieldOffset(Offset = "0x40")]
    private readonly Item _item;

    [Token(Token = "0x401020A")]
    [FieldOffset(Offset = "0x48")]
    private readonly uint _count;

    [Token(Token = "0x6012E2B")]
    [Address(RVA = "0x11B7260", Offset = "0x11B5C60", VA = "0x1811B7260")]
    public SplitToNowhereOperation(ushort id, Item item, uint count, ItemController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E2B token=0x6012E2B RVA=0x11B7260");
    }

    [Token(Token = "0x6012E2C")]
    [Address(RVA = "0x11B7330", Offset = "0x11B5D30", VA = "0x1811B7330", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E2C token=0x6012E2C RVA=0x11B7330");
    }

    [Token(Token = "0x6012E2D")]
    [Address(RVA = "0x11B73C0", Offset = "0x11B5DC0", VA = "0x1811B73C0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E2D token=0x6012E2D RVA=0x11B73C0");
    }

    [Token(Token = "0x6012E2E")]
    [Address(RVA = "0x11B7410", Offset = "0x11B5E10", VA = "0x1811B7410", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E2E token=0x6012E2E RVA=0x11B7410");
    }

    [Token(Token = "0x6012E2F")]
    [Address(RVA = "0x11B7460", Offset = "0x11B5E60", VA = "0x1811B7460")]
    private void RaiseEvents(EOperationStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E2F token=0x6012E2F RVA=0x11B7460");
    }

    [Token(Token = "0x6012E30")]
    [Address(RVA = "0x11B74F0", Offset = "0x11B5EF0", VA = "0x1811B74F0", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E30 token=0x6012E30 RVA=0x11B74F0");
    }
}
