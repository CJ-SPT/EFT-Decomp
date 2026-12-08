// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BD1")]
public class JumpLandingState : MovementState
{
    [Token(Token = "0x400A1D1")]
    private const float MIN_SPEED = 0.35f;

    [Token(Token = "0x400A1D2")]
    [FieldOffset(Offset = "0xA0")]
    private Vector2 inputDirection;

    [Token(Token = "0x400A1D3")]
    [FieldOffset(Offset = "0xA8")]
    private float timeWithoutInput;

    [Token(Token = "0x400A1D4")]
    [FieldOffset(Offset = "0xAC")]
    private float allowedTimeWithoutInput;

    [Token(Token = "0x400A1D5")]
    [FieldOffset(Offset = "0xB0")]
    private bool denyMovement;

    [Token(Token = "0x600B69D")]
    [Address(RVA = "0x8A0810", Offset = "0x89F210", VA = "0x1808A0810")]
    public JumpLandingState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B69D token=0x600B69D RVA=0x8A0810");
    }

    [Token(Token = "0x600B69E")]
    [Address(RVA = "0x8A0870", Offset = "0x89F270", VA = "0x1808A0870", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B69E token=0x600B69E RVA=0x8A0870");
    }

    [Token(Token = "0x600B69F")]
    [Address(RVA = "0x8A0900", Offset = "0x89F300", VA = "0x1808A0900", Slot = "14")]
    protected override void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B69F token=0x600B69F RVA=0x8A0900");
    }

    [Token(Token = "0x600B6A0")]
    [Address(RVA = "0x8A0AD0", Offset = "0x89F4D0", VA = "0x1808A0AD0", Slot = "23")]
    public override void Move(Vector2 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B6A0 token=0x600B6A0 RVA=0x8A0AD0");
    }
}
