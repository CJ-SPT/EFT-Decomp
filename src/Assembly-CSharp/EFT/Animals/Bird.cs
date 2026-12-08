// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animals;

[Token(Token = "0x2004138")]
public class Bird : MonoBehaviour
{
    [Token(Token = "0x4015366")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Animator _animator;

    [Token(Token = "0x4015367")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    public Transform Carina;

    [Token(Token = "0x4015368")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _shaftAngleSmooth;

    [Token(Token = "0x4015369")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _directionChangeSensitivity;

    [Token(Token = "0x401536A")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _switchToSoarPoint;

    [Token(Token = "0x401536B")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _speedToFlap;

    [Token(Token = "0x401536C")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _directionToFlap;

    [Token(Token = "0x401536D")]
    [FieldOffset(Offset = "0x44")]
    private Vector3 _direction;

    [Token(Token = "0x401536E")]
    [FieldOffset(Offset = "0x50")]
    private float _shaftAngle;

    [Token(Token = "0x401536F")]
    [FieldOffset(Offset = "0x54")]
    private float _shaftAngleVelocity;

    [Token(Token = "0x4015370")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _flight;

    [Token(Token = "0x4015371")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _soar;

    [Token(Token = "0x4015372")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _speedMult;

    [Token(Token = "0x6018DA7")]
    [Address(RVA = "0x19BBFD0", Offset = "0x19BA9D0", VA = "0x1819BBFD0")]
    public void SetDirection(Vector3 direction, float commonSpeedMult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DA7 token=0x6018DA7 RVA=0x19BBFD0");
    }

    [Token(Token = "0x6018DA8")]
    [Address(RVA = "0x19BC2B0", Offset = "0x19BACB0", VA = "0x1819BC2B0")]
    public Bird()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DA8 token=0x6018DA8 RVA=0x19BC2B0");
    }

    [Token(Token = "0x6018DA9")]
    [Address(RVA = "0x19BC320", Offset = "0x19BAD20", VA = "0x1819BC320")]
    static Bird()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018DA9 token=0x6018DA9 RVA=0x19BC320");
    }
}
