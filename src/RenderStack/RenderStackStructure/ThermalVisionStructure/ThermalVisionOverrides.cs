// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x2000134")]
public sealed class ThermalVisionOverrides
{
    [Token(Token = "0x40009A8")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly StuckFpsParameters StuckFps__BackingField;

    [Token(Token = "0x40009A9")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly MotionBlurParameters MotionBlur__BackingField;

    [Token(Token = "0x40009AA")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly GlitchParameters Glitch__BackingField;

    [Token(Token = "0x40009AB")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly UnsharpParameters Unsharp__BackingField;

    [Token(Token = "0x40009AC")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly PixelationParameters Pixelation__BackingField;

    [Token(Token = "0x40009AD")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly IReadOnlyList<RampPaletteEntry> RampPaletteEntries__BackingField;

    [Token(Token = "0x1700039D")]
    public StuckFpsParameters StuckFps
    {
        [Token(Token = "0x600088D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600088D nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.StuckFps__BackingField;
        }
    }

    [Token(Token = "0x1700039E")]
    public MotionBlurParameters MotionBlur
    {
        [Token(Token = "0x600088E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600088E nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MotionBlur__BackingField;
        }
    }

    [Token(Token = "0x1700039F")]
    public GlitchParameters Glitch
    {
        [Token(Token = "0x600088F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600088F nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Glitch__BackingField;
        }
    }

    [Token(Token = "0x170003A0")]
    public UnsharpParameters Unsharp
    {
        [Token(Token = "0x6000890")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000890 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Unsharp__BackingField;
        }
    }

    [Token(Token = "0x170003A1")]
    public PixelationParameters Pixelation
    {
        [Token(Token = "0x6000891")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000891 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Pixelation__BackingField;
        }
    }

    [Token(Token = "0x170003A2")]
    public IReadOnlyList<RampPaletteEntry> RampPaletteEntries
    {
        [Token(Token = "0x6000892")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000892 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.RampPaletteEntries__BackingField;
        }
    }

    [Token(Token = "0x6000893")]
    [Address(RVA = "0x3E58450", Offset = "0x3E56E50", VA = "0x183E58450")]
    public ThermalVisionOverrides(
        StuckFpsParameters stuckFps,
        MotionBlurParameters motionBlur,
        GlitchParameters glitch,
        UnsharpParameters unsharp,
        PixelationParameters pixelation,
        IReadOnlyList<RampPaletteEntry> rampPaletteEntries
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000893 token=0x6000893 RVA=0x3E58450");
    }
}
