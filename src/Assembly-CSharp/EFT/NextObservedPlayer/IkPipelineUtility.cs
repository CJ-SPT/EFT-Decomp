// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RootMotion.FinalIK;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B1B")]
internal static class IkPipelineUtility
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6010E7B")]
    [Address(RVA = "0xBE71E0", Offset = "0xBE5BE0", VA = "0x180BE71E0")]
    public static float3 ToFloat3(Vector3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E7B token=0x6010E7B RVA=0xBE71E0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6010E7C")]
    [Address(RVA = "0xFE1070", Offset = "0xFDFA70", VA = "0x180FE1070")]
    public static quaternion ToQuaternion(Quaternion value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E7C token=0x6010E7C RVA=0xFE1070");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6010E7D")]
    [Address(RVA = "0xBE71E0", Offset = "0xBE5BE0", VA = "0x180BE71E0")]
    public static Vector3 ToVector3(float3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E7D token=0x6010E7D RVA=0xBE71E0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6010E7E")]
    [Address(RVA = "0xFE1070", Offset = "0xFDFA70", VA = "0x180FE1070")]
    public static Quaternion ToUnityQuaternion(quaternion value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E7E token=0x6010E7E RVA=0xFE1070");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6010E7F")]
    [Address(RVA = "0xFE1090", Offset = "0xFDFA90", VA = "0x180FE1090")]
    public static void ApplyIkTarget(IKSolverLimb solver, float3 position, quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E7F token=0x6010E7F RVA=0xFE1090");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6010E80")]
    [Address(RVA = "0xFE1100", Offset = "0xFDFB00", VA = "0x180FE1100")]
    public static bool EnsureSolverInitiated(IKSolverLimb solver, Transform root)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E80 token=0x6010E80 RVA=0xFE1100");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6010E81")]
    [Address(RVA = "0xFE1130", Offset = "0xFDFB30", VA = "0x180FE1130")]
    public static bool TryGetLimbBoneTransforms(IKSolverLimb solver, out Transform bone1, out Transform bone2, out Transform bone3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E81 token=0x6010E81 RVA=0xFE1130");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6010E82")]
    public static void DisposeIfCreated<T>(ref NativeArray<T> array)
        where T : struct
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E82 token=0x6010E82 RVA=unavailable");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6010E83")]
    [Address(RVA = "0xFE1490", Offset = "0xFDFE90", VA = "0x180FE1490")]
    public static void DisposeIfCreated(ref TransformAccessArray transforms)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E83 token=0x6010E83 RVA=0xFE1490");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6010E84")]
    [Address(RVA = "0xFE14A0", Offset = "0xFDFEA0", VA = "0x180FE14A0")]
    public static void PrepareTransformAccessArray(ref TransformAccessArray transforms, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E84 token=0x6010E84 RVA=0xFE14A0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6010E85")]
    [Address(RVA = "0xFE1600", Offset = "0xFE0000", VA = "0x180FE1600")]
    public static float3 ClampMagnitude(float3 vector, float maxMagnitude)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010E85 token=0x6010E85 RVA=0xFE1600");
    }
}
