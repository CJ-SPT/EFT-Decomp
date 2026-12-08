// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.TonemappingStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000219")]
[RenderStackVolumePropertyMenu("Post Processing/Tone Mapping")]
public sealed class ToneMappingVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x200021A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F1E")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F1F")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Tonemapping, VolumeValue<TonemappingSettings>> _003C_003E9__13_0;

        [Token(Token = "0x6000ED0")]
        [Address(RVA = "0x4B40FE0", Offset = "0x4B3F9E0", VA = "0x184B40FE0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ED0 token=0x6000ED0 RVA=0x4B40FE0");
        }

        [Token(Token = "0x6000ED1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ED1 token=0x6000ED1 RVA=0x6C2000");
        }

        [Token(Token = "0x6000ED2")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal VolumeValue<TonemappingSettings> _003CBind_003Eb__13_0(Tonemapping effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ED2 token=0x6000ED2 RVA=0xAD7900");
        }
    }

    [Token(Token = "0x4000F1A")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000F1B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0.001f, 1f)]
    [Tooltip("Luminance below which shadow shaping is applied.")]
    private VolumeFloat _shadowPivot;

    [Token(Token = "0x4000F1C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    [Tooltip("Contrast added below the shadow pivot.")]
    private VolumeFloat _shadowContrast;

    [Token(Token = "0x4000F1D")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    [Tooltip("Balances shaped shadows back towards their original luminance.")]
    private VolumeFloat _shadowBalance;

    [Token(Token = "0x1700062A")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000EC8")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000EC8 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x1700062B")]
    public VolumeFloat ShadowPivot
    {
        [Token(Token = "0x6000EC9")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000EC9 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowPivot;
        }
    }

    [Token(Token = "0x1700062C")]
    public VolumeFloat ShadowContrast
    {
        [Token(Token = "0x6000ECA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000ECA nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowContrast;
        }
    }

    [Token(Token = "0x1700062D")]
    public VolumeFloat ShadowBalance
    {
        [Token(Token = "0x6000ECB")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000ECB nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowBalance;
        }
    }

    [Token(Token = "0x6000ECC")]
    [Address(RVA = "0x4B40880", Offset = "0x4B3F280", VA = "0x184B40880", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ECC token=0x6000ECC RVA=0x4B40880");
    }

    [Token(Token = "0x6000ECD")]
    [Address(RVA = "0x4B409F0", Offset = "0x4B3F3F0", VA = "0x184B409F0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ECD token=0x6000ECD RVA=0x4B409F0");
    }

    [Token(Token = "0x6000ECE")]
    [Address(RVA = "0x4B40CA0", Offset = "0x4B3F6A0", VA = "0x184B40CA0")]
    private void Resolve(VolumePropertyState state, ref TonemappingSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ECE token=0x6000ECE RVA=0x4B40CA0");
    }

    [Token(Token = "0x6000ECF")]
    [Address(RVA = "0x4B40D60", Offset = "0x4B3F760", VA = "0x184B40D60")]
    public ToneMappingVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ECF token=0x6000ECF RVA=0x4B40D60");
    }
}
