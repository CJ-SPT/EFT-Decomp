// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;

namespace RenderStackStructure.StaticSkyStructure;

[Token(Token = "0x2000158")]
[CreateAssetMenu(menuName = "RenderStack/Features/StaticSky")]
public class StaticSkyProfile : FeatureProfile<StaticSky>
{
    [Token(Token = "0x4000A8C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4000A8D")]
    [FieldOffset(Offset = "0x28")]
    [Space]
    [SerializeField]
    private Cycle _cycle;

    [Token(Token = "0x4000A8E")]
    [FieldOffset(Offset = "0x38")]
    [Space]
    [SerializeField]
    private AnimationCurve _bounceHarmonicIntensity;

    [Token(Token = "0x4000A8F")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AnimationCurve _ambientBrightness;

    [Token(Token = "0x4000A90")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private AnimationCurve _ambientSaturation;

    [Token(Token = "0x4000A91")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private AnimationCurve _ambientContrast;

    [Token(Token = "0x4000A92")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Color _cloudnessLightColor;

    [Token(Token = "0x4000A93")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Gradient _lightColorGradient;

    [Token(Token = "0x4000A94")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Gradient _addTopAmbient;

    [Token(Token = "0x4000A95")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Gradient _addAmbient;

    [Token(Token = "0x4000A96")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private float _harmonicsDaylight;

    [Token(Token = "0x4000A97")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private Mesh _skyDomeMesh;

    [Token(Token = "0x4000A98")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Material _skyDomeMaterial;

    [Token(Token = "0x4000A99")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private float _skyDomeSize;

    [Token(Token = "0x4000A9A")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    [Range(-90f, 90f)]
    public float _latitude;

    [Token(Token = "0x4000A9B")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    [Range(-180f, 180f)]
    public float _longitude;

    [Token(Token = "0x4000A9C")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    [Range(-14f, 14f)]
    public float _utc;

    [Token(Token = "0x170003DC")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600094D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600094D nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x170003DD")]
    public Cycle Cycle
    {
        [Token(Token = "0x600094E")]
        [Address(RVA = "0xCE8870", Offset = "0xCE7270", VA = "0x180CE8870")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600094E token=0x600094E RVA=0xCE8870"); }
    }

    [Token(Token = "0x170003DE")]
    public AnimationCurve BounceHarmonicIntensity
    {
        [Token(Token = "0x600094F")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600094F nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bounceHarmonicIntensity;
        }
    }

    [Token(Token = "0x170003DF")]
    public AnimationCurve AmbientBrightness
    {
        [Token(Token = "0x6000950")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000950 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._ambientBrightness;
        }
    }

    [Token(Token = "0x170003E0")]
    public AnimationCurve AmbientSaturation
    {
        [Token(Token = "0x6000951")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000951 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._ambientSaturation;
        }
    }

    [Token(Token = "0x170003E1")]
    public AnimationCurve AmbientContrast
    {
        [Token(Token = "0x6000952")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x06000952 nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._ambientContrast;
        }
    }

    [Token(Token = "0x170003E2")]
    public Color CloudnessLightColor
    {
        [Token(Token = "0x6000953")]
        [Address(RVA = "0x1AAC9C0", Offset = "0x1AAB3C0", VA = "0x181AAC9C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000953 token=0x6000953 RVA=0x1AAC9C0"); }
    }

    [Token(Token = "0x170003E3")]
    public Gradient LightColorGradient
    {
        [Token(Token = "0x6000954")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06000954 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lightColorGradient;
        }
    }

    [Token(Token = "0x170003E4")]
    public Gradient AddTopAmbient
    {
        [Token(Token = "0x6000955")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06000955 nativeRVA=0x6F3AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._addTopAmbient;
        }
    }

    [Token(Token = "0x170003E5")]
    public Gradient AddAmbient
    {
        [Token(Token = "0x6000956")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x06000956 nativeRVA=0x722900.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._addAmbient;
        }
    }

    [Token(Token = "0x170003E6")]
    public float HarmonicsDaylight
    {
        [Token(Token = "0x6000957")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00")]
        get
        {
            // Reimplemented token=0x06000957 nativeRVA=0xBE6B00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._harmonicsDaylight;
        }
    }

    [Token(Token = "0x170003E7")]
    public Mesh SkyDomeMesh
    {
        [Token(Token = "0x6000958")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x06000958 nativeRVA=0x7229D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._skyDomeMesh;
        }
    }

    [Token(Token = "0x170003E8")]
    public Material SkyDomeMaterial
    {
        [Token(Token = "0x6000959")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x06000959 nativeRVA=0x702D30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._skyDomeMaterial;
        }
    }

    [Token(Token = "0x170003E9")]
    public float SkyDomeSize
    {
        [Token(Token = "0x600095A")]
        [Address(RVA = "0x14A1320", Offset = "0x149FD20", VA = "0x1814A1320")]
        get
        {
            // Reimplemented token=0x0600095A nativeRVA=0x14A1320.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._skyDomeSize;
        }
    }

    [Token(Token = "0x170003EA")]
    public float Latitude
    {
        [Token(Token = "0x600095B")]
        [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0")]
        get
        {
            // Reimplemented token=0x0600095B nativeRVA=0x8813E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._latitude;
        }
    }

    [Token(Token = "0x170003EB")]
    public float Longitude
    {
        [Token(Token = "0x600095C")]
        [Address(RVA = "0x87D2B0", Offset = "0x87BCB0", VA = "0x18087D2B0")]
        get
        {
            // Reimplemented token=0x0600095C nativeRVA=0x87D2B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._longitude;
        }
    }

    [Token(Token = "0x170003EC")]
    public float Utc
    {
        [Token(Token = "0x600095D")]
        [Address(RVA = "0x87D260", Offset = "0x87BC60", VA = "0x18087D260")]
        get
        {
            // Reimplemented token=0x0600095D nativeRVA=0x87D260.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._utc;
        }
    }

    [Token(Token = "0x600095E")]
    [Address(RVA = "0x4AEF0B0", Offset = "0x4AEDAB0", VA = "0x184AEF0B0", Slot = "5")]
    protected override StaticSky CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600095E token=0x600095E RVA=0x4AEF0B0");
    }

    [Token(Token = "0x600095F")]
    [Address(RVA = "0x4AEF110", Offset = "0x4AEDB10", VA = "0x184AEF110")]
    public StaticSkyProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600095F token=0x600095F RVA=0x4AEF110");
    }
}
