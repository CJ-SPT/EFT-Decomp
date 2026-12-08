// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A3E")]
public abstract class BaseObservedPlayerState : BaseMovementState
{
    [Token(Token = "0x400E92B")]
    [FieldOffset(Offset = "0x48")]
    protected IObservedPlayerStateContext _context;

    [Token(Token = "0x400E92C")]
    [FieldOffset(Offset = "0x50")]
    private float _smoothedFootRotation;

    [Token(Token = "0x60107B6")]
    [Address(RVA = "0xF066E0", Offset = "0xF050E0", VA = "0x180F066E0")]
    protected BaseObservedPlayerState(IObservedPlayerStateContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107B6 token=0x60107B6 RVA=0xF066E0");
    }

    [Token(Token = "0x60107B7")]
    [Address(RVA = "0xF44FA0", Offset = "0xF439A0", VA = "0x180F44FA0", Slot = "6")]
    public override void OnStateEnter(float stateInfoNormalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107B7 token=0x60107B7 RVA=0xF44FA0");
    }

    [Token(Token = "0x60107B8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public override void OnStateExit(float stateInfoNormalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107B8 token=0x60107B8 RVA=0x6C2000");
    }

    [Token(Token = "0x60107B9")]
    [Address(RVA = "0xBAC010", Offset = "0xBAAA10", VA = "0x180BAC010", Slot = "8")]
    public override void OnStateMove(float stateInfoNormalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107B9 token=0x60107B9 RVA=0xBAC010");
    }

    [Token(Token = "0x60107BA")]
    [Address(RVA = "0xF450B0", Offset = "0xF43AB0", VA = "0x180F450B0", Slot = "12")]
    public override void AssignAnimatorPose(AnimatorPose firstPersonPose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107BA token=0x60107BA RVA=0xF450B0");
    }

    [Token(Token = "0x60107BB")]
    [Address(RVA = "0xF45130", Offset = "0xF43B30", VA = "0x180F45130", Slot = "13")]
    protected virtual void DefaultUpdateBodyRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107BB token=0x60107BB RVA=0xF45130");
    }

    [Token(Token = "0x60107BC")]
    [Address(RVA = "0x6C36D0", Offset = "0x6C20D0", VA = "0x1806C36D0", Slot = "14")]
    public virtual ObservedPlayerAnimatorModel ProcessCommand(ObservedPlayerAnimatorModel model, EPlayerState command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107BC token=0x60107BC RVA=0x6C36D0");
    }
}
