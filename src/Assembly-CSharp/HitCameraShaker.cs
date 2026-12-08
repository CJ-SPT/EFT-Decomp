// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D93")]
[DisallowMultipleComponent]
public class HitCameraShaker : MonoBehaviour
{
    [Token(Token = "0x4005253")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AnimationCurve _positionCurve;

    [Token(Token = "0x4005254")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AnimationCurve _hitBackCurve;

    [Token(Token = "0x4005255")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _maxOffset;

    [Token(Token = "0x4005256")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _goForwardTime;

    [Token(Token = "0x4005257")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _goBackTime;

    [Token(Token = "0x4005258")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _eulersNoiseXYMaxValue;

    [Token(Token = "0x4005259")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _eulersNoiseZMaxValue;

    [Token(Token = "0x400525A")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _positionXYNoise;

    [Token(Token = "0x400525B")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _positionZNoise;

    [Token(Token = "0x400525C")]
    [FieldOffset(Offset = "0x4C")]
    private float _lerpVal;

    [Token(Token = "0x400525D")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _initialLocalCoords;

    [Token(Token = "0x400525E")]
    [FieldOffset(Offset = "0x5C")]
    private Vector3 _initialEulers;

    [Token(Token = "0x400525F")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Transform _transform;

    [Token(Token = "0x4005260")]
    [FieldOffset(Offset = "0x70")]
    private bool _hit;

    [Token(Token = "0x4005261")]
    [FieldOffset(Offset = "0x74")]
    private Vector3 _targetPosition;

    [Token(Token = "0x4005262")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 _fromPosition;

    [Token(Token = "0x4005263")]
    [FieldOffset(Offset = "0x90")]
    private AnimationCurve _curve;

    [Token(Token = "0x4005264")]
    [FieldOffset(Offset = "0x98")]
    private float _hitPower;

    [Token(Token = "0x6005D1C")]
    [Address(RVA = "0x1FA90D0", Offset = "0x1FA7AD0", VA = "0x181FA90D0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D1C token=0x6005D1C RVA=0x1FA90D0");
    }

    [Token(Token = "0x6005D1D")]
    [Address(RVA = "0x1FA9370", Offset = "0x1FA7D70", VA = "0x181FA9370")]
    public void Hit(Vector3 hitDirection, float hitPower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D1D token=0x6005D1D RVA=0x1FA9370");
    }

    [Token(Token = "0x6005D1E")]
    [Address(RVA = "0x1FA9670", Offset = "0x1FA8070", VA = "0x181FA9670")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D1E token=0x6005D1E RVA=0x1FA9670");
    }

    [Token(Token = "0x6005D1F")]
    [Address(RVA = "0x1FA9E30", Offset = "0x1FA8830", VA = "0x181FA9E30")]
    public HitCameraShaker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D1F token=0x6005D1F RVA=0x1FA9E30");
    }
}
