// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000236")]
[RenderStackVolumePropertyMenu("Environment/Sun Color")]
public sealed class SunColorVolumeProperty : RenderStackVolumeProperty
{
    [Token(Token = "0x4000F91")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [Tooltip("Final color of the main directional light, including the moon at night.")]
    private VolumeColor _color;

    [Token(Token = "0x17000668")]
    public VolumeColor Color
    {
        [Token(Token = "0x6000FAA")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000FAA nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._color;
        }
    }

    [Token(Token = "0x6000FAB")]
    [Address(RVA = "0x4B4BA60", Offset = "0x4B4A460", VA = "0x184B4BA60", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FAB token=0x6000FAB RVA=0x4B4BA60");
    }

    [Token(Token = "0x6000FAC")]
    [Address(RVA = "0x4B4BB00", Offset = "0x4B4A500", VA = "0x184B4BB00", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FAC token=0x6000FAC RVA=0x4B4BB00");
    }

    [Token(Token = "0x6000FAD")]
    [Address(RVA = "0x4B4BC70", Offset = "0x4B4A670", VA = "0x184B4BC70")]
    private void Resolve(VolumePropertyState state, ref Color value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FAD token=0x6000FAD RVA=0x4B4BC70");
    }

    [Token(Token = "0x6000FAE")]
    [Address(RVA = "0x4B4BCF0", Offset = "0x4B4A6F0", VA = "0x184B4BCF0")]
    public SunColorVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FAE token=0x6000FAE RVA=0x4B4BCF0");
    }
}
