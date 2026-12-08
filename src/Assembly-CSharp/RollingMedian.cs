// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x20009CD")]
public class RollingMedian
{
    [Token(Token = "0x40038CE")]
    [FieldOffset(Offset = "0x10")]
    private int bufferSize;

    [Token(Token = "0x40038CF")]
    [FieldOffset(Offset = "0x14")]
    private int bufferCount;

    [Token(Token = "0x40038D0")]
    [FieldOffset(Offset = "0x18")]
    private int counter;

    [Token(Token = "0x40038D1")]
    [FieldOffset(Offset = "0x20")]
    private float[] buffer;

    [Token(Token = "0x40038D2")]
    [FieldOffset(Offset = "0x28")]
    private float[] sortedBuffer;

    [Token(Token = "0x40038D3")]
    [FieldOffset(Offset = "0x30")]
    private bool _dirty;

    [Token(Token = "0x40038D4")]
    [FieldOffset(Offset = "0x34")]
    private float cachedAvarage;

    [Token(Token = "0x17000B16")]
    public float Median
    {
        [Token(Token = "0x6004630")]
        [Address(RVA = "0x1DB3590", Offset = "0x1DB1F90", VA = "0x181DB3590")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004630 token=0x6004630 RVA=0x1DB3590"); }
    }

    [Token(Token = "0x17000B17")]
    public float Avarage
    {
        [Token(Token = "0x6004631")]
        [Address(RVA = "0x1DB37C0", Offset = "0x1DB21C0", VA = "0x181DB37C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004631 token=0x6004631 RVA=0x1DB37C0"); }
    }

    [Token(Token = "0x6004632")]
    [Address(RVA = "0x1DB3840", Offset = "0x1DB2240", VA = "0x181DB3840")]
    public RollingMedian(int bufferSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004632 token=0x6004632 RVA=0x1DB3840");
    }

    [Token(Token = "0x6004633")]
    [Address(RVA = "0x1DB3960", Offset = "0x1DB2360", VA = "0x181DB3960")]
    public void AddValue(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004633 token=0x6004633 RVA=0x1DB3960");
    }
}
