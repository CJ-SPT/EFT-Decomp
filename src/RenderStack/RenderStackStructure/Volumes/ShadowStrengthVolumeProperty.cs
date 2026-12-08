// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x2000235")]
[RenderStackVolumePropertyMenu("Environment/Shadow Strength")]
public sealed class ShadowStrengthVolumeProperty : RenderStackVolumeProperty
{
    [Token(Token = "0x4000F90")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    [Tooltip("Main light shadow strength. Does not change shadow quality or distance.")]
    private VolumeFloat _strength;

    [Token(Token = "0x17000667")]
    public VolumeFloat Strength
    {
        [Token(Token = "0x6000FA5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000FA5 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._strength;
        }
    }

    [Token(Token = "0x6000FA6")]
    [Address(RVA = "0x4B4B7A0", Offset = "0x4B4A1A0", VA = "0x184B4B7A0", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA6 token=0x6000FA6 RVA=0x4B4B7A0");
    }

    [Token(Token = "0x6000FA7")]
    [Address(RVA = "0x4B4B840", Offset = "0x4B4A240", VA = "0x184B4B840", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA7 token=0x6000FA7 RVA=0x4B4B840");
    }

    [Token(Token = "0x6000FA8")]
    [Address(RVA = "0x4B4B930", Offset = "0x4B4A330", VA = "0x184B4B930")]
    private void Resolve(VolumePropertyState state, ref float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA8 token=0x6000FA8 RVA=0x4B4B930");
    }

    [Token(Token = "0x6000FA9")]
    [Address(RVA = "0x4B4B9A0", Offset = "0x4B4A3A0", VA = "0x184B4B9A0")]
    public ShadowStrengthVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FA9 token=0x6000FA9 RVA=0x4B4B9A0");
    }
}
