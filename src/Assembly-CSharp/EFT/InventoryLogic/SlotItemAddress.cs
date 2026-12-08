// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003052")]
public abstract class SlotItemAddress : ItemAddress
{
    [Token(Token = "0x400FDB5")]
    [FieldOffset(Offset = "0x18")]
    public readonly Slot Slot;

    [Token(Token = "0x17002F74")]
    public override string ContainerName
    {
        [Token(Token = "0x6012791")]
        [Address(RVA = "0x113E330", Offset = "0x113CD30", VA = "0x18113E330", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012791 token=0x6012791 RVA=0x113E330"); }
    }

    [Token(Token = "0x6012792")]
    [Address(RVA = "0xC70F40", Offset = "0xC6F940", VA = "0x180C70F40")]
    protected SlotItemAddress(Slot slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012792 token=0x6012792 RVA=0xC70F40");
    }

    [Token(Token = "0x6012793")]
    [Address(RVA = "0x113E390", Offset = "0x113CD90", VA = "0x18113E390", Slot = "5")]
    public override Option<int> GetMaxAddCount(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012793 token=0x6012793 RVA=0x113E390");
    }

    [Token(Token = "0x6012794")]
    [Address(RVA = "0x113E450", Offset = "0x113CE50", VA = "0x18113E450", Slot = "11")]
    public override bool IsSpecialSlotAddress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012794 token=0x6012794 RVA=0x113E450");
    }

    [Token(Token = "0x6012795")]
    [Address(RVA = "0x113E4F0", Offset = "0x113CEF0", VA = "0x18113E4F0", Slot = "13")]
    public override void RaiseAddEvent(Item item, CommandStatus status, IItemOwner itemOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012795 token=0x6012795 RVA=0x113E4F0");
    }

    [Token(Token = "0x6012796")]
    [Address(RVA = "0x113E570", Offset = "0x113CF70", VA = "0x18113E570", Slot = "14")]
    public override void RaiseRemoveEvent(Item item, CommandStatus status, IItemOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012796 token=0x6012796 RVA=0x113E570");
    }

    [Token(Token = "0x6012797")]
    [Address(RVA = "0x113E5F0", Offset = "0x113CFF0", VA = "0x18113E5F0", Slot = "6")]
    public override OperationResult<ContainerAddResult> Add(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012797 token=0x6012797 RVA=0x113E5F0");
    }

    [Token(Token = "0x6012798")]
    [Address(RVA = "0x113E640", Offset = "0x113D040", VA = "0x18113E640", Slot = "7")]
    public override OperationResult<ContainerAddResult> AddWithoutRestrictions(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012798 token=0x6012798 RVA=0x113E640");
    }

    [Token(Token = "0x6012799")]
    [Address(RVA = "0x113E690", Offset = "0x113D090", VA = "0x18113E690", Slot = "8")]
    public override OperationResult<ContainerRemoveResult> Remove(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012799 token=0x6012799 RVA=0x113E690");
    }

    [Token(Token = "0x601279A")]
    [Address(RVA = "0x113E6E0", Offset = "0x113D0E0", VA = "0x18113E6E0", Slot = "9")]
    public override OperationResult<ContainerRemoveResult> RemoveWithoutRestrictions(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601279A token=0x601279A RVA=0x113E6E0");
    }

    [Token(Token = "0x601279B")]
    [Address(RVA = "0x113E730", Offset = "0x113D130", VA = "0x18113E730", Slot = "10")]
    public override ItemAddressDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601279B token=0x601279B RVA=0x113E730");
    }

    [Token(Token = "0x601279C")]
    [Address(RVA = "0x113E7F0", Offset = "0x113D1F0", VA = "0x18113E7F0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601279C token=0x601279C RVA=0x113E7F0");
    }
}
