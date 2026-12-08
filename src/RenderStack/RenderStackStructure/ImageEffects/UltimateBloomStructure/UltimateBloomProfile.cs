// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.UltimateBloomStructure;

[Token(Token = "0x200003E")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/UltimateBloom")]
public class UltimateBloomProfile : ImageEffectProfile<UltimateBloom>
{
    [Token(Token = "0x4000185")]
    private const int ScaleCount = 8;

    [Token(Token = "0x4000186")]
    [FieldOffset(Offset = "0x28")]
    public Shader FlareShader;

    [Token(Token = "0x4000187")]
    [FieldOffset(Offset = "0x30")]
    public Shader SamplingShader;

    [Token(Token = "0x4000188")]
    [FieldOffset(Offset = "0x38")]
    public Shader BrightpassShader;

    [Token(Token = "0x4000189")]
    [FieldOffset(Offset = "0x40")]
    public Shader BrightpassWithMaskShader;

    [Token(Token = "0x400018A")]
    [FieldOffset(Offset = "0x48")]
    public Shader FlareMaskShader;

    [Token(Token = "0x400018B")]
    [FieldOffset(Offset = "0x50")]
    public Shader MixerShader;

    [Token(Token = "0x400018C")]
    [FieldOffset(Offset = "0x58")]
    public Shader FlareBokehShader;

    [Token(Token = "0x400018D")]
    [FieldOffset(Offset = "0x60")]
    public Shader CombineShader;

    [Token(Token = "0x400018E")]
    [FieldOffset(Offset = "0x68")]
    public float m_SamplingMinHeight;

    [Token(Token = "0x400018F")]
    [FieldOffset(Offset = "0x70")]
    public float[] m_ResSamplingPixelCount;

    [Token(Token = "0x4000190")]
    [FieldOffset(Offset = "0x78")]
    public SamplingMode m_SamplingMode;

    [Token(Token = "0x4000191")]
    [FieldOffset(Offset = "0x7C")]
    public BlendMode m_BlendMode;

    [Token(Token = "0x4000192")]
    [FieldOffset(Offset = "0x80")]
    public float m_ScreenMaxIntensity;

    [Token(Token = "0x4000193")]
    [FieldOffset(Offset = "0x84")]
    public float m_BloomIntensity;

    [Token(Token = "0x4000194")]
    [FieldOffset(Offset = "0x88")]
    public float m_BloomThreshhold;

    [Token(Token = "0x4000195")]
    [FieldOffset(Offset = "0x8C")]
    public Color m_BloomThreshholdColor;

    [Token(Token = "0x4000196")]
    [FieldOffset(Offset = "0xA0")]
    [CanBeNull]
    public Texture2D DirtTexture;

    [Token(Token = "0x4000197")]
    [FieldOffset(Offset = "0xA8")]
    [Min(0f)]
    public float DirtIntensity;

    [Token(Token = "0x4000198")]
    [FieldOffset(Offset = "0xAC")]
    [Min(0f)]
    public float DirtLightIntensity;

    [Token(Token = "0x4000199")]
    [FieldOffset(Offset = "0xB0")]
    public int m_DownscaleCount;

    [Token(Token = "0x400019A")]
    [FieldOffset(Offset = "0xB4")]
    public BloomIntensityManagement m_IntensityManagement;

    [Token(Token = "0x400019B")]
    [FieldOffset(Offset = "0xB8")]
    public float[] m_BloomIntensities;

    [Token(Token = "0x400019C")]
    [FieldOffset(Offset = "0xC0")]
    public Color[] m_BloomColors;

    [Token(Token = "0x400019D")]
    [FieldOffset(Offset = "0xC8")]
    public bool[] m_BloomUsages;

    [Token(Token = "0x400019E")]
    [FieldOffset(Offset = "0xD0")]
    public DeluxeFilmicCurve m_BloomCurve;

    [Token(Token = "0x400019F")]
    [FieldOffset(Offset = "0xD8")]
    public bool m_UseAnamorphicFlare;

    [Token(Token = "0x40001A0")]
    [FieldOffset(Offset = "0xDC")]
    public float m_AnamorphicFlareIntensity;

    [Token(Token = "0x40001A1")]
    [FieldOffset(Offset = "0xE0")]
    public int m_AnamorphicDownscaleCount;

    [Token(Token = "0x40001A2")]
    [FieldOffset(Offset = "0xE4")]
    public int m_AnamorphicBlurPass;

    [Token(Token = "0x40001A3")]
    [FieldOffset(Offset = "0xE8")]
    public float[] m_AnamorphicBloomIntensities;

    [Token(Token = "0x40001A4")]
    [FieldOffset(Offset = "0xF0")]
    public Color[] m_AnamorphicBloomColors;

    [Token(Token = "0x40001A5")]
    [FieldOffset(Offset = "0xF8")]
    public bool[] m_AnamorphicBloomUsages;

    [Token(Token = "0x40001A6")]
    [FieldOffset(Offset = "0x100")]
    public bool m_AnamorphicSmallVerticalBlur;

    [Token(Token = "0x40001A7")]
    [FieldOffset(Offset = "0x104")]
    public AnamorphicDirection m_AnamorphicDirection;

    [Token(Token = "0x40001A8")]
    [FieldOffset(Offset = "0x108")]
    public float m_AnamorphicScale;

    [Token(Token = "0x40001A9")]
    [FieldOffset(Offset = "0x10C")]
    public BloomSamplingQuality m_UpsamplingQuality;

    [Token(Token = "0x40001AA")]
    [FieldOffset(Offset = "0x110")]
    public bool m_TemporalStableDownsampling;

    [Token(Token = "0x40001AB")]
    [FieldOffset(Offset = "0x111")]
    public bool m_DirectDownSample;

    [Token(Token = "0x40001AC")]
    [FieldOffset(Offset = "0x112")]
    public bool m_DirectUpsample;

    [Token(Token = "0x40001AD")]
    [FieldOffset(Offset = "0x113")]
    public bool m_InvertImage;

    [Token(Token = "0x600015B")]
    [Address(RVA = "0x4A05880", Offset = "0x4A04280", VA = "0x184A05880", Slot = "6")]
    protected override UltimateBloom CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600015B token=0x600015B RVA=0x4A05880");
    }

    [Token(Token = "0x600015C")]
    private static T[] CreateScaleValues<T>(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600015C token=0x600015C RVA=unavailable");
    }

    [Token(Token = "0x600015D")]
    [Address(RVA = "0x4A058F0", Offset = "0x4A042F0", VA = "0x184A058F0")]
    public UltimateBloomProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600015D token=0x600015D RVA=0x4A058F0");
    }
}
