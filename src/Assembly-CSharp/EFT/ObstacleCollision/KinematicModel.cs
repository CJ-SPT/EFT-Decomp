// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ObstacleCollision;

[Token(Token = "0x200297C")]
public class KinematicModel : IKinematicModel
{
    [Token(Token = "0x400E47E")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _playerTransform;

    [Token(Token = "0x400E47F")]
    [FieldOffset(Offset = "0x18")]
    private readonly Func<Vector2> _directionGetter;

    [Token(Token = "0x400E480")]
    [FieldOffset(Offset = "0x20")]
    private Vector3 _prevPosition;

    [Token(Token = "0x400E481")]
    [FieldOffset(Offset = "0x2C")]
    private Vector3 _currentPosition;

    [Token(Token = "0x400E482")]
    [FieldOffset(Offset = "0x38")]
    private Vector3 _currentNormalizedDirection;

    [Token(Token = "0x400E483")]
    [FieldOffset(Offset = "0x44")]
    private Vector3 _prevVelocity;

    [Token(Token = "0x400E484")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _currentVelocity;

    [Token(Token = "0x400E485")]
    [FieldOffset(Offset = "0x5C")]
    private Vector3 _currentAccleration;

    [Token(Token = "0x17002709")]
    public Vector3 Velocity
    {
        [Token(Token = "0x601021C")]
        [Address(RVA = "0xA6F590", Offset = "0xA6DF90", VA = "0x180A6F590", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601021C token=0x601021C RVA=0xA6F590"); }
    }

    [Token(Token = "0x1700270A")]
    public Vector3 Acceleration
    {
        [Token(Token = "0x601021D")]
        [Address(RVA = "0xEDC830", Offset = "0xEDB230", VA = "0x180EDC830", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601021D token=0x601021D RVA=0xEDC830"); }
    }

    [Token(Token = "0x1700270B")]
    public Vector3 NormalizedDirection
    {
        [Token(Token = "0x601021E")]
        [Address(RVA = "0xEDC850", Offset = "0xEDB250", VA = "0x180EDC850", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601021E token=0x601021E RVA=0xEDC850"); }
    }

    [Token(Token = "0x601021F")]
    [Address(RVA = "0xEDC870", Offset = "0xEDB270", VA = "0x180EDC870")]
    public KinematicModel(Transform playerTransform, Func<Vector2> directionGetter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601021F token=0x601021F RVA=0xEDC870");
    }

    [Token(Token = "0x6010220")]
    [Address(RVA = "0xEDCA30", Offset = "0xEDB430", VA = "0x180EDCA30", Slot = "7")]
    public void Tick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010220 token=0x6010220 RVA=0xEDCA30");
    }

    [Token(Token = "0x6010221")]
    [Address(RVA = "0xEDCA40", Offset = "0xEDB440", VA = "0x180EDCA40")]
    private void CalculateParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010221 token=0x6010221 RVA=0xEDCA40");
    }

    [Token(Token = "0x6010222")]
    [Address(RVA = "0xEDCD10", Offset = "0xEDB710", VA = "0x180EDCD10")]
    private void CalculateDirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010222 token=0x6010222 RVA=0xEDCD10");
    }

    [Token(Token = "0x6010223")]
    [Address(RVA = "0xEDCE00", Offset = "0xEDB800", VA = "0x180EDCE00")]
    private void CalculateVelocity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010223 token=0x6010223 RVA=0xEDCE00");
    }

    [Token(Token = "0x6010224")]
    [Address(RVA = "0xEDCEC0", Offset = "0xEDB8C0", VA = "0x180EDCEC0")]
    private void CalculateAcceleration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010224 token=0x6010224 RVA=0xEDCEC0");
    }

    [Token(Token = "0x6010225")]
    [Address(RVA = "0xEDCF80", Offset = "0xEDB980", VA = "0x180EDCF80")]
    private void SetPreviousValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010225 token=0x6010225 RVA=0xEDCF80");
    }
}
