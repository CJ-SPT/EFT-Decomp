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
[Token(Token = "0x20001F6")]
[RenderStackVolumePropertyMenu("Environment/PBR Sky")]
public sealed class PbrSkyVolumeProperty : RenderStackVolumeProperty
{
    [Token(Token = "0x4000E9A")]
    [FieldOffset(Offset = "0x18")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    [Tooltip("Sky scattering brightness multiplier.")]
    private VolumeFloat _scatteringBrightness;

    [Token(Token = "0x4000E9B")]
    [FieldOffset(Offset = "0x20")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _dayLightIntensity;

    [Token(Token = "0x4000E9C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f)]
    private VolumeFloat _nightLightIntensity;

    [Token(Token = "0x4000E9D")]
    [FieldOffset(Offset = "0x30")]
    [Header("Ambient")]
    [SerializeReference]
    [RenderStackVolumeParameter(0f, 1f)]
    [Tooltip("Replaces the source sky ambient with Indoor Color, before static ambient overrides.")]
    private VolumeFloat _indoorBlend;

    [Token(Token = "0x4000E9E")]
    [FieldOffset(Offset = "0x38")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [Tooltip("Uniform indoor ambient.")]
    private VolumeColor _indoorColor;

    [Token(Token = "0x4000E9F")]
    [FieldOffset(Offset = "0x40")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [InspectorName("Sky Light From Above")]
    [Tooltip("Set replaces the atmospheric top component; Add adds to it.")]
    private VolumeColor _topAmbient;

    [Token(Token = "0x4000EA0")]
    [FieldOffset(Offset = "0x48")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [Tooltip("Light from world +Z. Set replaces the sun-facing sky component.")]
    private VolumeColor _forwardAmbient;

    [Token(Token = "0x4000EA1")]
    [FieldOffset(Offset = "0x50")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [Tooltip("Light from world -Z. Set replaces the opposite sky component.")]
    private VolumeColor _backwardAmbient;

    [Token(Token = "0x4000EA2")]
    [FieldOffset(Offset = "0x58")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [Tooltip("Light from both world X directions. Set replaces both side sky components.")]
    private VolumeColor _sideAmbient;

    [Token(Token = "0x4000EA3")]
    [FieldOffset(Offset = "0x60")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [Tooltip("Light from below. Set replaces the sky bounce component.")]
    private VolumeColor _bounceAmbient;

    [Token(Token = "0x4000EA4")]
    [FieldOffset(Offset = "0x68")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [Tooltip("Uniform light. Set replaces the uniform sky and indoor component.")]
    private VolumeColor _addAmbient;

    [Token(Token = "0x4000EA5")]
    [FieldOffset(Offset = "0x70")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [InspectorName("Additional Light From Above")]
    [Tooltip("Set replaces the additional top sky component.")]
    private VolumeColor _addTopAmbient;

    [Token(Token = "0x4000EA6")]
    [FieldOffset(Offset = "0x78")]
    [SerializeReference]
    [RenderStackVolumeParameter(Hdr = true, ShowAlpha = false)]
    [InspectorName("Source Light Color")]
    [Tooltip("PBR source color before weather desaturation. Use Sun Color for the final light color.")]
    private VolumeColor _lightColor;

    [Token(Token = "0x170005CD")]
    public VolumeFloat ScatteringBrightness
    {
        [Token(Token = "0x6000DEF")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000DEF nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scatteringBrightness;
        }
    }

    [Token(Token = "0x170005CE")]
    public VolumeFloat DayLightIntensity
    {
        [Token(Token = "0x6000DF0")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000DF0 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dayLightIntensity;
        }
    }

    [Token(Token = "0x170005CF")]
    public VolumeFloat NightLightIntensity
    {
        [Token(Token = "0x6000DF1")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000DF1 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._nightLightIntensity;
        }
    }

    [Token(Token = "0x170005D0")]
    public VolumeFloat IndoorBlend
    {
        [Token(Token = "0x6000DF2")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000DF2 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._indoorBlend;
        }
    }

    [Token(Token = "0x170005D1")]
    public VolumeColor IndoorColor
    {
        [Token(Token = "0x6000DF3")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000DF3 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._indoorColor;
        }
    }

    [Token(Token = "0x170005D2")]
    public VolumeColor TopAmbient
    {
        [Token(Token = "0x6000DF4")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DF4 token=0x6000DF4 RVA=0x7397A0"); }
    }

    [Token(Token = "0x170005D3")]
    public VolumeColor ForwardAmbient
    {
        [Token(Token = "0x6000DF5")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000DF5 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._forwardAmbient;
        }
    }

    [Token(Token = "0x170005D4")]
    public VolumeColor BackwardAmbient
    {
        [Token(Token = "0x6000DF6")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x06000DF6 nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._backwardAmbient;
        }
    }

    [Token(Token = "0x170005D5")]
    public VolumeColor SideAmbient
    {
        [Token(Token = "0x6000DF7")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06000DF7 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sideAmbient;
        }
    }

    [Token(Token = "0x170005D6")]
    public VolumeColor BounceAmbient
    {
        [Token(Token = "0x6000DF8")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06000DF8 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bounceAmbient;
        }
    }

    [Token(Token = "0x170005D7")]
    public VolumeColor AddAmbient
    {
        [Token(Token = "0x6000DF9")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06000DF9 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._addAmbient;
        }
    }

    [Token(Token = "0x170005D8")]
    public VolumeColor AddTopAmbient
    {
        [Token(Token = "0x6000DFA")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06000DFA nativeRVA=0x6F3AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._addTopAmbient;
        }
    }

    [Token(Token = "0x170005D9")]
    public VolumeColor LightColor
    {
        [Token(Token = "0x6000DFB")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x06000DFB nativeRVA=0x722900.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lightColor;
        }
    }

    [Token(Token = "0x6000DFC")]
    [Address(RVA = "0x4B35D10", Offset = "0x4B34710", VA = "0x184B35D10", Slot = "7")]
    protected override VolumeParameter[] GetParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DFC token=0x6000DFC RVA=0x4B35D10");
    }

    [Token(Token = "0x6000DFD")]
    [Address(RVA = "0x4B360D0", Offset = "0x4B34AD0", VA = "0x184B360D0", Slot = "6")]
    internal override VolumePropertyState Bind(RenderStack stack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DFD token=0x6000DFD RVA=0x4B360D0");
    }

    [Token(Token = "0x6000DFE")]
    [Address(RVA = "0x4B363D0", Offset = "0x4B34DD0", VA = "0x184B363D0")]
    private void Resolve(VolumePropertyState state, ref PbrSkySettings value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DFE token=0x6000DFE RVA=0x4B363D0");
    }

    [Token(Token = "0x6000DFF")]
    [Address(RVA = "0x4B36730", Offset = "0x4B35130", VA = "0x184B36730")]
    public PbrSkyVolumeProperty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DFF token=0x6000DFF RVA=0x4B36730");
    }
}
