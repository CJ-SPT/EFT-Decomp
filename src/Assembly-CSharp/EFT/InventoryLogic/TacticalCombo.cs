// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F60")]
public class TacticalCombo : FunctionalMod
{
    [Token(Token = "0x400F97E")]
    [FieldOffset(Offset = "0x90")]
    [Component]
    public readonly LightComponent Light;

    [Token(Token = "0x17002E17")]
    public override bool HasLightComponent
    {
        [Token(Token = "0x60121D3")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "42")]
        get
        {
            // Reimplemented token=0x060121D3 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x60121D4")]
    [Address(RVA = "0x10F2340", Offset = "0x10F0D40", VA = "0x1810F2340")]
    public TacticalCombo(string id, TacticalComboTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121D4 token=0x60121D4 RVA=0x10F2340");
    }
}
