// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003156")]
public sealed class ExamineMalfunctionOperation : AbstractOperation
{
    [Token(Token = "0x40100A1")]
    [FieldOffset(Offset = "0x40")]
    private readonly Item _item;

    [Token(Token = "0x40100A2")]
    [FieldOffset(Offset = "0x48")]
    private readonly int _raidId;

    [Token(Token = "0x6012C50")]
    [Address(RVA = "0x1193020", Offset = "0x1191A20", VA = "0x181193020")]
    internal ExamineMalfunctionOperation(ushort id, ItemController controller, int raidId, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C50 token=0x6012C50 RVA=0x1193020");
    }

    [Token(Token = "0x6012C51")]
    [Address(RVA = "0x1193460", Offset = "0x1191E60", VA = "0x181193460", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C51 token=0x6012C51 RVA=0x1193460");
    }

    [Token(Token = "0x6012C52")]
    [Address(RVA = "0x1193570", Offset = "0x1191F70", VA = "0x181193570", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C52 token=0x6012C52 RVA=0x1193570");
    }

    [Token(Token = "0x6012C53")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C53 token=0x6012C53 RVA=0x6C2000");
    }

    [Token(Token = "0x6012C54")]
    [Address(RVA = "0x1193690", Offset = "0x1192090", VA = "0x181193690", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C54 token=0x6012C54 RVA=0x1193690");
    }
}
