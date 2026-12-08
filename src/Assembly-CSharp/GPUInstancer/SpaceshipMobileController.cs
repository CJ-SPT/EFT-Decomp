// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001305")]
public class SpaceshipMobileController : MonoBehaviour
{
    [Token(Token = "0x40073BE")]
    [FieldOffset(Offset = "0x20")]
    public float engineTorque;

    [Token(Token = "0x40073BF")]
    [FieldOffset(Offset = "0x24")]
    public float enginePower;

    [Token(Token = "0x40073C0")]
    [FieldOffset(Offset = "0x28")]
    public SpaceshipMobileJoystick spaceShipJoystick;

    [Token(Token = "0x40073C1")]
    [FieldOffset(Offset = "0x30")]
    private Rigidbody shipRigidbody;

    [Token(Token = "0x40073C2")]
    [FieldOffset(Offset = "0x38")]
    private float rollInput;

    [Token(Token = "0x40073C3")]
    [FieldOffset(Offset = "0x3C")]
    private float thrustInput;

    [Token(Token = "0x40073C4")]
    [FieldOffset(Offset = "0x40")]
    private float pitchInput;

    [Token(Token = "0x40073C5")]
    [FieldOffset(Offset = "0x44")]
    private float yawInput;

    [Token(Token = "0x40073C6")]
    [FieldOffset(Offset = "0x48")]
    private ParticleSystem.EmissionModule engineThrusterEmission;

    [Token(Token = "0x40073C7")]
    [FieldOffset(Offset = "0x50")]
    private ParticleSystem.EmissionModule engineGlowEmission;

    [Token(Token = "0x40073C8")]
    [FieldOffset(Offset = "0x58")]
    private Light engineGlowLight;

    [Token(Token = "0x40073C9")]
    [FieldOffset(Offset = "0x60")]
    private float originalThrusterEmissionRate;

    [Token(Token = "0x40073CA")]
    [FieldOffset(Offset = "0x64")]
    private float originalGlowEmissionRate;

    [Token(Token = "0x6007B73")]
    [Address(RVA = "0x227EA70", Offset = "0x227D470", VA = "0x18227EA70")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B73 token=0x6007B73 RVA=0x227EA70");
    }

    [Token(Token = "0x6007B74")]
    [Address(RVA = "0x227EFB0", Offset = "0x227D9B0", VA = "0x18227EFB0")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B74 token=0x6007B74 RVA=0x227EFB0");
    }

    [Token(Token = "0x6007B75")]
    [Address(RVA = "0x227F000", Offset = "0x227DA00", VA = "0x18227F000")]
    private void GetJoystickInput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B75 token=0x6007B75 RVA=0x227F000");
    }

    [Token(Token = "0x6007B76")]
    [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
    public void SetRollInput(float rollInput)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B76 token=0x6007B76 RVA=0x715F10");
    }

    [Token(Token = "0x6007B77")]
    [Address(RVA = "0x227F030", Offset = "0x227DA30", VA = "0x18227F030")]
    public void SetThrustInput(bool isThrusting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B77 token=0x6007B77 RVA=0x227F030");
    }

    [Token(Token = "0x6007B78")]
    [Address(RVA = "0x227F060", Offset = "0x227DA60", VA = "0x18227F060")]
    private void Move()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B78 token=0x6007B78 RVA=0x227F060");
    }

    [Token(Token = "0x6007B79")]
    [Address(RVA = "0x227F610", Offset = "0x227E010", VA = "0x18227F610")]
    private void AdjustThrusterEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B79 token=0x6007B79 RVA=0x227F610");
    }

    [Token(Token = "0x6007B7A")]
    [Address(RVA = "0x227F7F0", Offset = "0x227E1F0", VA = "0x18227F7F0")]
    public SpaceshipMobileController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B7A token=0x6007B7A RVA=0x227F7F0");
    }
}
