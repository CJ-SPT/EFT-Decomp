// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D77")]
[RequireComponent(typeof(Camera))]
public class Glitch : MonoBehaviour
{
    [Token(Token = "0x40050BA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40050BB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Texture2D _displacementMap;

    [Token(Token = "0x40050BC")]
    [FieldOffset(Offset = "0x30")]
    [Header("Digital Mistake")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _digitalMistakeIntensity;

    [Token(Token = "0x40050BD")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _digitalMistakeFrequency;

    [Token(Token = "0x40050BE")]
    [FieldOffset(Offset = "0x38")]
    [Header("Vertical Flip")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _verticalFlipIntensity;

    [Token(Token = "0x40050BF")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _verticalFlipFrequency;

    [Token(Token = "0x40050C0")]
    [FieldOffset(Offset = "0x40")]
    [Header("Color Switch")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _colorSwitchIntensity;

    [Token(Token = "0x40050C1")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _colorSwitchFrequency;

    [Token(Token = "0x40050C2")]
    [FieldOffset(Offset = "0x48")]
    private float _currentColorSwitchIntensity;

    [Token(Token = "0x40050C3")]
    [FieldOffset(Offset = "0x4C")]
    [Header("Vertical Jump")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _verticalJumpCoef;

    [Token(Token = "0x40050C4")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _verticalJumpFrequency;

    [Token(Token = "0x40050C5")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _verticalJumpTimeScale;

    [Token(Token = "0x40050C6")]
    [FieldOffset(Offset = "0x58")]
    [Header("Scan Line Jitter")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _scanLineJitterCoef;

    [Token(Token = "0x40050C7")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _scanLineJitterFrequency;

    [Token(Token = "0x40050C8")]
    [FieldOffset(Offset = "0x60")]
    [Header("Horizontal Shake")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _horizontalShake;

    [Token(Token = "0x40050C9")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _horizontalShakeFrequency;

    [Token(Token = "0x40050CA")]
    [FieldOffset(Offset = "0x68")]
    [Header("Color Drift")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _colorDriftCoef;

    [Token(Token = "0x40050CB")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _colorDriftFrequency;

    [Token(Token = "0x40050CC")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private float _maxColorDrift;

    [Token(Token = "0x40050CD")]
    [FieldOffset(Offset = "0x78")]
    private Material _material;

    [Token(Token = "0x40050CE")]
    [FieldOffset(Offset = "0x80")]
    private float _glitchup;

    [Token(Token = "0x40050CF")]
    [FieldOffset(Offset = "0x84")]
    private float _glitchdown;

    [Token(Token = "0x40050D0")]
    [FieldOffset(Offset = "0x88")]
    private float _flicker;

    [Token(Token = "0x40050D1")]
    [FieldOffset(Offset = "0x8C")]
    private float _glitchupTime;

    [Token(Token = "0x40050D2")]
    [FieldOffset(Offset = "0x90")]
    private float _glitchdownTime;

    [Token(Token = "0x40050D3")]
    [FieldOffset(Offset = "0x94")]
    private float _flickerTime;

    [Token(Token = "0x40050D4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _verticalJump;

    [Token(Token = "0x40050D5")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _scanLineJitter;

    [Token(Token = "0x40050D6")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _shake;

    [Token(Token = "0x40050D7")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _colorDrift;

    [Token(Token = "0x40050D8")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _mistakeIntensity;

    [Token(Token = "0x40050D9")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _switchIntensity;

    [Token(Token = "0x40050DA")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _dispTex;

    [Token(Token = "0x40050DB")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _filterRadius;

    [Token(Token = "0x40050DC")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _direction;

    [Token(Token = "0x40050DD")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _flipUp;

    [Token(Token = "0x40050DE")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _flipDown;

    [Token(Token = "0x40050DF")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _displace;

    [Token(Token = "0x40050E0")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _scale;

    [Token(Token = "0x6005C66")]
    [Address(RVA = "0x1F8DAC0", Offset = "0x1F8C4C0", VA = "0x181F8DAC0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C66 token=0x6005C66 RVA=0x1F8DAC0");
    }

    [Token(Token = "0x6005C67")]
    [Address(RVA = "0x1F8DD60", Offset = "0x1F8C760", VA = "0x181F8DD60")]
    private void SetZeroPassMaterialproperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C67 token=0x6005C67 RVA=0x1F8DD60");
    }

    [Token(Token = "0x6005C68")]
    [Address(RVA = "0x1F8E040", Offset = "0x1F8CA40", VA = "0x181F8E040")]
    private void SetFirstPassMaterialproperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C68 token=0x6005C68 RVA=0x1F8E040");
    }

    [Token(Token = "0x6005C69")]
    [Address(RVA = "0x1F8E9D0", Offset = "0x1F8D3D0", VA = "0x181F8E9D0")]
    private float IsHappeningNow(float frequency)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C69 token=0x6005C69 RVA=0x1F8E9D0");
    }

    [Token(Token = "0x6005C6A")]
    [Address(RVA = "0x1F8EA40", Offset = "0x1F8D440", VA = "0x181F8EA40")]
    public Glitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C6A token=0x6005C6A RVA=0x1F8EA40");
    }

    [Token(Token = "0x6005C6B")]
    [Address(RVA = "0x1F8EB00", Offset = "0x1F8D500", VA = "0x181F8EB00")]
    static Glitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005C6B token=0x6005C6B RVA=0x1F8EB00");
    }
}
