// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

namespace Diz.Jobs;

[Token(Token = "0x2000007")]
internal class ContinuationProfiler
{
    [Token(Token = "0x400000A")]
    [FieldOffset(Offset = "0x10")]
    private Dictionary<string, Dictionary<string, SimpleAverage>> _samples;

    [Token(Token = "0x400000B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Stopwatch _stopwatch;

    [Token(Token = "0x400000C")]
    [FieldOffset(Offset = "0x18")]
    private SimpleAverage _currentCounter;

    [Token(Token = "0x400000D")]
    [FieldOffset(Offset = "0x20")]
    public bool Enabled;

    [Token(Token = "0x600000F")]
    [Address(RVA = "0x280C8B0", Offset = "0x280B2B0", VA = "0x18280C8B0")]
    [Conditional("DEBUG")]
    public void BeginSample(string jobId, string jobStageId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x280C8B0");
    }

    [Token(Token = "0x6000010")]
    [Address(RVA = "0x280CB70", Offset = "0x280B570", VA = "0x18280CB70")]
    [Conditional("DEBUG")]
    public void EndSample()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x280CB70");
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x280CCB0", Offset = "0x280B6B0", VA = "0x18280CCB0")]
    private SimpleAverage GetCounter(string jobId, string jobStageId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x280CCB0");
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x280CE60", Offset = "0x280B860", VA = "0x18280CE60")]
    public string GetReport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x280CE60");
    }

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x280CEA0", Offset = "0x280B8A0", VA = "0x18280CEA0")]
    public ContinuationProfiler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x280CEA0");
    }

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x280CF60", Offset = "0x280B960", VA = "0x18280CF60")]
    static ContinuationProfiler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x280CF60");
    }
}
