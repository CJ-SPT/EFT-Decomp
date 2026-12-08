// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.DesaturateStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x200020B")]
[RenderStackVolumePropertyMenu("Post Processing/Desaturate")]
public sealed class DesaturateVolumeProperty : RenderStackVolumeProperty
{
    [Serializable]
    [Token(Token = "0x200020C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000EF9")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000EFA")]
        [FieldOffset(Offset = "0x8")]
        public static Func<Desaturate, VolumeValue<DesaturateSettings>> _003C_003E9__22_0;

        [Token(Token = "0x6000E88")]
        [Address(RVA = "0x4B3DD90", Offset = "0x4B3C790", VA = "0x184B3DD90")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E88 token=0x6000E88 RVA=0x4B3DD90");
        }

        [Token(Token = "0x6000E89")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E89 token=0x6000E89 RVA=0x6C2000");
        }

        [Token(Token = "0x6000E8A")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal VolumeValue<DesaturateSettings> _003CBind_003Eb__22_0(Desaturate effect)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E8A token=0x6000E8A RVA=0xD16030");
        }
    }

    [Token(Token = "0x4000EF2")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _amount;

    [Token(Token = "0x4000EF3")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000EF4")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    private VolumeFloat _rampOffsetR;

    [Token(Token = "0x4000EF5")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    private VolumeFloat _rampOffsetG;

    [Token(Token = "0x4000EF6")]
    [FieldOffset(Offset = "0x38")]
    [SerializeReference]
    private VolumeFloat _rampOffsetB;

    [Token(Token = "0x4000EF7")]
    [FieldOffset(Offset = "0x40")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _radius;

    [Token(Token = "0x4000EF8")]
    [FieldOffset(Offset = "0x48")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    private VolumeFloat _radiusFalloff;

    [Token(Token = "0x17000610")]
    public VolumeFloat Amount
    {
        [Token(Token = "0x6000E7D")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E7D nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._amount;
        }
    }

    [Token(Token = "0x17000611")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E7E")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E7E nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x17000612")]
    public VolumeFloat RampOffsetR
    {
        [Token(Token = "0x6000E7F")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E7F nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._rampOffsetR;
        }
    }

    [Token(Token = "0x17000613")]
    public VolumeFloat RampOffsetG
    {
        [Token(Token = "0x6000E80")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000E80 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._rampOffsetG;
        }
    }

    [Token(Token = "0x17000614")]
    public VolumeFloat RampOffsetB
    {
        [Token(Token = "0x6000E81")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000E81 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._rampOffsetB;
        }
    }

    [Token(Token = "0x17000615")]
    public VolumeFloat Radius
    {
        [Token(Token = "0x6000E82")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000E82 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._radius;
        }
    }

    [Token(Token = "0x17000616")]
    public VolumeFloat RadiusFalloff
    {
        [Token(Token = "0x6000E83")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000E83 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._radiusFalloff;
        }
    }

    [Token(Token = "0x6000E84")]
    [Address(RVA = "0x4B3D3B0", Offset = "0x4B3BDB0", VA = "0x184B3D3B0", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E84 token=0x6000E84 RVA=0x4B3D3B0");
    }

    [Token(Token = "0x6000E85")]
    [Address(RVA = "0x4B3D5E0", Offset = "0x4B3BFE0", VA = "0x184B3D5E0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E85 token=0x6000E85 RVA=0x4B3D5E0");
    }

    [Token(Token = "0x6000E86")]
    [Address(RVA = "0x4B3D890", Offset = "0x4B3C290", VA = "0x184B3D890")]
    private void Resolve(VolumePropertyState state, ref DesaturateSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E86 token=0x6000E86 RVA=0x4B3D890");
    }

    [Token(Token = "0x6000E87")]
    [Address(RVA = "0x4B3D990", Offset = "0x4B3C390", VA = "0x184B3D990")]
    public DesaturateVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E87 token=0x6000E87 RVA=0x4B3D990");
    }
}
