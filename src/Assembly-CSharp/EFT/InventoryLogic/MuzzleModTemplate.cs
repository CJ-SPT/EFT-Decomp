// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F96")]
public class MuzzleModTemplate : FunctionalModTemplate, IMuzzleComponentTemplate
{
    [Token(Token = "0x400FA86")]
    [FieldOffset(Offset = "0x1A0")]
    public EMuzzleType muzzleModType;

    [Token(Token = "0x400FA87")]
    [FieldOffset(Offset = "0x1A4")]
    public float DurabilityBurnModificator;

    [Token(Token = "0x400FA88")]
    [FieldOffset(Offset = "0x1A8")]
    public float HeatFactor;

    [Token(Token = "0x400FA89")]
    [FieldOffset(Offset = "0x1AC")]
    public float CoolFactor;

    [Token(Token = "0x17002EAD")]
    private EMuzzleType EFT_002EInventoryLogic_002EIMuzzleComponentTemplate_002EMuzzleModType
    {
        [Token(Token = "0x601231C")]
        [Address(RVA = "0xEE6280", Offset = "0xEE4C80", VA = "0x180EE6280", Slot = "12")]
        get
        {
            // Reimplemented token=0x0601231C nativeRVA=0xEE6280.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.muzzleModType;
        }
    }

    [Token(Token = "0x601231D")]
    [Address(RVA = "0x109CBC0", Offset = "0x109B5C0", VA = "0x18109CBC0")]
    public MuzzleModTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601231D token=0x601231D RVA=0x109CBC0");
    }
}
