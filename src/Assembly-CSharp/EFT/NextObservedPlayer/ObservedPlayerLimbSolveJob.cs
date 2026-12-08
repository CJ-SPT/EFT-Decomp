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

[Token(Token = "0x2002B02")]
[BurstCompile]
public struct ObservedPlayerLimbSolveJob : IJobParallelFor
{
    [Token(Token = "0x400ED9E")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<byte> UseParallelSolver;

    [Token(Token = "0x400ED9F")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<float3> Bone1Positions;

    [Token(Token = "0x400EDA0")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public NativeArray<float3> Bone2Positions;

    [Token(Token = "0x400EDA1")]
    [FieldOffset(Offset = "0x30")]
    [ReadOnly]
    public NativeArray<float3> Bone3Positions;

    [Token(Token = "0x400EDA2")]
    [FieldOffset(Offset = "0x40")]
    [ReadOnly]
    public NativeArray<quaternion> Bone1Rotations;

    [Token(Token = "0x400EDA3")]
    [FieldOffset(Offset = "0x50")]
    [ReadOnly]
    public NativeArray<quaternion> Bone2Rotations;

    [Token(Token = "0x400EDA4")]
    [FieldOffset(Offset = "0x60")]
    [ReadOnly]
    public NativeArray<quaternion> Bone3Rotations;

    [Token(Token = "0x400EDA5")]
    [FieldOffset(Offset = "0x70")]
    [ReadOnly]
    public NativeArray<quaternion> Bone1TargetToLocal;

    [Token(Token = "0x400EDA6")]
    [FieldOffset(Offset = "0x80")]
    [ReadOnly]
    public NativeArray<quaternion> Bone2TargetToLocal;

    [Token(Token = "0x400EDA7")]
    [FieldOffset(Offset = "0x90")]
    [ReadOnly]
    public NativeArray<float3> Bone1DefaultLocalBendNormals;

    [Token(Token = "0x400EDA8")]
    [FieldOffset(Offset = "0xA0")]
    [ReadOnly]
    public NativeArray<float3> Bone2DefaultLocalBendNormals;

    [Token(Token = "0x400EDA9")]
    [FieldOffset(Offset = "0xB0")]
    [ReadOnly]
    public NativeArray<float3> BendNormals;

    [Token(Token = "0x400EDAA")]
    [FieldOffset(Offset = "0xC0")]
    [ReadOnly]
    public NativeArray<float> MaintainRotationWeights;

    [Token(Token = "0x400EDAB")]
    [FieldOffset(Offset = "0xD0")]
    [ReadOnly]
    public NativeArray<quaternion> MaintainRotationReferences;

    [Token(Token = "0x400EDAC")]
    [FieldOffset(Offset = "0xE0")]
    [ReadOnly]
    public NativeArray<float> IkPositionWeights;

    [Token(Token = "0x400EDAD")]
    [FieldOffset(Offset = "0xF0")]
    [ReadOnly]
    public NativeArray<float> IkRotationWeights;

    [Token(Token = "0x400EDAE")]
    [FieldOffset(Offset = "0x100")]
    [ReadOnly]
    public NativeArray<byte> DirectHierarchy;

    [Token(Token = "0x400EDAF")]
    [FieldOffset(Offset = "0x110")]
    [ReadOnly]
    public NativeArray<byte> Bone2ChildOfBone1;

    [Token(Token = "0x400EDB0")]
    [FieldOffset(Offset = "0x120")]
    [ReadOnly]
    public NativeArray<byte> Bone3ChildOfBone1;

    [Token(Token = "0x400EDB1")]
    [FieldOffset(Offset = "0x130")]
    [ReadOnly]
    public NativeArray<byte> Bone3ChildOfBone2;

    [Token(Token = "0x400EDB2")]
    [FieldOffset(Offset = "0x140")]
    [ReadOnly]
    public NativeArray<byte> IkTargetsValid;

    [Token(Token = "0x400EDB3")]
    [FieldOffset(Offset = "0x150")]
    [ReadOnly]
    public NativeArray<float3> IkTargetPositions;

    [Token(Token = "0x400EDB4")]
    [FieldOffset(Offset = "0x160")]
    [ReadOnly]
    public NativeArray<quaternion> IkTargetRotations;

    [Token(Token = "0x400EDB5")]
    [FieldOffset(Offset = "0x170")]
    [WriteOnly]
    public NativeArray<quaternion> ResultBone1Rotations;

    [Token(Token = "0x400EDB6")]
    [FieldOffset(Offset = "0x180")]
    [WriteOnly]
    public NativeArray<quaternion> ResultBone2Rotations;

    [Token(Token = "0x400EDB7")]
    [FieldOffset(Offset = "0x190")]
    [WriteOnly]
    public NativeArray<quaternion> ResultBone3Rotations;

    [Token(Token = "0x400EDB8")]
    [FieldOffset(Offset = "0x1A0")]
    [WriteOnly]
    public NativeArray<byte> ResultValid;

    [Token(Token = "0x6010CC9")]
    [Address(RVA = "0xFBFC90", Offset = "0xFBE690", VA = "0x180FBFC90", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CC9 token=0x6010CC9 RVA=0xFBFC90");
    }

    [Token(Token = "0x6010CCA")]
    [Address(RVA = "0xFC0CE0", Offset = "0xFBF6E0", VA = "0x180FC0CE0")]
    private static float3 SolveBendDirection(
        float3 ikTargetPosition,
        float3 bone1Position,
        float3 bone2Position,
        float3 bone3Position,
        float3 bendNormal
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CCA token=0x6010CCA RVA=0xFC0CE0");
    }
}
