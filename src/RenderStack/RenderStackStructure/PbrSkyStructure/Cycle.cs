// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Serializable]
[Token(Token = "0x2000196")]
public struct Cycle : IEquatable<Cycle>
{
    [Token(Token = "0x4000C36")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private int _year;

    [Token(Token = "0x4000C37")]
    [FieldOffset(Offset = "0x4")]
    [SerializeField]
    [Range(1f, 12f)]
    private int _month;

    [Token(Token = "0x4000C38")]
    [FieldOffset(Offset = "0x8")]
    [SerializeField]
    [Range(1f, 31f)]
    private int _day;

    [Token(Token = "0x4000C39")]
    [FieldOffset(Offset = "0xC")]
    [SerializeField]
    [Range(0f, 24f)]
    private float _hour;

    [Token(Token = "0x170004A1")]
    public int Year
    {
        [Token(Token = "0x6000B13")]
        [Address(RVA = "0xC34760", Offset = "0xC33160", VA = "0x180C34760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B13 token=0x6000B13 RVA=0xC34760"); }
    }

    [Token(Token = "0x170004A2")]
    public int Month
    {
        [Token(Token = "0x6000B14")]
        [Address(RVA = "0x829D20", Offset = "0x828720", VA = "0x180829D20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B14 token=0x6000B14 RVA=0x829D20"); }
    }

    [Token(Token = "0x170004A3")]
    public int Day
    {
        [Token(Token = "0x6000B15")]
        [Address(RVA = "0xAB46F0", Offset = "0xAB30F0", VA = "0x180AB46F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B15 token=0x6000B15 RVA=0xAB46F0"); }
    }

    [Token(Token = "0x170004A4")]
    public float Hour
    {
        [Token(Token = "0x6000B16")]
        [Address(RVA = "0xBE4050", Offset = "0xBE2A50", VA = "0x180BE4050")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B16 token=0x6000B16 RVA=0xBE4050"); }
    }

    [Token(Token = "0x6000B17")]
    [Address(RVA = "0x4B0A340", Offset = "0x4B08D40", VA = "0x184B0A340")]
    public Cycle(float hour, int month, int day, int year)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B17 token=0x6000B17 RVA=0x4B0A340");
    }

    [Token(Token = "0x6000B18")]
    [Address(RVA = "0x4B0A360", Offset = "0x4B08D60", VA = "0x184B0A360", Slot = "4")]
    public bool Equals(Cycle other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B18 token=0x6000B18 RVA=0x4B0A360");
    }

    [Token(Token = "0x6000B19")]
    [Address(RVA = "0x4B0A3B0", Offset = "0x4B08DB0", VA = "0x184B0A3B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B19 token=0x6000B19 RVA=0x4B0A3B0");
    }
}
