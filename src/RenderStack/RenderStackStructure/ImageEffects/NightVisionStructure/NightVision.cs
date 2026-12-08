// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.NightVisionStructure;

[Token(Token = "0x2000065")]
public class NightVision : IImageEffect
{
    [Token(Token = "0x400030D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ColorId;

    [Token(Token = "0x400030E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int IntensityId;

    [Token(Token = "0x400030F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int NoiseId;

    [Token(Token = "0x4000310")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int NoiseScaleId;

    [Token(Token = "0x4000311")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int NoiseIntensityId;

    [Token(Token = "0x4000312")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int NightVisionOnId;

    [Token(Token = "0x4000313")]
    [FieldOffset(Offset = "0x18")]
    private static bool _defaultNightVisionEnabled;

    [Token(Token = "0x4000314")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private static Action m_DefaultStateChanged;

    [Token(Token = "0x4000315")]
    private const string NightVisionNoiseKeyword = "NIGHT_VISION_NOISE";

    [Token(Token = "0x4000316")]
    [FieldOffset(Offset = "0x10")]
    private readonly NightVisionProfile _profile;

    [Token(Token = "0x4000317")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x4000318")]
    [FieldOffset(Offset = "0x20")]
    private readonly Camera _camera;

    [Token(Token = "0x4000319")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _setupCommandBuffer;

    [Token(Token = "0x400031A")]
    [FieldOffset(Offset = "0x30")]
    private readonly CommandBuffer _cleanupCommandBuffer;

    [Token(Token = "0x400031B")]
    [FieldOffset(Offset = "0x38")]
    private Vector2Int _outputSize;

    [Token(Token = "0x400031C")]
    [FieldOffset(Offset = "0x40")]
    private bool _isEnabled;

    [Token(Token = "0x400031D")]
    [FieldOffset(Offset = "0x41")]
    [CompilerGenerated]
    private bool UseNoise__BackingField;

    [Token(Token = "0x400031E")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private float NoiseScale__BackingField;

    [Token(Token = "0x400031F")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private float Intensity__BackingField;

    [Token(Token = "0x4000320")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private float NoiseIntensity__BackingField;

    [Token(Token = "0x4000321")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Color CurrentColor__BackingField;

    [Token(Token = "0x17000116")]
    public bool UseNoise
    {
        [Token(Token = "0x600028A")]
        [Address(RVA = "0x8AB140", Offset = "0x8A9B40", VA = "0x1808AB140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600028A nativeRVA=0x8AB140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.UseNoise__BackingField;
        }
        [Token(Token = "0x600028B")]
        [Address(RVA = "0x8AB150", Offset = "0x8A9B50", VA = "0x1808AB150")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600028B nativeRVA=0x8AB150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.UseNoise__BackingField = value;
        }
    }

    [Token(Token = "0x17000117")]
    public float NoiseScale
    {
        [Token(Token = "0x600028C")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600028C nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.NoiseScale__BackingField;
        }
        [Token(Token = "0x600028D")]
        [Address(RVA = "0xE16DB0", Offset = "0xE157B0", VA = "0x180E16DB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600028D nativeRVA=0xE16DB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.NoiseScale__BackingField = value;
        }
    }

    [Token(Token = "0x17000118")]
    public float Intensity
    {
        [Token(Token = "0x600028E")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600028E nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Intensity__BackingField;
        }
        [Token(Token = "0x600028F")]
        [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600028F nativeRVA=0xE16DC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Intensity__BackingField = value;
        }
    }

    [Token(Token = "0x17000119")]
    public float NoiseIntensity
    {
        [Token(Token = "0x6000290")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000290 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.NoiseIntensity__BackingField;
        }
        [Token(Token = "0x6000291")]
        [Address(RVA = "0xE486E0", Offset = "0xE470E0", VA = "0x180E486E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000291 nativeRVA=0xE486E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.NoiseIntensity__BackingField = value;
        }
    }

    [Token(Token = "0x1700011A")]
    public Color CurrentColor
    {
        [Token(Token = "0x6000292")]
        [Address(RVA = "0x116A4C0", Offset = "0x1168EC0", VA = "0x18116A4C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000292 token=0x6000292 RVA=0x116A4C0"); }
        [Token(Token = "0x6000293")]
        [Address(RVA = "0x4935EE0", Offset = "0x49348E0", VA = "0x184935EE0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000293 token=0x6000293 RVA=0x4935EE0"); }
    }

    [Token(Token = "0x1700011B")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000294")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000294 nativeRVA=0x756830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isEnabled;
        }
        [Token(Token = "0x6000295")]
        [Address(RVA = "0x4A15750", Offset = "0x4A14150", VA = "0x184A15750", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000295 token=0x6000295 RVA=0x4A15750"); }
    }

    [Token(Token = "0x14000003")]
    private static event Action DefaultStateChanged
    {
        [Token(Token = "0x6000288")]
        [Address(RVA = "0x4A154B0", Offset = "0x4A13EB0", VA = "0x184A154B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000288 token=0x6000288 RVA=0x4A154B0"); }
        [Token(Token = "0x6000289")]
        [Address(RVA = "0x4A15600", Offset = "0x4A14000", VA = "0x184A15600")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000289 token=0x6000289 RVA=0x4A15600"); }
    }

    [Token(Token = "0x6000296")]
    [Address(RVA = "0x4A15760", Offset = "0x4A14160", VA = "0x184A15760")]
    public NightVision(ImageEffectContext context, NightVisionProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000296 token=0x6000296 RVA=0x4A15760");
    }

    [Token(Token = "0x6000297")]
    [Address(RVA = "0x4A15D90", Offset = "0x4A14790", VA = "0x184A15D90")]
    public static void SetDefaultState(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000297 token=0x6000297 RVA=0x4A15D90");
    }

    [Token(Token = "0x6000298")]
    [Address(RVA = "0x4A15E40", Offset = "0x4A14840", VA = "0x184A15E40")]
    private void AttachCommandBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000298 token=0x6000298 RVA=0x4A15E40");
    }

    [Token(Token = "0x6000299")]
    [Address(RVA = "0x4A15F50", Offset = "0x4A14950", VA = "0x184A15F50")]
    private void OnDefaultStateChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000299 token=0x6000299 RVA=0x4A15F50");
    }

    [Token(Token = "0x600029A")]
    [Address(RVA = "0x4A15F70", Offset = "0x4A14970", VA = "0x184A15F70")]
    private void RebuildSetupCommandBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600029A token=0x600029A RVA=0x4A15F70");
    }

    [Token(Token = "0x600029B")]
    [Address(RVA = "0x4A160F0", Offset = "0x4A14AF0", VA = "0x184A160F0")]
    private void RebuildCleanupCommandBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600029B token=0x600029B RVA=0x4A160F0");
    }

    [Token(Token = "0x600029C")]
    [Address(RVA = "0x4A16250", Offset = "0x4A14C50", VA = "0x184A16250", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600029C token=0x600029C RVA=0x4A16250");
    }

    [Token(Token = "0x600029D")]
    [Address(RVA = "0xE83430", Offset = "0xE81E30", VA = "0x180E83430", Slot = "8")]
    public void NotifySizeChanged(Vector2Int newSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600029D token=0x600029D RVA=0xE83430");
    }

    [Token(Token = "0x600029E")]
    [Address(RVA = "0x4A16550", Offset = "0x4A14F50", VA = "0x184A16550")]
    public void ApplySettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600029E token=0x600029E RVA=0x4A16550");
    }

    [Token(Token = "0x600029F")]
    [Address(RVA = "0x4A16800", Offset = "0x4A15200", VA = "0x184A16800", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600029F token=0x600029F RVA=0x4A16800");
    }

    [Token(Token = "0x60002A0")]
    [Address(RVA = "0x4A168C0", Offset = "0x4A152C0", VA = "0x184A168C0")]
    static NightVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A0 token=0x60002A0 RVA=0x4A168C0");
    }
}
