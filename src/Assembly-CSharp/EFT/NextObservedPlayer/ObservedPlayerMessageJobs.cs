// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Jobs;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B05")]
public static class ObservedPlayerMessageJobs
{
    [Token(Token = "0x2002B06")]
    public struct InterpolationOptions
    {
        [Token(Token = "0x400EDEB")]
        [FieldOffset(Offset = "0x0")]
        public double DynamicAdjustmentTolerance;

        [Token(Token = "0x400EDEC")]
        [FieldOffset(Offset = "0x8")]
        public int DeliveryTimeEmaDuration;

        [Token(Token = "0x400EDED")]
        [FieldOffset(Offset = "0x10")]
        public double CatchupNegativeThreshold;

        [Token(Token = "0x400EDEE")]
        [FieldOffset(Offset = "0x18")]
        public double CatchupPositiveThreshold;

        [Token(Token = "0x400EDEF")]
        [FieldOffset(Offset = "0x20")]
        public double CatchupSpeed;

        [Token(Token = "0x400EDF0")]
        [FieldOffset(Offset = "0x28")]
        public double SlowdownSpeed;

        [Token(Token = "0x400EDF1")]
        [FieldOffset(Offset = "0x30")]
        public double MaxBufferMultiplier;

        [Token(Token = "0x400EDF2")]
        [FieldOffset(Offset = "0x38")]
        public double MaxCatchupSpeed;

        [Token(Token = "0x400EDF3")]
        [FieldOffset(Offset = "0x40")]
        public double BufferMultiplierSmoothing;

        [Token(Token = "0x400EDF4")]
        [FieldOffset(Offset = "0x48")]
        public double TimescaleSmoothing;
    }

    [Token(Token = "0x400EDC7")]
    public const int OBSERVED_PLAYER_SIZE = 255;

    [Token(Token = "0x400EDC8")]
    public const int SNAPSHOT_MESSAGE_SIZE = 64;

    [Token(Token = "0x400EDC9")]
    public const int COMMANDS_MESSAGE_SIZE = 4096;

    [Token(Token = "0x400EDCA")]
    [FieldOffset(Offset = "0x0")]
    public static readonly InterpolationOptions MediumLatencyToleranceInterpolationOptions;

    [Token(Token = "0x400EDCB")]
    [FieldOffset(Offset = "0x50")]
    public static readonly InterpolationOptions DefaultInterpolationOptions;

    [Token(Token = "0x400EDCC")]
    [FieldOffset(Offset = "0xA0")]
    private static NativeArray<JobHandle> _jobHandles;

    [Token(Token = "0x400EDCD")]
    [FieldOffset(Offset = "0xB0")]
    private static bool _initialized;

    [Token(Token = "0x400EDCE")]
    [FieldOffset(Offset = "0xB8")]
    private static NativeArray<ObservedPlayerSnapshotBurst> _snapshotRing;

    [Token(Token = "0x400EDCF")]
    [FieldOffset(Offset = "0xC8")]
    private static NativeArray<int> _snapshotHead;

    [Token(Token = "0x400EDD0")]
    [FieldOffset(Offset = "0xD8")]
    private static NativeArray<int> _snapshotCount;

    [Token(Token = "0x400EDD1")]
    [FieldOffset(Offset = "0xE8")]
    private static NativeArray<double> _localTimeline;

    [Token(Token = "0x400EDD2")]
    [FieldOffset(Offset = "0xF8")]
    private static NativeArray<double> _localTimescale;

    [Token(Token = "0x400EDD3")]
    [FieldOffset(Offset = "0x108")]
    private static NativeArray<double> _bufferTimeMultiplier;

    [Token(Token = "0x400EDD4")]
    [FieldOffset(Offset = "0x118")]
    private static NativeArray<ObservedPlayerBurstEma> _deliveryEma;

    [Token(Token = "0x400EDD5")]
    [FieldOffset(Offset = "0x128")]
    private static NativeArray<ObservedPlayerBurstEma> _driftEma;

    [Token(Token = "0x400EDD6")]
    [FieldOffset(Offset = "0x138")]
    private static NativeArray<ObservedPlayerMovementBurst> _movementOutput;

    [Token(Token = "0x400EDD7")]
    [FieldOffset(Offset = "0x148")]
    private static NativeArray<float> _worldTimeOutput;

    [Token(Token = "0x400EDD8")]
    [FieldOffset(Offset = "0x158")]
    private static NativeArray<byte> _movementValid;

    [Token(Token = "0x400EDD9")]
    [FieldOffset(Offset = "0x168")]
    private static NativeArray<byte> _processMovementMask;

    [Token(Token = "0x400EDDA")]
    [FieldOffset(Offset = "0x178")]
    private static NativeArray<int> _observedPlayersNative;

    [Token(Token = "0x400EDDB")]
    [FieldOffset(Offset = "0x188")]
    private static int _remoteFramerate;

    [Token(Token = "0x400EDDC")]
    [FieldOffset(Offset = "0x18C")]
    private static float _remoteDeltaTime;

    [Token(Token = "0x400EDDD")]
    [FieldOffset(Offset = "0x190")]
    private static double _deliveryEmaAlpha;

    [Token(Token = "0x400EDDE")]
    [FieldOffset(Offset = "0x198")]
    private static double _driftEmaAlpha;

    [Token(Token = "0x400EDDF")]
    [FieldOffset(Offset = "0x1A0")]
    private static double _dynamicAdjustmentTolerance;

    [Token(Token = "0x400EDE0")]
    [FieldOffset(Offset = "0x1A8")]
    private static double _catchupSpeed;

    [Token(Token = "0x400EDE1")]
    [FieldOffset(Offset = "0x1B0")]
    private static double _slowdownSpeed;

    [Token(Token = "0x400EDE2")]
    [FieldOffset(Offset = "0x1B8")]
    private static double _catchupNegativeThreshold;

    [Token(Token = "0x400EDE3")]
    [FieldOffset(Offset = "0x1C0")]
    private static double _catchupPositiveThreshold;

    [Token(Token = "0x400EDE4")]
    [FieldOffset(Offset = "0x1C8")]
    private static double _maxBufferMultiplier;

    [Token(Token = "0x400EDE5")]
    [FieldOffset(Offset = "0x1D0")]
    private static double _maxCatchupSpeed;

    [Token(Token = "0x400EDE6")]
    [FieldOffset(Offset = "0x1D8")]
    private static double _bufferMultiplierSmoothing;

    [Token(Token = "0x400EDE7")]
    [FieldOffset(Offset = "0x1E0")]
    private static double _timescaleSmoothing;

    [Token(Token = "0x400EDE8")]
    [FieldOffset(Offset = "0x1E8")]
    private static InterpolationOptions _interpolationOptions;

    [Token(Token = "0x400EDE9")]
    [FieldOffset(Offset = "0x238")]
    private static int _observedPlayerCount;

    [Token(Token = "0x400EDEA")]
    [FieldOffset(Offset = "0x240")]
    private static readonly int[] _observedPlayers;

    [Token(Token = "0x170028A6")]
    public static NativeArray<ObservedPlayerMovementBurst> MovementOutput
    {
        [Token(Token = "0x6010CCF")]
        [Address(RVA = "0xFC1DE0", Offset = "0xFC07E0", VA = "0x180FC1DE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CCF token=0x6010CCF RVA=0xFC1DE0"); }
    }

    [Token(Token = "0x170028A7")]
    public static NativeArray<float> WorldTimeOutput
    {
        [Token(Token = "0x6010CD0")]
        [Address(RVA = "0xFC1E50", Offset = "0xFC0850", VA = "0x180FC1E50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CD0 token=0x6010CD0 RVA=0xFC1E50"); }
    }

    [Token(Token = "0x170028A8")]
    public static NativeArray<byte> MovementValid
    {
        [Token(Token = "0x6010CD1")]
        [Address(RVA = "0xFC1EC0", Offset = "0xFC08C0", VA = "0x180FC1EC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CD1 token=0x6010CD1 RVA=0xFC1EC0"); }
    }

    [Token(Token = "0x6010CD2")]
    [Address(RVA = "0xFC1F30", Offset = "0xFC0930", VA = "0x180FC1F30")]
    static ObservedPlayerMessageJobs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CD2 token=0x6010CD2 RVA=0xFC1F30");
    }

    [Token(Token = "0x6010CD3")]
    [Address(RVA = "0xFC2240", Offset = "0xFC0C40", VA = "0x180FC2240")]
    private static void RecalculateInterpolationParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CD3 token=0x6010CD3 RVA=0xFC2240");
    }

    [Token(Token = "0x6010CD4")]
    [Address(RVA = "0xFC2640", Offset = "0xFC1040", VA = "0x180FC2640")]
    public static void SetInterpolationOptions(InterpolationOptions options)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CD4 token=0x6010CD4 RVA=0xFC2640");
    }

    [Token(Token = "0x6010CD5")]
    [Address(RVA = "0xFC26E0", Offset = "0xFC10E0", VA = "0x180FC26E0")]
    public static void SetRemoteFramerate(int framerate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CD5 token=0x6010CD5 RVA=0xFC26E0");
    }

    [Token(Token = "0x6010CD6")]
    [Address(RVA = "0xFC2750", Offset = "0xFC1150", VA = "0x180FC2750")]
    public static void ResetPlayer(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CD6 token=0x6010CD6 RVA=0xFC2750");
    }

    [Token(Token = "0x6010CD7")]
    [Address(RVA = "0xFC2910", Offset = "0xFC1310", VA = "0x180FC2910")]
    private static void EnsureInitialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CD7 token=0x6010CD7 RVA=0xFC2910");
    }

    [Token(Token = "0x6010CD8")]
    [Address(RVA = "0xFC3160", Offset = "0xFC1B60", VA = "0x180FC3160")]
    public static void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CD8 token=0x6010CD8 RVA=0xFC3160");
    }

    [Token(Token = "0x6010CD9")]
    [Address(RVA = "0xFC3780", Offset = "0xFC2180", VA = "0x180FC3780")]
    public static JobHandle Run(
        ObservedPlayerControllers observedPlayerControllers,
        int snapshotMessageCount,
        int commandsMessageCount,
        float localDeltaTime
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CD9 token=0x6010CD9 RVA=0xFC3780");
    }
}
