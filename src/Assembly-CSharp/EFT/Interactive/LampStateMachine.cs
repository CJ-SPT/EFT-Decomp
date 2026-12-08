// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Interactive.Commands;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x2003564")]
public class LampStateMachine
{
    [Token(Token = "0x401116F")]
    [FieldOffset(Offset = "0x10")]
    private LampState _current;

    [Token(Token = "0x4011170")]
    [FieldOffset(Offset = "0x18")]
    private readonly ConstantFlickeringState _constantFlickeringState;

    [Token(Token = "0x4011171")]
    [FieldOffset(Offset = "0x20")]
    private readonly DestroyedState _destroyedState;

    [Token(Token = "0x4011172")]
    [FieldOffset(Offset = "0x28")]
    private readonly EmptyState _emptyState;

    [Token(Token = "0x4011173")]
    [FieldOffset(Offset = "0x30")]
    private readonly OffState _offState;

    [Token(Token = "0x4011174")]
    [FieldOffset(Offset = "0x38")]
    private readonly OnState _onState;

    [Token(Token = "0x4011175")]
    [FieldOffset(Offset = "0x40")]
    private readonly InstantTurningOffState _instantTurningOffState;

    [Token(Token = "0x4011176")]
    [FieldOffset(Offset = "0x48")]
    private readonly TurningOffState _smoothTurningOffState;

    [Token(Token = "0x4011177")]
    [FieldOffset(Offset = "0x50")]
    private readonly TurningOnState _turningOnState;

    [Token(Token = "0x4011178")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private readonly int Seed__BackingField;

    [Token(Token = "0x17003575")]
    public LampState ConstantFlickeringState
    {
        [Token(Token = "0x6014795")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014795 token=0x6014795 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17003576")]
    public LampState DestroyedState
    {
        [Token(Token = "0x6014796")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014796 token=0x6014796 RVA=0x710A10"); }
    }

    [Token(Token = "0x17003577")]
    public LampState EmptyState
    {
        [Token(Token = "0x6014797")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014797 token=0x6014797 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17003578")]
    public LampState OffState
    {
        [Token(Token = "0x6014798")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014798 token=0x6014798 RVA=0x78C440"); }
    }

    [Token(Token = "0x17003579")]
    public LampState OnState
    {
        [Token(Token = "0x6014799")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014799 token=0x6014799 RVA=0x72C150"); }
    }

    [Token(Token = "0x1700357A")]
    public LampState InstantTurningOffState
    {
        [Token(Token = "0x601479A")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601479A token=0x601479A RVA=0x7397A0"); }
    }

    [Token(Token = "0x1700357B")]
    public LampState SmoothTurningOffState
    {
        [Token(Token = "0x601479B")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601479B token=0x601479B RVA=0x718780"); }
    }

    [Token(Token = "0x1700357C")]
    public LampState TurningOnState
    {
        [Token(Token = "0x601479C")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601479C token=0x601479C RVA=0x7226E0"); }
    }

    [Token(Token = "0x1700357D")]
    public int Seed
    {
        [Token(Token = "0x601479D")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601479D nativeRVA=0xCB3470.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Seed__BackingField;
        }
    }

    [Token(Token = "0x601479E")]
    [Address(RVA = "0x1389AE0", Offset = "0x13884E0", VA = "0x181389AE0")]
    public LampStateMachine(LampController controller, int seed, CommandContainer commandContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601479E token=0x601479E RVA=0x1389AE0");
    }

    [Token(Token = "0x601479F")]
    [Address(RVA = "0x138A410", Offset = "0x1388E10", VA = "0x18138A410")]
    public void MakeSomeDamage(float strength)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601479F token=0x601479F RVA=0x138A410");
    }

    [Token(Token = "0x60147A0")]
    [Address(RVA = "0x138A520", Offset = "0x1388F20", VA = "0x18138A520")]
    public void Update(float time, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147A0 token=0x60147A0 RVA=0x138A520");
    }

    [Token(Token = "0x60147A1")]
    [Address(RVA = "0x138A580", Offset = "0x1388F80", VA = "0x18138A580")]
    public void GoToState(LampState state, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147A1 token=0x60147A1 RVA=0x138A580");
    }
}
