// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.MaskedOcclusionStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x20001F4")]
[RenderStackVolumePropertyMenu("Graphics Quality/Masked Ambient Occlusion")]
public sealed class MaskedOcclusionVolumeProperty : RenderStackVolumeProperty
{
    [Token(Token = "0x4000E96")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000E97")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 4f)]
    private VolumeFloat _intensity;

    [Token(Token = "0x4000E98")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _radius;

    [Token(Token = "0x4000E99")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _maxDistance;

    [Token(Token = "0x170005C9")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000DE6")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000DE6 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x170005CA")]
    public VolumeFloat Intensity
    {
        [Token(Token = "0x6000DE7")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000DE7 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x170005CB")]
    public VolumeFloat Radius
    {
        [Token(Token = "0x6000DE8")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000DE8 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._radius;
        }
    }

    [Token(Token = "0x170005CC")]
    public VolumeFloat MaxDistance
    {
        [Token(Token = "0x6000DE9")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000DE9 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxDistance;
        }
    }

    [Token(Token = "0x6000DEA")]
    [Address(RVA = "0x4B35450", Offset = "0x4B33E50", VA = "0x184B35450", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DEA token=0x6000DEA RVA=0x4B35450");
    }

    [Token(Token = "0x6000DEB")]
    [Address(RVA = "0x4B355C0", Offset = "0x4B33FC0", VA = "0x184B355C0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DEB token=0x6000DEB RVA=0x4B355C0");
    }

    [Token(Token = "0x6000DEC")]
    [Address(RVA = "0x4B35850", Offset = "0x4B34250", VA = "0x184B35850")]
    private void Resolve(VolumePropertyState state, ref MaskedOcclusionSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DEC token=0x6000DEC RVA=0x4B35850");
    }

    [Token(Token = "0x6000DED")]
    [Address(RVA = "0x4B35910", Offset = "0x4B34310", VA = "0x184B35910")]
    public MaskedOcclusionVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DED token=0x6000DED RVA=0x4B35910");
    }
}
