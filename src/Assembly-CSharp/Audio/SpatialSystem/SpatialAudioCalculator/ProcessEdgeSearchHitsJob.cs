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

[Token(Token = "0x20011BE")]
[BurstCompile]
public struct ProcessEdgeSearchHitsJob : IJob
{
    [Token(Token = "0x4006CBE")]
    private const int SIDE_COUNT = 2;

    [Token(Token = "0x4006CBF")]
    private const float TOO_CLOSE_DISTANCE_SQ_THRESHOLD = 0.001f;

    [Token(Token = "0x4006CC0")]
    private const int RESULT_INDEX = 0;

    [Token(Token = "0x4006CC1")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<RaycastHit> edgeSearchRayHits;

    [Token(Token = "0x4006CC2")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<RaycastCommand> edgeSearchRayCommands;

    [Token(Token = "0x4006CC3")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public NativeArray<EdgeCheckResult> checkResult;

    [Token(Token = "0x4006CC4")]
    [FieldOffset(Offset = "0x30")]
    [ReadOnly]
    public int edgeSearchRayCount;

    [Token(Token = "0x4006CC5")]
    [FieldOffset(Offset = "0x38")]
    public NativeList<float3> candidateEdgePoints;

    [Token(Token = "0x4006CC6")]
    [FieldOffset(Offset = "0x40")]
    public NativeArray<int> candidateCount;

    [Token(Token = "0x6007574")]
    [Address(RVA = "0x2219F10", Offset = "0x2218910", VA = "0x182219F10", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007574 token=0x6007574 RVA=0x2219F10");
    }
}
