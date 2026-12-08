// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000F4")]
public static class ProfilerHelper
{
    [Token(Token = "0x20000F5")]
    [Flags]
    public enum EPauseReason : byte
    {
        [Token(Token = "0x4000633")]
        None = 0,

        [Token(Token = "0x4000634")]
        Inventory = 1,

        [Token(Token = "0x4000635")]
        Snapshot = 2,

        [Token(Token = "0x4000636")]
        AltTab = 4,

        [Token(Token = "0x4000637")]
        All = Inventory | Snapshot | AltTab,
    }

    [Token(Token = "0x20000F6")]
    public enum DetectType
    {
        [Token(Token = "0x4000639")]
        Loop,

        [Token(Token = "0x400063A")]
        FixedUpdate,

        [Token(Token = "0x400063B")]
        SingleAVGFixedUpdate,

        [Token(Token = "0x400063C")]
        LoopWithoutFixedUpdate,

        [Token(Token = "0x400063D")]
        LoopWithSingleAVGFixedUpdateOnly,
    }

    [Token(Token = "0x400062E")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static EPauseReason PauseReason__BackingField;

    [Token(Token = "0x400062F")]
    [FieldOffset(Offset = "0x8")]
    private static ProfilerSpikeAnalyzer _profilerSpikeAnalyzer;

    [Token(Token = "0x4000630")]
    [FieldOffset(Offset = "0x10")]
    private static Rigidbody2D _mark;

    [Token(Token = "0x4000631")]
    [FieldOffset(Offset = "0x18")]
    private static readonly Dictionary<string, long> _lastMemoryValues;

    [Token(Token = "0x170001DA")]
    public static EPauseReason PauseReason
    {
        [Token(Token = "0x6000644")]
        [Address(RVA = "0x17057C0", Offset = "0x17041C0", VA = "0x1817057C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000644 token=0x6000644 RVA=0x17057C0"); }
        [Token(Token = "0x6000645")]
        [Address(RVA = "0x1705820", Offset = "0x1704220", VA = "0x181705820")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000645 token=0x6000645 RVA=0x1705820"); }
    }

    [Token(Token = "0x170001DB")]
    public static bool Paused
    {
        [Token(Token = "0x6000646")]
        [Address(RVA = "0x1705880", Offset = "0x1704280", VA = "0x181705880")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000646 token=0x6000646 RVA=0x1705880"); }
    }

    [Token(Token = "0x170001DC")]
    private static ApplicationConfig.ProfilingSettings Settings
    {
        [Token(Token = "0x6000647")]
        [Address(RVA = "0x1705910", Offset = "0x1704310", VA = "0x181705910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000647 token=0x6000647 RVA=0x1705910"); }
    }

    [Token(Token = "0x6000648")]
    [Address(RVA = "0x17059B0", Offset = "0x17043B0", VA = "0x1817059B0")]
    [Conditional("DEBUG")]
    public static void StartSpikeAnalyzer(float triggerTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000648 token=0x6000648 RVA=0x17059B0");
    }

    [Token(Token = "0x6000649")]
    [Address(RVA = "0x1706680", Offset = "0x1705080", VA = "0x181706680")]
    [Conditional("DEBUG")]
    public static void StopSpikeAnalyzer(bool resetPauseState = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000649 token=0x6000649 RVA=0x1706680");
    }

    [Token(Token = "0x600064A")]
    [Address(RVA = "0x1706760", Offset = "0x1705160", VA = "0x181706760")]
    [Conditional("DEBUG")]
    public static void TryStartSpikeAnalyzer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600064A token=0x600064A RVA=0x1706760");
    }

    [Token(Token = "0x600064B")]
    [Address(RVA = "0x17067C0", Offset = "0x17051C0", VA = "0x1817067C0")]
    [Conditional("DEBUG")]
    public static void TryStopSpikeAnalyzer(bool resetPauseState = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600064B token=0x600064B RVA=0x17067C0");
    }

    [Token(Token = "0x600064C")]
    [Address(RVA = "0x1706820", Offset = "0x1705220", VA = "0x181706820")]
    [Conditional("DEBUG")]
    public static void TryPauseSpikeAnalyzer(EPauseReason pauseReason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600064C token=0x600064C RVA=0x1706820");
    }

    [Token(Token = "0x600064D")]
    [Address(RVA = "0x1706970", Offset = "0x1705370", VA = "0x181706970")]
    [Conditional("DEBUG")]
    public static void TryResumeSpikeAnalyzer(EPauseReason pauseReason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600064D token=0x600064D RVA=0x1706970");
    }

    [Token(Token = "0x600064E")]
    [Address(RVA = "0x1706AC0", Offset = "0x17054C0", VA = "0x181706AC0")]
    [Conditional("DEBUG")]
    public static void InitMarks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600064E token=0x600064E RVA=0x1706AC0");
    }

    [Token(Token = "0x600064F")]
    [Address(RVA = "0x1706D60", Offset = "0x1705760", VA = "0x181706D60")]
    [Conditional("DEBUG")]
    public static void MakeMark()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600064F token=0x600064F RVA=0x1706D60");
    }

    [Token(Token = "0x6000650")]
    [Address(RVA = "0x1706E60", Offset = "0x1705860", VA = "0x181706E60")]
    public static void PrintMemoryUsage(bool forceFullCollection = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000650 token=0x6000650 RVA=0x1706E60");
    }

    [Token(Token = "0x6000651")]
    [Address(RVA = "0x1707120", Offset = "0x1705B20", VA = "0x181707120")]
    private static void PrintMemoryValue(string description, long newValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000651 token=0x6000651 RVA=0x1707120");
    }

    [Token(Token = "0x6000652")]
    [Address(RVA = "0x1707540", Offset = "0x1705F40", VA = "0x181707540")]
    static ProfilerHelper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000652 token=0x6000652 RVA=0x1707540");
    }
}
