// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B1A")]
internal static class IkHotpathPolicy
{
    [Token(Token = "0x4009DE6")]
    private const float ITERATION_DISTANCE_FACTOR = 15f;

    [Token(Token = "0x4009DE7")]
    private const int MIN_ITERATIONS = 0;

    [Token(Token = "0x4009DE8")]
    private const int MAX_ITERATIONS = 2;

    [Token(Token = "0x4009DE9")]
    private const int LOCAL_IK_CULL_DISTANCE = 70;

    [Token(Token = "0x4009DEA")]
    private const int LOCAL_MAX_IK_CULL_DISTANCE = 300;

    [Token(Token = "0x4009DEB")]
    public const int LIMB_GRIP_CULL_DISTANCE = 40;

    [Token(Token = "0x4009DEC")]
    public const float HAND_ANIMATION_BLEND_THRESHOLD = 0.1f;

    [Token(Token = "0x4009DED")]
    public const int SCENE_IK_LIMBS_PER_PLAYER = 2;

    [Token(Token = "0x4009DEE")]
    public const int LOCAL_SCENE_IK_MAX_PLAYERS = 256;

    [Token(Token = "0x4009DEF")]
    public const int OBSERVED_DEFAULT_UPDATE_INTERVAL = 3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x600B1DE")]
    [Address(RVA = "0x824BC0", Offset = "0x8235C0", VA = "0x180824BC0")]
    public static int ResolveFBBIKIterations(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1DE token=0x600B1DE RVA=0x824BC0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x600B1DF")]
    [Address(RVA = "0x824C00", Offset = "0x823600", VA = "0x180824C00")]
    public static bool ResolveQuickFlag(bool currentQuick, float turnOffAt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1DF token=0x600B1DF RVA=0x824C00");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x600B1E0")]
    [Address(RVA = "0x824C70", Offset = "0x823670", VA = "0x180824C70")]
    public static bool ShouldUpdateFBBIKThisFrame(bool quick, int updateInterval)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1E0 token=0x600B1E0 RVA=0x824C70");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x600B1E1")]
    [Address(RVA = "0x824CE0", Offset = "0x8236E0", VA = "0x180824CE0")]
    public static bool ShouldSkipLocalIk(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1E1 token=0x600B1E1 RVA=0x824CE0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x600B1E2")]
    [Address(RVA = "0x824CF0", Offset = "0x8236F0", VA = "0x180824CF0")]
    public static bool ShouldSkipLocalLimbSolve(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1E2 token=0x600B1E2 RVA=0x824CF0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x600B1E3")]
    [Address(RVA = "0x824D00", Offset = "0x823700", VA = "0x180824D00")]
    public static bool ShouldSkipGripAndTwist(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1E3 token=0x600B1E3 RVA=0x824D00");
    }
}
