// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003155")]
public sealed class ExamineMalfTypeOperation : AbstractOperation
{
    [Token(Token = "0x401009F")]
    [FieldOffset(Offset = "0x40")]
    private readonly Item _item;

    [Token(Token = "0x40100A0")]
    [FieldOffset(Offset = "0x48")]
    private readonly int _raidId;

    [Token(Token = "0x6012C4B")]
    [Address(RVA = "0x1193020", Offset = "0x1191A20", VA = "0x181193020")]
    internal ExamineMalfTypeOperation(ushort id, ItemController controller, int raidId, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C4B token=0x6012C4B RVA=0x1193020");
    }

    [Token(Token = "0x6012C4C")]
    [Address(RVA = "0x11930A0", Offset = "0x1191AA0", VA = "0x1811930A0", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C4C token=0x6012C4C RVA=0x11930A0");
    }

    [Token(Token = "0x6012C4D")]
    [Address(RVA = "0x11932F0", Offset = "0x1191CF0", VA = "0x1811932F0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C4D token=0x6012C4D RVA=0x11932F0");
    }

    [Token(Token = "0x6012C4E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C4E token=0x6012C4E RVA=0x6C2000");
    }

    [Token(Token = "0x6012C4F")]
    [Address(RVA = "0x1193410", Offset = "0x1191E10", VA = "0x181193410", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C4F token=0x6012C4F RVA=0x1193410");
    }
}
