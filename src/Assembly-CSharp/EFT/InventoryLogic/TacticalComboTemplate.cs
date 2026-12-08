// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F5F")]
public class TacticalComboTemplate : FunctionalModTemplate, ILightComponentTemplate
{
    [Token(Token = "0x400F97D")]
    [FieldOffset(Offset = "0x1A0")]
    public int ModesCount;

    [Token(Token = "0x17002E16")]
    private int EFT_002EInventoryLogic_002EILightComponentTemplate_002EModesCount
    {
        [Token(Token = "0x60121D1")]
        [Address(RVA = "0xEE6280", Offset = "0xEE4C80", VA = "0x180EE6280", Slot = "12")]
        get
        {
            // Reimplemented token=0x060121D1 nativeRVA=0xEE6280.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ModesCount;
        }
    }

    [Token(Token = "0x60121D2")]
    [Address(RVA = "0x1099E60", Offset = "0x1098860", VA = "0x181099E60")]
    public TacticalComboTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121D2 token=0x60121D2 RVA=0x1099E60");
    }
}
