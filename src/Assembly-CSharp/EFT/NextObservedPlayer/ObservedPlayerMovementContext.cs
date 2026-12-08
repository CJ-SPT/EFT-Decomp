// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B0D")]
public class ObservedPlayerMovementContext : MonoBehaviour
{
    [Token(Token = "0x400EE31")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private ICharacterController ObserverCharacterController__BackingField;

    [Token(Token = "0x400EE32")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private MovementInfoPacket CurrentPacket__BackingField;

    [Token(Token = "0x400EE33")]
    [FieldOffset(Offset = "0x1A0")]
    protected PlayerAnimator _playerAnimator;

    [Token(Token = "0x400EE34")]
    [FieldOffset(Offset = "0x1A8")]
    [CompilerGenerated]
    private EPlayerState CurrentState__BackingField;

    [Token(Token = "0x400EE35")]
    [FieldOffset(Offset = "0x1A9")]
    [CompilerGenerated]
    private EPlayerState PreviousState__BackingField;

    [Token(Token = "0x400EE36")]
    [FieldOffset(Offset = "0x1AC")]
    private Vector2 _rotation;

    [Token(Token = "0x400EE37")]
    [FieldOffset(Offset = "0x1B4")]
    private float _handsToBodyAngle;

    [Token(Token = "0x400EE38")]
    [FieldOffset(Offset = "0x1B8")]
    private BifacialTransform _playerTransform;

    [Token(Token = "0x170028AB")]
    public ICharacterController ObserverCharacterController
    {
        [Token(Token = "0x6010CFB")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010CFB nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ObserverCharacterController__BackingField;
        }
        [Token(Token = "0x6010CFC")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CFC token=0x6010CFC RVA=0x710A20"); }
    }

    [Token(Token = "0x170028AC")]
    public MovementInfoPacket CurrentPacket
    {
        [Token(Token = "0x6010CFD")]
        [Address(RVA = "0xFCA0E0", Offset = "0xFC8AE0", VA = "0x180FCA0E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CFD token=0x6010CFD RVA=0xFCA0E0"); }
        [Token(Token = "0x6010CFE")]
        [Address(RVA = "0xFCA1A0", Offset = "0xFC8BA0", VA = "0x180FCA1A0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CFE token=0x6010CFE RVA=0xFCA1A0"); }
    }

    [Token(Token = "0x170028AD")]
    public Vector2 Rotation
    {
        [Token(Token = "0x6010CFF")]
        [Address(RVA = "0xFCA2A0", Offset = "0xFC8CA0", VA = "0x180FCA2A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CFF token=0x6010CFF RVA=0xFCA2A0"); }
        [Token(Token = "0x6010D00")]
        [Address(RVA = "0xFCA2C0", Offset = "0xFC8CC0", VA = "0x180FCA2C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D00 token=0x6010D00 RVA=0xFCA2C0"); }
    }

    [Token(Token = "0x170028AE")]
    public EPlayerState CurrentState
    {
        [Token(Token = "0x6010D01")]
        [Address(RVA = "0xFCA3C0", Offset = "0xFC8DC0", VA = "0x180FCA3C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D01 nativeRVA=0xFCA3C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentState__BackingField;
        }
        [Token(Token = "0x6010D02")]
        [Address(RVA = "0xFCA3D0", Offset = "0xFC8DD0", VA = "0x180FCA3D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010D02 nativeRVA=0xFCA3D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentState__BackingField = value;
        }
    }

    [Token(Token = "0x170028AF")]
    public EPlayerState PreviousState
    {
        [Token(Token = "0x6010D03")]
        [Address(RVA = "0xFCA3E0", Offset = "0xFC8DE0", VA = "0x180FCA3E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D03 nativeRVA=0xFCA3E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PreviousState__BackingField;
        }
        [Token(Token = "0x6010D04")]
        [Address(RVA = "0xFCA3F0", Offset = "0xFC8DF0", VA = "0x180FCA3F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010D04 nativeRVA=0xFCA3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PreviousState__BackingField = value;
        }
    }

    [Token(Token = "0x6010D05")]
    [Address(RVA = "0xFCA400", Offset = "0xFC8E00", VA = "0x180FCA400")]
    public void Initialize(BifacialTransform playerTransform, ICharacterController characterController, PlayerAnimator animator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D05 token=0x6010D05 RVA=0xFCA400");
    }

    [Token(Token = "0x6010D06")]
    [Address(RVA = "0xFCA7E0", Offset = "0xFC91E0", VA = "0x180FCA7E0")]
    public void ApplyRotation(Quaternion rotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D06 token=0x6010D06 RVA=0xFCA7E0");
    }

    [Token(Token = "0x6010D07")]
    [Address(RVA = "0xFCA830", Offset = "0xFC9230", VA = "0x180FCA830", Slot = "4")]
    public virtual void UpdateAnimatorRotationParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D07 token=0x6010D07 RVA=0xFCA830");
    }

    [Token(Token = "0x6010D08")]
    [Address(RVA = "0xFCA970", Offset = "0xFC9370", VA = "0x180FCA970", Slot = "5")]
    public virtual void PlayerAnimatorSetAimAngle(float movementContextPitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D08 token=0x6010D08 RVA=0xFCA970");
    }

    [Token(Token = "0x6010D09")]
    [Address(RVA = "0xFCA9A0", Offset = "0xFC93A0", VA = "0x180FCA9A0", Slot = "6")]
    public virtual void PlayerAnimatorSetDeltaRotation(float movementContextPitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D09 token=0x6010D09 RVA=0xFCA9A0");
    }

    [Token(Token = "0x6010D0A")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ObservedPlayerMovementContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D0A token=0x6010D0A RVA=0x6C3700");
    }
}
