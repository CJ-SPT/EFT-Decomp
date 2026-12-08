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

[Token(Token = "0x20011C4")]
[BurstCompile]
public struct AggregateAndPrepareNextBatchJob : IJob
{
    [Token(Token = "0x4006CE9")]
    private const float DISTANCE_TOLERANCE = 0.01f;

    [Token(Token = "0x4006CEA")]
    private const int INVALID_COMMAND_INDEX = -1;

    [Token(Token = "0x4006CEB")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<ShortestPathResultData> findShortestResult;

    [Token(Token = "0x4006CEC")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<RaycastHit> previousStepSphereHits;

    [Token(Token = "0x4006CED")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public int directSpherecastCommandIndex;

    [Token(Token = "0x4006CEE")]
    [FieldOffset(Offset = "0x24")]
    [ReadOnly]
    public float3 sourcePosition;

    [Token(Token = "0x4006CEF")]
    [FieldOffset(Offset = "0x30")]
    [ReadOnly]
    public float3 listenerPosition;

    [Token(Token = "0x4006CF0")]
    [FieldOffset(Offset = "0x3C")]
    [ReadOnly]
    public float MaxDistance;

    [Token(Token = "0x4006CF1")]
    [FieldOffset(Offset = "0x40")]
    [ReadOnly]
    public NativeArray<ReflectionRayState> rayStates;

    [Token(Token = "0x4006CF2")]
    [FieldOffset(Offset = "0x50")]
    [ReadOnly]
    public int maxCommandBufferSize;

    [Token(Token = "0x4006CF3")]
    [FieldOffset(Offset = "0x54")]
    [ReadOnly]
    public float minReflectionEnergyThreshold;

    [Token(Token = "0x4006CF4")]
    [FieldOffset(Offset = "0x58")]
    [ReadOnly]
    public ShortestPathResultData initialBestOverallResult;

    [Token(Token = "0x4006CF5")]
    [FieldOffset(Offset = "0xE8")]
    [ReadOnly]
    public ShortestPathResultData initialBestReflectedResult;

    [Token(Token = "0x4006CF6")]
    [FieldOffset(Offset = "0x178")]
    [ReadOnly]
    public NativeArray<SpherecastCommand> scheduledSpherecastCommands;

    [Token(Token = "0x4006CF7")]
    [FieldOffset(Offset = "0x188")]
    [WriteOnly]
    public NativeArray<SpherecastCommand> outputSpherecastCommands;

    [Token(Token = "0x4006CF8")]
    [FieldOffset(Offset = "0x198")]
    [WriteOnly]
    public NativeArray<int2> outputCommandIndicesMap;

    [Token(Token = "0x4006CF9")]
    [FieldOffset(Offset = "0x1A8")]
    [WriteOnly]
    public NativeArray<BatchProcessingOutput> outputBatchProcessing;

    [Token(Token = "0x6007582")]
    [Address(RVA = "0x221B360", Offset = "0x2219D60", VA = "0x18221B360", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007582 token=0x6007582 RVA=0x221B360");
    }
}
