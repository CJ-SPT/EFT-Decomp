// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003053")]
public abstract class StackSlotItemAddress : ItemAddress
{
    [Token(Token = "0x400FDB6")]
    [FieldOffset(Offset = "0x18")]
    public readonly StackSlot StackSlot;

    [Token(Token = "0x17002F75")]
    public override string ContainerName
    {
        [Token(Token = "0x601279D")]
        [Address(RVA = "0x113E820", Offset = "0x113D220", VA = "0x18113E820", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601279D token=0x601279D RVA=0x113E820"); }
    }

    [Token(Token = "0x601279E")]
    [Address(RVA = "0xC70F40", Offset = "0xC6F940", VA = "0x180C70F40")]
    protected StackSlotItemAddress(StackSlot stackSlot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601279E token=0x601279E RVA=0xC70F40");
    }

    [Token(Token = "0x601279F")]
    [Address(RVA = "0x113E870", Offset = "0x113D270", VA = "0x18113E870", Slot = "5")]
    public override Option<int> GetMaxAddCount(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601279F token=0x601279F RVA=0x113E870");
    }

    [Token(Token = "0x60127A0")]
    [Address(RVA = "0x113E8B0", Offset = "0x113D2B0", VA = "0x18113E8B0", Slot = "6")]
    public override OperationResult<ContainerAddResult> Add(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127A0 token=0x60127A0 RVA=0x113E8B0");
    }

    [Token(Token = "0x60127A1")]
    [Address(RVA = "0x113DE80", Offset = "0x113C880", VA = "0x18113DE80", Slot = "7")]
    public override OperationResult<ContainerAddResult> AddWithoutRestrictions(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127A1 token=0x60127A1 RVA=0x113DE80");
    }

    [Token(Token = "0x60127A2")]
    [Address(RVA = "0x113E8F0", Offset = "0x113D2F0", VA = "0x18113E8F0", Slot = "8")]
    public override OperationResult<ContainerRemoveResult> Remove(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127A2 token=0x60127A2 RVA=0x113E8F0");
    }

    [Token(Token = "0x60127A3")]
    [Address(RVA = "0x113E010", Offset = "0x113CA10", VA = "0x18113E010", Slot = "9")]
    public override OperationResult<ContainerRemoveResult> RemoveWithoutRestrictions(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127A3 token=0x60127A3 RVA=0x113E010");
    }

    [Token(Token = "0x60127A4")]
    [Address(RVA = "0x113E930", Offset = "0x113D330", VA = "0x18113E930", Slot = "10")]
    public override ItemAddressDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127A4 token=0x60127A4 RVA=0x113E930");
    }

    [Token(Token = "0x60127A5")]
    [Address(RVA = "0x113E7F0", Offset = "0x113D1F0", VA = "0x18113E7F0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127A5 token=0x60127A5 RVA=0x113E7F0");
    }
}
