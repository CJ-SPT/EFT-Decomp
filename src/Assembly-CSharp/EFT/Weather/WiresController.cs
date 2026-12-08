// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Serializable]
[Token(Token = "0x2002769")]
public class WiresController
{
    [Token(Token = "0x400DD23")]
    [FieldOffset(Offset = "0x10")]
    public float StrengthMultiplyer;

    [Token(Token = "0x400DD24")]
    [FieldOffset(Offset = "0x14")]
    public float MaxValue;

    [Token(Token = "0x400DD25")]
    [FieldOffset(Offset = "0x18")]
    public float FreqDelta;

    [Token(Token = "0x400DD26")]
    [FieldOffset(Offset = "0x1C")]
    public float WindScale;

    [Token(Token = "0x400DD27")]
    [FieldOffset(Offset = "0x20")]
    public float WindFreq;

    [Token(Token = "0x400DD28")]
    [FieldOffset(Offset = "0x24")]
    public float MaxWinFreq;

    [Token(Token = "0x400DD29")]
    [FieldOffset(Offset = "0x28")]
    public float DetailWindAmp;

    [Token(Token = "0x400DD2A")]
    [FieldOffset(Offset = "0x2C")]
    public float DetailWindScale;

    [Token(Token = "0x400DD2B")]
    [FieldOffset(Offset = "0x30")]
    public float DetailWindFreq;

    [Token(Token = "0x400DD2C")]
    [FieldOffset(Offset = "0x34")]
    public float WiresMaxWindOffsetMultiplier;

    [Token(Token = "0x400DD2D")]
    [FieldOffset(Offset = "0x38")]
    public float WiresMaxWindAmplitudeMultiplier;

    [Token(Token = "0x400DD2E")]
    [FieldOffset(Offset = "0x3C")]
    private Vector2 _windFuncOffsetAndScale;

    [Token(Token = "0x400DD2F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _wireWind;

    [Token(Token = "0x400DD30")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _wireWindFreq;

    [Token(Token = "0x400DD31")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _wireWindScale;

    [Token(Token = "0x400DD32")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _wireDetailWindScale;

    [Token(Token = "0x400DD33")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _wireDetailWindFreq;

    [Token(Token = "0x400DD34")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _wireDetailWindAmp;

    [Token(Token = "0x400DD35")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _funcOffsetAndScale;

    [Token(Token = "0x600F66D")]
    [Address(RVA = "0xE2BFC0", Offset = "0xE2A9C0", VA = "0x180E2BFC0")]
    public void Update(Vector2 wind)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F66D token=0x600F66D RVA=0xE2BFC0");
    }

    [Token(Token = "0x600F66E")]
    [Address(RVA = "0xE2C140", Offset = "0xE2AB40", VA = "0x180E2C140")]
    private void SetShaderValues(Vector3 wind, float magnitudeNormalized, float freqMult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F66E token=0x600F66E RVA=0xE2C140");
    }

    [Token(Token = "0x600F66F")]
    [Address(RVA = "0xE2C500", Offset = "0xE2AF00", VA = "0x180E2C500")]
    public WiresController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F66F token=0x600F66F RVA=0xE2C500");
    }

    [Token(Token = "0x600F670")]
    [Address(RVA = "0xE2C560", Offset = "0xE2AF60", VA = "0x180E2C560")]
    static WiresController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F670 token=0x600F670 RVA=0xE2C560");
    }
}
