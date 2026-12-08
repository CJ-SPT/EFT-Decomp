// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A44")]
public sealed class ObservedPlayerDoorBreachState : BaseObservedPlayerState
{
    [Token(Token = "0x400E939")]
    private const float KICK_TIME = 0.45f;

    [Token(Token = "0x400E93A")]
    [FieldOffset(Offset = "0x58")]
    private bool _breached;

    [Token(Token = "0x60107EF")]
    [Address(RVA = "0xF066E0", Offset = "0xF050E0", VA = "0x180F066E0")]
    public ObservedPlayerDoorBreachState(IObservedPlayerStateContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107EF token=0x60107EF RVA=0xF066E0");
    }

    [Token(Token = "0x60107F0")]
    [Address(RVA = "0xF45C10", Offset = "0xF44610", VA = "0x180F45C10", Slot = "6")]
    public override void OnStateEnter(float stateInfoNormalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107F0 token=0x60107F0 RVA=0xF45C10");
    }

    [Token(Token = "0x60107F1")]
    [Address(RVA = "0xF45C30", Offset = "0xF44630", VA = "0x180F45C30", Slot = "8")]
    public override void OnStateMove(float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107F1 token=0x60107F1 RVA=0xF45C30");
    }

    [Token(Token = "0x60107F2")]
    [Address(RVA = "0xF45C80", Offset = "0xF44680", VA = "0x180F45C80")]
    private void OnBreach()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107F2 token=0x60107F2 RVA=0xF45C80");
    }

    [Token(Token = "0x60107F3")]
    [Address(RVA = "0xF45E20", Offset = "0xF44820", VA = "0x180F45E20", Slot = "7")]
    public override void OnStateExit(float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107F3 token=0x60107F3 RVA=0xF45E20");
    }

    [Token(Token = "0x60107F4")]
    [Address(RVA = "0xF45E30", Offset = "0xF44830", VA = "0x180F45E30", Slot = "14")]
    public override ObservedPlayerAnimatorModel ProcessCommand(ObservedPlayerAnimatorModel model, EPlayerState command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107F4 token=0x60107F4 RVA=0xF45E30");
    }

    [Token(Token = "0x60107F5")]
    [Address(RVA = "0xF45E90", Offset = "0xF44890", VA = "0x180F45E90")]
    private void CompleteState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107F5 token=0x60107F5 RVA=0xF45E90");
    }

    [Token(Token = "0x60107F6")]
    [Address(RVA = "0xF45EB0", Offset = "0xF448B0", VA = "0x180F45EB0")]
    private void ResetAnimFlags()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107F6 token=0x60107F6 RVA=0xF45EB0");
    }
}
