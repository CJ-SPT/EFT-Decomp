// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BC7")]
public class BreachDoorState : MovementState
{
    [Token(Token = "0x400A1B8")]
    [FieldOffset(Offset = "0xA0")]
    [Range(0f, 1f)]
    public float KickTime;

    [Token(Token = "0x400A1B9")]
    [FieldOffset(Offset = "0xA8")]
    protected Door _door;

    [Token(Token = "0x400A1BA")]
    [FieldOffset(Offset = "0xB0")]
    protected bool _hit;

    [Token(Token = "0x400A1BB")]
    [FieldOffset(Offset = "0xB1")]
    private EDoorState _startState;

    [Token(Token = "0x600B669")]
    [Address(RVA = "0x89DCB0", Offset = "0x89C6B0", VA = "0x18089DCB0")]
    public BreachDoorState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B669 token=0x600B669 RVA=0x89DCB0");
    }

    [Token(Token = "0x600B66A")]
    [Address(RVA = "0x89DD20", Offset = "0x89C720", VA = "0x18089DD20", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B66A token=0x600B66A RVA=0x89DD20");
    }

    [Token(Token = "0x600B66B")]
    [Address(RVA = "0x89DE60", Offset = "0x89C860", VA = "0x18089DE60", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B66B token=0x600B66B RVA=0x89DE60");
    }

    [Token(Token = "0x600B66C")]
    [Address(RVA = "0x89DEE0", Offset = "0x89C8E0", VA = "0x18089DEE0", Slot = "14")]
    protected override void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B66C token=0x600B66C RVA=0x89DEE0");
    }

    [Token(Token = "0x600B66D")]
    [Address(RVA = "0x89DFE0", Offset = "0x89C9E0", VA = "0x18089DFE0", Slot = "42")]
    public override void ExecuteDoorInteraction(
        WorldInteractiveObject interactive,
        InteractionResult interactionResult,
        Action callback,
        Player user
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B66D token=0x600B66D RVA=0x89DFE0");
    }
}
