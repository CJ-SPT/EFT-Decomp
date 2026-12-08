// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.RainScreenDropsStructure;

[Token(Token = "0x200005A")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Rain Screen Drops")]
public class RainScreenDropsProfile : ImageEffectProfile<RainScreenDrops>
{
    [Token(Token = "0x4000294")]
    [FieldOffset(Offset = "0x28")]
    [Header("Appearance settings")]
    [SerializeField]
    private Shader _blitShader;

    [Token(Token = "0x4000295")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _refraction;

    [Token(Token = "0x4000296")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _refractionWithoutGlass;

    [Token(Token = "0x4000297")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private int _downsamplingCount;

    [Token(Token = "0x4000298")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private int _mode;

    [Token(Token = "0x4000299")]
    [FieldOffset(Offset = "0x40")]
    [Header("Drops settings")]
    [SerializeField]
    private AnimationCurve _dropScaleCurve;

    [Token(Token = "0x400029A")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private int _dropsAmount;

    [Token(Token = "0x400029B")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _rainDropsDelay;

    [Token(Token = "0x400029C")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Vector2 _dropScale;

    [Token(Token = "0x400029D")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _dropLifetime;

    [Token(Token = "0x400029E")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private float _dropLifetimeWithoutGlass;

    [Token(Token = "0x400029F")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private bool _isDropsShouldMove;

    [Token(Token = "0x40002A0")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    private int _maxDropsAtOnce;

    [Token(Token = "0x40002A1")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private Material _dropMaterial;

    [Token(Token = "0x40002A2")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private float _scaleMultiplierWithoutGlass;

    [Token(Token = "0x40002A3")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    public float _inputMinL;

    [Token(Token = "0x40002A4")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    public float _inputMaxL;

    [Token(Token = "0x40002A5")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    public float _inputGammaL;

    [Token(Token = "0x40002A6")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    public float _inputMinR;

    [Token(Token = "0x40002A7")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    public float _inputMaxR;

    [Token(Token = "0x40002A8")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    public float _inputGammaR;

    [Token(Token = "0x40002A9")]
    [FieldOffset(Offset = "0x8C")]
    [SerializeField]
    public float _inputMinG;

    [Token(Token = "0x40002AA")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    public float _inputMaxG;

    [Token(Token = "0x40002AB")]
    [FieldOffset(Offset = "0x94")]
    [SerializeField]
    public float _inputGammaG;

    [Token(Token = "0x40002AC")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    public float _inputMinB;

    [Token(Token = "0x40002AD")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    public float _inputMaxB;

    [Token(Token = "0x40002AE")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    public float _inputGammaB;

    [Token(Token = "0x40002AF")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    public float _outputMinL;

    [Token(Token = "0x40002B0")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    public float _outputMaxL;

    [Token(Token = "0x40002B1")]
    [FieldOffset(Offset = "0xAC")]
    [SerializeField]
    public float _outputMinR;

    [Token(Token = "0x40002B2")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    public float _outputMaxR;

    [Token(Token = "0x40002B3")]
    [FieldOffset(Offset = "0xB4")]
    [SerializeField]
    public float _outputMinG;

    [Token(Token = "0x40002B4")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    public float _outputMaxG;

    [Token(Token = "0x40002B5")]
    [FieldOffset(Offset = "0xBC")]
    [SerializeField]
    public float _outputMinB;

    [Token(Token = "0x40002B6")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    public float _outputMaxB;

    [Token(Token = "0x170000D1")]
    public float InputMinL
    {
        [Token(Token = "0x600020B")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        get
        {
            // Reimplemented token=0x0600020B nativeRVA=0xBE6AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMinL;
        }
    }

    [Token(Token = "0x170000D2")]
    public float InputMaxL
    {
        [Token(Token = "0x600020C")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
        get
        {
            // Reimplemented token=0x0600020C nativeRVA=0xBE6AE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMaxL;
        }
    }

    [Token(Token = "0x170000D3")]
    public float InputGammaL
    {
        [Token(Token = "0x600020D")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        get
        {
            // Reimplemented token=0x0600020D nativeRVA=0xBE6AF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputGammaL;
        }
    }

    [Token(Token = "0x170000D4")]
    public float InputMinR
    {
        [Token(Token = "0x600020E")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00")]
        get
        {
            // Reimplemented token=0x0600020E nativeRVA=0xBE6B00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMinR;
        }
    }

    [Token(Token = "0x170000D5")]
    public float InputMaxR
    {
        [Token(Token = "0x600020F")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
        get
        {
            // Reimplemented token=0x0600020F nativeRVA=0x8612B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMaxR;
        }
    }

    [Token(Token = "0x170000D6")]
    public float InputGammaR
    {
        [Token(Token = "0x6000210")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0")]
        get
        {
            // Reimplemented token=0x06000210 nativeRVA=0x8094C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputGammaR;
        }
    }

    [Token(Token = "0x170000D7")]
    public float InputMinG
    {
        [Token(Token = "0x6000211")]
        [Address(RVA = "0xBE6B10", Offset = "0xBE5510", VA = "0x180BE6B10")]
        get
        {
            // Reimplemented token=0x06000211 nativeRVA=0xBE6B10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMinG;
        }
    }

    [Token(Token = "0x170000D8")]
    public float InputMaxG
    {
        [Token(Token = "0x6000212")]
        [Address(RVA = "0x87D750", Offset = "0x87C150", VA = "0x18087D750")]
        get
        {
            // Reimplemented token=0x06000212 nativeRVA=0x87D750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMaxG;
        }
    }

    [Token(Token = "0x170000D9")]
    public float InputGammaG
    {
        [Token(Token = "0x6000213")]
        [Address(RVA = "0x884CB0", Offset = "0x8836B0", VA = "0x180884CB0")]
        get
        {
            // Reimplemented token=0x06000213 nativeRVA=0x884CB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputGammaG;
        }
    }

    [Token(Token = "0x170000DA")]
    public float InputMinB
    {
        [Token(Token = "0x6000214")]
        [Address(RVA = "0x14A1320", Offset = "0x149FD20", VA = "0x1814A1320")]
        get
        {
            // Reimplemented token=0x06000214 nativeRVA=0x14A1320.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMinB;
        }
    }

    [Token(Token = "0x170000DB")]
    public float InputMaxB
    {
        [Token(Token = "0x6000215")]
        [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0")]
        get
        {
            // Reimplemented token=0x06000215 nativeRVA=0x8813E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputMaxB;
        }
    }

    [Token(Token = "0x170000DC")]
    public float InputGammaB
    {
        [Token(Token = "0x6000216")]
        [Address(RVA = "0x87D2B0", Offset = "0x87BCB0", VA = "0x18087D2B0")]
        get
        {
            // Reimplemented token=0x06000216 nativeRVA=0x87D2B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._inputGammaB;
        }
    }

    [Token(Token = "0x170000DD")]
    public float OutputMinL
    {
        [Token(Token = "0x6000217")]
        [Address(RVA = "0x87D260", Offset = "0x87BC60", VA = "0x18087D260")]
        get
        {
            // Reimplemented token=0x06000217 nativeRVA=0x87D260.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMinL;
        }
    }

    [Token(Token = "0x170000DE")]
    public float OutputMaxL
    {
        [Token(Token = "0x6000218")]
        [Address(RVA = "0x72C2D0", Offset = "0x72ACD0", VA = "0x18072C2D0")]
        get
        {
            // Reimplemented token=0x06000218 nativeRVA=0x72C2D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMaxL;
        }
    }

    [Token(Token = "0x170000DF")]
    public float OutputMinR
    {
        [Token(Token = "0x6000219")]
        [Address(RVA = "0x71BCE0", Offset = "0x71A6E0", VA = "0x18071BCE0")]
        get
        {
            // Reimplemented token=0x06000219 nativeRVA=0x71BCE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMinR;
        }
    }

    [Token(Token = "0x170000E0")]
    public float OutputMaxR
    {
        [Token(Token = "0x600021A")]
        [Address(RVA = "0x71BCF0", Offset = "0x71A6F0", VA = "0x18071BCF0")]
        get
        {
            // Reimplemented token=0x0600021A nativeRVA=0x71BCF0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMaxR;
        }
    }

    [Token(Token = "0x170000E1")]
    public float OutputMinG
    {
        [Token(Token = "0x600021B")]
        [Address(RVA = "0x8B3470", Offset = "0x8B1E70", VA = "0x1808B3470")]
        get
        {
            // Reimplemented token=0x0600021B nativeRVA=0x8B3470.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMinG;
        }
    }

    [Token(Token = "0x170000E2")]
    public float OutputMaxG
    {
        [Token(Token = "0x600021C")]
        [Address(RVA = "0x8614F0", Offset = "0x85FEF0", VA = "0x1808614F0")]
        get
        {
            // Reimplemented token=0x0600021C nativeRVA=0x8614F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMaxG;
        }
    }

    [Token(Token = "0x170000E3")]
    public float OutputMinB
    {
        [Token(Token = "0x600021D")]
        [Address(RVA = "0x72C4D0", Offset = "0x72AED0", VA = "0x18072C4D0")]
        get
        {
            // Reimplemented token=0x0600021D nativeRVA=0x72C4D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMinB;
        }
    }

    [Token(Token = "0x170000E4")]
    public float OutputMaxB
    {
        [Token(Token = "0x600021E")]
        [Address(RVA = "0x72C4F0", Offset = "0x72AEF0", VA = "0x18072C4F0")]
        get
        {
            // Reimplemented token=0x0600021E nativeRVA=0x72C4F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._outputMaxB;
        }
    }

    [Token(Token = "0x170000E5")]
    public Shader BlitShader
    {
        [Token(Token = "0x600021F")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600021F nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blitShader;
        }
    }

    [Token(Token = "0x170000E6")]
    public float Refraction
    {
        [Token(Token = "0x6000220")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06000220 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._refraction;
        }
    }

    [Token(Token = "0x170000E7")]
    public float RefractionWithoutGlass
    {
        [Token(Token = "0x6000221")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06000221 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._refractionWithoutGlass;
        }
    }

    [Token(Token = "0x170000E8")]
    public int DownsamplingCount
    {
        [Token(Token = "0x6000222")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x06000222 nativeRVA=0x871A70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._downsamplingCount;
        }
    }

    [Token(Token = "0x170000E9")]
    public AnimationCurve DropScaleCurve
    {
        [Token(Token = "0x6000223")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000223 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dropScaleCurve;
        }
    }

    [Token(Token = "0x170000EA")]
    public int DropsAmount
    {
        [Token(Token = "0x6000224")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        get
        {
            // Reimplemented token=0x06000224 nativeRVA=0xBE6A50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dropsAmount;
        }
    }

    [Token(Token = "0x170000EB")]
    public Vector2 DropScale
    {
        [Token(Token = "0x6000225")]
        [Address(RVA = "0xEE3F90", Offset = "0xEE2990", VA = "0x180EE3F90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000225 token=0x6000225 RVA=0xEE3F90"); }
    }

    [Token(Token = "0x170000EC")]
    public float DropLifetime
    {
        [Token(Token = "0x6000226")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x06000226 nativeRVA=0x927B40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dropLifetime;
        }
    }

    [Token(Token = "0x170000ED")]
    public float RainDropsDelay
    {
        [Token(Token = "0x6000227")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06000227 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._rainDropsDelay;
        }
    }

    [Token(Token = "0x170000EE")]
    public float DropLifetimeWithoutGlass
    {
        [Token(Token = "0x6000228")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x06000228 nativeRVA=0xBE6B20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dropLifetimeWithoutGlass;
        }
    }

    [Token(Token = "0x170000EF")]
    public bool IsDropsShouldMove
    {
        [Token(Token = "0x6000229")]
        [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
        get
        {
            // Reimplemented token=0x06000229 nativeRVA=0x8C8230.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._isDropsShouldMove;
        }
    }

    [Token(Token = "0x170000F0")]
    public int MaxDropsAtOnce
    {
        [Token(Token = "0x600022A")]
        [Address(RVA = "0x120DAE0", Offset = "0x120C4E0", VA = "0x18120DAE0")]
        get
        {
            // Reimplemented token=0x0600022A nativeRVA=0x120DAE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxDropsAtOnce;
        }
    }

    [Token(Token = "0x170000F1")]
    public Material DropMaterial
    {
        [Token(Token = "0x600022B")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x0600022B nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dropMaterial;
        }
    }

    [Token(Token = "0x170000F2")]
    public float ScaleMultiplierWithoutGlass
    {
        [Token(Token = "0x600022C")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get
        {
            // Reimplemented token=0x0600022C nativeRVA=0xA6F990.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scaleMultiplierWithoutGlass;
        }
    }

    [Token(Token = "0x170000F3")]
    public int Mode
    {
        [Token(Token = "0x600022D")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80")]
        get
        {
            // Reimplemented token=0x0600022D nativeRVA=0x871A80.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._mode;
        }
    }

    [Token(Token = "0x600022E")]
    [Address(RVA = "0x4A11120", Offset = "0x4A0FB20", VA = "0x184A11120", Slot = "6")]
    protected override RainScreenDrops CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600022E token=0x600022E RVA=0x4A11120");
    }

    [Token(Token = "0x600022F")]
    [Address(RVA = "0x4A11190", Offset = "0x4A0FB90", VA = "0x184A11190")]
    public RainScreenDropsProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600022F token=0x600022F RVA=0x4A11190");
    }
}
