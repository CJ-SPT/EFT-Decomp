// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.UiBloom;

[Token(Token = "0x2000040")]
public class UiBloom : IImageEffect
{
    [Token(Token = "0x2000041")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40001CB")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<UiBloomSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40001B8")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int OffsetsId;

    [Token(Token = "0x40001B9")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int StretchWidthId;

    [Token(Token = "0x40001BA")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ThresholdId;

    [Token(Token = "0x40001BB")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int IntensityId;

    [Token(Token = "0x40001BC")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int ColorBufferId;

    [Token(Token = "0x40001BD")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int FlareThresholdId;

    [Token(Token = "0x40001BE")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int TintColorId;

    [Token(Token = "0x40001BF")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int SaturationId;

    [Token(Token = "0x40001C0")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int ColorAId;

    [Token(Token = "0x40001C1")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int ColorBId;

    [Token(Token = "0x40001C2")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int ColorCId;

    [Token(Token = "0x40001C3")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int ColorDId;

    [Token(Token = "0x40001C4")]
    private const float OneOverBaseSize = 2f / 1024f;

    [Token(Token = "0x40001C5")]
    [FieldOffset(Offset = "0x10")]
    private readonly UiBloomProfile _profile;

    [Token(Token = "0x40001C6")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<UiBloomSettings> _value;

    [Token(Token = "0x40001C7")]
    [FieldOffset(Offset = "0x20")]
    private readonly Material _lensFlareMaterial;

    [Token(Token = "0x40001C8")]
    [FieldOffset(Offset = "0x28")]
    private readonly Material _screenBlend;

    [Token(Token = "0x40001C9")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _blurAndFlaresMaterial;

    [Token(Token = "0x40001CA")]
    [FieldOffset(Offset = "0x38")]
    private readonly Material _brightPassFilterMaterial;

    [Token(Token = "0x17000081")]
    public VolumeValue<UiBloomSettings> VolumeValue
    {
        [Token(Token = "0x6000160")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000160 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000082")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000161")]
        [Address(RVA = "0x4A060C0", Offset = "0x4A04AC0", VA = "0x184A060C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000161 token=0x6000161 RVA=0x4A060C0"); }
        [Token(Token = "0x6000162")]
        [Address(RVA = "0x4A06110", Offset = "0x4A04B10", VA = "0x184A06110", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000162 token=0x6000162 RVA=0x4A06110"); }
    }

    [Token(Token = "0x6000163")]
    [Address(RVA = "0x4A06260", Offset = "0x4A04C60", VA = "0x184A06260")]
    public UiBloom(ImageEffectContext context, UiBloomProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000163 token=0x6000163 RVA=0x4A06260");
    }

    [Token(Token = "0x6000164")]
    [Address(RVA = "0x4A068D0", Offset = "0x4A052D0", VA = "0x184A068D0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000164 token=0x6000164 RVA=0x4A068D0");
    }

    [Token(Token = "0x6000165")]
    [Address(RVA = "0x4A06A20", Offset = "0x4A05420", VA = "0x184A06A20", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000165 token=0x6000165 RVA=0x4A06A20");
    }

    [Token(Token = "0x6000166")]
    [Address(RVA = "0x4A09470", Offset = "0x4A07E70", VA = "0x184A09470")]
    private bool UseHdr(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000166 token=0x6000166 RVA=0x4A09470");
    }

    [Token(Token = "0x6000167")]
    [Address(RVA = "0x4A09560", Offset = "0x4A07F60", VA = "0x184A09560")]
    private static bool IsHdrFormat(RenderTextureFormat format)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000167 token=0x6000167 RVA=0x4A09560");
    }

    [Token(Token = "0x6000168")]
    [Address(RVA = "0x4A09580", Offset = "0x4A07F80", VA = "0x184A09580")]
    private void AddTo(float intensity, RenderTargetIdentifier from, RenderTargetIdentifier to, CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000168 token=0x6000168 RVA=0x4A09580");
    }

    [Token(Token = "0x6000169")]
    [Address(RVA = "0x4A09710", Offset = "0x4A08110", VA = "0x184A09710")]
    private void BlendFlares(float intensity, RenderTargetIdentifier from, RenderTargetIdentifier to, CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000169 token=0x6000169 RVA=0x4A09710");
    }

    [Token(Token = "0x600016A")]
    [Address(RVA = "0x4A09A20", Offset = "0x4A08420", VA = "0x184A09A20")]
    private void BrightFilter(float threshold, RenderTargetIdentifier from, RenderTargetIdentifier to, CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600016A token=0x600016A RVA=0x4A09A20");
    }

    [Token(Token = "0x600016B")]
    [Address(RVA = "0x4A09BB0", Offset = "0x4A085B0", VA = "0x184A09BB0")]
    private void BrightFilter(Color thresholdColor, RenderTargetIdentifier from, RenderTargetIdentifier to, CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600016B token=0x600016B RVA=0x4A09BB0");
    }

    [Token(Token = "0x600016C")]
    [Address(RVA = "0x4A09D70", Offset = "0x4A08770", VA = "0x184A09D70")]
    private void Vignette(RenderTargetIdentifier from, RenderTargetIdentifier to, CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600016C token=0x600016C RVA=0x4A09D70");
    }

    [Token(Token = "0x600016D")]
    [Address(RVA = "0x4A0A040", Offset = "0x4A08A40", VA = "0x184A0A040")]
    private void VignetteInPlace(RenderTargetIdentifier target, CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600016D token=0x600016D RVA=0x4A0A040");
    }

    [Token(Token = "0x600016E")]
    [Address(RVA = "0x4A0A2A0", Offset = "0x4A08CA0", VA = "0x184A0A2A0")]
    static UiBloom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600016E token=0x600016E RVA=0x4A0A2A0");
    }
}
