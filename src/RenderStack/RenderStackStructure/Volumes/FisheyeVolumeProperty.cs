// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.FisheyeStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x200020F")]
[RenderStackVolumePropertyMenu("Post Processing/Fisheye")]
public sealed class FisheyeVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x2000210")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F03")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F04")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Fisheye, VolumeValue<FisheyeSettings>> _003C_003E9__13_0;

        [Token(Token = "0x6000E9C")]
        [Address(RVA = "0x4B3EBB0", Offset = "0x4B3D5B0", VA = "0x184B3EBB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E9C token=0x6000E9C RVA=0x4B3EBB0");
        }

        [Token(Token = "0x6000E9D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E9D token=0x6000E9D RVA=0x6C2000");
        }

        [Token(Token = "0x6000E9E")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal VolumeValue<FisheyeSettings> _003CBind_003Eb__13_0(Fisheye effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E9E token=0x6000E9E RVA=0xAD7900");
        }
    }

    [Token(Token = "0x4000EFF")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000F00")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _intensity;

    [Token(Token = "0x4000F01")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 4f)]
    private VolumeFloat _strengthX;

    [Token(Token = "0x4000F02")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 4f)]
    private VolumeFloat _strengthY;

    [Token(Token = "0x17000619")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E94")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E94 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x1700061A")]
    public VolumeFloat Intensity
    {
        [Token(Token = "0x6000E95")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E95 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x1700061B")]
    public VolumeFloat StrengthX
    {
        [Token(Token = "0x6000E96")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E96 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._strengthX;
        }
    }

    [Token(Token = "0x1700061C")]
    public VolumeFloat StrengthY
    {
        [Token(Token = "0x6000E97")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000E97 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._strengthY;
        }
    }

    [Token(Token = "0x6000E98")]
    [Address(RVA = "0x4B3E450", Offset = "0x4B3CE50", VA = "0x184B3E450", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E98 token=0x6000E98 RVA=0x4B3E450");
    }

    [Token(Token = "0x6000E99")]
    [Address(RVA = "0x4B3E5C0", Offset = "0x4B3CFC0", VA = "0x184B3E5C0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E99 token=0x6000E99 RVA=0x4B3E5C0");
    }

    [Token(Token = "0x6000E9A")]
    [Address(RVA = "0x4B3E870", Offset = "0x4B3D270", VA = "0x184B3E870")]
    private void Resolve(VolumePropertyState state, ref FisheyeSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E9A token=0x6000E9A RVA=0x4B3E870");
    }

    [Token(Token = "0x6000E9B")]
    [Address(RVA = "0x4B3E930", Offset = "0x4B3D330", VA = "0x184B3E930")]
    public FisheyeVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E9B token=0x6000E9B RVA=0x4B3E930");
    }
}
