// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ThermalVisionStructure.Controllers;

[Serializable]
[Token(Token = "0x2000141")]
public class GlitchUtilities
{
    [Token(Token = "0x40009EA")]
    [FieldOffset(Offset = "0x10")]
    public Shader Shader;

    [Token(Token = "0x40009EB")]
    [FieldOffset(Offset = "0x18")]
    public Texture2D DisplacementMap;

    [Token(Token = "0x40009EC")]
    [FieldOffset(Offset = "0x20")]
    [Header("Digital Mistake")]
    [Range(0f, 1f)]
    public float DigitalMistakeIntensity;

    [Token(Token = "0x40009ED")]
    [FieldOffset(Offset = "0x24")]
    [Range(0f, 1f)]
    public float DigitalMistakeFrequency;

    [Token(Token = "0x40009EE")]
    [FieldOffset(Offset = "0x28")]
    [Header("Vertical Flip")]
    [Range(0f, 1f)]
    public float VerticalFlipIntensity;

    [Token(Token = "0x40009EF")]
    [FieldOffset(Offset = "0x2C")]
    [Range(0f, 1f)]
    public float VerticalFlipFrequency;

    [Token(Token = "0x40009F0")]
    [FieldOffset(Offset = "0x30")]
    [Header("Color Switch")]
    [Range(0f, 1f)]
    public float ColorSwitchIntensity;

    [Token(Token = "0x40009F1")]
    [FieldOffset(Offset = "0x34")]
    [Range(0f, 1f)]
    public float ColorSwitchFrequency;

    [Token(Token = "0x40009F2")]
    [FieldOffset(Offset = "0x38")]
    [Header("Vertical Jump")]
    [Range(0f, 1f)]
    public float VerticalJumpCoef;

    [Token(Token = "0x40009F3")]
    [FieldOffset(Offset = "0x3C")]
    [Range(0f, 1f)]
    public float VerticalJumpFrequency;

    [Token(Token = "0x40009F4")]
    [FieldOffset(Offset = "0x40")]
    public float VerticalJumpTimeScale;

    [Token(Token = "0x40009F5")]
    [FieldOffset(Offset = "0x44")]
    [Header("Scan Line Jitter")]
    [Range(0f, 1f)]
    public float ScanLineJitterCoef;

    [Token(Token = "0x40009F6")]
    [FieldOffset(Offset = "0x48")]
    [Range(0f, 1f)]
    public float ScanLineJitterFrequency;

    [Token(Token = "0x40009F7")]
    [FieldOffset(Offset = "0x4C")]
    [Header("Horizontal Shake")]
    [Range(0f, 1f)]
    public float HorizontalShake;

    [Token(Token = "0x40009F8")]
    [FieldOffset(Offset = "0x50")]
    [Range(0f, 1f)]
    public float HorizontalShakeFrequency;

    [Token(Token = "0x40009F9")]
    [FieldOffset(Offset = "0x54")]
    [Header("Color Drift")]
    [Range(0f, 1f)]
    public float ColorDriftCoef;

    [Token(Token = "0x40009FA")]
    [FieldOffset(Offset = "0x58")]
    [Range(0f, 1f)]
    public float ColorDriftFrequency;

    [Token(Token = "0x40009FB")]
    [FieldOffset(Offset = "0x5C")]
    public float MaxColorDrift;

    [Token(Token = "0x60008C0")]
    [Address(RVA = "0x202B5B0", Offset = "0x2029FB0", VA = "0x18202B5B0")]
    public GlitchUtilities()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C0 token=0x60008C0 RVA=0x202B5B0");
    }
}
