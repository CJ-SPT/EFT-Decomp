// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Audio.SpatialSystem.SpatialAudioCalculator;

[Token(Token = "0x20011C5")]
[BurstCompile]
public struct FindAndAggregateNextBatchJob : IJob
{
    [Token(Token = "0x4006CFA")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<float> rayMinPathLengths;

    [Token(Token = "0x4006CFB")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<float> rayEnergies;

    [Token(Token = "0x4006CFC")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public NativeList<PathPointInfo> rayPathPointInfos;

    [Token(Token = "0x4006CFD")]
    [FieldOffset(Offset = "0x28")]
    [ReadOnly]
    public NativeArray<byte> rayEndStatuses;

    [Token(Token = "0x4006CFE")]
    [FieldOffset(Offset = "0x38")]
    [ReadOnly]
    public ShortestPathResultData initialBestOverallResult;

    [Token(Token = "0x4006CFF")]
    [FieldOffset(Offset = "0xC8")]
    [ReadOnly]
    public ShortestPathResultData initialBestReflectedResult;

    [Token(Token = "0x4006D00")]
    [FieldOffset(Offset = "0x158")]
    [ReadOnly]
    public NativeArray<RaycastHit> previousStepSphereHits;

    [Token(Token = "0x4006D01")]
    [FieldOffset(Offset = "0x168")]
    [ReadOnly]
    public int directSpherecastCommandIndex;

    [Token(Token = "0x4006D02")]
    [FieldOffset(Offset = "0x16C")]
    [ReadOnly]
    public float3 sourcePosition;

    [Token(Token = "0x4006D03")]
    [FieldOffset(Offset = "0x178")]
    [ReadOnly]
    public float3 listenerPosition;

    [Token(Token = "0x4006D04")]
    [FieldOffset(Offset = "0x184")]
    [ReadOnly]
    public float minReflectionEnergyThreshold;

    [Token(Token = "0x4006D05")]
    [FieldOffset(Offset = "0x188")]
    [ReadOnly]
    public NativeArray<SpherecastCommand> scheduledSpherecastCommands;

    [Token(Token = "0x4006D06")]
    [FieldOffset(Offset = "0x198")]
    [ReadOnly]
    public NativeArray<ReflectionRayState> rayStates;

    [Token(Token = "0x4006D07")]
    [FieldOffset(Offset = "0x1A8")]
    [ReadOnly]
    public int maxCommandBufferSize;

    [Token(Token = "0x4006D08")]
    [FieldOffset(Offset = "0x1B0")]
    [WriteOnly]
    public NativeArray<SpherecastCommand> outputSpherecastCommands;

    [Token(Token = "0x4006D09")]
    [FieldOffset(Offset = "0x1C0")]
    [WriteOnly]
    public NativeArray<int2> outputCommandIndicesMap;

    [Token(Token = "0x4006D0A")]
    [FieldOffset(Offset = "0x1D0")]
    [WriteOnly]
    public NativeArray<BatchProcessingOutput> outputBatchProcessing;

    [Token(Token = "0x6007583")]
    [Address(RVA = "0x221B980", Offset = "0x221A380", VA = "0x18221B980", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007583 token=0x6007583 RVA=0x221B980");
    }
}
