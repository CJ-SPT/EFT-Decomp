// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.ThermalVisionStructure.Controllers;
using UnityEngine;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x2000131")]
internal sealed class ThermalVisionRuntimeSettings
{
    [Token(Token = "0x400098C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly StuckFpsParameters StuckFps__BackingField;

    [Token(Token = "0x400098D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly MotionBlurParameters MotionBlur__BackingField;

    [Token(Token = "0x400098E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly GlitchParameters Glitch__BackingField;

    [Token(Token = "0x400098F")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly UnsharpParameters Unsharp__BackingField;

    [Token(Token = "0x4000990")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly PixelationParameters Pixelation__BackingField;

    [Token(Token = "0x4000991")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly Texture RampTexture__BackingField;

    [Token(Token = "0x17000381")]
    public StuckFpsParameters StuckFps
    {
        [Token(Token = "0x600085D")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600085D nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.StuckFps__BackingField;
        }
    }

    [Token(Token = "0x17000382")]
    public MotionBlurParameters MotionBlur
    {
        [Token(Token = "0x600085E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600085E nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MotionBlur__BackingField;
        }
    }

    [Token(Token = "0x17000383")]
    public GlitchParameters Glitch
    {
        [Token(Token = "0x600085F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600085F nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Glitch__BackingField;
        }
    }

    [Token(Token = "0x17000384")]
    public UnsharpParameters Unsharp
    {
        [Token(Token = "0x6000860")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000860 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Unsharp__BackingField;
        }
    }

    [Token(Token = "0x17000385")]
    public PixelationParameters Pixelation
    {
        [Token(Token = "0x6000861")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000861 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Pixelation__BackingField;
        }
    }

    [Token(Token = "0x17000386")]
    public Texture RampTexture
    {
        [Token(Token = "0x6000862")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000862 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.RampTexture__BackingField;
        }
    }

    [Token(Token = "0x6000863")]
    [Address(RVA = "0x3E58450", Offset = "0x3E56E50", VA = "0x183E58450")]
    private ThermalVisionRuntimeSettings(
        StuckFpsParameters stuckFps,
        MotionBlurParameters motionBlur,
        GlitchParameters glitch,
        UnsharpParameters unsharp,
        PixelationParameters pixelation,
        Texture rampTexture
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000863 token=0x6000863 RVA=0x3E58450");
    }

    [Token(Token = "0x6000864")]
    [Address(RVA = "0x4AE1520", Offset = "0x4ADFF20", VA = "0x184AE1520")]
    public static ThermalVisionRuntimeSettings Resolve(ThermalVisionState state, ThermalVisionProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000864 token=0x6000864 RVA=0x4AE1520");
    }

    [Token(Token = "0x6000865")]
    [Address(RVA = "0x4AE1A90", Offset = "0x4AE0490", VA = "0x184AE1A90")]
    private static PixelationParameters ResolvePixelation(ThermalVisionState state, PixelationUtilities defaults)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000865 token=0x6000865 RVA=0x4AE1A90");
    }

    [Token(Token = "0x6000866")]
    [Address(RVA = "0x4AE1B90", Offset = "0x4AE0590", VA = "0x184AE1B90")]
    private static StuckFpsParameters ResolveStuckFps(ThermalVisionState state, StuckFPSUtilities defaults)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000866 token=0x6000866 RVA=0x4AE1B90");
    }

    [Token(Token = "0x6000867")]
    [Address(RVA = "0x4AE1C40", Offset = "0x4AE0640", VA = "0x184AE1C40")]
    private static MotionBlurParameters ResolveMotionBlur(ThermalVisionState state, MotionBlurUtilities defaults)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000867 token=0x6000867 RVA=0x4AE1C40");
    }

    [Token(Token = "0x6000868")]
    [Address(RVA = "0x4AE1D40", Offset = "0x4AE0740", VA = "0x184AE1D40")]
    private static GlitchParameters ResolveGlitch(ThermalVisionState state, GlitchUtilities defaults)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000868 token=0x6000868 RVA=0x4AE1D40");
    }

    [Token(Token = "0x6000869")]
    [Address(RVA = "0x4AE1F30", Offset = "0x4AE0930", VA = "0x184AE1F30")]
    private static Texture ResolveRampTexture(ThermalVisionState state, ThermalVisionUtilities defaults)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000869 token=0x6000869 RVA=0x4AE1F30");
    }
}
