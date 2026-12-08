// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ZombieMovementStates;

[Token(Token = "0x20028CD")]
public class MoveZombieState : MovementState
{
    [Token(Token = "0x400E3E8")]
    [FieldOffset(Offset = "0xA0")]
    private float _timeWithoutInput;

    [Token(Token = "0x400E3E9")]
    [FieldOffset(Offset = "0xA4")]
    private float _smoothedYawRotation;

    [Token(Token = "0x6010047")]
    [Address(RVA = "0xEC9EF0", Offset = "0xEC88F0", VA = "0x180EC9EF0")]
    public MoveZombieState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010047 token=0x6010047 RVA=0xEC9EF0");
    }

    [Token(Token = "0x6010048")]
    [Address(RVA = "0xECA580", Offset = "0xEC8F80", VA = "0x180ECA580", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010048 token=0x6010048 RVA=0xECA580");
    }

    [Token(Token = "0x6010049")]
    [Address(RVA = "0xECA5F0", Offset = "0xEC8FF0", VA = "0x180ECA5F0", Slot = "14")]
    protected override void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010049 token=0x6010049 RVA=0xECA5F0");
    }

    [Token(Token = "0x601004A")]
    [Address(RVA = "0xECA830", Offset = "0xEC9230", VA = "0x180ECA830", Slot = "48")]
    protected virtual void UpdateRotationAndPosition(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601004A token=0x601004A RVA=0xECA830");
    }

    [Token(Token = "0x601004B")]
    [Address(RVA = "0xECA870", Offset = "0xEC9270", VA = "0x180ECA870")]
    private void UpdateRotation(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601004B token=0x601004B RVA=0xECA870");
    }

    [Token(Token = "0x601004C")]
    [Address(RVA = "0xECAC50", Offset = "0xEC9650", VA = "0x180ECAC50", Slot = "49")]
    protected virtual void UpdatePosition(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601004C token=0x601004C RVA=0xECAC50");
    }

    [Token(Token = "0x601004D")]
    [Address(RVA = "0xECACD0", Offset = "0xEC96D0", VA = "0x180ECACD0", Slot = "50")]
    protected virtual bool HasNoInputForLongTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601004D token=0x601004D RVA=0xECACD0");
    }

    [Token(Token = "0x601004E")]
    [Address(RVA = "0xECAD00", Offset = "0xEC9700", VA = "0x180ECAD00", Slot = "23")]
    public override void Move(Vector2 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601004E token=0x601004E RVA=0xECAD00");
    }

    [Token(Token = "0x601004F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "32")]
    public override void ChangeSpeed(float speedDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601004F token=0x601004F RVA=0x6C2000");
    }
}
