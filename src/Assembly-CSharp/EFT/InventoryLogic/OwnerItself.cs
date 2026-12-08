// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003051")]
public abstract class OwnerItself : ItemAddress
{
    [Token(Token = "0x400FDB4")]
    [FieldOffset(Offset = "0x18")]
    private readonly IItemOwner _owner;

    [Token(Token = "0x17002F73")]
    public override string ContainerName
    {
        [Token(Token = "0x6012788")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012788 token=0x6012788 RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x6012789")]
    [Address(RVA = "0xC70F40", Offset = "0xC6F940", VA = "0x180C70F40")]
    protected OwnerItself(IItemOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012789 token=0x6012789 RVA=0xC70F40");
    }

    [Token(Token = "0x601278A")]
    [Address(RVA = "0x113DC60", Offset = "0x113C660", VA = "0x18113DC60", Slot = "5")]
    public override Option<int> GetMaxAddCount(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601278A token=0x601278A RVA=0x113DC60");
    }

    [Token(Token = "0x601278B")]
    [Address(RVA = "0x113DD30", Offset = "0x113C730", VA = "0x18113DD30", Slot = "6")]
    public override OperationResult<ContainerAddResult> Add(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601278B token=0x601278B RVA=0x113DD30");
    }

    [Token(Token = "0x601278C")]
    [Address(RVA = "0x113DE80", Offset = "0x113C880", VA = "0x18113DE80", Slot = "7")]
    public override OperationResult<ContainerAddResult> AddWithoutRestrictions(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601278C token=0x601278C RVA=0x113DE80");
    }

    [Token(Token = "0x601278D")]
    [Address(RVA = "0x113DEC0", Offset = "0x113C8C0", VA = "0x18113DEC0", Slot = "8")]
    public override OperationResult<ContainerRemoveResult> Remove(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601278D token=0x601278D RVA=0x113DEC0");
    }

    [Token(Token = "0x601278E")]
    [Address(RVA = "0x113E010", Offset = "0x113CA10", VA = "0x18113E010", Slot = "9")]
    public override OperationResult<ContainerRemoveResult> RemoveWithoutRestrictions(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601278E token=0x601278E RVA=0x113E010");
    }

    [Token(Token = "0x601278F")]
    [Address(RVA = "0x113E050", Offset = "0x113CA50", VA = "0x18113E050", Slot = "10")]
    public override ItemAddressDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601278F token=0x601278F RVA=0x113E050");
    }

    [Token(Token = "0x6012790")]
    [Address(RVA = "0x113E290", Offset = "0x113CC90", VA = "0x18113E290", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012790 token=0x6012790 RVA=0x113E290");
    }
}
