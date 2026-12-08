// REIMPLEMENTED GAME SOURCE. Native-backed color grading; prior reviewed leaves retained.
// Evidence: evidence/renderstack-color-grading-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ColorCorrectionStructure;

[Token(Token = "0x20000B6")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Color Correction")]
public class ColorCorrectionProfile : ImageEffectProfile<ColorCorrection>
{
    [Token(Token = "0x400059F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40005A0")]
    [FieldOffset(Offset = "0x30")]
    [Header("Color Correction")]
    [SerializeField]
    private ECorrectionMode _mode;

    [Token(Token = "0x40005A1")]
    [FieldOffset(Offset = "0x38")]
    [Header("Curves")]
    [SerializeField]
    private AnimationCurve _redChannel = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    [Token(Token = "0x40005A2")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AnimationCurve _greenChannel = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    [Token(Token = "0x40005A3")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private AnimationCurve _blueChannel = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    [Token(Token = "0x40005A4")]
    [FieldOffset(Offset = "0x50")]
    [Header("LUT")]
    [CanBeNull]
    [SerializeField]
    private Texture2D _lutTexture;

    [Token(Token = "0x40005A5")]
    [FieldOffset(Offset = "0x58")]
    [Header("Adjustments")]
    [SerializeField]
    private bool _enableAdjustments = true;

    [Token(Token = "0x40005A6")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    [Range(-1f, 1f)]
    private float _brightness;

    [Token(Token = "0x40005A7")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Range(0f, 2f)]
    private float _contrast = 1f;

    [Token(Token = "0x40005A8")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    [Range(0.1f, 5f)]
    private float _gamma = 1f;

    [Token(Token = "0x40005A9")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [Range(0f, 2f)]
    private float _saturation = 1f;

    [Token(Token = "0x40005AA")]
    [FieldOffset(Offset = "0x6C")]
    [Header("White Balance")]
    [SerializeField]
    [Range(-100f, 100f)]
    private float _temperature;

    [Token(Token = "0x40005AB")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [Range(-100f, 100f)]
    private float _tint;

    [Token(Token = "0x40005AC")]
    [FieldOffset(Offset = "0x74")]
    [Header("Tone")]
    [SerializeField]
    [Range(-180f, 180f)]
    private float _hueShift;

    [Token(Token = "0x40005AD")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    [ColorUsage(false, true)]
    private Color _colorFilter = Color.white;

    [Token(Token = "0x40005AE")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    [ColorCorrectionWheel]
    [Tooltip("RGB = color shift; W = lightness. Zero is neutral.")]
    private Vector4 _lift;

    [Token(Token = "0x40005AF")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    [ColorCorrectionWheel]
    [Tooltip("RGB = midtone color shift; W = lightness. Zero is neutral.")]
    private Vector4 _gammaWheel;

    [Token(Token = "0x40005B0")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    [ColorCorrectionWheel]
    [Tooltip("RGB = highlights color shift; W = lightness. Zero is neutral.")]
    private Vector4 _gain;

    [Token(Token = "0x40005B1")]
    public const string LiftPropertyName = "_lift";

    [Token(Token = "0x40005B2")]
    public const string GammaWheelPropertyName = "_gammaWheel";

    [Token(Token = "0x40005B3")]
    public const string GainPropertyName = "_gain";

    [Token(Token = "0x1700021C")]
    public Shader Shader
    {
        [Token(Token = "0x60004F5")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060004F5 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x1700021D")]
    public ECorrectionMode Mode
    {
        [Token(Token = "0x60004F6")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x060004F6 nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._mode;
        }
    }

    [Token(Token = "0x1700021E")]
    public AnimationCurve RedChannel
    {
        [Token(Token = "0x60004F7")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060004F7 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._redChannel;
        }
    }

    [Token(Token = "0x1700021F")]
    public AnimationCurve GreenChannel
    {
        [Token(Token = "0x60004F8")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x060004F8 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._greenChannel;
        }
    }

    [Token(Token = "0x17000220")]
    public AnimationCurve BlueChannel
    {
        [Token(Token = "0x60004F9")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x060004F9 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blueChannel;
        }
    }

    [Token(Token = "0x17000221")]
    public Texture2D LutTexture
    {
        [Token(Token = "0x60004FA")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x060004FA nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lutTexture;
        }
    }

    [Token(Token = "0x17000222")]
    public bool EnableAdjustments
    {
        [Token(Token = "0x60004FB")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        get
        {
            // Reimplemented token=0x060004FB nativeRVA=0xC20910.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._enableAdjustments;
        }
    }

    [Token(Token = "0x17000223")]
    public float Brightness
    {
        [Token(Token = "0x60004FC")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x060004FC nativeRVA=0xBE6B20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._brightness;
        }
    }

    [Token(Token = "0x17000224")]
    public float Contrast
    {
        [Token(Token = "0x60004FD")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x060004FD nativeRVA=0xBE6AA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._contrast;
        }
    }

    [Token(Token = "0x17000225")]
    public float Gamma
    {
        [Token(Token = "0x60004FE")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get
        {
            // Reimplemented token=0x060004FE nativeRVA=0x78D420.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._gamma;
        }
    }

    [Token(Token = "0x17000226")]
    public float Saturation
    {
        [Token(Token = "0x60004FF")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get
        {
            // Reimplemented token=0x060004FF nativeRVA=0xBE6AB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._saturation;
        }
    }

    [Token(Token = "0x17000227")]
    public float Temperature
    {
        [Token(Token = "0x6000500")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get
        {
            // Reimplemented token=0x06000500 nativeRVA=0xBE6AC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._temperature;
        }
    }

    [Token(Token = "0x17000228")]
    public float Tint
    {
        [Token(Token = "0x6000501")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get
        {
            // Reimplemented token=0x06000501 nativeRVA=0xA6F990.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._tint;
        }
    }

    [Token(Token = "0x17000229")]
    public float HueShift
    {
        [Token(Token = "0x6000502")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        get
        {
            // Reimplemented token=0x06000502 nativeRVA=0xBE6AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._hueShift;
        }
    }

    [Token(Token = "0x1700022A")]
    public Color ColorFilter
    {
        [Token(Token = "0x6000503")]
        [Address(RVA = "0x2057BE0", Offset = "0x20565E0", VA = "0x182057BE0")]
        get
        {
            // Reimplemented token=0x06000503; native variants in evidence/renderstack-color-grading-native.json.
            // Evidence: evidence/renderstack-color-grading-recovery.json.
            return _colorFilter;
        }
    }

    [Token(Token = "0x1700022B")]
    public Vector4 Lift
    {
        [Token(Token = "0x6000504")]
        [Address(RVA = "0x2057C00", Offset = "0x2056600", VA = "0x182057C00")]
        get
        {
            // Reimplemented token=0x06000504; native variants in evidence/renderstack-color-grading-native.json.
            // Evidence: evidence/renderstack-color-grading-recovery.json.
            return _lift;
        }
    }

    [Token(Token = "0x1700022C")]
    public Vector4 GammaWheel
    {
        [Token(Token = "0x6000505")]
        [Address(RVA = "0x21E9CF0", Offset = "0x21E86F0", VA = "0x1821E9CF0")]
        get
        {
            // Reimplemented token=0x06000505; native variants in evidence/renderstack-color-grading-native.json.
            // Evidence: evidence/renderstack-color-grading-recovery.json.
            return _gammaWheel;
        }
    }

    [Token(Token = "0x1700022D")]
    public Vector4 Gain
    {
        [Token(Token = "0x6000506")]
        [Address(RVA = "0x2879620", Offset = "0x2878020", VA = "0x182879620")]
        get
        {
            // Reimplemented token=0x06000506; native variants in evidence/renderstack-color-grading-native.json.
            // Evidence: evidence/renderstack-color-grading-recovery.json.
            return _gain;
        }
    }

    [Token(Token = "0x6000507")]
    [Address(RVA = "0x4AA6090", Offset = "0x4AA4A90", VA = "0x184AA6090", Slot = "6")]
    protected override ColorCorrection CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x06000507; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        return new ColorCorrection(context, this);
    }

    [Token(Token = "0x6000508")]
    [Address(RVA = "0x4AA6100", Offset = "0x4AA4B00", VA = "0x184AA6100")]
    public ColorCorrectionProfile()
    {
        // Reimplemented token=0x06000508; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
    }
}
