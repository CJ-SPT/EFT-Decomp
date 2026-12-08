// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.Demos;

[Token(Token = "0x20014BF")]
[RequireComponent(typeof(Animator))]
public class CharacterAnimationSimple : CharacterAnimationBase
{
    [Token(Token = "0x4007DE3")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private CharacterThirdPerson characterController;

    [Token(Token = "0x4007DE4")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float pivotOffset;

    [Token(Token = "0x4007DE5")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private AnimationCurve moveSpeed;

    [Token(Token = "0x4007DE6")]
    [FieldOffset(Offset = "0x78")]
    private Animator animator;

    [Token(Token = "0x60085A6")]
    [Address(RVA = "0x2389A10", Offset = "0x2388410", VA = "0x182389A10", Slot = "6")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085A6 token=0x60085A6 RVA=0x2389A10");
    }

    [Token(Token = "0x60085A7")]
    [Address(RVA = "0x2389AB0", Offset = "0x23884B0", VA = "0x182389AB0", Slot = "4")]
    public override Vector3 GetPivotPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085A7 token=0x60085A7 RVA=0x2389AB0");
    }

    [Token(Token = "0x60085A8")]
    [Address(RVA = "0x2389CC0", Offset = "0x23886C0", VA = "0x182389CC0")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085A8 token=0x60085A8 RVA=0x2389CC0");
    }

    [Token(Token = "0x60085A9")]
    [Address(RVA = "0x23899C0", Offset = "0x23883C0", VA = "0x1823899C0")]
    public CharacterAnimationSimple()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085A9 token=0x60085A9 RVA=0x23899C0");
    }
}
