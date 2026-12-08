// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D68")]
public static class ClientLoadTimeMetrics
{
    [Token(Token = "0x400AC2F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int OFFLINE_METRICS;

    [Token(Token = "0x400AC30")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int ONLINE_METRICS;

    [Token(Token = "0x400AC31")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int GAME_STARTUP_METRIC;

    [Token(Token = "0x400AC32")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int RAID_LOAD_METRIC;

    [Token(Token = "0x400AC33")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int DEATH_TO_STATS_METRIC;

    [Token(Token = "0x400AC34")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int STATS_TO_MENU_METRIC;

    [Token(Token = "0x400AC35")]
    [FieldOffset(Offset = "0x18")]
    private static Stopwatch _gameStartupStopwatch;

    [Token(Token = "0x400AC36")]
    [FieldOffset(Offset = "0x20")]
    private static Stopwatch _locationLoadStopwatch;

    [Token(Token = "0x400AC37")]
    [FieldOffset(Offset = "0x28")]
    private static Stopwatch _deathToStatisticsStopwatch;

    [Token(Token = "0x400AC38")]
    [FieldOffset(Offset = "0x30")]
    private static Stopwatch _statisticsToMenuStopwatch;

    [Token(Token = "0x400AC39")]
    [FieldOffset(Offset = "0x38")]
    private static bool _lastRaidOffline;

    [Token(Token = "0x400AC3A")]
    [FieldOffset(Offset = "0x40")]
    private static string _raidLocationName;

    [Token(Token = "0x400AC3B")]
    [FieldOffset(Offset = "0x48")]
    private static bool _loadTimeMetricIsPmc;

    [Token(Token = "0x400AC3C")]
    [FieldOffset(Offset = "0x49")]
    private static bool _isEnabled;

    [Token(Token = "0x400AC3D")]
    [FieldOffset(Offset = "0x4A")]
    private static bool _suppressMetricsForTutorialFlow;

    [Token(Token = "0x17001CDC")]
    private static bool CanRecordLoadTimeMetrics
    {
        [Token(Token = "0x600C184")]
        [Address(RVA = "0x970D00", Offset = "0x96F700", VA = "0x180970D00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C184 token=0x600C184 RVA=0x970D00"); }
    }

    [Token(Token = "0x600C179")]
    [Address(RVA = "0x96FEC0", Offset = "0x96E8C0", VA = "0x18096FEC0")]
    public static void EnableMetricsCollection(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C179 token=0x600C179 RVA=0x96FEC0");
    }

    [Token(Token = "0x600C17A")]
    [Address(RVA = "0x96FF20", Offset = "0x96E920", VA = "0x18096FF20")]
    public static void BeginSuppressingForTutorialFlow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C17A token=0x600C17A RVA=0x96FF20");
    }

    [Token(Token = "0x600C17B")]
    [Address(RVA = "0x96FFA0", Offset = "0x96E9A0", VA = "0x18096FFA0")]
    public static void BeginGameStartupToMainMenu()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C17B token=0x600C17B RVA=0x96FFA0");
    }

    [Token(Token = "0x600C17C")]
    [Address(RVA = "0x970080", Offset = "0x96EA80", VA = "0x180970080")]
    public static void OnMainMenuShown(bool interactiveMainMenuForColdBoot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C17C token=0x600C17C RVA=0x970080");
    }

    [Token(Token = "0x600C17D")]
    [Address(RVA = "0x970340", Offset = "0x96ED40", VA = "0x180970340")]
    public static void BeginLocationLoadToRaidStart(bool offlineRaid, string locationName, bool isPmc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C17D token=0x600C17D RVA=0x970340");
    }

    [Token(Token = "0x600C17E")]
    [Address(RVA = "0x9705A0", Offset = "0x96EFA0", VA = "0x1809705A0")]
    public static void EndLocationLoadToRaidStart(bool offlineRaid, bool sendMetrics)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C17E token=0x600C17E RVA=0x9705A0");
    }

    [Token(Token = "0x600C17F")]
    [Address(RVA = "0x970760", Offset = "0x96F160", VA = "0x180970760")]
    public static void BeginDeathToStatisticsLoad(bool offlineRaid, bool isPmc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C17F token=0x600C17F RVA=0x970760");
    }

    [Token(Token = "0x600C180")]
    [Address(RVA = "0x9708A0", Offset = "0x96F2A0", VA = "0x1809708A0")]
    public static void EndDeathToStatisticsLoad(bool offlineRaid, bool isPmc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C180 token=0x600C180 RVA=0x9708A0");
    }

    [Token(Token = "0x600C181")]
    [Address(RVA = "0x970A50", Offset = "0x96F450", VA = "0x180970A50")]
    public static void BeginStatisticsCloseToMainMenu(bool offlineRaid, bool isPmc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C181 token=0x600C181 RVA=0x970A50");
    }

    [Token(Token = "0x600C182")]
    [Address(RVA = "0x970B90", Offset = "0x96F590", VA = "0x180970B90")]
    private static void ResetRaidLoadAndDeathState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C182 token=0x600C182 RVA=0x970B90");
    }

    [Token(Token = "0x600C183")]
    [Address(RVA = "0x970C20", Offset = "0x96F620", VA = "0x180970C20")]
    private static void ResetAllStopWatches()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C183 token=0x600C183 RVA=0x970C20");
    }

    [Token(Token = "0x600C185")]
    [Address(RVA = "0x970D60", Offset = "0x96F760", VA = "0x180970D60")]
    private static void SendLoadMetric(bool offlineRaid, int metricsType, double elapsedSeconds, string locationName, bool isPmc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C185 token=0x600C185 RVA=0x970D60");
    }

    [Token(Token = "0x600C186")]
    [Address(RVA = "0x970F80", Offset = "0x96F980", VA = "0x180970F80")]
    static ClientLoadTimeMetrics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C186 token=0x600C186 RVA=0x970F80");
    }
}
