// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.SharpenStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000217")]
[RenderStackVolumePropertyMenu("Post Processing/Sharpen")]
public sealed class SharpenVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x2000218")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F18")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F19")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Sharpen, VolumeValue<SharpenSettings>> _003C_003E9__10_0;

        [Token(Token = "0x6000EC5")]
        [Address(RVA = "0x4B407E0", Offset = "0x4B3F1E0", VA = "0x184B407E0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC5 token=0x6000EC5 RVA=0x4B407E0");
        }

        [Token(Token = "0x6000EC6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC6 token=0x6000EC6 RVA=0x6C2000");
        }

        [Token(Token = "0x6000EC7")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal VolumeValue<SharpenSettings> _003CBind_003Eb__10_0(Sharpen effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC7 token=0x6000EC7 RVA=0xAD7900");
        }
    }

    [Token(Token = "0x4000F15")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000F16")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 5f)]
    private VolumeFloat _strength;

    [Token(Token = "0x4000F17")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    [Tooltip("Ringing limit.")]
    private VolumeFloat _clamp;

    [Token(Token = "0x17000627")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000EBE")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000EBE nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x17000628")]
    public VolumeFloat Strength
    {
        [Token(Token = "0x6000EBF")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000EBF nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._strength;
        }
    }

    [Token(Token = "0x17000629")]
    public VolumeFloat Clamp
    {
        [Token(Token = "0x6000EC0")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000EC0 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._clamp;
        }
    }

    [Token(Token = "0x6000EC1")]
    [Address(RVA = "0x4B40160", Offset = "0x4B3EB60", VA = "0x184B40160", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC1 token=0x6000EC1 RVA=0x4B40160");
    }

    [Token(Token = "0x6000EC2")]
    [Address(RVA = "0x4B40290", Offset = "0x4B3EC90", VA = "0x184B40290", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC2 token=0x6000EC2 RVA=0x4B40290");
    }

    [Token(Token = "0x6000EC3")]
    [Address(RVA = "0x4B40540", Offset = "0x4B3EF40", VA = "0x184B40540")]
    private void Resolve(VolumePropertyState state, ref SharpenSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC3 token=0x6000EC3 RVA=0x4B40540");
    }

    [Token(Token = "0x6000EC4")]
    [Address(RVA = "0x4B405F0", Offset = "0x4B3EFF0", VA = "0x184B405F0")]
    public SharpenVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EC4 token=0x6000EC4 RVA=0x4B405F0");
    }
}
