// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000223")]
[RenderStackVolumePropertyMenu("Environment/Cloudiness")]
public sealed class CloudinessVolumeProperty : RenderStackVolumeProperty
{
    [Token(Token = "0x4000F40")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    [Tooltip("Sky coverage: 0 is clear, 1 is overcast. Drives clouds, atmosphere and weather effects.")]
    private VolumeFloat _cloudiness;

    [Token(Token = "0x17000646")]
    public VolumeFloat Cloudiness
    {
        [Token(Token = "0x6000F07")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000F07 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cloudiness;
        }
    }

    [Token(Token = "0x6000F08")]
    [Address(RVA = "0x4B438E0", Offset = "0x4B422E0", VA = "0x184B438E0", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F08 token=0x6000F08 RVA=0x4B438E0");
    }

    [Token(Token = "0x6000F09")]
    [Address(RVA = "0x4B43980", Offset = "0x4B42380", VA = "0x184B43980", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F09 token=0x6000F09 RVA=0x4B43980");
    }

    [Token(Token = "0x6000F0A")]
    [Address(RVA = "0x4B43A60", Offset = "0x4B42460", VA = "0x184B43A60")]
    private void Resolve(VolumePropertyState state, ref SkySettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F0A token=0x6000F0A RVA=0x4B43A60");
    }

    [Token(Token = "0x6000F0B")]
    [Address(RVA = "0x4B43AD0", Offset = "0x4B424D0", VA = "0x184B43AD0")]
    public CloudinessVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F0B token=0x6000F0B RVA=0x4B43AD0");
    }
}
