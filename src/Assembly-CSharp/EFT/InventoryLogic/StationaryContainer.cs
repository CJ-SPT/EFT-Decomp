// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F58")]
public class StationaryContainer : CompoundItem
{
    [Token(Token = "0x17002E0E")]
    public override bool IsContainer
    {
        [Token(Token = "0x60121C2")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "16")]
        get
        {
            // Reimplemented token=0x060121C2 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17002E0F")]
    public override bool CanBePickedUp
    {
        [Token(Token = "0x60121C3")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
        get
        {
            // Reimplemented token=0x060121C3 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002E10")]
    public override IEnumerable<EItemInfoButton> ItemInteractionButtons
    {
        [Token(Token = "0x60121C5")]
        [Address(RVA = "0x10F2030", Offset = "0x10F0A30", VA = "0x1810F2030", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121C5 token=0x60121C5 RVA=0x10F2030"); }
    }

    [Token(Token = "0x60121C4")]
    [Address(RVA = "0x10F1FC0", Offset = "0x10F09C0", VA = "0x1810F1FC0")]
    public StationaryContainer(string id, StationaryContainerTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121C4 token=0x60121C4 RVA=0x10F1FC0");
    }
}
