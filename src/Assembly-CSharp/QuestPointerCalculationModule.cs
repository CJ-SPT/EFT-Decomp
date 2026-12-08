// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000C73")]
public class QuestPointerCalculationModule
{
    [Token(Token = "0x4004A70")]
    private const float InvSqrt2 = 0.70710677f;

    [Token(Token = "0x4004A71")]
    private const float SqrDeltaEpsilon = 1E-06f;

    [Token(Token = "0x4004A72")]
    private const float SqrToTargetEpsilon = 1E-08f;

    [Token(Token = "0x4004A73")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private float _fullAlphaDistance;

    [Token(Token = "0x4004A74")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private float _directionSharpness;

    [Token(Token = "0x4004A75")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private float _alphaLerpSpeed;

    [Token(Token = "0x4004A76")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    private float _lookAtConeHalfAngleDeg;

    [Token(Token = "0x4004A77")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _minDistanceForFullPointer;

    [Token(Token = "0x4004A78")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _minAlpha;

    [Token(Token = "0x4004A79")]
    [FieldOffset(Offset = "0x28")]
    private float _sqrMinDistanceForFullPointer;

    [Token(Token = "0x4004A7A")]
    [FieldOffset(Offset = "0x2C")]
    private float _sqrFullAlphaDistance;

    [Token(Token = "0x4004A7B")]
    [FieldOffset(Offset = "0x30")]
    private float _clampedMinDistanceAlpha;

    [Token(Token = "0x4004A7C")]
    [FieldOffset(Offset = "0x34")]
    private float _coneCosSq;

    [Token(Token = "0x4004A7D")]
    [FieldOffset(Offset = "0x38")]
    private int _cornerWeightPower;

    [Token(Token = "0x4004A7E")]
    [FieldOffset(Offset = "0x3C")]
    private float _upLeftPointAlpha;

    [Token(Token = "0x4004A7F")]
    [FieldOffset(Offset = "0x40")]
    private float _upRightPointAlpha;

    [Token(Token = "0x4004A80")]
    [FieldOffset(Offset = "0x44")]
    private float _downLeftPointAlpha;

    [Token(Token = "0x4004A81")]
    [FieldOffset(Offset = "0x48")]
    private float _downRightPointAlpha;

    [Token(Token = "0x600572B")]
    [Address(RVA = "0x1F10180", Offset = "0x1F0EB80", VA = "0x181F10180")]
    public void Setup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600572B token=0x600572B RVA=0x1F10180");
    }

    [Token(Token = "0x600572C")]
    [Address(RVA = "0x1F10220", Offset = "0x1F0EC20", VA = "0x181F10220")]
    public void GetQuestItemPointAlphas(out float upLeft, out float upRight, out float downLeft, out float downRight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600572C token=0x600572C RVA=0x1F10220");
    }

    [Token(Token = "0x600572D")]
    [Address(RVA = "0x1F10240", Offset = "0x1F0EC40", VA = "0x181F10240")]
    public void UpdateQuestItemPointerAlphas(GamePlayerOwner owner, Vector3 questLootPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600572D token=0x600572D RVA=0x1F10240");
    }

    [Token(Token = "0x600572E")]
    [Address(RVA = "0x1F105A0", Offset = "0x1F0EFA0", VA = "0x181F105A0")]
    private float GetQuestPointerDistanceAlphaMultiplier(GamePlayerOwner owner, float sqrDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600572E token=0x600572E RVA=0x1F105A0");
    }

    [Token(Token = "0x600572F")]
    [Address(RVA = "0x1F10620", Offset = "0x1F0F020", VA = "0x181F10620")]
    public void SetQuestCornerAlphas(float targetUl, float targetUr, float targetDl, float targetDr, bool ignoreClamp = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600572F token=0x600572F RVA=0x1F10620");
    }

    [Token(Token = "0x6005730")]
    [Address(RVA = "0x1F107E0", Offset = "0x1F0F1E0", VA = "0x181F107E0")]
    private Vector3 GetQuestPointerScreenDelta(Camera camera, Vector3 questWorldPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005730 token=0x6005730 RVA=0x1F107E0");
    }

    [Token(Token = "0x6005731")]
    [Address(RVA = "0x1F10B20", Offset = "0x1F0F520", VA = "0x181F10B20")]
    private bool IsQuestLootInsideLookCone(Camera camera, Vector3 questLootWorldPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005731 token=0x6005731 RVA=0x1F10B20");
    }

    [Token(Token = "0x6005732")]
    [Address(RVA = "0x1F10D50", Offset = "0x1F0F750", VA = "0x181F10D50")]
    private void GetQuestCornerWeightsFromDirection(
        Vector2 directionNormalized,
        float sharpness,
        out float upLeft,
        out float upRight,
        out float downLeft,
        out float downRight
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005732 token=0x6005732 RVA=0x1F10D50");
    }

    [Token(Token = "0x6005733")]
    [Address(RVA = "0x1F10FB0", Offset = "0x1F0F9B0", VA = "0x181F10FB0")]
    public QuestPointerCalculationModule()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005733 token=0x6005733 RVA=0x1F10FB0");
    }

    [Token(Token = "0x6005734")]
    [Address(RVA = "0x1F10FE0", Offset = "0x1F0F9E0", VA = "0x181F10FE0")]
    [CompilerGenerated]
    internal static float _003CGetQuestCornerWeightsFromDirection_003Eg__RaiseCornerWeight01_007C25_0(float u, int power)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005734 token=0x6005734 RVA=0x1F10FE0");
    }
}
