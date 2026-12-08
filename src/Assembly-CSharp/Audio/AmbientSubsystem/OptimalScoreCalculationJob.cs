// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem.Data;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001272")]
[BurstCompile]
internal struct OptimalScoreCalculationJob : IJobParallelFor
{
    [Token(Token = "0x4007049")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public int currentIndoorRoomID;

    [Token(Token = "0x400704A")]
    [FieldOffset(Offset = "0x4")]
    [ReadOnly]
    public float listenerHeightWeight;

    [Token(Token = "0x400704B")]
    [FieldOffset(Offset = "0x8")]
    [ReadOnly]
    public float depthCalculationMult;

    [Token(Token = "0x400704C")]
    [FieldOffset(Offset = "0xC")]
    [ReadOnly]
    public float connectedRoomPenalty;

    [Token(Token = "0x400704D")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public float neighborRoomPenalty;

    [Token(Token = "0x400704E")]
    [FieldOffset(Offset = "0x14")]
    [ReadOnly]
    public Vector3 listenerPosition;

    [Token(Token = "0x400704F")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public NativeArray<PortalData> portalsData;

    [Token(Token = "0x4007050")]
    [FieldOffset(Offset = "0x30")]
    [ReadOnly]
    public NativeArray<float> distancesToListener;

    [Token(Token = "0x4007051")]
    [FieldOffset(Offset = "0x40")]
    [WriteOnly]
    public NativeArray<PortalCalculatedData> calculatedPortalData;

    [Token(Token = "0x4007052")]
    [FieldOffset(Offset = "0x50")]
    [ReadOnly]
    public NativeArray<short> indoorRoomsIDs;

    [Token(Token = "0x4007053")]
    [FieldOffset(Offset = "0x60")]
    [ReadOnly]
    public NativeArray<short> neighborRoomIDs;

    [Token(Token = "0x4007054")]
    [FieldOffset(Offset = "0x70")]
    [ReadOnly]
    public bool ignoreDistanceRatio;

    [Token(Token = "0x60078C0")]
    [Address(RVA = "0x224C200", Offset = "0x224AC00", VA = "0x18224C200", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078C0 token=0x60078C0 RVA=0x224C200");
    }

    [Token(Token = "0x60078C1")]
    [Address(RVA = "0x224C690", Offset = "0x224B090", VA = "0x18224C690")]
    private static bool IsPortalStateValid(byte state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078C1 token=0x60078C1 RVA=0x224C690");
    }

    [Token(Token = "0x60078C2")]
    [Address(RVA = "0x224C6A0", Offset = "0x224B0A0", VA = "0x18224C6A0")]
    private static bool IsPortalInRange(float distanceToPortal, float depth, float depthMult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078C2 token=0x60078C2 RVA=0x224C6A0");
    }
}
