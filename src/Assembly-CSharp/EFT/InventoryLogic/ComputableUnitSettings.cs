// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.RocketLauncher.Explosion;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F39")]
public class ComputableUnitSettings : IComputableUnitSettings
{
    [Token(Token = "0x400F94C")]
    [FieldOffset(Offset = "0x10")]
    public float Size;

    [Token(Token = "0x400F94D")]
    [FieldOffset(Offset = "0x14")]
    public ComputableUnitType Type;

    [Token(Token = "0x400F94E")]
    [FieldOffset(Offset = "0x18")]
    public Vector2 UnitDamage;

    [Token(Token = "0x17002DEB")]
    private Vector2 EFT_002ERocketLauncher_002EExplosion_002EIComputableUnitSettings_002EUnitDamage
    {
        [Token(Token = "0x6012159")]
        [Address(RVA = "0x10EF090", Offset = "0x10EDA90", VA = "0x1810EF090", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012159 token=0x6012159 RVA=0x10EF090"); }
    }

    [Token(Token = "0x17002DEC")]
    private float EFT_002ERocketLauncher_002EExplosion_002EIComputableUnitSettings_002ESize
    {
        [Token(Token = "0x601215A")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
        get
        {
            // Reimplemented token=0x0601215A nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Size;
        }
    }

    [Token(Token = "0x17002DED")]
    private ComputableUnitType EFT_002ERocketLauncher_002EExplosion_002EIComputableUnitSettings_002EType
    {
        [Token(Token = "0x601215B")]
        [Address(RVA = "0x871A20", Offset = "0x870420", VA = "0x180871A20", Slot = "5")]
        get
        {
            // Reimplemented token=0x0601215B nativeRVA=0x871A20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Type;
        }
    }

    [Token(Token = "0x601215C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ComputableUnitSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601215C token=0x601215C RVA=0x6C2000");
    }
}
