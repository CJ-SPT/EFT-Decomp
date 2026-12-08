// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem.Utils;

[Token(Token = "0x20011AC")]
public static class SoundOcclusionUtils
{
    [Token(Token = "0x4006C43")]
    public const float LOWER_OCCLUSION_FREQUENCY = 450f;

    [Token(Token = "0x4006C44")]
    public const float UPPER_OCCLUSION_FREQUENCY = 700f;

    [Token(Token = "0x4006C45")]
    public const float WALL_OCCLUSION_FREQUENCY = 1600f;

    [Token(Token = "0x4006C46")]
    public const float FULL_OCCLUSION_FREQUENCY = 0f;

    [Token(Token = "0x4006C47")]
    public const float DEFAULT_OCCLUSION_FREQUENCY = 5000f;

    [Token(Token = "0x4006C48")]
    private const float MIN_OCCLUSION_EFFECT_THRESHOLD = 0.55f;

    [Token(Token = "0x170011E0")]
    public static int HighPolyOcclusionMask
    {
        [Token(Token = "0x6007523")]
        [Address(RVA = "0x2215180", Offset = "0x2213B80", VA = "0x182215180")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007523 token=0x6007523 RVA=0x2215180"); }
    }

    [Token(Token = "0x170011E1")]
    public static int LowPolyOcclusionMask
    {
        [Token(Token = "0x6007524")]
        [Address(RVA = "0x2215220", Offset = "0x2213C20", VA = "0x182215220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007524 token=0x6007524 RVA=0x2215220"); }
    }

    [Token(Token = "0x6007525")]
    [Address(RVA = "0x22152C0", Offset = "0x2213CC0", VA = "0x1822152C0")]
    public static bool IsOcclusionTestValid(float effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007525 token=0x6007525 RVA=0x22152C0");
    }

    [Token(Token = "0x6007526")]
    [Address(RVA = "0x22152D0", Offset = "0x2213CD0", VA = "0x1822152D0")]
    public static bool IsNeedVerticalOcclusion(Vector3 soundPosition, Vector3 listenerPosition, out float verticalDot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007526 token=0x6007526 RVA=0x22152D0");
    }

    [Token(Token = "0x6007527")]
    [Address(RVA = "0x2215440", Offset = "0x2213E40", VA = "0x182215440")]
    public static float CalculateVerticalDot(Vector3 soundPosition, Vector3 listenerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007527 token=0x6007527 RVA=0x2215440");
    }

    [Token(Token = "0x6007528")]
    [Address(RVA = "0x2215510", Offset = "0x2213F10", VA = "0x182215510")]
    public static bool SimpleOcclusionTest(Vector3 soundPos, Vector3 listenerPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007528 token=0x6007528 RVA=0x2215510");
    }

    [Token(Token = "0x6007529")]
    [Address(RVA = "0x22155D0", Offset = "0x2213FD0", VA = "0x1822155D0")]
    public static bool SimpleOcclusionTest(Vector3 soundPos, Vector3 listenerPos, int mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007529 token=0x6007529 RVA=0x22155D0");
    }

    [Token(Token = "0x600752A")]
    [Address(RVA = "0x2215690", Offset = "0x2214090", VA = "0x182215690")]
    public static bool SimpleOcclusionTest(Vector3 soundPos, Vector3 listenerPos, float distance, int mask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600752A token=0x600752A RVA=0x2215690");
    }

    [Token(Token = "0x600752B")]
    [Address(RVA = "0x2215760", Offset = "0x2214160", VA = "0x182215760")]
    public static float GetVerticalFactor(Vector3 soundPosition, Vector3 listenerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600752B token=0x600752B RVA=0x2215760");
    }

    [Token(Token = "0x600752C")]
    [Address(RVA = "0x2215870", Offset = "0x2214270", VA = "0x182215870")]
    public static float GetVerticalMult(Vector3 soundPosition, Vector3 listenerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600752C token=0x600752C RVA=0x2215870");
    }

    [Token(Token = "0x600752D")]
    [Address(RVA = "0x2215AF0", Offset = "0x22144F0", VA = "0x182215AF0")]
    public static float CalculateHorizontalDiffraction(Vector3 listenerPos, Vector3 targetPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600752D token=0x600752D RVA=0x2215AF0");
    }

    [Token(Token = "0x600752E")]
    [Address(RVA = "0x2215B80", Offset = "0x2214580", VA = "0x182215B80")]
    public static float CalculateVerticalDiffraction(Vector3 listenerPos, Vector3 targetPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600752E token=0x600752E RVA=0x2215B80");
    }

    [Token(Token = "0x600752F")]
    [Address(RVA = "0x2215C20", Offset = "0x2214620", VA = "0x182215C20")]
    public static float CalculateTotalDiffraction(Vector3 listenerPos, Vector3 targetPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600752F token=0x600752F RVA=0x2215C20");
    }

    [Token(Token = "0x6007530")]
    [Address(RVA = "0x2215D80", Offset = "0x2214780", VA = "0x182215D80")]
    public static float GetPortalArea(BaseSpatialAudioPortal portal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007530 token=0x6007530 RVA=0x2215D80");
    }
}
