// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Interactive.Commands;
using Il2CppDummyDll;
using Unity.Mathematics;

namespace EFT.Interactive;

[Token(Token = "0x2003567")]
public class TurningOffState : LampState
{
    [Token(Token = "0x4011187")]
    [FieldOffset(Offset = "0x10")]
    private readonly LampStateMachine _stateMachine;

    [Token(Token = "0x4011188")]
    [FieldOffset(Offset = "0x18")]
    private readonly LampController _lampController;

    [Token(Token = "0x4011189")]
    [FieldOffset(Offset = "0x20")]
    private float _turnedOffLength;

    [Token(Token = "0x401118A")]
    [FieldOffset(Offset = "0x24")]
    private float _completeTime;

    [Token(Token = "0x401118B")]
    [FieldOffset(Offset = "0x28")]
    private Unity.Mathematics.Random _random;

    [Token(Token = "0x401118C")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly CommandContainer CommandContainer__BackingField;

    [Token(Token = "0x1700357E")]
    protected CommandContainer CommandContainer
    {
        [Token(Token = "0x60147AB")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060147AB nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CommandContainer__BackingField;
        }
    }

    [Token(Token = "0x60147AC")]
    [Address(RVA = "0x138B370", Offset = "0x1389D70", VA = "0x18138B370")]
    public TurningOffState(LampController lampController, CommandContainer commandContainer, LampStateMachine stateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147AC token=0x60147AC RVA=0x138B370");
    }

    [Token(Token = "0x60147AD")]
    [Address(RVA = "0x138B4B0", Offset = "0x1389EB0", VA = "0x18138B4B0", Slot = "5")]
    public override LampState OnUpdate(float time, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147AD token=0x60147AD RVA=0x138B4B0");
    }

    [Token(Token = "0x60147AE")]
    [Address(RVA = "0x138B5E0", Offset = "0x1389FE0", VA = "0x18138B5E0", Slot = "4")]
    public override void OnEnter(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060147AE token=0x60147AE RVA=0x138B5E0");
    }
}
