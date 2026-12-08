// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000070")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Analog TV")]
public class CC_AnalogTV : CC_Base
{
    [Token(Token = "0x4000173")]
    [FieldOffset(Offset = "0x38")]
    public bool autoPhase;

    [Token(Token = "0x4000174")]
    [FieldOffset(Offset = "0x3C")]
    public float phase;

    [Token(Token = "0x4000175")]
    [FieldOffset(Offset = "0x40")]
    public bool grayscale;

    [Token(Token = "0x4000176")]
    [FieldOffset(Offset = "0x44")]
    [Range(0f, 1f)]
    public float noiseIntensity;

    [Token(Token = "0x4000177")]
    [FieldOffset(Offset = "0x48")]
    [Range(0f, 10f)]
    public float scanlinesIntensity;

    [Token(Token = "0x4000178")]
    [FieldOffset(Offset = "0x4C")]
    [Range(0f, 4096f)]
    public float scanlinesCount;

    [Token(Token = "0x4000179")]
    [FieldOffset(Offset = "0x50")]
    public float scanlinesOffset;

    [Token(Token = "0x400017A")]
    [FieldOffset(Offset = "0x54")]
    [Range(-2f, 2f)]
    public float distortion;

    [Token(Token = "0x400017B")]
    [FieldOffset(Offset = "0x58")]
    [Range(-2f, 2f)]
    public float cubicDistortion;

    [Token(Token = "0x400017C")]
    [FieldOffset(Offset = "0x5C")]
    [Range(0.01f, 2f)]
    public float scale;

    [Token(Token = "0x400017D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _phase;

    [Token(Token = "0x400017E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _noiseIntensity;

    [Token(Token = "0x400017F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _scanlinesIntensity;

    [Token(Token = "0x4000180")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _scanlinesCount;

    [Token(Token = "0x4000181")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _scanlinesOffset;

    [Token(Token = "0x4000182")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _distortion;

    [Token(Token = "0x4000183")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _cubicDistortion;

    [Token(Token = "0x4000184")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _scale;

    [Token(Token = "0x6000318")]
    [Address(RVA = "0x710B90", Offset = "0x70F590", VA = "0x180710B90", Slot = "7")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000318 token=0x6000318 RVA=0x710B90");
    }

    [Token(Token = "0x6000319")]
    [Address(RVA = "0x710C10", Offset = "0x70F610", VA = "0x180710C10", Slot = "8")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000319 token=0x6000319 RVA=0x710C10");
    }

    [Token(Token = "0x600031A")]
    [Address(RVA = "0x710E60", Offset = "0x70F860", VA = "0x180710E60")]
    public CC_AnalogTV()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031A token=0x600031A RVA=0x710E60");
    }

    [Token(Token = "0x600031B")]
    [Address(RVA = "0x710EE0", Offset = "0x70F8E0", VA = "0x180710EE0")]
    static CC_AnalogTV()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600031B token=0x600031B RVA=0x710EE0");
    }
}
