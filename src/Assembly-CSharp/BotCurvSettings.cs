// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000628")]
public class BotCurvSettings : ScriptableObject
{
    [Token(Token = "0x400221E")]
    [FieldOffset(Offset = "0x0")]
    private static BotCurvSettings _instance;

    [Token(Token = "0x400221F")]
    [FieldOffset(Offset = "0x18")]
    public AnimationCurve NightVisionSettings;

    [Token(Token = "0x4002220")]
    [FieldOffset(Offset = "0x20")]
    public AnimationCurve StandartVisionSettings;

    [Token(Token = "0x4002221")]
    [FieldOffset(Offset = "0x28")]
    public AnimationCurve VisionAngCoef;

    [Token(Token = "0x4002222")]
    [FieldOffset(Offset = "0x30")]
    public AnimationCurve AimTime2Dist;

    [Token(Token = "0x4002223")]
    [FieldOffset(Offset = "0x38")]
    public AnimationCurve AimAngCoef;

    [Token(Token = "0x4002224")]
    [FieldOffset(Offset = "0x40")]
    public AnimationCurve AgsAimUp;

    [Token(Token = "0x4002225")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve MoveStartCurv;

    [Token(Token = "0x170007E1")]
    public static BotCurvSettings Instance
    {
        [Token(Token = "0x6002F68")]
        [Address(RVA = "0x1BA4090", Offset = "0x1BA2A90", VA = "0x181BA4090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F68 token=0x6002F68 RVA=0x1BA4090"); }
    }

    [Token(Token = "0x6002F69")]
    [Address(RVA = "0x1BA4170", Offset = "0x1BA2B70", VA = "0x181BA4170")]
    public BotCurvSettings Copy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F69 token=0x6002F69 RVA=0x1BA4170");
    }

    [Token(Token = "0x6002F6A")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public BotCurvSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002F6A token=0x6002F6A RVA=0x9624C0");
    }
}
