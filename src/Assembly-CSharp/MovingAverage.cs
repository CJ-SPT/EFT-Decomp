// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x20009C3")]
public class MovingAverage
{
    [Token(Token = "0x40038AE")]
    [FieldOffset(Offset = "0x10")]
    private readonly int _bufferSize;

    [Token(Token = "0x40038AF")]
    [FieldOffset(Offset = "0x18")]
    private readonly double _bufferSizeDouble;

    [Token(Token = "0x40038B0")]
    [FieldOffset(Offset = "0x20")]
    private int _counter;

    [Token(Token = "0x40038B1")]
    [FieldOffset(Offset = "0x28")]
    private readonly double[] _buffer;

    [Token(Token = "0x40038B2")]
    [FieldOffset(Offset = "0x30")]
    private double _average;

    [Token(Token = "0x17000B0B")]
    public int BufferSize
    {
        [Token(Token = "0x600460C")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x0600460C nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bufferSize;
        }
    }

    [Token(Token = "0x17000B0C")]
    public double Average
    {
        [Token(Token = "0x600460D")]
        [Address(RVA = "0x829800", Offset = "0x828200", VA = "0x180829800")]
        get
        {
            // Reimplemented token=0x0600460D nativeRVA=0x829800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._average;
        }
    }

    [Token(Token = "0x600460E")]
    [Address(RVA = "0x1DB24B0", Offset = "0x1DB0EB0", VA = "0x181DB24B0")]
    public MovingAverage(int bufferSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600460E token=0x600460E RVA=0x1DB24B0");
    }

    [Token(Token = "0x600460F")]
    [Address(RVA = "0x1DB2550", Offset = "0x1DB0F50", VA = "0x181DB2550")]
    public void AddValue(double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600460F token=0x600460F RVA=0x1DB2550");
    }

    [Token(Token = "0x6004610")]
    [Address(RVA = "0x1DB25D0", Offset = "0x1DB0FD0", VA = "0x181DB25D0")]
    public void SetAll(double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004610 token=0x6004610 RVA=0x1DB25D0");
    }
}
