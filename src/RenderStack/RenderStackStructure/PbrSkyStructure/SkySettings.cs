// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace RenderStackStructure.PbrSkyStructure;

[Token(Token = "0x20001A7")]
public struct SkySettings : IEquatable<SkySettings>
{
    [Token(Token = "0x4000CB9")]
    [FieldOffset(Offset = "0x0")]
    public Cycle Cycle;

    [Token(Token = "0x4000CBA")]
    [FieldOffset(Offset = "0x10")]
    public float Coverage;

    [Token(Token = "0x170004E8")]
    public float Fogginess
    {
        [Token(Token = "0x6000B92")]
        [Address(RVA = "0x4B12410", Offset = "0x4B10E10", VA = "0x184B12410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B92 token=0x6000B92 RVA=0x4B12410"); }
    }

    [Token(Token = "0x6000B93")]
    [Address(RVA = "0x4B12480", Offset = "0x4B10E80", VA = "0x184B12480")]
    public static float FogginessFromCoverage(float coverage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B93 token=0x6000B93 RVA=0x4B12480");
    }

    [Token(Token = "0x6000B94")]
    [Address(RVA = "0x4B124F0", Offset = "0x4B10EF0", VA = "0x184B124F0", Slot = "4")]
    public bool Equals(SkySettings other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B94 token=0x6000B94 RVA=0x4B124F0");
    }

    [Token(Token = "0x6000B95")]
    [Address(RVA = "0x4B12580", Offset = "0x4B10F80", VA = "0x184B12580")]
    public static void Normalize(ref SkySettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B95 token=0x6000B95 RVA=0x4B12580");
    }
}
