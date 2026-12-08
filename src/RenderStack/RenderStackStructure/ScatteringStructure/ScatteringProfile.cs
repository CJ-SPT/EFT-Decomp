// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ScatteringStructure;

[Token(Token = "0x2000171")]
[CreateAssetMenu(menuName = "RenderStack/Features/Scattering")]
public class ScatteringProfile : FeatureProfile<Scattering>
{
    [Token(Token = "0x4000B4F")]
    internal const float GlobalDensityMin = 0f;

    [Token(Token = "0x4000B50")]
    internal const float GlobalDensityMax = 0.2f;

    [Token(Token = "0x4000B51")]
    internal const float HeightFalloffMin = 0f;

    [Token(Token = "0x4000B52")]
    internal const float HeightFalloffMax = 1f;

    [Token(Token = "0x4000B53")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4000B54")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private bool _lighten;

    [Token(Token = "0x4000B55")]
    [FieldOffset(Offset = "0x29")]
    [SerializeField]
    private bool _indoorFog;

    [Token(Token = "0x4000B56")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _scatteringShader;

    [Token(Token = "0x4000B57")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Texture2D _ditheringTexture;

    [Token(Token = "0x4000B58")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Range(0f, 0.2f)]
    private float _globalDensity;

    [Token(Token = "0x4000B59")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _heightFalloff;

    [Token(Token = "0x4000B5A")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [Range(0.95f, 1f)]
    private float _sunriseGlow;

    [Token(Token = "0x4000B5B")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _zeroLevel;

    [Token(Token = "0x17000425")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60009FE")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060009FE nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x17000426")]
    public bool Lighten
    {
        [Token(Token = "0x60009FF")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        get
        {
            // Reimplemented token=0x060009FF nativeRVA=0x90B210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lighten;
        }
    }

    [Token(Token = "0x17000427")]
    public bool IndoorFog
    {
        [Token(Token = "0x6000A00")]
        [Address(RVA = "0xD45950", Offset = "0xD44350", VA = "0x180D45950")]
        get
        {
            // Reimplemented token=0x06000A00 nativeRVA=0xD45950.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._indoorFog;
        }
    }

    [Token(Token = "0x17000428")]
    public Shader ScatteringShader
    {
        [Token(Token = "0x6000A01")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000A01 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scatteringShader;
        }
    }

    [Token(Token = "0x17000429")]
    public Texture2D DitheringTexture
    {
        [Token(Token = "0x6000A02")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000A02 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._ditheringTexture;
        }
    }

    [Token(Token = "0x1700042A")]
    public float GlobalDensity
    {
        [Token(Token = "0x6000A03")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06000A03 nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._globalDensity;
        }
    }

    [Token(Token = "0x1700042B")]
    public float HeightFalloff
    {
        [Token(Token = "0x6000A04")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get
        {
            // Reimplemented token=0x06000A04 nativeRVA=0xE16DA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._heightFalloff;
        }
    }

    [Token(Token = "0x1700042C")]
    public float SunriseGlow
    {
        [Token(Token = "0x6000A05")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x06000A05 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sunriseGlow;
        }
    }

    [Token(Token = "0x1700042D")]
    public float ZeroLevel
    {
        [Token(Token = "0x6000A06")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06000A06 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._zeroLevel;
        }
    }

    [Token(Token = "0x6000A07")]
    [Address(RVA = "0x4AFB070", Offset = "0x4AF9A70", VA = "0x184AFB070", Slot = "5")]
    protected override Scattering CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A07 token=0x6000A07 RVA=0x4AFB070");
    }

    [Token(Token = "0x6000A08")]
    [Address(RVA = "0x4AFB0D0", Offset = "0x4AF9AD0", VA = "0x184AFB0D0")]
    public ScatteringProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A08 token=0x6000A08 RVA=0x4AFB0D0");
    }
}
