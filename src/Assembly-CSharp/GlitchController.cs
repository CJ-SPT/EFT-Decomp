// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000E47")]
public class GlitchController
{
    [Token(Token = "0x400576B")]
    [FieldOffset(Offset = "0x10")]
    private ThermalVision _thermalVision;

    [Token(Token = "0x400576C")]
    [FieldOffset(Offset = "0x18")]
    private Material _material;

    [Token(Token = "0x400576D")]
    [FieldOffset(Offset = "0x20")]
    private float _currentColorSwitchIntensity;

    [Token(Token = "0x400576E")]
    [FieldOffset(Offset = "0x24")]
    private float _glitchup;

    [Token(Token = "0x400576F")]
    [FieldOffset(Offset = "0x28")]
    private float _glitchdown;

    [Token(Token = "0x4005770")]
    [FieldOffset(Offset = "0x2C")]
    private float _flicker;

    [Token(Token = "0x4005771")]
    [FieldOffset(Offset = "0x30")]
    private float _glitchupTime;

    [Token(Token = "0x4005772")]
    [FieldOffset(Offset = "0x34")]
    private float _glitchdownTime;

    [Token(Token = "0x4005773")]
    [FieldOffset(Offset = "0x38")]
    private float _flickerTime;

    [Token(Token = "0x4005774")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _verticalJump;

    [Token(Token = "0x4005775")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _scanLineJitter;

    [Token(Token = "0x4005776")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _horizontalShake;

    [Token(Token = "0x4005777")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _colorDrift;

    [Token(Token = "0x4005778")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _digitalMistakeIntensity;

    [Token(Token = "0x4005779")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _colorSwitchIntensity;

    [Token(Token = "0x400577A")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _dispTex;

    [Token(Token = "0x400577B")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _filterRadius;

    [Token(Token = "0x400577C")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _direction;

    [Token(Token = "0x400577D")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _flipUp;

    [Token(Token = "0x400577E")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _flipDown;

    [Token(Token = "0x400577F")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _displace;

    [Token(Token = "0x4005780")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _scale;

    [Token(Token = "0x4005781")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _glitchTempRT;

    [Token(Token = "0x6006117")]
    [Address(RVA = "0x202A150", Offset = "0x2028B50", VA = "0x18202A150")]
    public GlitchController(ThermalVision thermalVision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006117 token=0x6006117 RVA=0x202A150");
    }

    [Token(Token = "0x6006118")]
    [Address(RVA = "0x202A1D0", Offset = "0x2028BD0", VA = "0x18202A1D0")]
    public void UpdateTexture(CommandBuffer commandBuffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006118 token=0x6006118 RVA=0x202A1D0");
    }

    [Token(Token = "0x6006119")]
    [Address(RVA = "0x202A650", Offset = "0x2029050", VA = "0x18202A650")]
    private void SetZeroPassMaterialproperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006119 token=0x6006119 RVA=0x202A650");
    }

    [Token(Token = "0x600611A")]
    [Address(RVA = "0x202A950", Offset = "0x2029350", VA = "0x18202A950")]
    private void SetFirstPassMaterialproperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600611A token=0x600611A RVA=0x202A950");
    }

    [Token(Token = "0x600611B")]
    [Address(RVA = "0x1F8E9D0", Offset = "0x1F8D3D0", VA = "0x181F8E9D0")]
    private float IsHappeningNow(float frequency)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600611B token=0x600611B RVA=0x1F8E9D0");
    }

    [Token(Token = "0x600611C")]
    [Address(RVA = "0x202B2E0", Offset = "0x2029CE0", VA = "0x18202B2E0")]
    static GlitchController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600611C token=0x600611C RVA=0x202B2E0");
    }
}
