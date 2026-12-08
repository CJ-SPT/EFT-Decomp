// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E87")]
public class Flashlight : FunctionalMod
{
    [Token(Token = "0x400F781")]
    [FieldOffset(Offset = "0x90")]
    [Component]
    public readonly LightComponent Light;

    [Token(Token = "0x17002CCD")]
    public override bool HasLightComponent
    {
        [Token(Token = "0x6011DAF")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "42")]
        get
        {
            // Reimplemented token=0x06011DAF nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6011DB0")]
    [Address(RVA = "0x10C0CA0", Offset = "0x10BF6A0", VA = "0x1810C0CA0")]
    public Flashlight(string id, FlashlightTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011DB0 token=0x6011DB0 RVA=0x10C0CA0");
    }
}
