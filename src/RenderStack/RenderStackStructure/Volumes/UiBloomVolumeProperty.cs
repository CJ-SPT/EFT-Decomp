// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.UiBloom;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x200021B")]
[RenderStackVolumePropertyMenu("Post Processing/UI Bloom")]
public sealed class UiBloomVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x200021C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F26")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F27")]
        [FieldOffset(Offset = "0x8")]
        public static Func<UiBloom, VolumeValue<UiBloomSettings>> _003C_003E9__19_0;

        [Token(Token = "0x6000EDD")]
        [Address(RVA = "0x4B419B0", Offset = "0x4B403B0", VA = "0x184B419B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EDD token=0x6000EDD RVA=0x4B419B0");
        }

        [Token(Token = "0x6000EDE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EDE token=0x6000EDE RVA=0x6C2000");
        }

        [Token(Token = "0x6000EDF")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal VolumeValue<UiBloomSettings> _003CBind_003Eb__19_0(UiBloom effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EDF token=0x6000EDF RVA=0xAD7900");
        }
    }

    [Token(Token = "0x4000F20")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000F21")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _intensity;

    [Token(Token = "0x4000F22")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _threshold;

    [Token(Token = "0x4000F23")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _spread;

    [Token(Token = "0x4000F24")]
    [FieldOffset(Offset = "0x38")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _lensFlareIntensity;

    [Token(Token = "0x4000F25")]
    [FieldOffset(Offset = "0x40")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _lensFlareThreshold;

    [Token(Token = "0x1700062E")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000ED3")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000ED3 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x1700062F")]
    public VolumeFloat Intensity
    {
        [Token(Token = "0x6000ED4")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000ED4 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x17000630")]
    public VolumeFloat Threshold
    {
        [Token(Token = "0x6000ED5")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000ED5 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._threshold;
        }
    }

    [Token(Token = "0x17000631")]
    public VolumeFloat Spread
    {
        [Token(Token = "0x6000ED6")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000ED6 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._spread;
        }
    }

    [Token(Token = "0x17000632")]
    public VolumeFloat LensFlareIntensity
    {
        [Token(Token = "0x6000ED7")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000ED7 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lensFlareIntensity;
        }
    }

    [Token(Token = "0x17000633")]
    public VolumeFloat LensFlareThreshold
    {
        [Token(Token = "0x6000ED8")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000ED8 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lensFlareThreshold;
        }
    }

    [Token(Token = "0x6000ED9")]
    [Address(RVA = "0x4B41080", Offset = "0x4B3FA80", VA = "0x184B41080", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ED9 token=0x6000ED9 RVA=0x4B41080");
    }

    [Token(Token = "0x6000EDA")]
    [Address(RVA = "0x4B41270", Offset = "0x4B3FC70", VA = "0x184B41270", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EDA token=0x6000EDA RVA=0x4B41270");
    }

    [Token(Token = "0x6000EDB")]
    [Address(RVA = "0x4B41520", Offset = "0x4B3FF20", VA = "0x184B41520")]
    private void Resolve(VolumePropertyState state, ref UiBloomSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EDB token=0x6000EDB RVA=0x4B41520");
    }

    [Token(Token = "0x6000EDC")]
    [Address(RVA = "0x4B41610", Offset = "0x4B40010", VA = "0x184B41610")]
    public UiBloomVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EDC token=0x6000EDC RVA=0x4B41610");
    }
}
