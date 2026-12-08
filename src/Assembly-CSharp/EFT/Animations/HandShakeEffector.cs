// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using CW2.Animations;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Animations;

[Serializable]
[Token(Token = "0x200298D")]
public class HandShakeEffector : IEffector
{
    [Serializable]
    [Token(Token = "0x200298E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400E503")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400E504")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AnimVal, AnimValProcessor> _003C_003E9__37_0;

        [Token(Token = "0x6010283")]
        [Address(RVA = "0xEE2CA0", Offset = "0xEE16A0", VA = "0x180EE2CA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010283 token=0x6010283 RVA=0xEE2CA0");
        }

        [Token(Token = "0x6010284")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010284 token=0x6010284 RVA=0x6C2000");
        }

        [Token(Token = "0x6010285")]
        [Address(RVA = "0xEE2D40", Offset = "0xEE1740", VA = "0x180EE2D40")]
        internal AnimValProcessor _003CInitialize_003Eb__37_0(AnimVal curve)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010285 token=0x6010285 RVA=0xEE2D40");
        }
    }

    [Token(Token = "0x400E4E1")]
    private const float DEFAULT_SHAKE_INTENSITY = 3f;

    [Token(Token = "0x400E4E2")]
    private const float DEFAULT_CURVE_INTENSITY = 1f;

    [Token(Token = "0x400E4E3")]
    private const float DEFAULT_CURVE_FREQUENCY = 1f;

    [Token(Token = "0x400E4E4")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Transform Transform__BackingField;

    [Token(Token = "0x400E4E5")]
    [FieldOffset(Offset = "0x18")]
    public PhysicalBase Physical;

    [Token(Token = "0x400E4E6")]
    [FieldOffset(Offset = "0x20")]
    public bool IsAiming;

    [Token(Token = "0x400E4E7")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private float _shakeIntensity;

    [Token(Token = "0x400E4E8")]
    [FieldOffset(Offset = "0x28")]
    [Space(10f)]
    [Header("Smooth Random")]
    [SerializeField]
    private float _energyMultiplier;

    [Token(Token = "0x400E4E9")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _energyLowerLimit;

    [Token(Token = "0x400E4EA")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _energyFractureLimit;

    [Token(Token = "0x400E4EB")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private bool _useHandShakeParams;

    [Token(Token = "0x400E4EC")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private BreathParameters _handShakeParams;

    [Token(Token = "0x400E4ED")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Affects on Hands Rotation Spring")]
    [SerializeField]
    private SmoothRandom _handsRotationSpringXRandom;

    [Token(Token = "0x400E4EE")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Affects on Hands Rotation Spring")]
    [SerializeField]
    private SmoothRandom _handsRotationSpringYRandom;

    [Token(Token = "0x400E4EF")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _handsRotationSpringAcceleration;

    [Token(Token = "0x400E4F0")]
    [FieldOffset(Offset = "0x60")]
    [Space(10f)]
    [Header("Tremor")]
    [Tooltip("Affects on Recoil Rotation Spring Zero")]
    [SerializeField]
    private SmoothRandom _recoilRotationSpringTremorXRandom;

    [Token(Token = "0x400E4F1")]
    [FieldOffset(Offset = "0x68")]
    [Tooltip("Affects on Recoil Rotation Spring Zero")]
    [SerializeField]
    private SmoothRandom _recoilRotationSpringTremorYRandom;

    [Token(Token = "0x400E4F2")]
    [FieldOffset(Offset = "0x70")]
    [Tooltip("Affects on Recoil Rotation Spring Zero")]
    [SerializeField]
    private SmoothRandom _recoilRotationSpringTremorZRandom;

    [Token(Token = "0x400E4F3")]
    [FieldOffset(Offset = "0x78")]
    private Vector3 _recoilRotationSpringZero;

    [Token(Token = "0x400E4F4")]
    [FieldOffset(Offset = "0x84")]
    [Space(10f)]
    [Header("Curves")]
    [SerializeField]
    private float _curveFrequency;

    [Token(Token = "0x400E4F5")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private float _curveIntensity;

    [Token(Token = "0x400E4F6")]
    [FieldOffset(Offset = "0x90")]
    [FormerlySerializedAs("Curves")]
    [Tooltip(
        "Curves are initializing on weapon switch, so if you delete vals of curves or curves themselves, need to initialize them again to apply changes by switching the gun"
    )]
    [SerializeField]
    private AnimVal[] _curves;

    [Token(Token = "0x400E4F7")]
    [FieldOffset(Offset = "0x98")]
    [Space(10f)]
    [Header("Damping")]
    [SerializeField]
    private bool _enableDamping;

    [Token(Token = "0x400E4F8")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    private float _dampingStartTimePercent;

    [Token(Token = "0x400E4F9")]
    [FieldOffset(Offset = "0xA0")]
    private float _passedTime;

    [Token(Token = "0x400E4FA")]
    [FieldOffset(Offset = "0xA4")]
    private float _dampingCoef;

    [Token(Token = "0x400E4FB")]
    [FieldOffset(Offset = "0xA8")]
    private float _dampingPassedTime;

    [Token(Token = "0x400E4FC")]
    [FieldOffset(Offset = "0xAC")]
    private float _dampingDuration;

    [Token(Token = "0x400E4FD")]
    [FieldOffset(Offset = "0xB0")]
    private float _dampingStartTime;

    [Token(Token = "0x400E4FE")]
    [FieldOffset(Offset = "0xB8")]
    private AnimValProcessor[] _processors;

    [Token(Token = "0x400E4FF")]
    [FieldOffset(Offset = "0xC0")]
    private Compute<float> _staminaLevel;

    [Token(Token = "0x400E500")]
    [FieldOffset(Offset = "0xC8")]
    private Spring _handsRotationSpring;

    [Token(Token = "0x400E501")]
    [FieldOffset(Offset = "0xD0")]
    private RecoilProcessBase _recoilRotationSpring;

    [Token(Token = "0x400E502")]
    [FieldOffset(Offset = "0xD8")]
    private ShotEffector _shotEffector;

    [Token(Token = "0x1700271B")]
    public Transform Transform
    {
        [Token(Token = "0x6010277")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010277 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Transform__BackingField;
        }
        [Token(Token = "0x6010278")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010278 token=0x6010278 RVA=0x700780"); }
    }

    [Token(Token = "0x6010279")]
    [Address(RVA = "0xEE1D90", Offset = "0xEE0790", VA = "0x180EE1D90", Slot = "4")]
    public void Initialize(PlayerSpring playerSpring)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010279 token=0x6010279 RVA=0xEE1D90");
    }

    [Token(Token = "0x601027A")]
    [Address(RVA = "0x722DF0", Offset = "0x7217F0", VA = "0x180722DF0")]
    public void SetShotEffector(ShotEffector effector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601027A token=0x601027A RVA=0x722DF0");
    }

    [Token(Token = "0x601027B")]
    [Address(RVA = "0xEE2410", Offset = "0xEE0E10", VA = "0x180EE2410")]
    public void OnStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601027B token=0x601027B RVA=0xEE2410");
    }

    [Token(Token = "0x601027C")]
    [Address(RVA = "0xEE24A0", Offset = "0xEE0EA0", VA = "0x180EE24A0", Slot = "5")]
    public void Process(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601027C token=0x601027C RVA=0xEE24A0");
    }

    [Token(Token = "0x601027D")]
    [Address(RVA = "0xEE2AE0", Offset = "0xEE14E0", VA = "0x180EE2AE0")]
    public void CalculateDamping(float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601027D token=0x601027D RVA=0xEE2AE0");
    }

    [Token(Token = "0x601027E")]
    [Address(RVA = "0xEE2B30", Offset = "0xEE1530", VA = "0x180EE2B30")]
    public void Setup(float tremorIntensity, float curveFrequency, float curveIntensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601027E token=0x601027E RVA=0xEE2B30");
    }

    [Token(Token = "0x601027F")]
    [Address(RVA = "0xEE2B50", Offset = "0xEE1550", VA = "0x180EE2B50", Slot = "6")]
    public string DebugOutput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601027F token=0x601027F RVA=0xEE2B50");
    }

    [Token(Token = "0x6010280")]
    [Address(RVA = "0xEE2B90", Offset = "0xEE1590", VA = "0x180EE2B90")]
    public HandShakeEffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010280 token=0x6010280 RVA=0xEE2B90");
    }

    [Token(Token = "0x6010281")]
    [Address(RVA = "0xEE2BE0", Offset = "0xEE15E0", VA = "0x180EE2BE0")]
    [CompilerGenerated]
    private float _003CInitialize_003Eb__37_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010281 token=0x6010281 RVA=0xEE2BE0");
    }

    [Token(Token = "0x6010282")]
    [Address(RVA = "0xEE2C50", Offset = "0xEE1650", VA = "0x180EE2C50")]
    [CompilerGenerated]
    private float _003CInitialize_003Eb__37_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010282 token=0x6010282 RVA=0xEE2C50");
    }
}
