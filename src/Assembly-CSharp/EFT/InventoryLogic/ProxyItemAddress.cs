// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003050")]
public sealed class ProxyItemAddress : ItemAddress
{
    [Token(Token = "0x400FDB2")]
    [FieldOffset(Offset = "0x18")]
    public readonly bool Searched;

    [Token(Token = "0x400FDB3")]
    [FieldOffset(Offset = "0x20")]
    private readonly ItemAddress _sourceAddress;

    [Token(Token = "0x17002F72")]
    public override string ContainerName
    {
        [Token(Token = "0x6012781")]
        [Address(RVA = "0x113DAA0", Offset = "0x113C4A0", VA = "0x18113DAA0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012781 token=0x6012781 RVA=0x113DAA0"); }
    }

    [Token(Token = "0x6012780")]
    [Address(RVA = "0x113D9C0", Offset = "0x113C3C0", VA = "0x18113D9C0")]
    public ProxyItemAddress(ItemAddress sourceAddress, bool searched)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012780 token=0x6012780 RVA=0x113D9C0");
    }

    [Token(Token = "0x6012782")]
    [Address(RVA = "0x113DAD0", Offset = "0x113C4D0", VA = "0x18113DAD0", Slot = "5")]
    public override Option<int> GetMaxAddCount(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012782 token=0x6012782 RVA=0x113DAD0");
    }

    [Token(Token = "0x6012783")]
    [Address(RVA = "0x113DB10", Offset = "0x113C510", VA = "0x18113DB10", Slot = "6")]
    public override OperationResult<ContainerAddResult> Add(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012783 token=0x6012783 RVA=0x113DB10");
    }

    [Token(Token = "0x6012784")]
    [Address(RVA = "0x113DB60", Offset = "0x113C560", VA = "0x18113DB60", Slot = "7")]
    public override OperationResult<ContainerAddResult> AddWithoutRestrictions(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012784 token=0x6012784 RVA=0x113DB60");
    }

    [Token(Token = "0x6012785")]
    [Address(RVA = "0x113DBA0", Offset = "0x113C5A0", VA = "0x18113DBA0", Slot = "8")]
    public override OperationResult<ContainerRemoveResult> Remove(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012785 token=0x6012785 RVA=0x113DBA0");
    }

    [Token(Token = "0x6012786")]
    [Address(RVA = "0x113DBF0", Offset = "0x113C5F0", VA = "0x18113DBF0", Slot = "9")]
    public override OperationResult<ContainerRemoveResult> RemoveWithoutRestrictions(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012786 token=0x6012786 RVA=0x113DBF0");
    }

    [Token(Token = "0x6012787")]
    [Address(RVA = "0x113DC30", Offset = "0x113C630", VA = "0x18113DC30", Slot = "10")]
    public override ItemAddressDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012787 token=0x6012787 RVA=0x113DC30");
    }
}
