// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem.SpatialAudioCalculator.Data;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011D3")]
[BurstCompile]
internal struct ProcessAndAggregateJob : IJob
{
    [Token(Token = "0x4006D77")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<RaycastHit> listenerToSourceHits;

    [Token(Token = "0x4006D78")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<RaycastHit> sourceToListenerHits;

    [Token(Token = "0x4006D79")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public NativeArray<float3> rayStartPoints;

    [Token(Token = "0x4006D7A")]
    [FieldOffset(Offset = "0x30")]
    [ReadOnly]
    public float3 ListenerPosition;

    [Token(Token = "0x4006D7B")]
    [FieldOffset(Offset = "0x3C")]
    [ReadOnly]
    public float3 sourcePosition;

    [Token(Token = "0x4006D7C")]
    [FieldOffset(Offset = "0x48")]
    [ReadOnly]
    public float absorptionPerUnit;

    [Token(Token = "0x4006D7D")]
    [FieldOffset(Offset = "0x4C")]
    [ReadOnly]
    public float minEnergyThreshold;

    [Token(Token = "0x4006D7E")]
    [FieldOffset(Offset = "0x50")]
    [ReadOnly]
    public float minThicknessThreshold;

    [Token(Token = "0x4006D7F")]
    [FieldOffset(Offset = "0x54")]
    [ReadOnly]
    public float maxThicknessThreshold;

    [Token(Token = "0x4006D80")]
    [FieldOffset(Offset = "0x58")]
    [ReadOnly]
    public float maxDistance;

    [Token(Token = "0x4006D81")]
    [FieldOffset(Offset = "0x5C")]
    [ReadOnly]
    public int totalRayCount;

    [Token(Token = "0x4006D82")]
    [FieldOffset(Offset = "0x60")]
    [WriteOnly]
    public NativeArray<TransmissionPathResult> aggregatedResultBuffer;

    [Token(Token = "0x600759F")]
    [Address(RVA = "0x2220650", Offset = "0x221F050", VA = "0x182220650", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600759F token=0x600759F RVA=0x2220650");
    }
}
