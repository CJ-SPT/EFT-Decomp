// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001316")]
public class SpaceshipController : MonoBehaviour
{
    [Token(Token = "0x4007441")]
    [FieldOffset(Offset = "0x20")]
    public float engineTorque;

    [Token(Token = "0x4007442")]
    [FieldOffset(Offset = "0x24")]
    public float enginePower;

    [Token(Token = "0x4007443")]
    [FieldOffset(Offset = "0x28")]
    private Rigidbody shipRigidbody;

    [Token(Token = "0x4007444")]
    [FieldOffset(Offset = "0x30")]
    private float rollInput;

    [Token(Token = "0x4007445")]
    [FieldOffset(Offset = "0x34")]
    private float thrustInput;

    [Token(Token = "0x4007446")]
    [FieldOffset(Offset = "0x38")]
    private float pitchInput;

    [Token(Token = "0x4007447")]
    [FieldOffset(Offset = "0x3C")]
    private float yawInput;

    [Token(Token = "0x4007448")]
    [FieldOffset(Offset = "0x40")]
    private ParticleSystem.EmissionModule engineThrusterEmission;

    [Token(Token = "0x4007449")]
    [FieldOffset(Offset = "0x48")]
    private ParticleSystem.EmissionModule engineGlowEmission;

    [Token(Token = "0x400744A")]
    [FieldOffset(Offset = "0x50")]
    private Light engineGlowLight;

    [Token(Token = "0x400744B")]
    [FieldOffset(Offset = "0x58")]
    private float originalThrusterEmissionRate;

    [Token(Token = "0x400744C")]
    [FieldOffset(Offset = "0x5C")]
    private float originalGlowEmissionRate;

    [Token(Token = "0x6007BE1")]
    [Address(RVA = "0x2289370", Offset = "0x2287D70", VA = "0x182289370")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BE1 token=0x6007BE1 RVA=0x2289370");
    }

    [Token(Token = "0x6007BE2")]
    [Address(RVA = "0x22898B0", Offset = "0x22882B0", VA = "0x1822898B0")]
    private void FixedUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BE2 token=0x6007BE2 RVA=0x22898B0");
    }

    [Token(Token = "0x6007BE3")]
    [Address(RVA = "0x2289A00", Offset = "0x2288400", VA = "0x182289A00")]
    private void GetInputs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BE3 token=0x6007BE3 RVA=0x2289A00");
    }

    [Token(Token = "0x6007BE4")]
    [Address(RVA = "0x2289B50", Offset = "0x2288550", VA = "0x182289B50")]
    private void Move()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BE4 token=0x6007BE4 RVA=0x2289B50");
    }

    [Token(Token = "0x6007BE5")]
    [Address(RVA = "0x228A100", Offset = "0x2288B00", VA = "0x18228A100")]
    private void AdjustThrusterEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BE5 token=0x6007BE5 RVA=0x228A100");
    }

    [Token(Token = "0x6007BE6")]
    [Address(RVA = "0x227F7F0", Offset = "0x227E1F0", VA = "0x18227F7F0")]
    public SpaceshipController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007BE6 token=0x6007BE6 RVA=0x227F7F0");
    }
}
