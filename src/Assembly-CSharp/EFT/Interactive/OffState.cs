// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive.Commands;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x2003565")]
public sealed class OffState : LampState
{
    [Token(Token = "0x4011179")]
    [FieldOffset(Offset = "0x10")]
    private readonly LampController _lampController;

    [Token(Token = "0x401117A")]
    [FieldOffset(Offset = "0x18")]
    private readonly CommandContainer _commandContainer;

    [Token(Token = "0x401117B")]
    [FieldOffset(Offset = "0x20")]
    private readonly LampStateMachine _stateMachine;

    [Token(Token = "0x60147A2")]
    [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
    public OffState(LampController lampController, CommandContainer commandContainer, LampStateMachine stateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147A2 token=0x60147A2 RVA=0x8E6B80");
    }

    [Token(Token = "0x60147A3")]
    [Address(RVA = "0x138A610", Offset = "0x1389010", VA = "0x18138A610", Slot = "4")]
    public override void OnEnter(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147A3 token=0x60147A3 RVA=0x138A610");
    }

    [Token(Token = "0x60147A4")]
    [Address(RVA = "0x138A6C0", Offset = "0x13890C0", VA = "0x18138A6C0", Slot = "5")]
    public override LampState OnUpdate(float time, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147A4 token=0x60147A4 RVA=0x138A6C0");
    }

    [Token(Token = "0x60147A5")]
    [Address(RVA = "0x138A800", Offset = "0x1389200", VA = "0x18138A800")]
    private bool TodStateChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147A5 token=0x60147A5 RVA=0x138A800");
    }
}
