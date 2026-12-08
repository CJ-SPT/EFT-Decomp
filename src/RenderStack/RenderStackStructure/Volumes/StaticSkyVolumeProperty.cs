// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.StaticSkyStructure;
using UnityEngine;

namespace RenderStackStructure.Volumes;

[Serializable]
[Token(Token = "0x20001F8")]
[RenderStackVolumePropertyMenu("Environment/Static Sky")]
public sealed class StaticSkyVolumeProperty : RenderStackVolumeProperty
{
    [Token(Token = "0x4000EAC")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [Tooltip("Light from above. Set replaces the top sky component after indoor blending; Add adds to it.")]
    private VolumeColor _topAmbient;

    [Token(Token = "0x4000EAD")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [Tooltip("Light from below. Set replaces the sun-directed bounce component after indoor blending.")]
    private VolumeColor _bounceAmbient;

    [Token(Token = "0x4000EAE")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [Tooltip("Uniform light. Set replaces the uniform sky and indoor component.")]
    private VolumeColor _addAmbient;

    [Token(Token = "0x170005DF")]
    public VolumeColor TopAmbient
    {
        [Token(Token = "0x6000E09")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E09 token=0x6000E09 RVA=0x765DD0"); }
    }

    [Token(Token = "0x170005E0")]
    public VolumeColor BounceAmbient
    {
        [Token(Token = "0x6000E0A")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000E0A nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bounceAmbient;
        }
    }

    [Token(Token = "0x170005E1")]
    public VolumeColor AddAmbient
    {
        [Token(Token = "0x6000E0B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000E0B nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._addAmbient;
        }
    }

    [Token(Token = "0x6000E0C")]
    [Address(RVA = "0x4B376D0", Offset = "0x4B360D0", VA = "0x184B376D0", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E0C token=0x6000E0C RVA=0x4B376D0");
    }

    [Token(Token = "0x6000E0D")]
    [Address(RVA = "0x4B37800", Offset = "0x4B36200", VA = "0x184B37800", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E0D token=0x6000E0D RVA=0x4B37800");
    }

    [Token(Token = "0x6000E0E")]
    [Address(RVA = "0x4B37B00", Offset = "0x4B36500", VA = "0x184B37B00")]
    private void Resolve(VolumePropertyState state, ref StaticSkyOverrides value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E0E token=0x6000E0E RVA=0x4B37B00");
    }

    [Token(Token = "0x6000E0F")]
    [Address(RVA = "0x4B37BE0", Offset = "0x4B365E0", VA = "0x184B37BE0")]
    public StaticSkyVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000E0F token=0x6000E0F RVA=0x4B37BE0");
    }
}
