// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

[Token(Token = "0x2000099")]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Desaturate")]
[Obfuscation(Exclude = true)]
public class DesaturateEffect : ImageEffectBase
{
    [Token(Token = "0x40002D2")]
    [FieldOffset(Offset = "0x38")]
    public Texture textureRamp;

    [Token(Token = "0x40002D3")]
    [FieldOffset(Offset = "0x40")]
    public float rampOffsetR;

    [Token(Token = "0x40002D4")]
    [FieldOffset(Offset = "0x44")]
    public float rampOffsetG;

    [Token(Token = "0x40002D5")]
    [FieldOffset(Offset = "0x48")]
    public float rampOffsetB;

    [Token(Token = "0x40002D6")]
    [FieldOffset(Offset = "0x4C")]
    [FormerlySerializedAs("desaturateAmount")]
    public float WeatherDesaturate;

    [Token(Token = "0x40002D7")]
    [FieldOffset(Offset = "0x50")]
    public float HealthDesaturate;

    [Token(Token = "0x40002D8")]
    [FieldOffset(Offset = "0x54")]
    public float MaskDesaturate;

    [Token(Token = "0x40002D9")]
    [FieldOffset(Offset = "0x58")]
    public Vector2 MinMaxRadius;

    [Token(Token = "0x40002DA")]
    [FieldOffset(Offset = "0x60")]
    [Range(0f, 1f)]
    public float Radius;

    [Token(Token = "0x40002DB")]
    [FieldOffset(Offset = "0x64")]
    [Range(0f, 1f)]
    public float RadiusFalloff;

    [Token(Token = "0x40002DC")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _nightVisionRatio;

    [Token(Token = "0x40002DD")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _rampTex;

    [Token(Token = "0x40002DE")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _desatWeather;

    [Token(Token = "0x40002DF")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _desatHealth;

    [Token(Token = "0x40002E0")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _desatMask;

    [Token(Token = "0x40002E1")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _rampOffset;

    [Token(Token = "0x40002E2")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _radius;

    [Token(Token = "0x40002E3")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _radiusFalloff;

    [Token(Token = "0x60003A7")]
    [Address(RVA = "0x71AC60", Offset = "0x719660", VA = "0x18071AC60")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A7 token=0x60003A7 RVA=0x71AC60");
    }

    [Token(Token = "0x60003A8")]
    [Address(RVA = "0x71B1D0", Offset = "0x719BD0", VA = "0x18071B1D0")]
    public DesaturateEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A8 token=0x60003A8 RVA=0x71B1D0");
    }

    [Token(Token = "0x60003A9")]
    [Address(RVA = "0x71B230", Offset = "0x719C30", VA = "0x18071B230")]
    static DesaturateEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060003A9 token=0x60003A9 RVA=0x71B230");
    }
}
