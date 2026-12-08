// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002ECF")]
public class LightLaser : FunctionalMod
{
    [Token(Token = "0x400F889")]
    [FieldOffset(Offset = "0x90")]
    [Component]
    public readonly LightComponent Light;

    [Token(Token = "0x17002D69")]
    public override bool HasLightComponent
    {
        [Token(Token = "0x6011FC9")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "42")]
        get
        {
            // Reimplemented token=0x06011FC9 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6011FCA")]
    [Address(RVA = "0x10E0580", Offset = "0x10DEF80", VA = "0x1810E0580")]
    public LightLaser(string id, LightLaserTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011FCA token=0x6011FCA RVA=0x10E0580");
    }
}
