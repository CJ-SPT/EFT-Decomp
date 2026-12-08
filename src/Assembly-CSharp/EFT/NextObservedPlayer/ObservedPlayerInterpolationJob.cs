// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002AFB")]
[BurstCompile]
public struct ObservedPlayerInterpolationJob : IJobParallelFor
{
    [Token(Token = "0x400ED7C")]
    private const float CURVE_BLEND = 0.2f;

    [Token(Token = "0x400ED7D")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<int> ObservedPlayers;

    [Token(Token = "0x400ED7E")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<ObservedPlayerSnapshotBurst> SnapshotRing;

    [Token(Token = "0x400ED7F")]
    [FieldOffset(Offset = "0x20")]
    [NativeDisableParallelForRestriction]
    public NativeArray<int> SnapshotHead;

    [Token(Token = "0x400ED80")]
    [FieldOffset(Offset = "0x30")]
    [NativeDisableParallelForRestriction]
    public NativeArray<int> SnapshotCount;

    [Token(Token = "0x400ED81")]
    [FieldOffset(Offset = "0x40")]
    [ReadOnly]
    public NativeArray<byte> ProcessMovementMask;

    [Token(Token = "0x400ED82")]
    [FieldOffset(Offset = "0x50")]
    [NativeDisableParallelForRestriction]
    public NativeArray<double> LocalTimeline;

    [Token(Token = "0x400ED83")]
    [FieldOffset(Offset = "0x60")]
    [ReadOnly]
    public NativeArray<double> LocalTimescale;

    [Token(Token = "0x400ED84")]
    [FieldOffset(Offset = "0x70")]
    [ReadOnly]
    public NativeArray<double> BufferTimeMultiplier;

    [Token(Token = "0x400ED85")]
    [FieldOffset(Offset = "0x80")]
    [WriteOnly]
    [NativeDisableParallelForRestriction]
    public NativeArray<ObservedPlayerMovementBurst> MovementOutput;

    [Token(Token = "0x400ED86")]
    [FieldOffset(Offset = "0x90")]
    [WriteOnly]
    [NativeDisableParallelForRestriction]
    public NativeArray<float> WorldTimeOutput;

    [Token(Token = "0x400ED87")]
    [FieldOffset(Offset = "0xA0")]
    [WriteOnly]
    [NativeDisableParallelForRestriction]
    public NativeArray<byte> MovementValid;

    [Token(Token = "0x400ED88")]
    [FieldOffset(Offset = "0xB0")]
    public int SnapshotRingCapacity;

    [Token(Token = "0x400ED89")]
    [FieldOffset(Offset = "0xB4")]
    public float RemoteDeltaTime;

    [Token(Token = "0x400ED8A")]
    [FieldOffset(Offset = "0xB8")]
    public float LocalDeltaTime;

    [Token(Token = "0x6010C8E")]
    [Address(RVA = "0xFBBBB0", Offset = "0xFBA5B0", VA = "0x180FBBBB0")]
    private static float LerpAngleDegrees(float from, float to, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C8E token=0x6010C8E RVA=0xFBBBB0");
    }

    [Token(Token = "0x6010C8F")]
    [Address(RVA = "0xFBBC20", Offset = "0xFBA620", VA = "0x180FBBC20", Slot = "4")]
    public void Execute(int observedIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C8F token=0x6010C8F RVA=0xFBBC20");
    }
}
