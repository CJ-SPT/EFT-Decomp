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

[Token(Token = "0x20011D4")]
[BurstCompile]
internal struct ProcessHitsAndCombineJob : IJobParallelFor
{
    [Token(Token = "0x4006D83")]
    private const float ZERO_THICKNESS = 0f;

    [Token(Token = "0x4006D84")]
    private const float ZERO_ENERGY = 0f;

    [Token(Token = "0x4006D85")]
    private const float FULL_ENERGY = 1f;

    [Token(Token = "0x4006D86")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<RaycastHit> listenerToSourceHits;

    [Token(Token = "0x4006D87")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<RaycastHit> sourceToListenerHits;

    [Token(Token = "0x4006D88")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public float3 ListenerPosition;

    [Token(Token = "0x4006D89")]
    [FieldOffset(Offset = "0x2C")]
    [ReadOnly]
    public float3 sourcePosition;

    [Token(Token = "0x4006D8A")]
    [FieldOffset(Offset = "0x38")]
    [ReadOnly]
    public NativeArray<float3> rayStartPoints;

    [Token(Token = "0x4006D8B")]
    [FieldOffset(Offset = "0x48")]
    [ReadOnly]
    public float absorptionPerUnit;

    [Token(Token = "0x4006D8C")]
    [FieldOffset(Offset = "0x4C")]
    [ReadOnly]
    public float minEnergyThreshold;

    [Token(Token = "0x4006D8D")]
    [FieldOffset(Offset = "0x50")]
    [ReadOnly]
    public float minThicknessThreshold;

    [Token(Token = "0x4006D8E")]
    [FieldOffset(Offset = "0x54")]
    [ReadOnly]
    public float maxThicknessThreshold;

    [Token(Token = "0x4006D8F")]
    [FieldOffset(Offset = "0x58")]
    [ReadOnly]
    public float maxDistance;

    [Token(Token = "0x4006D90")]
    [FieldOffset(Offset = "0x60")]
    [WriteOnly]
    public NativeArray<TransmissionPathResult> pathResults;

    [Token(Token = "0x60075A0")]
    [Address(RVA = "0x2220950", Offset = "0x221F350", VA = "0x182220950")]
    private float CalculateEnergyLoss(float thickness)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075A0 token=0x60075A0 RVA=0x2220950");
    }

    [Token(Token = "0x60075A1")]
    [Address(RVA = "0x22209D0", Offset = "0x221F3D0", VA = "0x1822209D0", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075A1 token=0x60075A1 RVA=0x22209D0");
    }
}
