// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x2000133")]
public sealed class ThermalVisionStateParameters
{
    [Token(Token = "0x400099D")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private SelectablePalette CurrentRampPalette__BackingField;

    [Token(Token = "0x400099E")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private float DepthFade__BackingField;

    [Token(Token = "0x400099F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private ValuesCoefs ValuesCoefs__BackingField;

    [Token(Token = "0x40009A0")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsNoisy__BackingField;

    [Token(Token = "0x40009A1")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float NoiseIntensity__BackingField;

    [Token(Token = "0x40009A2")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsFpsStuck__BackingField;

    [Token(Token = "0x40009A3")]
    [FieldOffset(Offset = "0x29")]
    [CompilerGenerated]
    private bool IsGlitch__BackingField;

    [Token(Token = "0x40009A4")]
    [FieldOffset(Offset = "0x2A")]
    [CompilerGenerated]
    private bool IsMotionBlurred__BackingField;

    [Token(Token = "0x40009A5")]
    [FieldOffset(Offset = "0x2B")]
    [CompilerGenerated]
    private bool IsPixelated__BackingField;

    [Token(Token = "0x40009A6")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float BlockCount__BackingField;

    [Token(Token = "0x40009A7")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private ThermalVisionOverrides Overrides__BackingField;

    [Token(Token = "0x17000392")]
    public SelectablePalette CurrentRampPalette
    {
        [Token(Token = "0x6000876")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000876 nativeRVA=0x804E20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CurrentRampPalette__BackingField;
        }
        [Token(Token = "0x6000877")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000877 nativeRVA=0x6C2010.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.CurrentRampPalette__BackingField = value;
        }
    }

    [Token(Token = "0x17000393")]
    public float DepthFade
    {
        [Token(Token = "0x6000878")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000878 nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.DepthFade__BackingField;
        }
        [Token(Token = "0x6000879")]
        [Address(RVA = "0xA52A50", Offset = "0xA51450", VA = "0x180A52A50")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000879 nativeRVA=0xA52A50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.DepthFade__BackingField = value;
        }
    }

    [Token(Token = "0x17000394")]
    public ValuesCoefs ValuesCoefs
    {
        [Token(Token = "0x600087A")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600087A nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.ValuesCoefs__BackingField;
        }
        [Token(Token = "0x600087B")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600087B token=0x600087B RVA=0x759C30"); }
    }

    [Token(Token = "0x17000395")]
    public bool IsNoisy
    {
        [Token(Token = "0x600087C")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600087C nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsNoisy__BackingField;
        }
        [Token(Token = "0x600087D")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600087D nativeRVA=0x6C3760.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsNoisy__BackingField = value;
        }
    }

    [Token(Token = "0x17000396")]
    public float NoiseIntensity
    {
        [Token(Token = "0x600087E")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600087E nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.NoiseIntensity__BackingField;
        }
        [Token(Token = "0x600087F")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600087F nativeRVA=0x8CD380.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.NoiseIntensity__BackingField = value;
        }
    }

    [Token(Token = "0x17000397")]
    public bool IsFpsStuck
    {
        [Token(Token = "0x6000880")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000880 nativeRVA=0x90B210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsFpsStuck__BackingField;
        }
        [Token(Token = "0x6000881")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000881 nativeRVA=0x90B200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsFpsStuck__BackingField = value;
        }
    }

    [Token(Token = "0x17000398")]
    public bool IsGlitch
    {
        [Token(Token = "0x6000882")]
        [Address(RVA = "0xD45950", Offset = "0xD44350", VA = "0x180D45950")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000882 nativeRVA=0xD45950.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsGlitch__BackingField;
        }
        [Token(Token = "0x6000883")]
        [Address(RVA = "0xD45960", Offset = "0xD44360", VA = "0x180D45960")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000883 nativeRVA=0xD45960.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsGlitch__BackingField = value;
        }
    }

    [Token(Token = "0x17000399")]
    public bool IsMotionBlurred
    {
        [Token(Token = "0x6000884")]
        [Address(RVA = "0x4480A00", Offset = "0x447F400", VA = "0x184480A00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000884 nativeRVA=0x4480A00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsMotionBlurred__BackingField;
        }
        [Token(Token = "0x6000885")]
        [Address(RVA = "0x4480A10", Offset = "0x447F410", VA = "0x184480A10")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000885 nativeRVA=0x4480A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsMotionBlurred__BackingField = value;
        }
    }

    [Token(Token = "0x1700039A")]
    public bool IsPixelated
    {
        [Token(Token = "0x6000886")]
        [Address(RVA = "0x4AE21C0", Offset = "0x4AE0BC0", VA = "0x184AE21C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000886 nativeRVA=0x4AE21C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsPixelated__BackingField;
        }
        [Token(Token = "0x6000887")]
        [Address(RVA = "0x4AE22F0", Offset = "0x4AE0CF0", VA = "0x184AE22F0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000887 nativeRVA=0x4AE22F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsPixelated__BackingField = value;
        }
    }

    [Token(Token = "0x1700039B")]
    public float BlockCount
    {
        [Token(Token = "0x6000888")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000888 nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BlockCount__BackingField;
        }
        [Token(Token = "0x6000889")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000889 nativeRVA=0x8E9210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.BlockCount__BackingField = value;
        }
    }

    [Token(Token = "0x1700039C")]
    public ThermalVisionOverrides Overrides
    {
        [Token(Token = "0x600088A")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600088A nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Overrides__BackingField;
        }
        [Token(Token = "0x600088B")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600088B token=0x600088B RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x600088C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ThermalVisionStateParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600088C token=0x600088C RVA=0x6C2000");
    }
}
