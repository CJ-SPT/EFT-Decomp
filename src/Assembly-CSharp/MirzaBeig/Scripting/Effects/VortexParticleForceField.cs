// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects;

[Token(Token = "0x2001396")]
[AddComponentMenu("Effects/Particle Force Fields/Vortex Particle Force Field")]
public class VortexParticleForceField : ParticleForceField
{
    [Token(Token = "0x4007837")]
    [FieldOffset(Offset = "0xC0")]
    private Vector3 axisOfRotation;

    [Token(Token = "0x4007838")]
    [FieldOffset(Offset = "0xCC")]
    [Header("ForceField Controls")]
    [Tooltip(
        "Internal offset for the axis of rotation.\n\nUseful if the force field and particle system are on the same game object, and you need a seperate rotation for the system, and the affector, but don't want to make the two different game objects."
    )]
    public Vector3 axisOfRotationOffset;

    [Token(Token = "0x6007EE7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EE7 token=0x6007EE7 RVA=0x6C2000");
    }

    [Token(Token = "0x6007EE8")]
    [Address(RVA = "0x2311F90", Offset = "0x2310990", VA = "0x182311F90", Slot = "5")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EE8 token=0x6007EE8 RVA=0x2311F90");
    }

    [Token(Token = "0x6007EE9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    protected override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EE9 token=0x6007EE9 RVA=0x6C2000");
    }

    [Token(Token = "0x6007EEA")]
    [Address(RVA = "0x2317420", Offset = "0x2315E20", VA = "0x182317420", Slot = "9")]
    protected override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EEA token=0x6007EEA RVA=0x2317420");
    }

    [Token(Token = "0x6007EEB")]
    [Address(RVA = "0x230FD40", Offset = "0x230E740", VA = "0x18230FD40")]
    private void UpdateAxisOfRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EEB token=0x6007EEB RVA=0x230FD40");
    }

    [Token(Token = "0x6007EEC")]
    [Address(RVA = "0x230FFF0", Offset = "0x230E9F0", VA = "0x18230FFF0", Slot = "6")]
    protected override void PerParticleSystemSetup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EEC token=0x6007EEC RVA=0x230FFF0");
    }

    [Token(Token = "0x6007EED")]
    [Address(RVA = "0x2310000", Offset = "0x230EA00", VA = "0x182310000", Slot = "7")]
    protected override Vector3 GetForce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EED token=0x6007EED RVA=0x2310000");
    }

    [Token(Token = "0x6007EEE")]
    [Address(RVA = "0x2317430", Offset = "0x2315E30", VA = "0x182317430", Slot = "10")]
    protected override void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EEE token=0x6007EEE RVA=0x2317430");
    }

    [Token(Token = "0x6007EEF")]
    [Address(RVA = "0x2317890", Offset = "0x2316290", VA = "0x182317890")]
    public VortexParticleForceField()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007EEF token=0x6007EEF RVA=0x2317890");
    }
}
