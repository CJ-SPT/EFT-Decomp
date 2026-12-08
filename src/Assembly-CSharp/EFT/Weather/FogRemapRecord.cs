// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Weather;

[Serializable]
[Token(Token = "0x2002752")]
public struct FogRemapRecord
{
    [Token(Token = "0x400DBF7")]
    [FieldOffset(Offset = "0x0")]
    public float Hour;

    [Token(Token = "0x400DBF8")]
    [FieldOffset(Offset = "0x4")]
    public float OriginalFogValue;

    [Token(Token = "0x400DBF9")]
    [FieldOffset(Offset = "0x8")]
    public float NewFogValue;

    [Token(Token = "0x400DBFA")]
    [FieldOffset(Offset = "0xC")]
    public Color ColorMultiplier;

    [Token(Token = "0x400DBFB")]
    [FieldOffset(Offset = "0x1C")]
    public float DensityMultiplier;

    [Token(Token = "0x400DBFC")]
    [FieldOffset(Offset = "0x20")]
    public float DensityPower;

    [Token(Token = "0x400DBFD")]
    [FieldOffset(Offset = "0x24")]
    public float DensityBias;

    [Token(Token = "0x400DBFE")]
    [FieldOffset(Offset = "0x28")]
    public float GreyscaleLerpFactor;

    [Token(Token = "0x400DBFF")]
    [FieldOffset(Offset = "0x2C")]
    public float SlicesDistribution;

    [Token(Token = "0x400DC00")]
    [FieldOffset(Offset = "0x30")]
    public float FogSoftParticleScale;
}
