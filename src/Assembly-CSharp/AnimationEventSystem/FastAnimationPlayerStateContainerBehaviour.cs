// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using System.Runtime.CompilerServices;
using EFT;
using FastAnimatorSystem;
using Il2CppDummyDll;

namespace AnimationEventSystem;

[Token(Token = "0x2001495")]
public class FastAnimationPlayerStateContainerBehaviour : FastStateBehavior, IPlayerStateContainerBehaviour, IStateBehaviour
{
    [Token(Token = "0x4007D19")]
    [FieldOffset(Offset = "0x18")]
    public bool IsDefaultState;

    [Token(Token = "0x4007D1A")]
    [FieldOffset(Offset = "0x19")]
    public EPlayerState Name;

    [Token(Token = "0x4007D1B")]
    [FieldOffset(Offset = "0x1A")]
    public EStateType Type;

    [Token(Token = "0x4007D1C")]
    [FieldOffset(Offset = "0x1C")]
    public float RotationSpeedClamp;

    [Token(Token = "0x4007D1D")]
    [FieldOffset(Offset = "0x20")]
    public float StateSensitivity;

    [Token(Token = "0x4007D1E")]
    [FieldOffset(Offset = "0x24")]
    public bool CanInteract;

    [Token(Token = "0x4007D1F")]
    [FieldOffset(Offset = "0x25")]
    public bool DisableRootMotion;

    [Token(Token = "0x4007D20")]
    [FieldOffset(Offset = "0x26")]
    public bool CreateUniqueMovementStateObject;

    [Token(Token = "0x4007D21")]
    [FieldOffset(Offset = "0x28")]
    public float AnimationAuthority;

    [Token(Token = "0x4007D22")]
    [FieldOffset(Offset = "0x2C")]
    public float AuthoritySpeed;

    [Token(Token = "0x4007D23")]
    [FieldOffset(Offset = "0x30")]
    public string StateFullName;

    [Token(Token = "0x4007D24")]
    [FieldOffset(Offset = "0x38")]
    public float StateLength;

    [Token(Token = "0x4007D25")]
    [FieldOffset(Offset = "0x3C")]
    public int StateFullNameHash;

    [Token(Token = "0x4007D26")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private BaseMovementState EncapsulatedState__BackingField;

    [Token(Token = "0x17001386")]
    public bool DefaultState
    {
        [Token(Token = "0x6008474")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "12")]
        get
        {
            // Reimplemented token=0x06008474 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDefaultState;
        }
        [Token(Token = "0x6008475")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0", Slot = "13")]
        set
        {
            // Reimplemented token=0x06008475 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsDefaultState = value;
        }
    }

    [Token(Token = "0x17001387")]
    public EPlayerState PlayerStateName
    {
        [Token(Token = "0x6008476")]
        [Address(RVA = "0x10BAFC0", Offset = "0x10B99C0", VA = "0x1810BAFC0", Slot = "14")]
        get
        {
            // Reimplemented token=0x06008476 nativeRVA=0x10BAFC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Name;
        }
        [Token(Token = "0x6008477")]
        [Address(RVA = "0x8709A0", Offset = "0x86F3A0", VA = "0x1808709A0", Slot = "15")]
        set
        {
            // Reimplemented token=0x06008477 nativeRVA=0x8709A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Name = value;
        }
    }

    [Token(Token = "0x17001388")]
    public BaseMovementState EncapsulatedState
    {
        [Token(Token = "0x6008478")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008478 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EncapsulatedState__BackingField;
        }
        [Token(Token = "0x6008479")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0", Slot = "17")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008479 token=0x6008479 RVA=0x7397B0"); }
    }

    [Token(Token = "0x17001389")]
    public int FullNameHash
    {
        [Token(Token = "0x600847A")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80", Slot = "18")]
        get
        {
            // Reimplemented token=0x0600847A nativeRVA=0x871A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StateFullNameHash;
        }
    }

    [Token(Token = "0x600847B")]
    [Address(RVA = "0x236D310", Offset = "0x236BD10", VA = "0x18236D310", Slot = "19")]
    public void Init(Func<EPlayerState, int, bool, BaseMovementState> newStateFunc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600847B token=0x600847B RVA=0x236D310");
    }

    [Token(Token = "0x600847C")]
    [Address(RVA = "0x1E84D60", Offset = "0x1E83760", VA = "0x181E84D60", Slot = "20")]
    public void Deinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600847C token=0x600847C RVA=0x1E84D60");
    }

    [Token(Token = "0x600847D")]
    [Address(RVA = "0x236D560", Offset = "0x236BF60", VA = "0x18236D560", Slot = "4")]
    public override FastStateBehavior Clone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600847D token=0x600847D RVA=0x236D560");
    }

    [Token(Token = "0x600847E")]
    [Address(RVA = "0x236D650", Offset = "0x236C050", VA = "0x18236D650", Slot = "5")]
    public override void Serialize(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600847E token=0x600847E RVA=0x236D650");
    }

    [Token(Token = "0x600847F")]
    [Address(RVA = "0x236D7C0", Offset = "0x236C1C0", VA = "0x18236D7C0", Slot = "6")]
    public override void Deserialize(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600847F token=0x600847F RVA=0x236D7C0");
    }

    [Token(Token = "0x6008480")]
    [Address(RVA = "0x236D970", Offset = "0x236C370", VA = "0x18236D970", Slot = "8")]
    public override void OnStateEnter(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008480 token=0x6008480 RVA=0x236D970");
    }

    [Token(Token = "0x6008481")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public override void OnStateUpdate(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008481 token=0x6008481 RVA=0x6C2000");
    }

    [Token(Token = "0x6008482")]
    [Address(RVA = "0x236DA90", Offset = "0x236C490", VA = "0x18236DA90", Slot = "10")]
    public override void OnStateExit(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008482 token=0x6008482 RVA=0x236DA90");
    }

    [Token(Token = "0x6008483")]
    [Address(RVA = "0x236DB00", Offset = "0x236C500", VA = "0x18236DB00", Slot = "11")]
    public override void OnStateMove(FastAnimatorProcessor fastAnimatorProcessor, in AnimatorStateInfoWrapper layerInfo, int layerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008483 token=0x6008483 RVA=0x236DB00");
    }

    [Token(Token = "0x6008484")]
    [Address(RVA = "0x236DB30", Offset = "0x236C530", VA = "0x18236DB30", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008484 token=0x6008484 RVA=0x236DB30");
    }

    [Token(Token = "0x6008485")]
    [Address(RVA = "0x236DC30", Offset = "0x236C630", VA = "0x18236DC30", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008485 token=0x6008485 RVA=0x236DC30");
    }

    [Token(Token = "0x6008486")]
    [Address(RVA = "0x236DDC0", Offset = "0x236C7C0", VA = "0x18236DDC0")]
    protected bool Equals(FastAnimationPlayerStateContainerBehaviour other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008486 token=0x6008486 RVA=0x236DDC0");
    }

    [Token(Token = "0x6008487")]
    [Address(RVA = "0x236DF70", Offset = "0x236C970", VA = "0x18236DF70")]
    public FastAnimationPlayerStateContainerBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008487 token=0x6008487 RVA=0x236DF70");
    }
}
