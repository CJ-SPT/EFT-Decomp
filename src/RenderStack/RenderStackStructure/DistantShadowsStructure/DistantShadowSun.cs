// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DistantShadowsStructure;

[Token(Token = "0x20002AD")]
internal sealed class DistantShadowSun
{
    [Token(Token = "0x40011ED")]
    private const float StillDirectionDot = 0.9999999f;

    [Token(Token = "0x40011EE")]
    [FieldOffset(Offset = "0x10")]
    private Vector3 _direction;

    [Token(Token = "0x40011EF")]
    [FieldOffset(Offset = "0x1C")]
    private Vector3 _axis;

    [Token(Token = "0x40011F0")]
    [FieldOffset(Offset = "0x28")]
    private float _degreesPerSecond;

    [Token(Token = "0x40011F1")]
    [FieldOffset(Offset = "0x30")]
    private double _changeTime;

    [Token(Token = "0x40011F2")]
    [FieldOffset(Offset = "0x38")]
    private double _changeInterval;

    [Token(Token = "0x40011F3")]
    [FieldOffset(Offset = "0x40")]
    private bool _observed;

    [Token(Token = "0x17000713")]
    public Vector3 Direction
    {
        [Token(Token = "0x6001203")]
        [Address(RVA = "0xBDCA10", Offset = "0xBDB410", VA = "0x180BDCA10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001203 token=0x6001203 RVA=0xBDCA10"); }
    }

    [Token(Token = "0x6001204")]
    [Address(RVA = "0x4B705F0", Offset = "0x4B6EFF0", VA = "0x184B705F0")]
    public void Observe(Vector3 direction, double time, float jumpAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001204 token=0x6001204 RVA=0x4B705F0");
    }

    [Token(Token = "0x6001205")]
    [Address(RVA = "0x4B70880", Offset = "0x4B6F280", VA = "0x184B70880")]
    public Vector3 Predict(float seconds, float maximumDegrees)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001205 token=0x6001205 RVA=0x4B70880");
    }

    [Token(Token = "0x6001206")]
    [Address(RVA = "0x4B70990", Offset = "0x4B6F390", VA = "0x184B70990")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001206 token=0x6001206 RVA=0x4B70990");
    }

    [Token(Token = "0x6001207")]
    [Address(RVA = "0x4B709A0", Offset = "0x4B6F3A0", VA = "0x184B709A0")]
    private bool IsStill(Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001207 token=0x6001207 RVA=0x4B709A0");
    }

    [Token(Token = "0x6001208")]
    [Address(RVA = "0x4B709F0", Offset = "0x4B6F3F0", VA = "0x184B709F0")]
    private bool IsIdle(double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001208 token=0x6001208 RVA=0x4B709F0");
    }

    [Token(Token = "0x6001209")]
    [Address(RVA = "0x4B70A10", Offset = "0x4B6F410", VA = "0x184B70A10")]
    private void Start(Vector3 direction, double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001209 token=0x6001209 RVA=0x4B70A10");
    }

    [Token(Token = "0x600120A")]
    [Address(RVA = "0x4B70A30", Offset = "0x4B6F430", VA = "0x184B70A30")]
    private void Track(Vector3 direction, double time, float jumpAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600120A token=0x600120A RVA=0x4B70A30");
    }

    [Token(Token = "0x600120B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DistantShadowSun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600120B token=0x600120B RVA=0x6C2000");
    }
}
