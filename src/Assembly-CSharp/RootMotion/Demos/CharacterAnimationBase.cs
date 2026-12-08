// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.Demos;

[Token(Token = "0x20014BE")]
public abstract class CharacterAnimationBase : MonoBehaviour
{
    [Token(Token = "0x4007DDD")]
    [FieldOffset(Offset = "0x20")]
    public bool smoothFollow;

    [Token(Token = "0x4007DDE")]
    [FieldOffset(Offset = "0x24")]
    public float smoothFollowSpeed;

    [Token(Token = "0x4007DDF")]
    [FieldOffset(Offset = "0x28")]
    private Vector3 lastPosition;

    [Token(Token = "0x4007DE0")]
    [FieldOffset(Offset = "0x34")]
    private Vector3 localPosition;

    [Token(Token = "0x4007DE1")]
    [FieldOffset(Offset = "0x40")]
    private Quaternion localRotation;

    [Token(Token = "0x4007DE2")]
    [FieldOffset(Offset = "0x50")]
    private Quaternion lastRotation;

    [Token(Token = "0x170013AE")]
    public virtual bool animationGrounded
    {
        [Token(Token = "0x60085A1")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "5")]
        get
        {
            // Reimplemented token=0x060085A1 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x60085A0")]
    [Address(RVA = "0x11FD4B0", Offset = "0x11FBEB0", VA = "0x1811FD4B0", Slot = "4")]
    public virtual Vector3 GetPivotPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085A0 token=0x60085A0 RVA=0x11FD4B0");
    }

    [Token(Token = "0x60085A2")]
    [Address(RVA = "0x2388A10", Offset = "0x2387410", VA = "0x182388A10")]
    public float GetAngleFromForward(Vector3 worldDirection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085A2 token=0x60085A2 RVA=0x2388A10");
    }

    [Token(Token = "0x60085A3")]
    [Address(RVA = "0x2388B00", Offset = "0x2387500", VA = "0x182388B00", Slot = "6")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085A3 token=0x60085A3 RVA=0x2388B00");
    }

    [Token(Token = "0x60085A4")]
    [Address(RVA = "0x2389290", Offset = "0x2387C90", VA = "0x182389290", Slot = "7")]
    protected virtual void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085A4 token=0x60085A4 RVA=0x2389290");
    }

    [Token(Token = "0x60085A5")]
    [Address(RVA = "0x23899C0", Offset = "0x23883C0", VA = "0x1823899C0")]
    protected CharacterAnimationBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085A5 token=0x60085A5 RVA=0x23899C0");
    }
}
