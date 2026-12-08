// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Animations;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
[Token(Token = "0x2000B80")]
public class WalkEffector : IEffector
{
    [Token(Token = "0x2000B81")]
    public enum EWalkPreset
    {
        [Token(Token = "0x4004537")]
        normal,

        [Token(Token = "0x4004538")]
        lame,

        [Token(Token = "0x4004539")]
        sprint,

        [Token(Token = "0x400453A")]
        duck,
    }

    [Serializable]
    [Token(Token = "0x2000B82")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400453B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400453C")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AnimVal, AnimValProcessor> _003C_003E9__23_2;

        [Token(Token = "0x400453D")]
        [FieldOffset(Offset = "0x10")]
        public static Func<WalkPreset, AnimValProcessor[]> _003C_003E9__23_0;

        [Token(Token = "0x400453E")]
        [FieldOffset(Offset = "0x18")]
        public static Func<AnimVal, AnimValProcessor> _003C_003E9__23_3;

        [Token(Token = "0x400453F")]
        [FieldOffset(Offset = "0x20")]
        public static Func<WalkPreset, AnimValProcessor[]> _003C_003E9__23_1;

        [Token(Token = "0x4004540")]
        [FieldOffset(Offset = "0x28")]
        public static Func<AnimValProcessor[], IEnumerable<AnimValProcessor>> _003C_003E9__23_4;

        [Token(Token = "0x4004541")]
        [FieldOffset(Offset = "0x30")]
        public static Func<AnimValProcessor[], IEnumerable<AnimValProcessor>> _003C_003E9__23_5;

        [Token(Token = "0x60051A0")]
        [Address(RVA = "0x1E96320", Offset = "0x1E94D20", VA = "0x181E96320")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051A0 token=0x60051A0 RVA=0x1E96320");
        }

        [Token(Token = "0x60051A1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051A1 token=0x60051A1 RVA=0x6C2000");
        }

        [Token(Token = "0x60051A2")]
        [Address(RVA = "0x1E963C0", Offset = "0x1E94DC0", VA = "0x181E963C0")]
        internal AnimValProcessor[] _003CInitialize_003Eb__23_0(WalkPreset p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051A2 token=0x60051A2 RVA=0x1E963C0");
        }

        [Token(Token = "0x60051A3")]
        [Address(RVA = "0x1E965D0", Offset = "0x1E94FD0", VA = "0x181E965D0")]
        internal AnimValProcessor _003CInitialize_003Eb__23_2(AnimVal curve)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051A3 token=0x60051A3 RVA=0x1E965D0");
        }

        [Token(Token = "0x60051A4")]
        [Address(RVA = "0x1E96660", Offset = "0x1E95060", VA = "0x181E96660")]
        internal AnimValProcessor[] _003CInitialize_003Eb__23_1(WalkPreset p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051A4 token=0x60051A4 RVA=0x1E96660");
        }

        [Token(Token = "0x60051A5")]
        [Address(RVA = "0x1E96870", Offset = "0x1E95270", VA = "0x181E96870")]
        internal AnimValProcessor _003CInitialize_003Eb__23_3(AnimVal curve)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051A5 token=0x60051A5 RVA=0x1E96870");
        }

        [Token(Token = "0x60051A6")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal IEnumerable<AnimValProcessor> _003CInitialize_003Eb__23_4(AnimValProcessor[] presets)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051A6 token=0x60051A6 RVA=0x7BF0C0");
        }

        [Token(Token = "0x60051A7")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal IEnumerable<AnimValProcessor> _003CInitialize_003Eb__23_5(AnimValProcessor[] presets)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051A7 token=0x60051A7 RVA=0x7BF0C0");
        }
    }

    [Token(Token = "0x4004526")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Transform Transform__BackingField;

    [Token(Token = "0x4004527")]
    [FieldOffset(Offset = "0x18")]
    public float StepFrequency;

    [Token(Token = "0x4004528")]
    [FieldOffset(Offset = "0x1C")]
    public float Intensity;

    [Token(Token = "0x4004529")]
    [FieldOffset(Offset = "0x20")]
    public float SideSpeedMultyplyer;

    [Token(Token = "0x400452A")]
    [FieldOffset(Offset = "0x24")]
    public float BackSpeedMultyplyer;

    [Token(Token = "0x400452B")]
    [FieldOffset(Offset = "0x28")]
    public float Treshold;

    [Token(Token = "0x400452C")]
    [FieldOffset(Offset = "0x2C")]
    private Vector3 _lastPosition;

    [Token(Token = "0x400452D")]
    [FieldOffset(Offset = "0x38")]
    private bool _isWalking;

    [Token(Token = "0x400452E")]
    [FieldOffset(Offset = "0x40")]
    public WalkPreset[] Presets;

    [Token(Token = "0x400452F")]
    [FieldOffset(Offset = "0x48")]
    [FormerlySerializedAs("CameraPresets")]
    public WalkPreset[] OverweightPresets;

    [Token(Token = "0x4004530")]
    [FieldOffset(Offset = "0x50")]
    public AnimValProcessor[][] PresetProcessors;

    [Token(Token = "0x4004531")]
    [FieldOffset(Offset = "0x58")]
    public AnimValProcessor[][] OverweightPresetProcessors;

    [Token(Token = "0x4004532")]
    [FieldOffset(Offset = "0x60")]
    public Vector2[] IntensityMinMax;

    [Token(Token = "0x4004533")]
    [FieldOffset(Offset = "0x68")]
    public float Overweight;

    [Token(Token = "0x4004534")]
    [FieldOffset(Offset = "0x6C")]
    public EWalkPreset CurrentWalkPreset;

    [Token(Token = "0x4004535")]
    [FieldOffset(Offset = "0x70")]
    private float _speed;

    [Token(Token = "0x17000CAC")]
    public Transform Transform
    {
        [Token(Token = "0x6005196")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06005196 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Transform__BackingField;
        }
        [Token(Token = "0x6005197")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005197 token=0x6005197 RVA=0x700780"); }
    }

    [Token(Token = "0x17000CAD")]
    public float Speed
    {
        [Token(Token = "0x6005198")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get
        {
            // Reimplemented token=0x06005198 nativeRVA=0xA6F990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._speed;
        }
        [Token(Token = "0x6005199")]
        [Address(RVA = "0x1E95470", Offset = "0x1E93E70", VA = "0x181E95470")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005199 token=0x6005199 RVA=0x1E95470"); }
    }

    [Token(Token = "0x600519A")]
    [Address(RVA = "0x1E954F0", Offset = "0x1E93EF0", VA = "0x181E954F0", Slot = "4")]
    public void Initialize(PlayerSpring playerSpring)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600519A token=0x600519A RVA=0x1E954F0");
    }

    [Token(Token = "0x600519B")]
    [Address(RVA = "0x1E95FD0", Offset = "0x1E949D0", VA = "0x181E95FD0")]
    public void OnStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600519B token=0x600519B RVA=0x1E95FD0");
    }

    [Token(Token = "0x600519C")]
    [Address(RVA = "0x1E960C0", Offset = "0x1E94AC0", VA = "0x181E960C0", Slot = "5")]
    public void Process(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600519C token=0x600519C RVA=0x1E960C0");
    }

    [Token(Token = "0x600519D")]
    [Address(RVA = "0x1E961E0", Offset = "0x1E94BE0", VA = "0x181E961E0", Slot = "6")]
    public string DebugOutput()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600519D token=0x600519D RVA=0x1E961E0");
    }

    [Token(Token = "0x600519E")]
    [Address(RVA = "0x1E96220", Offset = "0x1E94C20", VA = "0x181E96220")]
    public void AdjustPose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600519E token=0x600519E RVA=0x1E96220");
    }

    [Token(Token = "0x600519F")]
    [Address(RVA = "0x1E96230", Offset = "0x1E94C30", VA = "0x181E96230")]
    public WalkEffector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600519F token=0x600519F RVA=0x1E96230");
    }
}
