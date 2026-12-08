// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ThermalVisionStructure.Controllers;

[Token(Token = "0x2000140")]
public class GlitchController
{
    [Token(Token = "0x40009D3")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _verticalJump;

    [Token(Token = "0x40009D4")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _scanLineJitter;

    [Token(Token = "0x40009D5")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _horizontalShake;

    [Token(Token = "0x40009D6")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _colorDrift;

    [Token(Token = "0x40009D7")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _digitalMistakeIntensity;

    [Token(Token = "0x40009D8")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _colorSwitchIntensity;

    [Token(Token = "0x40009D9")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _dispTex;

    [Token(Token = "0x40009DA")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _filterRadius;

    [Token(Token = "0x40009DB")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _direction;

    [Token(Token = "0x40009DC")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _flipUp;

    [Token(Token = "0x40009DD")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _flipDown;

    [Token(Token = "0x40009DE")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _displace;

    [Token(Token = "0x40009DF")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _scale;

    [Token(Token = "0x40009E0")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _glitchTempRT;

    [Token(Token = "0x40009E1")]
    [FieldOffset(Offset = "0x10")]
    private readonly GlitchUtilities _utilities;

    [Token(Token = "0x40009E2")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x40009E3")]
    [FieldOffset(Offset = "0x20")]
    private float _currentColorSwitchIntensity;

    [Token(Token = "0x40009E4")]
    [FieldOffset(Offset = "0x24")]
    private float _glitchup;

    [Token(Token = "0x40009E5")]
    [FieldOffset(Offset = "0x28")]
    private float _glitchdown;

    [Token(Token = "0x40009E6")]
    [FieldOffset(Offset = "0x2C")]
    private float _flicker;

    [Token(Token = "0x40009E7")]
    [FieldOffset(Offset = "0x30")]
    private float _glitchupTime;

    [Token(Token = "0x40009E8")]
    [FieldOffset(Offset = "0x34")]
    private float _glitchdownTime;

    [Token(Token = "0x40009E9")]
    [FieldOffset(Offset = "0x38")]
    private float _flickerTime;

    [Token(Token = "0x60008B9")]
    [Address(RVA = "0x4AE23B0", Offset = "0x4AE0DB0", VA = "0x184AE23B0")]
    public GlitchController(GlitchUtilities utilities)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008B9 token=0x60008B9 RVA=0x4AE23B0");
    }

    [Token(Token = "0x60008BA")]
    [Address(RVA = "0x4AE2500", Offset = "0x4AE0F00", VA = "0x184AE2500")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008BA token=0x60008BA RVA=0x4AE2500");
    }

    [Token(Token = "0x60008BB")]
    [Address(RVA = "0x4AE2560", Offset = "0x4AE0F60", VA = "0x184AE2560")]
    public void UpdateTexture(CommandBuffer commandBuffer, GlitchParameters parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008BB token=0x60008BB RVA=0x4AE2560");
    }

    [Token(Token = "0x60008BC")]
    [Address(RVA = "0x4AE27F0", Offset = "0x4AE11F0", VA = "0x184AE27F0")]
    private void SetZeroPassMaterialProperties(GlitchParameters parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008BC token=0x60008BC RVA=0x4AE27F0");
    }

    [Token(Token = "0x60008BD")]
    [Address(RVA = "0x4AE2AF0", Offset = "0x4AE14F0", VA = "0x184AE2AF0")]
    private void SetFirstPassMaterialProperties(GlitchParameters parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008BD token=0x60008BD RVA=0x4AE2AF0");
    }

    [Token(Token = "0x60008BE")]
    [Address(RVA = "0x1F8E9D0", Offset = "0x1F8D3D0", VA = "0x181F8E9D0")]
    private float IsHappeningNow(float frequency)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008BE token=0x60008BE RVA=0x1F8E9D0");
    }

    [Token(Token = "0x60008BF")]
    [Address(RVA = "0x4AE3460", Offset = "0x4AE1E60", VA = "0x184AE3460")]
    static GlitchController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008BF token=0x60008BF RVA=0x4AE3460");
    }
}
