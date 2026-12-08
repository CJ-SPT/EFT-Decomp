// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.Demos;

[Token(Token = "0x20014C1")]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public abstract class CharacterBase : MonoBehaviour
{
    [Token(Token = "0x4007DF0")]
    [FieldOffset(Offset = "0x20")]
    [Header("Base Parameters")]
    [Range(1f, 4f)]
    [SerializeField]
    protected float gravityMultiplier;

    [Token(Token = "0x4007DF1")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    protected float airborneThreshold;

    [Token(Token = "0x4007DF2")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float slopeStartAngle;

    [Token(Token = "0x4007DF3")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float slopeEndAngle;

    [Token(Token = "0x4007DF4")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float spherecastRadius;

    [Token(Token = "0x4007DF5")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private LayerMask groundLayers;

    [Token(Token = "0x4007DF6")]
    [FieldOffset(Offset = "0x38")]
    private PhysicsMaterial zeroFrictionMaterial;

    [Token(Token = "0x4007DF7")]
    [FieldOffset(Offset = "0x40")]
    private PhysicsMaterial highFrictionMaterial;

    [Token(Token = "0x4007DF8")]
    [FieldOffset(Offset = "0x48")]
    protected Rigidbody r;

    [Token(Token = "0x4007DF9")]
    protected const float half = 0.5f;

    [Token(Token = "0x4007DFA")]
    [FieldOffset(Offset = "0x50")]
    protected float originalHeight;

    [Token(Token = "0x4007DFB")]
    [FieldOffset(Offset = "0x54")]
    protected Vector3 originalCenter;

    [Token(Token = "0x4007DFC")]
    [FieldOffset(Offset = "0x60")]
    protected CapsuleCollider capsule;

    [Token(Token = "0x60085B0")]
    public abstract void Move(Vector3 deltaPosition);

    [Token(Token = "0x60085B1")]
    [Address(RVA = "0x238A9F0", Offset = "0x23893F0", VA = "0x18238A9F0", Slot = "5")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085B1 token=0x60085B1 RVA=0x238A9F0");
    }

    [Token(Token = "0x60085B2")]
    [Address(RVA = "0x238AF80", Offset = "0x2389980", VA = "0x18238AF80", Slot = "6")]
    protected virtual RaycastHit GetSpherecastHit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085B2 token=0x60085B2 RVA=0x238AF80");
    }

    [Token(Token = "0x60085B3")]
    [Address(RVA = "0x2388A10", Offset = "0x2387410", VA = "0x182388A10")]
    public float GetAngleFromForward(Vector3 worldDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085B3 token=0x60085B3 RVA=0x2388A10");
    }

    [Token(Token = "0x60085B4")]
    [Address(RVA = "0x238B260", Offset = "0x2389C60", VA = "0x18238B260")]
    protected void RigidbodyRotateAround(Vector3 point, Vector3 axis, float angle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085B4 token=0x60085B4 RVA=0x238B260");
    }

    [Token(Token = "0x60085B5")]
    [Address(RVA = "0x238B8C0", Offset = "0x238A2C0", VA = "0x18238B8C0")]
    protected void ScaleCapsule(float mlp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085B5 token=0x60085B5 RVA=0x238B8C0");
    }

    [Token(Token = "0x60085B6")]
    [Address(RVA = "0x238BC70", Offset = "0x238A670", VA = "0x18238BC70")]
    protected void HighFriction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085B6 token=0x60085B6 RVA=0x238BC70");
    }

    [Token(Token = "0x60085B7")]
    [Address(RVA = "0x238BCA0", Offset = "0x238A6A0", VA = "0x18238BCA0")]
    protected void ZeroFriction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085B7 token=0x60085B7 RVA=0x238BCA0");
    }

    [Token(Token = "0x60085B8")]
    [Address(RVA = "0x238BCD0", Offset = "0x238A6D0", VA = "0x18238BCD0")]
    protected float GetSlopeDamper(Vector3 velocity, Vector3 groundNormal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085B8 token=0x60085B8 RVA=0x238BCD0");
    }

    [Token(Token = "0x60085B9")]
    [Address(RVA = "0x238BD50", Offset = "0x238A750", VA = "0x18238BD50")]
    protected CharacterBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085B9 token=0x60085B9 RVA=0x238BD50");
    }
}
