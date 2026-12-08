// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.RocketLauncher.Explosion;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002F3A")]
public class PhysicalSettings : IPhysicalSettings
{
    [Token(Token = "0x400F94F")]
    [FieldOffset(Offset = "0x10")]
    public float ExplosionRadius;

    [Token(Token = "0x400F950")]
    [FieldOffset(Offset = "0x14")]
    public float PropagationSpeed;

    [Token(Token = "0x400F951")]
    [FieldOffset(Offset = "0x18")]
    public float ArmingTime;

    [Token(Token = "0x400F952")]
    [FieldOffset(Offset = "0x20")]
    public WeightMultipliers WeightMultipliers;

    [Token(Token = "0x17002DEE")]
    private float EFT_002ERocketLauncher_002EExplosion_002EIPhysicalSettings_002EExplosionRadius
    {
        [Token(Token = "0x601215D")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
        get
        {
            // Reimplemented token=0x0601215D nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExplosionRadius;
        }
    }

    [Token(Token = "0x17002DEF")]
    private float EFT_002ERocketLauncher_002EExplosion_002EIPhysicalSettings_002EPropagationSpeed
    {
        [Token(Token = "0x601215E")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
        get
        {
            // Reimplemented token=0x0601215E nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PropagationSpeed;
        }
    }

    [Token(Token = "0x17002DF0")]
    private float EFT_002ERocketLauncher_002EExplosion_002EIPhysicalSettings_002EArmingTime
    {
        [Token(Token = "0x601215F")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
        get
        {
            // Reimplemented token=0x0601215F nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ArmingTime;
        }
    }

    [Token(Token = "0x17002DF1")]
    private WeightMultipliers EFT_002ERocketLauncher_002EExplosion_002EIPhysicalSettings_002EWeightMultipliers
    {
        [Token(Token = "0x6012160")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "7")]
        get
        {
            // Reimplemented token=0x06012160 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeightMultipliers;
        }
    }

    [Token(Token = "0x6012161")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PhysicalSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012161 token=0x6012161 RVA=0x6C2000");
    }
}
