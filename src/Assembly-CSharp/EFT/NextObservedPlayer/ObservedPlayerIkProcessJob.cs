// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002AF9")]
[BurstCompile]
public struct ObservedPlayerIkProcessJob : IJobParallelFor
{
    [Token(Token = "0x400ED52")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<float3> MarkerPositions;

    [Token(Token = "0x400ED53")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<quaternion> MarkerRotations;

    [Token(Token = "0x400ED54")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public NativeArray<float3> GripReferencePositions;

    [Token(Token = "0x400ED55")]
    [FieldOffset(Offset = "0x30")]
    [ReadOnly]
    public NativeArray<float3> TargetPositions;

    [Token(Token = "0x400ED56")]
    [FieldOffset(Offset = "0x40")]
    [ReadOnly]
    public NativeArray<quaternion> TargetRotations;

    [Token(Token = "0x400ED57")]
    [FieldOffset(Offset = "0x50")]
    [ReadOnly]
    public NativeArray<byte> MarkerValid;

    [Token(Token = "0x400ED58")]
    [FieldOffset(Offset = "0x60")]
    [ReadOnly]
    public NativeArray<byte> GripReferenceValid;

    [Token(Token = "0x400ED59")]
    [FieldOffset(Offset = "0x70")]
    [ReadOnly]
    public NativeArray<byte> TargetValid;

    [Token(Token = "0x400ED5A")]
    [FieldOffset(Offset = "0x80")]
    [ReadOnly]
    public NativeArray<byte> LimbActive;

    [Token(Token = "0x400ED5B")]
    [FieldOffset(Offset = "0x90")]
    [ReadOnly]
    public NativeArray<float> DistanceToCamera;

    [Token(Token = "0x400ED5C")]
    [FieldOffset(Offset = "0xA0")]
    public float GripCullDistance;

    [Token(Token = "0x400ED5D")]
    [FieldOffset(Offset = "0xA4")]
    public float HandAnimationBlendThreshold;

    [Token(Token = "0x400ED5E")]
    [FieldOffset(Offset = "0xA8")]
    [ReadOnly]
    public NativeArray<byte> InteractionTargetValid;

    [Token(Token = "0x400ED5F")]
    [FieldOffset(Offset = "0xB8")]
    [ReadOnly]
    public NativeArray<float3> InteractionTargetPosition;

    [Token(Token = "0x400ED60")]
    [FieldOffset(Offset = "0xC8")]
    [ReadOnly]
    public NativeArray<quaternion> InteractionTargetRotation;

    [Token(Token = "0x400ED61")]
    [FieldOffset(Offset = "0xD8")]
    [ReadOnly]
    public NativeArray<float> InteractionTargetBlend;

    [Token(Token = "0x400ED62")]
    [FieldOffset(Offset = "0xE8")]
    [WriteOnly]
    public NativeArray<float3> ResultPositions;

    [Token(Token = "0x400ED63")]
    [FieldOffset(Offset = "0xF8")]
    [WriteOnly]
    public NativeArray<quaternion> ResultRotations;

    [Token(Token = "0x400ED64")]
    [FieldOffset(Offset = "0x108")]
    [WriteOnly]
    public NativeArray<float> ResultGripWeights;

    [Token(Token = "0x400ED65")]
    [FieldOffset(Offset = "0x118")]
    [WriteOnly]
    public NativeArray<byte> ShouldSetGripWeight;

    [Token(Token = "0x400ED66")]
    [FieldOffset(Offset = "0x128")]
    [WriteOnly]
    public NativeArray<byte> ResultValid;

    [Token(Token = "0x6010C5D")]
    [Address(RVA = "0xFBB470", Offset = "0xFB9E70", VA = "0x180FBB470", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C5D token=0x6010C5D RVA=0xFBB470");
    }
}
