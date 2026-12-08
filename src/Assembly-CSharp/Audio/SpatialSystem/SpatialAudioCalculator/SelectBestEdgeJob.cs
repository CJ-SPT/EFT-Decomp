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

[Token(Token = "0x20011C0")]
[BurstCompile]
public struct SelectBestEdgeJob : IJob
{
    [Token(Token = "0x4006CCF")]
    private const int COMMANDS_PER_CANDIDATE = 2;

    [Token(Token = "0x4006CD0")]
    private const float MIN_DISTANCE_SQ_THRESHOLD = 0.0001f;

    [Token(Token = "0x4006CD1")]
    private const float ENERGY_EXPONENT = 1.5f;

    [Token(Token = "0x4006CD2")]
    private const float DOT_OFFSET = 1f;

    [Token(Token = "0x4006CD3")]
    private const float DOT_SCALE = 0.5f;

    [Token(Token = "0x4006CD4")]
    private const int RESULT_INDEX = 0;

    [Token(Token = "0x4006CD5")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<RaycastHit> validationRayHits;

    [Token(Token = "0x4006CD6")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<RaycastCommand> validationRayCommands;

    [Token(Token = "0x4006CD7")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public NativeList<float3> candidateEdgePoints;

    [Token(Token = "0x4006CD8")]
    [FieldOffset(Offset = "0x28")]
    [ReadOnly]
    public NativeArray<int> candidateCount;

    [Token(Token = "0x4006CD9")]
    [FieldOffset(Offset = "0x38")]
    [ReadOnly]
    public float3 sourcePos;

    [Token(Token = "0x4006CDA")]
    [FieldOffset(Offset = "0x44")]
    [ReadOnly]
    public float3 listenerPos;

    [Token(Token = "0x4006CDB")]
    [FieldOffset(Offset = "0x50")]
    [ReadOnly]
    public NativeArray<EdgeCheckResult> checkResult;

    [Token(Token = "0x4006CDC")]
    [FieldOffset(Offset = "0x60")]
    [ReadOnly]
    public float maxDiffractionPathFactor;

    [Token(Token = "0x4006CDD")]
    [FieldOffset(Offset = "0x68")]
    [WriteOnly]
    public NativeArray<DiffractionPathResult> result;

    [Token(Token = "0x6007576")]
    [Address(RVA = "0x221A5E0", Offset = "0x2218FE0", VA = "0x18221A5E0")]
    private float CalculateEnergyFactor(float3 edgePoint, float3 source, float3 listener)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007576 token=0x6007576 RVA=0x221A5E0");
    }

    [Token(Token = "0x6007577")]
    [Address(RVA = "0x221A860", Offset = "0x2219260", VA = "0x18221A860", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007577 token=0x6007577 RVA=0x221A860");
    }
}
