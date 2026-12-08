// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B10")]
public static class ObservedPlayerPelvisFootBatchSolver
{
    [Token(Token = "0x400EE55")]
    private const int MAX_PLAYERS = 255;

    [Token(Token = "0x400EE56")]
    private const float KNEE_BEND_WEIGHT = 1f;

    [Token(Token = "0x400EE57")]
    private const float BEND_NORMAL_EPSILON_SQR = 1E-08f;

    [Token(Token = "0x400EE58")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Transform[] _pelvisTransforms;

    [Token(Token = "0x400EE59")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Transform[] _leftThighTransforms;

    [Token(Token = "0x400EE5A")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Transform[] _leftCalfTransforms;

    [Token(Token = "0x400EE5B")]
    [FieldOffset(Offset = "0x18")]
    private static readonly Transform[] _leftFootTransforms;

    [Token(Token = "0x400EE5C")]
    [FieldOffset(Offset = "0x20")]
    private static readonly Transform[] _rightThighTransforms;

    [Token(Token = "0x400EE5D")]
    [FieldOffset(Offset = "0x28")]
    private static readonly Transform[] _rightCalfTransforms;

    [Token(Token = "0x400EE5E")]
    [FieldOffset(Offset = "0x30")]
    private static readonly Transform[] _rightFootTransforms;

    [Token(Token = "0x400EE5F")]
    [FieldOffset(Offset = "0x38")]
    private static NativeArray<float3> _pelvisLocalOffsets;

    [Token(Token = "0x400EE60")]
    [FieldOffset(Offset = "0x48")]
    private static bool _initialized;

    [Token(Token = "0x400EE61")]
    [FieldOffset(Offset = "0x4C")]
    private static int _count;

    [Token(Token = "0x6010D16")]
    [Address(RVA = "0xFCBB30", Offset = "0xFCA530", VA = "0x180FCBB30")]
    public static void BeginFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D16 token=0x6010D16 RVA=0xFCBB30");
    }

    [Token(Token = "0x6010D17")]
    [Address(RVA = "0xFCBD20", Offset = "0xFCA720", VA = "0x180FCBD20")]
    public static void Register(in ObservedPlayerBodyReactionFrameInput reactionInput)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D17 token=0x6010D17 RVA=0xFCBD20");
    }

    [Token(Token = "0x6010D18")]
    [Address(RVA = "0xFCC130", Offset = "0xFCAB30", VA = "0x180FCC130")]
    public static void ExecuteStage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D18 token=0x6010D18 RVA=0xFCC130");
    }

    [Token(Token = "0x6010D19")]
    [Address(RVA = "0xFCCBA0", Offset = "0xFCB5A0", VA = "0x180FCCBA0")]
    public static void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D19 token=0x6010D19 RVA=0xFCCBA0");
    }

    [Token(Token = "0x6010D1A")]
    [Address(RVA = "0xFCCCA0", Offset = "0xFCB6A0", VA = "0x180FCCCA0")]
    private static Vector3 GetBendNormalFromPose(Transform thigh, Transform calf, Transform foot, Transform pelvis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D1A token=0x6010D1A RVA=0xFCCCA0");
    }

    [Token(Token = "0x6010D1B")]
    [Address(RVA = "0xFCD0A0", Offset = "0xFCBAA0", VA = "0x180FCD0A0")]
    private static void EnsureInitialized()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D1B token=0x6010D1B RVA=0xFCD0A0");
    }

    [Token(Token = "0x6010D1C")]
    [Address(RVA = "0xFCD230", Offset = "0xFCBC30", VA = "0x180FCD230")]
    static ObservedPlayerPelvisFootBatchSolver()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D1C token=0x6010D1C RVA=0xFCD230");
    }
}
