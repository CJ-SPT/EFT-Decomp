// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.HbaoStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x20001F3")]
[RenderStackVolumePropertyMenu("Graphics Quality/HBAO")]
public sealed class HbaoVolumeProperty : RenderStackVolumeProperty
{
    [Token(Token = "0x4000E91")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000E92")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 10f)]
    private VolumeFloat _intensity;

    [Token(Token = "0x4000E93")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0.01f)]
    private VolumeFloat _radius;

    [Token(Token = "0x4000E94")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _maxDistance;

    [Token(Token = "0x4000E95")]
    [FieldOffset(Offset = "0x38")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _distanceFalloff;

    [Token(Token = "0x170005C4")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000DDD")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000DDD nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x170005C5")]
    public VolumeFloat Intensity
    {
        [Token(Token = "0x6000DDE")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000DDE nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x170005C6")]
    public VolumeFloat Radius
    {
        [Token(Token = "0x6000DDF")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000DDF nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._radius;
        }
    }

    [Token(Token = "0x170005C7")]
    public VolumeFloat MaxDistance
    {
        [Token(Token = "0x6000DE0")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000DE0 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxDistance;
        }
    }

    [Token(Token = "0x170005C8")]
    public VolumeFloat DistanceFalloff
    {
        [Token(Token = "0x6000DE1")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000DE1 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._distanceFalloff;
        }
    }

    [Token(Token = "0x6000DE2")]
    [Address(RVA = "0x4B34C30", Offset = "0x4B33630", VA = "0x184B34C30", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DE2 token=0x6000DE2 RVA=0x4B34C30");
    }

    [Token(Token = "0x6000DE3")]
    [Address(RVA = "0x4B34DE0", Offset = "0x4B337E0", VA = "0x184B34DE0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DE3 token=0x6000DE3 RVA=0x4B34DE0");
    }

    [Token(Token = "0x6000DE4")]
    [Address(RVA = "0x4B35070", Offset = "0x4B33A70", VA = "0x184B35070")]
    private void Resolve(VolumePropertyState state, ref HbaoSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DE4 token=0x6000DE4 RVA=0x4B35070");
    }

    [Token(Token = "0x6000DE5")]
    [Address(RVA = "0x4B35140", Offset = "0x4B33B40", VA = "0x184B35140")]
    public HbaoVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DE5 token=0x6000DE5 RVA=0x4B35140");
    }
}
