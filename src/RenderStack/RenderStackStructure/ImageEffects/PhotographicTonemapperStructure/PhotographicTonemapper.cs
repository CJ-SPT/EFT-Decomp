// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.PhotographicTonemapperStructure;

[Token(Token = "0x2000060")]
public class PhotographicTonemapper : IImageEffect
{
    [Token(Token = "0x40002E5")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int RangeScaleId;

    [Token(Token = "0x40002E6")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int CurveId;

    [Token(Token = "0x40002E7")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ExposureAdjustmentId;

    [Token(Token = "0x40002E8")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int AdaptionSpeedId;

    [Token(Token = "0x40002E9")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int HDRParamsId;

    [Token(Token = "0x40002EA")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int SmallTexId;

    [Token(Token = "0x40002EB")]
    [FieldOffset(Offset = "0x10")]
    private readonly PhotographicTonemapperProfile _profile;

    [Token(Token = "0x40002EC")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x40002ED")]
    [FieldOffset(Offset = "0x20")]
    private readonly Texture2D _curveTex;

    [Token(Token = "0x40002EE")]
    [FieldOffset(Offset = "0x28")]
    private AnimationCurve _remapCurve;

    [Token(Token = "0x40002EF")]
    [FieldOffset(Offset = "0x30")]
    private RenderTexture _adaptationRt;

    [Token(Token = "0x40002F0")]
    [FieldOffset(Offset = "0x38")]
    private int[] _downsampleTargets;

    [Token(Token = "0x40002F1")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x40002F2")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private float Exposure__BackingField;

    [Token(Token = "0x40002F3")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private float MiddleGrey__BackingField;

    [Token(Token = "0x40002F4")]
    [FieldOffset(Offset = "0x4C")]
    [CompilerGenerated]
    private float White__BackingField;

    [Token(Token = "0x40002F5")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private float AdaptionSpeed__BackingField;

    [Token(Token = "0x40002F6")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private AdaptiveTexSize AdaptiveTextureSize__BackingField;

    [Token(Token = "0x40002F7")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Mode Mode__BackingField;

    [Token(Token = "0x17000100")]
    public bool IsEnabled
    {
        [Token(Token = "0x600024D")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600024D nativeRVA=0x756830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x600024E")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600024E nativeRVA=0x756840.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000101")]
    public float Exposure
    {
        [Token(Token = "0x600024F")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600024F nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Exposure__BackingField;
        }
        [Token(Token = "0x6000250")]
        [Address(RVA = "0xE16DB0", Offset = "0xE157B0", VA = "0x180E16DB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000250 nativeRVA=0xE16DB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Exposure__BackingField = value;
        }
    }

    [Token(Token = "0x17000102")]
    public float MiddleGrey
    {
        [Token(Token = "0x6000251")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000251 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MiddleGrey__BackingField;
        }
        [Token(Token = "0x6000252")]
        [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000252 nativeRVA=0xE16DC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.MiddleGrey__BackingField = value;
        }
    }

    [Token(Token = "0x17000103")]
    public float White
    {
        [Token(Token = "0x6000253")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000253 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.White__BackingField;
        }
        [Token(Token = "0x6000254")]
        [Address(RVA = "0xE486E0", Offset = "0xE470E0", VA = "0x180E486E0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000254 nativeRVA=0xE486E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.White__BackingField = value;
        }
    }

    [Token(Token = "0x17000104")]
    public float AdaptionSpeed
    {
        [Token(Token = "0x6000255")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000255 nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.AdaptionSpeed__BackingField;
        }
        [Token(Token = "0x6000256")]
        [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000256 nativeRVA=0x8A9140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.AdaptionSpeed__BackingField = value;
        }
    }

    [Token(Token = "0x17000105")]
    public AdaptiveTexSize AdaptiveTextureSize
    {
        [Token(Token = "0x6000257")]
        [Address(RVA = "0xDBE320", Offset = "0xDBCD20", VA = "0x180DBE320")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000257 nativeRVA=0xDBE320.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.AdaptiveTextureSize__BackingField;
        }
        [Token(Token = "0x6000258")]
        [Address(RVA = "0xDBE330", Offset = "0xDBCD30", VA = "0x180DBE330")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000258 nativeRVA=0xDBE330.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.AdaptiveTextureSize__BackingField = value;
        }
    }

    [Token(Token = "0x17000106")]
    public Mode Mode
    {
        [Token(Token = "0x6000259")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000259 nativeRVA=0xCB3470.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Mode__BackingField;
        }
        [Token(Token = "0x600025A")]
        [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600025A nativeRVA=0xCC40B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Mode__BackingField = value;
        }
    }

    [Token(Token = "0x600025B")]
    [Address(RVA = "0x4A11B80", Offset = "0x4A10580", VA = "0x184A11B80")]
    public PhotographicTonemapper(PhotographicTonemapperProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600025B token=0x600025B RVA=0x4A11B80");
    }

    [Token(Token = "0x600025C")]
    [Address(RVA = "0x4A11F90", Offset = "0x4A10990", VA = "0x184A11F90", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600025C token=0x600025C RVA=0x4A11F90");
    }

    [Token(Token = "0x600025D")]
    [Address(RVA = "0x4A12050", Offset = "0x4A10A50", VA = "0x184A12050", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600025D token=0x600025D RVA=0x4A12050");
    }

    [Token(Token = "0x600025E")]
    [Address(RVA = "0x4A12610", Offset = "0x4A11010", VA = "0x184A12610")]
    private void RenderSimpleReinhard(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600025E token=0x600025E RVA=0x4A12610");
    }

    [Token(Token = "0x600025F")]
    [Address(RVA = "0x4A127D0", Offset = "0x4A111D0", VA = "0x184A127D0")]
    private void RenderUserCurve(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600025F token=0x600025F RVA=0x4A127D0");
    }

    [Token(Token = "0x6000260")]
    [Address(RVA = "0x4A12A70", Offset = "0x4A11470", VA = "0x184A12A70")]
    private void RenderHable(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000260 token=0x6000260 RVA=0x4A12A70");
    }

    [Token(Token = "0x6000261")]
    [Address(RVA = "0x4A12C30", Offset = "0x4A11630", VA = "0x184A12C30")]
    private void RenderPhotographic(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000261 token=0x6000261 RVA=0x4A12C30");
    }

    [Token(Token = "0x6000262")]
    [Address(RVA = "0x4A12DF0", Offset = "0x4A117F0", VA = "0x184A12DF0")]
    private void RenderOptimizedHejiDawson(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000262 token=0x6000262 RVA=0x4A12DF0");
    }

    [Token(Token = "0x6000263")]
    [Address(RVA = "0x4A12FB0", Offset = "0x4A119B0", VA = "0x184A12FB0")]
    private void RenderAdaptiveReinhard(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000263 token=0x6000263 RVA=0x4A12FB0");
    }

    [Token(Token = "0x6000264")]
    [Address(RVA = "0x4A12FC0", Offset = "0x4A119C0", VA = "0x184A12FC0")]
    private void RenderAdaptiveReinhardAutoWhite(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000264 token=0x6000264 RVA=0x4A12FC0");
    }

    [Token(Token = "0x6000265")]
    [Address(RVA = "0x4A12FD0", Offset = "0x4A119D0", VA = "0x184A12FD0")]
    private void RenderAdaptive(ImageEffectContext context, bool autoWhite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000265 token=0x6000265 RVA=0x4A12FD0");
    }

    [Token(Token = "0x6000266")]
    [Address(RVA = "0x4A13CD0", Offset = "0x4A126D0", VA = "0x184A13CD0")]
    private bool EnsureAdaptationRenderTexture(RenderTextureFormat format)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000266 token=0x6000266 RVA=0x4A13CD0");
    }

    [Token(Token = "0x6000267")]
    [Address(RVA = "0x4A13EC0", Offset = "0x4A128C0", VA = "0x184A13EC0")]
    private float UpdateCurve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000267 token=0x6000267 RVA=0x4A13EC0");
    }

    [Token(Token = "0x6000268")]
    [Address(RVA = "0x4A14360", Offset = "0x4A12D60", VA = "0x184A14360")]
    private Texture2D CreateCurveTex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000268 token=0x6000268 RVA=0x4A14360");
    }

    [Token(Token = "0x6000269")]
    [Address(RVA = "0x4A14480", Offset = "0x4A12E80", VA = "0x184A14480")]
    static PhotographicTonemapper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000269 token=0x6000269 RVA=0x4A14480");
    }
}
