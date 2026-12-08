// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x200309F")]
public class ContainerAddResult : ItemInContainerOperationResult
{
    [Token(Token = "0x400FE95")]
    [FieldOffset(Offset = "0x28")]
    private readonly int _itemsCount;

    [Token(Token = "0x601293E")]
    [Address(RVA = "0x11692F0", Offset = "0x1167CF0", VA = "0x1811692F0")]
    public ContainerAddResult(Item item, ItemAddress to, int itemsCount, bool simulated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601293E token=0x601293E RVA=0x11692F0");
    }

    [Token(Token = "0x601293F")]
    [Address(RVA = "0x1169330", Offset = "0x1167D30", VA = "0x181169330", Slot = "7")]
    protected override void RaiseEventsInternal(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601293F token=0x601293F RVA=0x1169330");
    }

    [Token(Token = "0x6012940")]
    [Address(RVA = "0x1169370", Offset = "0x1167D70", VA = "0x181169370", Slot = "8")]
    protected override void RollBackInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012940 token=0x6012940 RVA=0x1169370");
    }

    [Token(Token = "0x6012941")]
    [Address(RVA = "0x1169470", Offset = "0x1167E70", VA = "0x181169470")]
    public static implicit operator int(ContainerAddResult addResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012941 token=0x6012941 RVA=0x1169470");
    }
}
