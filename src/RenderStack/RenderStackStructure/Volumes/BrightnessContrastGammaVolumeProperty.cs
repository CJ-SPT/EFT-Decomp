// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using ImageEffects.BcgStructure;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x20001FB")]
[RenderStackVolumePropertyMenu("Post Processing/Brightness Contrast Gamma")]
public sealed class BrightnessContrastGammaVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x20001FC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000EB9")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000EBA")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BrightnessContrastGamma, VolumeValue<BrightnessContrastGammaSettings>> _003C_003E9__13_0;

        [Token(Token = "0x6000E23")]
        [Address(RVA = "0x4B38ED0", Offset = "0x4B378D0", VA = "0x184B38ED0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E23 token=0x6000E23 RVA=0x4B38ED0");
        }

        [Token(Token = "0x6000E24")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E24 token=0x6000E24 RVA=0x6C2000");
        }

        [Token(Token = "0x6000E25")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal VolumeValue<BrightnessContrastGammaSettings> _003CBind_003Eb__13_0(BrightnessContrastGamma effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E25 token=0x6000E25 RVA=0xD16030");
        }
    }

    [Token(Token = "0x4000EB5")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000EB6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(-100f, 100f)]
    private VolumeFloat _brightness;

    [Token(Token = "0x4000EB7")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(-100f, 100f)]
    private VolumeFloat _contrast;

    [Token(Token = "0x4000EB8")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(0.1f, 9.9f)]
    private VolumeFloat _gamma;

    [Token(Token = "0x170005E6")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E1B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E1B nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x170005E7")]
    public VolumeFloat Brightness
    {
        [Token(Token = "0x6000E1C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E1C nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._brightness;
        }
    }

    [Token(Token = "0x170005E8")]
    public VolumeFloat Contrast
    {
        [Token(Token = "0x6000E1D")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E1D nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._contrast;
        }
    }

    [Token(Token = "0x170005E9")]
    public VolumeFloat Gamma
    {
        [Token(Token = "0x6000E1E")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000E1E nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._gamma;
        }
    }

    [Token(Token = "0x6000E1F")]
    [Address(RVA = "0x4B38770", Offset = "0x4B37170", VA = "0x184B38770", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E1F token=0x6000E1F RVA=0x4B38770");
    }

    [Token(Token = "0x6000E20")]
    [Address(RVA = "0x4B388E0", Offset = "0x4B372E0", VA = "0x184B388E0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E20 token=0x6000E20 RVA=0x4B388E0");
    }

    [Token(Token = "0x6000E21")]
    [Address(RVA = "0x4B38B90", Offset = "0x4B37590", VA = "0x184B38B90")]
    private void Resolve(VolumePropertyState state, ref BrightnessContrastGammaSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E21 token=0x6000E21 RVA=0x4B38B90");
    }

    [Token(Token = "0x6000E22")]
    [Address(RVA = "0x4B38C50", Offset = "0x4B37650", VA = "0x184B38C50")]
    public BrightnessContrastGammaVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E22 token=0x6000E22 RVA=0x4B38C50");
    }
}
