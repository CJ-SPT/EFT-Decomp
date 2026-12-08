// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.RocketLauncher.Explosion;

[Token(Token = "0x2004160")]
public class PhysicalSettings : IPhysicalSettings
{
    [Token(Token = "0x401542F")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float ExplosionRadius__BackingField;

    [Token(Token = "0x4015430")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float PropagationSpeed__BackingField;

    [Token(Token = "0x4015431")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float ArmingTime__BackingField;

    [Token(Token = "0x4015432")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private WeightMultipliers WeightMultipliers__BackingField;

    [Token(Token = "0x17003E1A")]
    public float ExplosionRadius
    {
        [Token(Token = "0x6018EA4")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018EA4 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ExplosionRadius__BackingField;
        }
        [Token(Token = "0x6018EA5")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018EA5 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ExplosionRadius__BackingField = value;
        }
    }

    [Token(Token = "0x17003E1B")]
    public float PropagationSpeed
    {
        [Token(Token = "0x6018EA6")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018EA6 nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PropagationSpeed__BackingField;
        }
        [Token(Token = "0x6018EA7")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018EA7 nativeRVA=0xA52A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PropagationSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17003E1C")]
    public float ArmingTime
    {
        [Token(Token = "0x6018EA8")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018EA8 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ArmingTime__BackingField;
        }
        [Token(Token = "0x6018EA9")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06018EA9 nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ArmingTime__BackingField = value;
        }
    }

    [Token(Token = "0x17003E1D")]
    public WeightMultipliers WeightMultipliers
    {
        [Token(Token = "0x6018EAA")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06018EAA nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeightMultipliers__BackingField;
        }
        [Token(Token = "0x6018EAB")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EAB token=0x6018EAB RVA=0x710A20"); }
    }

    [Token(Token = "0x6018EAC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PhysicalSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018EAC token=0x6018EAC RVA=0x6C2000");
    }
}
