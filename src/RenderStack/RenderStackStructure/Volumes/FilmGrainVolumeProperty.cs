// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.FilmicNoiseStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x200020D")]
[RenderStackVolumePropertyMenu("Post Processing/Film Grain")]
public sealed class FilmGrainVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x200020E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000EFD")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000EFE")]
        [FieldOffset(Offset = "0x8")]
        public static Func<FilmicNoise, VolumeValue<FilmicNoiseSettings>> _003C_003E9__7_0;

        [Token(Token = "0x6000E91")]
        [Address(RVA = "0x4B3E3B0", Offset = "0x4B3CDB0", VA = "0x184B3E3B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E91 token=0x6000E91 RVA=0x4B3E3B0");
        }

        [Token(Token = "0x6000E92")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E92 token=0x6000E92 RVA=0x6C2000");
        }

        [Token(Token = "0x6000E93")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal VolumeValue<FilmicNoiseSettings> _003CBind_003Eb__7_0(FilmicNoise effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E93 token=0x6000E93 RVA=0xD16030");
        }
    }

    [Token(Token = "0x4000EFB")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000EFC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _intensity;

    [Token(Token = "0x17000617")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E8B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E8B nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x17000618")]
    public VolumeFloat Intensity
    {
        [Token(Token = "0x6000E8C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E8C nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x6000E8D")]
    [Address(RVA = "0x4B3DE30", Offset = "0x4B3C830", VA = "0x184B3DE30", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E8D token=0x6000E8D RVA=0x4B3DE30");
    }

    [Token(Token = "0x6000E8E")]
    [Address(RVA = "0x4B3DF10", Offset = "0x4B3C910", VA = "0x184B3DF10", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E8E token=0x6000E8E RVA=0x4B3DF10");
    }

    [Token(Token = "0x6000E8F")]
    [Address(RVA = "0x4B3E1C0", Offset = "0x4B3CBC0", VA = "0x184B3E1C0")]
    private void Resolve(VolumePropertyState state, ref FilmicNoiseSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E8F token=0x6000E8F RVA=0x4B3E1C0");
    }

    [Token(Token = "0x6000E90")]
    [Address(RVA = "0x4B3E250", Offset = "0x4B3CC50", VA = "0x184B3E250")]
    public FilmGrainVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E90 token=0x6000E90 RVA=0x4B3E250");
    }
}
