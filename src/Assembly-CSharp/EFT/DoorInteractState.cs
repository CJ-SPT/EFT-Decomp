// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BC9")]
public class DoorInteractState : MovementState
{
    [Token(Token = "0x2001BCA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass20_0
    {
        [Token(Token = "0x400A1C8")]
        [FieldOffset(Offset = "0x10")]
        public DoorInteractState _003C_003E4__this;

        [Token(Token = "0x400A1C9")]
        [FieldOffset(Offset = "0x18")]
        public HandAway endState;

        [Token(Token = "0x600B67A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass20_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B67A token=0x600B67A RVA=0x6C2000");
        }

        [Token(Token = "0x600B67B")]
        [Address(RVA = "0x89F660", Offset = "0x89E060", VA = "0x18089F660")]
        internal DoorInteractSubState _003CStartStates_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B67B token=0x600B67B RVA=0x89F660");
        }

        [Token(Token = "0x600B67C")]
        [Address(RVA = "0x89F730", Offset = "0x89E130", VA = "0x18089F730")]
        internal DoorInteractSubState _003CStartStates_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B67C token=0x600B67C RVA=0x89F730");
        }
    }

    [Token(Token = "0x400A1BC")]
    [FieldOffset(Offset = "0xA0")]
    private float _enterTime;

    [Token(Token = "0x400A1BD")]
    [FieldOffset(Offset = "0xA8")]
    public WorldInteractiveObject Door;

    [Token(Token = "0x400A1BE")]
    [FieldOffset(Offset = "0xB0")]
    private GripPose _grip;

    [Token(Token = "0x400A1BF")]
    [FieldOffset(Offset = "0xB8")]
    private EDoorState _startState;

    [Token(Token = "0x400A1C0")]
    [FieldOffset(Offset = "0xC0")]
    private SmartGrip _smartGrip;

    [Token(Token = "0x400A1C1")]
    [FieldOffset(Offset = "0xC8")]
    private bool _spawned;

    [Token(Token = "0x400A1C2")]
    [FieldOffset(Offset = "0xC9")]
    private bool _snap;

    [Token(Token = "0x400A1C3")]
    [FieldOffset(Offset = "0xCC")]
    private float _initLevel;

    [Token(Token = "0x400A1C4")]
    [FieldOffset(Offset = "0xD0")]
    private int _animationId;

    [Token(Token = "0x400A1C5")]
    private const float Key_Spawn_Timing = 1f;

    [Token(Token = "0x400A1C6")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Vector2 PITCH_LIMIT;

    [Token(Token = "0x400A1C7")]
    [FieldOffset(Offset = "0xD8")]
    private DoorInteractSubState _currentState;

    [Token(Token = "0x600B66F")]
    [Address(RVA = "0x89E1C0", Offset = "0x89CBC0", VA = "0x18089E1C0")]
    public DoorInteractState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B66F token=0x600B66F RVA=0x89E1C0");
    }

    [Token(Token = "0x600B670")]
    [Address(RVA = "0x89E220", Offset = "0x89CC20", VA = "0x18089E220", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B670 token=0x600B670 RVA=0x89E220");
    }

    [Token(Token = "0x600B671")]
    [Address(RVA = "0x89E720", Offset = "0x89D120", VA = "0x18089E720", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B671 token=0x600B671 RVA=0x89E720");
    }

    [Token(Token = "0x600B672")]
    [Address(RVA = "0x89EAE0", Offset = "0x89D4E0", VA = "0x18089EAE0")]
    public void StartInteractionAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B672 token=0x600B672 RVA=0x89EAE0");
    }

    [Token(Token = "0x600B673")]
    [Address(RVA = "0x89EC50", Offset = "0x89D650", VA = "0x18089EC50", Slot = "48")]
    public virtual void ExecuteInteraction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B673 token=0x600B673 RVA=0x89EC50");
    }

    [Token(Token = "0x600B674")]
    [Address(RVA = "0x89ECA0", Offset = "0x89D6A0", VA = "0x18089ECA0", Slot = "42")]
    public override void ExecuteDoorInteraction(
        WorldInteractiveObject door,
        InteractionResult interactionResult,
        Action callback,
        Player user
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B674 token=0x600B674 RVA=0x89ECA0");
    }

    [Token(Token = "0x600B675")]
    [Address(RVA = "0x89ED00", Offset = "0x89D700", VA = "0x18089ED00")]
    public void StopInteractionAnimation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B675 token=0x600B675 RVA=0x89ED00");
    }

    [Token(Token = "0x600B676")]
    [Address(RVA = "0x89EFB0", Offset = "0x89D9B0", VA = "0x18089EFB0")]
    public void BaseUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B676 token=0x600B676 RVA=0x89EFB0");
    }

    [Token(Token = "0x600B677")]
    [Address(RVA = "0x89F100", Offset = "0x89DB00", VA = "0x18089F100")]
    public void StartStates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B677 token=0x600B677 RVA=0x89F100");
    }

    [Token(Token = "0x600B678")]
    [Address(RVA = "0x89F4A0", Offset = "0x89DEA0", VA = "0x18089F4A0", Slot = "14")]
    protected override void ManualAnimatorMoveUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B678 token=0x600B678 RVA=0x89F4A0");
    }

    [Token(Token = "0x600B679")]
    [Address(RVA = "0x89F610", Offset = "0x89E010", VA = "0x18089F610")]
    static DoorInteractState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B679 token=0x600B679 RVA=0x89F610");
    }
}
