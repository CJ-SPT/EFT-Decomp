// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace UnityDiagnostics;

[Token(Token = "0x200140D")]
public class AvgMeasurer
{
    [Token(Token = "0x4007A21")]
    [FieldOffset(Offset = "0x10")]
    public readonly string GroupName;

    [Token(Token = "0x4007A22")]
    [FieldOffset(Offset = "0x18")]
    public readonly IMeasureStatistics MeasureStatistics;

    [Token(Token = "0x4007A23")]
    [FieldOffset(Offset = "0x20")]
    private double _transitionalSum;

    [Token(Token = "0x4007A24")]
    [FieldOffset(Offset = "0x28")]
    private int _transitionalCount;

    [Token(Token = "0x600825F")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public AvgMeasurer(string name, IMeasureStatistics measureStatistics)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600825F token=0x600825F RVA=0x6FF8D0");
    }

    [Token(Token = "0x6008260")]
    [Address(RVA = "0x234F180", Offset = "0x234DB80", VA = "0x18234F180")]
    public void AddValue(double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008260 token=0x6008260 RVA=0x234F180");
    }

    [Token(Token = "0x6008261")]
    [Address(RVA = "0x234F190", Offset = "0x234DB90", VA = "0x18234F190")]
    public void Commit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008261 token=0x6008261 RVA=0x234F190");
    }
}
