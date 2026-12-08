// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x20009C6")]
public class MovingMaximum
{
    [Token(Token = "0x40038B9")]
    [FieldOffset(Offset = "0x10")]
    private readonly int _bufferSize;

    [Token(Token = "0x40038BA")]
    [FieldOffset(Offset = "0x14")]
    private int _counter;

    [Token(Token = "0x40038BB")]
    [FieldOffset(Offset = "0x18")]
    private readonly double[] _buffer;

    [Token(Token = "0x40038BC")]
    [FieldOffset(Offset = "0x20")]
    private double _previousMax;

    [Token(Token = "0x40038BD")]
    [FieldOffset(Offset = "0x28")]
    private double _max;

    [Token(Token = "0x17000B0F")]
    public int BufferSize
    {
        [Token(Token = "0x6004617")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x06004617 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bufferSize;
        }
    }

    [Token(Token = "0x17000B10")]
    public double Max
    {
        [Token(Token = "0x6004618")]
        [Address(RVA = "0x1064C60", Offset = "0x1063660", VA = "0x181064C60")]
        get
        {
            // Reimplemented token=0x06004618 nativeRVA=0x1064C60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._max;
        }
    }

    [Token(Token = "0x6004619")]
    [Address(RVA = "0x1DB2710", Offset = "0x1DB1110", VA = "0x181DB2710")]
    public MovingMaximum(int bufferSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004619 token=0x6004619 RVA=0x1DB2710");
    }

    [Token(Token = "0x600461A")]
    [Address(RVA = "0x1DB27C0", Offset = "0x1DB11C0", VA = "0x181DB27C0")]
    public void AddValue(double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600461A token=0x600461A RVA=0x1DB27C0");
    }
}
