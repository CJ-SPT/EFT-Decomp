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

[Token(Token = "0x20011C1")]
[BurstCompile]
public struct ValidateCandidatesJob : IJobParallelFor
{
    [Token(Token = "0x4006CDE")]
    private const int COMMANDS_PER_CANDIDATE = 2;

    [Token(Token = "0x4006CDF")]
    private const int SECONDARY_COMMAND_OFFSET = 1;

    [Token(Token = "0x4006CE0")]
    private const int RESULT_INDEX = 0;

    [Token(Token = "0x4006CE1")]
    private const float MIN_RAY_LENGTH = 0f;

    [Token(Token = "0x4006CE2")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeList<float3> candidateEdgePoints;

    [Token(Token = "0x4006CE3")]
    [FieldOffset(Offset = "0x8")]
    [ReadOnly]
    public float3 sourcePos;

    [Token(Token = "0x4006CE4")]
    [FieldOffset(Offset = "0x14")]
    [ReadOnly]
    public float3 listenerPos;

    [Token(Token = "0x4006CE5")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public QueryParameters queryParams;

    [Token(Token = "0x4006CE6")]
    [FieldOffset(Offset = "0x30")]
    [ReadOnly]
    public float edgeValidationRayOffset;

    [Token(Token = "0x4006CE7")]
    [FieldOffset(Offset = "0x38")]
    [ReadOnly]
    public NativeArray<int> candidateCount;

    [Token(Token = "0x4006CE8")]
    [FieldOffset(Offset = "0x48")]
    [WriteOnly]
    [NativeDisableParallelForRestriction]
    public NativeArray<RaycastCommand> validationRayCommands;

    [Token(Token = "0x6007578")]
    [Address(RVA = "0x221AEC0", Offset = "0x22198C0", VA = "0x18221AEC0", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007578 token=0x6007578 RVA=0x221AEC0");
    }
}
