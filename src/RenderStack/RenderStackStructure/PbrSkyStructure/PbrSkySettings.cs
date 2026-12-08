// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Token(Token = "0x20001A6")]
public struct PbrSkySettings : IEquatable<PbrSkySettings>
{
    [Token(Token = "0x4000CB3")]
    [FieldOffset(Offset = "0x0")]
    public float ScatteringBrightness;

    [Token(Token = "0x4000CB4")]
    [FieldOffset(Offset = "0x4")]
    public float DayLightIntensity;

    [Token(Token = "0x4000CB5")]
    [FieldOffset(Offset = "0x8")]
    public float NightLightIntensity;

    [Token(Token = "0x4000CB6")]
    [FieldOffset(Offset = "0xC")]
    public float IndoorBlend;

    [Token(Token = "0x4000CB7")]
    [FieldOffset(Offset = "0x10")]
    public Color IndoorColor;

    [Token(Token = "0x4000CB8")]
    [FieldOffset(Offset = "0x20")]
    public PbrSkyOverrides Overrides;

    [Token(Token = "0x6000B8F")]
    [Address(RVA = "0x4B11B70", Offset = "0x4B10570", VA = "0x184B11B70")]
    public PbrSkySettings(PbrSkyProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B8F token=0x6000B8F RVA=0x4B11B70");
    }

    [Token(Token = "0x6000B90")]
    [Address(RVA = "0x4B11E30", Offset = "0x4B10830", VA = "0x184B11E30", Slot = "4")]
    public bool Equals(PbrSkySettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B90 token=0x6000B90 RVA=0x4B11E30");
    }

    [Token(Token = "0x6000B91")]
    [Address(RVA = "0x4B12300", Offset = "0x4B10D00", VA = "0x184B12300")]
    public static void Normalize(ref PbrSkySettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B91 token=0x6000B91 RVA=0x4B12300");
    }
}
