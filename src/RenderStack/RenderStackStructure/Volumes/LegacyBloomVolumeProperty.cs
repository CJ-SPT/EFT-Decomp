// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.BloomStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x20001FD")]
[RenderStackVolumePropertyMenu("Post Processing/Legacy Bloom")]
public sealed class LegacyBloomVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x20001FE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000EBF")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000EC0")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Bloom, VolumeValue<BloomSettings>> _003C_003E9__13_0;

        [Token(Token = "0x6000E2E")]
        [Address(RVA = "0x4B396D0", Offset = "0x4B380D0", VA = "0x184B396D0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E2E token=0x6000E2E RVA=0x4B396D0");
        }

        [Token(Token = "0x6000E2F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E2F token=0x6000E2F RVA=0x6C2000");
        }

        [Token(Token = "0x6000E30")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal VolumeValue<BloomSettings> _003CBind_003Eb__13_0(Bloom effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E30 token=0x6000E30 RVA=0xAD7900");
        }
    }

    [Token(Token = "0x4000EBB")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000EBC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _intensity;

    [Token(Token = "0x4000EBD")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _threshold;

    [Token(Token = "0x4000EBE")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _spread;

    [Token(Token = "0x170005EA")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E26")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E26 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x170005EB")]
    public VolumeFloat Intensity
    {
        [Token(Token = "0x6000E27")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E27 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x170005EC")]
    public VolumeFloat Threshold
    {
        [Token(Token = "0x6000E28")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E28 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._threshold;
        }
    }

    [Token(Token = "0x170005ED")]
    public VolumeFloat Spread
    {
        [Token(Token = "0x6000E29")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000E29 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._spread;
        }
    }

    [Token(Token = "0x6000E2A")]
    [Address(RVA = "0x4B38F70", Offset = "0x4B37970", VA = "0x184B38F70", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E2A token=0x6000E2A RVA=0x4B38F70");
    }

    [Token(Token = "0x6000E2B")]
    [Address(RVA = "0x4B390E0", Offset = "0x4B37AE0", VA = "0x184B390E0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E2B token=0x6000E2B RVA=0x4B390E0");
    }

    [Token(Token = "0x6000E2C")]
    [Address(RVA = "0x4B39390", Offset = "0x4B37D90", VA = "0x184B39390")]
    private void Resolve(VolumePropertyState state, ref BloomSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E2C token=0x6000E2C RVA=0x4B39390");
    }

    [Token(Token = "0x6000E2D")]
    [Address(RVA = "0x4B39450", Offset = "0x4B37E50", VA = "0x184B39450")]
    public LegacyBloomVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E2D token=0x6000E2D RVA=0x4B39450");
    }
}
