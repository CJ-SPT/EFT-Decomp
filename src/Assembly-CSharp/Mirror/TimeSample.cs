// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using Il2CppDummyDll;

namespace Mirror;

[Token(Token = "0x20013C6")]
public struct TimeSample
{
    [Token(Token = "0x40078C9")]
    [FieldOffset(Offset = "0x0")]
    private readonly Stopwatch watch;

    [Token(Token = "0x40078CA")]
    [FieldOffset(Offset = "0x8")]
    private double beginTime;

    [Token(Token = "0x40078CB")]
    [FieldOffset(Offset = "0x10")]
    private ExponentialMovingAverage ema;

    [Token(Token = "0x40078CC")]
    [FieldOffset(Offset = "0x30")]
    public double average;

    [Token(Token = "0x6008041")]
    [Address(RVA = "0x232B4C0", Offset = "0x2329EC0", VA = "0x18232B4C0")]
    public TimeSample(int n)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008041 token=0x6008041 RVA=0x232B4C0");
    }

    [Token(Token = "0x6008042")]
    [Address(RVA = "0x232B610", Offset = "0x232A010", VA = "0x18232B610")]
    public void Begin()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008042 token=0x6008042 RVA=0x232B610");
    }

    [Token(Token = "0x6008043")]
    [Address(RVA = "0x232B690", Offset = "0x232A090", VA = "0x18232B690")]
    public void End()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008043 token=0x6008043 RVA=0x232B690");
    }
}
