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

[Token(Token = "0x20011BD")]
[BurstCompile]
public struct FindEdgeCandidatesJob : IJobParallelFor
{
    [Token(Token = "0x4006CB4")]
    private const int SIDE_COUNT = 2;

    [Token(Token = "0x4006CB5")]
    private const float VERTICAL_DOT_THRESHOLD = 0.99f;

    [Token(Token = "0x4006CB6")]
    private const float MIN_DIRECTION_LENGTH_SQ = 0.001f;

    [Token(Token = "0x4006CB7")]
    private const float TWO_PI = (float)Math.PI * 2f;

    [Token(Token = "0x4006CB8")]
    private const int RESULT_INDEX = 0;

    [Token(Token = "0x4006CB9")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<EdgeCheckResult> checkResult;

    [Token(Token = "0x4006CBA")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public QueryParameters queryParams;

    [Token(Token = "0x4006CBB")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public int edgeSearchRayCount;

    [Token(Token = "0x4006CBC")]
    [FieldOffset(Offset = "0x24")]
    [ReadOnly]
    public float edgeSearchRayLength;

    [Token(Token = "0x4006CBD")]
    [FieldOffset(Offset = "0x28")]
    [WriteOnly]
    [NativeDisableParallelForRestriction]
    public NativeArray<RaycastCommand> edgeSearchRayCommands;

    [Token(Token = "0x6007572")]
    [Address(RVA = "0x2219680", Offset = "0x2218080", VA = "0x182219680")]
    private void GetPerpendicularDirections(float3 forward, out float3 right, out float3 up)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007572 token=0x6007572 RVA=0x2219680");
    }

    [Token(Token = "0x6007573")]
    [Address(RVA = "0x2219B90", Offset = "0x2218590", VA = "0x182219B90", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007573 token=0x6007573 RVA=0x2219B90");
    }
}
