// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.BloodOnScreenStructure;

[Token(Token = "0x20000CC")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Blood On Screen")]
public class BloodOnScreenProfile : ImageEffectProfile<BloodOnScreen>
{
    [Token(Token = "0x4000651")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _bloodColorValue;

    [Token(Token = "0x4000652")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _refraction;

    [Token(Token = "0x4000653")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private int _downsamplingCount;

    [Token(Token = "0x4000654")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _maxBloodTime;

    [Token(Token = "0x4000655")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private int _initialBloodDrops;

    [Token(Token = "0x4000656")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private Color _bloodColor;

    [Token(Token = "0x4000657")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Shader _blurShader;

    [Token(Token = "0x4000658")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Shader _vignetteShader;

    [Token(Token = "0x4000659")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private Shader _bloodShader;

    [Token(Token = "0x400065A")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Material _blitMaterial;

    [Token(Token = "0x400065B")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Material _fadeoutMat;

    [Token(Token = "0x400065C")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Material _bloodDropMaterial;

    [Token(Token = "0x400065D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private int _renderTextureDimension;

    [Token(Token = "0x400065E")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private Vector2 _startScaleDimension;

    [Token(Token = "0x400065F")]
    [FieldOffset(Offset = "0x8C")]
    [SerializeField]
    private Vector2 _endScaleDimension;

    [Token(Token = "0x4000660")]
    [FieldOffset(Offset = "0x94")]
    [SerializeField]
    private Vector2 _dropCountRange;

    [Token(Token = "0x4000661")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    private Vector2 _maxRayLength;

    [Token(Token = "0x4000662")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    private Vector2 _startXdistribution;

    [Token(Token = "0x4000663")]
    [FieldOffset(Offset = "0xAC")]
    [SerializeField]
    private Vector2 _startYdistribution;

    [Token(Token = "0x4000664")]
    [FieldOffset(Offset = "0xB4")]
    [SerializeField]
    private Vector2 _endXdistribution;

    [Token(Token = "0x4000665")]
    [FieldOffset(Offset = "0xBC")]
    [SerializeField]
    private Vector2 _endYdistribution;

    [Token(Token = "0x4000666")]
    [FieldOffset(Offset = "0xC4")]
    [SerializeField]
    private Vector2 _dropLifetimeDistribution;

    [Token(Token = "0x4000667")]
    [FieldOffset(Offset = "0xCC")]
    [SerializeField]
    private float _offGlassScaleMultiplier;

    [Token(Token = "0x4000668")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private float _offGlassLifetimeMultiplier;

    [Token(Token = "0x4000669")]
    [FieldOffset(Offset = "0xD4")]
    [SerializeField]
    private int _mode;

    [Token(Token = "0x400066A")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private float _inputMinL;

    [Token(Token = "0x400066B")]
    [FieldOffset(Offset = "0xDC")]
    [SerializeField]
    private float _inputMaxL;

    [Token(Token = "0x400066C")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private float _inputGammaL;

    [Token(Token = "0x400066D")]
    [FieldOffset(Offset = "0xE4")]
    [SerializeField]
    private float _inputMinR;

    [Token(Token = "0x400066E")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private float _inputMaxR;

    [Token(Token = "0x400066F")]
    [FieldOffset(Offset = "0xEC")]
    [SerializeField]
    private float _inputGammaR;

    [Token(Token = "0x4000670")]
    [FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private float _inputMinG;

    [Token(Token = "0x4000671")]
    [FieldOffset(Offset = "0xF4")]
    [SerializeField]
    private float _inputMaxG;

    [Token(Token = "0x4000672")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private float _inputGammaG;

    [Token(Token = "0x4000673")]
    [FieldOffset(Offset = "0xFC")]
    [SerializeField]
    private float _inputMinB;

    [Token(Token = "0x4000674")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private float _inputMaxB;

    [Token(Token = "0x4000675")]
    [FieldOffset(Offset = "0x104")]
    [SerializeField]
    private float _inputGammaB;

    [Token(Token = "0x4000676")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private float _outputMinL;

    [Token(Token = "0x4000677")]
    [FieldOffset(Offset = "0x10C")]
    [SerializeField]
    private float _outputMaxL;

    [Token(Token = "0x4000678")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private float _outputMinR;

    [Token(Token = "0x4000679")]
    [FieldOffset(Offset = "0x114")]
    [SerializeField]
    private float _outputMaxR;

    [Token(Token = "0x400067A")]
    [FieldOffset(Offset = "0x118")]
    [SerializeField]
    private float _outputMinG;

    [Token(Token = "0x400067B")]
    [FieldOffset(Offset = "0x11C")]
    [SerializeField]
    private float _outputMaxG;

    [Token(Token = "0x400067C")]
    [FieldOffset(Offset = "0x120")]
    [SerializeField]
    private float _outputMinB;

    [Token(Token = "0x400067D")]
    [FieldOffset(Offset = "0x124")]
    [SerializeField]
    private float _outputMaxB;

    [Token(Token = "0x400067E")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private Vector2 _center;

    [Token(Token = "0x400067F")]
    [FieldOffset(Offset = "0x130")]
    [SerializeField]
    [Range(-100f, 100f)]
    private float _sharpness;

    [Token(Token = "0x4000680")]
    [FieldOffset(Offset = "0x134")]
    [SerializeField]
    [Range(0f, 100f)]
    private float _darkness;

    [Token(Token = "0x17000255")]
    public float BloodColorValue
    {
        [Token(Token = "0x600057E")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x0600057E nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bloodColorValue;
        }
    }

    [Token(Token = "0x17000256")]
    public float Refraction
    {
        [Token(Token = "0x600057F")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x0600057F nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._refraction;
        }
    }

    [Token(Token = "0x17000257")]
    public int DownsamplingCount
    {
        [Token(Token = "0x6000580")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x06000580 nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._downsamplingCount;
        }
    }

    [Token(Token = "0x17000258")]
    public float MaxBloodTime
    {
        [Token(Token = "0x6000581")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06000581 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxBloodTime;
        }
    }

    [Token(Token = "0x17000259")]
    public int InitialBloodDrops
    {
        [Token(Token = "0x6000582")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x06000582 nativeRVA=0x871A70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._initialBloodDrops;
        }
    }

    [Token(Token = "0x1700025A")]
    public Color BloodColor
    {
        [Token(Token = "0x6000583")]
        [Address(RVA = "0x3E9A000", Offset = "0x3E98A00", VA = "0x183E9A000")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000583 token=0x6000583 RVA=0x3E9A000"); }
    }

    [Token(Token = "0x1700025B")]
    public Shader BlurShader
    {
        [Token(Token = "0x6000584")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x06000584 nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurShader;
        }
    }

    [Token(Token = "0x1700025C")]
    public Shader VignetteShader
    {
        [Token(Token = "0x6000585")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06000585 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._vignetteShader;
        }
    }

    [Token(Token = "0x1700025D")]
    public Shader BloodShader
    {
        [Token(Token = "0x6000586")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06000586 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bloodShader;
        }
    }

    [Token(Token = "0x1700025E")]
    public Material BlitMaterial
    {
        [Token(Token = "0x6000587")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06000587 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blitMaterial;
        }
    }

    [Token(Token = "0x1700025F")]
    public Material FadeoutMat
    {
        [Token(Token = "0x6000588")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06000588 nativeRVA=0x6F3AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._fadeoutMat;
        }
    }

    [Token(Token = "0x17000260")]
    public Material BloodDropMaterial
    {
        [Token(Token = "0x6000589")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x06000589 nativeRVA=0x722900.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bloodDropMaterial;
        }
    }

    [Token(Token = "0x17000261")]
    public int RenderTextureDimension
    {
        [Token(Token = "0x600058A")]
        [Address(RVA = "0xBAC3F0", Offset = "0xBAADF0", VA = "0x180BAC3F0")]
        get
        {
            // Reimplemented token=0x0600058A nativeRVA=0xBAC3F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._renderTextureDimension;
        }
    }

    [Token(Token = "0x17000262")]
    public Vector2 StartScaleDimension
    {
        [Token(Token = "0x600058B")]
        [Address(RVA = "0x1180860", Offset = "0x117F260", VA = "0x181180860")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600058B token=0x600058B RVA=0x1180860"); }
    }

    [Token(Token = "0x17000263")]
    public Vector2 EndScaleDimension
    {
        [Token(Token = "0x600058C")]
        [Address(RVA = "0xF03DE0", Offset = "0xF027E0", VA = "0x180F03DE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600058C token=0x600058C RVA=0xF03DE0"); }
    }

    [Token(Token = "0x17000264")]
    public Vector2 DropCountRange
    {
        [Token(Token = "0x600058D")]
        [Address(RVA = "0x4AAE250", Offset = "0x4AACC50", VA = "0x184AAE250")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600058D token=0x600058D RVA=0x4AAE250"); }
    }

    [Token(Token = "0x17000265")]
    public Vector2 MaxRayLength
    {
        [Token(Token = "0x600058E")]
        [Address(RVA = "0x4A0CF10", Offset = "0x4A0B910", VA = "0x184A0CF10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600058E token=0x600058E RVA=0x4A0CF10"); }
    }

    [Token(Token = "0x17000266")]
    public Vector2 StartXdistribution
    {
        [Token(Token = "0x600058F")]
        [Address(RVA = "0x4AAE270", Offset = "0x4AACC70", VA = "0x184AAE270")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600058F token=0x600058F RVA=0x4AAE270"); }
    }

    [Token(Token = "0x17000267")]
    public Vector2 StartYdistribution
    {
        [Token(Token = "0x6000590")]
        [Address(RVA = "0x4AAE290", Offset = "0x4AACC90", VA = "0x184AAE290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000590 token=0x6000590 RVA=0x4AAE290"); }
    }

    [Token(Token = "0x17000268")]
    public Vector2 EndXdistribution
    {
        [Token(Token = "0x6000591")]
        [Address(RVA = "0x4AAE2B0", Offset = "0x4AACCB0", VA = "0x184AAE2B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000591 token=0x6000591 RVA=0x4AAE2B0"); }
    }

    [Token(Token = "0x17000269")]
    public Vector2 EndYdistribution
    {
        [Token(Token = "0x6000592")]
        [Address(RVA = "0x4AAE2D0", Offset = "0x4AACCD0", VA = "0x184AAE2D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000592 token=0x6000592 RVA=0x4AAE2D0"); }
    }

    [Token(Token = "0x1700026A")]
    public Vector2 DropLifetimeDistribution
    {
        [Token(Token = "0x6000593")]
        [Address(RVA = "0x4AAE2F0", Offset = "0x4AACCF0", VA = "0x184AAE2F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000593 token=0x6000593 RVA=0x4AAE2F0"); }
    }

    [Token(Token = "0x1700026B")]
    public float OffGlassScaleMultiplier
    {
        [Token(Token = "0x6000594")]
        [Address(RVA = "0xFCDAD0", Offset = "0xFCC4D0", VA = "0x180FCDAD0")]
        get
        {
            // Reimplemented token=0x06000594 nativeRVA=0xFCDAD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._offGlassScaleMultiplier;
        }
    }

    [Token(Token = "0x1700026C")]
    public float OffGlassLifetimeMultiplier
    {
        [Token(Token = "0x6000595")]
        [Address(RVA = "0x1526BE0", Offset = "0x15255E0", VA = "0x181526BE0")]
        get
        {
            // Reimplemented token=0x06000595 nativeRVA=0x1526BE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._offGlassLifetimeMultiplier;
        }
    }

    [Token(Token = "0x1700026D")]
    public int Mode
    {
        [Token(Token = "0x6000596")]
        [Address(RVA = "0x729A50", Offset = "0x728450", VA = "0x180729A50")]
        get
        {
            // Reimplemented token=0x06000596 nativeRVA=0x729A50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._mode;
        }
    }

    [Token(Token = "0x1700026E")]
    public float InputMinL
    {
        [Token(Token = "0x6000597")]
        [Address(RVA = "0x12BED50", Offset = "0x12BD750", VA = "0x1812BED50")]
        get
        {
            // Reimplemented token=0x06000597 nativeRVA=0x12BED50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMinL;
        }
    }

    [Token(Token = "0x1700026F")]
    public float InputMaxL
    {
        [Token(Token = "0x6000598")]
        [Address(RVA = "0x1A9A4F0", Offset = "0x1A98EF0", VA = "0x181A9A4F0")]
        get
        {
            // Reimplemented token=0x06000598 nativeRVA=0x1A9A4F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMaxL;
        }
    }

    [Token(Token = "0x17000270")]
    public float InputGammaL
    {
        [Token(Token = "0x6000599")]
        [Address(RVA = "0xFCDAE0", Offset = "0xFCC4E0", VA = "0x180FCDAE0")]
        get
        {
            // Reimplemented token=0x06000599 nativeRVA=0xFCDAE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputGammaL;
        }
    }

    [Token(Token = "0x17000271")]
    public float InputMinR
    {
        [Token(Token = "0x600059A")]
        [Address(RVA = "0xFCDAF0", Offset = "0xFCC4F0", VA = "0x180FCDAF0")]
        get
        {
            // Reimplemented token=0x0600059A nativeRVA=0xFCDAF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMinR;
        }
    }

    [Token(Token = "0x17000272")]
    public float InputMaxR
    {
        [Token(Token = "0x600059B")]
        [Address(RVA = "0xFCDB40", Offset = "0xFCC540", VA = "0x180FCDB40")]
        get
        {
            // Reimplemented token=0x0600059B nativeRVA=0xFCDB40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMaxR;
        }
    }

    [Token(Token = "0x17000273")]
    public float InputGammaR
    {
        [Token(Token = "0x600059C")]
        [Address(RVA = "0x861620", Offset = "0x860020", VA = "0x180861620")]
        get
        {
            // Reimplemented token=0x0600059C nativeRVA=0x861620.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputGammaR;
        }
    }

    [Token(Token = "0x17000274")]
    public float InputMinG
    {
        [Token(Token = "0x600059D")]
        [Address(RVA = "0xFCDB50", Offset = "0xFCC550", VA = "0x180FCDB50")]
        get
        {
            // Reimplemented token=0x0600059D nativeRVA=0xFCDB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMinG;
        }
    }

    [Token(Token = "0x17000275")]
    public float InputMaxG
    {
        [Token(Token = "0x600059E")]
        [Address(RVA = "0x1D42270", Offset = "0x1D40C70", VA = "0x181D42270")]
        get
        {
            // Reimplemented token=0x0600059E nativeRVA=0x1D42270.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMaxG;
        }
    }

    [Token(Token = "0x17000276")]
    public float InputGammaG
    {
        [Token(Token = "0x600059F")]
        [Address(RVA = "0xE20260", Offset = "0xE1EC60", VA = "0x180E20260")]
        get
        {
            // Reimplemented token=0x0600059F nativeRVA=0xE20260.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputGammaG;
        }
    }

    [Token(Token = "0x17000277")]
    public float InputMinB
    {
        [Token(Token = "0x60005A0")]
        [Address(RVA = "0x776870", Offset = "0x775270", VA = "0x180776870")]
        get
        {
            // Reimplemented token=0x060005A0 nativeRVA=0x776870.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMinB;
        }
    }

    [Token(Token = "0x17000278")]
    public float InputMaxB
    {
        [Token(Token = "0x60005A1")]
        [Address(RVA = "0xBE6B40", Offset = "0xBE5540", VA = "0x180BE6B40")]
        get
        {
            // Reimplemented token=0x060005A1 nativeRVA=0xBE6B40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMaxB;
        }
    }

    [Token(Token = "0x17000279")]
    public float InputGammaB
    {
        [Token(Token = "0x60005A2")]
        [Address(RVA = "0x702D80", Offset = "0x701780", VA = "0x180702D80")]
        get
        {
            // Reimplemented token=0x060005A2 nativeRVA=0x702D80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputGammaB;
        }
    }

    [Token(Token = "0x1700027A")]
    public float OutputMinL
    {
        [Token(Token = "0x60005A3")]
        [Address(RVA = "0x702D90", Offset = "0x701790", VA = "0x180702D90")]
        get
        {
            // Reimplemented token=0x060005A3 nativeRVA=0x702D90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMinL;
        }
    }

    [Token(Token = "0x1700027B")]
    public float OutputMaxL
    {
        [Token(Token = "0x60005A4")]
        [Address(RVA = "0x13AA180", Offset = "0x13A8B80", VA = "0x1813AA180")]
        get
        {
            // Reimplemented token=0x060005A4 nativeRVA=0x13AA180.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMaxL;
        }
    }

    [Token(Token = "0x1700027C")]
    public float OutputMinR
    {
        [Token(Token = "0x60005A5")]
        [Address(RVA = "0x16FEA40", Offset = "0x16FD440", VA = "0x1816FEA40")]
        get
        {
            // Reimplemented token=0x060005A5 nativeRVA=0x16FEA40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMinR;
        }
    }

    [Token(Token = "0x1700027D")]
    public float OutputMaxR
    {
        [Token(Token = "0x60005A6")]
        [Address(RVA = "0x1E33A90", Offset = "0x1E32490", VA = "0x181E33A90")]
        get
        {
            // Reimplemented token=0x060005A6 nativeRVA=0x1E33A90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMaxR;
        }
    }

    [Token(Token = "0x1700027E")]
    public float OutputMinG
    {
        [Token(Token = "0x60005A7")]
        [Address(RVA = "0x17873A0", Offset = "0x1785DA0", VA = "0x1817873A0")]
        get
        {
            // Reimplemented token=0x060005A7 nativeRVA=0x17873A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMinG;
        }
    }

    [Token(Token = "0x1700027F")]
    public float OutputMaxG
    {
        [Token(Token = "0x60005A8")]
        [Address(RVA = "0x4AAE310", Offset = "0x4AACD10", VA = "0x184AAE310")]
        get
        {
            // Reimplemented token=0x060005A8 nativeRVA=0x4AAE310.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMaxG;
        }
    }

    [Token(Token = "0x17000280")]
    public float OutputMinB
    {
        [Token(Token = "0x60005A9")]
        [Address(RVA = "0x1B88790", Offset = "0x1B87190", VA = "0x181B88790")]
        get
        {
            // Reimplemented token=0x060005A9 nativeRVA=0x1B88790.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMinB;
        }
    }

    [Token(Token = "0x17000281")]
    public float OutputMaxB
    {
        [Token(Token = "0x60005AA")]
        [Address(RVA = "0x1EB0930", Offset = "0x1EAF330", VA = "0x181EB0930")]
        get
        {
            // Reimplemented token=0x060005AA nativeRVA=0x1EB0930.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMaxB;
        }
    }

    [Token(Token = "0x17000282")]
    public Vector2 Center
    {
        [Token(Token = "0x60005AB")]
        [Address(RVA = "0x4AAE320", Offset = "0x4AACD20", VA = "0x184AAE320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005AB token=0x60005AB RVA=0x4AAE320"); }
    }

    [Token(Token = "0x17000283")]
    public float Sharpness
    {
        [Token(Token = "0x60005AC")]
        [Address(RVA = "0x140A750", Offset = "0x1409150", VA = "0x18140A750")]
        get
        {
            // Reimplemented token=0x060005AC nativeRVA=0x140A750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sharpness;
        }
    }

    [Token(Token = "0x17000284")]
    public float Darkness
    {
        [Token(Token = "0x60005AD")]
        [Address(RVA = "0x4AAE340", Offset = "0x4AACD40", VA = "0x184AAE340")]
        get
        {
            // Reimplemented token=0x060005AD nativeRVA=0x4AAE340.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._darkness;
        }
    }

    [Token(Token = "0x60005AE")]
    [Address(RVA = "0x4AAE350", Offset = "0x4AACD50", VA = "0x184AAE350", Slot = "6")]
    protected override BloodOnScreen CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005AE token=0x60005AE RVA=0x4AAE350");
    }

    [Token(Token = "0x60005AF")]
    [Address(RVA = "0x4AAE3C0", Offset = "0x4AACDC0", VA = "0x184AAE3C0")]
    public BloodOnScreenProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060005AF token=0x60005AF RVA=0x4AAE3C0");
    }
}
