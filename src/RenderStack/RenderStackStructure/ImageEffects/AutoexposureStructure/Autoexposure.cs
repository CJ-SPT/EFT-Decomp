// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.AutoexposureStructure;

[Token(Token = "0x20000D1")]
public class Autoexposure : IImageEffect
{
    [Token(Token = "0x20000D2")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40006B4")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<AutoexposureSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40006A4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int BrightnessTextureId;

    [Token(Token = "0x40006A5")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int ExposureLowerLimitId;

    [Token(Token = "0x40006A6")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ExposureUpperLimitId;

    [Token(Token = "0x40006A7")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int ExposureMiddleGreyId;

    [Token(Token = "0x40006A8")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int ExposureSpeedId;

    [Token(Token = "0x40006A9")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int TempTex1;

    [Token(Token = "0x40006AA")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int TempTex2;

    [Token(Token = "0x40006AB")]
    private const string PyramidSampleName = "Prepare Pyramid";

    [Token(Token = "0x40006AC")]
    private const int TargetSize = 1;

    [Token(Token = "0x40006AD")]
    private const int ReduceRatio = 2;

    [Token(Token = "0x40006AE")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _composeMaterial;

    [Token(Token = "0x40006AF")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _pyramidMaterial;

    [Token(Token = "0x40006B0")]
    [FieldOffset(Offset = "0x20")]
    private readonly RenderTexture _adaptationTex;

    [Token(Token = "0x40006B1")]
    [FieldOffset(Offset = "0x28")]
    private readonly VolumeValue<AutoexposureSettings> _value;

    [Token(Token = "0x40006B2")]
    [FieldOffset(Offset = "0x30")]
    private bool _firstRun;

    [Token(Token = "0x40006B3")]
    [FieldOffset(Offset = "0x31")]
    private bool _appliedEnabled;

    [Token(Token = "0x1700028B")]
    public VolumeValue<AutoexposureSettings> VolumeValue
    {
        [Token(Token = "0x60005C4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060005C4 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x1700028C")]
    public bool IsEnabled
    {
        [Token(Token = "0x60005C5")]
        [Address(RVA = "0x4AAF410", Offset = "0x4AADE10", VA = "0x184AAF410", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005C5 token=0x60005C5 RVA=0x4AAF410"); }
        [Token(Token = "0x60005C6")]
        [Address(RVA = "0x4AAF460", Offset = "0x4AADE60", VA = "0x184AAF460", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005C6 token=0x60005C6 RVA=0x4AAF460"); }
    }

    [Token(Token = "0x60005C7")]
    [Address(RVA = "0x4AAF4F0", Offset = "0x4AADEF0", VA = "0x184AAF4F0")]
    public Autoexposure(ImageEffectContext context, AutoexposureProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005C7 token=0x60005C7 RVA=0x4AAF4F0");
    }

    [Token(Token = "0x60005C8")]
    [Address(RVA = "0x4AAFC80", Offset = "0x4AAE680", VA = "0x184AAFC80", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005C8 token=0x60005C8 RVA=0x4AAFC80");
    }

    [Token(Token = "0x60005C9")]
    [Address(RVA = "0x4AAFDD0", Offset = "0x4AAE7D0", VA = "0x184AAFDD0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005C9 token=0x60005C9 RVA=0x4AAFDD0");
    }

    [Token(Token = "0x60005CA")]
    [Address(RVA = "0x4AB00D0", Offset = "0x4AAEAD0", VA = "0x184AB00D0")]
    private void OnCurrentChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005CA token=0x60005CA RVA=0x4AB00D0");
    }

    [Token(Token = "0x60005CB")]
    [Address(RVA = "0x4AB0130", Offset = "0x4AAEB30", VA = "0x184AB0130")]
    private void RenderPyramid(CommandBuffer commandBuffer, int sourceTex, int screenWidth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005CB token=0x60005CB RVA=0x4AB0130");
    }

    [Token(Token = "0x60005CC")]
    [Address(RVA = "0x4AB0AE0", Offset = "0x4AAF4E0", VA = "0x184AB0AE0")]
    private void UpdateShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005CC token=0x60005CC RVA=0x4AB0AE0");
    }

    [Token(Token = "0x60005CD")]
    [Address(RVA = "0x4AB0D10", Offset = "0x4AAF710", VA = "0x184AB0D10")]
    static Autoexposure()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005CD token=0x60005CD RVA=0x4AB0D10");
    }
}
