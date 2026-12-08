// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ScatteringStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x20001F7")]
[RenderStackVolumePropertyMenu("Environment/Fog")]
public sealed class FogVolumeProperty : RenderStackVolumeProperty
{
    [Token(Token = "0x4000EA7")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    private VolumeChoice<bool> _enabled;

    [Token(Token = "0x4000EA8")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(3.465736f)]
    [Tooltip("Distance in meters to 50% fog at base density, before height falloff.")]
    private VolumeFloat _visibility;

    [Token(Token = "0x4000EA9")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    private VolumeChoice<bool> _falloffEnabled;

    [Token(Token = "0x4000EAA")]
    [FieldOffset(Offset = "0x30")]
    [SerializeReference]
    [RenderStackVolumeParameter(1f)]
    private VolumeFloat _falloffHeight;

    [Token(Token = "0x4000EAB")]
    [FieldOffset(Offset = "0x38")]
    [SerializeReference]
    [Tooltip("Constant-density base height.")]
    private VolumeFloat _baseHeight;

    [Token(Token = "0x170005DA")]
    public VolumeChoice<bool> Enabled
    {
        [Token(Token = "0x6000E00")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000E00 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enabled;
        }
    }

    [Token(Token = "0x170005DB")]
    public VolumeFloat Visibility
    {
        [Token(Token = "0x6000E01")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E01 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._visibility;
        }
    }

    [Token(Token = "0x170005DC")]
    public VolumeChoice<bool> FalloffEnabled
    {
        [Token(Token = "0x6000E02")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E02 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._falloffEnabled;
        }
    }

    [Token(Token = "0x170005DD")]
    public VolumeFloat FalloffHeight
    {
        [Token(Token = "0x6000E03")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000E03 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._falloffHeight;
        }
    }

    [Token(Token = "0x170005DE")]
    public VolumeFloat BaseHeight
    {
        [Token(Token = "0x6000E04")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000E04 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._baseHeight;
        }
    }

    [Token(Token = "0x6000E05")]
    [Address(RVA = "0x4B36EE0", Offset = "0x4B358E0", VA = "0x184B36EE0", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E05 token=0x6000E05 RVA=0x4B36EE0");
    }

    [Token(Token = "0x6000E06")]
    [Address(RVA = "0x4B37090", Offset = "0x4B35A90", VA = "0x184B37090", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E06 token=0x6000E06 RVA=0x4B37090");
    }

    [Token(Token = "0x6000E07")]
    [Address(RVA = "0x4B37320", Offset = "0x4B35D20", VA = "0x184B37320")]
    private void Resolve(VolumePropertyState state, ref FogSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E07 token=0x6000E07 RVA=0x4B37320");
    }

    [Token(Token = "0x6000E08")]
    [Address(RVA = "0x4B373F0", Offset = "0x4B35DF0", VA = "0x184B373F0")]
    public FogVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E08 token=0x6000E08 RVA=0x4B373F0");
    }
}
