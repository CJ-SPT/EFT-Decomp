// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive.Commands;
using Il2CppDummyDll;
using Unity.Mathematics;

namespace EFT.Interactive;

[Token(Token = "0x2003566")]
public sealed class OnState : LampState
{
    [Token(Token = "0x401117C")]
    [FieldOffset(Offset = "0x10")]
    private readonly LampController _lampController;

    [Token(Token = "0x401117D")]
    [FieldOffset(Offset = "0x18")]
    private readonly LampStateMachine _stateMachine;

    [Token(Token = "0x401117E")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandContainer _commandContainer;

    [Token(Token = "0x401117F")]
    [FieldOffset(Offset = "0x28")]
    private Unity.Mathematics.Random _random;

    [Token(Token = "0x4011180")]
    [FieldOffset(Offset = "0x2C")]
    private float _initialFlickering;

    [Token(Token = "0x4011181")]
    [FieldOffset(Offset = "0x30")]
    private float _turnedOnFlickeringTarget;

    [Token(Token = "0x4011182")]
    [FieldOffset(Offset = "0x34")]
    private float _flickeringRestorationTime;

    [Token(Token = "0x4011183")]
    [FieldOffset(Offset = "0x38")]
    private float _normalFlickerTime;

    [Token(Token = "0x4011184")]
    [FieldOffset(Offset = "0x3C")]
    private float _turnedOnFlickering;

    [Token(Token = "0x4011185")]
    [FieldOffset(Offset = "0x40")]
    private bool _isDamaged;

    [Token(Token = "0x4011186")]
    [FieldOffset(Offset = "0x44")]
    private float _damageSparksTimeStamp;

    [Token(Token = "0x60147A6")]
    [Address(RVA = "0x138A940", Offset = "0x1389340", VA = "0x18138A940")]
    public OnState(LampController lampController, LampStateMachine stateMachine, CommandContainer commandContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147A6 token=0x60147A6 RVA=0x138A940");
    }

    [Token(Token = "0x60147A7")]
    [Address(RVA = "0x138AAF0", Offset = "0x13894F0", VA = "0x18138AAF0", Slot = "4")]
    public override void OnEnter(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147A7 token=0x60147A7 RVA=0x138AAF0");
    }

    [Token(Token = "0x60147A8")]
    [Address(RVA = "0x138AC90", Offset = "0x1389690", VA = "0x18138AC90", Slot = "5")]
    public override LampState OnUpdate(float time, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147A8 token=0x60147A8 RVA=0x138AC90");
    }

    [Token(Token = "0x60147A9")]
    [Address(RVA = "0x138B120", Offset = "0x1389B20", VA = "0x18138B120")]
    public void MakeDamage(float strength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147A9 token=0x60147A9 RVA=0x138B120");
    }

    [Token(Token = "0x60147AA")]
    [Address(RVA = "0x138B220", Offset = "0x1389C20", VA = "0x18138B220")]
    private bool TodStateChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147AA token=0x60147AA RVA=0x138B220");
    }
}
