// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x2000132")]
public class ThermalVisionState
{
    [Token(Token = "0x4000992")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly SelectablePalette CurrentRampPalette__BackingField;

    [Token(Token = "0x4000993")]
    [FieldOffset(Offset = "0x14")]
    [CompilerGenerated]
    private readonly float DepthFade__BackingField;

    [Token(Token = "0x4000994")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly ValuesCoefs ValuesCoefs__BackingField;

    [Token(Token = "0x4000995")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly bool IsNoisy__BackingField;

    [Token(Token = "0x4000996")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private readonly float NoiseIntensity__BackingField;

    [Token(Token = "0x4000997")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly bool IsFpsStuck__BackingField;

    [Token(Token = "0x4000998")]
    [FieldOffset(Offset = "0x29")]
    [CompilerGenerated]
    private readonly bool IsGlitch__BackingField;

    [Token(Token = "0x4000999")]
    [FieldOffset(Offset = "0x2A")]
    [CompilerGenerated]
    private readonly bool IsMotionBlurred__BackingField;

    [Token(Token = "0x400099A")]
    [FieldOffset(Offset = "0x2B")]
    [CompilerGenerated]
    private readonly bool IsPixelated__BackingField;

    [Token(Token = "0x400099B")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private readonly float BlockCount__BackingField;

    [Token(Token = "0x400099C")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly ThermalVisionOverrides Overrides__BackingField;

    [Token(Token = "0x17000387")]
    public SelectablePalette CurrentRampPalette
    {
        [Token(Token = "0x600086A")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600086A nativeRVA=0x804E20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.CurrentRampPalette__BackingField;
        }
    }

    [Token(Token = "0x17000388")]
    public float DepthFade
    {
        [Token(Token = "0x600086B")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600086B nativeRVA=0xA52A40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.DepthFade__BackingField;
        }
    }

    [Token(Token = "0x17000389")]
    public ValuesCoefs ValuesCoefs
    {
        [Token(Token = "0x600086C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600086C nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.ValuesCoefs__BackingField;
        }
    }

    [Token(Token = "0x1700038A")]
    public bool IsNoisy
    {
        [Token(Token = "0x600086D")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600086D nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsNoisy__BackingField;
        }
    }

    [Token(Token = "0x1700038B")]
    public float NoiseIntensity
    {
        [Token(Token = "0x600086E")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600086E nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.NoiseIntensity__BackingField;
        }
    }

    [Token(Token = "0x1700038C")]
    public bool IsFpsStuck
    {
        [Token(Token = "0x600086F")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600086F nativeRVA=0x90B210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsFpsStuck__BackingField;
        }
    }

    [Token(Token = "0x1700038D")]
    public bool IsGlitch
    {
        [Token(Token = "0x6000870")]
        [Address(RVA = "0xD45950", Offset = "0xD44350", VA = "0x180D45950")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000870 nativeRVA=0xD45950.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsGlitch__BackingField;
        }
    }

    [Token(Token = "0x1700038E")]
    public bool IsMotionBlurred
    {
        [Token(Token = "0x6000871")]
        [Address(RVA = "0x4480A00", Offset = "0x447F400", VA = "0x184480A00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000871 nativeRVA=0x4480A00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsMotionBlurred__BackingField;
        }
    }

    [Token(Token = "0x1700038F")]
    public bool IsPixelated
    {
        [Token(Token = "0x6000872")]
        [Address(RVA = "0x4AE21C0", Offset = "0x4AE0BC0", VA = "0x184AE21C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000872 nativeRVA=0x4AE21C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsPixelated__BackingField;
        }
    }

    [Token(Token = "0x17000390")]
    public float BlockCount
    {
        [Token(Token = "0x6000873")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000873 nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BlockCount__BackingField;
        }
    }

    [Token(Token = "0x17000391")]
    public ThermalVisionOverrides Overrides
    {
        [Token(Token = "0x6000874")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000874 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Overrides__BackingField;
        }
    }

    [Token(Token = "0x6000875")]
    [Address(RVA = "0x4AE21D0", Offset = "0x4AE0BD0", VA = "0x184AE21D0")]
    public ThermalVisionState(ThermalVisionStateParameters parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000875 token=0x6000875 RVA=0x4AE21D0");
    }
}
