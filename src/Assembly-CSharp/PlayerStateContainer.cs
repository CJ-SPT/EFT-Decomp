// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using AnimationEventSystem;
using EFT;
using FastAnimatorSystem;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000939")]
[StateBehaviorConverter(typeof(PlayerStateContainerBehaviourConverter))]
public class PlayerStateContainer : StateMachineBehaviour, IPlayerStateContainerBehaviour, IStateBehaviour
{
    [Token(Token = "0x4003620")]
    [FieldOffset(Offset = "0x18")]
    public bool IsDefaultState;

    [Token(Token = "0x4003621")]
    [FieldOffset(Offset = "0x19")]
    public EPlayerState Name;

    [Token(Token = "0x4003622")]
    [FieldOffset(Offset = "0x1A")]
    public EStateType Type;

    [Token(Token = "0x4003623")]
    [FieldOffset(Offset = "0x1B")]
    public EMovementDirection AdditionalDirectionInfo;

    [Token(Token = "0x4003624")]
    [FieldOffset(Offset = "0x1C")]
    public float RotationSpeedClamp;

    [Token(Token = "0x4003625")]
    [FieldOffset(Offset = "0x20")]
    public float StateSensitivity;

    [Token(Token = "0x4003626")]
    [FieldOffset(Offset = "0x24")]
    public bool CanInteract;

    [Token(Token = "0x4003627")]
    [FieldOffset(Offset = "0x25")]
    public bool DisableRootMotion;

    [Token(Token = "0x4003628")]
    [FieldOffset(Offset = "0x26")]
    public bool CreateUniqueMovementStateObject;

    [Token(Token = "0x4003629")]
    [FieldOffset(Offset = "0x28")]
    public float AnimationAuthority;

    [Token(Token = "0x400362A")]
    [FieldOffset(Offset = "0x2C")]
    public float AuthoritySpeed;

    [Token(Token = "0x400362B")]
    [FieldOffset(Offset = "0x30")]
    public AnimationCurve SmoothLerpAnimCurve;

    [Token(Token = "0x400362C")]
    [FieldOffset(Offset = "0x38")]
    [HideInInspector]
    public string StateFullName;

    [Token(Token = "0x400362D")]
    [FieldOffset(Offset = "0x40")]
    [HideInInspector]
    public int StateFullNameHash;

    [Token(Token = "0x400362E")]
    [FieldOffset(Offset = "0x44")]
    [HideInInspector]
    public float StateLength;

    [Token(Token = "0x400362F")]
    [FieldOffset(Offset = "0x48")]
    public AnimatorPose FirstPersonPose;

    [Token(Token = "0x4003630")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private BaseMovementState EncapsulatedState__BackingField;

    [Token(Token = "0x17000A84")]
    public bool DefaultState
    {
        [Token(Token = "0x60042BC")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "18")]
        get
        {
            // Reimplemented token=0x060042BC nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDefaultState;
        }
        [Token(Token = "0x60042BD")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0", Slot = "19")]
        set
        {
            // Reimplemented token=0x060042BD nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsDefaultState = value;
        }
    }

    [Token(Token = "0x17000A85")]
    public EPlayerState PlayerStateName
    {
        [Token(Token = "0x60042BE")]
        [Address(RVA = "0x10BAFC0", Offset = "0x10B99C0", VA = "0x1810BAFC0", Slot = "20")]
        get
        {
            // Reimplemented token=0x060042BE nativeRVA=0x10BAFC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Name;
        }
        [Token(Token = "0x60042BF")]
        [Address(RVA = "0x8709A0", Offset = "0x86F3A0", VA = "0x1808709A0", Slot = "21")]
        set
        {
            // Reimplemented token=0x060042BF nativeRVA=0x8709A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Name = value;
        }
    }

    [Token(Token = "0x17000A86")]
    public BaseMovementState EncapsulatedState
    {
        [Token(Token = "0x60042C0")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "22")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060042C0 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EncapsulatedState__BackingField;
        }
        [Token(Token = "0x60042C1")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0", Slot = "23")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042C1 token=0x60042C1 RVA=0x7226F0"); }
    }

    [Token(Token = "0x17000A87")]
    public int FullNameHash
    {
        [Token(Token = "0x60042C2")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00", Slot = "24")]
        get
        {
            // Reimplemented token=0x060042C2 nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StateFullNameHash;
        }
    }

    [Token(Token = "0x60042C3")]
    [Address(RVA = "0x1D67420", Offset = "0x1D65E20", VA = "0x181D67420", Slot = "27")]
    public virtual void Init(Func<EPlayerState, int, bool, BaseMovementState> newStateFunc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042C3 token=0x60042C3 RVA=0x1D67420");
    }

    [Token(Token = "0x60042C4")]
    [Address(RVA = "0x1D676F0", Offset = "0x1D660F0", VA = "0x181D676F0", Slot = "26")]
    public void Deinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042C4 token=0x60042C4 RVA=0x1D676F0");
    }

    [Token(Token = "0x60042C5")]
    [Address(RVA = "0x1D67750", Offset = "0x1D66150", VA = "0x181D67750", Slot = "4")]
    public sealed override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042C5 token=0x60042C5 RVA=0x1D67750");
    }

    [Token(Token = "0x60042C6")]
    [Address(RVA = "0x1D67920", Offset = "0x1D66320", VA = "0x181D67920", Slot = "7")]
    public sealed override void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042C6 token=0x60042C6 RVA=0x1D67920");
    }

    [Token(Token = "0x60042C7")]
    [Address(RVA = "0x1D67950", Offset = "0x1D66350", VA = "0x181D67950", Slot = "6")]
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042C7 token=0x60042C7 RVA=0x1D67950");
    }

    [Token(Token = "0x60042C8")]
    [Address(RVA = "0x1D679C0", Offset = "0x1D663C0", VA = "0x181D679C0")]
    public PlayerStateContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060042C8 token=0x60042C8 RVA=0x1D679C0");
    }
}
