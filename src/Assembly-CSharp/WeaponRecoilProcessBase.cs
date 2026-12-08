// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20006E6")]
public class WeaponRecoilProcessBase
{
    [Token(Token = "0x4002960")]
    [FieldOffset(Offset = "0x10")]
    public ComponentType ComponentType;

    [Token(Token = "0x4002961")]
    [FieldOffset(Offset = "0x14")]
    public float CurveTimeMultiply;

    [Token(Token = "0x4002962")]
    [FieldOffset(Offset = "0x18")]
    public float CurveValueMultiply;

    [Token(Token = "0x4002963")]
    [FieldOffset(Offset = "0x1C")]
    public float CurveAimingValueMultiply;

    [Token(Token = "0x4002964")]
    [FieldOffset(Offset = "0x20")]
    public AnimationCurve TransformationCurve;

    [Token(Token = "0x4002965")]
    [FieldOffset(Offset = "0x28")]
    private Vector3 _current;

    [Token(Token = "0x4002966")]
    [FieldOffset(Offset = "0x34")]
    private float _curveTime;

    [Token(Token = "0x600334F")]
    [Address(RVA = "0xEE3F70", Offset = "0xEE2970", VA = "0x180EE3F70")]
    public WeaponRecoilProcessBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600334F token=0x600334F RVA=0xEE3F70");
    }

    [Token(Token = "0x6003350")]
    [Address(RVA = "0x1C04410", Offset = "0x1C02E10", VA = "0x181C04410")]
    public WeaponRecoilProcessBase(
        ComponentType ComponentType,
        float CurveTimeMultiply,
        float CurveValueMultiply,
        float CurveAimingValueMultiply,
        AnimationCurve TransformationCurve
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003350 token=0x6003350 RVA=0x1C04410");
    }

    [Token(Token = "0x6003351")]
    [Address(RVA = "0x1C04480", Offset = "0x1C02E80", VA = "0x181C04480")]
    public void CalculateRecoil(float deltaTime, bool isAiming)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003351 token=0x6003351 RVA=0x1C04480");
    }

    [Token(Token = "0x6003352")]
    [Address(RVA = "0x1C04640", Offset = "0x1C03040", VA = "0x181C04640")]
    public void OnShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003352 token=0x6003352 RVA=0x1C04640");
    }

    [Token(Token = "0x6003353")]
    [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
    public Vector3 GetRecoil()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003353 token=0x6003353 RVA=0xDC7230");
    }

    [Token(Token = "0x6003354")]
    [Address(RVA = "0x1C03B20", Offset = "0x1C02520", VA = "0x181C03B20")]
    private Vector3 GetDirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003354 token=0x6003354 RVA=0x1C03B20");
    }
}
