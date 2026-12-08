// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B12")]
public class ObservedPlayerStepsImitator
{
    [Token(Token = "0x400EEA4")]
    private const float SMOOTH_FACTOR = 3f;

    [Token(Token = "0x400EEA5")]
    [FieldOffset(Offset = "0x10")]
    private readonly ObservedPlayerView _observedPlayer;

    [Token(Token = "0x400EEA6")]
    [FieldOffset(Offset = "0x18")]
    private readonly AnimationCurve _runCurve;

    [Token(Token = "0x400EEA7")]
    [FieldOffset(Offset = "0x20")]
    private readonly AnimationCurve _sprintCurve;

    [Token(Token = "0x400EEA8")]
    [FieldOffset(Offset = "0x28")]
    private readonly AnimationCurve _runSpeedCurve;

    [Token(Token = "0x400EEA9")]
    [FieldOffset(Offset = "0x30")]
    private readonly AnimationCurve _sprintSpeedCurve;

    [Token(Token = "0x400EEAA")]
    [FieldOffset(Offset = "0x38")]
    private float _curveValue;

    [Token(Token = "0x400EEAB")]
    [FieldOffset(Offset = "0x3C")]
    private float _maxSpeed;

    [Token(Token = "0x400EEAC")]
    [FieldOffset(Offset = "0x40")]
    private float _maxSprintSpeed;

    [Token(Token = "0x400EEAD")]
    [FieldOffset(Offset = "0x44")]
    private float _smoothedSpeed;

    [Token(Token = "0x400EEAE")]
    [FieldOffset(Offset = "0x48")]
    public Action<EPlayerState, EPlayerState> OnStateChanged;

    [Token(Token = "0x400EEAF")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private EPlayerState CurrentMovementState__BackingField;

    [Token(Token = "0x400EEB0")]
    [FieldOffset(Offset = "0x51")]
    [CompilerGenerated]
    private EPlayerState PrevMovementState__BackingField;

    [Token(Token = "0x400EEB1")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private float FootStepSign__BackingField;

    [Token(Token = "0x170028DB")]
    private float MaxSpeed
    {
        [Token(Token = "0x6010D88")]
        [Address(RVA = "0xFD2D10", Offset = "0xFD1710", VA = "0x180FD2D10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D88 token=0x6010D88 RVA=0xFD2D10"); }
    }

    [Token(Token = "0x170028DC")]
    public EPlayerState CurrentMovementState
    {
        [Token(Token = "0x6010D89")]
        [Address(RVA = "0x7187F0", Offset = "0x7171F0", VA = "0x1807187F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D89 nativeRVA=0x7187F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentMovementState__BackingField;
        }
        [Token(Token = "0x6010D8A")]
        [Address(RVA = "0x718800", Offset = "0x717200", VA = "0x180718800")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010D8A nativeRVA=0x718800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentMovementState__BackingField = value;
        }
    }

    [Token(Token = "0x170028DD")]
    public EPlayerState PrevMovementState
    {
        [Token(Token = "0x6010D8B")]
        [Address(RVA = "0x8AB160", Offset = "0x8A9B60", VA = "0x1808AB160")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D8B nativeRVA=0x8AB160.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PrevMovementState__BackingField;
        }
        [Token(Token = "0x6010D8C")]
        [Address(RVA = "0xA60BF0", Offset = "0xA5F5F0", VA = "0x180A60BF0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010D8C nativeRVA=0xA60BF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PrevMovementState__BackingField = value;
        }
    }

    [Token(Token = "0x170028DE")]
    public float FootStepSign
    {
        [Token(Token = "0x6010D8D")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010D8D nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FootStepSign__BackingField;
        }
        [Token(Token = "0x6010D8E")]
        [Address(RVA = "0xE7E6E0", Offset = "0xE7D0E0", VA = "0x180E7E6E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06010D8E nativeRVA=0xE7E6E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FootStepSign__BackingField = value;
        }
    }

    [Token(Token = "0x170028DF")]
    private ObservedPlayerStateContext StateContext
    {
        [Token(Token = "0x6010D8F")]
        [Address(RVA = "0xFD2D30", Offset = "0xFD1730", VA = "0x180FD2D30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D8F token=0x6010D8F RVA=0xFD2D30"); }
    }

    [Token(Token = "0x170028E0")]
    private float MovementSpeed
    {
        [Token(Token = "0x6010D90")]
        [Address(RVA = "0xFD2D70", Offset = "0xFD1770", VA = "0x180FD2D70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D90 token=0x6010D90 RVA=0xFD2D70"); }
    }

    [Token(Token = "0x170028E1")]
    private AnimationCurve StepCurve
    {
        [Token(Token = "0x6010D91")]
        [Address(RVA = "0xFD2DC0", Offset = "0xFD17C0", VA = "0x180FD2DC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D91 token=0x6010D91 RVA=0xFD2DC0"); }
    }

    [Token(Token = "0x170028E2")]
    private float CurveValue
    {
        [Token(Token = "0x6010D92")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06010D92 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._curveValue;
        }
        [Token(Token = "0x6010D93")]
        [Address(RVA = "0xFD2DE0", Offset = "0xFD17E0", VA = "0x180FD2DE0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D93 token=0x6010D93 RVA=0xFD2DE0"); }
    }

    [Token(Token = "0x6010D94")]
    [Address(RVA = "0xFD2E10", Offset = "0xFD1810", VA = "0x180FD2E10")]
    public ObservedPlayerStepsImitator(ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D94 token=0x6010D94 RVA=0xFD2E10");
    }

    [Token(Token = "0x6010D95")]
    [Address(RVA = "0xFD3030", Offset = "0xFD1A30", VA = "0x180FD3030")]
    public void ApplyMovementModel(ObservedPlayerMovementModel nextModel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D95 token=0x6010D95 RVA=0xFD3030");
    }

    [Token(Token = "0x6010D96")]
    [Address(RVA = "0xFD3050", Offset = "0xFD1A50", VA = "0x180FD3050")]
    public void ResetImitation(float animatorFootstepSign)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D96 token=0x6010D96 RVA=0xFD3050");
    }

    [Token(Token = "0x6010D97")]
    [Address(RVA = "0xFD30D0", Offset = "0xFD1AD0", VA = "0x180FD30D0")]
    private float GetCurveValueByAnimator(float animatorFootstepSign)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D97 token=0x6010D97 RVA=0xFD30D0");
    }

    [Token(Token = "0x6010D98")]
    [Address(RVA = "0xFD3300", Offset = "0xFD1D00", VA = "0x180FD3300")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D98 token=0x6010D98 RVA=0xFD3300");
    }

    [Token(Token = "0x6010D99")]
    [Address(RVA = "0xFD3310", Offset = "0xFD1D10", VA = "0x180FD3310")]
    public void UpdateFootstepSign(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D99 token=0x6010D99 RVA=0xFD3310");
    }

    [Token(Token = "0x6010D9A")]
    [Address(RVA = "0xFD2DC0", Offset = "0xFD17C0", VA = "0x180FD2DC0")]
    private AnimationCurve GetCurve()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D9A token=0x6010D9A RVA=0xFD2DC0");
    }

    [Token(Token = "0x6010D9B")]
    [Address(RVA = "0xFD3540", Offset = "0xFD1F40", VA = "0x180FD3540")]
    private float CalculateActualStepDuration(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D9B token=0x6010D9B RVA=0xFD3540");
    }

    [Token(Token = "0x6010D9C")]
    [Address(RVA = "0xFD3690", Offset = "0xFD2090", VA = "0x180FD3690")]
    private float GetNormalizedPlayerSpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D9C token=0x6010D9C RVA=0xFD3690");
    }

    [Token(Token = "0x6010D9D")]
    [Address(RVA = "0xFD3710", Offset = "0xFD2110", VA = "0x180FD3710")]
    private void UpdateMovementState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D9D token=0x6010D9D RVA=0xFD3710");
    }

    [Token(Token = "0x6010D9E")]
    [Address(RVA = "0xFD37A0", Offset = "0xFD21A0", VA = "0x180FD37A0")]
    private float GetStepLengthBySpeed(float normalizedSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010D9E token=0x6010D9E RVA=0xFD37A0");
    }
}
