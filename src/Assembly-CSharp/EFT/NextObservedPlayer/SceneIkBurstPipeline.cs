// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B17")]
internal static class SceneIkBurstPipeline
{
    [Token(Token = "0x2002B18")]
    internal struct IkProcessBatchData
    {
        [Token(Token = "0x400EF0C")]
        [FieldOffset(Offset = "0x0")]
        public NativeArray<float3> MarkerPositions;

        [Token(Token = "0x400EF0D")]
        [FieldOffset(Offset = "0x10")]
        public NativeArray<quaternion> MarkerRotations;

        [Token(Token = "0x400EF0E")]
        [FieldOffset(Offset = "0x20")]
        public NativeArray<float3> GripReferencePositions;

        [Token(Token = "0x400EF0F")]
        [FieldOffset(Offset = "0x30")]
        public NativeArray<float3> TargetPositions;

        [Token(Token = "0x400EF10")]
        [FieldOffset(Offset = "0x40")]
        public NativeArray<quaternion> TargetRotations;

        [Token(Token = "0x400EF11")]
        [FieldOffset(Offset = "0x50")]
        public NativeArray<byte> MarkerValid;

        [Token(Token = "0x400EF12")]
        [FieldOffset(Offset = "0x60")]
        public NativeArray<byte> GripReferenceValid;

        [Token(Token = "0x400EF13")]
        [FieldOffset(Offset = "0x70")]
        public NativeArray<byte> TargetValid;

        [Token(Token = "0x400EF14")]
        [FieldOffset(Offset = "0x80")]
        public NativeArray<byte> LimbActive;

        [Token(Token = "0x400EF15")]
        [FieldOffset(Offset = "0x90")]
        public NativeArray<float> DistanceToCamera;

        [Token(Token = "0x400EF16")]
        [FieldOffset(Offset = "0xA0")]
        public NativeArray<byte> InteractionTargetValid;

        [Token(Token = "0x400EF17")]
        [FieldOffset(Offset = "0xB0")]
        public NativeArray<float3> InteractionTargetPosition;

        [Token(Token = "0x400EF18")]
        [FieldOffset(Offset = "0xC0")]
        public NativeArray<quaternion> InteractionTargetRotation;

        [Token(Token = "0x400EF19")]
        [FieldOffset(Offset = "0xD0")]
        public NativeArray<float> InteractionTargetBlend;

        [Token(Token = "0x400EF1A")]
        [FieldOffset(Offset = "0xE0")]
        public NativeArray<float3> ResultPositions;

        [Token(Token = "0x400EF1B")]
        [FieldOffset(Offset = "0xF0")]
        public NativeArray<quaternion> ResultRotations;

        [Token(Token = "0x400EF1C")]
        [FieldOffset(Offset = "0x100")]
        public NativeArray<float> ResultGripWeights;

        [Token(Token = "0x400EF1D")]
        [FieldOffset(Offset = "0x110")]
        public NativeArray<byte> ShouldSetGripWeight;

        [Token(Token = "0x400EF1E")]
        [FieldOffset(Offset = "0x120")]
        public NativeArray<byte> ResultValid;
    }

    [Token(Token = "0x2002B19")]
    internal struct LimbSolveBatchData
    {
        [Token(Token = "0x400EF1F")]
        [FieldOffset(Offset = "0x0")]
        public NativeArray<byte> UseParallelSolver;

        [Token(Token = "0x400EF20")]
        [FieldOffset(Offset = "0x10")]
        public NativeArray<float3> Bone1Positions;

        [Token(Token = "0x400EF21")]
        [FieldOffset(Offset = "0x20")]
        public NativeArray<float3> Bone2Positions;

        [Token(Token = "0x400EF22")]
        [FieldOffset(Offset = "0x30")]
        public NativeArray<float3> Bone3Positions;

        [Token(Token = "0x400EF23")]
        [FieldOffset(Offset = "0x40")]
        public NativeArray<quaternion> Bone1Rotations;

        [Token(Token = "0x400EF24")]
        [FieldOffset(Offset = "0x50")]
        public NativeArray<quaternion> Bone2Rotations;

        [Token(Token = "0x400EF25")]
        [FieldOffset(Offset = "0x60")]
        public NativeArray<quaternion> Bone3Rotations;

        [Token(Token = "0x400EF26")]
        [FieldOffset(Offset = "0x70")]
        public NativeArray<quaternion> Bone1TargetToLocal;

        [Token(Token = "0x400EF27")]
        [FieldOffset(Offset = "0x80")]
        public NativeArray<quaternion> Bone2TargetToLocal;

        [Token(Token = "0x400EF28")]
        [FieldOffset(Offset = "0x90")]
        public NativeArray<float3> Bone1DefaultLocalBendNormals;

        [Token(Token = "0x400EF29")]
        [FieldOffset(Offset = "0xA0")]
        public NativeArray<float3> Bone2DefaultLocalBendNormals;

        [Token(Token = "0x400EF2A")]
        [FieldOffset(Offset = "0xB0")]
        public NativeArray<float3> BendNormals;

        [Token(Token = "0x400EF2B")]
        [FieldOffset(Offset = "0xC0")]
        public NativeArray<float> MaintainRotationWeights;

        [Token(Token = "0x400EF2C")]
        [FieldOffset(Offset = "0xD0")]
        public NativeArray<quaternion> MaintainRotationReferences;

        [Token(Token = "0x400EF2D")]
        [FieldOffset(Offset = "0xE0")]
        public NativeArray<float> IkPositionWeights;

        [Token(Token = "0x400EF2E")]
        [FieldOffset(Offset = "0xF0")]
        public NativeArray<float> IkRotationWeights;

        [Token(Token = "0x400EF2F")]
        [FieldOffset(Offset = "0x100")]
        public NativeArray<byte> DirectHierarchy;

        [Token(Token = "0x400EF30")]
        [FieldOffset(Offset = "0x110")]
        public NativeArray<byte> Bone2ChildOfBone1;

        [Token(Token = "0x400EF31")]
        [FieldOffset(Offset = "0x120")]
        public NativeArray<byte> Bone3ChildOfBone1;

        [Token(Token = "0x400EF32")]
        [FieldOffset(Offset = "0x130")]
        public NativeArray<byte> Bone3ChildOfBone2;

        [Token(Token = "0x400EF33")]
        [FieldOffset(Offset = "0x140")]
        public NativeArray<byte> IkTargetsValid;

        [Token(Token = "0x400EF34")]
        [FieldOffset(Offset = "0x150")]
        public NativeArray<float3> IkTargetPositions;

        [Token(Token = "0x400EF35")]
        [FieldOffset(Offset = "0x160")]
        public NativeArray<quaternion> IkTargetRotations;

        [Token(Token = "0x400EF36")]
        [FieldOffset(Offset = "0x170")]
        public NativeArray<quaternion> ResultBone1Rotations;

        [Token(Token = "0x400EF37")]
        [FieldOffset(Offset = "0x180")]
        public NativeArray<quaternion> ResultBone2Rotations;

        [Token(Token = "0x400EF38")]
        [FieldOffset(Offset = "0x190")]
        public NativeArray<quaternion> ResultBone3Rotations;

        [Token(Token = "0x400EF39")]
        [FieldOffset(Offset = "0x1A0")]
        public NativeArray<byte> ResultValid;
    }

    [Token(Token = "0x2002B1A")]
    internal struct LimbApplyBatchData
    {
        [Token(Token = "0x400EF3A")]
        [FieldOffset(Offset = "0x0")]
        public NativeArray<byte> SolvedValid;

        [Token(Token = "0x400EF3B")]
        [FieldOffset(Offset = "0x10")]
        public NativeArray<quaternion> SolvedBone1Rotations;

        [Token(Token = "0x400EF3C")]
        [FieldOffset(Offset = "0x20")]
        public NativeArray<quaternion> SolvedBone2Rotations;

        [Token(Token = "0x400EF3D")]
        [FieldOffset(Offset = "0x30")]
        public NativeArray<quaternion> SolvedBone3Rotations;

        [Token(Token = "0x400EF3E")]
        [FieldOffset(Offset = "0x40")]
        public Transform[] Bone1Transforms;

        [Token(Token = "0x400EF3F")]
        [FieldOffset(Offset = "0x48")]
        public Transform[] Bone2Transforms;

        [Token(Token = "0x400EF40")]
        [FieldOffset(Offset = "0x50")]
        public Transform[] Bone3Transforms;

        [Token(Token = "0x400EF41")]
        [FieldOffset(Offset = "0x58")]
        public int[] ApplyEntryIndices;

        [Token(Token = "0x400EF42")]
        [FieldOffset(Offset = "0x60")]
        public NativeArray<quaternion> ApplyRotations1;

        [Token(Token = "0x400EF43")]
        [FieldOffset(Offset = "0x70")]
        public NativeArray<quaternion> ApplyRotations2;

        [Token(Token = "0x400EF44")]
        [FieldOffset(Offset = "0x80")]
        public NativeArray<quaternion> ApplyRotations3;

        [Token(Token = "0x400EF45")]
        [FieldOffset(Offset = "0x90")]
        public TransformAccessArray ApplyTransforms1;

        [Token(Token = "0x400EF46")]
        [FieldOffset(Offset = "0x98")]
        public TransformAccessArray ApplyTransforms2;

        [Token(Token = "0x400EF47")]
        [FieldOffset(Offset = "0xA0")]
        public TransformAccessArray ApplyTransforms3;
    }

    [Token(Token = "0x6010E78")]
    [Address(RVA = "0xFE0280", Offset = "0xFDEC80", VA = "0x180FE0280")]
    public static void RunIkProcess(ref IkProcessBatchData data, int entryCount, float gripCullDistance, float handAnimationBlendThreshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E78 token=0x6010E78 RVA=0xFE0280");
    }

    [Token(Token = "0x6010E79")]
    [Address(RVA = "0xFE05D0", Offset = "0xFDEFD0", VA = "0x180FE05D0")]
    public static void RunLimbSolve(ref LimbSolveBatchData data, int entryCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E79 token=0x6010E79 RVA=0xFE05D0");
    }

    [Token(Token = "0x6010E7A")]
    [Address(RVA = "0xFE0970", Offset = "0xFDF370", VA = "0x180FE0970")]
    public static void ApplySolvedLimbRotations(ref LimbApplyBatchData data, int entryCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E7A token=0x6010E7A RVA=0xFE0970");
    }
}
