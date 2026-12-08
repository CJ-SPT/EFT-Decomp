// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animations;

[Token(Token = "0x2002998")]
public class PlayerSpring : MonoBehaviour
{
    [NonSerialized]
    [Token(Token = "0x400E54C")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    public WeaponPrefab.AimPlane DefaultAimPlane;

    [NonSerialized]
    [Token(Token = "0x400E54D")]
    [FieldOffset(Offset = "0x28")]
    [HideInInspector]
    public WeaponPrefab.AimPlane[] CustomAimPlanes;

    [NonSerialized]
    [Token(Token = "0x400E54E")]
    [FieldOffset(Offset = "0x30")]
    [HideInInspector]
    public WeaponPrefab.AimPlane FarPlane;

    [Token(Token = "0x400E54F")]
    [FieldOffset(Offset = "0x38")]
    public Spring HandsPosition;

    [Token(Token = "0x400E550")]
    [FieldOffset(Offset = "0x40")]
    public Spring HandsRotation;

    [Token(Token = "0x400E551")]
    [FieldOffset(Offset = "0x48")]
    public Spring CameraRotation;

    [Token(Token = "0x400E552")]
    [FieldOffset(Offset = "0x50")]
    public Spring CameraPosition;

    [Token(Token = "0x400E553")]
    [FieldOffset(Offset = "0x58")]
    public BetterSpring SwaySpring;

    [Token(Token = "0x400E554")]
    [FieldOffset(Offset = "0x60")]
    public Transform TrackingTransform;

    [Token(Token = "0x400E555")]
    [FieldOffset(Offset = "0x68")]
    public Transform WeaponRootAnim;

    [Token(Token = "0x400E556")]
    [FieldOffset(Offset = "0x70")]
    public Transform CameraTransform;

    [Token(Token = "0x400E557")]
    [FieldOffset(Offset = "0x78")]
    public Transform WeaponRoot;

    [Token(Token = "0x400E558")]
    [FieldOffset(Offset = "0x80")]
    public Transform Weapon;

    [Token(Token = "0x400E559")]
    [FieldOffset(Offset = "0x88")]
    public Transform Fireport;

    [Token(Token = "0x400E55A")]
    [FieldOffset(Offset = "0x90")]
    public Transform CameraAnimatedFP;

    [Token(Token = "0x400E55B")]
    [FieldOffset(Offset = "0x98")]
    public Transform CameraAnimatedTP;

    [Token(Token = "0x400E55C")]
    [FieldOffset(Offset = "0xA0")]
    public Vector3 RotationCenter;

    [Token(Token = "0x400E55D")]
    [FieldOffset(Offset = "0xAC")]
    public Vector3 RotationCenterWoStock;

    [Token(Token = "0x400E55E")]
    [FieldOffset(Offset = "0xB8")]
    public Vector3 RecoilPivot;

    [Token(Token = "0x400E55F")]
    [FieldOffset(Offset = "0xC4")]
    public Vector3 MountingRotationCenter;

    [Token(Token = "0x400E560")]
    [FieldOffset(Offset = "0xD0")]
    public Vector3 MountingRotationCenterBipods;

    [Token(Token = "0x400E561")]
    [FieldOffset(Offset = "0xDC")]
    public Vector3 CameraOffset;

    [Token(Token = "0x400E562")]
    [FieldOffset(Offset = "0xE8")]
    public Transform RootJoint;

    [Token(Token = "0x60102B9")]
    [Address(RVA = "0xEE50C0", Offset = "0xEE3AC0", VA = "0x180EE50C0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102B9 token=0x60102B9 RVA=0xEE50C0");
    }

    [Token(Token = "0x60102BA")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PlayerSpring()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060102BA token=0x60102BA RVA=0x6C3700");
    }
}
