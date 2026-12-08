// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.UltimateBloomStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x200021D")]
[RenderStackVolumePropertyMenu("Post Processing/Ultimate Bloom")]
public sealed class UltimateBloomVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x200021E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F32")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F33")]
        [FieldOffset(Offset = "0x8")]
        public static Func<UltimateBloom, VolumeValue<UltimateBloomSettings>> _003C_003E9__31_0;

        [Token(Token = "0x6000EEE")]
        [Address(RVA = "0x4B42740", Offset = "0x4B41140", VA = "0x184B42740")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EEE token=0x6000EEE RVA=0x4B42740");
        }

        [Token(Token = "0x6000EEF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EEF token=0x6000EEF RVA=0x6C2000");
        }

        [Token(Token = "0x6000EF0")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal VolumeValue<UltimateBloomSettings> _003CBind_003Eb__31_0(UltimateBloom effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EF0 token=0x6000EF0 RVA=0xAD7900");
        }
    }

    [Token(Token = "0x4000F28")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000F29")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _intensity;

    [Token(Token = "0x4000F2A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _threshold;

    [Token(Token = "0x4000F2B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [Tooltip("Multiplies the RGB cutoffs in Threshold mode; does not tint the final bloom.")]
    private VolumeColor _tint;

    [Token(Token = "0x4000F2C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeReference]
    private VolumeChoice<bool> _anamorphicEnabled;

    [Token(Token = "0x4000F2D")]
    [FieldOffset(Offset = "0x40")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _anamorphicIntensity;

    [Token(Token = "0x4000F2E")]
    [FieldOffset(Offset = "0x48")]
    [SerializeReference]
    private VolumeChoice<AnamorphicDirection> _anamorphicDirection;

    [Token(Token = "0x4000F2F")]
    [FieldOffset(Offset = "0x50")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _anamorphicStretch;

    [Token(Token = "0x4000F30")]
    [FieldOffset(Offset = "0x58")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _dirtIntensity;

    [Token(Token = "0x4000F31")]
    [FieldOffset(Offset = "0x60")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _dirtLightIntensity;

    [Token(Token = "0x17000634")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000EE0")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000EE0 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x17000635")]
    public VolumeFloat Intensity
    {
        [Token(Token = "0x6000EE1")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000EE1 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x17000636")]
    public VolumeFloat Threshold
    {
        [Token(Token = "0x6000EE2")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000EE2 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._threshold;
        }
    }

    [Token(Token = "0x17000637")]
    public VolumeColor Tint
    {
        [Token(Token = "0x6000EE3")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EE3 token=0x6000EE3 RVA=0x78C440"); }
    }

    [Token(Token = "0x17000638")]
    public VolumeChoice<bool> AnamorphicEnabled
    {
        [Token(Token = "0x6000EE4")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000EE4 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._anamorphicEnabled;
        }
    }

    [Token(Token = "0x17000639")]
    public VolumeFloat AnamorphicIntensity
    {
        [Token(Token = "0x6000EE5")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000EE5 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._anamorphicIntensity;
        }
    }

    [Token(Token = "0x1700063A")]
    public VolumeChoice<AnamorphicDirection> AnamorphicDirection
    {
        [Token(Token = "0x6000EE6")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000EE6 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._anamorphicDirection;
        }
    }

    [Token(Token = "0x1700063B")]
    public VolumeFloat AnamorphicStretch
    {
        [Token(Token = "0x6000EE7")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x06000EE7 nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._anamorphicStretch;
        }
    }

    [Token(Token = "0x1700063C")]
    public VolumeFloat DirtIntensity
    {
        [Token(Token = "0x6000EE8")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06000EE8 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dirtIntensity;
        }
    }

    [Token(Token = "0x1700063D")]
    public VolumeFloat DirtLightIntensity
    {
        [Token(Token = "0x6000EE9")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06000EE9 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dirtLightIntensity;
        }
    }

    [Token(Token = "0x6000EEA")]
    [Address(RVA = "0x4B41A50", Offset = "0x4B40450", VA = "0x184B41A50", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EEA token=0x6000EEA RVA=0x4B41A50");
    }

    [Token(Token = "0x6000EEB")]
    [Address(RVA = "0x4B41D40", Offset = "0x4B40740", VA = "0x184B41D40", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EEB token=0x6000EEB RVA=0x4B41D40");
    }

    [Token(Token = "0x6000EEC")]
    [Address(RVA = "0x4B41FF0", Offset = "0x4B409F0", VA = "0x184B41FF0")]
    private void Resolve(VolumePropertyState state, ref UltimateBloomSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EEC token=0x6000EEC RVA=0x4B41FF0");
    }

    [Token(Token = "0x6000EED")]
    [Address(RVA = "0x4B42170", Offset = "0x4B40B70", VA = "0x184B42170")]
    public UltimateBloomVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EED token=0x6000EED RVA=0x4B42170");
    }
}
