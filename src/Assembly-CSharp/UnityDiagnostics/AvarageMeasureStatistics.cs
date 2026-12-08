// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace UnityDiagnostics;

[Token(Token = "0x200140C")]
public class AvarageMeasureStatistics : IMeasureStatistics
{
    [Token(Token = "0x4007A1E")]
    [FieldOffset(Offset = "0x10")]
    private double _lastValue;

    [Token(Token = "0x4007A1F")]
    [FieldOffset(Offset = "0x18")]
    private readonly AverageDouble _averageDouble;

    [Token(Token = "0x4007A20")]
    [FieldOffset(Offset = "0x20")]
    private readonly string _name;

    [Token(Token = "0x17001326")]
    public string Name
    {
        [Token(Token = "0x600825B")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600825B nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._name;
        }
    }

    [Token(Token = "0x17001327")]
    public double Average
    {
        [Token(Token = "0x600825C")]
        [Address(RVA = "0x234F0E0", Offset = "0x234DAE0", VA = "0x18234F0E0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600825C token=0x600825C RVA=0x234F0E0"); }
    }

    [Token(Token = "0x17001328")]
    public double LastValue
    {
        [Token(Token = "0x600825D")]
        [Address(RVA = "0xD45D50", Offset = "0xD44750", VA = "0x180D45D50", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600825D nativeRVA=0xD45D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastValue;
        }
    }

    [Token(Token = "0x6008259")]
    [Address(RVA = "0x234EF80", Offset = "0x234D980", VA = "0x18234EF80")]
    public AvarageMeasureStatistics(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008259 token=0x6008259 RVA=0x234EF80");
    }

    [Token(Token = "0x600825A")]
    [Address(RVA = "0x234EF90", Offset = "0x234D990", VA = "0x18234EF90")]
    public AvarageMeasureStatistics(string name, int valuesForAverageCalculation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600825A token=0x600825A RVA=0x234EF90");
    }

    [Token(Token = "0x600825E")]
    [Address(RVA = "0x234F130", Offset = "0x234DB30", VA = "0x18234F130", Slot = "7")]
    public void AddMeasurement(MeasurementData measurementData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600825E token=0x600825E RVA=0x234F130");
    }
}
