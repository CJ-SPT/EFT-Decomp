// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vehicle;

[Token(Token = "0x200321D")]
public sealed class TransformInterpolator
{
    [Token(Token = "0x40103C0")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _transform;

    [Token(Token = "0x40103C1")]
    [FieldOffset(Offset = "0x18")]
    private Vector3 _targetPosition;

    [Token(Token = "0x40103C2")]
    [FieldOffset(Offset = "0x24")]
    private Quaternion _targetRotation;

    [Token(Token = "0x40103C3")]
    [FieldOffset(Offset = "0x34")]
    private Vector3 _velocity;

    [Token(Token = "0x40103C4")]
    [FieldOffset(Offset = "0x40")]
    private float _lastUpdateTime;

    [Token(Token = "0x40103C5")]
    [FieldOffset(Offset = "0x44")]
    private readonly float _interpolationBufferSec;

    [Token(Token = "0x40103C6")]
    [FieldOffset(Offset = "0x48")]
    private readonly float _extrapolationLimitSec;

    [Token(Token = "0x40103C7")]
    [FieldOffset(Offset = "0x4C")]
    private readonly float _snapThresholdSqr;

    [Token(Token = "0x601302E")]
    [Address(RVA = "0x11E5E20", Offset = "0x11E4820", VA = "0x1811E5E20")]
    public TransformInterpolator(
        Transform transform,
        float interpolationBufferSec = 0.1f,
        float extrapolationLimitSec = 0.5f,
        float snapThresholdMeters = 5f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601302E token=0x601302E RVA=0x11E5E20");
    }

    [Token(Token = "0x601302F")]
    [Address(RVA = "0x11E5F60", Offset = "0x11E4960", VA = "0x1811E5F60")]
    public void Initialize(Vector3 position, Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601302F token=0x601302F RVA=0x11E5F60");
    }

    [Token(Token = "0x6013030")]
    [Address(RVA = "0x11E6170", Offset = "0x11E4B70", VA = "0x1811E6170")]
    public void UpdateTarget(Vector3 position, Quaternion rotation, float speed, float maxSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013030 token=0x6013030 RVA=0x11E6170");
    }

    [Token(Token = "0x6013031")]
    [Address(RVA = "0x11E63C0", Offset = "0x11E4DC0", VA = "0x1811E63C0")]
    public bool Interpolate(bool isMoving)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013031 token=0x6013031 RVA=0x11E63C0");
    }

    [Token(Token = "0x6013032")]
    [Address(RVA = "0x11E68C0", Offset = "0x11E52C0", VA = "0x1811E68C0")]
    private Quaternion InterpolateRotation(Quaternion current, Quaternion target, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013032 token=0x6013032 RVA=0x11E68C0");
    }
}
