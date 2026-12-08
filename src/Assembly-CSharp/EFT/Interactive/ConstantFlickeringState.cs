// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive.Commands;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x200355F")]
public sealed class ConstantFlickeringState : LampState
{
    [Token(Token = "0x401116A")]
    [FieldOffset(Offset = "0x10")]
    private readonly LampController _lampController;

    [Token(Token = "0x401116B")]
    [FieldOffset(Offset = "0x18")]
    private readonly CommandContainer _commandContainer;

    [Token(Token = "0x401116C")]
    [FieldOffset(Offset = "0x20")]
    private readonly LampStateMachine _stateMachine;

    [Token(Token = "0x6014789")]
    [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
    public ConstantFlickeringState(LampController lampController, CommandContainer commandContainer, LampStateMachine stateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014789 token=0x6014789 RVA=0x8E6B80");
    }

    [Token(Token = "0x601478A")]
    [Address(RVA = "0x13895E0", Offset = "0x1387FE0", VA = "0x1813895E0", Slot = "5")]
    public override LampState OnUpdate(float time, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601478A token=0x601478A RVA=0x13895E0");
    }

    [Token(Token = "0x601478B")]
    [Address(RVA = "0x1389720", Offset = "0x1388120", VA = "0x181389720", Slot = "4")]
    public override void OnEnter(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601478B token=0x601478B RVA=0x1389720");
    }

    [Token(Token = "0x601478C")]
    [Address(RVA = "0x13897E0", Offset = "0x13881E0", VA = "0x1813897E0")]
    private float CalculateIntensity(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601478C token=0x601478C RVA=0x13897E0");
    }
}
