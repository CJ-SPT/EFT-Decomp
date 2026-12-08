// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x200304F")]
public abstract class ItemAddress
{
    [Token(Token = "0x400FDB1")]
    [FieldOffset(Offset = "0x10")]
    public readonly IContainer Container;

    [Token(Token = "0x17002F71")]
    public abstract string ContainerName
    {
        [Token(Token = "0x6012771")]
        get;
    }

    [Token(Token = "0x6012772")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    protected ItemAddress(IContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012772 token=0x6012772 RVA=0x700780");
    }

    [Token(Token = "0x6012773")]
    public abstract Option<int> GetMaxAddCount(Item item);

    [Token(Token = "0x6012774")]
    public abstract OperationResult<ContainerAddResult> Add(Item item, bool simulate);

    [Token(Token = "0x6012775")]
    public abstract OperationResult<ContainerAddResult> AddWithoutRestrictions(Item item);

    [Token(Token = "0x6012776")]
    public abstract OperationResult<ContainerRemoveResult> Remove(Item item, bool simulate);

    [Token(Token = "0x6012777")]
    public abstract OperationResult<ContainerRemoveResult> RemoveWithoutRestrictions(Item item);

    [Token(Token = "0x6012778")]
    public abstract ItemAddressDescriptor ToDescriptor();

    [Token(Token = "0x6012779")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "11")]
    public virtual bool IsSpecialSlotAddress()
    {
        // Reimplemented token=0x06012779 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x601277A")]
    [Address(RVA = "0x113D180", Offset = "0x113BB80", VA = "0x18113D180", Slot = "12")]
    public virtual Option CanAccept(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601277A token=0x601277A RVA=0x113D180");
    }

    [Token(Token = "0x601277B")]
    [Address(RVA = "0x113D190", Offset = "0x113BB90", VA = "0x18113D190", Slot = "13")]
    public virtual void RaiseAddEvent(Item item, CommandStatus status, IItemOwner controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601277B token=0x601277B RVA=0x113D190");
    }

    [Token(Token = "0x601277C")]
    [Address(RVA = "0x113D450", Offset = "0x113BE50", VA = "0x18113D450", Slot = "14")]
    public virtual void RaiseRemoveEvent(Item item, CommandStatus status, IItemOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601277C token=0x601277C RVA=0x113D450");
    }

    [Token(Token = "0x601277D")]
    [Address(RVA = "0x113D710", Offset = "0x113C110", VA = "0x18113D710", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601277D token=0x601277D RVA=0x113D710");
    }

    [Token(Token = "0x601277E")]
    [Address(RVA = "0x113D7B0", Offset = "0x113C1B0", VA = "0x18113D7B0", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601277E token=0x601277E RVA=0x113D7B0");
    }

    [Token(Token = "0x601277F")]
    [Address(RVA = "0x113D7E0", Offset = "0x113C1E0", VA = "0x18113D7E0", Slot = "15")]
    public virtual int GetHashSum()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601277F token=0x601277F RVA=0x113D7E0");
    }
}
