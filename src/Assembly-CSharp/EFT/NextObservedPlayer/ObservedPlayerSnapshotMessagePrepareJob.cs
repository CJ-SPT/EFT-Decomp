// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Mirror;
using Unity.Collections;
using Unity.Jobs;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B07")]
public struct ObservedPlayerSnapshotMessagePrepareJob : IJob
{
    [Token(Token = "0x400EDF5")]
    private const float TIME_EPSILON = 0.0001f;

    [Token(Token = "0x400EDF6")]
    [FieldOffset(Offset = "0x0")]
    public static int ByteMessageCount;

    [Token(Token = "0x400EDF7")]
    [FieldOffset(Offset = "0x8")]
    public static readonly ArraySegment<byte>[] ByteMessages;

    [Token(Token = "0x400EDF8")]
    [FieldOffset(Offset = "0x10")]
    public static readonly double[] ByteMessageLocalTimes;

    [Token(Token = "0x400EDF9")]
    [FieldOffset(Offset = "0x18")]
    private static readonly NetworkReader _networkReader;

    [Token(Token = "0x400EDFA")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int[] _observedKeyToIndexMap;

    [Token(Token = "0x400EDFB")]
    [FieldOffset(Offset = "0x28")]
    private static uint _lastPacketSequence;

    [Token(Token = "0x400EDFC")]
    [FieldOffset(Offset = "0x2C")]
    private static byte _packetSequenceInitialized;

    [Token(Token = "0x400EDFD")]
    [FieldOffset(Offset = "0x0")]
    public int ObservedPlayerCount;

    [Token(Token = "0x400EDFE")]
    [FieldOffset(Offset = "0x8")]
    [ReadOnly]
    public NativeArray<int> ObservedPlayers;

    [Token(Token = "0x400EDFF")]
    [FieldOffset(Offset = "0x30")]
    public static float WorldTime;

    [Token(Token = "0x400EE00")]
    [FieldOffset(Offset = "0x34")]
    public static uint PacketSequence;

    [Token(Token = "0x400EE01")]
    [FieldOffset(Offset = "0x18")]
    public NativeArray<ObservedPlayerSnapshotBurst> SnapshotRing;

    [Token(Token = "0x400EE02")]
    [FieldOffset(Offset = "0x28")]
    public NativeArray<int> SnapshotHead;

    [Token(Token = "0x400EE03")]
    [FieldOffset(Offset = "0x38")]
    public NativeArray<int> SnapshotCount;

    [Token(Token = "0x400EE04")]
    [FieldOffset(Offset = "0x48")]
    public NativeArray<double> LocalTimeline;

    [Token(Token = "0x400EE05")]
    [FieldOffset(Offset = "0x58")]
    public NativeArray<double> LocalTimescale;

    [Token(Token = "0x400EE06")]
    [FieldOffset(Offset = "0x68")]
    public NativeArray<double> BufferTimeMultiplier;

    [Token(Token = "0x400EE07")]
    [FieldOffset(Offset = "0x78")]
    public NativeArray<ObservedPlayerBurstEma> DeliveryEma;

    [Token(Token = "0x400EE08")]
    [FieldOffset(Offset = "0x88")]
    public NativeArray<ObservedPlayerBurstEma> DriftEma;

    [Token(Token = "0x400EE09")]
    [FieldOffset(Offset = "0x98")]
    public int SnapshotRingCapacity;

    [Token(Token = "0x400EE0A")]
    [FieldOffset(Offset = "0xA0")]
    public double RemoteDeltaTime;

    [Token(Token = "0x400EE0B")]
    [FieldOffset(Offset = "0xA8")]
    public double DeliveryEmaAlpha;

    [Token(Token = "0x400EE0C")]
    [FieldOffset(Offset = "0xB0")]
    public double DriftEmaAlpha;

    [Token(Token = "0x400EE0D")]
    [FieldOffset(Offset = "0xB8")]
    public double DynamicAdjustmentTolerance;

    [Token(Token = "0x400EE0E")]
    [FieldOffset(Offset = "0xC0")]
    public double CatchupSpeed;

    [Token(Token = "0x400EE0F")]
    [FieldOffset(Offset = "0xC8")]
    public double SlowdownSpeed;

    [Token(Token = "0x400EE10")]
    [FieldOffset(Offset = "0xD0")]
    public double CatchupNegativeThreshold;

    [Token(Token = "0x400EE11")]
    [FieldOffset(Offset = "0xD8")]
    public double CatchupPositiveThreshold;

    [Token(Token = "0x400EE12")]
    [FieldOffset(Offset = "0xE0")]
    public double MaxBufferMultiplier;

    [Token(Token = "0x400EE13")]
    [FieldOffset(Offset = "0xE8")]
    public double MaxCatchupSpeed;

    [Token(Token = "0x400EE14")]
    [FieldOffset(Offset = "0xF0")]
    public double BufferMultiplierSmoothing;

    [Token(Token = "0x400EE15")]
    [FieldOffset(Offset = "0xF8")]
    public double TimescaleSmoothing;

    [Token(Token = "0x6010CDA")]
    [Address(RVA = "0xFC48C0", Offset = "0xFC32C0", VA = "0x180FC48C0")]
    public static void ResetStreamState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CDA token=0x6010CDA RVA=0xFC48C0");
    }

    [Token(Token = "0x6010CDB")]
    [Address(RVA = "0xFC4950", Offset = "0xFC3350", VA = "0x180FC4950", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CDB token=0x6010CDB RVA=0xFC4950");
    }

    [Token(Token = "0x6010CDC")]
    [Address(RVA = "0xFC5920", Offset = "0xFC4320", VA = "0x180FC5920")]
    static ObservedPlayerSnapshotMessagePrepareJob()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CDC token=0x6010CDC RVA=0xFC5920");
    }
}
