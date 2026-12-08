// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x20009C5")]
public class DoubleExponentiallySmoothedMovingAverage
{
    [Token(Token = "0x40038B5")]
    [FieldOffset(Offset = "0x10")]
    public double Alpha;

    [Token(Token = "0x40038B6")]
    [FieldOffset(Offset = "0x18")]
    public double Beta;

    [Token(Token = "0x40038B7")]
    [FieldOffset(Offset = "0x20")]
    private double _average;

    [Token(Token = "0x40038B8")]
    [FieldOffset(Offset = "0x28")]
    private double _b;

    [Token(Token = "0x17000B0E")]
    public double Average
    {
        [Token(Token = "0x6004614")]
        [Address(RVA = "0xD45D90", Offset = "0xD44790", VA = "0x180D45D90")]
        get
        {
            // Reimplemented token=0x06004614 nativeRVA=0xD45D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._average;
        }
    }

    [Token(Token = "0x6004615")]
    [Address(RVA = "0x1DB26A0", Offset = "0x1DB10A0", VA = "0x181DB26A0")]
    public void AddValue(double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004615 token=0x6004615 RVA=0x1DB26A0");
    }

    [Token(Token = "0x6004616")]
    [Address(RVA = "0x1DB26F0", Offset = "0x1DB10F0", VA = "0x181DB26F0")]
    public DoubleExponentiallySmoothedMovingAverage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004616 token=0x6004616 RVA=0x1DB26F0");
    }
}
