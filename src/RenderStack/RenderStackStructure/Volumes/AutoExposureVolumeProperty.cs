// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.AutoexposureStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x20001F9")]
[RenderStackVolumePropertyMenu("Post Processing/Auto Exposure")]
public sealed class AutoExposureVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x20001FA")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000EB3")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000EB4")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Autoexposure, VolumeValue<AutoexposureSettings>> _003C_003E9__13_0;

        [Token(Token = "0x6000E18")]
        [Address(RVA = "0x4B386D0", Offset = "0x4B370D0", VA = "0x184B386D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E18 token=0x6000E18 RVA=0x4B386D0");
        }

        [Token(Token = "0x6000E19")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E19 token=0x6000E19 RVA=0x6C2000");
        }

        [Token(Token = "0x6000E1A")]
        [Address(RVA = "0x9C74B0", Offset = "0x9C5EB0", VA = "0x1809C74B0")]
        internal VolumeValue<AutoexposureSettings> _003CBind_003Eb__13_0(Autoexposure effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E1A token=0x6000E1A RVA=0x9C74B0");
        }
    }

    [Token(Token = "0x4000EAF")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000EB0")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0.001f, 1f)]
    [Tooltip("Target luminance.")]
    private VolumeFloat _targetGrey;

    [Token(Token = "0x4000EB1")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [Tooltip("X/Y: minimum/maximum exposure multiplier, not EV.")]
    private VolumeVector2 _range;

    [Token(Token = "0x4000EB2")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _speed;

    [Token(Token = "0x170005E2")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E10")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E10 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x170005E3")]
    public VolumeFloat TargetGrey
    {
        [Token(Token = "0x6000E11")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E11 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._targetGrey;
        }
    }

    [Token(Token = "0x170005E4")]
    public VolumeVector2 Range
    {
        [Token(Token = "0x6000E12")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E12 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._range;
        }
    }

    [Token(Token = "0x170005E5")]
    public VolumeFloat Speed
    {
        [Token(Token = "0x6000E13")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000E13 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._speed;
        }
    }

    [Token(Token = "0x6000E14")]
    [Address(RVA = "0x4B37DE0", Offset = "0x4B367E0", VA = "0x184B37DE0", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E14 token=0x6000E14 RVA=0x4B37DE0");
    }

    [Token(Token = "0x6000E15")]
    [Address(RVA = "0x4B37F50", Offset = "0x4B36950", VA = "0x184B37F50", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E15 token=0x6000E15 RVA=0x4B37F50");
    }

    [Token(Token = "0x6000E16")]
    [Address(RVA = "0x4B38200", Offset = "0x4B36C00", VA = "0x184B38200")]
    private void Resolve(VolumePropertyState state, ref AutoexposureSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E16 token=0x6000E16 RVA=0x4B38200");
    }

    [Token(Token = "0x6000E17")]
    [Address(RVA = "0x4B38430", Offset = "0x4B36E30", VA = "0x184B38430")]
    public AutoExposureVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E17 token=0x6000E17 RVA=0x4B38430");
    }
}
