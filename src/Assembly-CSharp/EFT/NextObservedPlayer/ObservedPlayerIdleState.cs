// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A47")]
public class ObservedPlayerIdleState : BaseObservedPlayerState
{
    [Token(Token = "0x400E93F")]
    [FieldOffset(Offset = "0x58")]
    private bool _inTurn;

    [Token(Token = "0x400E940")]
    [FieldOffset(Offset = "0x5C")]
    private float _timeOnEnter;

    [Token(Token = "0x6010804")]
    [Address(RVA = "0xF066E0", Offset = "0xF050E0", VA = "0x180F066E0")]
    public ObservedPlayerIdleState(IObservedPlayerStateContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010804 token=0x6010804 RVA=0xF066E0");
    }

    [Token(Token = "0x6010805")]
    [Address(RVA = "0xF46B10", Offset = "0xF45510", VA = "0x180F46B10", Slot = "8")]
    public override void OnStateMove(float stateInfoNormalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010805 token=0x6010805 RVA=0xF46B10");
    }

    [Token(Token = "0x6010806")]
    [Address(RVA = "0xF46E80", Offset = "0xF45880", VA = "0x180F46E80", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010806 token=0x6010806 RVA=0xF46E80");
    }

    [Token(Token = "0x6010807")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    protected override void DefaultUpdateBodyRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010807 token=0x6010807 RVA=0x6C2000");
    }

    [Token(Token = "0x6010808")]
    [Address(RVA = "0xF46F20", Offset = "0xF45920", VA = "0x180F46F20", Slot = "14")]
    public override ObservedPlayerAnimatorModel ProcessCommand(ObservedPlayerAnimatorModel model, EPlayerState command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010808 token=0x6010808 RVA=0xF46F20");
    }

    [Token(Token = "0x6010809")]
    [Address(RVA = "0xF470E0", Offset = "0xF45AE0", VA = "0x180F470E0")]
    private void ResetFlags()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010809 token=0x6010809 RVA=0xF470E0");
    }
}
