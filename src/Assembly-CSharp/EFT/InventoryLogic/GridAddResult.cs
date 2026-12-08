// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030A0")]
public sealed class GridAddResult : ContainerAddResult
{
    [Token(Token = "0x400FE96")]
    [FieldOffset(Offset = "0x30")]
    public readonly Grid Grid;

    [Token(Token = "0x400FE97")]
    [FieldOffset(Offset = "0x38")]
    public new readonly GridItemAddress Address;

    [Token(Token = "0x400FE98")]
    [FieldOffset(Offset = "0x40")]
    private readonly IContainerResizeResult _resizeResult;

    [Token(Token = "0x6012942")]
    [Address(RVA = "0x1169490", Offset = "0x1167E90", VA = "0x181169490")]
    public GridAddResult(Grid grid, Item item, GridItemAddress to, int itemsCount, IContainerResizeResult resizeResult, bool simulated)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012942 token=0x6012942 RVA=0x1169490");
    }

    [Token(Token = "0x6012943")]
    [Address(RVA = "0x11695E0", Offset = "0x1167FE0", VA = "0x1811695E0", Slot = "8")]
    protected override void RollBackInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012943 token=0x6012943 RVA=0x11695E0");
    }

    [Token(Token = "0x6012944")]
    [Address(RVA = "0x1169710", Offset = "0x1168110", VA = "0x181169710", Slot = "7")]
    protected override void RaiseEventsInternal(IItemOwner controller, CommandStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012944 token=0x6012944 RVA=0x1169710");
    }
}
