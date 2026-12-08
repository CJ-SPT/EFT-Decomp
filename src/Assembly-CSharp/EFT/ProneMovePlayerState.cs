// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BE9")]
public class ProneMovePlayerState : MovePlayerState
{
    [Token(Token = "0x400A343")]
    [FieldOffset(Offset = "0x150")]
    private float _depenetration;

    [Token(Token = "0x400A344")]
    [FieldOffset(Offset = "0x154")]
    private bool _isProneSprint;

    [Token(Token = "0x17001BE7")]
    protected override float velocityThreshold
    {
        [Token(Token = "0x600B939")]
        [Address(RVA = "0x8ABDB0", Offset = "0x8AA7B0", VA = "0x1808ABDB0", Slot = "48")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B939 token=0x600B939 RVA=0x8ABDB0"); }
    }

    [Token(Token = "0x600B938")]
    [Address(RVA = "0x8ABD50", Offset = "0x8AA750", VA = "0x1808ABD50")]
    public ProneMovePlayerState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B938 token=0x600B938 RVA=0x8ABD50");
    }

    [Token(Token = "0x600B93A")]
    [Address(RVA = "0x8ABDC0", Offset = "0x8AA7C0", VA = "0x1808ABDC0", Slot = "38")]
    public override void Prone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B93A token=0x600B93A RVA=0x8ABDC0");
    }

    [Token(Token = "0x600B93B")]
    [Address(RVA = "0x7C5C60", Offset = "0x7C4660", VA = "0x1807C5C60", Slot = "36")]
    public override void Jump()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B93B token=0x600B93B RVA=0x7C5C60");
    }

    [Token(Token = "0x600B93C")]
    [Address(RVA = "0x7C5C60", Offset = "0x7C4660", VA = "0x1807C5C60", Slot = "31")]
    public override void ChangePose(float poseDelta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B93C token=0x600B93C RVA=0x7C5C60");
    }

    [Token(Token = "0x600B93D")]
    [Address(RVA = "0x8AAB50", Offset = "0x8A9550", VA = "0x1808AAB50", Slot = "46")]
    public override void BlindFire(int b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B93D token=0x600B93D RVA=0x8AAB50");
    }

    [Token(Token = "0x600B93E")]
    [Address(RVA = "0x8ABE20", Offset = "0x8AA820", VA = "0x1808ABE20", Slot = "34")]
    public override void SetTilt(float tilt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B93E token=0x600B93E RVA=0x8ABE20");
    }

    [Token(Token = "0x600B93F")]
    [Address(RVA = "0x8ABE30", Offset = "0x8AA830", VA = "0x1808ABE30", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B93F token=0x600B93F RVA=0x8ABE30");
    }

    [Token(Token = "0x600B940")]
    [Address(RVA = "0x8ABF10", Offset = "0x8AA910", VA = "0x1808ABF10", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B940 token=0x600B940 RVA=0x8ABF10");
    }

    [Token(Token = "0x600B941")]
    [Address(RVA = "0x8ABF80", Offset = "0x8AA980", VA = "0x1808ABF80", Slot = "24")]
    public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B941 token=0x600B941 RVA=0x8ABF80");
    }

    [Token(Token = "0x600B942")]
    [Address(RVA = "0x8AC1E0", Offset = "0x8AABE0", VA = "0x1808AC1E0", Slot = "17")]
    protected override void LimitMotion(ref Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B942 token=0x600B942 RVA=0x8AC1E0");
    }

    [Token(Token = "0x600B943")]
    [Address(RVA = "0x8AC250", Offset = "0x8AAC50", VA = "0x1808AC250", Slot = "40")]
    public override void EnableSprint(bool enabled, bool isToggle = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B943 token=0x600B943 RVA=0x8AC250");
    }

    [Token(Token = "0x600B944")]
    [Address(RVA = "0x8AC260", Offset = "0x8AAC60", VA = "0x1808AC260", Slot = "14")]
    protected override void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B944 token=0x600B944 RVA=0x8AC260");
    }
}
