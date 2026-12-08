// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace UnityDiagnostics;

[Token(Token = "0x2001418")]
public interface IMeasureStatistics
{
    [Token(Token = "0x17001344")]
    string Name
    {
        [Token(Token = "0x60082CF")]
        get;
    }

    [Token(Token = "0x17001345")]
    double Average
    {
        [Token(Token = "0x60082D0")]
        get;
    }

    [Token(Token = "0x17001346")]
    double LastValue
    {
        [Token(Token = "0x60082D1")]
        get;
    }

    [Token(Token = "0x60082D2")]
    void AddMeasurement(MeasurementData measurementData);
}
