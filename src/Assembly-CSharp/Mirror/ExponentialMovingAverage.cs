// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Mirror;

[Token(Token = "0x20013C2")]
public struct ExponentialMovingAverage
{
    [Token(Token = "0x40078C2")]
    [FieldOffset(Offset = "0x0")]
    private float alpha;

    [Token(Token = "0x40078C3")]
    [FieldOffset(Offset = "0x4")]
    private bool initialized;

    [Token(Token = "0x40078C4")]
    [FieldOffset(Offset = "0x8")]
    public double Value;

    [Token(Token = "0x40078C5")]
    [FieldOffset(Offset = "0x10")]
    public double Variance;

    [Token(Token = "0x40078C6")]
    [FieldOffset(Offset = "0x18")]
    public double StandardDeviation;

    [Token(Token = "0x6008032")]
    [Address(RVA = "0x232B200", Offset = "0x2329C00", VA = "0x18232B200")]
    public ExponentialMovingAverage(int n)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008032 token=0x6008032 RVA=0x232B200");
    }

    [Token(Token = "0x6008033")]
    [Address(RVA = "0x232B230", Offset = "0x2329C30", VA = "0x18232B230")]
    public void SetAlpha(int n)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008033 token=0x6008033 RVA=0x232B230");
    }

    [Token(Token = "0x6008034")]
    [Address(RVA = "0x232B250", Offset = "0x2329C50", VA = "0x18232B250")]
    public void Add(double newValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008034 token=0x6008034 RVA=0x232B250");
    }
}
