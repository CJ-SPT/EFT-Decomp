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

[Token(Token = "0x20011C7")]
[BurstCompile]
public struct ProcessReflectionHitsJob : IJobParallelFor
{
    [Token(Token = "0x4006D13")]
    private const float MIN_HIT_DISTANCE_THRESHOLD = 0.0001f;

    [Token(Token = "0x4006D14")]
    private const float MIN_DIRECTION_SQRMAGNITUDE = 0.0001f;

    [Token(Token = "0x4006D15")]
    private const float MIN_DOT_PRODUCT_THRESHOLD = 0.001f;

    [Token(Token = "0x4006D16")]
    private const float MIN_CONTINUATION_ENERGY_FACTOR = 0.1f;

    [Token(Token = "0x4006D17")]
    private const int INVALID_COMMAND_INDEX = -1;

    [Token(Token = "0x4006D18")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public float minEnergyAtMaxDistance;

    [Token(Token = "0x4006D19")]
    [FieldOffset(Offset = "0x4")]
    [ReadOnly]
    public float minValidReflectionEnergy;

    [Token(Token = "0x4006D1A")]
    [FieldOffset(Offset = "0x8")]
    [ReadOnly]
    public NativeArray<RaycastHit> previousStepSphereHits;

    [Token(Token = "0x4006D1B")]
    [FieldOffset(Offset = "0x18")]
    public NativeArray<ReflectionRayState> rayStates;

    [Token(Token = "0x4006D1C")]
    [FieldOffset(Offset = "0x28")]
    [ReadOnly]
    public float3 listenerPosition;

    [Token(Token = "0x4006D1D")]
    [FieldOffset(Offset = "0x34")]
    [ReadOnly]
    public int maxReflections;

    [Token(Token = "0x4006D1E")]
    [FieldOffset(Offset = "0x38")]
    [ReadOnly]
    public float rayOffset;

    [Token(Token = "0x4006D1F")]
    [FieldOffset(Offset = "0x3C")]
    [ReadOnly]
    public QueryParameters queryParams;

    [Token(Token = "0x4006D20")]
    [FieldOffset(Offset = "0x4C")]
    [ReadOnly]
    public int maxCommandsInBuffer;

    [Token(Token = "0x4006D21")]
    [FieldOffset(Offset = "0x50")]
    [ReadOnly]
    public float reflectionEnergyLossFactor;

    [Token(Token = "0x4006D22")]
    [FieldOffset(Offset = "0x54")]
    [ReadOnly]
    public float spherecastRadius;

    [Token(Token = "0x4006D23")]
    [FieldOffset(Offset = "0x58")]
    [ReadOnly]
    public float listenerCheckSpherecastRadius;

    [Token(Token = "0x4006D24")]
    [FieldOffset(Offset = "0x60")]
    [NativeDisableParallelForRestriction]
    public NativeArray<SpherecastCommand> nextSpherecastCommands;

    [Token(Token = "0x4006D25")]
    [FieldOffset(Offset = "0x70")]
    [WriteOnly]
    public NativeArray<float> minPathLengths;

    [Token(Token = "0x4006D26")]
    [FieldOffset(Offset = "0x80")]
    [WriteOnly]
    public NativeArray<float> pathEnergies;

    [Token(Token = "0x4006D27")]
    [FieldOffset(Offset = "0x90")]
    [WriteOnly]
    public NativeArray<byte> pathEndStatuses;

    [Token(Token = "0x4006D28")]
    [FieldOffset(Offset = "0xA0")]
    [NativeDisableParallelForRestriction]
    public NativeList<PathPointInfo>.ParallelWriter pathPointInfosWriter;

    [Token(Token = "0x4006D29")]
    [FieldOffset(Offset = "0xA8")]
    [ReadOnly]
    public NativeArray<int2> commandIndices;

    [Token(Token = "0x6007585")]
    [Address(RVA = "0x221C600", Offset = "0x221B000", VA = "0x18221C600", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007585 token=0x6007585 RVA=0x221C600");
    }
}
