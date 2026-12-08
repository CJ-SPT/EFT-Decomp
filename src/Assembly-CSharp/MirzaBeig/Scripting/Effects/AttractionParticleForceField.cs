// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects;

[Token(Token = "0x2001390")]
[AddComponentMenu("Effects/Particle Force Fields/Attraction Particle Force Field")]
public class AttractionParticleForceField : ParticleForceField
{
    [Token(Token = "0x4007807")]
    [FieldOffset(Offset = "0xC0")]
    [Header("ForceField Controls")]
    [Tooltip("Tether force based on linear inverse particle distance to force field center.")]
    public float arrivalRadius;

    [Token(Token = "0x4007808")]
    [FieldOffset(Offset = "0xC4")]
    [Tooltip("Dead zone from force field center in which no additional force is applied.")]
    public float arrivedRadius;

    [Token(Token = "0x4007809")]
    [FieldOffset(Offset = "0xC8")]
    private float arrivalRadiusSqr;

    [Token(Token = "0x400780A")]
    [FieldOffset(Offset = "0xCC")]
    private float arrivedRadiusSqr;

    [Token(Token = "0x6007EC1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EC1 token=0x6007EC1 RVA=0x6C2000");
    }

    [Token(Token = "0x6007EC2")]
    [Address(RVA = "0x2311F90", Offset = "0x2310990", VA = "0x182311F90", Slot = "5")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EC2 token=0x6007EC2 RVA=0x2311F90");
    }

    [Token(Token = "0x6007EC3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EC3 token=0x6007EC3 RVA=0x6C2000");
    }

    [Token(Token = "0x6007EC4")]
    [Address(RVA = "0x2311FA0", Offset = "0x23109A0", VA = "0x182311FA0", Slot = "9")]
    protected override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EC4 token=0x6007EC4 RVA=0x2311FA0");
    }

    [Token(Token = "0x6007EC5")]
    [Address(RVA = "0x2308220", Offset = "0x2306C20", VA = "0x182308220", Slot = "7")]
    protected override Vector3 GetForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EC5 token=0x6007EC5 RVA=0x2308220");
    }

    [Token(Token = "0x6007EC6")]
    [Address(RVA = "0x2308510", Offset = "0x2306F10", VA = "0x182308510", Slot = "10")]
    protected override void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EC6 token=0x6007EC6 RVA=0x2308510");
    }

    [Token(Token = "0x6007EC7")]
    [Address(RVA = "0x23120B0", Offset = "0x2310AB0", VA = "0x1823120B0")]
    public AttractionParticleForceField()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EC7 token=0x6007EC7 RVA=0x23120B0");
    }
}
