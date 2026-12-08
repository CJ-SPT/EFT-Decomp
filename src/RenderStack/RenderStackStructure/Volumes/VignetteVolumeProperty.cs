// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.VignetteStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x200021F")]
[RenderStackVolumePropertyMenu("Post Processing/Vignette")]
public sealed class VignetteVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x2000220")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F39")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F3A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Vignette, VolumeValue<VignetteSettings>> _003C_003E9__16_0;

        [Token(Token = "0x6000EFA")]
        [Address(RVA = "0x4B43070", Offset = "0x4B41A70", VA = "0x184B43070")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EFA token=0x6000EFA RVA=0x4B43070");
        }

        [Token(Token = "0x6000EFB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EFB token=0x6000EFB RVA=0x6C2000");
        }

        [Token(Token = "0x6000EFC")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal VolumeValue<VignetteSettings> _003CBind_003Eb__16_0(Vignette effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EFC token=0x6000EFC RVA=0xAD7900");
        }
    }

    [Token(Token = "0x4000F34")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000F35")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    [Tooltip("Scales distance from screen center, not opacity.")]
    private VolumeFloat _intensity;

    [Token(Token = "0x4000F36")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    [Tooltip("Unaffected inner radius.")]
    private VolumeFloat _innerRadius;

    [Token(Token = "0x4000F37")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    [Tooltip("Full-strength outer radius.")]
    private VolumeFloat _outerRadius;

    [Token(Token = "0x4000F38")]
    [FieldOffset(Offset = "0x38")]
    [SerializeReference]
    [RenderStackVolumeParameter(ShowAlpha = false)]
    [Tooltip("Colour multiplied into the vignette area.")]
    private VolumeColor _color;

    [Token(Token = "0x1700063E")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000EF1")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000EF1 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x1700063F")]
    public VolumeFloat Intensity
    {
        [Token(Token = "0x6000EF2")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000EF2 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x17000640")]
    public VolumeFloat InnerRadius
    {
        [Token(Token = "0x6000EF3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000EF3 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._innerRadius;
        }
    }

    [Token(Token = "0x17000641")]
    public VolumeFloat OuterRadius
    {
        [Token(Token = "0x6000EF4")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000EF4 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outerRadius;
        }
    }

    [Token(Token = "0x17000642")]
    public VolumeColor Color
    {
        [Token(Token = "0x6000EF5")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000EF5 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._color;
        }
    }

    [Token(Token = "0x6000EF6")]
    [Address(RVA = "0x4B427E0", Offset = "0x4B411E0", VA = "0x184B427E0", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EF6 token=0x6000EF6 RVA=0x4B427E0");
    }

    [Token(Token = "0x6000EF7")]
    [Address(RVA = "0x4B42990", Offset = "0x4B41390", VA = "0x184B42990", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EF7 token=0x6000EF7 RVA=0x4B42990");
    }

    [Token(Token = "0x6000EF8")]
    [Address(RVA = "0x4B42C40", Offset = "0x4B41640", VA = "0x184B42C40")]
    private void Resolve(VolumePropertyState state, ref VignetteSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EF8 token=0x6000EF8 RVA=0x4B42C40");
    }

    [Token(Token = "0x6000EF9")]
    [Address(RVA = "0x4B42D40", Offset = "0x4B41740", VA = "0x184B42D40")]
    public VignetteVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EF9 token=0x6000EF9 RVA=0x4B42D40");
    }
}
