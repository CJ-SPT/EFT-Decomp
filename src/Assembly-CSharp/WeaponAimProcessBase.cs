// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20006E2")]
public class WeaponAimProcessBase
{
    [Token(Token = "0x400294F")]
    [FieldOffset(Offset = "0x10")]
    public ComponentType ComponentType;

    [Token(Token = "0x4002950")]
    [FieldOffset(Offset = "0x14")]
    public float CurveTimeMultiply;

    [Token(Token = "0x4002951")]
    [FieldOffset(Offset = "0x18")]
    public float CurveValueMultiply;

    [Token(Token = "0x4002952")]
    [FieldOffset(Offset = "0x20")]
    public AnimationCurve TransformationCurve;

    [Token(Token = "0x4002953")]
    [FieldOffset(Offset = "0x28")]
    private Vector3 _current;

    [Token(Token = "0x4002954")]
    [FieldOffset(Offset = "0x34")]
    private float _curveTime;

    [Token(Token = "0x4002955")]
    [FieldOffset(Offset = "0x38")]
    private float _aimingTime;

    [Token(Token = "0x17000889")]
    private float _normalizedAimingTime
    {
        [Token(Token = "0x6003340")]
        [Address(RVA = "0x1C038C0", Offset = "0x1C022C0", VA = "0x181C038C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003340 token=0x6003340 RVA=0x1C038C0"); }
    }

    [Token(Token = "0x600333E")]
    [Address(RVA = "0x1C03850", Offset = "0x1C02250", VA = "0x181C03850")]
    public WeaponAimProcessBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600333E token=0x600333E RVA=0x1C03850");
    }

    [Token(Token = "0x600333F")]
    [Address(RVA = "0x1C03860", Offset = "0x1C02260", VA = "0x181C03860")]
    public WeaponAimProcessBase(
        ComponentType ComponentType,
        float CurveTimeMultiply,
        float CurveValueMultiply,
        AnimationCurve TransformationCurve
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600333F token=0x600333F RVA=0x1C03860");
    }

    [Token(Token = "0x6003341")]
    [Address(RVA = "0x1C038E0", Offset = "0x1C022E0", VA = "0x181C038E0")]
    public void Calculate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003341 token=0x6003341 RVA=0x1C038E0");
    }

    [Token(Token = "0x6003342")]
    [Address(RVA = "0x1C03AB0", Offset = "0x1C024B0", VA = "0x181C03AB0")]
    public void Refresh(float aimingTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003342 token=0x6003342 RVA=0x1C03AB0");
    }

    [Token(Token = "0x6003343")]
    [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
    public Vector3 GetCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003343 token=0x6003343 RVA=0xDC7230");
    }

    [Token(Token = "0x6003344")]
    [Address(RVA = "0x1C03B20", Offset = "0x1C02520", VA = "0x181C03B20")]
    private Vector3 GetDirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003344 token=0x6003344 RVA=0x1C03B20");
    }
}
