// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.Weapons;

[Token(Token = "0x20010E9")]
public sealed class ServerTimeProvider : IServerTimeProvider
{
    [Token(Token = "0x20010EA")]
    public sealed class ServerTimeProviderOptions
    {
        [Token(Token = "0x40067EB")]
        [FieldOffset(Offset = "0x10")]
        public double freshnessThresholdSeconds;

        [Token(Token = "0x40067EC")]
        [FieldOffset(Offset = "0x18")]
        public double maxBackwardJumpSeconds;

        [Token(Token = "0x40067ED")]
        [FieldOffset(Offset = "0x20")]
        public double coastAfterStaleSeconds;

        [Token(Token = "0x40067EE")]
        [FieldOffset(Offset = "0x28")]
        public double reconnectDetectionThresholdSeconds;

        [Token(Token = "0x6006F6C")]
        [Address(RVA = "0x21B3B50", Offset = "0x21B2550", VA = "0x1821B3B50")]
        public ServerTimeProviderOptions()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F6C token=0x6006F6C RVA=0x21B3B50");
        }
    }

    [Token(Token = "0x40067E4")]
    public const double NO_SERVER_TIME = -1.0;

    [Token(Token = "0x40067E5")]
    [FieldOffset(Offset = "0x10")]
    private readonly Func<double> _snapshotProvider;

    [Token(Token = "0x40067E6")]
    [FieldOffset(Offset = "0x18")]
    private readonly ServerTimeProviderOptions _options;

    [Token(Token = "0x40067E7")]
    [FieldOffset(Offset = "0x20")]
    private double _lastSnapshotServerTime;

    [Token(Token = "0x40067E8")]
    [FieldOffset(Offset = "0x28")]
    private double _lastSnapshotReceiveRealtime;

    [Token(Token = "0x40067E9")]
    [FieldOffset(Offset = "0x30")]
    private double _lastReturnedEstimate;

    [Token(Token = "0x40067EA")]
    [FieldOffset(Offset = "0x38")]
    private bool _reconnectDetected;

    [Token(Token = "0x6006F65")]
    [Address(RVA = "0x21B33E0", Offset = "0x21B1DE0", VA = "0x1821B33E0")]
    private static bool IsSnapshotValid(double snapshot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F65 token=0x6006F65 RVA=0x21B33E0");
    }

    [Token(Token = "0x6006F66")]
    [Address(RVA = "0x21B3420", Offset = "0x21B1E20", VA = "0x1821B3420")]
    public ServerTimeProvider(Func<double> snapshotProvider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F66 token=0x6006F66 RVA=0x21B3420");
    }

    [Token(Token = "0x6006F67")]
    [Address(RVA = "0x21B35A0", Offset = "0x21B1FA0", VA = "0x1821B35A0")]
    public ServerTimeProvider(Func<double> snapshotProvider, ServerTimeProviderOptions options)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F67 token=0x6006F67 RVA=0x21B35A0");
    }

    [Token(Token = "0x6006F68")]
    [Address(RVA = "0x21B3750", Offset = "0x21B2150", VA = "0x1821B3750", Slot = "4")]
    public double GetCurrentServerTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F68 token=0x6006F68 RVA=0x21B3750");
    }

    [Token(Token = "0x6006F69")]
    [Address(RVA = "0x21B3A00", Offset = "0x21B2400", VA = "0x1821B3A00", Slot = "5")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F69 token=0x6006F69 RVA=0x21B3A00");
    }

    [Token(Token = "0x6006F6A")]
    [Address(RVA = "0x21B3A20", Offset = "0x21B2420", VA = "0x1821B3A20")]
    private double EstimateNow(double nowRealtime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F6A token=0x6006F6A RVA=0x21B3A20");
    }

    [Token(Token = "0x6006F6B")]
    [Address(RVA = "0x21B3A30", Offset = "0x21B2430", VA = "0x1821B3A30")]
    private double GetClampedEstimate(float nowRealtime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F6B token=0x6006F6B RVA=0x21B3A30");
    }
}
