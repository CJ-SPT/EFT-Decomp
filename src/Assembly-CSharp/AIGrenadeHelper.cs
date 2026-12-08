// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005CD")]
public static class AIGrenadeHelper
{
    [Token(Token = "0x4001F9F")]
    [FieldOffset(Offset = "0x0")]
    public static float tan45;

    [Token(Token = "0x4001FA0")]
    [FieldOffset(Offset = "0x8")]
    private static readonly Dictionary<AIGreandeAng, TrigonometryAngs> _angs;

    [Token(Token = "0x6002B52")]
    [Address(RVA = "0x1B461C0", Offset = "0x1B44BC0", VA = "0x181B461C0")]
    public static AIGrenadeThrowPositionPair ThrowPositionFromGrenadePoint(Vector3 playerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B52 token=0x6002B52 RVA=0x1B461C0");
    }

    [Token(Token = "0x6002B53")]
    [Address(RVA = "0x1B46210", Offset = "0x1B44C10", VA = "0x181B46210")]
    public static AIGreanageThrowData CanThrowGrenade2(
        Vector3 fromPlayerPosition,
        Vector3 trg,
        BotGrenadeController bot,
        AIGreandeAng greandeAng,
        float maxThrowDistSqrt = -1f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B53 token=0x6002B53 RVA=0x1B46210");
    }

    [Token(Token = "0x6002B54")]
    [Address(RVA = "0x1B46390", Offset = "0x1B44D90", VA = "0x181B46390")]
    public static AIGreanageThrowData GetSuicideData(Vector3 from, Vector3 curLookDir)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B54 token=0x6002B54 RVA=0x1B46390");
    }

    [Token(Token = "0x6002B55")]
    [Address(RVA = "0x1B46510", Offset = "0x1B44F10", VA = "0x181B46510")]
    public static AIGreanageThrowData CanThrowGrenade2(
        AIGrenadeThrowPositionPair positions,
        Vector3 trg,
        BotGrenadeController bot,
        AIGreandeAng greandeAng,
        float maxThrowDistSqrt = -1f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B55 token=0x6002B55 RVA=0x1B46510");
    }

    [Token(Token = "0x6002B56")]
    [Address(RVA = "0x1B46670", Offset = "0x1B45070", VA = "0x181B46670")]
    public static AIGreanageThrowData CanThrowGrenade2(
        Vector3 fromPlayerPosition,
        Vector3 trg,
        float maxPower,
        AIGreandeAng greandeAng,
        float minThrowDistSqrt = -1f,
        float maxPercent = 0.5f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B56 token=0x6002B56 RVA=0x1B46670");
    }

    [Token(Token = "0x6002B57")]
    [Address(RVA = "0x1B467A0", Offset = "0x1B451A0", VA = "0x181B467A0")]
    public static AIGreanageThrowData CanThrowGrenade2(
        AIGrenadeThrowPositionPair positions,
        Vector3 trg,
        float maxPower,
        AIGreandeAng greandeAng,
        float minThrowDistSqrt = -1f,
        float maxPercent = 0.5f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B57 token=0x6002B57 RVA=0x1B467A0");
    }

    [Token(Token = "0x6002B58")]
    [Address(RVA = "0x1B47520", Offset = "0x1B45F20", VA = "0x181B47520")]
    public static Vector3 FindDangerPoint(Vector3 position, Vector3 force, float mass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B58 token=0x6002B58 RVA=0x1B47520");
    }

    [Token(Token = "0x6002B59")]
    [Address(RVA = "0x1B476C0", Offset = "0x1B460C0", VA = "0x181B476C0")]
    public static bool CheckThreePoints(Vector3 from, Vector3 midPoint, Vector3 target, out Vector3 hitPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B59 token=0x6002B59 RVA=0x1B476C0");
    }

    [Token(Token = "0x6002B5A")]
    [Address(RVA = "0x1B47CF0", Offset = "0x1B466F0", VA = "0x181B47CF0")]
    private static float YByX(float x, float power, float tan, float cos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B5A token=0x6002B5A RVA=0x1B47CF0");
    }

    [Token(Token = "0x6002B5B")]
    [Address(RVA = "0x1B47DC0", Offset = "0x1B467C0", VA = "0x181B47DC0")]
    private static Vector3 RandomizeResult(Vector3 trg, float dist, float grenadePerMeter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B5B token=0x6002B5B RVA=0x1B47DC0");
    }

    [Token(Token = "0x6002B5C")]
    [Address(RVA = "0x1B47EA0", Offset = "0x1B468A0", VA = "0x181B47EA0")]
    private static float CalcY(float angRad, float power, float xDist, float percent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B5C token=0x6002B5C RVA=0x1B47EA0");
    }

    [Token(Token = "0x6002B5D")]
    [Address(RVA = "0x1B47F90", Offset = "0x1B46990", VA = "0x181B47F90")]
    private static Vector3 ResultTarget(Vector3 from, Vector3 force)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B5D token=0x6002B5D RVA=0x1B47F90");
    }

    [Token(Token = "0x6002B5E")]
    [Address(RVA = "0x1B481A0", Offset = "0x1B46BA0", VA = "0x181B481A0")]
    static AIGrenadeHelper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002B5E token=0x6002B5E RVA=0x1B481A0");
    }
}
