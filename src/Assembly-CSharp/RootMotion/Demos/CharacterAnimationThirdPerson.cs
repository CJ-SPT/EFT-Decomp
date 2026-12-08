// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.Demos;

[Token(Token = "0x20014C0")]
[RequireComponent(typeof(Animator))]
public class CharacterAnimationThirdPerson : CharacterAnimationBase
{
    [Token(Token = "0x4007DE7")]
    [FieldOffset(Offset = "0x60")]
    public CharacterThirdPerson characterController;

    [Token(Token = "0x4007DE8")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float turnSensitivity;

    [Token(Token = "0x4007DE9")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    private float turnSpeed;

    [Token(Token = "0x4007DEA")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private float runCycleLegOffset;

    [Token(Token = "0x4007DEB")]
    [FieldOffset(Offset = "0x74")]
    [Range(0.1f, 3f)]
    [SerializeField]
    private float animSpeedMultiplier;

    [Token(Token = "0x4007DEC")]
    [FieldOffset(Offset = "0x78")]
    protected Animator animator;

    [Token(Token = "0x4007DED")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 lastForward;

    [Token(Token = "0x4007DEE")]
    private const string groundedDirectional = "Grounded Directional";

    [Token(Token = "0x4007DEF")]
    private const string groundedStrafe = "Grounded Strafe";

    [Token(Token = "0x170013AF")]
    public override bool animationGrounded
    {
        [Token(Token = "0x60085AC")]
        [Address(RVA = "0x238A030", Offset = "0x2388A30", VA = "0x18238A030", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085AC token=0x60085AC RVA=0x238A030"); }
    }

    [Token(Token = "0x60085AA")]
    [Address(RVA = "0x2389E80", Offset = "0x2388880", VA = "0x182389E80", Slot = "6")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085AA token=0x60085AA RVA=0x2389E80");
    }

    [Token(Token = "0x60085AB")]
    [Address(RVA = "0x2389F60", Offset = "0x2388960", VA = "0x182389F60", Slot = "4")]
    public override Vector3 GetPivotPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085AB token=0x60085AB RVA=0x2389F60");
    }

    [Token(Token = "0x60085AD")]
    [Address(RVA = "0x238A240", Offset = "0x2388C40", VA = "0x18238A240", Slot = "8")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085AD token=0x60085AD RVA=0x238A240");
    }

    [Token(Token = "0x60085AE")]
    [Address(RVA = "0x238A880", Offset = "0x2389280", VA = "0x18238A880")]
    private void OnAnimatorMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085AE token=0x60085AE RVA=0x238A880");
    }

    [Token(Token = "0x60085AF")]
    [Address(RVA = "0x238A980", Offset = "0x2389380", VA = "0x18238A980")]
    public CharacterAnimationThirdPerson()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060085AF token=0x60085AF RVA=0x238A980");
    }
}
