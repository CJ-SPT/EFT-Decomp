// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace UnityDiagnostics;

[Token(Token = "0x2001419")]
public class IncrementalMeasurer
{
    [Token(Token = "0x4007A73")]
    [FieldOffset(Offset = "0x10")]
    public readonly string GroupName;

    [Token(Token = "0x4007A74")]
    [FieldOffset(Offset = "0x18")]
    private int _counter;

    [Token(Token = "0x4007A75")]
    [FieldOffset(Offset = "0x1C")]
    private bool _isActive;

    [Token(Token = "0x4007A76")]
    [FieldOffset(Offset = "0x20")]
    public readonly IMeasureStatistics MeasureStatistics;

    [Token(Token = "0x60082D3")]
    [Address(RVA = "0x2356740", Offset = "0x2355140", VA = "0x182356740")]
    public IncrementalMeasurer(string groupName, IMeasureStatistics measureStatistics)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082D3 token=0x60082D3 RVA=0x2356740");
    }

    [Token(Token = "0x60082D4")]
    [Address(RVA = "0x23567F0", Offset = "0x23551F0", VA = "0x1823567F0")]
    public void StartCounting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082D4 token=0x60082D4 RVA=0x23567F0");
    }

    [Token(Token = "0x60082D5")]
    [Address(RVA = "0x2356800", Offset = "0x2355200", VA = "0x182356800")]
    public void Increment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082D5 token=0x60082D5 RVA=0x2356800");
    }

    [Token(Token = "0x60082D6")]
    [Address(RVA = "0x2356810", Offset = "0x2355210", VA = "0x182356810")]
    public void StopCounting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082D6 token=0x60082D6 RVA=0x2356810");
    }
}
