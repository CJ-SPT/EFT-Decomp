// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BE6")]
public class PickUpState : MovementState
{
    [Token(Token = "0x400A33A")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private float _timeForPikupAnimation;

    [Token(Token = "0x400A33B")]
    [FieldOffset(Offset = "0xA4")]
    private float _enterTime;

    [Token(Token = "0x400A33C")]
    [FieldOffset(Offset = "0xA8")]
    private float _initLevel;

    [Token(Token = "0x600B925")]
    [Address(RVA = "0x8AB290", Offset = "0x8A9C90", VA = "0x1808AB290")]
    public PickUpState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B925 token=0x600B925 RVA=0x8AB290");
    }

    [Token(Token = "0x600B926")]
    [Address(RVA = "0x8AB300", Offset = "0x8A9D00", VA = "0x1808AB300", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B926 token=0x600B926 RVA=0x8AB300");
    }

    [Token(Token = "0x600B927")]
    [Address(RVA = "0x8AB530", Offset = "0x8A9F30", VA = "0x1808AB530", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B927 token=0x600B927 RVA=0x8AB530");
    }

    [Token(Token = "0x600B928")]
    [Address(RVA = "0x8AB600", Offset = "0x8AA000", VA = "0x1808AB600", Slot = "14")]
    protected override void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B928 token=0x600B928 RVA=0x8AB600");
    }

    [Token(Token = "0x600B929")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "31")]
    public override void ChangePose(float poseDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B929 token=0x600B929 RVA=0x6C2000");
    }

    [Token(Token = "0x600B92A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
    public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B92A token=0x600B92A RVA=0x6C2000");
    }

    [Token(Token = "0x600B92B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "34")]
    public override void SetTilt(float tilt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B92B token=0x600B92B RVA=0x6C2000");
    }

    [Token(Token = "0x600B92C")]
    [Address(RVA = "0x8AB740", Offset = "0x8AA140", VA = "0x1808AB740", Slot = "26")]
    public override void Pickup(bool enabled, [CanBeNull] Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B92C token=0x600B92C RVA=0x8AB740");
    }

    [Token(Token = "0x600B92D")]
    [Address(RVA = "0x8AB740", Offset = "0x8AA140", VA = "0x1808AB740", Slot = "27")]
    public override void Examine(bool enabled, [CanBeNull] Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B92D token=0x600B92D RVA=0x8AB740");
    }
}
