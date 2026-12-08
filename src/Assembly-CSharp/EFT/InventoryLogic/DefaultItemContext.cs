// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030EA")]
public class DefaultItemContext<TItem> : ItemContext
    where TItem : Item
{
    [Token(Token = "0x400FF96")]
    [FieldOffset(Offset = "0x0")]
    public readonly TItem CastItem;

    [Token(Token = "0x6012A8B")]
    public DefaultItemContext(TItem item, EItemViewType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A8B token=0x6012A8B RVA=unavailable");
    }

    [Token(Token = "0x6012A8C")]
    protected DefaultItemContext(TItem item, ItemContext source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A8C token=0x6012A8C RVA=unavailable");
    }

    [Token(Token = "0x6012A8D")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A8D token=0x6012A8D RVA=unavailable");
    }
}

[Token(Token = "0x20030EE")]
public sealed class DefaultItemContext : ItemContext
{
    [Token(Token = "0x6012A9F")]
    [Address(RVA = "0x117BB40", Offset = "0x117A540", VA = "0x18117BB40")]
    public DefaultItemContext(Item item, EItemViewType viewType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A9F token=0x6012A9F RVA=0x117BB40");
    }

    [Token(Token = "0x6012AA0")]
    [Address(RVA = "0x117BBC0", Offset = "0x117A5C0", VA = "0x18117BBC0")]
    private DefaultItemContext(Item item, ItemContext source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AA0 token=0x6012AA0 RVA=0x117BBC0");
    }

    [Token(Token = "0x6012AA1")]
    [Address(RVA = "0x117BC50", Offset = "0x117A650", VA = "0x18117BC50", Slot = "13")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AA1 token=0x6012AA1 RVA=0x117BC50");
    }

    [Token(Token = "0x6012AA2")]
    [Address(RVA = "0x117BD10", Offset = "0x117A710", VA = "0x18117BD10")]
    public static DefaultItemContext CreateChildFrom(Item item, ItemContext sourceContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AA2 token=0x6012AA2 RVA=0x117BD10");
    }
}
