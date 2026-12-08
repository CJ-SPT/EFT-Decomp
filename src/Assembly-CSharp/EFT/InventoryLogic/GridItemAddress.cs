// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2003054")]
public abstract class GridItemAddress : ItemAddress
{
    [Token(Token = "0x400FDB7")]
    [FieldOffset(Offset = "0x18")]
    public readonly LocationInGrid LocationInGrid;

    [Token(Token = "0x400FDB8")]
    [FieldOffset(Offset = "0x20")]
    private readonly int _hashCode;

    [Token(Token = "0x400FDB9")]
    [FieldOffset(Offset = "0x24")]
    private readonly int _hashSum;

    [Token(Token = "0x400FDBA")]
    [FieldOffset(Offset = "0x28")]
    public readonly Grid Grid;

    [Token(Token = "0x17002F76")]
    public override string ContainerName
    {
        [Token(Token = "0x60127A6")]
        [Address(RVA = "0x113E9F0", Offset = "0x113D3F0", VA = "0x18113E9F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127A6 token=0x60127A6 RVA=0x113E9F0"); }
    }

    [Token(Token = "0x60127A7")]
    [Address(RVA = "0x113EA10", Offset = "0x113D410", VA = "0x18113EA10")]
    protected GridItemAddress(Grid grid, LocationInGrid locationInGrid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127A7 token=0x60127A7 RVA=0x113EA10");
    }

    [Token(Token = "0x60127A8")]
    [Address(RVA = "0x113EB90", Offset = "0x113D590", VA = "0x18113EB90", Slot = "5")]
    public override Option<int> GetMaxAddCount(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127A8 token=0x60127A8 RVA=0x113EB90");
    }

    [Token(Token = "0x60127A9")]
    [Address(RVA = "0x113EC60", Offset = "0x113D660", VA = "0x18113EC60", Slot = "6")]
    public override OperationResult<ContainerAddResult> Add(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127A9 token=0x60127A9 RVA=0x113EC60");
    }

    [Token(Token = "0x60127AA")]
    [Address(RVA = "0x113ED30", Offset = "0x113D730", VA = "0x18113ED30", Slot = "7")]
    public override OperationResult<ContainerAddResult> AddWithoutRestrictions(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127AA token=0x60127AA RVA=0x113ED30");
    }

    [Token(Token = "0x60127AB")]
    [Address(RVA = "0x113EDE0", Offset = "0x113D7E0", VA = "0x18113EDE0", Slot = "8")]
    public override OperationResult<ContainerRemoveResult> Remove(Item item, bool simulate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127AB token=0x60127AB RVA=0x113EDE0");
    }

    [Token(Token = "0x60127AC")]
    [Address(RVA = "0x113EE30", Offset = "0x113D830", VA = "0x18113EE30", Slot = "9")]
    public override OperationResult<ContainerRemoveResult> RemoveWithoutRestrictions(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127AC token=0x60127AC RVA=0x113EE30");
    }

    [Token(Token = "0x60127AD")]
    [Address(RVA = "0x113EE80", Offset = "0x113D880", VA = "0x18113EE80", Slot = "10")]
    public override ItemAddressDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127AD token=0x60127AD RVA=0x113EE80");
    }

    [Token(Token = "0x60127AE")]
    [Address(RVA = "0x113EFB0", Offset = "0x113D9B0", VA = "0x18113EFB0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127AE token=0x60127AE RVA=0x113EFB0");
    }

    [Token(Token = "0x60127AF")]
    [Address(RVA = "0x113F050", Offset = "0x113DA50", VA = "0x18113F050", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060127AF token=0x60127AF RVA=0x113F050");
    }

    [Token(Token = "0x60127B0")]
    [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "2")]
    public override int GetHashCode()
    {
        // Reimplemented token=0x060127B0 nativeRVA=0x8093C0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._hashCode;
    }

    [Token(Token = "0x60127B1")]
    [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0", Slot = "15")]
    public override int GetHashSum()
    {
        // Reimplemented token=0x060127B1 nativeRVA=0x70EAE0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._hashSum;
    }
}
