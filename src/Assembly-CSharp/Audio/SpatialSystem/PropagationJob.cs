// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001162")]
[BurstCompile(OptimizeFor = OptimizeFor.Performance, FloatMode = FloatMode.Fast)]
internal struct PropagationJob : IJobParallelFor
{
    [Token(Token = "0x4006A91")]
    private const float MIN_VECTOR_MAGNITUDE = 0.05f;

    [Token(Token = "0x4006A92")]
    private const byte ENDPOINT_NODES_COUNT = 2;

    [Token(Token = "0x4006A93")]
    private const float MIN_DISTANCE_THRESHOLD = 1E-06f;

    [Token(Token = "0x4006A94")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public float minPortalCostPercent;

    [Token(Token = "0x4006A95")]
    [FieldOffset(Offset = "0x4")]
    [ReadOnly]
    public float diffractionExponent;

    [Token(Token = "0x4006A96")]
    [FieldOffset(Offset = "0x8")]
    [ReadOnly]
    public float distanceWeight;

    [Token(Token = "0x4006A97")]
    [FieldOffset(Offset = "0xC")]
    [ReadOnly]
    public float heightExponent;

    [Token(Token = "0x4006A98")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public float segmentHeightWeightUp;

    [Token(Token = "0x4006A99")]
    [FieldOffset(Offset = "0x14")]
    [ReadOnly]
    public float segmentHeightWeightDown;

    [Token(Token = "0x4006A9A")]
    [FieldOffset(Offset = "0x18")]
    [ReadOnly]
    public float absoluteHeightWeight;

    [Token(Token = "0x4006A9B")]
    [FieldOffset(Offset = "0x1C")]
    [ReadOnly]
    public float typicalRoomHeight;

    [Token(Token = "0x4006A9C")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public float maxSegmentLength;

    [Token(Token = "0x4006A9D")]
    [FieldOffset(Offset = "0x28")]
    [ReadOnly]
    public NativeArray<AudioRouteData> RoutesData;

    [Token(Token = "0x4006A9E")]
    [FieldOffset(Offset = "0x38")]
    [ReadOnly]
    public NativeArray<int> RoutePortalIndices;

    [Token(Token = "0x4006A9F")]
    [FieldOffset(Offset = "0x48")]
    [ReadOnly]
    public NativeList<RoomPair.AudioPortalData> StaticPortalData;

    [Token(Token = "0x4006AA0")]
    [FieldOffset(Offset = "0x50")]
    [NativeDisableParallelForRestriction]
    public NativeArray<AudioNode> RouteNodes;

    [Token(Token = "0x4006AA1")]
    [FieldOffset(Offset = "0x60")]
    [NativeDisableParallelForRestriction]
    public NativeArray<float> LowestCosts;

    [Token(Token = "0x4006AA2")]
    [FieldOffset(Offset = "0x70")]
    [NativeDisableParallelForRestriction]
    public NativeArray<float> LowestDistances;

    [Token(Token = "0x4006AA3")]
    [FieldOffset(Offset = "0x80")]
    [ReadOnly]
    public float3 SourcePosition;

    [Token(Token = "0x4006AA4")]
    [FieldOffset(Offset = "0x8C")]
    [ReadOnly]
    public float3 ListenerPosition;

    [Token(Token = "0x60072B4")]
    [Address(RVA = "0x21EA970", Offset = "0x21E9370", VA = "0x1821EA970", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072B4 token=0x60072B4 RVA=0x21EA970");
    }

    [Token(Token = "0x60072B5")]
    [Address(RVA = "0x21EADE0", Offset = "0x21E97E0", VA = "0x1821EADE0")]
    private float3 ComputeClosestPointOnPortal(in RoomPair.AudioPortalData portal, float3 entryPoint, float3 exitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072B5 token=0x60072B5 RVA=0x21EADE0");
    }

    [Token(Token = "0x60072B6")]
    [Address(RVA = "0x21EB170", Offset = "0x21E9B70", VA = "0x1821EB170")]
    private void GetRouteCostAndDistance(int nodeStartIndex, int nodesCount, out float cost, out float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072B6 token=0x60072B6 RVA=0x21EB170");
    }

    [Token(Token = "0x60072B7")]
    [Address(RVA = "0x21EBBF0", Offset = "0x21EA5F0", VA = "0x1821EBBF0")]
    private float LerpTraversalCostByDistance(float3 startPoint, AudioNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072B7 token=0x60072B7 RVA=0x21EBBF0");
    }
}
