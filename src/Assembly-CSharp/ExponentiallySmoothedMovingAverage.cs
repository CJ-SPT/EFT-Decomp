// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x20009C4")]
public class ExponentiallySmoothedMovingAverage
{
    [Token(Token = "0x40038B3")]
    [FieldOffset(Offset = "0x10")]
    public double Alpha;

    [Token(Token = "0x40038B4")]
    [FieldOffset(Offset = "0x18")]
    private double _average;

    [Token(Token = "0x17000B0D")]
    public double Average
    {
        [Token(Token = "0x6004611")]
        [Address(RVA = "0xD45D70", Offset = "0xD44770", VA = "0x180D45D70")]
        get
        {
            // Reimplemented token=0x06004611 nativeRVA=0xD45D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._average;
        }
    }

    [Token(Token = "0x6004612")]
    [Address(RVA = "0x1DB2670", Offset = "0x1DB1070", VA = "0x181DB2670")]
    public void AddValue(double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004612 token=0x6004612 RVA=0x1DB2670");
    }

    [Token(Token = "0x6004613")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ExponentiallySmoothedMovingAverage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004613 token=0x6004613 RVA=0x6C2000");
    }
}
