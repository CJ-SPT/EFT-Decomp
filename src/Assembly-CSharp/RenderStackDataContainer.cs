// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure;
using RenderStackStructure.Data;
using UnityEngine;

[Token(Token = "0x2000A68")]
public class RenderStackDataContainer : ScriptableObject
{
    [Token(Token = "0x4003D66")]
    [FieldOffset(Offset = "0x0")]
    private static RenderStackDataContainer _instance;

    [Token(Token = "0x4003D67")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private RenderStackStructure.Data.CameraType _fpsCamera;

    [Token(Token = "0x4003D68")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private RenderStackStructure.Data.CameraType _opticCamera;

    [Token(Token = "0x4003D69")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AntialiasingSettings _emptySettings;

    [Token(Token = "0x4003D6A")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private AntialiasingSettings _taaSettings;

    [Token(Token = "0x4003D6B")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AntialiasingSettings _fxaaSettings;

    [Token(Token = "0x4003D6C")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private UpscalerSettings _emptyUpscaler;

    [Token(Token = "0x4003D6D")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private UpscalerSettings _fsr2Quality;

    [Token(Token = "0x4003D6E")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private UpscalerSettings _fsr2Balanced;

    [Token(Token = "0x4003D6F")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private UpscalerSettings _fsr2Performance;

    [Token(Token = "0x4003D70")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private UpscalerSettings _fsr2UltraPerformance;

    [Token(Token = "0x4003D71")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private UpscalerSettings _fsr3Quality;

    [Token(Token = "0x4003D72")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private UpscalerSettings _fsr3Balanced;

    [Token(Token = "0x4003D73")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private UpscalerSettings _fsr3Performance;

    [Token(Token = "0x4003D74")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private UpscalerSettings _fsr3UltraPerformance;

    [Token(Token = "0x4003D75")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private UpscalerSettings _dlssQuality;

    [Token(Token = "0x4003D76")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private UpscalerSettings _dlssBalanced;

    [Token(Token = "0x4003D77")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private UpscalerSettings _dlssPerformance;

    [Token(Token = "0x4003D78")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private UpscalerSettings _dlssUltraPerformance;

    [Token(Token = "0x4003D79")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private UpscalerSettings _superSamplingDownX05;

    [Token(Token = "0x4003D7A")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private UpscalerSettings _superSamplingDownX075;

    [Token(Token = "0x4003D7B")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private UpscalerSettings _superSamplingSuperX2;

    [Token(Token = "0x4003D7C")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private UpscalerSettings _superSamplingSuperX4;

    [Token(Token = "0x17000B89")]
    public RenderStackStructure.Data.CameraType FpsCamera
    {
        [Token(Token = "0x60049B5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060049B5 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fpsCamera;
        }
    }

    [Token(Token = "0x17000B8A")]
    public RenderStackStructure.Data.CameraType OpticCamera
    {
        [Token(Token = "0x60049B6")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060049B6 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._opticCamera;
        }
    }

    [Token(Token = "0x17000B8B")]
    public AntialiasingSettings EmptySettings
    {
        [Token(Token = "0x60049B7")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060049B7 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._emptySettings;
        }
    }

    [Token(Token = "0x17000B8C")]
    public AntialiasingSettings TaaSettings
    {
        [Token(Token = "0x60049B8")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060049B8 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._taaSettings;
        }
    }

    [Token(Token = "0x17000B8D")]
    public AntialiasingSettings FxaaSettings
    {
        [Token(Token = "0x60049B9")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060049B9 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fxaaSettings;
        }
    }

    [Token(Token = "0x17000B8E")]
    public UpscalerSettings EmptyUpscaler
    {
        [Token(Token = "0x60049BA")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x060049BA nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._emptyUpscaler;
        }
    }

    [Token(Token = "0x17000B8F")]
    public UpscalerSettings Fsr2Quality
    {
        [Token(Token = "0x60049BB")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x060049BB nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fsr2Quality;
        }
    }

    [Token(Token = "0x17000B90")]
    public UpscalerSettings Fsr2Balanced
    {
        [Token(Token = "0x60049BC")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x060049BC nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fsr2Balanced;
        }
    }

    [Token(Token = "0x17000B91")]
    public UpscalerSettings Fsr2Performance
    {
        [Token(Token = "0x60049BD")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x060049BD nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fsr2Performance;
        }
    }

    [Token(Token = "0x17000B92")]
    public UpscalerSettings Fsr2UltraPerformance
    {
        [Token(Token = "0x60049BE")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x060049BE nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fsr2UltraPerformance;
        }
    }

    [Token(Token = "0x17000B93")]
    public UpscalerSettings Fsr3Quality
    {
        [Token(Token = "0x60049BF")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x060049BF nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fsr3Quality;
        }
    }

    [Token(Token = "0x17000B94")]
    public UpscalerSettings Fsr3Balanced
    {
        [Token(Token = "0x60049C0")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x060049C0 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fsr3Balanced;
        }
    }

    [Token(Token = "0x17000B95")]
    public UpscalerSettings Fsr3Performance
    {
        [Token(Token = "0x60049C1")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x060049C1 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fsr3Performance;
        }
    }

    [Token(Token = "0x17000B96")]
    public UpscalerSettings Fsr3UltraPerformance
    {
        [Token(Token = "0x60049C2")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        get
        {
            // Reimplemented token=0x060049C2 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fsr3UltraPerformance;
        }
    }

    [Token(Token = "0x17000B97")]
    public UpscalerSettings DlssQuality
    {
        [Token(Token = "0x60049C3")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0")]
        get
        {
            // Reimplemented token=0x060049C3 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dlssQuality;
        }
    }

    [Token(Token = "0x17000B98")]
    public UpscalerSettings DlssBalanced
    {
        [Token(Token = "0x60049C4")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30")]
        get
        {
            // Reimplemented token=0x060049C4 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dlssBalanced;
        }
    }

    [Token(Token = "0x17000B99")]
    public UpscalerSettings DlssPerformance
    {
        [Token(Token = "0x60049C5")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        get
        {
            // Reimplemented token=0x060049C5 nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dlssPerformance;
        }
    }

    [Token(Token = "0x17000B9A")]
    public UpscalerSettings DlssUltraPerformance
    {
        [Token(Token = "0x60049C6")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        get
        {
            // Reimplemented token=0x060049C6 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dlssUltraPerformance;
        }
    }

    [Token(Token = "0x17000B9B")]
    public UpscalerSettings SuperSamplingDownX05
    {
        [Token(Token = "0x60049C7")]
        [Address(RVA = "0x702D20", Offset = "0x701720", VA = "0x180702D20")]
        get
        {
            // Reimplemented token=0x060049C7 nativeRVA=0x702D20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._superSamplingDownX05;
        }
    }

    [Token(Token = "0x17000B9C")]
    public UpscalerSettings SuperSamplingDownX075
    {
        [Token(Token = "0x60049C8")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        get
        {
            // Reimplemented token=0x060049C8 nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._superSamplingDownX075;
        }
    }

    [Token(Token = "0x17000B9D")]
    public UpscalerSettings SuperSamplingSuperX2
    {
        [Token(Token = "0x60049C9")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        get
        {
            // Reimplemented token=0x060049C9 nativeRVA=0x722C30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._superSamplingSuperX2;
        }
    }

    [Token(Token = "0x17000B9E")]
    public UpscalerSettings SuperSamplingSuperX4
    {
        [Token(Token = "0x60049CA")]
        [Address(RVA = "0x722CA0", Offset = "0x7216A0", VA = "0x180722CA0")]
        get
        {
            // Reimplemented token=0x060049CA nativeRVA=0x722CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._superSamplingSuperX4;
        }
    }

    [Token(Token = "0x17000B9F")]
    public static RenderStackDataContainer Instance
    {
        [Token(Token = "0x60049CB")]
        [Address(RVA = "0x1DDB9B0", Offset = "0x1DDA3B0", VA = "0x181DDB9B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049CB token=0x60049CB RVA=0x1DDB9B0"); }
    }

    [Token(Token = "0x60049CC")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public RenderStackDataContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060049CC token=0x60049CC RVA=0x9624C0");
    }
}
