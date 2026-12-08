// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BD0")]
public class IdlePlayerState : MovementState
{
    [Token(Token = "0x400A1CC")]
    private const float MIN_INPUT_VALUE = 1E-05f;

    [Token(Token = "0x400A1CD")]
    [FieldOffset(Offset = "0xA0")]
    private bool _isSprintEnabled;

    [Token(Token = "0x400A1CE")]
    [FieldOffset(Offset = "0xA1")]
    private bool _isBreathEnabled;

    [Token(Token = "0x400A1CF")]
    [FieldOffset(Offset = "0xA4")]
    private int _blendFrames;

    [Token(Token = "0x400A1D0")]
    [FieldOffset(Offset = "0xA8")]
    private IdlePlayerInertia _playerInertia;

    [Token(Token = "0x600B68B")]
    [Address(RVA = "0x89FC10", Offset = "0x89E610", VA = "0x18089FC10")]
    private static bool IsInputEnoughStrong(Vector2 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B68B token=0x600B68B RVA=0x89FC10");
    }

    [Token(Token = "0x600B68C")]
    [Address(RVA = "0x89FC50", Offset = "0x89E650", VA = "0x18089FC50")]
    public IdlePlayerState(MovementContext movementContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B68C token=0x600B68C RVA=0x89FC50");
    }

    [Token(Token = "0x600B68D")]
    [Address(RVA = "0x89FDB0", Offset = "0x89E7B0", VA = "0x18089FDB0", Slot = "11")]
    public override void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B68D token=0x600B68D RVA=0x89FDB0");
    }

    [Token(Token = "0x600B68E")]
    [Address(RVA = "0x89FDF0", Offset = "0x89E7F0", VA = "0x18089FDF0", Slot = "10")]
    public override void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B68E token=0x600B68E RVA=0x89FDF0");
    }

    [Token(Token = "0x600B68F")]
    [Address(RVA = "0x89FF30", Offset = "0x89E930", VA = "0x18089FF30", Slot = "46")]
    public override void BlindFire(int b)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B68F token=0x600B68F RVA=0x89FF30");
    }

    [Token(Token = "0x600B690")]
    [Address(RVA = "0x89FF50", Offset = "0x89E950", VA = "0x18089FF50", Slot = "21")]
    protected override void BlendMotion(ref Vector3 motion, float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B690 token=0x600B690 RVA=0x89FF50");
    }

    [Token(Token = "0x600B691")]
    [Address(RVA = "0x8A0040", Offset = "0x89EA40", VA = "0x1808A0040", Slot = "26")]
    public override void Pickup(bool enabled, [CanBeNull] Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B691 token=0x600B691 RVA=0x8A0040");
    }

    [Token(Token = "0x600B692")]
    [Address(RVA = "0x8A00E0", Offset = "0x89EAE0", VA = "0x1808A00E0", Slot = "39")]
    public override void Plant(bool enabled, bool multitool, float plantTime, Action<bool> action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B692 token=0x600B692 RVA=0x8A00E0");
    }

    [Token(Token = "0x600B693")]
    [Address(RVA = "0x8A0040", Offset = "0x89EA40", VA = "0x1808A0040", Slot = "27")]
    public override void Examine(bool enabled, [CanBeNull] Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B693 token=0x600B693 RVA=0x8A0040");
    }

    [Token(Token = "0x600B694")]
    [Address(RVA = "0x8A01E0", Offset = "0x89EBE0", VA = "0x1808A01E0", Slot = "23")]
    public override void Move(Vector2 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B694 token=0x600B694 RVA=0x8A01E0");
    }

    [Token(Token = "0x600B695")]
    [Address(RVA = "0x8A0200", Offset = "0x89EC00", VA = "0x1808A0200")]
    public static void MoveFromIdle(MovementContext movementContext, Vector2 direction, bool isSprintEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B695 token=0x600B695 RVA=0x8A0200");
    }

    [Token(Token = "0x600B696")]
    [Address(RVA = "0x8A0470", Offset = "0x89EE70", VA = "0x1808A0470", Slot = "36")]
    public override void Jump()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B696 token=0x600B696 RVA=0x8A0470");
    }

    [Token(Token = "0x600B697")]
    [Address(RVA = "0x8A04E0", Offset = "0x89EEE0", VA = "0x1808A04E0", Slot = "37")]
    public override void Vaulting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B697 token=0x600B697 RVA=0x8A04E0");
    }

    [Token(Token = "0x600B698")]
    [Address(RVA = "0x8A0500", Offset = "0x89EF00", VA = "0x1808A0500", Slot = "40")]
    public override void EnableSprint(bool enable, bool isToggle = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B698 token=0x600B698 RVA=0x8A0500");
    }

    [Token(Token = "0x600B699")]
    [Address(RVA = "0x8A0550", Offset = "0x89EF50", VA = "0x1808A0550", Slot = "41")]
    public override void EnableBreath(bool enable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B699 token=0x600B699 RVA=0x8A0550");
    }

    [Token(Token = "0x600B69A")]
    [Address(RVA = "0x8A0570", Offset = "0x89EF70", VA = "0x1808A0570", Slot = "35")]
    public override void Kick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B69A token=0x600B69A RVA=0x8A0570");
    }

    [Token(Token = "0x600B69B")]
    [Address(RVA = "0x8A05A0", Offset = "0x89EFA0", VA = "0x1808A05A0", Slot = "43")]
    public override void SetStep(int step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B69B token=0x600B69B RVA=0x8A05A0");
    }

    [Token(Token = "0x600B69C")]
    [Address(RVA = "0x8A07F0", Offset = "0x89F1F0", VA = "0x1808A07F0")]
    protected void ProcessAnimatorStep(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B69C token=0x600B69C RVA=0x8A07F0");
    }
}
