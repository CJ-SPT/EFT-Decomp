// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x200000C")]
public sealed class SimpleProfiler
{
    [Token(Token = "0x200000D")]
    public readonly struct Token : IDisposable
    {
        [Token(Token = "0x400001F")]
        [FieldOffset(Offset = "0x0")]
        private readonly SimpleProfiler _simpleProfiler;

        [Token(Token = "0x4000020")]
        [FieldOffset(Offset = "0x8")]
        private readonly ValueChangeMeasurer.Counter _counter;

        [Token(Token = "0x6000043")]
        [Address(RVA = "0x6F8190", Offset = "0x6F6B90", VA = "0x1806F8190")]
        public Token(SimpleProfiler simpleProfiler, ValueChangeMeasurer.Counter counter)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000043 token=0x6000043 RVA=0x6F8190");
        }

        [Token(Token = "0x6000044")]
        [Address(RVA = "0x49ED3B0", Offset = "0x49EBDB0", VA = "0x1849ED3B0", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000044 token=0x6000044 RVA=0x49ED3B0");
        }
    }

    [Token(Token = "0x200000E")]
    public struct SampleReport
    {
        [Token(Token = "0x4000021")]
        [FieldOffset(Offset = "0x0")]
        public string name;

        [Token(Token = "0x4000022")]
        [FieldOffset(Offset = "0x8")]
        public double value;

        [Token(Token = "0x6000045")]
        [Address(RVA = "0x27C8B90", Offset = "0x27C7590", VA = "0x1827C8B90")]
        public SampleReport(string name, double value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=0x27C8B90");
        }
    }

    [Token(Token = "0x400001A")]
    [FieldOffset(Offset = "0x10")]
    private readonly Stopwatch _stopwatch;

    [Token(Token = "0x400001B")]
    [FieldOffset(Offset = "0x18")]
    private readonly StringBuilder _stringBuilder;

    [Token(Token = "0x400001C")]
    [FieldOffset(Offset = "0x20")]
    private readonly ValueChangeMeasurer _measurer;

    [Token(Token = "0x400001D")]
    [FieldOffset(Offset = "0x28")]
    private ValueChangeMeasurer.Counter _currentCounter;

    [Token(Token = "0x400001E")]
    [FieldOffset(Offset = "0x30")]
    private bool _hasSamples;

    [Token(Token = "0x6000035")]
    [Address(RVA = "0x49EC580", Offset = "0x49EAF80", VA = "0x1849EC580")]
    public SimpleProfiler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=0x49EC580");
    }

    [Token(Token = "0x6000036")]
    [Address(RVA = "0x49EC790", Offset = "0x49EB190", VA = "0x1849EC790")]
    private static double TickToMs(double ticks)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=0x49EC790");
    }

    [Token(Token = "0x6000037")]
    [Address(RVA = "0x49EC810", Offset = "0x49EB210", VA = "0x1849EC810")]
    private double GetTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=0x49EC810");
    }

    [Token(Token = "0x6000038")]
    [Address(RVA = "0x49EC840", Offset = "0x49EB240", VA = "0x1849EC840")]
    private ValueChangeMeasurer.Counter BeginSampleInternal(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=0x49EC840");
    }

    [Token(Token = "0x6000039")]
    [Address(RVA = "0x49EC900", Offset = "0x49EB300", VA = "0x1849EC900")]
    private void EndSampleInternal(ValueChangeMeasurer.Counter counter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=0x49EC900");
    }

    [Token(Token = "0x600003A")]
    [Address(RVA = "0x49ECB70", Offset = "0x49EB570", VA = "0x1849ECB70")]
    public void BeginSample(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=0x49ECB70");
    }

    [Token(Token = "0x600003B")]
    [Address(RVA = "0x49ECB80", Offset = "0x49EB580", VA = "0x1849ECB80")]
    public Token BeginSampleWithToken(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=0x49ECB80");
    }

    [Token(Token = "0x600003C")]
    [Address(RVA = "0x49ECBD0", Offset = "0x49EB5D0", VA = "0x1849ECBD0")]
    public void EndSample(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=0x49ECBD0");
    }

    [Token(Token = "0x600003D")]
    [Address(RVA = "0x49ECC10", Offset = "0x49EB610", VA = "0x1849ECC10")]
    public void EndSample()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=0x49ECC10");
    }

    [Token(Token = "0x600003E")]
    [Address(RVA = "0x49ECC90", Offset = "0x49EB690", VA = "0x1849ECC90")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=0x49ECC90");
    }

    [Token(Token = "0x600003F")]
    [Address(RVA = "0x49ECD20", Offset = "0x49EB720", VA = "0x1849ECD20")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003F token=0x600003F RVA=0x49ECD20");
    }

    [Token(Token = "0x6000040")]
    [Address(RVA = "0x49ECDA0", Offset = "0x49EB7A0", VA = "0x1849ECDA0")]
    public string GetStringReport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000040 token=0x6000040 RVA=0x49ECDA0");
    }

    [Token(Token = "0x6000041")]
    [Address(RVA = "0x49ED0C0", Offset = "0x49EBAC0", VA = "0x1849ED0C0")]
    public void PrintReport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000041 token=0x6000041 RVA=0x49ED0C0");
    }

    [Token(Token = "0x6000042")]
    [Address(RVA = "0x49ED120", Offset = "0x49EBB20", VA = "0x1849ED120")]
    [CanBeNull]
    public List<SampleReport> GetSamples(bool fullSampleName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000042 token=0x6000042 RVA=0x49ED120");
    }
}
