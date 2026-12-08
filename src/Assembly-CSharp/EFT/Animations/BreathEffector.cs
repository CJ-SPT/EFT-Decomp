// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using CW2.Animations;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Animations;

[Serializable]
[Token(Token = "0x200298B")]
public class BreathEffector : IEffector
{
    [Serializable]
    [Token(Token = "0x200298C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400E4DF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400E4E0")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AnimVal, AnimValProcessor> _003C_003E9__46_0;

        [Token(Token = "0x6010274")]
        [Address(RVA = "0xEE1C60", Offset = "0xEE0660", VA = "0x180EE1C60")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010274 token=0x6010274 RVA=0xEE1C60");
        }

        [Token(Token = "0x6010275")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010275 token=0x6010275 RVA=0x6C2000");
        }

        [Token(Token = "0x6010276")]
        [Address(RVA = "0xEE1D00", Offset = "0xEE0700", VA = "0x180EE1D00")]
        internal AnimValProcessor _003CInitialize_003Eb__46_0(AnimVal val)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010276 token=0x6010276 RVA=0xEE1D00");
        }
    }

    [Token(Token = "0x400E4B4")]
    [FieldOffset(Offset = "0x10")]
    public PhysicalBase Physical;

    [Token(Token = "0x400E4B5")]
    [FieldOffset(Offset = "0x18")]
    public bool IsAiming;

    [Token(Token = "0x400E4B6")]
    [FieldOffset(Offset = "0x20")]
    private Spring _handsRotationSpring;

    [Token(Token = "0x400E4B7")]
    [FieldOffset(Offset = "0x28")]
    private ShotEffector _shotEffector;

    [Token(Token = "0x400E4B8")]
    [FieldOffset(Offset = "0x30")]
    public float Intensity;

    [Token(Token = "0x400E4B9")]
    [FieldOffset(Offset = "0x34")]
    [Header("Smooth Random")]
    private float _shakeIntensity;

    [Token(Token = "0x400E4BA")]
    [FieldOffset(Offset = "0x38")]
    public SmoothRandom XRandom;

    [Token(Token = "0x400E4BB")]
    [FieldOffset(Offset = "0x40")]
    public SmoothRandom YRandom;

    [Token(Token = "0x400E4BC")]
    [FieldOffset(Offset = "0x48")]
    private float _breathIntensity;

    [Token(Token = "0x400E4BD")]
    [FieldOffset(Offset = "0x4C")]
    private float _breathFrequency;

    [Token(Token = "0x400E4BE")]
    [FieldOffset(Offset = "0x50")]
    [Header("Tremor")]
    public SmoothRandom TremorXRandom;

    [Token(Token = "0x400E4BF")]
    [FieldOffset(Offset = "0x58")]
    public SmoothRandom TremorYRandom;

    [Token(Token = "0x400E4C0")]
    [FieldOffset(Offset = "0x60")]
    public SmoothRandom TremorZRandom;

    [Token(Token = "0x400E4C1")]
    [FieldOffset(Offset = "0x68")]
    [Header("Hip Wiggle")]
    public SmoothRandom HipXRandom;

    [Token(Token = "0x400E4C2")]
    [FieldOffset(Offset = "0x70")]
    public SmoothRandom HipZRandom;

    [Token(Token = "0x400E4C3")]
    [FieldOffset(Offset = "0x78")]
    public float HipPenalty;

    [Token(Token = "0x400E4C4")]
    [FieldOffset(Offset = "0x80")]
    public AnimVal[] Curves;

    [Token(Token = "0x400E4C5")]
    [FieldOffset(Offset = "0x88")]
    private AnimValProcessor[] _processors;

    [Token(Token = "0x400E4C6")]
    [FieldOffset(Offset = "0x90")]
    public BreathParameters BreathParams;

    [Token(Token = "0x400E4C7")]
    [FieldOffset(Offset = "0x98")]
    public bool TremorOn;

    [Token(Token = "0x400E4C8")]
    [FieldOffset(Offset = "0x99")]
    public bool Fracture;

    [Token(Token = "0x400E4C9")]
    [FieldOffset(Offset = "0x9C")]
    private float _cameraSensetivity;

    [Token(Token = "0x400E4CA")]
    [FieldOffset(Offset = "0xA0")]
    public float StiffUntill;

    [Token(Token = "0x400E4CB")]
    [FieldOffset(Offset = "0xA4")]
    public float EnergyLowerLimit;

    [Token(Token = "0x400E4CC")]
    [FieldOffset(Offset = "0xA8")]
    public float EnergyFractureLimit;

    [Token(Token = "0x400E4CD")]
    [FieldOffset(Offset = "0xAC")]
    public float AmplitudeGainPerShot;

    [Token(Token = "0x400E4CE")]
    [FieldOffset(Offset = "0xB0")]
    public float Delay;

    [Token(Token = "0x400E4CF")]
    [FieldOffset(Offset = "0xB4")]
    [Header("Mounting")]
    public float MountingVerticalOutOfBreathMultiplier;

    [Token(Token = "0x400E4D0")]
    [FieldOffset(Offset = "0xB8")]
    public float MountingHorizontalOutOfBreathMultiplier;

    [Token(Token = "0x400E4D1")]
    [FieldOffset(Offset = "0xBC")]
    public float BipodOutOfBreathMultiplier;

    [Token(Token = "0x400E4D2")]
    [FieldOffset(Offset = "0xC0")]
    public bool IsInMounting;

    [Token(Token = "0x400E4D3")]
    [FieldOffset(Offset = "0xC1")]
    public bool IsVerticalMounting;

    [Token(Token = "0x400E4D4")]
    [FieldOffset(Offset = "0xC2")]
    public bool IsBipodUsed;

    [Token(Token = "0x400E4D5")]
    [FieldOffset(Offset = "0xC8")]
    public Player.BetterValueBlender AmplitudeGain;

    [Token(Token = "0x400E4D6")]
    [FieldOffset(Offset = "0xD0")]
    public Player.BetterValueBlender Hardness;

    [Token(Token = "0x400E4D7")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Vector2 _baseHipRandomAmplitudes;

    [Token(Token = "0x400E4D8")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private Vector2 _randomBetween;

    [Token(Token = "0x400E4D9")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private float _shotHardness;

    [Token(Token = "0x400E4DA")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private AnimationCurve _lackOfOxygenStrength;

    [Token(Token = "0x400E4DB")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private float Overweight__BackingField;

    [Token(Token = "0x400E4DC")]
    [FieldOffset(Offset = "0x100")]
    public Compute<float> OxygenLevel;

    [Token(Token = "0x400E4DD")]
    [FieldOffset(Offset = "0x108")]
    public Compute<float> StaminaLevel;

    [Token(Token = "0x400E4DE")]
    [FieldOffset(Offset = "0x110")]
    public bool TestBreath;

    [Token(Token = "0x1700271A")]
    public float Overweight
    {
        [Token(Token = "0x6010266")]
        [Address(RVA = "0xE20260", Offset = "0xE1EC60", VA = "0x180E20260")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06010266 nativeRVA=0xE20260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Overweight__BackingField;
        }
        [Token(Token = "0x6010267")]
        [Address(RVA = "0xE20270", Offset = "0xE1EC70", VA = "0x180E20270")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06010267 nativeRVA=0xE20270.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Overweight__BackingField = value;
        }
    }

    [Token(Token = "0x6010268")]
    [Address(RVA = "0xEE0260", Offset = "0xEDEC60", VA = "0x180EE0260", Slot = "4")]
    public void Initialize(PlayerSpring playerSpring)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010268 token=0x6010268 RVA=0xEE0260");
    }

    [Token(Token = "0x6010269")]
    [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
    public void SetShotEffector(ShotEffector effector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010269 token=0x6010269 RVA=0x7246B0");
    }

    [Token(Token = "0x601026A")]
    [Address(RVA = "0xEE09D0", Offset = "0xEDF3D0", VA = "0x180EE09D0")]
    public void OnShot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601026A token=0x601026A RVA=0xEE09D0");
    }

    [Token(Token = "0x601026B")]
    [Address(RVA = "0xEE0C80", Offset = "0xEDF680", VA = "0x180EE0C80", Slot = "5")]
    public void Process(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601026B token=0x601026B RVA=0xEE0C80");
    }

    [Token(Token = "0x601026C")]
    [Address(RVA = "0xEE1890", Offset = "0xEE0290", VA = "0x180EE1890")]
    public void SetMounting(bool isMounted, bool isVertical)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601026C token=0x601026C RVA=0xEE1890");
    }

    [Token(Token = "0x601026D")]
    [Address(RVA = "0xEE18A0", Offset = "0xEE02A0", VA = "0x180EE18A0")]
    public void SetBipod(bool bipodUsed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601026D token=0x601026D RVA=0xEE18A0");
    }

    [Token(Token = "0x601026E")]
    [Address(RVA = "0xEE18B0", Offset = "0xEE02B0", VA = "0x180EE18B0", Slot = "6")]
    public string DebugOutput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601026E token=0x601026E RVA=0xEE18B0");
    }

    [Token(Token = "0x601026F")]
    [Address(RVA = "0xEE18F0", Offset = "0xEE02F0", VA = "0x180EE18F0")]
    public BreathEffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601026F token=0x601026F RVA=0xEE18F0");
    }

    [Token(Token = "0x6010270")]
    [Address(RVA = "0xEE1AE0", Offset = "0xEE04E0", VA = "0x180EE1AE0")]
    [CompilerGenerated]
    private float _003CInitialize_003Eb__46_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010270 token=0x6010270 RVA=0xEE1AE0");
    }

    [Token(Token = "0x6010271")]
    [Address(RVA = "0xEE1B40", Offset = "0xEE0540", VA = "0x180EE1B40")]
    [CompilerGenerated]
    private float _003CInitialize_003Eb__46_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010271 token=0x6010271 RVA=0xEE1B40");
    }

    [Token(Token = "0x6010272")]
    [Address(RVA = "0xEE1B70", Offset = "0xEE0570", VA = "0x180EE1B70")]
    [CompilerGenerated]
    private float _003CInitialize_003Eb__46_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010272 token=0x6010272 RVA=0xEE1B70");
    }

    [Token(Token = "0x6010273")]
    [Address(RVA = "0xEE1C00", Offset = "0xEE0600", VA = "0x180EE1C00")]
    [CompilerGenerated]
    private float _003CInitialize_003Eb__46_4()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010273 token=0x6010273 RVA=0xEE1C00");
    }
}
