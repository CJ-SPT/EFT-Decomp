// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.MotionBlurStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000215")]
[RenderStackVolumePropertyMenu("Post Processing/Motion Blur")]
public sealed class MotionBlurVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x2000216")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000F13")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000F14")]
        [FieldOffset(Offset = "0x8")]
        public static Func<MotionBlur, VolumeValue<MotionBlurSettings>> _003C_003E9__7_0;

        [Token(Token = "0x6000EBB")]
        [Address(RVA = "0x4B400C0", Offset = "0x4B3EAC0", VA = "0x184B400C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EBB token=0x6000EBB RVA=0x4B400C0");
        }

        [Token(Token = "0x6000EBC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EBC token=0x6000EBC RVA=0x6C2000");
        }

        [Token(Token = "0x6000EBD")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal VolumeValue<MotionBlurSettings> _003CBind_003Eb__7_0(MotionBlur effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EBD token=0x6000EBD RVA=0xAD7900");
        }
    }

    [Token(Token = "0x4000F11")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000F12")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 0.92f)]
    [Tooltip("Previous-frame accumulation.")]
    private VolumeFloat _amount;

    [Token(Token = "0x17000625")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000EB5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000EB5 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x17000626")]
    public VolumeFloat Amount
    {
        [Token(Token = "0x6000EB6")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000EB6 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._amount;
        }
    }

    [Token(Token = "0x6000EB7")]
    [Address(RVA = "0x4B3FB40", Offset = "0x4B3E540", VA = "0x184B3FB40", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB7 token=0x6000EB7 RVA=0x4B3FB40");
    }

    [Token(Token = "0x6000EB8")]
    [Address(RVA = "0x4B3FC20", Offset = "0x4B3E620", VA = "0x184B3FC20", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB8 token=0x6000EB8 RVA=0x4B3FC20");
    }

    [Token(Token = "0x6000EB9")]
    [Address(RVA = "0x4B3FED0", Offset = "0x4B3E8D0", VA = "0x184B3FED0")]
    private void Resolve(VolumePropertyState state, ref MotionBlurSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EB9 token=0x6000EB9 RVA=0x4B3FED0");
    }

    [Token(Token = "0x6000EBA")]
    [Address(RVA = "0x4B3FF60", Offset = "0x4B3E960", VA = "0x184B3FF60")]
    public MotionBlurVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000EBA token=0x6000EBA RVA=0x4B3FF60");
    }
}
