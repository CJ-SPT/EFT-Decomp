// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;

[Token(Token = "0x2000009")]
public static class NetMeasurer
{
    [Token(Token = "0x4000013")]
    [FieldOffset(Offset = "0x0")]
    private static AVGValueChangeMeasurer Instance;

    [Token(Token = "0x4000014")]
    [FieldOffset(Offset = "0x8")]
    private static HashSet<string> _beenWritten;

    [Token(Token = "0x6000024")]
    [Address(RVA = "0x49EB920", Offset = "0x49EA320", VA = "0x1849EB920")]
    static NetMeasurer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=0x49EB920");
    }

    [Token(Token = "0x6000025")]
    [Address(RVA = "0x49EBB80", Offset = "0x49EA580", VA = "0x1849EBB80")]
    public static void Init(int avgCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=0x49EBB80");
    }

    [Token(Token = "0x6000026")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("UNITY_EDITOR")]
    public static void StartDiff(string name, double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=0x6C2000");
    }

    [Token(Token = "0x6000027")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("UNITY_EDITOR")]
    public static void FinishDiff(string name, double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=0x6C2000");
    }

    [Token(Token = "0x6000028")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("UNITY_EDITOR")]
    public static void OnFrameEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x6C2000");
    }

    [Token(Token = "0x6000029")]
    [Address(RVA = "0x49EBD10", Offset = "0x49EA710", VA = "0x1849EBD10")]
    public static string AVGStats()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=0x49EBD10");
    }

    [Token(Token = "0x600002A")]
    [Address(RVA = "0x49EBD80", Offset = "0x49EA780", VA = "0x1849EBD80")]
    public static string LastValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0x49EBD80");
    }
}
