// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive.Commands;
using Il2CppDummyDll;
using Unity.Mathematics;

namespace EFT.Interactive;

[Token(Token = "0x2003568")]
public sealed class TurningOnState : LampState
{
    [Token(Token = "0x401118D")]
    [FieldOffset(Offset = "0x10")]
    private readonly LampController _lampController;

    [Token(Token = "0x401118E")]
    [FieldOffset(Offset = "0x18")]
    private readonly LampStateMachine _stateMachine;

    [Token(Token = "0x401118F")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandContainer _commandContainer;

    [Token(Token = "0x4011190")]
    [FieldOffset(Offset = "0x28")]
    private Unity.Mathematics.Random _random;

    [Token(Token = "0x4011191")]
    [FieldOffset(Offset = "0x2C")]
    private float _turnedOnLength;

    [Token(Token = "0x4011192")]
    [FieldOffset(Offset = "0x30")]
    private float _completeTime;

    [Token(Token = "0x60147AF")]
    [Address(RVA = "0x138B6D0", Offset = "0x138A0D0", VA = "0x18138B6D0")]
    public TurningOnState(LampController lampController, LampStateMachine stateMachine, CommandContainer commandContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147AF token=0x60147AF RVA=0x138B6D0");
    }

    [Token(Token = "0x60147B0")]
    [Address(RVA = "0x138B810", Offset = "0x138A210", VA = "0x18138B810", Slot = "4")]
    public override void OnEnter(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147B0 token=0x60147B0 RVA=0x138B810");
    }

    [Token(Token = "0x60147B1")]
    [Address(RVA = "0x138BA40", Offset = "0x138A440", VA = "0x18138BA40", Slot = "5")]
    public override LampState OnUpdate(float time, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147B1 token=0x60147B1 RVA=0x138BA40");
    }
}
