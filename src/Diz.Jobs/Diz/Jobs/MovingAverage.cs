// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Diz.Jobs;

[Token(Token = "0x2000019")]
public class MovingAverage
{
    [Token(Token = "0x400004C")]
    [FieldOffset(Offset = "0x10")]
    private readonly int _bufferSize;

    [Token(Token = "0x400004D")]
    [FieldOffset(Offset = "0x18")]
    private readonly double _bufferSizeDouble;

    [Token(Token = "0x400004E")]
    [FieldOffset(Offset = "0x20")]
    private int _counter;

    [Token(Token = "0x400004F")]
    [FieldOffset(Offset = "0x28")]
    private readonly double[] _buffer;

    [Token(Token = "0x4000050")]
    [FieldOffset(Offset = "0x30")]
    private double _average;

    [Token(Token = "0x1700001C")]
    public int BufferSize
    {
        [Token(Token = "0x6000076")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000076 token=0x6000076 RVA=0x804E20"); }
    }

    [Token(Token = "0x1700001D")]
    public double Average
    {
        [Token(Token = "0x6000077")]
        [Address(RVA = "0x829800", Offset = "0x828200", VA = "0x180829800")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000077 token=0x6000077 RVA=0x829800"); }
    }

    [Token(Token = "0x6000078")]
    [Address(RVA = "0x2811570", Offset = "0x280FF70", VA = "0x182811570")]
    public MovingAverage(int bufferSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000078 token=0x6000078 RVA=0x2811570");
    }

    [Token(Token = "0x6000079")]
    [Address(RVA = "0x1DB2550", Offset = "0x1DB0F50", VA = "0x181DB2550")]
    public void AddValue(double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000079 token=0x6000079 RVA=0x1DB2550");
    }

    [Token(Token = "0x600007A")]
    [Address(RVA = "0x1DB25D0", Offset = "0x1DB0FD0", VA = "0x181DB25D0")]
    public void SetAll(double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007A token=0x600007A RVA=0x1DB25D0");
    }
}
