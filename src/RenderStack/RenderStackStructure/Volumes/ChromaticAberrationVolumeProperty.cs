// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.ChromaticAberrationStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000201")]
[RenderStackVolumePropertyMenu("Graphics Quality/Chromatic Aberration")]
public sealed class ChromaticAberrationVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x2000202")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000EC9")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000ECA")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ChromaticAberration, VolumeValue<ChromaticAberrationSettings>> _003C_003E9__7_0;

        [Token(Token = "0x6000E42")]
        [Address(RVA = "0x4B3A4C0", Offset = "0x4B38EC0", VA = "0x184B3A4C0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E42 token=0x6000E42 RVA=0x4B3A4C0");
        }

        [Token(Token = "0x6000E43")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E43 token=0x6000E43 RVA=0x6C2000");
        }

        [Token(Token = "0x6000E44")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal VolumeValue<ChromaticAberrationSettings> _003CBind_003Eb__7_0(ChromaticAberration effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E44 token=0x6000E44 RVA=0xD16030");
        }
    }

    [Token(Token = "0x4000EC7")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000EC8")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 0.03f)]
    [Tooltip("Colour channel separation.")]
    private VolumeFloat _shift;

    [Token(Token = "0x170005F2")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E3C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E3C nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x170005F3")]
    public VolumeFloat Shift
    {
        [Token(Token = "0x6000E3D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E3D nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shift;
        }
    }

    [Token(Token = "0x6000E3E")]
    [Address(RVA = "0x4B39F40", Offset = "0x4B38940", VA = "0x184B39F40", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E3E token=0x6000E3E RVA=0x4B39F40");
    }

    [Token(Token = "0x6000E3F")]
    [Address(RVA = "0x4B3A020", Offset = "0x4B38A20", VA = "0x184B3A020", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E3F token=0x6000E3F RVA=0x4B3A020");
    }

    [Token(Token = "0x6000E40")]
    [Address(RVA = "0x4B3A2D0", Offset = "0x4B38CD0", VA = "0x184B3A2D0")]
    private void Resolve(VolumePropertyState state, ref ChromaticAberrationSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E40 token=0x6000E40 RVA=0x4B3A2D0");
    }

    [Token(Token = "0x6000E41")]
    [Address(RVA = "0x4B3A360", Offset = "0x4B38D60", VA = "0x184B3A360")]
    public ChromaticAberrationVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E41 token=0x6000E41 RVA=0x4B3A360");
    }
}
