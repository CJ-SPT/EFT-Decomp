// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BE2")]
public abstract class BaseMovementState
{
    [Token(Token = "0x400A318")]
    [FieldOffset(Offset = "0x10")]
    public EStateType Type;

    [Token(Token = "0x400A319")]
    [FieldOffset(Offset = "0x11")]
    public EPlayerState Name;

    [Token(Token = "0x400A31A")]
    [FieldOffset(Offset = "0x18")]
    public string AnimatorStateName;

    [Token(Token = "0x400A31B")]
    [FieldOffset(Offset = "0x20")]
    public int AnimatorStateHash;

    [Token(Token = "0x400A31C")]
    [FieldOffset(Offset = "0x24")]
    public float AnimationAuthority;

    [Token(Token = "0x400A31D")]
    [FieldOffset(Offset = "0x28")]
    public float AuthoritySpeed;

    [Token(Token = "0x400A31E")]
    [FieldOffset(Offset = "0x2C")]
    public float StateLength;

    [Token(Token = "0x400A31F")]
    [FieldOffset(Offset = "0x30")]
    public float StateSensitivity;

    [Token(Token = "0x400A320")]
    [FieldOffset(Offset = "0x34")]
    public EMovementDirection AdditionalDirectionInfo;

    [Token(Token = "0x400A321")]
    [FieldOffset(Offset = "0x38")]
    public AnimationCurve SmoothLerpAnimCurve;

    [Token(Token = "0x400A322")]
    [FieldOffset(Offset = "0x40")]
    public float RotationSpeedClamp;

    [Token(Token = "0x400A323")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private bool CanInteract__BackingField;

    [Token(Token = "0x400A324")]
    [FieldOffset(Offset = "0x45")]
    [CompilerGenerated]
    private bool DisableRootMotion__BackingField;

    [Token(Token = "0x17001BDE")]
    public bool CanInteract
    {
        [Token(Token = "0x600B8DB")]
        [Address(RVA = "0x8A8D90", Offset = "0x8A7790", VA = "0x1808A8D90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B8DB nativeRVA=0x8A8D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanInteract__BackingField;
        }
        [Token(Token = "0x600B8DC")]
        [Address(RVA = "0x8A8DA0", Offset = "0x8A77A0", VA = "0x1808A8DA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600B8DC nativeRVA=0x8A8DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanInteract__BackingField = value;
        }
    }

    [Token(Token = "0x17001BDF")]
    public virtual bool DisableRootMotion
    {
        [Token(Token = "0x600B8DD")]
        [Address(RVA = "0x8A8DB0", Offset = "0x8A77B0", VA = "0x1808A8DB0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600B8DD nativeRVA=0x8A8DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DisableRootMotion__BackingField;
        }
        [Token(Token = "0x600B8DE")]
        [Address(RVA = "0x8A8DC0", Offset = "0x8A77C0", VA = "0x1808A8DC0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600B8DE nativeRVA=0x8A8DC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.DisableRootMotion__BackingField = value;
        }
    }

    [Token(Token = "0x600B8DF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void OnStateEnter(float stateInfoNormalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8DF token=0x600B8DF RVA=0x6C2000");
    }

    [Token(Token = "0x600B8E0")]
    public abstract void OnStateExit(float stateInfoNormalizedTime);

    [Token(Token = "0x600B8E1")]
    public abstract void OnStateMove(float stateInfoNormalizedTime);

    [Token(Token = "0x600B8E2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void ReEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8E2 token=0x600B8E2 RVA=0x6C2000");
    }

    [Token(Token = "0x600B8E3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public virtual void Enter(bool isFromSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8E3 token=0x600B8E3 RVA=0x6C2000");
    }

    [Token(Token = "0x600B8E4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public virtual void Exit(bool toSameState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8E4 token=0x600B8E4 RVA=0x6C2000");
    }

    [Token(Token = "0x600B8E5")]
    public abstract void AssignAnimatorPose(AnimatorPose firstPersonPose);

    [Token(Token = "0x600B8E6")]
    [Address(RVA = "0x8A8DD0", Offset = "0x8A77D0", VA = "0x1808A8DD0")]
    protected BaseMovementState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B8E6 token=0x600B8E6 RVA=0x8A8DD0");
    }
}
