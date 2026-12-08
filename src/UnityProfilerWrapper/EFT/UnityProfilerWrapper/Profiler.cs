// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.UnityProfilerWrapper;

[Token(Token = "0x2000004")]
public static class Profiler
{
    [Token(Token = "0x2000005")]
    public struct Token : IDisposable
    {
        [Token(Token = "0x6000017")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000006")]
    public struct ReleaseToken : IDisposable
    {
        [Token(Token = "0x6000018")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
        public void Dispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000007")]
    private readonly struct Marker
    {
        [Token(Token = "0x4000004")]
        [FieldOffset(Offset = "0x0")]
        public readonly string MarkerName;

        [Token(Token = "0x4000005")]
        [FieldOffset(Offset = "0x8")]
        public readonly string CallerMemberName;

        [Token(Token = "0x6000019")]
        [Address(RVA = "0x6F8190", Offset = "0x6F6B90", VA = "0x1806F8190")]
        public Marker(string markerName, string callerMemberName)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x6F8190");
        }

        [Token(Token = "0x600001A")]
        [Address(RVA = "0x5958440", Offset = "0x5956E40", VA = "0x185958440", Slot = "3")]
        public override string ToString()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x5958440");
        }
    }

    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Stack<Marker> _markers;

    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x8")]
    private static int _currentFrame;

    [Token(Token = "0x17000001")]
    public static bool enabled
    {
        [Token(Token = "0x600000F")]
        [Address(RVA = "0x5520D00", Offset = "0x551F700", VA = "0x185520D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x5520D00"); }
        [Token(Token = "0x6000010")]
        [Address(RVA = "0x5520D50", Offset = "0x551F750", VA = "0x185520D50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x5520D50"); }
    }

    [Token(Token = "0x17000002")]
    private static bool IsMainThread
    {
        [Token(Token = "0x6000015")]
        [Address(RVA = "0x5958250", Offset = "0x5956C50", VA = "0x185958250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x5958250"); }
    }

    [Token(Token = "0x6000003")]
    [Address(RVA = "0x5957710", Offset = "0x5956110", VA = "0x185957710")]
    [Conditional("DEBUG")]
    public static void BeginSampleInMainThread(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=0x5957710");
    }

    [Token(Token = "0x6000004")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("DEBUG")]
    public static void BeginSample(string name, [CallerMemberName] string callerMemberName = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x6C2000");
    }

    [Token(Token = "0x6000005")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public static void ReleaseBeginSample(string name, [CallerMemberName] string callerMemberName = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x6C2000");
    }

    [Token(Token = "0x6000006")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("DEBUG")]
    private static void BeginSampleInternal(string name, string callerMemberName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x6C2000");
    }

    [Token(Token = "0x6000007")]
    [Address(RVA = "0x59577E0", Offset = "0x59561E0", VA = "0x1859577E0")]
    [Conditional("PROFILER_MARKERS_DEBUG")]
    private static void BeginSampleDebug(string name, string callerMemberName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x59577E0");
    }

    [Token(Token = "0x6000008")]
    [Address(RVA = "0x59579E0", Offset = "0x59563E0", VA = "0x1859579E0")]
    [Conditional("DEBUG")]
    public static void EndSampleIsMainThread()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x59579E0");
    }

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("DEBUG")]
    public static void EndSample(bool ignoreInconsistency = false, [CallerMemberName] string callerMemberName = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x6C2000");
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("ENABLE_RELEASE_PROFILER")]
    public static void ReleaseEndSample(bool ignoreInconsistency = false, [CallerMemberName] string callerMemberName = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x6C2000");
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x5957A80", Offset = "0x5956480", VA = "0x185957A80")]
    [Conditional("DEBUG")]
    private static void EndSampleInternal(bool ignoreInconsistency, string callerMemberName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x5957A80");
    }

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x5957AD0", Offset = "0x59564D0", VA = "0x185957AD0")]
    [Conditional("PROFILER_MARKERS_DEBUG")]
    private static void EndSampleDebug(string callerMemberName, bool ignoreInconsistency)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x5957AD0");
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x5957E90", Offset = "0x5956890", VA = "0x185957E90")]
    [Conditional("PROFILER_MARKERS_DEBUG")]
    private static void CheckFrameChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x5957E90");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x5957F90", Offset = "0x5956990", VA = "0x185957F90")]
    [Conditional("PROFILER_MARKERS_DEBUG")]
    private static void OnFrameChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x5957F90");
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("DEBUG")]
    public static void BeginSampleDouble(string name1, string name2, [CallerMemberName] string callerMemberName = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x6C2000");
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    [Conditional("DEBUG")]
    public static void EndSampleDouble([CallerMemberName] string callerMemberName = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x6C2000");
    }

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    public static Token BeginSampleWithToken(string name, [CallerMemberName] string callerMemberName = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x6C3680");
    }

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x5958200", Offset = "0x5956C00", VA = "0x185958200")]
    public static ReleaseToken ReleaseBeginSampleWithToken(string name, [CallerMemberName] string callerMemberName = "")
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x5958200");
    }

    [Token(Token = "0x6000016")]
    [Address(RVA = "0x59582C0", Offset = "0x5956CC0", VA = "0x1859582C0")]
    static Profiler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x59582C0");
    }
}
