// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.ColorCorrectionStructure;
using UnityEngine;

namespace ImageEffects.ColorCorrectionCurvesStructure;

[Token(Token = "0x2000009")]
public class ColorCorrectionCurves : IImageEffect
{
    [Token(Token = "0x200000A")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400001C")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<ColorCorrectionCurvesSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000013")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int RgbTexId;

    [Token(Token = "0x4000014")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int SaturationId;

    [Token(Token = "0x4000015")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x4000016")]
    [FieldOffset(Offset = "0x18")]
    private readonly Texture2D _rgbChannelTex;

    [Token(Token = "0x4000017")]
    [FieldOffset(Offset = "0x20")]
    private readonly Color[] _curvePixels;

    [Token(Token = "0x4000018")]
    [FieldOffset(Offset = "0x28")]
    private readonly VolumeValue<ColorCorrectionCurvesSettings> _value;

    [Token(Token = "0x4000019")]
    [FieldOffset(Offset = "0x30")]
    private RgbCurves _curves;

    [Token(Token = "0x400001A")]
    [FieldOffset(Offset = "0x48")]
    private bool _curvesDirty;

    [Token(Token = "0x400001B")]
    [FieldOffset(Offset = "0x49")]
    private bool _currentDirty;

    [Token(Token = "0x17000007")]
    public VolumeValue<ColorCorrectionCurvesSettings> VolumeValue
    {
        [Token(Token = "0x6000015")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000015 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000008")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000016")]
        [Address(RVA = "0x49EE660", Offset = "0x49ED060", VA = "0x1849EE660", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x49EE660"); }
        [Token(Token = "0x6000017")]
        [Address(RVA = "0x49EE6B0", Offset = "0x49ED0B0", VA = "0x1849EE6B0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x49EE6B0"); }
    }

    [Token(Token = "0x17000009")]
    public RgbCurves Curves
    {
        [Token(Token = "0x6000018")]
        [Address(RVA = "0x49EE870", Offset = "0x49ED270", VA = "0x1849EE870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x49EE870"); }
    }

    [Token(Token = "0x6000019")]
    [Address(RVA = "0x49EE8D0", Offset = "0x49ED2D0", VA = "0x1849EE8D0")]
    public ColorCorrectionCurves(ImageEffectContext context, ColorCorrectionCurvesProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x49EE8D0");
    }

    [Token(Token = "0x600001A")]
    [Address(RVA = "0x49EF1D0", Offset = "0x49EDBD0", VA = "0x1849EF1D0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x49EF1D0");
    }

    [Token(Token = "0x600001B")]
    [Address(RVA = "0x49EF310", Offset = "0x49EDD10", VA = "0x1849EF310", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x49EF310");
    }

    [Token(Token = "0x600001C")]
    [Address(RVA = "0x49EF580", Offset = "0x49EDF80", VA = "0x1849EF580")]
    private void ApplyCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=0x49EF580");
    }

    [Token(Token = "0x600001D")]
    [Address(RVA = "0x49EF670", Offset = "0x49EE070", VA = "0x1849EF670")]
    private void OnCurrentChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x49EF670");
    }

    [Token(Token = "0x600001E")]
    [Address(RVA = "0x49EF680", Offset = "0x49EE080", VA = "0x1849EF680")]
    private void UpdateParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=0x49EF680");
    }

    [Token(Token = "0x600001F")]
    [Address(RVA = "0x49EFA20", Offset = "0x49EE420", VA = "0x1849EFA20")]
    static ColorCorrectionCurves()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x49EFA20");
    }
}
