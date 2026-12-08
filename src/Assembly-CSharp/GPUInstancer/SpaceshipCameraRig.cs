// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001315")]
public class SpaceshipCameraRig : MonoBehaviour
{
    [Token(Token = "0x4007432")]
    [FieldOffset(Offset = "0x20")]
    public Transform m_Target;

    [Token(Token = "0x4007433")]
    [FieldOffset(Offset = "0x28")]
    public float m_MoveSpeed;

    [Token(Token = "0x4007434")]
    [FieldOffset(Offset = "0x2C")]
    public float m_TurnSpeed;

    [Token(Token = "0x4007435")]
    [FieldOffset(Offset = "0x30")]
    public float m_RollSpeed;

    [Token(Token = "0x4007436")]
    [FieldOffset(Offset = "0x34")]
    public bool m_FollowVelocity;

    [Token(Token = "0x4007437")]
    [FieldOffset(Offset = "0x35")]
    public bool m_FollowTilt;

    [Token(Token = "0x4007438")]
    [FieldOffset(Offset = "0x38")]
    public float m_SpinTurnLimit;

    [Token(Token = "0x4007439")]
    [FieldOffset(Offset = "0x3C")]
    public float m_TargetVelocityLowerLimit;

    [Token(Token = "0x400743A")]
    [FieldOffset(Offset = "0x40")]
    public float m_SmoothTurnTime;

    [Token(Token = "0x400743B")]
    [FieldOffset(Offset = "0x44")]
    private Vector3 m_LastTargetPosition;

    [Token(Token = "0x400743C")]
    [FieldOffset(Offset = "0x50")]
    private Rigidbody targetRigidbody;

    [Token(Token = "0x400743D")]
    [FieldOffset(Offset = "0x58")]
    private float m_LastFlatAngle;

    [Token(Token = "0x400743E")]
    [FieldOffset(Offset = "0x5C")]
    private float m_CurrentTurnAmount;

    [Token(Token = "0x400743F")]
    [FieldOffset(Offset = "0x60")]
    private float m_TurnSpeedVelocityChange;

    [Token(Token = "0x4007440")]
    [FieldOffset(Offset = "0x64")]
    private Vector3 m_RollUp;

    [Token(Token = "0x6007BDD")]
    [Address(RVA = "0x2288610", Offset = "0x2287010", VA = "0x182288610")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BDD token=0x6007BDD RVA=0x2288610");
    }

    [Token(Token = "0x6007BDE")]
    [Address(RVA = "0x2288760", Offset = "0x2287160", VA = "0x182288760")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BDE token=0x6007BDE RVA=0x2288760");
    }

    [Token(Token = "0x6007BDF")]
    [Address(RVA = "0x22887C0", Offset = "0x22871C0", VA = "0x1822887C0")]
    private void FollowTarget(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BDF token=0x6007BDF RVA=0x22887C0");
    }

    [Token(Token = "0x6007BE0")]
    [Address(RVA = "0x22892B0", Offset = "0x2287CB0", VA = "0x1822892B0")]
    public SpaceshipCameraRig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BE0 token=0x6007BE0 RVA=0x22892B0");
    }
}
