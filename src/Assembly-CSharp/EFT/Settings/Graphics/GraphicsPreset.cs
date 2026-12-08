// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.DLSS;
using UnityEngine;

namespace EFT.Settings.Graphics;

[Token(Token = "0x2002286")]
public sealed class GraphicsPreset
{
    [Token(Token = "0x400C671")]
    [FieldOffset(Offset = "0x10")]
    private int _textureQuality;

    [Token(Token = "0x400C672")]
    [FieldOffset(Offset = "0x14")]
    private int _shadowsQuality;

    [Token(Token = "0x400C673")]
    [FieldOffset(Offset = "0x18")]
    private ESamplingMode _sampling;

    [Token(Token = "0x400C674")]
    [FieldOffset(Offset = "0x1C")]
    private float _objectLodBias;

    [Token(Token = "0x400C675")]
    [FieldOffset(Offset = "0x20")]
    private float _overallVisibility;

    [Token(Token = "0x400C676")]
    [FieldOffset(Offset = "0x24")]
    private int _mipStreamingBufferSize;

    [Token(Token = "0x400C677")]
    [FieldOffset(Offset = "0x28")]
    private int _mipStreamingIOCount;

    [Token(Token = "0x400C678")]
    [FieldOffset(Offset = "0x2C")]
    private ESSAOMode _ssao;

    [Token(Token = "0x400C679")]
    [FieldOffset(Offset = "0x30")]
    private ESSRMode _ssr;

    [Token(Token = "0x400C67A")]
    [FieldOffset(Offset = "0x34")]
    private AnisotropicFiltering _anisotropicFiltering;

    [Token(Token = "0x400C67B")]
    [FieldOffset(Offset = "0x38")]
    private EAntialiasingMode _antiAliasing;

    [Token(Token = "0x400C67C")]
    [FieldOffset(Offset = "0x3C")]
    private bool _bloom;

    [Token(Token = "0x400C67D")]
    [FieldOffset(Offset = "0x3D")]
    private bool _zBlur;

    [Token(Token = "0x400C67E")]
    [FieldOffset(Offset = "0x3E")]
    private bool _instancingLights;

    [Token(Token = "0x400C67F")]
    [FieldOffset(Offset = "0x3F")]
    private bool _chromaticAberrations;

    [Token(Token = "0x400C680")]
    [FieldOffset(Offset = "0x40")]
    private bool _noise;

    [Token(Token = "0x400C681")]
    [FieldOffset(Offset = "0x44")]
    private float _sharpen;

    [Token(Token = "0x400C682")]
    [FieldOffset(Offset = "0x48")]
    private bool _highQualityFog;

    [Token(Token = "0x400C683")]
    [FieldOffset(Offset = "0x49")]
    private bool _grassShadow;

    [Token(Token = "0x400C684")]
    [FieldOffset(Offset = "0x4A")]
    private bool _highQualityColor;

    [Token(Token = "0x400C685")]
    [FieldOffset(Offset = "0x4B")]
    private bool _sdTarkovStreets;

    [Token(Token = "0x400C686")]
    [FieldOffset(Offset = "0x4C")]
    private EFSR2Mode _fsr2Mode;

    [Token(Token = "0x400C687")]
    [FieldOffset(Offset = "0x50")]
    private EFSR3Mode _fsr3Mode;

    [Token(Token = "0x400C688")]
    [FieldOffset(Offset = "0x54")]
    private EDLSSMode _dlssMode;

    [Token(Token = "0x400C689")]
    [FieldOffset(Offset = "0x58")]
    private EDLSSPreset _dlssPreset;

    [Token(Token = "0x400C68A")]
    [FieldOffset(Offset = "0x5C")]
    private CloudsMode _cloudsQuality;

    [Token(Token = "0x400C68B")]
    [FieldOffset(Offset = "0x60")]
    private ESSRMode _volumetricLight;

    [Token(Token = "0x400C68C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly GraphicsPreset _veryLow;

    [Token(Token = "0x400C68D")]
    [FieldOffset(Offset = "0x8")]
    private static readonly GraphicsPreset _low;

    [Token(Token = "0x400C68E")]
    [FieldOffset(Offset = "0x10")]
    private static readonly GraphicsPreset _medium;

    [Token(Token = "0x400C68F")]
    [FieldOffset(Offset = "0x18")]
    private static readonly GraphicsPreset _high;

    [Token(Token = "0x400C690")]
    [FieldOffset(Offset = "0x20")]
    public static readonly GraphicsPreset Ultra;

    [Token(Token = "0x400C691")]
    [FieldOffset(Offset = "0x28")]
    private static readonly GraphicsPreset[] _presets;

    [Token(Token = "0x400C692")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _mediumIndex;

    [Token(Token = "0x600DDCF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private GraphicsPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDCF token=0x600DDCF RVA=0x6C2000");
    }

    [Token(Token = "0x600DDD0")]
    [Address(RVA = "0xC3A190", Offset = "0xC38B90", VA = "0x180C3A190")]
    private GraphicsPreset(GraphicsSettingsGroup settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDD0 token=0x600DDD0 RVA=0xC3A190");
    }

    [Token(Token = "0x600DDD1")]
    [Address(RVA = "0xC3A680", Offset = "0xC39080", VA = "0x180C3A680")]
    public void Apply(GraphicsSettingsGroup settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDD1 token=0x600DDD1 RVA=0xC3A680");
    }

    [Token(Token = "0x600DDD2")]
    [Address(RVA = "0xC3AA50", Offset = "0xC39450", VA = "0x180C3AA50")]
    public static bool operator ==(GraphicsPreset a, GraphicsPreset b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDD2 token=0x600DDD2 RVA=0xC3AA50");
    }

    [Token(Token = "0x600DDD3")]
    [Address(RVA = "0xC3AB90", Offset = "0xC39590", VA = "0x180C3AB90")]
    public static bool operator !=(GraphicsPreset a, GraphicsPreset b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDD3 token=0x600DDD3 RVA=0xC3AB90");
    }

    [Token(Token = "0x600DDD4")]
    [Address(RVA = "0xC3AD30", Offset = "0xC39730", VA = "0x180C3AD30")]
    public static int GetIndexFromQuality(int? quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDD4 token=0x600DDD4 RVA=0xC3AD30");
    }

    [Token(Token = "0x600DDD5")]
    [Address(RVA = "0xC3ADE0", Offset = "0xC397E0", VA = "0x180C3ADE0")]
    public static int GetQualityFromIndex(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDD5 token=0x600DDD5 RVA=0xC3ADE0");
    }

    [Token(Token = "0x600DDD6")]
    [Address(RVA = "0xC3AE40", Offset = "0xC39840", VA = "0x180C3AE40")]
    public static GraphicsPreset GetPreset(int? quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDD6 token=0x600DDD6 RVA=0xC3AE40");
    }

    [Token(Token = "0x600DDD7")]
    [Address(RVA = "0xC3AF50", Offset = "0xC39950", VA = "0x180C3AF50")]
    public static int GetPresetIndexIgnoreMipStreaming(in GraphicsPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDD7 token=0x600DDD7 RVA=0xC3AF50");
    }

    [Token(Token = "0x600DDD8")]
    [Address(RVA = "0xC3AF60", Offset = "0xC39960", VA = "0x180C3AF60")]
    public static int GetRecommendedVRAM(GraphicsSettingsGroup settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDD8 token=0x600DDD8 RVA=0xC3AF60");
    }

    [Token(Token = "0x600DDD9")]
    [Address(RVA = "0xC3B040", Offset = "0xC39A40", VA = "0x180C3B040")]
    static GraphicsPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DDD9 token=0x600DDD9 RVA=0xC3B040");
    }
}
