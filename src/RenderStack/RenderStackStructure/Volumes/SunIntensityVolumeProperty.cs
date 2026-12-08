// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000237")]
[RenderStackVolumePropertyMenu("Environment/Sun Intensity")]
public sealed class SunIntensityVolumeProperty : RenderStackVolumeProperty
{
    [Token(Token = "0x4000F92")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    [Tooltip("Final intensity of the main directional light, including the moon at night.")]
    private VolumeFloat _intensity;

    [Token(Token = "0x17000669")]
    public VolumeFloat Intensity
    {
        [Token(Token = "0x6000FAF")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000FAF nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x6000FB0")]
    [Address(RVA = "0x4B4BDC0", Offset = "0x4B4A7C0", VA = "0x184B4BDC0", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB0 token=0x6000FB0 RVA=0x4B4BDC0");
    }

    [Token(Token = "0x6000FB1")]
    [Address(RVA = "0x4B4BE60", Offset = "0x4B4A860", VA = "0x184B4BE60", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB1 token=0x6000FB1 RVA=0x4B4BE60");
    }

    [Token(Token = "0x6000FB2")]
    [Address(RVA = "0x4B4BF50", Offset = "0x4B4A950", VA = "0x184B4BF50")]
    private void Resolve(VolumePropertyState state, ref float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB2 token=0x6000FB2 RVA=0x4B4BF50");
    }

    [Token(Token = "0x6000FB3")]
    [Address(RVA = "0x4B4BFC0", Offset = "0x4B4A9C0", VA = "0x184B4BFC0")]
    public SunIntensityVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FB3 token=0x6000FB3 RVA=0x4B4BFC0");
    }
}
