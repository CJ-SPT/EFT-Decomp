// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using Il2CppDummyDll;

namespace UnityDiagnostics;

[Token(Token = "0x200141C")]
public class TimeMeasurer
{
    [Token(Token = "0x4007A7C")]
    [FieldOffset(Offset = "0x10")]
    public readonly string GroupName;

    [Token(Token = "0x4007A7D")]
    [FieldOffset(Offset = "0x18")]
    public readonly IMeasureStatistics MeasureStatistics;

    [Token(Token = "0x4007A7E")]
    [FieldOffset(Offset = "0x20")]
    private readonly Stopwatch _stopwatch;

    [Token(Token = "0x4007A7F")]
    [FieldOffset(Offset = "0x28")]
    private bool _isActive;

    [Token(Token = "0x4007A80")]
    [FieldOffset(Offset = "0x30")]
    private long _elapsedTicks;

    [Token(Token = "0x17001347")]
    public double CurrentMilliseconds
    {
        [Token(Token = "0x60082DA")]
        [Address(RVA = "0x2356A50", Offset = "0x2355450", VA = "0x182356A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082DA token=0x60082DA RVA=0x2356A50"); }
    }

    [Token(Token = "0x60082DB")]
    [Address(RVA = "0x2356AE0", Offset = "0x23554E0", VA = "0x182356AE0")]
    public TimeMeasurer(string name, IMeasureStatistics measureStatistics)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082DB token=0x60082DB RVA=0x2356AE0");
    }

    [Token(Token = "0x60082DC")]
    [Address(RVA = "0x2356C30", Offset = "0x2355630", VA = "0x182356C30")]
    public long GetCurrentElapsedTicks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082DC token=0x60082DC RVA=0x2356C30");
    }

    [Token(Token = "0x60082DD")]
    [Address(RVA = "0x2356C50", Offset = "0x2355650", VA = "0x182356C50")]
    public void StartMeasure()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082DD token=0x60082DD RVA=0x2356C50");
    }

    [Token(Token = "0x60082DE")]
    [Address(RVA = "0x2356CE0", Offset = "0x23556E0", VA = "0x182356CE0")]
    public void StopMeasure(bool summarize = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082DE token=0x60082DE RVA=0x2356CE0");
    }

    [Token(Token = "0x60082DF")]
    [Address(RVA = "0x2356EC0", Offset = "0x23558C0", VA = "0x182356EC0")]
    public void AddMeasurement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082DF token=0x60082DF RVA=0x2356EC0");
    }
}
