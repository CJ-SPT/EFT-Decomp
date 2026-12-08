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

[Token(Token = "0x2002A98")]
[BurstCompile]
public struct ObservedPlayerFullBodySolveJob : IJobParallelFor
{
    [Token(Token = "0x400EB8E")]
    private const float ROOT_OFFSET_MAX = 0.06f;

    [Token(Token = "0x400EB8F")]
    private const float SHOULDER_OFFSET_MAX = 0.025f;

    [Token(Token = "0x400EB90")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<float3> RootPositions;

    [Token(Token = "0x400EB91")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<quaternion> RootRotations;

    [Token(Token = "0x400EB92")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public NativeArray<float3> LeftShoulderPositions;

    [Token(Token = "0x400EB93")]
    [FieldOffset(Offset = "0x30")]
    [ReadOnly]
    public NativeArray<float3> RightShoulderPositions;

    [Token(Token = "0x400EB94")]
    [FieldOffset(Offset = "0x40")]
    [ReadOnly]
    public NativeArray<float3> BodyBonePositions;

    [Token(Token = "0x400EB95")]
    [FieldOffset(Offset = "0x50")]
    [ReadOnly]
    public NativeArray<float3> BodyEffectorTargets;

    [Token(Token = "0x400EB96")]
    [FieldOffset(Offset = "0x60")]
    [ReadOnly]
    public NativeArray<float> BodyEffectorWeights;

    [Token(Token = "0x400EB97")]
    [FieldOffset(Offset = "0x70")]
    [ReadOnly]
    public NativeArray<float> SolverWeights;

    [Token(Token = "0x400EB98")]
    [FieldOffset(Offset = "0x80")]
    [ReadOnly]
    public NativeArray<float> SpineStiffness;

    [Token(Token = "0x400EB99")]
    [FieldOffset(Offset = "0x90")]
    [ReadOnly]
    public NativeArray<float> PullBodyHorizontal;

    [Token(Token = "0x400EB9A")]
    [FieldOffset(Offset = "0xA0")]
    [ReadOnly]
    public NativeArray<float> PullBodyVertical;

    [Token(Token = "0x400EB9B")]
    [FieldOffset(Offset = "0xB0")]
    [WriteOnly]
    public NativeArray<float3> RootOffsets;

    [Token(Token = "0x400EB9C")]
    [FieldOffset(Offset = "0xC0")]
    [WriteOnly]
    public NativeArray<float3> LeftShoulderOffsets;

    [Token(Token = "0x400EB9D")]
    [FieldOffset(Offset = "0xD0")]
    [WriteOnly]
    public NativeArray<float3> RightShoulderOffsets;

    [Token(Token = "0x400EB9E")]
    [FieldOffset(Offset = "0xE0")]
    [WriteOnly]
    public NativeArray<byte> ResultValid;

    [Token(Token = "0x6010AA6")]
    [Address(RVA = "0xF87BF0", Offset = "0xF865F0", VA = "0x180F87BF0", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AA6 token=0x6010AA6 RVA=0xF87BF0");
    }
}
