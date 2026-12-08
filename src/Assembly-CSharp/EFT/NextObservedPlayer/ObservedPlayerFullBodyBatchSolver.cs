// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RootMotion.FinalIK;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A97")]
public static class ObservedPlayerFullBodyBatchSolver
{
    [Token(Token = "0x400EB67")]
    private const int MAX_PLAYERS = 255;

    [Token(Token = "0x400EB68")]
    private const int MAX_SPINE_REACTION_APPLIES = 765;

    [Token(Token = "0x400EB69")]
    [FieldOffset(Offset = "0x0")]
    private static NativeArray<float3> _rootPositions;

    [Token(Token = "0x400EB6A")]
    [FieldOffset(Offset = "0x10")]
    private static NativeArray<quaternion> _rootRotations;

    [Token(Token = "0x400EB6B")]
    [FieldOffset(Offset = "0x20")]
    private static NativeArray<float3> _leftShoulderPositions;

    [Token(Token = "0x400EB6C")]
    [FieldOffset(Offset = "0x30")]
    private static NativeArray<float3> _rightShoulderPositions;

    [Token(Token = "0x400EB6D")]
    [FieldOffset(Offset = "0x40")]
    private static NativeArray<float3> _bodyBonePositions;

    [Token(Token = "0x400EB6E")]
    [FieldOffset(Offset = "0x50")]
    private static NativeArray<float3> _bodyEffectorTargets;

    [Token(Token = "0x400EB6F")]
    [FieldOffset(Offset = "0x60")]
    private static NativeArray<float> _bodyEffectorWeights;

    [Token(Token = "0x400EB70")]
    [FieldOffset(Offset = "0x70")]
    private static NativeArray<float> _solverWeights;

    [Token(Token = "0x400EB71")]
    [FieldOffset(Offset = "0x80")]
    private static NativeArray<float> _spineStiffness;

    [Token(Token = "0x400EB72")]
    [FieldOffset(Offset = "0x90")]
    private static NativeArray<float> _pullBodyHorizontal;

    [Token(Token = "0x400EB73")]
    [FieldOffset(Offset = "0xA0")]
    private static NativeArray<float> _pullBodyVertical;

    [Token(Token = "0x400EB74")]
    [FieldOffset(Offset = "0xB0")]
    private static NativeArray<byte> _suppressBodyPositionApply;

    [Token(Token = "0x400EB75")]
    [FieldOffset(Offset = "0xC0")]
    private static NativeArray<float3> _rootOffsets;

    [Token(Token = "0x400EB76")]
    [FieldOffset(Offset = "0xD0")]
    private static NativeArray<float3> _rootLocalOffsets;

    [Token(Token = "0x400EB77")]
    [FieldOffset(Offset = "0xE0")]
    private static NativeArray<float3> _leftShoulderOffsets;

    [Token(Token = "0x400EB78")]
    [FieldOffset(Offset = "0xF0")]
    private static NativeArray<float3> _rightShoulderOffsets;

    [Token(Token = "0x400EB79")]
    [FieldOffset(Offset = "0x100")]
    private static NativeArray<float3> _leftShoulderLocalOffsets;

    [Token(Token = "0x400EB7A")]
    [FieldOffset(Offset = "0x110")]
    private static NativeArray<float3> _rightShoulderLocalOffsets;

    [Token(Token = "0x400EB7B")]
    [FieldOffset(Offset = "0x120")]
    private static NativeArray<byte> _resultValid;

    [Token(Token = "0x400EB7C")]
    [FieldOffset(Offset = "0x130")]
    private static NativeArray<float3> _applyRootOffsets;

    [Token(Token = "0x400EB7D")]
    [FieldOffset(Offset = "0x140")]
    private static NativeArray<float3> _applyLeftOffsets;

    [Token(Token = "0x400EB7E")]
    [FieldOffset(Offset = "0x150")]
    private static NativeArray<float3> _applyRightOffsets;

    [Token(Token = "0x400EB7F")]
    [FieldOffset(Offset = "0x160")]
    private static NativeArray<float3> _spineEulerDeltas;

    [Token(Token = "0x400EB80")]
    [FieldOffset(Offset = "0x170")]
    private static NativeArray<quaternion> _spineBaselineRotations;

    [Token(Token = "0x400EB81")]
    [FieldOffset(Offset = "0x180")]
    private static TransformAccessArray _applyRootTransforms;

    [Token(Token = "0x400EB82")]
    [FieldOffset(Offset = "0x188")]
    private static TransformAccessArray _applyLeftTransforms;

    [Token(Token = "0x400EB83")]
    [FieldOffset(Offset = "0x190")]
    private static TransformAccessArray _applyRightTransforms;

    [Token(Token = "0x400EB84")]
    [FieldOffset(Offset = "0x198")]
    private static TransformAccessArray _spineReactionTransforms;

    [Token(Token = "0x400EB85")]
    [FieldOffset(Offset = "0x1A0")]
    private static readonly Transform[] _rootTransforms;

    [Token(Token = "0x400EB86")]
    [FieldOffset(Offset = "0x1A8")]
    private static readonly Transform[] _leftShoulderTransforms;

    [Token(Token = "0x400EB87")]
    [FieldOffset(Offset = "0x1B0")]
    private static readonly Transform[] _rightShoulderTransforms;

    [Token(Token = "0x400EB88")]
    [FieldOffset(Offset = "0x1B8")]
    private static readonly Transform[] _spineReactionTransformBuffer;

    [Token(Token = "0x400EB89")]
    [FieldOffset(Offset = "0x1C0")]
    private static readonly int[] _applyIndices;

    [Token(Token = "0x400EB8A")]
    [FieldOffset(Offset = "0x1C8")]
    private static bool _initialized;

    [Token(Token = "0x400EB8B")]
    [FieldOffset(Offset = "0x1CC")]
    private static int _solveStartIndex;

    [Token(Token = "0x400EB8C")]
    [FieldOffset(Offset = "0x1D0")]
    private static int _count;

    [Token(Token = "0x400EB8D")]
    [FieldOffset(Offset = "0x1D4")]
    private static int _spineReactionApplyCount;

    [Token(Token = "0x17002867")]
    public static int RegisteredCount
    {
        [Token(Token = "0x6010A98")]
        [Address(RVA = "0xF840B0", Offset = "0xF82AB0", VA = "0x180F840B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A98 token=0x6010A98 RVA=0xF840B0"); }
    }

    [Token(Token = "0x6010A99")]
    [Address(RVA = "0xF84110", Offset = "0xF82B10", VA = "0x180F84110")]
    public static void BeginFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A99 token=0x6010A99 RVA=0xF84110");
    }

    [Token(Token = "0x6010A9A")]
    [Address(RVA = "0xF841A0", Offset = "0xF82BA0", VA = "0x180F841A0")]
    public static bool Register(FullBodyBipedIK fbbik, out int batchIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A9A token=0x6010A9A RVA=0xF841A0");
    }

    [Token(Token = "0x6010A9B")]
    [Address(RVA = "0xF84250", Offset = "0xF82C50", VA = "0x180F84250")]
    public static bool Register(FullBodyBipedIK fbbik, in ObservedPlayerBodyReactionFrameInput reactionInput, out int batchIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A9B token=0x6010A9B RVA=0xF84250");
    }

    [Token(Token = "0x6010A9C")]
    [Address(RVA = "0xF84BB0", Offset = "0xF835B0", VA = "0x180F84BB0")]
    public static void RegisterSpineReaction(in ObservedPlayerBodyReactionFrameInput reactionInput)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A9C token=0x6010A9C RVA=0xF84BB0");
    }

    [Token(Token = "0x6010A9D")]
    [Address(RVA = "0xF84D20", Offset = "0xF83720", VA = "0x180F84D20")]
    public static void ExecuteFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A9D token=0x6010A9D RVA=0xF84D20");
    }

    [Token(Token = "0x6010A9E")]
    [Address(RVA = "0xF85130", Offset = "0xF83B30", VA = "0x180F85130")]
    public static void ExecuteSpineReactionStage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A9E token=0x6010A9E RVA=0xF85130");
    }

    [Token(Token = "0x6010A9F")]
    [Address(RVA = "0xF851D0", Offset = "0xF83BD0", VA = "0x180F851D0")]
    public static void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A9F token=0x6010A9F RVA=0xF851D0");
    }

    [Token(Token = "0x6010AA0")]
    [Address(RVA = "0xF85910", Offset = "0xF84310", VA = "0x180F85910")]
    private static void TryRegisterSpineEulerTransform(Transform transform, float3 eulerDegrees, quaternion animBaselineLocal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AA0 token=0x6010AA0 RVA=0xF85910");
    }

    [Token(Token = "0x6010AA1")]
    [Address(RVA = "0xF85B30", Offset = "0xF84530", VA = "0x180F85B30")]
    private static void ApplySpineReactionResults()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AA1 token=0x6010AA1 RVA=0xF85B30");
    }

    [Token(Token = "0x6010AA2")]
    [Address(RVA = "0xF85F20", Offset = "0xF84920", VA = "0x180F85F20")]
    private static void ApplyResults()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AA2 token=0x6010AA2 RVA=0xF85F20");
    }

    [Token(Token = "0x6010AA3")]
    [Address(RVA = "0xF86810", Offset = "0xF85210", VA = "0x180F86810")]
    private static void EnsureInitialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AA3 token=0x6010AA3 RVA=0xF86810");
    }

    [Token(Token = "0x6010AA4")]
    [Address(RVA = "0xF87320", Offset = "0xF85D20", VA = "0x180F87320")]
    private static void BuildLocalOffsets(int startIndex, int endIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AA4 token=0x6010AA4 RVA=0xF87320");
    }

    [Token(Token = "0x6010AA5")]
    [Address(RVA = "0xF87910", Offset = "0xF86310", VA = "0x180F87910")]
    static ObservedPlayerFullBodyBatchSolver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010AA5 token=0x6010AA5 RVA=0xF87910");
    }
}
