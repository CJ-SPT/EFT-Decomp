// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.RainfallDropsStructure;
using RenderStackStructure.WettingStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000226")]
[RenderStackVolumePropertyMenu("Environment/Rain")]
public sealed class RainfallVolumeProperty : RenderStackVolumeProperty
{
    [Token(Token = "0x4000F43")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    [Tooltip("Falling rain and immediate surface wetness. No accumulation or drying delay.")]
    private VolumeFloat _intensity;

    [Token(Token = "0x17000648")]
    public VolumeFloat Intensity
    {
        [Token(Token = "0x6000F12")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000F12 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
    }

    [Token(Token = "0x6000F13")]
    [Address(RVA = "0x4B441D0", Offset = "0x4B42BD0", VA = "0x184B441D0", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F13 token=0x6000F13 RVA=0x4B441D0");
    }

    [Token(Token = "0x6000F14")]
    [Address(RVA = "0x4B44270", Offset = "0x4B42C70", VA = "0x184B44270", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack renderStack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F14 token=0x6000F14 RVA=0x4B44270");
    }

    [Token(Token = "0x6000F15")]
    [Address(RVA = "0x4B44700", Offset = "0x4B43100", VA = "0x184B44700")]
    private void ResolveRain(VolumePropertyState state, ref RainfallSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F15 token=0x6000F15 RVA=0x4B44700");
    }

    [Token(Token = "0x6000F16")]
    [Address(RVA = "0x4B447A0", Offset = "0x4B431A0", VA = "0x184B447A0")]
    private void ResolveWetting(VolumePropertyState state, ref WettingSettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F16 token=0x6000F16 RVA=0x4B447A0");
    }

    [Token(Token = "0x6000F17")]
    [Address(RVA = "0x4B44860", Offset = "0x4B43260", VA = "0x184B44860")]
    public RainfallVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F17 token=0x6000F17 RVA=0x4B44860");
    }
}
