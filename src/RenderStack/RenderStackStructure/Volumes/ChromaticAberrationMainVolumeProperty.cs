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
[Token(Token = "0x20001FF")]
[RenderStackVolumePropertyMenu("Post Processing/Main Chromatic Aberration")]
public sealed class ChromaticAberrationMainVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x2000200")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000EC5")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000EC6")]
        [FieldOffset(Offset = "0x8")]
        public static Func<ChromaticAberrationMain, VolumeValue<ChromaticAberrationMainSettings>> _003C_003E9__13_0;

        [Token(Token = "0x6000E39")]
        [Address(RVA = "0x4B39EA0", Offset = "0x4B388A0", VA = "0x184B39EA0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E39 token=0x6000E39 RVA=0x4B39EA0");
        }

        [Token(Token = "0x6000E3A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E3A token=0x6000E3A RVA=0x6C2000");
        }

        [Token(Token = "0x6000E3B")]
        [Address(RVA = "0x9381A0", Offset = "0x936BA0", VA = "0x1809381A0")]
        internal VolumeValue<ChromaticAberrationMainSettings> _003CBind_003Eb__13_0(ChromaticAberrationMain effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E3B token=0x6000E3B RVA=0x9381A0");
        }
    }

    [Token(Token = "0x4000EC1")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000EC2")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 0.03f)]
    private VolumeFloat _shift;

    [Token(Token = "0x4000EC3")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    private VolumeFloat _width;

    [Token(Token = "0x4000EC4")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    private VolumeChoice<bool> _simple;

    [Token(Token = "0x170005EE")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E31")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E31 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x170005EF")]
    public VolumeFloat Shift
    {
        [Token(Token = "0x6000E32")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E32 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shift;
        }
    }

    [Token(Token = "0x170005F0")]
    public VolumeFloat Width
    {
        [Token(Token = "0x6000E33")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E33 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._width;
        }
    }

    [Token(Token = "0x170005F1")]
    public VolumeChoice<bool> Simple
    {
        [Token(Token = "0x6000E34")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000E34 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._simple;
        }
    }

    [Token(Token = "0x6000E35")]
    [Address(RVA = "0x4B39770", Offset = "0x4B38170", VA = "0x184B39770", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E35 token=0x6000E35 RVA=0x4B39770");
    }

    [Token(Token = "0x6000E36")]
    [Address(RVA = "0x4B398E0", Offset = "0x4B382E0", VA = "0x184B398E0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E36 token=0x6000E36 RVA=0x4B398E0");
    }

    [Token(Token = "0x6000E37")]
    [Address(RVA = "0x4B39B90", Offset = "0x4B38590", VA = "0x184B39B90")]
    private void Resolve(VolumePropertyState state, ref ChromaticAberrationMainSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E37 token=0x6000E37 RVA=0x4B39B90");
    }

    [Token(Token = "0x6000E38")]
    [Address(RVA = "0x4B39C50", Offset = "0x4B38650", VA = "0x184B39C50")]
    public ChromaticAberrationMainVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E38 token=0x6000E38 RVA=0x4B39C50");
    }
}
